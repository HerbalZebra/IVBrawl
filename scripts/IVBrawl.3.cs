// IV Brawl v11 - GTA IV-style fist fights + slow-motion moments for GTA V (Story Mode only)
// Needs Script Hook V + Script Hook V .NET Enhanced.
// Settings are in scripts\IVBrawl.ini. Press Insert in game to reload after editing.

using System;
using System.Collections.Generic;
using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;

public class IVBrawl : Script
{
    private readonly Random rng = new Random();
    private readonly Dictionary<int, int> prevHealth = new Dictionary<int, int>();
    private readonly Dictionary<int, int> lastHitEffect = new Dictionary<int, int>();
    private readonly HashSet<int> madeBrave = new HashSet<int>();
    private readonly HashSet<int> gaveUpChecked = new HashSet<int>();
    private readonly HashSet<int> combatants = new HashSet<int>();
    private readonly HashSet<int> seenAlive = new HashSet<int>();
    private readonly HashSet<int> hitTargets = new HashSet<int>();
    private int killCount;
    private int myPrevHealth = -1;
    private int lastPlayerEffect;
    private int lastCleanup;
    private int lastCombatScan;
    private bool shownLoaded;

    // Slow motion state (real time, unaffected by slow motion)
    private bool slowActive;
    private int slowEndReal;
    private int lastSlowReal = -100000;
    private int killCam = -1;

    // Max Payne style kill cam state
    private bool kcActive;
    private int kcVictim;
    private int kcStartReal;
    private int kcLastReal;
    private int kcLastShotReal;
    private int kcLastInputReal;
    private float kcScale;
    private float kcAngle;
    private float kcDist;
    private float kcHeight;
    private int kcShots;

    // Settings
    private bool enabled;
    private bool showMessages;
    private float scanRadius;
    private float hitRange;
    private float playerMeleeDamage;
    private float staggerChance;
    private float knockdownChance;
    private float lowHealthKnockdownBonus;
    private int staggerTimeMs;
    private int knockdownTimeMs;
    private int npcCooldownMs;
    private float playerStaggerChance;
    private float playerKnockdownChance;
    private int playerCooldownMs;
    private bool braveNpcs;
    private float giveUpChance;
    private float giveUpHealth;
    private bool leaveMissionPedsAlone;

    private int slowMoGapMs;
    private bool koMoment;
    private float koChance;
    private float koSpeed;
    private int koLengthMs;
    private bool killCamOn;
    private float killCamChance;
    private float killCamSpeed;
    private int killCamLengthMs;
    private float killCamRadius;
    private int killsBetweenCams;
    private bool kcInteractive;
    private float kcMinSpeed;
    private float kcMaxSpeed;
    private float kcStickRate;
    private int kcMaxMs;
    private int kcIdleEndMs;
    private int kcFireGapMs;
    private float kcOrbit;
    private float kcRotateSpeed;
    private bool kcStickHeight;
    private float kcKick;
    private bool kcHints;
    private bool kcUseAmmo;
    private bool kcDebug;
    private int lastErrorReal = -100000;
    private bool lastEnemyCam;

    public IVBrawl()
    {
        LoadSettings();
        Tick += OnTick;
        Aborted += OnAborted;
        Interval = 0;
    }

    private void LoadSettings()
    {
        ScriptSettings s = ScriptSettings.Load("scripts\\IVBrawl.ini");
        enabled = s.GetValue<bool>("General", "Enabled", true);
        showMessages = s.GetValue<bool>("General", "ShowTestMessages", false);
        scanRadius = s.GetValue<float>("General", "ScanRadius", 25f);
        hitRange = s.GetValue<float>("General", "PunchRange", 3f);
        leaveMissionPedsAlone = s.GetValue<bool>("General", "LeaveMissionCharactersAlone", true);

        playerMeleeDamage = s.GetValue<float>("Damage", "PlayerPunchDamage", 1.0f);

        staggerChance = s.GetValue<float>("NPCReactions", "StaggerChance", 0.35f);
        knockdownChance = s.GetValue<float>("NPCReactions", "KnockdownChance", 0.12f);
        lowHealthKnockdownBonus = s.GetValue<float>("NPCReactions", "LowHealthKnockdownBonus", 0.25f);
        staggerTimeMs = s.GetValue<int>("NPCReactions", "StaggerTimeMs", 700);
        knockdownTimeMs = s.GetValue<int>("NPCReactions", "KnockdownTimeMs", 2500);
        npcCooldownMs = s.GetValue<int>("NPCReactions", "CooldownMs", 1500);

        playerStaggerChance = s.GetValue<float>("PlayerReactions", "StaggerChance", 0.20f);
        playerKnockdownChance = s.GetValue<float>("PlayerReactions", "KnockdownChance", 0.06f);
        playerCooldownMs = s.GetValue<int>("PlayerReactions", "CooldownMs", 3000);

        braveNpcs = s.GetValue<bool>("Behaviour", "NPCsStandAndFight", true);
        giveUpChance = s.GetValue<float>("Behaviour", "HurtNPCGiveUpChance", 0.35f);
        giveUpHealth = s.GetValue<float>("Behaviour", "GiveUpBelowHealthPercent", 30f) / 100f;

        slowMoGapMs = s.GetValue<int>("SlowMotion", "MinSecondsBetween", 6) * 1000;

        koMoment = s.GetValue<bool>("KnockoutMoment", "Enabled", true);
        koChance = s.GetValue<float>("KnockoutMoment", "Chance", 0.6f);
        koSpeed = s.GetValue<float>("KnockoutMoment", "GameSpeed", 0.25f);
        koLengthMs = s.GetValue<int>("KnockoutMoment", "LengthMs", 1000);

        killCamOn = s.GetValue<bool>("LastKillCam", "Enabled", true);
        killsBetweenCams = s.GetValue<int>("LastKillCam", "EveryNthTarget", 1);
        lastEnemyCam = s.GetValue<bool>("LastKillCam", "AlsoOnLastEnemy", true);
        killCamChance = s.GetValue<float>("LastKillCam", "Chance", 0.25f);
        killCamSpeed = s.GetValue<float>("LastKillCam", "GameSpeed", 0.2f);
        killCamLengthMs = s.GetValue<int>("LastKillCam", "LengthMs", 2800);
        killCamRadius = s.GetValue<float>("LastKillCam", "ShootoutRadius", 80f);

        kcInteractive = s.GetValue<bool>("MaxPayneKillCam", "Enabled", true);
        kcMinSpeed = s.GetValue<float>("MaxPayneKillCam", "SlowestSpeed", 0.05f);
        kcMaxSpeed = s.GetValue<float>("MaxPayneKillCam", "FastestSpeed", 0.7f);
        kcStickRate = s.GetValue<float>("MaxPayneKillCam", "StickSensitivity", 1.0f);
        kcMaxMs = s.GetValue<int>("MaxPayneKillCam", "MaxSeconds", 0) * 1000;
        kcIdleEndMs = s.GetValue<int>("MaxPayneKillCam", "EndAfterNoShootingMs", 0);
        kcFireGapMs = s.GetValue<int>("MaxPayneKillCam", "MinMsBetweenShots", 150);
        kcOrbit = s.GetValue<float>("MaxPayneKillCam", "CameraOrbitSpeed", 0f);
        kcRotateSpeed = s.GetValue<float>("MaxPayneKillCam", "LeftStickRotateSpeed", 1.8f);
        kcStickHeight = s.GetValue<bool>("MaxPayneKillCam", "LeftStickRaisesLowers", true);
        kcKick = s.GetValue<float>("MaxPayneKillCam", "ExtraBodyKick", 0f);
        kcHints = s.GetValue<bool>("MaxPayneKillCam", "ShowControls", false);
        kcUseAmmo = s.GetValue<bool>("MaxPayneKillCam", "UsesAmmo", true);
        kcDebug = s.GetValue<bool>("MaxPayneKillCam", "ShowKillCounter", false);
    }

    private void Say(string text)
    {
        if (showMessages) Screen.ShowSubtitle("~y~IV Brawl:~w~ " + text, 1200);
    }

    private void Debug(string text)
    {
        if (kcDebug) Notification.Show("~y~Kill cam:~w~ " + text, false);
    }

    // ---------------- Slow motion ----------------

    private bool SlowMoAllowed(Player player)
    {
        if (slowActive) return false;
        if (Environment.TickCount - lastSlowReal < slowMoGapMs) return false;
        if (Function.Call<bool>(Hash.IS_CUTSCENE_ACTIVE)) return false;
        if (Function.Call<bool>(Hash.IS_PLAYER_SWITCH_IN_PROGRESS)) return false;
        if (Function.Call<bool>(Hash.IS_SPECIAL_ABILITY_ACTIVE, player.Handle, 0)) return false;
        return true;
    }

    private void StartSlowMo(float speed, int realMs, float shake)
    {
        Function.Call(Hash.SET_TIME_SCALE, speed);
        if (shake > 0f) Function.Call(Hash.SHAKE_GAMEPLAY_CAM, "SMALL_EXPLOSION_SHAKE", shake);
        slowActive = true;
        slowEndReal = Environment.TickCount + realMs;
        lastSlowReal = Environment.TickCount;
    }

    private void UpdateSlowMo()
    {
        if (kcActive) return;
        if (slowActive && Environment.TickCount >= slowEndReal)
        {
            EndSlowMo();
        }
    }

    private void EndSlowMo()
    {
        Function.Call(Hash.SET_TIME_SCALE, 1.0f);
        slowActive = false;
        if (kcActive)
        {
            kcActive = false;
            Ped me = Game.Player.Character;
            if (me != null && me.Exists()) Function.Call(Hash.SET_ENTITY_INVINCIBLE, me.Handle, false);
        }
        if (killCam != -1)
        {
            Function.Call(Hash.RENDER_SCRIPT_CAMS, false, true, 400, true, false, 0);
            Function.Call(Hash.DESTROY_CAM, killCam, false);
            killCam = -1;
        }
    }

    private void OnAborted(object sender, EventArgs e)
    {
        if (slowActive || killCam != -1 || kcActive) EndSlowMo();
    }

    private void TryKnockoutMoment(Player player)
    {
        if (!koMoment || rng.NextDouble() >= koChance || !SlowMoAllowed(player)) return;
        StartSlowMo(koSpeed, koLengthMs, 0.3f);
        Say("knockout moment");
    }

    private bool TryKillCam(Player player, Ped me, Ped victim)
    {
        if (!killCamOn) return false;
        if (slowActive) { Debug("skipped - slow motion already running"); return false; }
        if (Environment.TickCount - lastSlowReal < slowMoGapMs) { Debug("skipped - too soon after the last one"); return false; }
        if (!SlowMoAllowed(player)) { Debug("skipped - cutscene, switch or special ability"); return false; }
        if (me.IsInVehicle()) { Debug("skipped - you're in a vehicle"); return false; }

        // Camera off to one side of the victim, a little above, facing them
        float side = rng.NextDouble() < 0.5 ? -2.4f : 2.4f;
        Vector3 toMe = me.Position - victim.Position;
        toMe.Normalize();
        Vector3 right = Vector3.Cross(toMe, Vector3.WorldUp);
        right.Normalize();
        Vector3 camPos = victim.Position + toMe * 2.0f + right * side + new Vector3(0f, 0f, 0.7f);

        killCam = Function.Call<int>(Hash.CREATE_CAM_WITH_PARAMS, "DEFAULT_SCRIPTED_CAMERA",
            camPos.X, camPos.Y, camPos.Z, 0f, 0f, 0f, 45f, false, 2);
        Function.Call(Hash.POINT_CAM_AT_ENTITY, killCam, victim.Handle, 0f, 0f, 0f, true);
        Function.Call(Hash.SET_CAM_ACTIVE, killCam, true);
        Function.Call(Hash.RENDER_SCRIPT_CAMS, true, false, 0, true, false, 0);

        if (kcInteractive)
        {
            Function.Call(Hash.POINT_CAM_AT_PED_BONE, killCam, victim.Handle, 24818, 0f, 0f, 0f, true);
            int r = Environment.TickCount;
            kcActive = true;
            kcVictim = victim.Handle;
            kcStartReal = r;
            kcLastReal = r;
            kcLastShotReal = r;
            kcLastInputReal = r;
            kcScale = killCamSpeed;
            kcShots = 0;
            kcDist = 3.2f;
            kcHeight = 0.6f;
            Vector3 off = camPos - victim.Position;
            kcAngle = (float)Math.Atan2(off.Y, off.X);
            Function.Call(Hash.SET_ENTITY_INVINCIBLE, me.Handle, true);
            Function.Call(Hash.SET_TIME_SCALE, kcScale);
            slowActive = true;
            lastSlowReal = r;
            Say("kill cam");
            return true;
        }

        StartSlowMo(killCamSpeed, killCamLengthMs, 0f);
        Say("kill cam");
        return true;
    }

    private static readonly int[] TargetBones = { 31086, 24818, 24818, 11816, 58271, 51826, 45509, 40269 };

    private void UpdateKillCam()
    {
        int r = Environment.TickCount;
        float dt = (r - kcLastReal) / 1000f;
        if (dt > 0.1f) dt = 0.1f;
        kcLastReal = r;

        Player player = Game.Player;
        Ped me = player.Character;
        Ped victim = Entity.FromHandle(kcVictim) as Ped;
        if (me == null || !me.Exists() || victim == null || !victim.Exists()) { EndSlowMo(); return; }

        // Take over the controls while the kill cam runs
        Function.Call(Hash.DISABLE_ALL_CONTROL_ACTIONS, 0);

        // B to leave
        if (Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, 0, 202) && r - kcStartReal > 300) { EndSlowMo(); return; }

        // Right stick: hold down = slower, hold up = faster, let go = back to the normal slow motion
        float stick = Function.Call<float>(Hash.GET_DISABLED_CONTROL_NORMAL, 0, 2); // up is negative
        float target = killCamSpeed;
        if (stick < -0.15f) target = killCamSpeed + (kcMaxSpeed - killCamSpeed) * Math.Min(1f, -stick);
        else if (stick > 0.15f) target = killCamSpeed - (killCamSpeed - kcMinSpeed) * Math.Min(1f, stick);
        if (Math.Abs(stick) > 0.15f) kcLastInputReal = r;

        // Ease towards the target speed so changes feel smooth
        float ease = Math.Min(1f, dt * 8f * kcStickRate);
        kcScale += (target - kcScale) * ease;
        Function.Call(Hash.SET_TIME_SCALE, kcScale);

        // RT to keep shooting
        bool firing = Function.Call<bool>(Hash.IS_DISABLED_CONTROL_PRESSED, 0, 24);
        int gap = (int)(kcFireGapMs / Math.Max(kcScale, 0.1f));
        if (firing && r - kcLastShotReal >= gap)
        {
            if (FireAtBody(me, victim)) { kcLastShotReal = r; kcLastInputReal = r; }
        }

        // Left stick: left/right swings the camera around the body, up/down raises or lowers it
        float lx = Function.Call<float>(Hash.GET_DISABLED_CONTROL_NORMAL, 0, 30);
        float ly = Function.Call<float>(Hash.GET_DISABLED_CONTROL_NORMAL, 0, 31); // up is negative
        if (Math.Abs(lx) > 0.15f) kcAngle -= lx * kcRotateSpeed * dt;
        if (kcStickHeight && Math.Abs(ly) > 0.15f)
        {
            kcHeight -= ly * 1.5f * dt;
            if (kcHeight < 0.1f) kcHeight = 0.1f;
            if (kcHeight > 2.5f) kcHeight = 2.5f;
        }

        kcAngle += kcOrbit * dt;
        Vector3 c = victim.Position;
        Function.Call(Hash.SET_CAM_COORD, killCam,
            c.X + (float)Math.Cos(kcAngle) * kcDist, c.Y + (float)Math.Sin(kcAngle) * kcDist, c.Z + kcHeight);

        if (kcHints)
        {
            Screen.ShowSubtitle(string.Format("~y~RT~w~ shoot   ~y~Right stick~w~ hold up/down for speed ({0:0.00}x)   ~y~B~w~ exit", kcScale), 100);
        }

        // 0 = never end by itself (only B ends it)
        bool idle = kcIdleEndMs > 0 && r - kcLastInputReal > kcIdleEndMs;
        bool tooLong = kcMaxMs > 0 && r - kcStartReal > kcMaxMs;
        if (idle || tooLong) EndSlowMo();
    }

    private bool FireAtBody(Ped me, Ped victim)
    {
        int weapon = Function.Call<int>(Hash.GET_SELECTED_PED_WEAPON, me.Handle);
        if (kcUseAmmo)
        {
            int ammo = Function.Call<int>(Hash.GET_AMMO_IN_PED_WEAPON, me.Handle, weapon);
            if (ammo <= 0) return false;
            Function.Call(Hash.SET_PED_AMMO, me.Handle, weapon, ammo - 1, false);
        }

        int bone = TargetBones[rng.Next(TargetBones.Length)];
        Vector3 to = Function.Call<Vector3>(Hash.GET_PED_BONE_COORDS, victim.Handle, bone, 0f, 0f, 0f);
        to += new Vector3((float)(rng.NextDouble() - 0.5) * 0.12f, (float)(rng.NextDouble() - 0.5) * 0.12f, (float)(rng.NextDouble() - 0.5) * 0.12f);
        Vector3 from = Function.Call<Vector3>(Hash.GET_PED_BONE_COORDS, me.Handle, 57005, 0f, 0f, 0f);

        // Start the bullet just short of the body so nothing in between blocks it
        Vector3 dir = to - from;
        dir.Normalize();
        Vector3 start = to - dir * 1.5f;

        Function.Call(Hash.SHOOT_SINGLE_BULLET_BETWEEN_COORDS, start.X, start.Y, start.Z, to.X, to.Y, to.Z,
            50, true, weapon, me.Handle, true, false, -1.0f);

        if (kcKick > 0f)
        {
            Vector3 f = dir * kcKick;
            Function.Call(Hash.APPLY_FORCE_TO_ENTITY, victim.Handle, 1, f.X, f.Y, f.Z, 0f, 0f, 0f, 0, false, true, true, false, true);
        }
        kcShots++;
        return true;
    }

    // ---------------- Main loop ----------------

    private void OnTick(object sender, EventArgs e)
    {
        try
        {
            TickBody();
        }
        catch (Exception ex)
        {
            // Never let one error stop the whole script; tidy up and keep going
            try { if (slowActive || kcActive || killCam != -1) EndSlowMo(); } catch (Exception) { }
            if (Environment.TickCount - lastErrorReal > 10000)
            {
                lastErrorReal = Environment.TickCount;
                Notification.Show("~r~IV Brawl error:~w~ " + ex.GetType().Name + " - " + ex.Message, false);
            }
        }
    }

    private void TickBody()
    {
        if (kcActive) { UpdateKillCam(); return; }
        UpdateSlowMo();
        if (!enabled) return;

        Player player = Game.Player;
        Ped me = player.Character;
        if (me == null || !me.Exists() || me.IsDead)
        {
            myPrevHealth = -1;
            if (slowActive) EndSlowMo();
            return;
        }

        if (!shownLoaded)
        {
            shownLoaded = true;
            Notification.Show("~y~IV Brawl~w~ loaded", false);
        }

        int now = Game.GameTime;
        int real = Environment.TickCount;

        if (Math.Abs(playerMeleeDamage - 1.0f) > 0.001f)
        {
            Function.Call(Hash.SET_PLAYER_MELEE_WEAPON_DAMAGE_MODIFIER, player.Handle, playerMeleeDamage, true);
        }

        bool iHaveGunOut = Function.Call<bool>(Hash.IS_PED_ARMED, me.Handle, 4);
        bool iHaveGunOrExplosive = Function.Call<bool>(Hash.IS_PED_ARMED, me.Handle, 6);
        bool someoneBrawlingNearMe = false;

        int myH = me.Health;
        bool iGotHurt = myPrevHealth >= 0 && myH < myPrevHealth;

        // ---- Fist fights (close range) ----
        Ped[] peds = World.GetNearbyPeds(me, scanRadius, new Model[0]);
        foreach (Ped ped in peds)
        {
            if (ped == null || !ped.Exists() || ped.IsPlayer || !ped.IsHuman) continue;
            int h = ped.Health;
            int handle = ped.Handle;

            int before;
            bool known = prevHealth.TryGetValue(handle, out before);
            prevHealth[handle] = h;

            if (ped.IsInVehicle()) continue;

            bool close = ped.IsInRange(me.Position, hitRange);
            bool punched = known && h < before && close && !iHaveGunOut && (me.IsInMeleeCombat || ped.HasBeenDamagedBy(me));

            if (ped.IsDead)
            {
                if (punched) TryKnockoutMoment(player); // punched them out for good
                continue;
            }

            if (close && ped.IsInMeleeCombat) someoneBrawlingNearMe = true;

            if (punched) ReactToPunch(ped, player, now);

            bool missionPed = Function.Call<bool>(Hash.IS_ENTITY_A_MISSION_ENTITY, handle);
            if (leaveMissionPedsAlone && missionPed) continue;
            HandleBehaviour(ped, me);
        }

        if (iGotHurt && someoneBrawlingNearMe && !me.IsInVehicle())
        {
            ReactToPlayerPunched(me, now);
        }
        myPrevHealth = myH;

        // ---- Gunfights: first hit on someone starts the slow-motion cam ----
        CheckFirstHit(player, me, iHaveGunOrExplosive);

        if (now - lastCleanup > 30000)
        {
            lastCleanup = now;
            prevHealth.Clear();
            lastHitEffect.Clear();
            madeBrave.Clear();
            gaveUpChecked.Clear();
        }
    }

    // Starts the slow-motion cam the first time your gun hits someone
    private void CheckFirstHit(Player player, Ped me, bool armed)
    {
        Ped[] peds = World.GetNearbyPeds(me, killCamRadius, new Model[0]);
        foreach (Ped ped in peds)
        {
            if (ped == null || !ped.Exists() || ped.IsPlayer || !ped.IsHuman) continue;
            int handle = ped.Handle;
            bool dead = ped.IsDead;

            if (!dead && !ped.HasBeenDamagedBy(me)) { seenAlive.Add(handle); continue; }
            if (hitTargets.Contains(handle)) continue;
            if (dead && !seenAlive.Contains(handle)) continue; // an old body, not a fresh hit
            if (!ped.HasBeenDamagedBy(me)) continue;

            hitTargets.Add(handle);
            if (!armed || !killCamOn) continue;

            killCount++;
            Debug("target hit (" + killCount + "/" + killsBetweenCams + ")");
            if (killsBetweenCams > 0 && killCount >= killsBetweenCams && rng.NextDouble() < killCamChance && TryKillCam(player, me, ped))
            {
                killCount = 0;
                break;
            }
        }

        if (hitTargets.Count > 500) hitTargets.Clear();
        if (seenAlive.Count > 500) seenAlive.Clear();
    }

    // ---------------- Fist fight reactions ----------------

    private float HealthFraction(Ped ped)
    {
        // Peds die at around 100 health in GTA V, so measure the part above that.
        float range = ped.MaxHealth - 100f;
        if (range <= 0f) return 1f;
        float f = (ped.Health - 100f) / range;
        if (f < 0f) f = 0f;
        if (f > 1f) f = 1f;
        return f;
    }

    private void Ragdoll(Ped ped, int ms, int type)
    {
        Function.Call(Hash.SET_PED_CAN_RAGDOLL, ped.Handle, true);
        Function.Call(Hash.SET_PED_TO_RAGDOLL, ped.Handle, ms, ms, type, false, false, false);
    }

    private void ReactToPunch(Ped ped, Player player, int now)
    {
        int last;
        if (lastHitEffect.TryGetValue(ped.Handle, out last) && now - last < npcCooldownMs) return;
        if (ped.IsRagdoll) return;

        float kd = knockdownChance + (1f - HealthFraction(ped)) * lowHealthKnockdownBonus;
        double roll = rng.NextDouble();

        if (roll < kd)
        {
            Ragdoll(ped, knockdownTimeMs, 0);
            lastHitEffect[ped.Handle] = now;
            Say("knockdown");
            TryKnockoutMoment(player);
        }
        else if (roll < kd + staggerChance)
        {
            Ragdoll(ped, staggerTimeMs, 2);
            lastHitEffect[ped.Handle] = now;
            Say("stagger");
        }
    }

    private void ReactToPlayerPunched(Ped me, int now)
    {
        if (me.IsRagdoll || now - lastPlayerEffect < playerCooldownMs) return;

        double roll = rng.NextDouble();
        if (roll < playerKnockdownChance)
        {
            Ragdoll(me, 1800, 0);
            lastPlayerEffect = now;
            Say("you got knocked down");
        }
        else if (roll < playerKnockdownChance + playerStaggerChance)
        {
            Ragdoll(me, 600, 2);
            lastPlayerEffect = now;
            Say("you staggered");
        }
    }

    private void HandleBehaviour(Ped ped, Ped me)
    {
        if (!ped.IsInMeleeCombat) return;
        if (!Function.Call<bool>(Hash.IS_PED_IN_COMBAT, ped.Handle, me.Handle)) return;

        if (braveNpcs && !madeBrave.Contains(ped.Handle))
        {
            madeBrave.Add(ped.Handle);
            Function.Call(Hash.SET_PED_COMBAT_ATTRIBUTES, ped.Handle, 46, true); // always fight
            Function.Call(Hash.SET_PED_COMBAT_ATTRIBUTES, ped.Handle, 5, true);  // fight even if unarmed
            Function.Call(Hash.SET_PED_FLEE_ATTRIBUTES, ped.Handle, 0, false);
        }

        if (giveUpChance > 0f && !gaveUpChecked.Contains(ped.Handle) && HealthFraction(ped) < giveUpHealth)
        {
            gaveUpChecked.Add(ped.Handle);
            if (rng.NextDouble() < giveUpChance)
            {
                Function.Call(Hash.SET_PED_COMBAT_ATTRIBUTES, ped.Handle, 46, false);
                Function.Call(Hash.TASK_SMART_FLEE_PED, ped.Handle, me.Handle, 100f, -1, false, false);
                Say("they've had enough");
            }
        }
    }
}

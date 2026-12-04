using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
[Singleton]
public class AntiCheatSwitchSingletonComponent : BaseComponent
{
	public float DamageDelayDuration = 0.3f;

	public float SuspicionCooldown = 10f;

	public float KickCheckWindow = 60f;

	public int MaxCheatReportsToKick = 10;

	public List<bool> SwitchList = new List<bool>(6);

	private bool _enableAnticheatCheckTimer = true;

	public bool ENABLE_ANTICHEAT_CHECK_GM
	{
		get
		{
			return SwitchList[1];
		}
		set
		{
			SwitchList[1] = value;
		}
	}

	public bool ENABLE_ANTICHEAT_CHECKSUCCESS_KILLPLAYER
	{
		get
		{
			if (SwitchList[5])
			{
				return ENABLE_ANTICHEAT_CHECK_GM;
			}
			return false;
		}
		set
		{
			SwitchList[5] = value;
		}
	}

	public bool ENABLE_ANTICHEAT_CHECK_WEAPON
	{
		get
		{
			if (SwitchList[2])
			{
				return ENABLE_ANTICHEAT_CHECK_GM;
			}
			return false;
		}
		set
		{
			SwitchList[2] = value;
		}
	}

	public bool ENABLE_ANTICHEAT_CHECK_VELOCITY
	{
		get
		{
			if (SwitchList[3])
			{
				return ENABLE_ANTICHEAT_CHECK_GM;
			}
			return false;
		}
		set
		{
			SwitchList[3] = value;
		}
	}

	public bool ENABLE_ANTICHEAT_CHECK_TIMER
	{
		get
		{
			if (SwitchList[4])
			{
				return ENABLE_ANTICHEAT_CHECK_GM;
			}
			return false;
		}
		set
		{
			SwitchList[4] = value;
		}
	}

	public bool CHEAT_CLIENTONLY(World attachedWorld)
	{
		if (!attachedWorld.IsRunningDedicatedServer())
		{
			return !attachedWorld.IsStandalone;
		}
		return false;
	}

	public AntiCheatSwitchSingletonComponent()
	{
		for (int i = 0; i < 6; i++)
		{
			SwitchList.Add(item: true);
		}
	}

	public override void OnReset()
	{
		for (int i = 0; i < SwitchList.Count; i++)
		{
			SwitchList[i] = true;
		}
	}
}

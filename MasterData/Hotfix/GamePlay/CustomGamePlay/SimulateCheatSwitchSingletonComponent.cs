using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
[Singleton]
public class SimulateCheatSwitchSingletonComponent : BaseComponent
{
	private bool ENABLE_ANTICHEAT_GM = true;

	private bool _enableAnticheatSkillCd;

	private bool _enableAnticheatTimer;

	private bool _enableAnticheatWeapon;

	private bool _enableAntiCheatWeaponClip;

	public bool ENABLE_ANTICHEAT_SKILLCD
	{
		get
		{
			return false;
		}
		set
		{
			_enableAnticheatSkillCd = value;
		}
	}

	public bool ENABLE_ANTICHEAT_TIMER
	{
		get
		{
			return false;
		}
		set
		{
			_enableAnticheatTimer = value;
		}
	}

	public bool ENABLE_ANTICHEAT_WEAPON
	{
		get
		{
			return false;
		}
		set
		{
			_enableAnticheatWeapon = value;
		}
	}

	public bool ENABLE_ANTICHEAT_WEAPON_CLIP
	{
		get
		{
			return false;
		}
		set
		{
			_enableAntiCheatWeaponClip = value;
		}
	}

	public override void OnReset()
	{
		ENABLE_ANTICHEAT_SKILLCD = false;
		ENABLE_ANTICHEAT_TIMER = false;
		ENABLE_ANTICHEAT_WEAPON = false;
		ENABLE_ANTICHEAT_WEAPON_CLIP = false;
	}
}

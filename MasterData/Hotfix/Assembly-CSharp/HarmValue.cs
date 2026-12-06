using GameLogic.Helper;

public struct HarmValue
{
	public static HarmValue Default = new HarmValue(-1, 0, 1, 0, 0, 0, 0, in_physicCritical: false, in_fireCritical: false, in_thunderCritical: false, in_iceCritical: false, in_windCritical: false, 0, 0, 0);

	public int ShieldHarm;

	public int AttackerAttackType;

	public bool Show;

	public int ElementReactionType;

	public float BuffBonus;

	public bool IsWeak;

	public int SpecialHarmType;

	public int Physic { get; private set; }

	public int Fire { get; private set; }

	public int Thunder { get; private set; }

	public int Ice { get; private set; }

	public int Wind { get; private set; }

	public int BuffThunder { get; private set; }

	public bool PhysicCritical { get; private set; }

	public bool FireCritical { get; private set; }

	public bool ThunderCritical { get; private set; }

	public bool IceCritical { get; private set; }

	public bool WindCritical { get; private set; }

	public int Harm => (Physic + Fire + Thunder + Ice + Wind + BuffThunder).Multi(BuffBonus);

	public bool Critical
	{
		get
		{
			if (!PhysicCritical && !FireCritical && !ThunderCritical && !IceCritical)
			{
				return WindCritical;
			}
			return true;
		}
	}

	public HarmValue(int in_elementReactionType, int in_attackerAttackType, int in_physic, int in_fire, int in_thunder, int in_ice, int in_wind, bool in_physicCritical, bool in_fireCritical, bool in_thunderCritical, bool in_iceCritical, bool in_windCritical, int in_shieldHarm, int in_buffThunder, int in_specialHarmType)
	{
		AttackerAttackType = in_attackerAttackType;
		Physic = in_physic;
		Fire = in_fire;
		Thunder = in_thunder;
		Ice = in_ice;
		Wind = in_wind;
		PhysicCritical = in_physicCritical;
		FireCritical = in_fireCritical;
		ThunderCritical = in_thunderCritical;
		IceCritical = in_iceCritical;
		WindCritical = in_windCritical;
		ShieldHarm = in_shieldHarm;
		BuffThunder = in_buffThunder;
		Show = true;
		ElementReactionType = in_elementReactionType;
		BuffBonus = 1f;
		IsWeak = false;
		SpecialHarmType = in_specialHarmType;
	}

	public HarmValue(int in_physic, bool in_physicCritical)
	{
		AttackerAttackType = 0;
		Physic = in_physic;
		Fire = 0;
		Thunder = 0;
		Ice = 0;
		Wind = 0;
		PhysicCritical = in_physicCritical;
		FireCritical = false;
		ThunderCritical = false;
		IceCritical = false;
		WindCritical = false;
		ShieldHarm = 0;
		BuffThunder = 0;
		Show = true;
		ElementReactionType = -1;
		BuffBonus = 1f;
		IsWeak = false;
		SpecialHarmType = 0;
	}

	public HarmValue(HarmValue harmValue)
	{
		AttackerAttackType = harmValue.AttackerAttackType;
		Physic = harmValue.Physic;
		Fire = harmValue.Fire;
		Thunder = harmValue.Thunder;
		Ice = harmValue.Ice;
		Wind = harmValue.Wind;
		PhysicCritical = harmValue.PhysicCritical;
		FireCritical = harmValue.FireCritical;
		ThunderCritical = harmValue.ThunderCritical;
		IceCritical = harmValue.IceCritical;
		WindCritical = harmValue.WindCritical;
		ShieldHarm = harmValue.ShieldHarm;
		BuffThunder = 0;
		Show = harmValue.Show;
		ElementReactionType = harmValue.ElementReactionType;
		BuffBonus = harmValue.BuffBonus;
		IsWeak = harmValue.IsWeak;
		SpecialHarmType = harmValue.SpecialHarmType;
	}
}

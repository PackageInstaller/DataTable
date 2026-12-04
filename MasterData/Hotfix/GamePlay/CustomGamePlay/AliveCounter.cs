namespace CustomGamePlay;

public struct AliveCounter
{
	public uint AttackRoleMonsterID;

	public uint CasualtyRoleMonsterID;

	public EDamageEntityType AttackEntityType;

	public EDamageEntityType DamageEntityType;

	public uint AttackEntityID;

	public uint CasualtyEntityID;

	public int LifeCount;

	public uint CommandFrame;

	public float Counter;

	public EDamageWay DamageWay;

	public BDSource BDSource;

	public long Param;

	public uint HatredEntityID;

	public float DamageHealth;

	public float DamageArmor;

	public AliveCounter()
	{
		DamageWay = EDamageWay.None;
		BDSource = default;
		AttackRoleMonsterID = 0u;
		CasualtyRoleMonsterID = 0u;
		AttackEntityType = EDamageEntityType.None;
		DamageEntityType = EDamageEntityType.None;
		AttackEntityID = 0u;
		CasualtyEntityID = 0u;
		LifeCount = 0;
		CommandFrame = 0u;
		Counter = 0f;
		Param = 0L;
		HatredEntityID = 0u;
		DamageHealth = 0f;
		DamageArmor = 0f;
	}

	public AliveCounter(AliveCounter other)
	{
		AttackRoleMonsterID = 0u;
		CasualtyRoleMonsterID = 0u;
		AttackEntityType = EDamageEntityType.None;
		DamageEntityType = EDamageEntityType.None;
		AttackEntityID = 0u;
		CasualtyEntityID = 0u;
		LifeCount = 0;
		CommandFrame = 0u;
		Counter = 0f;
		Param = 0L;
		HatredEntityID = 0u;
		DamageHealth = 0f;
		DamageArmor = 0f;
		AttackRoleMonsterID = other.AttackRoleMonsterID;
		CasualtyRoleMonsterID = other.CasualtyRoleMonsterID;
		AttackEntityID = other.AttackEntityID;
		CasualtyEntityID = other.CasualtyEntityID;
		DamageEntityType = other.DamageEntityType;
		LifeCount = other.LifeCount;
		CommandFrame = other.CommandFrame;
		Counter = other.Counter;
		DamageWay = other.DamageWay;
		BDSource = other.BDSource;
		Param = other.Param;
		HatredEntityID = other.HatredEntityID;
		AttackEntityType = other.AttackEntityType;
		DamageHealth = other.DamageHealth;
		DamageArmor = other.DamageArmor;
	}
}

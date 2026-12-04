namespace CustomGamePlay;

public struct HealCounter
{
	public uint CasterEntityId;

	public uint TargetEntityId;

	public uint OriginalSenderId;

	public float HealArmorNum;

	public float HealHealthNum;

	public float RealHealArmorNum;

	public float RealHealHpNum;

	public uint CommandFrame;

	public HealCounter()
	{
		CasterEntityId = 0u;
		TargetEntityId = 0u;
		OriginalSenderId = 0u;
		HealArmorNum = 0f;
		HealHealthNum = 0f;
		RealHealArmorNum = 0f;
		RealHealHpNum = 0f;
		CommandFrame = 0u;
	}

	public HealCounter(HealCounter other)
	{
		CasterEntityId = other.CasterEntityId;
		TargetEntityId = other.TargetEntityId;
		OriginalSenderId = other.OriginalSenderId;
		HealArmorNum = other.HealArmorNum;
		HealHealthNum = other.HealHealthNum;
		RealHealArmorNum = other.RealHealArmorNum;
		RealHealHpNum = other.RealHealHpNum;
		CommandFrame = other.CommandFrame;
	}
}

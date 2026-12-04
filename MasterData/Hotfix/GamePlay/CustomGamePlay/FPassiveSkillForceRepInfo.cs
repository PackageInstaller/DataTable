using CSnapCheat;

namespace CustomGamePlay;

public struct FPassiveSkillForceRepInfo
{
	public int passiveSkillConfigID;

	public float Duration;

	public float TickTimeHandle;

	public int Stack;

	public int ticked;

	public uint mEntityBelongTo;

	public uint mEntityFrom;

	public bool m_IsActive;

	public bool m_IsPause;

	public float m_lastTime;

	public BDSource BDSource;

	public ObscuredInt RankFactorThousand;
}

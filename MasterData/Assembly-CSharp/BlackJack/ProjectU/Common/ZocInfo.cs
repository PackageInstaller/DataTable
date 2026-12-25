namespace BlackJack.ProjectU.Common;

public class ZocInfo
{
	public int m_zocCfgId;

	public BattleActorBase m_zocSrcActor;

	public ActorBufBase m_zocSrcBuf;

	public ZocInfo(int p1, BattleActorBase p2, ActorBufBase p3)
	{
		m_zocCfgId = p1;
		m_zocSrcActor = p2;
		m_zocSrcBuf = p3;
	}
}

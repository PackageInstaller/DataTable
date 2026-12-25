using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompPushBase : GamePlayerCompBase, IGamePlayerCompPushBase, IGamePlayerComp, IGamePlayerPushBase
{
	protected IPushDataContainerBase m_dcBase;

	protected GamePlayerCompPushBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Push";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024erd();
		return true;
	}

	public virtual bool _0024myD(bool p1, SystemPushType p2, out int p3)
	{
		if (p2 <= SystemPushType.SystemPushType_InvalidEnum || p2 >= SystemPushType.SystemPushType_Max)
		{
			p3 = 6802;
			return false;
		}
		p3 = 0;
		if (!p1)
		{
			return m_dcBase._0024xFE(p2);
		}
		return m_dcBase._0024WFE(p2);
	}
}

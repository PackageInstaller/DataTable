using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompPushBase : GamePlayerCompBase, IGamePlayerCompPushBase, IGamePlayerComp, IGamePlayerPushBase
{
	protected IPushDataContainerBase m_dcBase;

	protected GamePlayerCompPushBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_dcBase = _0024fQB()._0024cqd();
		return true;
	}

	public virtual bool _0024kxD(bool _1, SystemPushType _1, out int _1)
	{
		if (_1 <= SystemPushType.SystemPushType_InvalidEnum || _1 >= SystemPushType.SystemPushType_Max)
		{
			_1 = 6802;
			return false;
		}
		_1 = 0;
		if (!_1)
		{
			return m_dcBase._0024GEE(_1);
		}
		return m_dcBase._0024gEE(_1);
	}
}

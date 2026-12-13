namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCharSimpleInfoBase : GamePlayerCompBase, IGamePlayerCompCharSimpleInfoBase, IGamePlayerComp, IGamePlayerCharSimpleInfoBase
{
	protected ICharSimpleInfoDataContainerBase m_dcBase;

	protected GamePlayerCompCharSimpleInfoBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "CharSimpleInfo";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024Gqd();
		return true;
	}
}

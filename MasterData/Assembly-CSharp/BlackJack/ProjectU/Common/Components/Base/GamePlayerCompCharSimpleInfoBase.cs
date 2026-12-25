namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCharSimpleInfoBase : GamePlayerCompBase, IGamePlayerCompCharSimpleInfoBase, IGamePlayerComp, IGamePlayerCharSimpleInfoBase
{
	protected ICharSimpleInfoDataContainerBase m_dcBase;

	protected GamePlayerCompCharSimpleInfoBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024Ird();
		return true;
	}
}

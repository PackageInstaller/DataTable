using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SouShenDataContainer : SouShenDataContainerBase, ISouShenDataContainer, ISouShenDataContainerBase
{
	private SouShenDataSection _0024Kgb;

	public override void _0024gfD(SouShenDataSectionBase _1)
	{
		base._0024gfD(_1);
		_0024Kgb = _1 as SouShenDataSection;
	}

	public void _0024efD(int _1)
	{
		_0024Kgb.GuildHallInfo.DLCTime = new SouShenTimeInfo(_1);
	}

	public void _0024EfD(SouShenCardGroupInfo _1)
	{
		_0024Kgb.GuildHallInfo.CardGroups.set_Item(_1.GroupId, _1);
	}

	public bool _0024ffD(int _1, out SouShenExploreClientData _1)
	{
		return _0024Kgb.ExploreClientDatas.TryGetValue(_1, out _1);
	}

	public void _0024FfD(SouShenCardPoolInfo _1)
	{
		if (_1 != null)
		{
			_0024Kgb.SelectCardInfo.CardPools.set_Item(_1.Id, _1);
		}
	}
}

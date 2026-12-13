using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SouShenDataContainer : SouShenDataContainerBase, ISouShenDataContainer, ISouShenDataContainerBase
{
	private SouShenDataSection _0024Meb;

	public override void _0024IaD(SouShenDataSectionBase _1)
	{
		base._0024IaD(_1);
		_0024Meb = _1 as SouShenDataSection;
	}

	public void _0024GaD(int _1)
	{
		_0024Meb.GuildHallInfo.DLCTime = new SouShenTimeInfo(_1);
	}

	public void _0024haD(SouShenCardGroupInfo _1)
	{
		_0024Meb.GuildHallInfo.CardGroups.set_Item(_1.GroupId, _1);
	}

	public bool _0024HaD(int _1, out SouShenExploreClientData _1)
	{
		return _0024Meb.ExploreClientDatas.TryGetValue(_1, out _1);
	}

	public void _0024iaD(SouShenCardPoolInfo _1)
	{
		if (_1 != null)
		{
			_0024Meb.SelectCardInfo.CardPools.set_Item(_1.Id, _1);
		}
	}
}

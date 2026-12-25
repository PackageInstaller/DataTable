using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SouShenDataContainer : SouShenDataContainerBase, ISouShenDataContainer, ISouShenDataContainerBase
{
	private SouShenDataSection _0024iGb;

	public override void _0024igD(SouShenDataSectionBase p1)
	{
		base._0024igD(p1);
		_0024iGb = p1 as SouShenDataSection;
	}

	public void _0024ggD(int p1)
	{
		_0024iGb.GuildHallInfo.DLCTime = new SouShenTimeInfo(p1);
	}

	public void _0024GgD(SouShenCardGroupInfo p1)
	{
		_0024iGb.GuildHallInfo.CardGroups.set_Item(p1.GroupId, p1);
	}

	public bool _0024hgD(int p1, out SouShenExploreClientData p2)
	{
		return _0024iGb.ExploreClientDatas.TryGetValue(p1, out p2);
	}

	public void _0024HgD(SouShenCardPoolInfo p1)
	{
		if (p1 != null)
		{
			_0024iGb.SelectCardInfo.CardPools.set_Item(p1.Id, p1);
		}
	}
}

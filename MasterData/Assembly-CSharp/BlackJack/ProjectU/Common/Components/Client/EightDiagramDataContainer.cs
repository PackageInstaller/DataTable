using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class EightDiagramDataContainer : EightDiagramDataContainerBase, IEightDiagramDataContainer, IEightDiagramDataContainerBase
{
	private EightDiagramDataSection _0024WDb;

	public override void _0024IZd(EightDiagramDataSectionBase _1)
	{
		base._0024IZd(_1);
		_0024WDb = _1 as EightDiagramDataSection;
	}

	public EightDiagramFightRecord _0024HZd(int _1)
	{
		_0024WDb.m_fightRecords.TryGetValue(_1, out var value);
		return value;
	}

	public EightDiagramRewardInfo _0024iZd(int _1)
	{
		_0024WDb.m_rewardInfos.TryGetValue(_1, out var value);
		return value;
	}
}

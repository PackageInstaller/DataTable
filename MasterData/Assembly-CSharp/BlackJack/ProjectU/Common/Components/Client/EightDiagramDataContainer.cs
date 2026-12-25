using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class EightDiagramDataContainer : EightDiagramDataContainerBase, IEightDiagramDataContainer, IEightDiagramDataContainerBase
{
	private EightDiagramDataSection _0024sgb;

	public override void _0024iFD(EightDiagramDataSectionBase p1)
	{
		base._0024iFD(p1);
		_0024sgb = p1 as EightDiagramDataSection;
	}

	public EightDiagramFightRecord _0024hFD(int p1)
	{
		_0024sgb.m_fightRecords.TryGetValue(p1, out var value);
		return value;
	}

	public EightDiagramRewardInfo _0024HFD(int p1)
	{
		_0024sgb.m_rewardInfos.TryGetValue(p1, out var value);
		return value;
	}
}

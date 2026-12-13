using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class EightDiagramDataContainer : EightDiagramDataContainerBase, IEightDiagramDataContainer, IEightDiagramDataContainerBase
{
	private EightDiagramDataSection _0024UFb;

	public override void _0024gED(EightDiagramDataSectionBase _1)
	{
		base._0024gED(_1);
		_0024UFb = _1 as EightDiagramDataSection;
	}

	public EightDiagramFightRecord _0024fED(int _1)
	{
		_0024UFb.m_fightRecords.TryGetValue(_1, out var value);
		return value;
	}

	public EightDiagramRewardInfo _0024FED(int _1)
	{
		_0024UFb.m_rewardInfos.TryGetValue(_1, out var value);
		return value;
	}
}

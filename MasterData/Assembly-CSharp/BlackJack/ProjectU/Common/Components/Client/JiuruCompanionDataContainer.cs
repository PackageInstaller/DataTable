using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class JiuruCompanionDataContainer : JiuruCompanionDataContainerBase, IJiuruCompanionDataContainer, IJiuruCompanionDataContainerBase
{
	private JiuruCompanionDataSection _0024bgb;

	public override void _0024QED(JiuruCompanionDataSectionBase _1)
	{
		base._0024QED(_1);
		_0024bgb = _1 as JiuruCompanionDataSection;
	}

	public HashSet<int> _0024pED()
	{
		return _0024bgb.m_finishedGrades;
	}

	public Dictionary<int, JiuruCompanionEnterInfo> _0024PED()
	{
		return _0024bgb.m_usedEnterInfos;
	}

	public HashSet<int> _0024qED()
	{
		return _0024bgb.m_rewardedDifficulties;
	}
}

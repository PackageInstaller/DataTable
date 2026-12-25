using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class JiuruCompanionDataContainer : JiuruCompanionDataContainerBase, IJiuruCompanionDataContainer, IJiuruCompanionDataContainerBase
{
	private JiuruCompanionDataSection _0024Ygb;

	public override void _0024SFD(JiuruCompanionDataSectionBase p1)
	{
		base._0024SFD(p1);
		_0024Ygb = p1 as JiuruCompanionDataSection;
	}

	public HashSet<int> _0024rFD()
	{
		return _0024Ygb.m_finishedGrades;
	}

	public Dictionary<int, JiuruCompanionEnterInfo> _0024RFD()
	{
		return _0024Ygb.m_usedEnterInfos;
	}

	public HashSet<int> _0024sFD()
	{
		return _0024Ygb.m_rewardedDifficulties;
	}
}

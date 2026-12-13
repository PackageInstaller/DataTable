using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class JiuruCompanionDataContainer : JiuruCompanionDataContainerBase, IJiuruCompanionDataContainer, IJiuruCompanionDataContainerBase
{
	private JiuruCompanionDataSection _0024deb;

	public override void _0024tZd(JiuruCompanionDataSectionBase _1)
	{
		base._0024tZd(_1);
		_0024deb = _1 as JiuruCompanionDataSection;
	}

	public HashSet<int> _0024RZd()
	{
		return _0024deb.m_finishedGrades;
	}

	public Dictionary<int, JiuruCompanionEnterInfo> _0024sZd()
	{
		return _0024deb.m_usedEnterInfos;
	}

	public HashSet<int> _0024SZd()
	{
		return _0024deb.m_rewardedDifficulties;
	}
}

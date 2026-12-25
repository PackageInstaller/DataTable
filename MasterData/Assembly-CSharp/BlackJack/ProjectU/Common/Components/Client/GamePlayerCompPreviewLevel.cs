using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompPreviewLevel : GamePlayerCompPreviewLevelBase, IGamePlayerCompPreviewLevel, IGamePlayerCompPreviewLevelBase, IGamePlayerComp, IGamePlayerPreviewLevelBase, IGamePlayerPreviewLevel
{
	private IGamePlayerCompBattle _0024fEb;

	private IGamePlayerCompBag _0024FEb;

	private IPreviewLevelDataContainer _0024gEb;

	public GamePlayerCompPreviewLevel(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024fEb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		_0024FEb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024gEb = _0024NrB()._0024jRd() as IPreviewLevelDataContainer;
		return true;
	}

	public void _0024haD(int p1, int p2)
	{
		_0024Jfc(p1, p2);
	}

	public PreviewLevelBattleFinishInterfaceInfo _0024HaD(int p1, int p2, BattleRecord p3, bool p4, List<int> p5, List<BagItem> p6, List<BagItem> p7)
	{
		PreviewLevelBattleFinishInterfaceInfo previewLevelBattleFinishInterfaceInfo = new PreviewLevelBattleFinishInterfaceInfo
		{
			CardPoolId = p1,
			LevelId = p2,
			IsWin = p4
		};
		previewLevelBattleFinishInterfaceInfo.GainAchievements.AddRange(p5);
		if (p6 != null)
		{
			previewLevelBattleFinishInterfaceInfo.CompletedRewards.AddRange(p6);
		}
		if (p7 != null)
		{
			previewLevelBattleFinishInterfaceInfo.AchievementRewards.AddRange(p7);
		}
		if (p3 != null && p3.m_battleState > 4)
		{
			_0024kfc(p1, p2, p4, p5, p3, _0024fEb._0024QUd()._0024Sfb());
			if (p6 != null && p6.Count > 0)
			{
				_0024FEb._0024Rud(p6);
			}
			if (p7 != null && p7.Count > 0)
			{
				_0024FEb._0024Rud(p7);
			}
		}
		return previewLevelBattleFinishInterfaceInfo;
	}
}

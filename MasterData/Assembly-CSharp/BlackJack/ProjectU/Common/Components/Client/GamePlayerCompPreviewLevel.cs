using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompPreviewLevel : GamePlayerCompPreviewLevelBase, IGamePlayerCompPreviewLevel, IGamePlayerCompPreviewLevelBase, IGamePlayerComp, IGamePlayerPreviewLevelBase, IGamePlayerPreviewLevel
{
	private IGamePlayerCompBattle _0024lcb;

	private IGamePlayerCompBag _0024Lcb;

	private IPreviewLevelDataContainer _0024mcb;

	public GamePlayerCompPreviewLevel(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024lcb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		_0024Lcb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024mcb = _0024kPB()._0024emd() as IPreviewLevelDataContainer;
		return true;
	}

	public void _0024vud(int _1, int _1)
	{
		_0024wBc(_1, _1);
	}

	public PreviewLevelBattleFinishInterfaceInfo _0024Vud(int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, List<BagItem> _1)
	{
		PreviewLevelBattleFinishInterfaceInfo previewLevelBattleFinishInterfaceInfo = new PreviewLevelBattleFinishInterfaceInfo
		{
			CardPoolId = _1,
			LevelId = _1,
			IsWin = _1
		};
		previewLevelBattleFinishInterfaceInfo.GainAchievements.AddRange(_1);
		if (_1 != null)
		{
			previewLevelBattleFinishInterfaceInfo.CompletedRewards.AddRange(_1);
		}
		if (_1 != null)
		{
			previewLevelBattleFinishInterfaceInfo.AchievementRewards.AddRange(_1);
		}
		if (_1 != null && _1.m_battleState > 4)
		{
			_0024WBc(_1, _1, _1, _1, _1, _0024lcb._0024Kpd()._0024lEb());
			if (_1 != null && _1.Count > 0)
			{
				_0024Lcb._0024LOd(_1);
			}
			if (_1 != null && _1.Count > 0)
			{
				_0024Lcb._0024LOd(_1);
			}
		}
		return previewLevelBattleFinishInterfaceInfo;
	}
}

using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompPreviewLevel : GamePlayerCompPreviewLevelBase, IGamePlayerCompPreviewLevel, IGamePlayerCompPreviewLevelBase, IGamePlayerComp, IGamePlayerPreviewLevelBase, IGamePlayerPreviewLevel
{
	private IGamePlayerCompBattle _0024Heb;

	private IGamePlayerCompBag _0024ieb;

	private IPreviewLevelDataContainer _0024Ieb;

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
		_0024Heb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		_0024ieb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024Ieb = _0024fQB()._0024hQd() as IPreviewLevelDataContainer;
		return true;
	}

	public void _0024fzd(int _1, int _1)
	{
		_0024Vec(_1, _1);
	}

	public PreviewLevelBattleFinishInterfaceInfo _0024Fzd(int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, List<BagItem> _1)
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
			_0024wec(_1, _1, _1, _1, _1, _0024Heb._0024OTd()._0024MEb());
			if (_1 != null && _1.Count > 0)
			{
				_0024ieb._0024Ptd(_1);
			}
			if (_1 != null && _1.Count > 0)
			{
				_0024ieb._0024Ptd(_1);
			}
		}
		return previewLevelBattleFinishInterfaceInfo;
	}
}

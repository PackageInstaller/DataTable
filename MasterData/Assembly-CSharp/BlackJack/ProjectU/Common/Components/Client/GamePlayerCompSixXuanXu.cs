using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSixXuanXu : GamePlayerCompSixXuanXuBase, IGamePlayerCompSixXuanXu, IGamePlayerCompSixXuanXuBase, IGamePlayerComp, IGamePlayerSixXuanXuBase, IGamePlayerSixXuanXu
{
	private ISixXuanXuDataContainer _0024Kfb;

	private IGamePlayerCompBattle _0024lfb;

	private IGamePlayerCompBag _0024Lfb;

	public GamePlayerCompSixXuanXu(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Kfb = _0024NrB()._0024XRd() as ISixXuanXuDataContainer;
		_0024lfb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		_0024Lfb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024BcD(int p1, IEnumerable<int> p2)
	{
		if (_0024Kfb._0024MIE(p1) != null)
		{
			_0024Kfb._0024TIE(p1, p2);
			_0024gjc(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuEquipTalismans, p1, _0024Kfb._0024tIE(p1).Count, 0);
		}
	}

	public void _0024ccD(int p1, int p2, int p3)
	{
		if (_0024Kfb._0024MIE(p1) != null)
		{
			_0024ZIc(p1, p2);
			_0024lfb._0024MKd(p3);
		}
	}

	public void _0024CcD(SixXuanXuBattleFinishResult p1, BattleRecord p2, BattleResultStatInfo p3)
	{
		if (p1 == null)
		{
			return;
		}
		try
		{
			if (p1.ErrCode == 0 && _0024Kfb._0024MIE(p1.EntryId) != null)
			{
				if (p1.Rewards != null)
				{
					_0024Lfb._0024Rud(p1.Rewards);
				}
				_0024Kfb._0024sIE(p1.EntryId, p1.UnlockedTalismanIds);
				_0024Kfb._0024UIE(p1.EntryId, p1.ClaimedDamageRewardStageIds);
				_0024Kfb._0024vIE(p1.EntryId, p1.RankScore);
				_0024Kfb._0024RIE(p1.EntryId, p1.UpdatedLevelRecord);
				ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(p1.LevelId);
				if (configDataSixXuanXuLevelInfo != null)
				{
					_0024fjc(configDataSixXuanXuLevelInfo, p3);
					_0024vJB(p1, configDataSixXuanXuLevelInfo);
					_0024Ajc(BattleType.BattleType_SixXuanXu, p2, p3, p1.EntryId, p1.LevelId);
				}
			}
		}
		finally
		{
			if (_0024ajc(p1.EntryId, p1.LevelId))
			{
				_0024lfb._0024rKd();
			}
		}
	}

	public void _0024dcD(int p1, int p2)
	{
		if (_0024Kfb._0024MIE(p1) != null)
		{
			_0024Kfb._0024rIE(p1, p2);
		}
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024DcD()
	{
		return _0024Kfb._0024fgD();
	}

	private void _0024vJB(SixXuanXuBattleFinishResult p1, ConfigDataSixXuanXuLevelInfo p2)
	{
		if (p1 != null && p2 != null && p1.UpdatedLevelRecord != null && p1.UpdatedLevelRecord.Completed)
		{
			_0024gjc(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuLevelPass, p1.EntryId, 1, p1.LevelId);
			if (_0024Cjc(p2))
			{
				_0024gjc(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge, p1.EntryId, p1.RankScore, p1.LevelId);
			}
			if (_0024djc(p2))
			{
				_0024gjc(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements, p1.EntryId, _0024Fjc(p1.EntryId), p1.LevelId);
			}
		}
	}
}

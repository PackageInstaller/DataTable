using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSixXuanXu : GamePlayerCompSixXuanXuBase, IGamePlayerCompSixXuanXu, IGamePlayerCompSixXuanXuBase, IGamePlayerComp, IGamePlayerSixXuanXuBase, IGamePlayerSixXuanXu
{
	private ISixXuanXuDataContainer _0024nEb;

	private IGamePlayerCompBattle _0024NEb;

	private IGamePlayerCompBag _0024oEb;

	public GamePlayerCompSixXuanXu(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024nEb = _0024fQB()._0024VQd() as ISixXuanXuDataContainer;
		_0024NEb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		_0024oEb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024ZAD(int _1, IEnumerable<int> _1)
	{
		if (_0024nEb._0024whE(_1) != null)
		{
			_0024nEb._0024dHE(_1, _1);
			_0024sic(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuEquipTalismans, _1, _0024nEb._0024CHE(_1).Count, 0);
		}
	}

	public void _0024abD(int _1, int _1, int _1)
	{
		if (_0024nEb._0024whE(_1) != null)
		{
			_0024Lic(_1, _1);
			_0024NEb._0024KJd(_1);
		}
	}

	public void _0024AbD(SixXuanXuBattleFinishResult _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		try
		{
			if (_1.ErrCode == 0 && _0024nEb._0024whE(_1.EntryId) != null)
			{
				if (_1.Rewards != null)
				{
					_0024oEb._0024Ptd(_1.Rewards);
				}
				_0024nEb._0024BHE(_1.EntryId, _1.UnlockedTalismanIds);
				_0024nEb._0024eHE(_1.EntryId, _1.ClaimedDamageRewardStageIds);
				_0024nEb._0024EHE(_1.EntryId, _1.RankScore);
				_0024nEb._0024bHE(_1.EntryId, _1.UpdatedLevelRecord);
				ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1.LevelId);
				if (configDataSixXuanXuLevelInfo != null)
				{
					_0024ric(configDataSixXuanXuLevelInfo, _1);
					_0024MjB(_1, configDataSixXuanXuLevelInfo);
					_0024Mic(BattleType.BattleType_SixXuanXu, _1, _1, _1.EntryId, _1.LevelId);
				}
			}
		}
		finally
		{
			if (_0024mic(_1.EntryId, _1.LevelId))
			{
				_0024NEb._0024pJd();
			}
		}
	}

	public void _0024bbD(int _1, int _1)
	{
		if (_0024nEb._0024whE(_1) != null)
		{
			_0024nEb._0024AHE(_1, _1);
		}
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024BbD()
	{
		return _0024nEb._0024dfD();
	}

	private void _0024MjB(SixXuanXuBattleFinishResult _1, ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 != null && _1 != null && _1.UpdatedLevelRecord != null && _1.UpdatedLevelRecord.Completed)
		{
			_0024sic(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuLevelPass, _1.EntryId, 1, _1.LevelId);
			if (_0024Oic(_1))
			{
				_0024sic(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge, _1.EntryId, _1.RankScore, _1.LevelId);
			}
			if (_0024pic(_1))
			{
				_0024sic(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements, _1.EntryId, _0024Ric(_1.EntryId), _1.LevelId);
			}
		}
	}
}

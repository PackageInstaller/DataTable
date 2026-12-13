using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSixXuanXu : GamePlayerCompSixXuanXuBase, IGamePlayerCompSixXuanXu, IGamePlayerCompSixXuanXuBase, IGamePlayerComp, IGamePlayerSixXuanXuBase, IGamePlayerSixXuanXu
{
	private ISixXuanXuDataContainer _0024QCb;

	private IGamePlayerCompBattle _0024rCb;

	private IGamePlayerCompBag _0024RCb;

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
		_0024QCb = _0024kPB()._0024Smd() as ISixXuanXuDataContainer;
		_0024rCb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		_0024RCb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024Pwd(int _1, IEnumerable<int> _1)
	{
		if (_0024QCb._0024NAE(_1) != null)
		{
			_0024QCb._0024UAE(_1, _1);
			_0024SFc(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuEquipTalismans, _1, _0024QCb._0024uAE(_1).Count, 0);
		}
	}

	public void _0024qwd(int _1, int _1, int _1)
	{
		if (_0024QCb._0024NAE(_1) != null)
		{
			_0024mFc(_1, _1);
			_0024rCb._0024Ifd(_1);
		}
	}

	public void _0024Qwd(SixXuanXuBattleFinishResult _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		try
		{
			if (_1.ErrCode == 0 && _0024QCb._0024NAE(_1.EntryId) != null)
			{
				if (_1.Rewards != null)
				{
					_0024RCb._0024LOd(_1.Rewards);
				}
				_0024QCb._0024tAE(_1.EntryId, _1.UnlockedTalismanIds);
				_0024QCb._0024VAE(_1.EntryId, _1.ClaimedDamageRewardStageIds);
				_0024QCb._0024wAE(_1.EntryId, _1.RankScore);
				_0024QCb._0024SAE(_1.EntryId, _1.UpdatedLevelRecord);
				ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1.LevelId);
				if (configDataSixXuanXuLevelInfo != null)
				{
					_0024RFc(configDataSixXuanXuLevelInfo, _1);
					_0024AIB(_1, configDataSixXuanXuLevelInfo);
					_0024nFc(BattleType.BattleType_SixXuanXu, _1, _1, _1.EntryId, _1.LevelId);
				}
			}
		}
		finally
		{
			if (_0024MFc(_1.EntryId, _1.LevelId))
			{
				_0024rCb._0024nfd();
			}
		}
	}

	public void _0024rwd(int _1, int _1)
	{
		if (_0024QCb._0024NAE(_1) != null)
		{
			_0024QCb._0024sAE(_1, _1);
		}
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024Rwd()
	{
		return _0024QCb._0024FaD();
	}

	private void _0024AIB(SixXuanXuBattleFinishResult _1, ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 != null && _1 != null && _1.UpdatedLevelRecord != null && _1.UpdatedLevelRecord.Completed)
		{
			_0024SFc(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuLevelPass, _1.EntryId, 1, _1.LevelId);
			if (_0024pFc(_1))
			{
				_0024SFc(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge, _1.EntryId, _1.RankScore, _1.LevelId);
			}
			if (_0024PFc(_1))
			{
				_0024SFc(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements, _1.EntryId, _0024sFc(_1.EntryId), _1.LevelId);
			}
		}
	}
}

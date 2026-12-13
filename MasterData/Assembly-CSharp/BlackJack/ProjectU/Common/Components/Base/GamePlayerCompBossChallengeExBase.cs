using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBossChallengeExBase : GamePlayerCompBase, IGamePlayerCompBossChallengeExBase, IGamePlayerComp, IGamePlayerBossChallengeExBase, ICustomizedProviderForBattle
{
	private IGamePlayerCompBattleBase _0024Mgb;

	private IGamePlayerCompBasicCtxBase _0024ngb;

	private IGamePlayerCompBagBase _0024Ngb;

	private IGamePlayerCompFuncOpenBase _0024ogb;

	private IGamePlayerCompCharacterBase _0024Ogb;

	private IBossChallengeExDataContainerBase _0024pgb;

	private IGamePlayerCompEventPipeBase _0024Pgb;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompBossChallengeExBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "BossChallengeEx";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ogb = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024Mgb = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		_0024ngb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024Pgb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Ogb = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		_0024Ngb = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		_0024pgb = _0024kPB()._0024VLd();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024Mgb._0024gFd(this);
		_0024ngb.EventOnDailyRefresh += () =>
		{
			_0024pgb._0024jNe();
		};
		return true;
	}

	private void _0024gmB()
	{
		_0024pgb._0024jNe();
	}

	public bool _0024EfD(int _1, out int _1)
	{
		if (!_0024ogb._0024lpD(GameFunctionType.GameFunctionType_BossChallengeExBattle, out _1))
		{
			return false;
		}
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		if (configDataBossChallengeExLevelInfo == null)
		{
			_1 = 12000;
			return false;
		}
		int entryId = configDataBossChallengeExLevelInfo.EntryId;
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(entryId);
		if (configDataBossChallengeExEntryInfo == null)
		{
			_1 = 12001;
			return false;
		}
		if (configDataBossChallengeExLevelInfo.IsChallengeLevel)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024pgb._0024gNe(entryId, configDataBossChallengeExEntryInfo.ChallengeUnlockLevelID);
			if (bossChallengeExLevelInfo != null && bossChallengeExLevelInfo.State == BossChallengeExLevelSate.New)
			{
				_1 = 12006;
				return false;
			}
		}
		DateTime dateTime = _0024ngb._0024Jpd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			_1 = 12002;
			return false;
		}
		if (_0024pgb._0024gNe(entryId, _1).State == BossChallengeExLevelSate.New)
		{
			foreach (ConfigDataBossChallengeExLevelInfo item in configDataBossChallengeExLevelInfo.IsChallengeLevel ? configDataBossChallengeExEntryInfo.ChallengeLevelInfos : configDataBossChallengeExEntryInfo.NormalLevelInfos)
			{
				if (item.ID == _1)
				{
					break;
				}
				if (_0024pgb._0024gNe(entryId, item.ID).State != BossChallengeExLevelSate.Cleared)
				{
					_1 = 12003;
					return false;
				}
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024ffD(int _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		_0024Mgb._0024Hfd(BattleType.BattleType_BossChallengeEx, _1, configDataBossChallengeExLevelInfo.BattleSceneID);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_BossChallengeEx, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public bool _0024FfD(int _1, out int _1)
	{
		if (!_0024ogb._0024lpD(GameFunctionType.GameFunctionType_BossChallengeExBattle, out _1))
		{
			return false;
		}
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		if (configDataBossChallengeExLevelInfo == null)
		{
			_1 = 12000;
			return false;
		}
		if (!configDataBossChallengeExLevelInfo.LoopStage)
		{
			_1 = 12007;
			return false;
		}
		int entryId = configDataBossChallengeExLevelInfo.EntryId;
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(entryId);
		if (configDataBossChallengeExEntryInfo == null)
		{
			_1 = 12001;
			return false;
		}
		DateTime dateTime = _0024ngb._0024Jpd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			_1 = 12002;
			return false;
		}
		if (_0024pgb._0024gNe(entryId, _1).State == BossChallengeExLevelSate.New)
		{
			_1 = 12008;
			return false;
		}
		if (!_0024ngb._0024bDD(configDataBossChallengeExLevelInfo.EnergySuccess))
		{
			_1 = 2005;
			return false;
		}
		if (_0024Ngb._0024scD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3018;
			return false;
		}
		if (configDataBossChallengeExEntryInfo.DailySweepTime != -1 && _0024pgb._0024ENe(entryId).SweepTimes >= configDataBossChallengeExEntryInfo.DailySweepTime)
		{
			_1 = 12009;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024gfD(int _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		_0024pgb._0024INe(configDataBossChallengeExLevelInfo.EntryId);
		_0024ngb._0024deD(-configDataBossChallengeExLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_BossChallengeExSweep, _1: true, _1.ToString());
		_0024ngb._0024CeD(configDataBossChallengeExLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_BossChallengeExSweep, _1.ToString());
	}

	private IEnumerable<CharSimpleInfo> _0024GmB(BattleResultStatInfo _1)
	{
		List<CharSimpleInfo> list = new List<CharSimpleInfo>();
		foreach (int item in _1._0024kEb(_0024ngb._0024PeD()))
		{
			IStaticActor staticActor = _0024Ogb._0024ahD(item);
			list.Add(staticActor._0024OGD());
		}
		return list;
	}

	public BossChallengeExResultScoreInfo _0024GfD(int _1, bool _1)
	{
		BossChallengeExResultScoreInfo bossChallengeExResultScoreInfo = new BossChallengeExResultScoreInfo();
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(_1);
		foreach (ConfigDataBossChallengeExLevelInfo item in _1 ? configDataBossChallengeExEntryInfo.ChallengeLevelInfos : configDataBossChallengeExEntryInfo.NormalLevelInfos)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024pgb._0024gNe(_1, item.ID);
			if (bossChallengeExLevelInfo.State != BossChallengeExLevelSate.Cleared)
			{
				break;
			}
			bossChallengeExResultScoreInfo.Difficulty = item.LevelDifficulty;
			bossChallengeExResultScoreInfo.RoundCount += bossChallengeExLevelInfo.RoundNum;
		}
		return bossChallengeExResultScoreInfo;
	}

	private List<BossChallengeExResultLevelInfo> _0024hmB(int _1, bool _1)
	{
		List<BossChallengeExResultLevelInfo> list = new List<BossChallengeExResultLevelInfo>();
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(_1);
		foreach (ConfigDataBossChallengeExLevelInfo item in _1 ? configDataBossChallengeExEntryInfo.ChallengeLevelInfos : configDataBossChallengeExEntryInfo.NormalLevelInfos)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024pgb._0024gNe(_1, item.ID);
			if (bossChallengeExLevelInfo.State != BossChallengeExLevelSate.Cleared)
			{
				break;
			}
			BossChallengeExResultLevelInfo bossChallengeExResultLevelInfo = new BossChallengeExResultLevelInfo
			{
				Id = bossChallengeExLevelInfo.Id,
				RoundCount = bossChallengeExLevelInfo.RoundNum
			};
			foreach (CharSimpleInfo usedCharSimpleInfo in bossChallengeExLevelInfo.UsedCharSimpleInfos)
			{
				bossChallengeExResultLevelInfo.UsedCharSimpleInfos.Add(usedCharSimpleInfo);
			}
			list.Add(bossChallengeExResultLevelInfo);
		}
		return list;
	}

	private void _0024HmB(int _1, bool _1)
	{
		BossChallengeExResultScoreInfo bossChallengeExResultScoreInfo = _0024GfD(_1, _1);
		BossChallengeExResultScoreInfo scoreInfo = _0024pgb._0024ENe(_1).ChallengeBestResult.ScoreInfo;
		_0024lPB("TryUpdateBestResult battleSceneId:{0} currScore:{1} historyScore={2}", _1, bossChallengeExResultScoreInfo.Score, scoreInfo.Score);
		if (bossChallengeExResultScoreInfo.Score > scoreInfo.Score)
		{
			BossChallengeExResultInfo bossChallengeExResultInfo = new BossChallengeExResultInfo();
			bossChallengeExResultInfo.ScoreInfo = bossChallengeExResultScoreInfo;
			bossChallengeExResultInfo.LevelInfos = _0024hmB(_1, _1);
			_0024pgb._0024FNe(_1, bossChallengeExResultInfo, _1);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.BossChallengeExBestResult, _1, bossChallengeExResultScoreInfo.Score, _1 ? 1 : 0);
			_0024Pgb._0024AnD(gameEventDefault);
		}
	}

	public virtual void _0024Tpd(bool _1, int _1, bool _1, BattleResultStatInfo _1)
	{
		_0024Mgb._0024nfd();
		if (_1)
		{
			ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
			bool flag = _0024pgb._0024GNe(configDataBossChallengeExLevelInfo.EntryId, _1);
			_0024lPB("OnBossChallengeExBattleFinish battleSceneId:{0} isOverwrite:{1} isFirstClear={2} battleTurnCount={3}", _1.m_battleSceneId, _1, flag, _1.m_battleTurnCount);
			if (_1 | flag)
			{
				IEnumerable<CharSimpleInfo> enumerable = _0024GmB(_1);
				_0024pgb._0024hNe(configDataBossChallengeExLevelInfo.EntryId, _1, _1.m_battleTurnCount, enumerable);
				_0024JmB(_1, enumerable);
			}
			else
			{
				_0024pgb._0024hNe(configDataBossChallengeExLevelInfo.EntryId, _1);
			}
			_0024HmB(configDataBossChallengeExLevelInfo.EntryId, configDataBossChallengeExLevelInfo.IsChallengeLevel);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.BossChallengeExClearLevel, flag ? 1 : 0, _1);
			_0024Pgb._0024AnD(gameEventDefault);
		}
	}

	public void _0024hfD(int _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		_0024pgb._0024HNe(configDataBossChallengeExLevelInfo.EntryId, _1);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_BossChallengeEx, BattleControlType.BattleControlType_Reset, BattleResult.Fail);
	}

	private List<int> _0024imB(int _1, int _1)
	{
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(_1);
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		List<int> list = new List<int> { _1 };
		if (configDataBossChallengeExLevelInfo.IsChallengeLevel)
		{
			list.AddRange(configDataBossChallengeExEntryInfo.NormalLevelList);
		}
		else
		{
			list.AddRange(configDataBossChallengeExEntryInfo.LevelList);
		}
		return _0024pgb._0024iNe(_1, list);
	}

	public BossChallengeExEntryInfo _0024HfD(int _1)
	{
		return _0024pgb._0024ENe(_1);
	}

	public bool _0024ifD(int _1, bool _1, bool _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024ogb._0024lpD(GameFunctionType.GameFunctionType_BossChallengeExBattle, out _1))
		{
			return false;
		}
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		if (configDataBossChallengeExLevelInfo == null)
		{
			_1 = 12000;
			return false;
		}
		int entryId = configDataBossChallengeExLevelInfo.EntryId;
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(entryId);
		if (configDataBossChallengeExEntryInfo == null)
		{
			_1 = 12001;
			return false;
		}
		DateTime dateTime = _0024ngb._0024Jpd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			_1 = 12002;
			return false;
		}
		int num = configDataBossChallengeExEntryInfo.LevelId2Index(_1);
		if (num == -1)
		{
			_1 = 12010;
			return false;
		}
		if (_1 == null || (!_1 && _1.Count == 0))
		{
			_1 = -33;
			return false;
		}
		if (_1.Count > 0 && new HashSet<int>(_1).Count != _1.Count)
		{
			_1 = -33;
			return false;
		}
		if (configDataBossChallengeExEntryInfo.EntrySign == ActorSign.ActorSign_None)
		{
			_1 = 12010;
			return false;
		}
		BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024pgb._0024gNe(entryId, _1);
		if (bossChallengeExLevelInfo != null && bossChallengeExLevelInfo.State == BossChallengeExLevelSate.Cleared)
		{
			_1 = 12011;
			return false;
		}
		if (_1)
		{
			List<int> list = _0024pgb._0024iNe(entryId, configDataBossChallengeExEntryInfo.NormalLevelList);
			int num2 = (_1 ? num : (-1));
			List<int> list2 = _0024pgb._0024JNe(configDataBossChallengeExEntryInfo.EntrySign, num2);
			foreach (int item in _1)
			{
				if (list.Contains(item))
				{
					_1 = 12012;
					return false;
				}
				if (_0024Ogb._0024ahD(item) == null)
				{
					_1 = 3200;
					return false;
				}
				if (list2.Contains(item))
				{
					_1 = 12013;
					return false;
				}
			}
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BossChallengeExtFormationMax);
			int num3 = _1.Count;
			if (!_1)
			{
				num3 += _0024pgb._0024kNe(configDataBossChallengeExEntryInfo.EntrySign, num).Count;
			}
			if (num3 > configDataConfigableConstInt)
			{
				_1 = 12014;
				return false;
			}
		}
		else
		{
			List<int> list3 = _0024pgb._0024kNe(configDataBossChallengeExEntryInfo.EntrySign, num);
			foreach (int item2 in _1)
			{
				if (!list3.Contains(item2))
				{
					_1 = 12015;
					return false;
				}
			}
		}
		return true;
	}

	protected void _0024ImB(int _1, bool _1, bool _1, List<int> _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(configDataBossChallengeExLevelInfo.EntryId);
		int num = configDataBossChallengeExEntryInfo.LevelId2Index(_1);
		_0024pgb._0024KNe(configDataBossChallengeExEntryInfo.EntrySign, num, _1, _1, _1);
	}

	protected void _0024jmB(int _1)
	{
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(_1);
		List<int> list = new List<int>();
		foreach (int level in configDataBossChallengeExEntryInfo.LevelList)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024pgb._0024gNe(_1, level);
			if (bossChallengeExLevelInfo != null && bossChallengeExLevelInfo.State != BossChallengeExLevelSate.Cleared)
			{
				int num = configDataBossChallengeExEntryInfo.LevelId2Index(level);
				if (num != -1)
				{
					list.Add(num);
				}
			}
		}
		_0024pgb._0024LNe(configDataBossChallengeExEntryInfo.EntrySign, list);
	}

	public IEnumerable<int> _0024IfD(int _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		if (configDataBossChallengeExLevelInfo == null)
		{
			yield break;
		}
		int entryId = configDataBossChallengeExLevelInfo.EntryId;
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(entryId);
		if (configDataBossChallengeExEntryInfo == null || configDataBossChallengeExEntryInfo.EntrySign == ActorSign.ActorSign_None)
		{
			yield break;
		}
		DateTime dateTime = _0024ngb._0024Jpd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			yield break;
		}
		int num = configDataBossChallengeExEntryInfo.LevelId2Index(_1);
		if (num == -1)
		{
			yield break;
		}
		List<int> list = _0024pgb._0024kNe(configDataBossChallengeExEntryInfo.EntrySign, num);
		foreach (int item in list)
		{
			yield return item;
		}
	}

	private void _0024JmB(int _1, IEnumerable<CharSimpleInfo> _1)
	{
		List<int> list = new List<int>();
		int num = -1;
		ActorSign actorSign = ActorSign.ActorSign_None;
		if (_1 == null)
		{
			return;
		}
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		if (configDataBossChallengeExLevelInfo == null)
		{
			return;
		}
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(configDataBossChallengeExLevelInfo.EntryId);
		if (configDataBossChallengeExEntryInfo == null)
		{
			return;
		}
		actorSign = configDataBossChallengeExEntryInfo.EntrySign;
		if (actorSign == ActorSign.ActorSign_None)
		{
			return;
		}
		num = configDataBossChallengeExEntryInfo.LevelId2Index(_1);
		if (num == -1)
		{
			return;
		}
		foreach (CharSimpleInfo item in _1)
		{
			list.Add(item.CharId);
		}
		if (list.Count != 0)
		{
			_0024pgb._0024lNe(actorSign, num, list);
		}
	}

	private IEnumerable<BattleType> _0024jfD()
	{
		return new List<BattleType> { BattleType.BattleType_BossChallengeEx };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jfD
		return this._0024jfD();
	}

	private bool _0024JfD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JfD
		return this._0024JfD(_1, out _1);
	}

	private IEnumerable<int> _0024kfD(BattleType _1)
	{
		int num = _0024Mgb._0024Gfd(0);
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(num);
		if (configDataBossChallengeExLevelInfo != null)
		{
			return _0024imB(configDataBossChallengeExLevelInfo.EntryId, num);
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kfD
		return this._0024kfD(_1);
	}

	private BattleBase _0024KfD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KfD
		return this._0024KfD(_1, _1);
	}

	private void _0024lfD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lfD
		this._0024lfD(_1);
	}

	private void _0024LfD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LfD
		this._0024LfD(_1, out _1);
	}

	private BattleCamp _0024mfD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mfD
		return this._0024mfD(_1);
	}

	private bool _0024MfD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MfD
		return this._0024MfD(_1);
	}

	private bool _0024nfD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nfD
		return this._0024nfD(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024NfD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NfD
		this._0024NfD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024ofD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ofD
		this._0024ofD(_1, ref _1, ref _1, _1);
	}

	private void _0024OfD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OfD
		this._0024OfD(_1, _1, ref _1, ref _1);
	}

	private void _0024pfD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = _0024Mgb._0024Gfd(0);
		List<int> affixIdList = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(num).AffixIdList;
		_0024kmB(affixIdList, _1, _1);
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pfD
		this._0024pfD(_1, _1, ref _1, ref _1);
	}

	private void _0024kmB(IEnumerable<int> _1, List<int> _1, List<int> _1)
	{
		foreach (int item in _1)
		{
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(item);
			if (configDataAffixInfo.Type == AffixType.AffixType_Buff)
			{
				switch (configDataAffixInfo.EffectTarget)
				{
				case AffixEffectTarget.AffixEffectTarget_Side:
					_1.AddRange(configDataAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Enemy:
					_1.AddRange(configDataAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Both:
					_1.AddRange(configDataAffixInfo.ParamList);
					_1.AddRange(configDataAffixInfo.ParamList);
					break;
				}
			}
		}
	}

	private IEnumerable<int> _0024PfD(BattleType _1)
	{
		int num = _0024Mgb._0024hfd()[0];
		List<int> affixIdList = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(num).AffixIdList;
		return _0024KmB(affixIdList);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PfD
		return this._0024PfD(_1);
	}

	private IEnumerable<int> _0024KmB(IEnumerable<int> _1)
	{
		List<int> _2 = null;
		foreach (int item in _1)
		{
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(item);
			if (configDataAffixInfo.Type == AffixType.AffixType_EventTrigger)
			{
				LogicTools._0024MGb(ref _2);
				_2.AddRange(configDataAffixInfo.ParamList);
			}
		}
		if (_2 == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _2;
	}
}

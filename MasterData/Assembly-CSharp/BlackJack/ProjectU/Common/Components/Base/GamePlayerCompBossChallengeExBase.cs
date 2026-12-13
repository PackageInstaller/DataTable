using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBossChallengeExBase : GamePlayerCompBase, IGamePlayerCompBossChallengeExBase, IGamePlayerComp, IGamePlayerBossChallengeExBase, ICustomizedProviderForBattle
{
	private IGamePlayerCompBattleBase _0024mib;

	private IGamePlayerCompBasicCtxBase _0024Mib;

	private IGamePlayerCompBagBase _0024nib;

	private IGamePlayerCompFuncOpenBase _0024Nib;

	private IGamePlayerCompCharacterBase _0024oib;

	private IBossChallengeExDataContainerBase _0024Oib;

	private IGamePlayerCompEventPipeBase _0024pib;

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
		_0024Nib = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024mib = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		_0024Mib = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024pib = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024oib = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		_0024nib = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		_0024Oib = _0024fQB()._0024Yqd();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024mib._0024Ikd(this);
		_0024Mib.EventOnDailyRefresh += () =>
		{
			_0024Oib._0024due();
		};
		return true;
	}

	private void _0024fnB()
	{
		_0024Oib._0024due();
	}

	public bool _0024dkD(int _1, out int _1)
	{
		if (!_0024Nib._0024bUD(GameFunctionType.GameFunctionType_BossChallengeExBattle, out _1))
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
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024Oib._0024aue(entryId, configDataBossChallengeExEntryInfo.ChallengeUnlockLevelID);
			if (bossChallengeExLevelInfo != null && bossChallengeExLevelInfo.State == BossChallengeExLevelSate.New)
			{
				_1 = 12006;
				return false;
			}
		}
		DateTime dateTime = _0024Mib._0024NTd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			_1 = 12002;
			return false;
		}
		if (_0024Oib._0024aue(entryId, _1).State == BossChallengeExLevelSate.New)
		{
			foreach (ConfigDataBossChallengeExLevelInfo item in configDataBossChallengeExLevelInfo.IsChallengeLevel ? configDataBossChallengeExEntryInfo.ChallengeLevelInfos : configDataBossChallengeExEntryInfo.NormalLevelInfos)
			{
				if (item.ID == _1)
				{
					break;
				}
				if (_0024Oib._0024aue(entryId, item.ID).State != BossChallengeExLevelSate.Cleared)
				{
					_1 = 12003;
					return false;
				}
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024DkD(int _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		_0024mib._0024JJd(BattleType.BattleType_BossChallengeEx, _1, configDataBossChallengeExLevelInfo.BattleSceneID);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_BossChallengeEx, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public bool _0024ekD(int _1, out int _1)
	{
		if (!_0024Nib._0024bUD(GameFunctionType.GameFunctionType_BossChallengeExBattle, out _1))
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
		DateTime dateTime = _0024Mib._0024NTd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			_1 = 12002;
			return false;
		}
		if (_0024Oib._0024aue(entryId, _1).State == BossChallengeExLevelSate.New)
		{
			_1 = 12008;
			return false;
		}
		if (!_0024Mib._0024ZiD(configDataBossChallengeExLevelInfo.EnergySuccess))
		{
			_1 = 2005;
			return false;
		}
		if (_0024nib._0024QhD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3018;
			return false;
		}
		if (configDataBossChallengeExEntryInfo.DailySweepTime != -1 && _0024Oib._0024YTe(entryId).SweepTimes >= configDataBossChallengeExEntryInfo.DailySweepTime)
		{
			_1 = 12009;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024EkD(int _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		_0024Oib._0024Cue(configDataBossChallengeExLevelInfo.EntryId);
		_0024Mib._0024BjD(-configDataBossChallengeExLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_BossChallengeExSweep, _1: true, _1.ToString());
		_0024Mib._0024bjD(configDataBossChallengeExLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_BossChallengeExSweep, _1.ToString());
	}

	private IEnumerable<CharSimpleInfo> _0024FnB(BattleResultStatInfo _1)
	{
		List<CharSimpleInfo> list = new List<CharSimpleInfo>();
		foreach (int item in _1._0024LEb(_0024Mib._0024ojD()))
		{
			IStaticActor staticActor = _0024oib._0024qmD(item);
			list.Add(staticActor._0024nLD());
		}
		return list;
	}

	public BossChallengeExResultScoreInfo _0024fkD(int _1, bool _1)
	{
		BossChallengeExResultScoreInfo bossChallengeExResultScoreInfo = new BossChallengeExResultScoreInfo();
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(_1);
		foreach (ConfigDataBossChallengeExLevelInfo item in _1 ? configDataBossChallengeExEntryInfo.ChallengeLevelInfos : configDataBossChallengeExEntryInfo.NormalLevelInfos)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024Oib._0024aue(_1, item.ID);
			if (bossChallengeExLevelInfo.State != BossChallengeExLevelSate.Cleared)
			{
				break;
			}
			bossChallengeExResultScoreInfo.Difficulty = item.LevelDifficulty;
			bossChallengeExResultScoreInfo.RoundCount += bossChallengeExLevelInfo.RoundNum;
		}
		return bossChallengeExResultScoreInfo;
	}

	private List<BossChallengeExResultLevelInfo> _0024gnB(int _1, bool _1)
	{
		List<BossChallengeExResultLevelInfo> list = new List<BossChallengeExResultLevelInfo>();
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(_1);
		foreach (ConfigDataBossChallengeExLevelInfo item in _1 ? configDataBossChallengeExEntryInfo.ChallengeLevelInfos : configDataBossChallengeExEntryInfo.NormalLevelInfos)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024Oib._0024aue(_1, item.ID);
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

	private void _0024GnB(int _1, bool _1)
	{
		BossChallengeExResultScoreInfo bossChallengeExResultScoreInfo = _0024fkD(_1, _1);
		BossChallengeExResultScoreInfo scoreInfo = _0024Oib._0024YTe(_1).ChallengeBestResult.ScoreInfo;
		_0024gQB("TryUpdateBestResult battleSceneId:{0} currScore:{1} historyScore={2}", _1, bossChallengeExResultScoreInfo.Score, scoreInfo.Score);
		if (bossChallengeExResultScoreInfo.Score > scoreInfo.Score)
		{
			BossChallengeExResultInfo bossChallengeExResultInfo = new BossChallengeExResultInfo();
			bossChallengeExResultInfo.ScoreInfo = bossChallengeExResultScoreInfo;
			bossChallengeExResultInfo.LevelInfos = _0024gnB(_1, _1);
			_0024Oib._0024ZTe(_1, bossChallengeExResultInfo, _1);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.BossChallengeExBestResult, _1, bossChallengeExResultScoreInfo.Score, _1 ? 1 : 0);
			_0024pib._0024QsD(gameEventDefault);
		}
	}

	public virtual void _0024XTd(bool _1, int _1, bool _1, BattleResultStatInfo _1)
	{
		_0024mib._0024pJd();
		if (_1)
		{
			ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
			bool flag = _0024Oib._0024Aue(configDataBossChallengeExLevelInfo.EntryId, _1);
			_0024gQB("OnBossChallengeExBattleFinish battleSceneId:{0} isOverwrite:{1} isFirstClear={2} battleTurnCount={3}", _1.m_battleSceneId, _1, flag, _1.m_battleTurnCount);
			if (_1 | flag)
			{
				IEnumerable<CharSimpleInfo> enumerable = _0024FnB(_1);
				_0024Oib._0024bue(configDataBossChallengeExLevelInfo.EntryId, _1, _1.m_battleTurnCount, enumerable);
				_0024InB(_1, enumerable);
			}
			else
			{
				_0024Oib._0024bue(configDataBossChallengeExLevelInfo.EntryId, _1);
			}
			_0024GnB(configDataBossChallengeExLevelInfo.EntryId, configDataBossChallengeExLevelInfo.IsChallengeLevel);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.BossChallengeExClearLevel, flag ? 1 : 0, _1);
			_0024pib._0024QsD(gameEventDefault);
		}
	}

	public void _0024FkD(int _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		_0024Oib._0024Bue(configDataBossChallengeExLevelInfo.EntryId, _1);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_BossChallengeEx, BattleControlType.BattleControlType_Reset, BattleResult.Fail);
	}

	private List<int> _0024hnB(int _1, int _1)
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
		return _0024Oib._0024cue(_1, list);
	}

	public BossChallengeExEntryInfo _0024gkD(int _1)
	{
		return _0024Oib._0024YTe(_1);
	}

	public bool _0024GkD(int _1, bool _1, bool _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024Nib._0024bUD(GameFunctionType.GameFunctionType_BossChallengeExBattle, out _1))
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
		DateTime dateTime = _0024Mib._0024NTd();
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
		BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024Oib._0024aue(entryId, _1);
		if (bossChallengeExLevelInfo != null && bossChallengeExLevelInfo.State == BossChallengeExLevelSate.Cleared)
		{
			_1 = 12011;
			return false;
		}
		if (_1)
		{
			List<int> list = _0024Oib._0024cue(entryId, configDataBossChallengeExEntryInfo.NormalLevelList);
			int num2 = (_1 ? num : (-1));
			List<int> list2 = _0024Oib._0024Due(configDataBossChallengeExEntryInfo.EntrySign, num2);
			foreach (int item in _1)
			{
				if (list.Contains(item))
				{
					_1 = 12012;
					return false;
				}
				if (_0024oib._0024qmD(item) == null)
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
				num3 += _0024Oib._0024eue(configDataBossChallengeExEntryInfo.EntrySign, num).Count;
			}
			if (num3 > configDataConfigableConstInt)
			{
				_1 = 12014;
				return false;
			}
		}
		else
		{
			List<int> list3 = _0024Oib._0024eue(configDataBossChallengeExEntryInfo.EntrySign, num);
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

	protected void _0024HnB(int _1, bool _1, bool _1, List<int> _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(configDataBossChallengeExLevelInfo.EntryId);
		int num = configDataBossChallengeExEntryInfo.LevelId2Index(_1);
		_0024Oib._0024Eue(configDataBossChallengeExEntryInfo.EntrySign, num, _1, _1, _1);
	}

	protected void _0024inB(int _1)
	{
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(_1);
		List<int> list = new List<int>();
		foreach (int level in configDataBossChallengeExEntryInfo.LevelList)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024Oib._0024aue(_1, level);
			if (bossChallengeExLevelInfo != null && bossChallengeExLevelInfo.State != BossChallengeExLevelSate.Cleared)
			{
				int num = configDataBossChallengeExEntryInfo.LevelId2Index(level);
				if (num != -1)
				{
					list.Add(num);
				}
			}
		}
		_0024Oib._0024Fue(configDataBossChallengeExEntryInfo.EntrySign, list);
	}

	public IEnumerable<int> _0024hkD(int _1)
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
		DateTime dateTime = _0024Mib._0024NTd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			yield break;
		}
		int num = configDataBossChallengeExEntryInfo.LevelId2Index(_1);
		if (num == -1)
		{
			yield break;
		}
		List<int> list = _0024Oib._0024eue(configDataBossChallengeExEntryInfo.EntrySign, num);
		foreach (int item in list)
		{
			yield return item;
		}
	}

	private void _0024InB(int _1, IEnumerable<CharSimpleInfo> _1)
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
			_0024Oib._0024fue(actorSign, num, list);
		}
	}

	private IEnumerable<BattleType> _0024HkD()
	{
		return new List<BattleType> { BattleType.BattleType_BossChallengeEx };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HkD
		return this._0024HkD();
	}

	private bool _0024ikD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ikD
		return this._0024ikD(_1, out _1);
	}

	private IEnumerable<int> _0024IkD(BattleType _1)
	{
		int num = _0024mib._0024IJd(0);
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(num);
		if (configDataBossChallengeExLevelInfo != null)
		{
			return _0024hnB(configDataBossChallengeExLevelInfo.EntryId, num);
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IkD
		return this._0024IkD(_1);
	}

	private BattleBase _0024jkD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jkD
		return this._0024jkD(_1, _1);
	}

	private void _0024JkD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JkD
		this._0024JkD(_1);
	}

	private void _0024kkD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kkD
		this._0024kkD(_1, out _1);
	}

	private BattleCamp _0024KkD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KkD
		return this._0024KkD(_1);
	}

	private bool _0024lkD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lkD
		return this._0024lkD(_1);
	}

	private bool _0024LkD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LkD
		return this._0024LkD(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024mkD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mkD
		this._0024mkD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024MkD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MkD
		this._0024MkD(_1, ref _1, ref _1, _1);
	}

	private void _0024nkD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nkD
		this._0024nkD(_1, _1, ref _1, ref _1);
	}

	private void _0024NkD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = _0024mib._0024IJd(0);
		List<int> affixIdList = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(num).AffixIdList;
		_0024jnB(affixIdList, _1, _1);
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NkD
		this._0024NkD(_1, _1, ref _1, ref _1);
	}

	private void _0024jnB(IEnumerable<int> _1, List<int> _1, List<int> _1)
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

	private IEnumerable<int> _0024okD(BattleType _1)
	{
		int num = _0024mib._0024jJd()[0];
		List<int> affixIdList = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(num).AffixIdList;
		return _0024JnB(affixIdList);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $okD
		return this._0024okD(_1);
	}

	private IEnumerable<int> _0024JnB(IEnumerable<int> _1)
	{
		List<int> _2 = null;
		foreach (int item in _1)
		{
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(item);
			if (configDataAffixInfo.Type == AffixType.AffixType_EventTrigger)
			{
				LogicTools._0024pGb(ref _2);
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

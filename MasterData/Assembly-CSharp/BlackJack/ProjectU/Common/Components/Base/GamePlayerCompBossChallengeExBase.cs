using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBossChallengeExBase : GamePlayerCompBase, IGamePlayerCompBossChallengeExBase, IGamePlayerComp, IGamePlayerBossChallengeExBase, ICustomizedProviderForBattle
{
	private IGamePlayerCompBattleBase _0024JIb;

	private IGamePlayerCompBasicCtxBase _0024kIb;

	private IGamePlayerCompBagBase _0024KIb;

	private IGamePlayerCompFuncOpenBase _0024lIb;

	private IGamePlayerCompCharacterBase _0024LIb;

	private IBossChallengeExDataContainerBase _0024mIb;

	private IGamePlayerCompEventPipeBase _0024MIb;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompBossChallengeExBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024lIb = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024JIb = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		_0024kIb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024MIb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024LIb = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		_0024KIb = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		_0024mIb = _0024NrB()._0024ARd();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024JIb._0024Kld(this);
		_0024kIb.EventOnDailyRefresh += () =>
		{
			_0024mIb._0024sve();
		};
		return true;
	}

	private void _0024NNB()
	{
		_0024mIb._0024sve();
	}

	public bool _0024flD(int p1, out int p2)
	{
		if (!_0024lIb._0024dVD(GameFunctionType.GameFunctionType_BossChallengeExBattle, out p2))
		{
			return false;
		}
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
		if (configDataBossChallengeExLevelInfo == null)
		{
			p2 = 12000;
			return false;
		}
		int entryId = configDataBossChallengeExLevelInfo.EntryId;
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(entryId);
		if (configDataBossChallengeExEntryInfo == null)
		{
			p2 = 12001;
			return false;
		}
		if (configDataBossChallengeExLevelInfo.IsChallengeLevel)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024mIb._0024pve(entryId, configDataBossChallengeExEntryInfo.ChallengeUnlockLevelID);
			if (bossChallengeExLevelInfo != null && bossChallengeExLevelInfo.State == BossChallengeExLevelSate.New)
			{
				p2 = 12006;
				return false;
			}
		}
		DateTime dateTime = _0024kIb._0024PUd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			p2 = 12002;
			return false;
		}
		if (_0024mIb._0024pve(entryId, p1).State == BossChallengeExLevelSate.New)
		{
			foreach (ConfigDataBossChallengeExLevelInfo item in configDataBossChallengeExLevelInfo.IsChallengeLevel ? configDataBossChallengeExEntryInfo.ChallengeLevelInfos : configDataBossChallengeExEntryInfo.NormalLevelInfos)
			{
				if (item.ID == p1)
				{
					break;
				}
				if (_0024mIb._0024pve(entryId, item.ID).State != BossChallengeExLevelSate.Cleared)
				{
					p2 = 12003;
					return false;
				}
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024FlD(int p1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
		_0024JIb._0024LKd(BattleType.BattleType_BossChallengeEx, p1, configDataBossChallengeExLevelInfo.BattleSceneID);
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_BossChallengeEx, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public bool _0024glD(int p1, out int p2)
	{
		if (!_0024lIb._0024dVD(GameFunctionType.GameFunctionType_BossChallengeExBattle, out p2))
		{
			return false;
		}
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
		if (configDataBossChallengeExLevelInfo == null)
		{
			p2 = 12000;
			return false;
		}
		if (!configDataBossChallengeExLevelInfo.LoopStage)
		{
			p2 = 12007;
			return false;
		}
		int entryId = configDataBossChallengeExLevelInfo.EntryId;
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(entryId);
		if (configDataBossChallengeExEntryInfo == null)
		{
			p2 = 12001;
			return false;
		}
		DateTime dateTime = _0024kIb._0024PUd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			p2 = 12002;
			return false;
		}
		if (_0024mIb._0024pve(entryId, p1).State == BossChallengeExLevelSate.New)
		{
			p2 = 12008;
			return false;
		}
		if (!_0024kIb._0024BJD(configDataBossChallengeExLevelInfo.EnergySuccess))
		{
			p2 = 2005;
			return false;
		}
		if (_0024KIb._0024SiD(BagType.BagType_EnchantmentScroll))
		{
			p2 = 3018;
			return false;
		}
		if (configDataBossChallengeExEntryInfo.DailySweepTime != -1 && _0024mIb._0024Nve(entryId).SweepTimes >= configDataBossChallengeExEntryInfo.DailySweepTime)
		{
			p2 = 12009;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024GlD(int p1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
		_0024mIb._0024Rve(configDataBossChallengeExLevelInfo.EntryId);
		_0024kIb._0024DkD(-configDataBossChallengeExLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_BossChallengeExSweep, p3: true, p1.ToString());
		_0024kIb._0024dkD(configDataBossChallengeExLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_BossChallengeExSweep, p1.ToString());
	}

	private IEnumerable<CharSimpleInfo> _0024oNB(BattleResultStatInfo p1)
	{
		List<CharSimpleInfo> list = new List<CharSimpleInfo>();
		foreach (int item in p1._0024Rfb(_0024kIb._0024qkD()))
		{
			IStaticActor staticActor = _0024LIb._0024snD(item);
			list.Add(staticActor._0024pMD());
		}
		return list;
	}

	public BossChallengeExResultScoreInfo _0024hlD(int p1, bool p2)
	{
		BossChallengeExResultScoreInfo bossChallengeExResultScoreInfo = new BossChallengeExResultScoreInfo();
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(p1);
		foreach (ConfigDataBossChallengeExLevelInfo item in p2 ? configDataBossChallengeExEntryInfo.ChallengeLevelInfos : configDataBossChallengeExEntryInfo.NormalLevelInfos)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024mIb._0024pve(p1, item.ID);
			if (bossChallengeExLevelInfo.State != BossChallengeExLevelSate.Cleared)
			{
				break;
			}
			bossChallengeExResultScoreInfo.Difficulty = item.LevelDifficulty;
			bossChallengeExResultScoreInfo.RoundCount += bossChallengeExLevelInfo.RoundNum;
		}
		return bossChallengeExResultScoreInfo;
	}

	private List<BossChallengeExResultLevelInfo> _0024ONB(int p1, bool p2)
	{
		List<BossChallengeExResultLevelInfo> list = new List<BossChallengeExResultLevelInfo>();
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(p1);
		foreach (ConfigDataBossChallengeExLevelInfo item in p2 ? configDataBossChallengeExEntryInfo.ChallengeLevelInfos : configDataBossChallengeExEntryInfo.NormalLevelInfos)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024mIb._0024pve(p1, item.ID);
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

	private void _0024pNB(int p1, bool p2)
	{
		BossChallengeExResultScoreInfo bossChallengeExResultScoreInfo = _0024hlD(p1, p2);
		BossChallengeExResultScoreInfo scoreInfo = _0024mIb._0024Nve(p1).ChallengeBestResult.ScoreInfo;
		_0024OrB("TryUpdateBestResult battleSceneId:{0} currScore:{1} historyScore={2}", p1, bossChallengeExResultScoreInfo.Score, scoreInfo.Score);
		if (bossChallengeExResultScoreInfo.Score > scoreInfo.Score)
		{
			BossChallengeExResultInfo bossChallengeExResultInfo = new BossChallengeExResultInfo();
			bossChallengeExResultInfo.ScoreInfo = bossChallengeExResultScoreInfo;
			bossChallengeExResultInfo.LevelInfos = _0024ONB(p1, p2);
			_0024mIb._0024Ove(p1, bossChallengeExResultInfo, p2);
			GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.BossChallengeExBestResult, p1, bossChallengeExResultScoreInfo.Score, p2 ? 1 : 0);
			_0024MIb._0024StD(p3);
		}
	}

	public virtual void _0024ZUd(bool p1, int p2, bool p3, BattleResultStatInfo p4)
	{
		_0024JIb._0024rKd();
		if (p1)
		{
			ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p2);
			bool flag = _0024mIb._0024Pve(configDataBossChallengeExLevelInfo.EntryId, p2);
			_0024OrB("OnBossChallengeExBattleFinish battleSceneId:{0} isOverwrite:{1} isFirstClear={2} battleTurnCount={3}", p4.m_battleSceneId, p3, flag, p4.m_battleTurnCount);
			if (p3 | flag)
			{
				IEnumerable<CharSimpleInfo> enumerable = _0024oNB(p4);
				_0024mIb._0024qve(configDataBossChallengeExLevelInfo.EntryId, p2, p4.m_battleTurnCount, enumerable);
				_0024rNB(p2, enumerable);
			}
			else
			{
				_0024mIb._0024qve(configDataBossChallengeExLevelInfo.EntryId, p2);
			}
			_0024pNB(configDataBossChallengeExLevelInfo.EntryId, configDataBossChallengeExLevelInfo.IsChallengeLevel);
			GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.BossChallengeExClearLevel, flag ? 1 : 0, p2);
			_0024MIb._0024StD(p5);
		}
	}

	public void _0024HlD(int p1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
		_0024mIb._0024Qve(configDataBossChallengeExLevelInfo.EntryId, p1);
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_BossChallengeEx, BattleControlType.BattleControlType_Reset, BattleResult.Fail);
	}

	private List<int> _0024PNB(int p1, int p2)
	{
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(p1);
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p2);
		List<int> list = new List<int> { p2 };
		if (configDataBossChallengeExLevelInfo.IsChallengeLevel)
		{
			list.AddRange(configDataBossChallengeExEntryInfo.NormalLevelList);
		}
		else
		{
			list.AddRange(configDataBossChallengeExEntryInfo.LevelList);
		}
		return _0024mIb._0024rve(p1, list);
	}

	public BossChallengeExEntryInfo _0024ilD(int p1)
	{
		return _0024mIb._0024Nve(p1);
	}

	public bool _0024IlD(int p1, bool p2, bool p3, List<int> p4, out int p5)
	{
		p5 = 0;
		if (!_0024lIb._0024dVD(GameFunctionType.GameFunctionType_BossChallengeExBattle, out p5))
		{
			return false;
		}
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
		if (configDataBossChallengeExLevelInfo == null)
		{
			p5 = 12000;
			return false;
		}
		int entryId = configDataBossChallengeExLevelInfo.EntryId;
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(entryId);
		if (configDataBossChallengeExEntryInfo == null)
		{
			p5 = 12001;
			return false;
		}
		DateTime dateTime = _0024kIb._0024PUd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			p5 = 12002;
			return false;
		}
		int num = configDataBossChallengeExEntryInfo.LevelId2Index(p1);
		if (num == -1)
		{
			p5 = 12010;
			return false;
		}
		if (p4 == null || (!p3 && p4.Count == 0))
		{
			p5 = -33;
			return false;
		}
		if (p4.Count > 0 && new HashSet<int>(p4).Count != p4.Count)
		{
			p5 = -33;
			return false;
		}
		if (configDataBossChallengeExEntryInfo.EntrySign == ActorSign.ActorSign_None)
		{
			p5 = 12010;
			return false;
		}
		BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024mIb._0024pve(entryId, p1);
		if (bossChallengeExLevelInfo != null && bossChallengeExLevelInfo.State == BossChallengeExLevelSate.Cleared)
		{
			p5 = 12011;
			return false;
		}
		if (p2)
		{
			List<int> list = _0024mIb._0024rve(entryId, configDataBossChallengeExEntryInfo.NormalLevelList);
			int p6 = (p3 ? num : (-1));
			List<int> list2 = _0024mIb._0024Sve(configDataBossChallengeExEntryInfo.EntrySign, p6);
			foreach (int item in p4)
			{
				if (list.Contains(item))
				{
					p5 = 12012;
					return false;
				}
				if (_0024LIb._0024snD(item) == null)
				{
					p5 = 3200;
					return false;
				}
				if (list2.Contains(item))
				{
					p5 = 12013;
					return false;
				}
			}
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BossChallengeExtFormationMax);
			int num2 = p4.Count;
			if (!p3)
			{
				num2 += _0024mIb._0024tve(configDataBossChallengeExEntryInfo.EntrySign, num).Count;
			}
			if (num2 > configDataConfigableConstInt)
			{
				p5 = 12014;
				return false;
			}
		}
		else
		{
			List<int> list3 = _0024mIb._0024tve(configDataBossChallengeExEntryInfo.EntrySign, num);
			foreach (int item2 in p4)
			{
				if (!list3.Contains(item2))
				{
					p5 = 12015;
					return false;
				}
			}
		}
		return true;
	}

	protected void _0024qNB(int p1, bool p2, bool p3, List<int> p4)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(configDataBossChallengeExLevelInfo.EntryId);
		int p5 = configDataBossChallengeExEntryInfo.LevelId2Index(p1);
		_0024mIb._0024Tve(configDataBossChallengeExEntryInfo.EntrySign, p5, p2, p3, p4);
	}

	protected void _0024QNB(int p1)
	{
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(p1);
		List<int> list = new List<int>();
		foreach (int level in configDataBossChallengeExEntryInfo.LevelList)
		{
			BossChallengeExLevelInfo bossChallengeExLevelInfo = _0024mIb._0024pve(p1, level);
			if (bossChallengeExLevelInfo != null && bossChallengeExLevelInfo.State != BossChallengeExLevelSate.Cleared)
			{
				int num = configDataBossChallengeExEntryInfo.LevelId2Index(level);
				if (num != -1)
				{
					list.Add(num);
				}
			}
		}
		_0024mIb._0024Uve(configDataBossChallengeExEntryInfo.EntrySign, list);
	}

	public IEnumerable<int> _0024jlD(int p1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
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
		DateTime dateTime = _0024kIb._0024PUd();
		if (dateTime < configDataBossChallengeExEntryInfo.StartTime || dateTime >= configDataBossChallengeExEntryInfo.EndTime)
		{
			yield break;
		}
		int num = configDataBossChallengeExEntryInfo.LevelId2Index(p1);
		if (num == -1)
		{
			yield break;
		}
		List<int> list = _0024mIb._0024tve(configDataBossChallengeExEntryInfo.EntrySign, num);
		foreach (int item in list)
		{
			yield return item;
		}
	}

	private void _0024rNB(int p1, IEnumerable<CharSimpleInfo> p2)
	{
		List<int> list = new List<int>();
		int num = -1;
		ActorSign actorSign = ActorSign.ActorSign_None;
		if (p2 == null)
		{
			return;
		}
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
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
		num = configDataBossChallengeExEntryInfo.LevelId2Index(p1);
		if (num == -1)
		{
			return;
		}
		foreach (CharSimpleInfo item in p2)
		{
			list.Add(item.CharId);
		}
		if (list.Count != 0)
		{
			_0024mIb._0024uve(actorSign, num, list);
		}
	}

	private IEnumerable<BattleType> _0024JlD()
	{
		return new List<BattleType> { BattleType.BattleType_BossChallengeEx };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JlD
		return this._0024JlD();
	}

	private bool _0024klD(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $klD
		return this._0024klD(p1, out p2);
	}

	private IEnumerable<int> _0024KlD(BattleType p1)
	{
		int num = _0024JIb._0024KKd(0);
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(num);
		if (configDataBossChallengeExLevelInfo != null)
		{
			return _0024PNB(configDataBossChallengeExLevelInfo.EntryId, num);
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KlD
		return this._0024KlD(p1);
	}

	private BattleBase _0024llD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $llD
		return this._0024llD(p1, p2);
	}

	private void _0024LlD(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LlD
		this._0024LlD(p1);
	}

	private void _0024mlD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mlD
		this._0024mlD(p1, out p2);
	}

	private BattleCamp _0024MlD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MlD
		return this._0024MlD(p1);
	}

	private bool _0024nlD(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nlD
		return this._0024nlD(p1);
	}

	private bool _0024NlD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NlD
		return this._0024NlD(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024olD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $olD
		this._0024olD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024OlD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OlD
		this._0024OlD(p1, ref p2, ref p3, p4);
	}

	private void _0024plD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $plD
		this._0024plD(p1, p2, ref p3, ref p4);
	}

	private void _0024PlD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		int p5 = _0024JIb._0024KKd(0);
		List<int> affixIdList = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p5).AffixIdList;
		_0024RNB(affixIdList, p3, p4);
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PlD
		this._0024PlD(p1, p2, ref p3, ref p4);
	}

	private void _0024RNB(IEnumerable<int> p1, List<int> p2, List<int> p3)
	{
		foreach (int item in p1)
		{
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(item);
			if (configDataAffixInfo.Type == AffixType.AffixType_Buff)
			{
				switch (configDataAffixInfo.EffectTarget)
				{
				case AffixEffectTarget.AffixEffectTarget_Side:
					p2.AddRange(configDataAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Enemy:
					p3.AddRange(configDataAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Both:
					p2.AddRange(configDataAffixInfo.ParamList);
					p3.AddRange(configDataAffixInfo.ParamList);
					break;
				}
			}
		}
	}

	private IEnumerable<int> _0024qlD(BattleType p1)
	{
		int p2 = _0024JIb._0024lKd()[0];
		List<int> affixIdList = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p2).AffixIdList;
		return _0024sNB(affixIdList);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qlD
		return this._0024qlD(p1);
	}

	private IEnumerable<int> _0024sNB(IEnumerable<int> p1)
	{
		List<int> p2 = null;
		foreach (int item in p1)
		{
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(item);
			if (configDataAffixInfo.Type == AffixType.AffixType_EventTrigger)
			{
				LogicTools._0024vhb(ref p2);
				p2.AddRange(configDataAffixInfo.ParamList);
			}
		}
		if (p2 == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return p2;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompGDTribulationBase : GamePlayerCompBase, IGamePlayerCompGDTribulationBase, IGamePlayerComp, IGamePlayerGDTribulationBase, IGameEventPipeListener, ICustomizedProviderForBattle, ICustomizedFaBaoProviderForBattle, ICustomizedProviderForEquipSeparator
{
	private IGDTribulationDataContainerBase _0024KKb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerConditionBase m_compConditionBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompEquipSeparatorBase m_compEquipSeparatorBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IOperateLog m_operateLog;

	private static readonly List<GameEventIdDefine> _0024lKb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.CharacterInnerPointChange,
		GameEventIdDefine.CharacterLearnSkill,
		GameEventIdDefine.CharacterAdd,
		GameEventIdDefine.PlayerLevelUp
	};

	protected GamePlayerCompGDTribulationBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "GDTribulation";
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024KKb = _0024fQB()._0024PQd();
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compEquipSeparatorBase = _0024fQB()._0024ypD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compEventPipeBase._0024PsD(this);
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		m_compBattleBase._0024Kkd(this);
		m_compEquipSeparatorBase._0024lsD(this);
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		_0024ZUD(_1);
	}

	public ConfigDataGDTribulationEntryInfo _0024eUD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_GDTribulation);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			return null;
		}
		return ConfigDataGDTribulationEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024pIe());
	}

	private GDTribulationEntryInfo _0024buB(int _1)
	{
		if (_1 <= 0)
		{
			return _0024BuB();
		}
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return null;
		}
		if (!_0024cuB(configDataGDTribulationEntryInfo.ID, out var _))
		{
			return null;
		}
		return _0024KKb._0024wze(configDataGDTribulationEntryInfo.ID);
	}

	protected GDTribulationEntryInfo _0024BuB()
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = _0024eUD();
		if (configDataGDTribulationEntryInfo == null || configDataGDTribulationEntryInfo.IsResident)
		{
			return null;
		}
		if (!_0024cuB(configDataGDTribulationEntryInfo.ID, out var _))
		{
			return null;
		}
		return _0024KKb._0024wze(configDataGDTribulationEntryInfo.ID);
	}

	protected bool _0024cuB(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			_1 = 15251;
			return false;
		}
		if (!configDataGDTribulationEntryInfo.IsResident)
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo2 = _0024eUD();
			if (configDataGDTribulationEntryInfo2 == null || configDataGDTribulationEntryInfo2.ID != _1)
			{
				_1 = 15251;
				return false;
			}
		}
		if (_0024KKb._0024wze(_1) == null)
		{
			if (configDataGDTribulationEntryInfo.IsResident)
			{
				_0024UuB(configDataGDTribulationEntryInfo, m_compBasicCtxBase._0024NTd());
			}
			else
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_GDTribulation);
				_0024uuB(configDataGDTribulationEntryInfo, iLBOperationalActivityBase._0024RIe());
			}
		}
		return true;
	}

	protected void _0024CuB(int _1, int _1)
	{
		if (m_compCharacterBase._0024qmD(_1) != null)
		{
			GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
			if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && gDTribulationEntryInfo.Config.SPCharSetupCfg.SPCharIds.Contains(_1) && !gDTribulationEntryInfo.SPCharInfos.ContainsKey(_1))
			{
				_0024KKb._0024xze(_1, _1);
			}
		}
	}

	public bool _0024EUD(int _1, int _1, out int _1)
	{
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (!gDTribulationEntryInfo.Config.IsSupportLeader())
		{
			_1 = 15292;
			return false;
		}
		if (!gDTribulationEntryInfo.Config.LeaderIds.Contains(_1))
		{
			_1 = -111;
			return false;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(_1);
		if (configDataGDTribulationLeaderInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (gDTribulationEntryInfo.LeaderCharId == _1)
		{
			_1 = 15291;
			return false;
		}
		if (m_compCharacterBase._0024qmD(configDataGDTribulationLeaderInfo.CharId) == null)
		{
			_1 = 3200;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024duB(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo == null || configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			return false;
		}
		return gDTribulationEntryInfo.Config.IsSupportLeader();
	}

	public bool _0024fUD(int _1, int _1)
	{
		if (!_0024duB(_1, _1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(gDTribulationEntryInfo.LeaderCharId);
		if (configDataGDTribulationLeaderInfo == null)
		{
			return false;
		}
		List<int> list = _0024PuB(_1, _1);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		return list.Contains(configDataGDTribulationLeaderInfo.CharId);
	}

	public bool _0024FUD(int _1)
	{
		ConfigDataGDTribulationLeaderSkillInfo configDataGDTribulationLeaderSkillInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderSkillInfo(_1);
		if (configDataGDTribulationLeaderSkillInfo == null)
		{
			return false;
		}
		int _2;
		return m_compConditionBase._0024aPD(configDataGDTribulationLeaderSkillInfo.UnlockCond, out _2);
	}

	public bool _0024gUD(int _1, int _1, int _1, out int _1)
	{
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (!gDTribulationEntryInfo.Config.Levelds.Contains(_1))
		{
			_1 = 15270;
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo == null || (configDataGDTribulationLevelInfo.DialogInfo == null && configDataGDTribulationLevelInfo.NormalBattleInfo == null && configDataGDTribulationLevelInfo.ChallengeBattleInfo == null && configDataGDTribulationLevelInfo.BossBattleInfo == null))
		{
			_1 = 15270;
			return false;
		}
		if (_0024fUD(_1, _1))
		{
			_1 = 15294;
			return false;
		}
		if (configDataGDTribulationLevelInfo.PreLevelID > 0 && (!gDTribulationEntryInfo.LevelInfos.TryGetValue(configDataGDTribulationLevelInfo.PreLevelID, out var value) || !value.FirstPass))
		{
			_1 = 15271;
			return false;
		}
		if (configDataGDTribulationLevelInfo.StartWeeks > 0 && gDTribulationEntryInfo._0024vib())
		{
			DateTime dateTime = gDTribulationEntryInfo.StartTime.AddDays(configDataGDTribulationLevelInfo.StartWeeks * 7);
			if (m_compBasicCtxBase._0024NTd() < dateTime)
			{
				_1 = 15283;
				return false;
			}
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle || configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			int num = 0;
			if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
			{
				num = configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleRecordNum;
			}
			else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
			{
				num = configDataGDTribulationLevelInfo.BossBattleInfo.BattleRecordNum;
			}
			if (gDTribulationEntryInfo.LevelInfos.TryGetValue(_1, out var value2) && value2.BattleRecordInfos.Count >= num)
			{
				_1 = 15272;
				return false;
			}
			if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
			{
				if (value2 == null || value2.BattleRecordInfos.Count == 0)
				{
					GDChallengeLevelInfo gDChallengeLevelInfo = configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.get_Item(0);
					if (_1 != gDChallengeLevelInfo.Diff)
					{
						_1 = -33;
						return false;
					}
				}
				else
				{
					if (configDataGDTribulationLevelInfo.ChallengeBattleInfo.GetLevelInfoOfDiff(_1) == null)
					{
						_1 = -33;
						return false;
					}
					GDChallengeLevelInfo levelInfoOfDiff = configDataGDTribulationLevelInfo.ChallengeBattleInfo.GetLevelInfoOfDiff(_1 - 1);
					if (levelInfoOfDiff != null && !value2._0024AIb(levelInfoOfDiff.Diff))
					{
						_1 = 15289;
						return false;
					}
				}
			}
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle && (_1 < 1 || _1 > 2))
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	protected void _0024DuB(int _1, int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo == null)
		{
			return;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024KKb._0024dZe(_1, _1, _1: true);
		if (gDTribulationLevelInfo == null)
		{
			return;
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
		{
			if (!gDTribulationLevelInfo.FirstPass)
			{
				_0024KKb._0024DZe(_1, _1);
			}
			return;
		}
		int num = 0;
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_NormalBattle)
		{
			num = configDataGDTribulationLevelInfo.NormalBattleInfo.BattleSceneID;
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			num = configDataGDTribulationLevelInfo.ChallengeBattleInfo.GetLevelInfoOfDiff(_1).BattleSceneId;
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			num = ((_1 == 1) ? configDataGDTribulationLevelInfo.BossBattleInfo.NormalBattleID : configDataGDTribulationLevelInfo.BossBattleInfo.HardBattleID);
		}
		m_compBattleBase._0024JJd(BattleType.BattleType_GDTribulation, _1, _1, _1, num);
		m_operateLog.OutputFightOperateLog(num, BattleType.BattleType_GDTribulation, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected int _0024euB()
	{
		return m_compBattleBase._0024IJd(3);
	}

	protected int _0024EuB()
	{
		return m_compBattleBase._0024IJd(0);
	}

	protected int _0024fuB()
	{
		return m_compBattleBase._0024IJd(1);
	}

	protected int _0024FuB()
	{
		return m_compBattleBase._0024IJd(2);
	}

	protected void _0024guB(int _1, int _1, int _1, List<int> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024KKb._0024dZe(_1, _1, _1: true);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null)
		{
			return;
		}
		int num = _0024FuB();
		foreach (int item2 in _1)
		{
			m_compBattleBase._0024WJd(item2);
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle || configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo = new GDTribulationBattleRecordInfo();
			gDTribulationBattleRecordInfo.Difficulty = num;
			gDTribulationBattleRecordInfo.TurnCount = _1.m_battleTurnCount;
			gDTribulationBattleRecordInfo.DiedCharNum = _1._0024KEb();
			foreach (int item3 in _1._0024LEb(m_compBasicCtxBase._0024ojD()))
			{
				IStaticActor staticActor = _0024RuB(gDTribulationEntryInfo.Config.ESType, item3);
				if (staticActor != null)
				{
					CharSimpleInfo item = staticActor._0024nLD();
					gDTribulationBattleRecordInfo.CharInfos.Add(item);
					if (gDTribulationEntryInfo.SPCharInfos.TryGetValue(item3, out var value))
					{
						gDTribulationBattleRecordInfo.SPCharIds.set_Item(item3, value.TreasureIdEquiped);
					}
				}
			}
			List<PlayerTeamBattleFormationInfo.ReInforceItem> list = m_compBattleBase._0024Hkd(_1);
			if (list != null)
			{
				gDTribulationBattleRecordInfo.ReInforceSkills.AddRange(list);
			}
			if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
			{
				_0024huB(m_compBasicCtxBase._0024ojD(), _1, gDTribulationBattleRecordInfo, configDataGDTribulationLevelInfo.BossBattleInfo);
			}
			_0024KKb._0024eZe(_1, _1, gDTribulationBattleRecordInfo);
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			_0024GuB(gDTribulationEntryInfo, gDTribulationLevelInfo, configDataGDTribulationLevelInfo.ChallengeBattleInfo);
			if (!gDTribulationLevelInfo.FirstPass)
			{
				m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.GDTribulationChallengeBattleFirstPass, _1, _1));
			}
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			int num2 = gDTribulationEntryInfo._0024xib(gDTribulationEntryInfo.Config.BossBattleLevelIds);
			if (num2 > gDTribulationEntryInfo.BossBattleTotalScoreMax)
			{
				_0024KKb._0024gZe(_1, num2);
			}
			if (num2 > 0 && !gDTribulationEntryInfo._0024vib())
			{
				_0024vuB(gDTribulationEntryInfo.Config);
			}
		}
		if (!gDTribulationLevelInfo.FirstPass)
		{
			_0024KKb._0024DZe(_1, _1);
		}
		m_compBattleBase._0024Ckd(BattleType.BattleType_GDTribulation, _1, _1._0024MEb());
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.GDTribulationBattleFinished, _1, _1, num));
		Dictionary<string, object> dictionary = _1._0024dEb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		List<int> list2 = new List<int>();
		dictionary.set_Item("champion", (object)list2);
		if (_0024duB(_1, _1) && gDTribulationEntryInfo.LeaderCharId > 0)
		{
			list2.Add(gDTribulationEntryInfo.LeaderCharId);
		}
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_GDTribulation, _1.m_controlTypes.get_Item(0), BattleResult.Win, _1, _1._0024MEb(), null, null, text);
		m_compBattleBase._0024pJd();
	}

	private void _0024GuB(GDTribulationEntryInfo _1, GDTribulationLevelInfo _1, ConfigDataGDTribulationChallengeBattleInfo _1)
	{
		if (_1 == null || _1.Config == null || _1 == null || _1 == null)
		{
			return;
		}
		List<int> list = new List<int>();
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (LimitTreasureInfo item in _1.LimitTreasureInfo)
		{
			if (_1.LimitTreasureInfos.ContainsKey(item.TId))
			{
				continue;
			}
			if (item.StartWeeks == 0 && item.EndWeeks == 0 && item.PassRecordNum == 0)
			{
				list.Add(item.TId);
			}
			else
			{
				if (_1.BattleRecordInfos.Count < item.PassRecordNum)
				{
					continue;
				}
				if (item.EndWeeks > 0)
				{
					DateTime dateTime2 = _1.StartTime.AddDays(item.EndWeeks * 7);
					if (dateTime <= dateTime2)
					{
						list.Add(item.TId);
					}
				}
				else
				{
					list.Add(item.TId);
				}
			}
		}
		if (list.Count > 0)
		{
			_0024KKb._0024fZe(_1.Id, _1.LevelID, list);
		}
	}

	private void _0024huB(string _1, BattleResultStatInfo _1, GDTribulationBattleRecordInfo _1, ConfigDataGDTribulationBossBattleInfo _1)
	{
		if (_1 != null && _1 != null && _1 != null)
		{
			float num = ((_1.Difficulty == 1) ? _1.NormalScoreBase : _1.HardScoreBase);
			float num2 = (float)((_1.Difficulty == 1) ? _1.NormalBaseScorePara : _1.HardBaseScorePara) * 1f / (float)(_1.m_battleTurnCount + _1.ParamateRound);
			float num3 = 1f - (float)_1.m_actionCount * 1f / (float)_1.ParamateTurn;
			int num4 = _1._0024mEb(_1);
			int num5 = ((_1.Difficulty == 1) ? _1.NormalBattleID : _1.HardBattleID);
			int num6 = Math.Max(ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num5).AttackTeamFormationMax - num4, 0);
			float num7 = 1f + (float)num6 * 15f / (float)_1.ParamateTeam;
			int num8 = _1._0024KEb();
			float num9 = 1f + (20f - (float)num8 * 10f) / (float)_1.ParamateDeath;
			float num10 = 1f * (float)_1.SPCharIds.Count;
			int score = (int)Math.Ceiling(num + num2 * num3 * num7 * num9 + num10 * (float)_1.ParamateSPHero);
			_1.Score = score;
		}
	}

	public bool _0024GUD(int _1, int _1, int _1, out int _1)
	{
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024KKb._0024dZe(_1, _1);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null)
		{
			_1 = 15273;
			return false;
		}
		if (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle && configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			_1 = 15274;
			return false;
		}
		if (_1 < 0 || _1 >= gDTribulationLevelInfo.BattleRecordInfos.Count)
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	protected void _0024HuB(int _1, int _1, int _1)
	{
		_0024KKb._0024EZe(_1, _1, _1);
	}

	public bool _0024hUD(int _1, int _1, int _1, out int _1)
	{
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024KKb._0024dZe(_1, _1);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null)
		{
			_1 = 15270;
			return false;
		}
		if (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle || configDataGDTribulationLevelInfo.ChallengeBattleInfo == null)
		{
			_1 = 15277;
			return false;
		}
		bool value = false;
		if (!gDTribulationLevelInfo.LimitTreasureInfos.TryGetValue(_1, out value))
		{
			_1 = 15275;
			return false;
		}
		if (value)
		{
			_1 = 15276;
			return false;
		}
		return true;
	}

	protected void _0024iuB(int _1, int _1, int _1)
	{
		_0024KKb._0024FZe(_1, _1, _1);
	}

	public bool _0024HUD(int _1, int _1, out int _1)
	{
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		ConfigDataGDTribulationCreditRewardInfo creditRewardInfo = ConfigDataGDTribulationCreditRewardInfo.GetCreditRewardInfo(gDTribulationEntryInfo.Config.BossCreditGroupId, _1);
		if (creditRewardInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_1 <= gDTribulationEntryInfo.BossBattleGetCreditStage)
		{
			_1 = 15279;
			return false;
		}
		if (gDTribulationEntryInfo.BossBattleTotalScoreMax < creditRewardInfo.StageCredit)
		{
			_1 = 15280;
			return false;
		}
		return true;
	}

	protected void _0024IuB(int _1, int _1)
	{
		_0024KKb._0024GZe(_1, _1);
	}

	public bool _0024iUD(int _1, int _1, out int _1)
	{
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
		if (!faBaoSetupCfg.FaBaoSlotIds.Contains(_1))
		{
			_1 = 15252;
			return false;
		}
		if (gDTribulationEntryInfo.UnlockFaBaoSlotIds.Contains(_1))
		{
			_1 = 15255;
			return false;
		}
		ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(_1);
		if (configDataGDTribulationFaBaoInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (configDataGDTribulationFaBaoInfo.PreFaBaoID > 0 && !gDTribulationEntryInfo.UnlockFaBaoSlotIds.Contains(configDataGDTribulationFaBaoInfo.PreFaBaoID))
		{
			_1 = 15254;
			return false;
		}
		if (configDataGDTribulationFaBaoInfo.StudyNeedPoints > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.SlotPointItemId);
			if (configDataItemInfo == null)
			{
				_1 = 15253;
				return false;
			}
			if (!m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataGDTribulationFaBaoInfo.StudyNeedPoints))
			{
				_1 = 15253;
				return false;
			}
		}
		return true;
	}

	protected void _0024juB(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null)
		{
			_0024KKb._0024yze(_1, _1);
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(_1);
			if (configDataGDTribulationFaBaoInfo.StudyNeedPoints > 0)
			{
				ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.SlotPointItemId);
				m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataGDTribulationFaBaoInfo.StudyNeedPoints, GameFunctionType.GameFunctionType_GDTribulationFaBao, _1.ToString() ?? "");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("node", (object)_1);
			m_operateLog.OutputGDTribulationOperateLog(_1, 1, gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId, 1, dictionary);
		}
	}

	public bool _0024IUD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		if (_1 < 0)
		{
			_1 = -33;
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
		int num = gDTribulationEntryInfo._0024yib(_1);
		int num2 = 0;
		int num3 = 0;
		if (_1 == 0)
		{
			FaBaoStrengthLevelInfo faBaoStrengthLevelInfo = _0024JuB(faBaoSetupCfg.FaBaoStrengthIds, _1, num + 1);
			if (faBaoStrengthLevelInfo == null)
			{
				_1 = 15285;
				return false;
			}
			num2 = faBaoStrengthLevelInfo.NeedPoints;
			num3 = faBaoStrengthLevelInfo.FaBaoLevel;
		}
		else
		{
			if (_1 <= num)
			{
				_1 = -33;
				return false;
			}
			if (_0024JuB(faBaoSetupCfg.FaBaoStrengthIds, _1, _1) == null)
			{
				_1 = -33;
				return false;
			}
			for (int i = num + 1; i <= _1; i++)
			{
				FaBaoStrengthLevelInfo faBaoStrengthLevelInfo2 = _0024JuB(faBaoSetupCfg.FaBaoStrengthIds, _1, i);
				if (faBaoStrengthLevelInfo2 != null)
				{
					num2 += faBaoStrengthLevelInfo2.NeedPoints;
					num3 = faBaoStrengthLevelInfo2.FaBaoLevel;
				}
			}
		}
		if (num2 > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.StrengthPointItemId);
			if (configDataItemInfo == null)
			{
				_1 = 3005;
				return false;
			}
			if (!m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataItemInfo.ID, num2))
			{
				_1 = 15286;
				return false;
			}
		}
		if (num3 > 0 && num3 > gDTribulationEntryInfo.FaBaoLevel)
		{
			_1 = 15290;
			return false;
		}
		return true;
	}

	protected FaBaoStrengthLevelInfo _0024JuB(List<int> _1, int _1, int _1)
	{
		if (_1 == null || _1 < 0)
		{
			return null;
		}
		foreach (int item in _1)
		{
			ConfigDataGDTribulationFabaoStrengthInfo configDataGDTribulationFabaoStrengthInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFabaoStrengthInfo(item);
			if (configDataGDTribulationFabaoStrengthInfo != null && configDataGDTribulationFabaoStrengthInfo.SType == (GDTribulationFabaoStrengthType)_1)
			{
				if (_1 + 1 > configDataGDTribulationFabaoStrengthInfo.LevelInfos.Count)
				{
					return null;
				}
				return configDataGDTribulationFabaoStrengthInfo.LevelInfos.get_Item(_1);
			}
		}
		return null;
	}

	protected void _0024kuB(int _1, int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
		int num = gDTribulationEntryInfo._0024yib(_1);
		int num2 = 0;
		if (_1 == 0)
		{
			num2 = _0024JuB(faBaoSetupCfg.FaBaoStrengthIds, _1, num + 1).NeedPoints;
		}
		else
		{
			for (int i = num + 1; i <= _1; i++)
			{
				FaBaoStrengthLevelInfo faBaoStrengthLevelInfo = _0024JuB(faBaoSetupCfg.FaBaoStrengthIds, _1, i);
				if (faBaoStrengthLevelInfo != null)
				{
					num2 += faBaoStrengthLevelInfo.NeedPoints;
				}
			}
		}
		if (num2 > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.StrengthPointItemId);
			m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, num2, GameFunctionType.GameFunctionType_GDTribulationFaBao);
		}
		_0024KKb._0024Yze(_1, _1, (_1 == 0) ? (num + 1) : _1);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("node", (object)_1);
		m_operateLog.OutputGDTribulationOperateLog(_1, 1, gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId, 1, dictionary);
	}

	protected void _0024KuB(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return;
		}
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
		if ((_1 & 1) > 0)
		{
			int num = 0;
			foreach (int unlockFaBaoSlotId in gDTribulationEntryInfo.UnlockFaBaoSlotIds)
			{
				ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(unlockFaBaoSlotId);
				if (configDataGDTribulationFaBaoInfo != null)
				{
					num += configDataGDTribulationFaBaoInfo.StudyNeedPoints;
				}
			}
			if (num > 0)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.SlotPointItemId);
				m_compBagBase._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, num, GameFunctionType.GameFunctionType_GDTribulationFaBao);
			}
			List<int> list = new List<int>();
			foreach (int faBaoSlotId in faBaoSetupCfg.FaBaoSlotIds)
			{
				ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(faBaoSlotId);
				if (configDataGDTribulationFaBaoInfo2 != null && configDataGDTribulationFaBaoInfo2.PreFaBaoID <= 0 && configDataGDTribulationFaBaoInfo2.StudyNeedPoints <= 0 && !list.Contains(faBaoSlotId))
				{
					list.Add(faBaoSlotId);
				}
			}
			_0024KKb._0024zze(_1, list);
		}
		if ((_1 & 2) > 0)
		{
			int num2 = 0;
			foreach (KeyValuePair<int, int> strengthLevelInfo in gDTribulationEntryInfo.StrengthLevelInfos)
			{
				int value = strengthLevelInfo.Value;
				for (int i = 1; i <= value; i++)
				{
					FaBaoStrengthLevelInfo faBaoStrengthLevelInfo = _0024JuB(faBaoSetupCfg.FaBaoStrengthIds, strengthLevelInfo.Key, i);
					if (faBaoStrengthLevelInfo != null)
					{
						num2 += faBaoStrengthLevelInfo.NeedPoints;
					}
				}
			}
			if (num2 > 0)
			{
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.StrengthPointItemId);
				m_compBagBase._0024mhD(configDataItemInfo2.ItemType, configDataItemInfo2.ID, num2, GameFunctionType.GameFunctionType_GDTribulationFaBao);
			}
			_0024KKb._0024Zze(_1);
		}
		m_operateLog.OutputGDTribulationOperateLog(_1, 1, gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId, 2, null);
	}

	public IStaticActor _0024jUD(int _1, int _1)
	{
		if (!_0024cuB(_1, out var _))
		{
			return null;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		return _0024RuB(gDTribulationEntryInfo.Config.ESType, _1);
	}

	public bool _0024JUD(int _1, int _1, out int _1)
	{
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			_1 = 15260;
			return false;
		}
		IStaticActor staticActor = _0024jUD(_1, _1);
		if (staticActor == null)
		{
			_1 = 1026;
			return false;
		}
		ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
		if (staticActor._0024Amd().Point + value.UpInnerCosts >= sPCharSetupCfg.SkillPointMax)
		{
			_1 = 15261;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		int needSPPoints = sPCharSetupCfg.GetNeedSPPoints(value.UpInnerCosts + 1);
		if (configDataItemInfo == null || !m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataItemInfo.ID, needSPPoints))
		{
			_1 = 15262;
			return false;
		}
		return true;
	}

	protected void _0024luB(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			int num = _0024jUD(_1, _1)._0024Amd().Point + value.UpInnerCosts + 1;
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
			int needSPPoints = sPCharSetupCfg.GetNeedSPPoints(value.UpInnerCosts + 1);
			m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, needSPPoints, GameFunctionType.GameFunctionType_GDTribulationSPChar, $"{_1}_{num}");
			_0024KKb._0024aZe(_1, _1);
		}
	}

	private void _0024LuB(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			return;
		}
		IStaticActor staticActor = _0024jUD(_1, _1);
		if (staticActor == null)
		{
			return;
		}
		ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		int num = staticActor._0024Amd().Point + value.UpInnerCosts;
		if (num <= sPCharSetupCfg.SkillPointMax)
		{
			return;
		}
		int num2 = 20;
		while (num - sPCharSetupCfg.SkillPointMax > 0 && num2 > 0)
		{
			int num3 = num - staticActor._0024Amd().Point;
			int needSPPoints = sPCharSetupCfg.GetNeedSPPoints(num3);
			_0024KKb._0024AZe(_1, _1, 1);
			if (configDataItemInfo != null)
			{
				m_compBagBase._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, needSPPoints, GameFunctionType.GameFunctionType_GDTribulationSPChar, $"{_1}_{num - 1}");
			}
			num--;
			num2--;
		}
	}

	public bool _0024kUD(int _1, int _1, int _1, bool _1, out int _1)
	{
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			_1 = 15260;
			return false;
		}
		IStaticActor staticActor = _0024jUD(_1, _1);
		if (staticActor == null)
		{
			_1 = 1026;
			return false;
		}
		if (_1)
		{
			if (staticActor._0024MhC().ContainsNoLinq(_1))
			{
				_1 = 15263;
				return false;
			}
			if (value.Study3CActiveSkillIds.ContainsNoLinq(_1))
			{
				_1 = 15264;
				return false;
			}
		}
		else
		{
			if (staticActor._0024QhC().ContainsNoLinq(_1))
			{
				_1 = 15263;
				return false;
			}
			if (value.Study3CPassiveSkillIds.ContainsNoLinq(_1))
			{
				_1 = 15264;
				return false;
			}
		}
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(_1, _1);
		if (innerForceArcaneSkillConf == null || innerForceArcaneSkillConf.Skill2 != _1)
		{
			_1 = 15265;
			return false;
		}
		if (innerForceArcaneSkillConf.IsActive2 != _1)
		{
			_1 = 15265;
			return false;
		}
		ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		if (configDataItemInfo == null || !m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataItemInfo.ID, sPCharSetupCfg.Study3CNeedSp))
		{
			_1 = 15262;
			return false;
		}
		return true;
	}

	protected void _0024muB(int _1, int _1, int _1, bool _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var _))
		{
			_0024KKb._0024bZe(_1, _1, _1, _1);
			m_compEquipSeparatorBase._0024KsD(gDTribulationEntryInfo.Config.ESType, _1, _1, _1);
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
			if (configDataItemInfo != null)
			{
				m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, sPCharSetupCfg.Study3CNeedSp, GameFunctionType.GameFunctionType_GDTribulationSPCharSkill, $"{_1}_{_1}");
			}
		}
	}

	private void _0024MuB(int _1, int _1, int _1, bool _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var _) && _0024KKb._0024BZe(_1, _1, _1, _1))
		{
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
			if (configDataItemInfo != null)
			{
				m_compBagBase._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, sPCharSetupCfg.Study3CNeedSp, GameFunctionType.GameFunctionType_GDTribulationSPCharSkill, $"{_1}_{_1}");
			}
		}
	}

	public bool _0024KUD(int _1, int _1, int _1, bool _1, out List<int> _1, out int _1)
	{
		_1 = new List<int>();
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			_1 = 15260;
			return false;
		}
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(_1);
		if (!gDTribulationEntryInfo.Config.TreasureIds.ContainsNoLinq(_1) || configDataGDTribulationTreasureInfo == null)
		{
			_1 = 15266;
			return false;
		}
		int num = gDTribulationEntryInfo._0024Wib(_1);
		if (_1)
		{
			if (num == _1)
			{
				_1 = 15267;
				return false;
			}
		}
		else if (num <= 0 || num != _1)
		{
			_1 = 15268;
			return false;
		}
		if (_1)
		{
			IStaticActor staticActor = _0024jUD(_1, _1);
			if (staticActor == null)
			{
				_1 = 1026;
				return false;
			}
			if (configDataGDTribulationTreasureInfo.LimitCareers.Count > 0)
			{
				bool flag = false;
				foreach (CareerType limitCareer in configDataGDTribulationTreasureInfo.LimitCareers)
				{
					if (staticActor._0024eFC() == limitCareer)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					_1 = 15269;
					return false;
				}
			}
			if (configDataGDTribulationTreasureInfo.LimitAchievementIds.Count > 0)
			{
				foreach (int limitAchievementId in configDataGDTribulationTreasureInfo.LimitAchievementIds)
				{
					if (!m_compBattleBase._0024wJd(limitAchievementId))
					{
						_1 = 15269;
						return false;
					}
				}
			}
			int num2 = 0;
			if (value.TreasureIdEquiped > 0)
			{
				ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(value.TreasureIdEquiped);
				if (configDataGDTribulationTreasureInfo2 != null)
				{
					num2 -= configDataGDTribulationTreasureInfo2.EquipNeedSp;
				}
			}
			if (num <= 0)
			{
				num2 += configDataGDTribulationTreasureInfo.EquipNeedSp;
			}
			if (num2 > 0)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
				if (configDataItemInfo == null || !m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataItemInfo.ID, num2))
				{
					_1 = 15262;
					return false;
				}
			}
			if (num > 0)
			{
				_0024nuB(gDTribulationEntryInfo, num, out var _2);
				if (_2 != null && _2.Count > 0)
				{
					foreach (int item in _2)
					{
						if (!_1.Contains(item))
						{
							_1.Add(item);
						}
					}
				}
			}
			if (value.TreasureIdEquiped > 0)
			{
				_0024nuB(gDTribulationEntryInfo, value.CharId, out var _3);
				if (_3 != null && _3.Count > 0)
				{
					foreach (int item2 in _3)
					{
						if (!_1.Contains(item2))
						{
							_1.Add(item2);
						}
					}
				}
			}
		}
		else
		{
			_0024nuB(gDTribulationEntryInfo, value.CharId, out _1);
		}
		return true;
	}

	private void _0024nuB(GDTribulationEntryInfo _1, int _1, out List<int> _1)
	{
		_1 = new List<int>();
		if (_1 == null || _1.Config == null || _1 <= 0)
		{
			return;
		}
		foreach (int bossBattleLevelId in _1.Config.BossBattleLevelIds)
		{
			if (!_1.LevelInfos.TryGetValue(bossBattleLevelId, out var value))
			{
				continue;
			}
			foreach (GDTribulationBattleRecordInfo battleRecordInfo in value.BattleRecordInfos)
			{
				if (battleRecordInfo.SPCharIds.ContainsKey(_1))
				{
					_1.Add(bossBattleLevelId);
					break;
				}
			}
		}
	}

	protected void _0024NuB(int _1, int _1, int _1, bool _1, List<int> _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			return;
		}
		int num = gDTribulationEntryInfo._0024Wib(_1);
		int treasureIdEquiped = value.TreasureIdEquiped;
		int num2 = 0;
		if (_1 && value.TreasureIdEquiped > 0)
		{
			ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(value.TreasureIdEquiped);
			if (configDataGDTribulationTreasureInfo != null)
			{
				num2 -= configDataGDTribulationTreasureInfo.EquipNeedSp;
			}
		}
		_0024KKb._0024cZe(_1, _1, _1, _1, _1);
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		if (configDataItemInfo != null)
		{
			if (_1)
			{
				if (num <= 0)
				{
					num2 += configDataGDTribulationTreasureInfo2.EquipNeedSp;
				}
				if (num2 > 0)
				{
					m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, num2, GameFunctionType.GameFunctionType_GDTribulationTreasure, $"{_1}_{_1}");
				}
				else if (num2 < 0)
				{
					m_compBagBase._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, -1 * num2, GameFunctionType.GameFunctionType_GDTribulationTreasure, $"{_1}_{_1}");
				}
			}
			else
			{
				m_compBagBase._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataGDTribulationTreasureInfo2.EquipNeedSp, GameFunctionType.GameFunctionType_GDTribulationTreasure, $"{_1}_{_1}");
			}
		}
		if (_1)
		{
			if (num > 0)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.set_Item("character", (object)num);
				dictionary.set_Item("treasure", (object)_1);
				m_operateLog.OutputGDTribulationOperateLog(_1, 2, num, 2, dictionary);
			}
			if (treasureIdEquiped > 0)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.set_Item("character", (object)_1);
				dictionary2.set_Item("treasure", (object)treasureIdEquiped);
				m_operateLog.OutputGDTribulationOperateLog(_1, 2, _1, 2, dictionary2);
			}
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
			dictionary3.set_Item("character", (object)_1);
			dictionary3.set_Item("treasure", (object)_1);
			m_operateLog.OutputGDTribulationOperateLog(_1, 2, _1, 1, dictionary3);
		}
		else
		{
			Dictionary<string, object> dictionary4 = new Dictionary<string, object>();
			dictionary4.set_Item("character", (object)_1);
			dictionary4.set_Item("treasure", (object)_1);
			m_operateLog.OutputGDTribulationOperateLog(_1, 2, _1, 2, dictionary4);
		}
	}

	public bool _0024lUD(int _1, int _1, out List<int> _1, out int _1)
	{
		_1 = new List<int>();
		if (!_0024cuB(_1, out _1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var _))
		{
			_1 = 15260;
			return false;
		}
		_0024nuB(gDTribulationEntryInfo, _1, out _1);
		return true;
	}

	protected void _0024ouB(int _1, int _1, List<int> _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			return;
		}
		int treasureIdEquiped = value.TreasureIdEquiped;
		List<int> list = new List<int>(value.Study3CActiveSkillIds);
		list.AddRange(value.Study3CPassiveSkillIds);
		int num = value.UpInnerCosts;
		_0024KKb._0024CZe(_1, _1, _1);
		m_compEquipSeparatorBase._0024ksD(gDTribulationEntryInfo.Config.ESType, _1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		if (configDataItemInfo == null)
		{
			return;
		}
		if (treasureIdEquiped > 0)
		{
			ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(treasureIdEquiped);
			m_compBagBase._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataGDTribulationTreasureInfo.EquipNeedSp, GameFunctionType.GameFunctionType_GDTribulationTreasure, $"{_1}_{treasureIdEquiped}");
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("character", (object)_1);
			dictionary.set_Item("treasure", (object)treasureIdEquiped);
			m_operateLog.OutputGDTribulationOperateLog(_1, 2, _1, 2, dictionary);
		}
		if (list.Count > 0)
		{
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			foreach (int item in list)
			{
				int study3CNeedSp = sPCharSetupCfg.Study3CNeedSp;
				m_compBagBase._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, study3CNeedSp, GameFunctionType.GameFunctionType_GDTribulationSPCharSkill, $"{_1}_{item}");
			}
		}
		if (num > 0)
		{
			IStaticActor staticActor = _0024jUD(_1, _1);
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg2 = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			int num2 = 20;
			while (num > 0 && num2 > 0)
			{
				int num3 = staticActor?._0024Amd().Point ?? 0;
				num3 += num;
				int needSPPoints = sPCharSetupCfg2.GetNeedSPPoints(num);
				m_compBagBase._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, needSPPoints, GameFunctionType.GameFunctionType_GDTribulationSPChar, $"{_1}_{num3}");
				num--;
				num2--;
			}
		}
	}

	public bool _0024LUD(int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataGDTribulationChallengeInfo configDataGDTribulationChallengeInfo = _0024puB();
		if (configDataGDTribulationChallengeInfo == null)
		{
			_1 = 6907;
			return false;
		}
		if (_1 < 1 || _1 > configDataGDTribulationChallengeInfo.Rewards.Count)
		{
			_1 = -33;
			return false;
		}
		if (_0024KKb._0024JZe(configDataGDTribulationChallengeInfo.ActivityId).RewardGet >= _1)
		{
			_1 = 15287;
			return false;
		}
		if (configDataGDTribulationChallengeInfo.Rewards.get_Item(_1 - 1).UserNum > _1)
		{
			_1 = 15288;
			return false;
		}
		return true;
	}

	protected int _0024OuB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			return 0;
		}
		return iLBOperationalActivityBase._0024pIe();
	}

	public ConfigDataGDTribulationChallengeInfo _0024puB()
	{
		int num = _0024OuB();
		if (num == 0)
		{
			return null;
		}
		if (!ConfigDataGDTribulationChallengeInfo.ActivityId2ContentDict.TryGetValue(num, out var value))
		{
			return null;
		}
		return value;
	}

	public GDTribulationEntryInfo _0024mUD(int _1)
	{
		return _0024KKb._0024wze(_1);
	}

	public void _0024MUD(int _1)
	{
		_0024KKb._0024KZe(_1);
	}

	public void _0024nUD(int _1, int _1)
	{
		_0024KKb._0024lZe(_1, _1);
	}

	public void _0024NUD(int _1)
	{
		_0024KKb._0024LZe(_1);
	}

	public void _0024oUD(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.Config.Levelds.Contains(_1))
		{
			return;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		while (configDataGDTribulationLevelInfo != null)
		{
			_0024KKb._0024DZe(_1, configDataGDTribulationLevelInfo.ID);
			if (configDataGDTribulationLevelInfo.PreLevelID > 0)
			{
				configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(configDataGDTribulationLevelInfo.PreLevelID);
				continue;
			}
			break;
		}
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_GDTribulation;
	}

	private bool _0024OUD(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_GDTribulation)
		{
			int num = _0024EuB();
			int num2 = _0024fuB();
			_0024KKb._0024dZe(num, num2);
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(num2);
			if (configDataGDTribulationLevelInfo != null && configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_NormalBattle)
			{
				_1 = 0;
				return true;
			}
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OUD
		return this._0024OUD(_1, out _1);
	}

	private IEnumerable<int> _0024pUD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_GDTribulation)
		{
			int num = _0024EuB();
			int num2 = _0024fuB();
			return _0024PuB(num, num2);
		}
		return new List<int>();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pUD
		return this._0024pUD(_1);
	}

	private List<int> _0024PuB(int _1, int _1)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024KKb._0024dZe(_1, _1);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null || (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle && configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle))
		{
			return new List<int>();
		}
		HashSet<int> hashSet = new HashSet<int>();
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			gDTribulationLevelInfo._0024Zib(hashSet);
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
			gDTribulationEntryInfo._0024Xib(gDTribulationEntryInfo.Config.BossBattleLevelIds, hashSet);
		}
		return hashSet.ToList();
	}

	private BattleBase _0024PUD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4GDTribulation(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PUD
		return this._0024PUD(_1, _1);
	}

	private void _0024qUD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qUD
		this._0024qUD(_1);
	}

	private void _0024QUD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QUD
		this._0024QUD(_1, out _1);
	}

	private BattleCamp _0024rUD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rUD
		return this._0024rUD(_1);
	}

	private bool _0024RUD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_GDTribulation)
		{
			int num = _0024EuB();
			int num2 = _0024fuB();
			return _0024quB(num, num2);
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RUD
		return this._0024RUD(_1);
	}

	private bool _0024quB(int _1, int _1)
	{
		if (!_0024duB(_1, _1))
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_0024euB());
		if (configDataBattleSceneInfo == null)
		{
			return true;
		}
		return !configDataBattleSceneInfo.IsSkipInit;
	}

	private bool _0024sUD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		if (_1 == BattleType.BattleType_GDTribulation)
		{
			int num = _0024EuB();
			int num2 = _0024fuB();
			GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(num);
			if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
			{
				throw new NotImplementedException();
			}
			_1 = 0;
			if (_0024quB(num, num2))
			{
				int num3 = _0024euB();
				if (_0024QuB(num, num2, num3, _1) <= 0)
				{
					_1 = 15293;
					return false;
				}
			}
			return true;
		}
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sUD
		return this._0024sUD(_1, _1, out _1);
	}

	private int _0024QuB(int _1, int _1, int _1, List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(_1);
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024KKb._0024dZe(_1, _1);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null)
		{
			return num;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(gDTribulationEntryInfo.LeaderCharId);
		if (configDataGDTribulationLeaderInfo == null)
		{
			return num;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null || configDataGDTribulationLevelInfo.LeaderFormationPos < 0 || configDataGDTribulationLevelInfo.LeaderFormationPos >= configDataBattleSceneInfo.AttackTeamFormationGrids.Count)
		{
			return num;
		}
		ConfActorPose confActorPose = configDataBattleSceneInfo.AttackTeamFormationGrids.get_Item(configDataGDTribulationLevelInfo.LeaderFormationPos);
		foreach (PlayerTeamBattleFormationInfo.Item item in _1)
		{
			if (item.m_location.HasValue && item.m_location.HasValue && item.m_location.Value.X == confActorPose.X && item.m_location.Value.Y == confActorPose.Y)
			{
				num = item.m_charIntanceInfo.m_charId;
				break;
			}
		}
		if (configDataGDTribulationLeaderInfo.CharId != num)
		{
			num = 0;
		}
		return num;
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024SUD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SUD
		this._0024SUD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024tUD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tUD
		this._0024tUD(_1, ref _1, ref _1, _1);
	}

	private void _0024TUD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != BattleType.BattleType_GDTribulation)
		{
			return;
		}
		int num = _0024EuB();
		int num2 = _0024fuB();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(num);
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024KKb._0024dZe(num, num2);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(num2);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null || configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
		{
			return;
		}
		ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
		foreach (KeyValuePair<int, GDTribulationSPCharInfo> sPCharInfo in gDTribulationEntryInfo.SPCharInfos)
		{
			GDTribulationSPCharInfo value = sPCharInfo.Value;
			if (value.TreasureIdEquiped > 0)
			{
				ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(value.TreasureIdEquiped);
				if (configDataGDTribulationTreasureInfo != null && configDataGDTribulationTreasureInfo.BuffId > 0)
				{
					ParticularBufInfo item = new ParticularBufInfo
					{
						CharId = value.CharId,
						BufId = configDataGDTribulationTreasureInfo.BuffId,
						BufSrcType = BufSrcType.GDTribulation
					};
					_1.Add(item);
				}
			}
			if (sPCharSetupCfg != null && sPCharSetupCfg.SPBuffId > 0)
			{
				ParticularBufInfo item2 = new ParticularBufInfo
				{
					CharId = value.CharId,
					BufId = sPCharSetupCfg.SPBuffId,
					BufSrcType = BufSrcType.GDTribulation
				};
				_1.Add(item2);
			}
		}
		if (gDTribulationEntryInfo.LeaderCharId > 0 && _0024duB(num, num2))
		{
			ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(gDTribulationEntryInfo.LeaderCharId);
			if (configDataGDTribulationLeaderInfo != null && configDataGDTribulationLeaderInfo.SkillIds != null)
			{
				foreach (int skillId in configDataGDTribulationLeaderInfo.SkillIds)
				{
					ConfigDataGDTribulationLeaderSkillInfo configDataGDTribulationLeaderSkillInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderSkillInfo(skillId);
					if (configDataGDTribulationLeaderSkillInfo != null && configDataGDTribulationLeaderSkillInfo.BufId > 0 && _0024FUD(skillId))
					{
						ParticularBufInfo item3 = new ParticularBufInfo
						{
							CharId = configDataGDTribulationLeaderInfo.CharId,
							BufId = configDataGDTribulationLeaderSkillInfo.BufId,
							BufSrcType = BufSrcType.GDTribulation
						};
						_1.Add(item3);
					}
				}
			}
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId);
		if (configDataFaBaoInfo == null)
		{
			return;
		}
		foreach (int unlockFaBaoSlotId in gDTribulationEntryInfo.UnlockFaBaoSlotIds)
		{
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(unlockFaBaoSlotId);
			if (configDataGDTribulationFaBaoInfo == null || configDataGDTribulationFaBaoInfo.BufIds.Count == 0)
			{
				continue;
			}
			foreach (int bufId in configDataGDTribulationFaBaoInfo.BufIds)
			{
				ParticularBufInfo item4 = new ParticularBufInfo
				{
					CharId = configDataFaBaoInfo.CharacterID,
					BufId = bufId,
					BufSrcType = BufSrcType.GDTribulation
				};
				_1.Add(item4);
			}
		}
		int num3 = _0024Cxd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SkillBuf);
		if (num3 > 0)
		{
			ParticularBufInfo item5 = new ParticularBufInfo
			{
				CharId = configDataFaBaoInfo.CharacterID,
				BufId = num3,
				BufSrcType = BufSrcType.GDTribulation
			};
			_1.Add(item5);
		}
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TUD
		this._0024TUD(_1, _1, ref _1, ref _1);
	}

	private void _0024uUD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		_ = 63;
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uUD
		this._0024uUD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024UUD(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UUD
		return this._0024UUD(_1);
	}

	private IEnumerable<BattleType> _0024vUD()
	{
		yield return BattleType.BattleType_GDTribulation;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024aKd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vUD
		return this._0024vUD();
	}

	private bool _0024VUD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_GDTribulation)
		{
			int num = _0024EuB();
			GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(num);
			if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024AKd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VUD
		return this._0024VUD(_1);
	}

	private void _0024wUD(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		if (_1 != BattleType.BattleType_GDTribulation)
		{
			return;
		}
		int num = _0024EuB();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(num);
		if (gDTribulationEntryInfo == null)
		{
			return;
		}
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024ruB();
		if (list.Count <= 0)
		{
			return;
		}
		foreach (PlayerTeamBattleFormationInfo.FaBaoItem item in list)
		{
			_1.m_fabaoItems.Add(item);
		}
		_1.m_fabaoRuleId = gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoRuleId;
		int num2 = gDTribulationEntryInfo._0024wib();
		foreach (int item2 in gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoExtChar)
		{
			ConfigDataGDTribulationFaBaoCharExtInfo configDataGDTribulationFaBaoCharExtInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoCharExtInfo(item2);
			if (configDataGDTribulationFaBaoCharExtInfo != null && configDataGDTribulationFaBaoCharExtInfo.StudyFaBaoNum == num2 && configDataGDTribulationFaBaoCharExtInfo.CarryId > 0)
			{
				_1.m_fabaoCarryId = configDataGDTribulationFaBaoCharExtInfo.CarryId;
				break;
			}
		}
		foreach (KeyValuePair<GDTribulationFabaoStrengthType, int> item3 in new Dictionary<GDTribulationFabaoStrengthType, int>
		{
			[GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SKillFaBaoPoint] = 2,
			[GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_CoolDown] = 1,
			[GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_TurnRecover] = 3
		})
		{
			int num3 = _0024Cxd(gDTribulationEntryInfo, item3.Key);
			if (num3 > 0)
			{
				_1.m_fabaoCustomized.set_Item(item3.Value, num3);
			}
		}
	}

	void ICustomizedFaBaoProviderForBattle._0024bKd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wUD
		this._0024wUD(_1, _1);
	}

	public int _0024Cxd(GDTribulationEntryInfo _1, GDTribulationFabaoStrengthType _1)
	{
		int num = _1._0024yib((int)_1);
		return _0024JuB(_1.Config.FaBaoSetupCfg.FaBaoStrengthIds, (int)_1, num)?.EffectNum ?? 0;
	}

	private bool _0024WUD(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == BattleType.BattleType_GDTribulation)
		{
			int num = _0024EuB();
			GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(num);
			if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || gDTribulationEntryInfo.Config.FaBaoSetupCfg == null)
			{
				_1 = 15251;
				return false;
			}
			List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024ruB();
			if (list.Count != _1.m_fabaoItems.Count)
			{
				_1 = 15281;
				return false;
			}
			Dictionary<GDTribulationFabaoStrengthType, int> dictionary = new Dictionary<GDTribulationFabaoStrengthType, int>
			{
				[GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SKillFaBaoPoint] = 2,
				[GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_CoolDown] = 1,
				[GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_TurnRecover] = 3
			};
			int num2 = 0;
			foreach (KeyValuePair<GDTribulationFabaoStrengthType, int> item in dictionary)
			{
				int num3 = _0024Cxd(gDTribulationEntryInfo, item.Key);
				if (num3 > 0)
				{
					num2++;
					int value = 0;
					_1.m_fabaoCustomized.TryGetValue(item.Value, out value);
					if (value != num3)
					{
						_1 = 15281;
						return false;
					}
				}
			}
			if (num2 != _1.m_fabaoCustomized.Count)
			{
				_1 = 15281;
				return false;
			}
			if (list.Count > 0 && gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoRuleId != _1.m_fabaoRuleId)
			{
				_1 = 15281;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedFaBaoProviderForBattle._0024BKd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WUD
		return this._0024WUD(_1, _1, out _1);
	}

	private List<PlayerTeamBattleFormationInfo.FaBaoItem> _0024ruB()
	{
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();
		int num = _0024EuB();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024KKb._0024wze(num);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return list;
		}
		FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo(gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId);
		faBaoInstanceInfo.CurLevel = new FaBaoLevelInfo
		{
			Level = gDTribulationEntryInfo._0024wib()
		};
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId);
		int num2 = _0024Cxd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SlotLevel);
		if (num2 > 0 && configDataFaBaoInfo != null && configDataFaBaoInfo.SoulSlots.Count > 0)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024bHb(configDataFaBaoInfo.GetSoulSlotInfo(0).ID);
			faBaoSoulSlotInfo.Unlock = true;
			faBaoSoulSlotInfo.PointLevel = num2;
			faBaoInstanceInfo.SoulSlotInfos.set_Item(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
		}
		PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = new PlayerTeamBattleFormationInfo.FaBaoItem();
		faBaoItem.m_faBaoInstanceInfo = faBaoInstanceInfo;
		faBaoItem.m_slotId = 1;
		list.Add(faBaoItem);
		return list;
	}

	protected IStaticActor _0024RuB(EquipSeparatorType _1, int _1)
	{
		return m_compEquipSeparatorBase._0024GsD(_1, _1);
	}

	private GameFunctionType _0024xUD()
	{
		return GameFunctionType.GameFunctionType_GDTribulation;
	}

	GameFunctionType ICustomizedProviderForEquipSeparator._0024MsD()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xUD
		return this._0024xUD();
	}

	private bool _0024XUD(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024buB(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return false;
		}
		if (!gDTribulationEntryInfo.SPCharInfos.ContainsKey(_1))
		{
			return false;
		}
		return true;
	}

	bool ICustomizedProviderForEquipSeparator._0024nsD(int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XUD
		return this._0024XUD(_1, _1);
	}

	private int _0024yUD(int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024buB(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return 0;
		}
		return gDTribulationEntryInfo.Config.SPCharSetupCfg.SkillPointMax;
	}

	int ICustomizedProviderForEquipSeparator._0024NsD(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yUD
		return this._0024yUD(_1);
	}

	private int _0024YUD(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024buB(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return 0;
		}
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value.UpInnerCosts;
	}

	int ICustomizedProviderForEquipSeparator._0024osD(int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YUD
		return this._0024YUD(_1, _1);
	}

	private void _0024zUD(int _1, int _1, out List<int> _1, out List<int> _1)
	{
		_1 = new List<int>();
		_1 = new List<int>();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024buB(_1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			if (value.Study3CActiveSkillIds != null)
			{
				_1.AddRange(value.Study3CActiveSkillIds);
			}
			if (value.Study3CPassiveSkillIds != null)
			{
				_1.AddRange(value.Study3CPassiveSkillIds);
			}
		}
	}

	void ICustomizedProviderForEquipSeparator._0024OsD(int _1, int _1, out List<int> _1, out List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zUD
		this._0024zUD(_1, _1, out _1, out _1);
	}

	protected virtual void _0024ZUD(uint _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			return;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024BuB();
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && !gDTribulationEntryInfo.Config.IsResident)
		{
			ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
			DateTime dateTime = m_compBasicCtxBase._0024NTd();
			int num = 0;
			DateTime dateTime2 = gDTribulationEntryInfo.FaBaoPointLastFreshTime;
			if (dateTime2 == DateTime.MinValue)
			{
				dateTime2 = gDTribulationEntryInfo.StartTime;
			}
			dateTime2 = dateTime2.AddDays(faBaoSetupCfg.GiveFaBaoLevelStep);
			while (dateTime2 <= dateTime && gDTribulationEntryInfo.FaBaoPointGiveTimes < faBaoSetupCfg.GiveFaBaoLevelWeeks)
			{
				num += faBaoSetupCfg.GiveFaBaoLevel;
				_0024KKb._0024Xze(gDTribulationEntryInfo.Id, faBaoSetupCfg.GiveFaBaoLevel, dateTime2);
				dateTime2 = dateTime2.AddDays(faBaoSetupCfg.GiveFaBaoLevelStep);
			}
			if (num > 0)
			{
				_0024gQB("[GDTrib] OnFaBaoLevelRefresh fabaoLevel:{0} giveLevel:{1} lastFreshTime:{2}", gDTribulationEntryInfo.FaBaoLevel, num, gDTribulationEntryInfo.FaBaoPointLastFreshTime);
			}
		}
	}

	protected void _0024suB(int _1, int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			return;
		}
		foreach (GDTribulationEntryInfo item in _0024KKb._0024vze())
		{
			if (item.SPCharInfos.ContainsKey(_1) && !m_compEquipSeparatorBase._0024jsD(item.Config.ESType, _1))
			{
				_0024LuB(item.Id, _1);
			}
		}
	}

	protected void _0024SuB(int _1, int _1, bool _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			return;
		}
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(_1, _1);
		if (innerForceArcaneSkillConf == null || innerForceArcaneSkillConf.Skill2 != _1 || innerForceArcaneSkillConf.IsActive2 != _1)
		{
			return;
		}
		foreach (GDTribulationEntryInfo item in _0024KKb._0024vze())
		{
			if (item.SPCharInfos.ContainsKey(_1) && !m_compEquipSeparatorBase._0024jsD(item.Config.ESType, _1))
			{
				_0024MuB(item.Id, _1, _1, _1);
			}
		}
	}

	protected void _0024tuB(int _1, int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			return;
		}
		foreach (GDTribulationEntryInfo item in _0024KKb._0024vze())
		{
			ConfigDataEquipSeparatorKongFuSetupInfo configDataEquipSeparatorKongFuSetupInfo = m_compEquipSeparatorBase._0024JsD(item.Config.ESType, _1);
			ConfigDataEquipSeparatorKongFuSetupInfo configDataEquipSeparatorKongFuSetupInfo2 = m_compEquipSeparatorBase._0024JsD(item.Config.ESType, _1);
			if (configDataEquipSeparatorKongFuSetupInfo == null || configDataEquipSeparatorKongFuSetupInfo2 == null)
			{
				continue;
			}
			bool flag = configDataEquipSeparatorKongFuSetupInfo.InnerForcePoint > configDataEquipSeparatorKongFuSetupInfo2.InnerForcePoint;
			bool flag2 = configDataEquipSeparatorKongFuSetupInfo2.InnerArcaneSkills != 2 && configDataEquipSeparatorKongFuSetupInfo.InnerArcaneSkills == 2;
			foreach (KeyValuePair<int, GDTribulationSPCharInfo> sPCharInfo in item.SPCharInfos)
			{
				int key = sPCharInfo.Key;
				if (!m_compEquipSeparatorBase._0024jsD(item.Config.ESType, key))
				{
					continue;
				}
				if (flag)
				{
					_0024LuB(item.Id, key);
				}
				if (!flag2)
				{
					continue;
				}
				GDTribulationSPCharInfo value = sPCharInfo.Value;
				foreach (int item2 in new List<int>(value.Study3CActiveSkillIds))
				{
					_0024MuB(item.Id, key, item2, _1: true);
				}
				foreach (int item3 in new List<int>(value.Study3CPassiveSkillIds))
				{
					_0024MuB(item.Id, key, item3, _1: false);
				}
			}
		}
	}

	protected void _0024TuB(int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			return;
		}
		foreach (GDTribulationEntryInfo item in _0024KKb._0024vze())
		{
			_0024CuB(item.Id, _1);
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CharacterInnerPointChange:
			if (_1 is GameEventDefault gameEventDefault4)
			{
				_0024suB(gameEventDefault4.m_p1, gameEventDefault4.m_p2);
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024SuB(gameEventDefault2.m_p1, gameEventDefault2.m_p2, gameEventDefault2.m_p3 == 1);
			}
			break;
		case GameEventIdDefine.CharacterAdd:
			if (_1 is GameEventDefault gameEventDefault3)
			{
				_0024TuB(gameEventDefault3.m_p1);
			}
			break;
		case GameEventIdDefine.PlayerLevelUp:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024tuB(gameEventDefault.m_p1, gameEventDefault.m_p2);
			}
			break;
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024lKb;
	}

	private void _0024uuB(ConfigDataGDTribulationEntryInfo _1, DateTime _1)
	{
		int iD = _1.ID;
		if (_0024KKb._0024wze(iD) != null)
		{
			return;
		}
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = _1.FaBaoSetupCfg;
		List<int> list = new List<int>();
		foreach (int faBaoSlotId in faBaoSetupCfg.FaBaoSlotIds)
		{
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(faBaoSlotId);
			if (configDataGDTribulationFaBaoInfo != null && configDataGDTribulationFaBaoInfo.PreFaBaoID <= 0 && configDataGDTribulationFaBaoInfo.StudyNeedPoints <= 0 && !list.Contains(faBaoSlotId))
			{
				list.Add(faBaoSlotId);
			}
		}
		List<int> list2 = new List<int>();
		foreach (int sPCharId in _1.SPCharSetupCfg.SPCharIds)
		{
			if (m_compCharacterBase._0024qmD(sPCharId) != null && !list2.Contains(sPCharId))
			{
				list2.Add(sPCharId);
			}
		}
		_0024KKb._0024Wze(iD, _1, faBaoSetupCfg.InitFaBaoLevel, list, list2, _1: false);
	}

	private void _0024UuB(ConfigDataGDTribulationEntryInfo _1, DateTime _1)
	{
		int iD = _1.ID;
		if (_0024KKb._0024wze(iD) != null)
		{
			return;
		}
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = _1.FaBaoSetupCfg;
		List<int> list = new List<int>();
		foreach (int faBaoSlotId in faBaoSetupCfg.FaBaoSlotIds)
		{
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(faBaoSlotId);
			if (configDataGDTribulationFaBaoInfo != null && configDataGDTribulationFaBaoInfo.PreFaBaoID <= 0 && configDataGDTribulationFaBaoInfo.StudyNeedPoints <= 0 && !list.Contains(faBaoSlotId))
			{
				list.Add(faBaoSlotId);
			}
		}
		List<int> list2 = new List<int>();
		foreach (int sPCharId in _1.SPCharSetupCfg.SPCharIds)
		{
			if (m_compCharacterBase._0024qmD(sPCharId) != null && !list2.Contains(sPCharId))
			{
				list2.Add(sPCharId);
			}
		}
		_0024KKb._0024Wze(iD, _1, faBaoSetupCfg.InitFaBaoLevel, list, list2, _1: true);
		for (int i = 0; i < faBaoSetupCfg.GiveFaBaoLevelWeeks; i++)
		{
			_0024KKb._0024Xze(iD, faBaoSetupCfg.GiveFaBaoLevel, DateTime.MinValue);
		}
	}

	protected void _0024vuB(ConfigDataGDTribulationEntryInfo _1)
	{
		if (_1 != null && _1.IsResident && _1.KillEffectId > 0 && m_compCharacterBase._0024onD(_1.KillEffectId) == null)
		{
			m_compCharacterBase._0024PnD(_1.KillEffectId);
		}
	}

	protected List<GDTribulationEntryInfo> _0024VuB()
	{
		List<GDTribulationEntryInfo> list = new List<GDTribulationEntryInfo>();
		foreach (GDTribulationEntryInfo item in _0024KKb._0024vze())
		{
			if (item.Config != null && item.Config.IsResident)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected void _0024wuB()
	{
		foreach (GDTribulationEntryInfo item in _0024VuB())
		{
			foreach (int sPCharId in item.Config.SPCharSetupCfg.SPCharIds)
			{
				_0024CuB(item.Id, sPCharId);
			}
			if (!item.ResidentConverted)
			{
				_0024WuB(item);
			}
		}
	}

	private void _0024WuB(GDTribulationEntryInfo _1)
	{
		if (_1 == null || _1.ResidentConverted)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = _1.Config.FaBaoSetupCfg;
		_ = _1.Config.SPCharSetupCfg;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.Config.SPItemID);
		int num4 = (int)m_compBagBase._0024eHD(configDataItemInfo.ID);
		if (num4 > 0)
		{
			m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, num4, GameFunctionType.GameFunctionType_GDTribulationSPChar);
		}
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.SlotPointItemId);
		int num5 = (int)m_compBagBase._0024eHD(configDataItemInfo2.ID);
		if (num5 > 0)
		{
			m_compBagBase._0024MhD(configDataItemInfo2.ItemType, configDataItemInfo2.ID, num5, GameFunctionType.GameFunctionType_GDTribulationFaBao);
		}
		ConfigDataItemInfo configDataItemInfo3 = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.StrengthPointItemId);
		int num6 = (int)m_compBagBase._0024eHD(configDataItemInfo3.ID);
		if (num6 > 0)
		{
			m_compBagBase._0024MhD(configDataItemInfo3.ItemType, configDataItemInfo3.ID, num6, GameFunctionType.GameFunctionType_GDTribulationFaBao);
		}
		foreach (GDTribulationLevelInfo value in _1.LevelInfos.Values)
		{
			if (!value.FirstPass)
			{
				continue;
			}
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(value.LevelID);
			if (configDataGDTribulationLevelInfo != null)
			{
				if (configDataGDTribulationLevelInfo.ChallengeBattleInfo != null)
				{
					_0024KKb._0024kZe(_1.Id, value.LevelID);
				}
				if (configDataGDTribulationLevelInfo.ResidentCompensation.Count == 3)
				{
					num += configDataGDTribulationLevelInfo.ResidentCompensation.get_Item(0);
					num2 += configDataGDTribulationLevelInfo.ResidentCompensation.get_Item(1);
					num3 += configDataGDTribulationLevelInfo.ResidentCompensation.get_Item(2);
				}
			}
		}
		foreach (ConfigDataGDTribulationCreditRewardInfo creditReward in ConfigDataGDTribulationCreditRewardInfo.GetCreditRewards(_1.Config.BossCreditGroupId))
		{
			if (_1.BossBattleGetCreditStage >= creditReward.StageIndex && creditReward.ResidentCompensation.Count == 3)
			{
				num += creditReward.ResidentCompensation.get_Item(0);
				num2 += creditReward.ResidentCompensation.get_Item(1);
				num3 += creditReward.ResidentCompensation.get_Item(2);
			}
		}
		int num7 = 1 + faBaoSetupCfg.GiveFaBaoLevel * faBaoSetupCfg.GiveFaBaoLevelWeeks - _1.FaBaoLevel;
		if (num7 > 0)
		{
			_0024KKb._0024Xze(_1.Id, num7, DateTime.MinValue);
		}
		_0024KKb._0024Vze(_1.Id);
		foreach (int faBaoSlotId in faBaoSetupCfg.FaBaoSlotIds)
		{
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(faBaoSlotId);
			if (configDataGDTribulationFaBaoInfo != null && configDataGDTribulationFaBaoInfo.PreFaBaoID <= 0 && configDataGDTribulationFaBaoInfo.StudyNeedPoints <= 0)
			{
				_0024KKb._0024yze(_1.Id, faBaoSlotId);
			}
		}
		if (num > 0)
		{
			ConfigDataItemInfo configDataItemInfo4 = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.Config.SPItemID);
			m_compBagBase._0024mhD(configDataItemInfo4.ItemType, configDataItemInfo4.ID, num, GameFunctionType.GameFunctionType_GDTribulationSPChar);
		}
		if (num2 > 0)
		{
			ConfigDataItemInfo configDataItemInfo5 = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.SlotPointItemId);
			m_compBagBase._0024mhD(configDataItemInfo5.ItemType, configDataItemInfo5.ID, num2, GameFunctionType.GameFunctionType_GDTribulationFaBao);
		}
		if (num3 > 0)
		{
			ConfigDataItemInfo configDataItemInfo6 = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.StrengthPointItemId);
			m_compBagBase._0024mhD(configDataItemInfo6.ItemType, configDataItemInfo6.ID, num3, GameFunctionType.GameFunctionType_GDTribulationFaBao);
		}
	}
}

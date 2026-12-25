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
	private IGDTribulationDataContainerBase _0024ilb;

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

	private static readonly List<GameEventIdDefine> _0024Ilb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.CharacterInnerPointChange,
		GameEventIdDefine.CharacterLearnSkill,
		GameEventIdDefine.CharacterAdd,
		GameEventIdDefine.PlayerLevelUp
	};

	protected GamePlayerCompGDTribulationBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "GDTribulation";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ilb = _0024NrB()._0024RRd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compEquipSeparatorBase = _0024NrB()._0024aQD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compEventPipeBase._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		m_compBattleBase._0024Mld(this);
		m_compEquipSeparatorBase._0024ntD(this);
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		_0024BwD(p1);
	}

	public ConfigDataGDTribulationEntryInfo _0024gVD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulation);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return null;
		}
		return ConfigDataGDTribulationEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024eke());
	}

	private GDTribulationEntryInfo _0024JUB(int p1)
	{
		if (p1 <= 0)
		{
			return _0024kUB();
		}
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return null;
		}
		if (!_0024KUB(configDataGDTribulationEntryInfo.ID, out var _))
		{
			return null;
		}
		return _0024ilb._0024lAE(configDataGDTribulationEntryInfo.ID);
	}

	protected GDTribulationEntryInfo _0024kUB()
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = _0024gVD();
		if (configDataGDTribulationEntryInfo == null || configDataGDTribulationEntryInfo.IsResident)
		{
			return null;
		}
		if (!_0024KUB(configDataGDTribulationEntryInfo.ID, out var _))
		{
			return null;
		}
		return _0024ilb._0024lAE(configDataGDTribulationEntryInfo.ID);
	}

	protected bool _0024KUB(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null)
		{
			p2 = 15251;
			return false;
		}
		if (!configDataGDTribulationEntryInfo.IsResident)
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo2 = _0024gVD();
			if (configDataGDTribulationEntryInfo2 == null || configDataGDTribulationEntryInfo2.ID != p1)
			{
				p2 = 15251;
				return false;
			}
		}
		if (_0024ilb._0024lAE(p1) == null)
		{
			if (configDataGDTribulationEntryInfo.IsResident)
			{
				_0024dvB(configDataGDTribulationEntryInfo, m_compBasicCtxBase._0024PUd());
			}
			else
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulation);
				_0024CvB(configDataGDTribulationEntryInfo, iLBOperationalActivityBase._0024Gke());
			}
		}
		return true;
	}

	protected void _0024lUB(int p1, int p2)
	{
		if (m_compCharacterBase._0024snD(p2) != null)
		{
			GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
			if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && gDTribulationEntryInfo.Config.SPCharSetupCfg.SPCharIds.Contains(p2) && !gDTribulationEntryInfo.SPCharInfos.ContainsKey(p2))
			{
				_0024ilb._0024mAE(p1, p2);
			}
		}
	}

	public bool _0024GVD(int p1, int p2, out int p3)
	{
		if (!_0024KUB(p1, out p3))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (!gDTribulationEntryInfo.Config.IsSupportLeader())
		{
			p3 = 15292;
			return false;
		}
		if (!gDTribulationEntryInfo.Config.LeaderIds.Contains(p2))
		{
			p3 = -111;
			return false;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(p2);
		if (configDataGDTribulationLeaderInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (gDTribulationEntryInfo.LeaderCharId == p2)
		{
			p3 = 15291;
			return false;
		}
		if (m_compCharacterBase._0024snD(configDataGDTribulationLeaderInfo.CharId) == null)
		{
			p3 = 3200;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024LUB(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		if (configDataGDTribulationLevelInfo == null || configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			return false;
		}
		return gDTribulationEntryInfo.Config.IsSupportLeader();
	}

	public bool _0024hVD(int p1, int p2)
	{
		if (!_0024LUB(p1, p2))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(gDTribulationEntryInfo.LeaderCharId);
		if (configDataGDTribulationLeaderInfo == null)
		{
			return false;
		}
		List<int> list = _0024yUB(p1, p2);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		return list.Contains(configDataGDTribulationLeaderInfo.CharId);
	}

	public bool _0024HVD(int p1)
	{
		ConfigDataGDTribulationLeaderSkillInfo configDataGDTribulationLeaderSkillInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderSkillInfo(p1);
		if (configDataGDTribulationLeaderSkillInfo == null)
		{
			return false;
		}
		int p2;
		return m_compConditionBase._0024cQD(configDataGDTribulationLeaderSkillInfo.UnlockCond, out p2);
	}

	public bool _0024iVD(int p1, int p2, int p3, out int p4)
	{
		if (!_0024KUB(p1, out p4))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (!gDTribulationEntryInfo.Config.Levelds.Contains(p2))
		{
			p4 = 15270;
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		if (configDataGDTribulationLevelInfo == null || (configDataGDTribulationLevelInfo.DialogInfo == null && configDataGDTribulationLevelInfo.NormalBattleInfo == null && configDataGDTribulationLevelInfo.ChallengeBattleInfo == null && configDataGDTribulationLevelInfo.BossBattleInfo == null))
		{
			p4 = 15270;
			return false;
		}
		if (_0024hVD(p1, p2))
		{
			p4 = 15294;
			return false;
		}
		if (configDataGDTribulationLevelInfo.PreLevelID > 0 && (!gDTribulationEntryInfo.LevelInfos.TryGetValue(configDataGDTribulationLevelInfo.PreLevelID, out var value) || !value.FirstPass))
		{
			p4 = 15271;
			return false;
		}
		if (configDataGDTribulationLevelInfo.StartWeeks > 0 && gDTribulationEntryInfo._0024bjb())
		{
			DateTime dateTime = gDTribulationEntryInfo.StartTime.AddDays(configDataGDTribulationLevelInfo.StartWeeks * 7);
			if (m_compBasicCtxBase._0024PUd() < dateTime)
			{
				p4 = 15283;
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
			if (gDTribulationEntryInfo.LevelInfos.TryGetValue(p2, out var value2) && value2.BattleRecordInfos.Count >= num)
			{
				p4 = 15272;
				return false;
			}
			if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
			{
				if (value2 == null || value2.BattleRecordInfos.Count == 0)
				{
					GDChallengeLevelInfo gDChallengeLevelInfo = configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.get_Item(0);
					if (p3 != gDChallengeLevelInfo.Diff)
					{
						p4 = -33;
						return false;
					}
				}
				else
				{
					if (configDataGDTribulationLevelInfo.ChallengeBattleInfo.GetLevelInfoOfDiff(p3) == null)
					{
						p4 = -33;
						return false;
					}
					GDChallengeLevelInfo levelInfoOfDiff = configDataGDTribulationLevelInfo.ChallengeBattleInfo.GetLevelInfoOfDiff(p3 - 1);
					if (levelInfoOfDiff != null && !value2._0024Gjb(levelInfoOfDiff.Diff))
					{
						p4 = 15289;
						return false;
					}
				}
			}
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle && (p3 < 1 || p3 > 2))
		{
			p4 = -33;
			return false;
		}
		return true;
	}

	protected void _0024mUB(int p1, int p2, int p3)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		if (configDataGDTribulationLevelInfo == null)
		{
			return;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024ilb._0024sAE(p1, p2, p3: true);
		if (gDTribulationLevelInfo == null)
		{
			return;
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
		{
			if (!gDTribulationLevelInfo.FirstPass)
			{
				_0024ilb._0024SAE(p1, p2);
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
			num = configDataGDTribulationLevelInfo.ChallengeBattleInfo.GetLevelInfoOfDiff(p3).BattleSceneId;
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			num = ((p3 == 1) ? configDataGDTribulationLevelInfo.BossBattleInfo.NormalBattleID : configDataGDTribulationLevelInfo.BossBattleInfo.HardBattleID);
		}
		m_compBattleBase._0024LKd(BattleType.BattleType_GDTribulation, p1, p2, p3, num);
		m_operateLog.OutputFightOperateLog(num, BattleType.BattleType_GDTribulation, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected int _0024MUB()
	{
		return m_compBattleBase._0024KKd(3);
	}

	protected int _0024nUB()
	{
		return m_compBattleBase._0024KKd(0);
	}

	protected int _0024NUB()
	{
		return m_compBattleBase._0024KKd(1);
	}

	protected int _0024oUB()
	{
		return m_compBattleBase._0024KKd(2);
	}

	protected void _0024OUB(int p1, int p2, int p3, List<int> p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024ilb._0024sAE(p1, p2, p3: true);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null)
		{
			return;
		}
		int num = _0024oUB();
		foreach (int item2 in p4)
		{
			m_compBattleBase._0024YKd(item2);
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle || configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo = new GDTribulationBattleRecordInfo();
			gDTribulationBattleRecordInfo.Difficulty = num;
			gDTribulationBattleRecordInfo.TurnCount = p6.m_battleTurnCount;
			gDTribulationBattleRecordInfo.DiedCharNum = p6._0024Qfb();
			foreach (int item3 in p6._0024Rfb(m_compBasicCtxBase._0024qkD()))
			{
				IStaticActor staticActor = _0024avB(gDTribulationEntryInfo.Config.ESType, item3);
				if (staticActor != null)
				{
					CharSimpleInfo item = staticActor._0024pMD();
					gDTribulationBattleRecordInfo.CharInfos.Add(item);
					if (gDTribulationEntryInfo.SPCharInfos.TryGetValue(item3, out var value))
					{
						gDTribulationBattleRecordInfo.SPCharIds.set_Item(item3, value.TreasureIdEquiped);
					}
				}
			}
			List<PlayerTeamBattleFormationInfo.ReInforceItem> list = m_compBattleBase._0024Jld(p5);
			if (list != null)
			{
				gDTribulationBattleRecordInfo.ReInforceSkills.AddRange(list);
			}
			if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
			{
				_0024PUB(m_compBasicCtxBase._0024qkD(), p6, gDTribulationBattleRecordInfo, configDataGDTribulationLevelInfo.BossBattleInfo);
			}
			_0024ilb._0024tAE(p1, p2, gDTribulationBattleRecordInfo);
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			_0024pUB(gDTribulationEntryInfo, gDTribulationLevelInfo, configDataGDTribulationLevelInfo.ChallengeBattleInfo);
			if (!gDTribulationLevelInfo.FirstPass)
			{
				m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.GDTribulationChallengeBattleFirstPass, p1, p2));
			}
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			int num2 = gDTribulationEntryInfo._0024djb(gDTribulationEntryInfo.Config.BossBattleLevelIds);
			if (num2 > gDTribulationEntryInfo.BossBattleTotalScoreMax)
			{
				_0024ilb._0024vAE(p1, num2);
			}
			if (num2 > 0 && !gDTribulationEntryInfo._0024bjb())
			{
				_0024DvB(gDTribulationEntryInfo.Config);
			}
		}
		if (!gDTribulationLevelInfo.FirstPass)
		{
			_0024ilb._0024SAE(p1, p2);
		}
		m_compBattleBase._0024Eld(BattleType.BattleType_GDTribulation, p5, p6._0024Sfb());
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.GDTribulationBattleFinished, p1, p2, num));
		Dictionary<string, object> dictionary = p5._0024jfb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		List<int> list2 = new List<int>();
		dictionary.set_Item("champion", (object)list2);
		if (_0024LUB(p1, p2) && gDTribulationEntryInfo.LeaderCharId > 0)
		{
			list2.Add(gDTribulationEntryInfo.LeaderCharId);
		}
		string p7 = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(p3, BattleType.BattleType_GDTribulation, p5.m_controlTypes.get_Item(0), BattleResult.Win, p5, p6._0024Sfb(), null, null, p7);
		m_compBattleBase._0024rKd();
	}

	private void _0024pUB(GDTribulationEntryInfo p1, GDTribulationLevelInfo p2, ConfigDataGDTribulationChallengeBattleInfo p3)
	{
		if (p1 == null || p1.Config == null || p2 == null || p3 == null)
		{
			return;
		}
		List<int> list = new List<int>();
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		foreach (LimitTreasureInfo item in p3.LimitTreasureInfo)
		{
			if (p2.LimitTreasureInfos.ContainsKey(item.TId))
			{
				continue;
			}
			if (item.StartWeeks == 0 && item.EndWeeks == 0 && item.PassRecordNum == 0)
			{
				list.Add(item.TId);
			}
			else
			{
				if (p2.BattleRecordInfos.Count < item.PassRecordNum)
				{
					continue;
				}
				if (item.EndWeeks > 0)
				{
					DateTime dateTime2 = p1.StartTime.AddDays(item.EndWeeks * 7);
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
			_0024ilb._0024uAE(p1.Id, p2.LevelID, list);
		}
	}

	private void _0024PUB(string p1, BattleResultStatInfo p2, GDTribulationBattleRecordInfo p3, ConfigDataGDTribulationBossBattleInfo p4)
	{
		if (p3 != null && p4 != null && p2 != null)
		{
			float num = ((p3.Difficulty == 1) ? p4.NormalScoreBase : p4.HardScoreBase);
			float num2 = (float)((p3.Difficulty == 1) ? p4.NormalBaseScorePara : p4.HardBaseScorePara) * 1f / (float)(p2.m_battleTurnCount + p4.ParamateRound);
			float num3 = 1f - (float)p2.m_actionCount * 1f / (float)p4.ParamateTurn;
			int num4 = p2._0024sfb(p1);
			int p5 = ((p3.Difficulty == 1) ? p4.NormalBattleID : p4.HardBattleID);
			int num5 = Math.Max(ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p5).AttackTeamFormationMax - num4, 0);
			float num6 = 1f + (float)num5 * 15f / (float)p4.ParamateTeam;
			int num7 = p2._0024Qfb();
			float num8 = 1f + (20f - (float)num7 * 10f) / (float)p4.ParamateDeath;
			float num9 = 1f * (float)p3.SPCharIds.Count;
			int score = (int)Math.Ceiling(num + num2 * num3 * num6 * num8 + num9 * (float)p4.ParamateSPHero);
			p3.Score = score;
		}
	}

	public bool _0024IVD(int p1, int p2, int p3, out int p4)
	{
		if (!_0024KUB(p1, out p4))
		{
			return false;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024ilb._0024sAE(p1, p2);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null)
		{
			p4 = 15273;
			return false;
		}
		if (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle && configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			p4 = 15274;
			return false;
		}
		if (p3 < 0 || p3 >= gDTribulationLevelInfo.BattleRecordInfos.Count)
		{
			p4 = -33;
			return false;
		}
		return true;
	}

	protected void _0024qUB(int p1, int p2, int p3)
	{
		_0024ilb._0024TAE(p1, p2, p3);
	}

	public bool _0024jVD(int p1, int p2, int p3, out int p4)
	{
		if (!_0024KUB(p1, out p4))
		{
			return false;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024ilb._0024sAE(p1, p2);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null)
		{
			p4 = 15270;
			return false;
		}
		if (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle || configDataGDTribulationLevelInfo.ChallengeBattleInfo == null)
		{
			p4 = 15277;
			return false;
		}
		bool value = false;
		if (!gDTribulationLevelInfo.LimitTreasureInfos.TryGetValue(p3, out value))
		{
			p4 = 15275;
			return false;
		}
		if (value)
		{
			p4 = 15276;
			return false;
		}
		return true;
	}

	protected void _0024QUB(int p1, int p2, int p3)
	{
		_0024ilb._0024UAE(p1, p2, p3);
	}

	public bool _0024JVD(int p1, int p2, out int p3)
	{
		if (!_0024KUB(p1, out p3))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		ConfigDataGDTribulationCreditRewardInfo creditRewardInfo = ConfigDataGDTribulationCreditRewardInfo.GetCreditRewardInfo(gDTribulationEntryInfo.Config.BossCreditGroupId, p2);
		if (creditRewardInfo == null)
		{
			p3 = -33;
			return false;
		}
		if (p2 <= gDTribulationEntryInfo.BossBattleGetCreditStage)
		{
			p3 = 15279;
			return false;
		}
		if (gDTribulationEntryInfo.BossBattleTotalScoreMax < creditRewardInfo.StageCredit)
		{
			p3 = 15280;
			return false;
		}
		return true;
	}

	protected void _0024rUB(int p1, int p2)
	{
		_0024ilb._0024VAE(p1, p2);
	}

	public bool _0024kVD(int p1, int p2, out int p3)
	{
		if (!_0024KUB(p1, out p3))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
		if (!faBaoSetupCfg.FaBaoSlotIds.Contains(p2))
		{
			p3 = 15252;
			return false;
		}
		if (gDTribulationEntryInfo.UnlockFaBaoSlotIds.Contains(p2))
		{
			p3 = 15255;
			return false;
		}
		ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(p2);
		if (configDataGDTribulationFaBaoInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (configDataGDTribulationFaBaoInfo.PreFaBaoID > 0 && !gDTribulationEntryInfo.UnlockFaBaoSlotIds.Contains(configDataGDTribulationFaBaoInfo.PreFaBaoID))
		{
			p3 = 15254;
			return false;
		}
		if (configDataGDTribulationFaBaoInfo.StudyNeedPoints > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.SlotPointItemId);
			if (configDataItemInfo == null)
			{
				p3 = 15253;
				return false;
			}
			if (!m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataGDTribulationFaBaoInfo.StudyNeedPoints))
			{
				p3 = 15253;
				return false;
			}
		}
		return true;
	}

	protected void _0024RUB(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null)
		{
			_0024ilb._0024nAE(p1, p2);
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(p2);
			if (configDataGDTribulationFaBaoInfo.StudyNeedPoints > 0)
			{
				ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.SlotPointItemId);
				m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataGDTribulationFaBaoInfo.StudyNeedPoints, GameFunctionType.GameFunctionType_GDTribulationFaBao, p2.ToString() ?? "");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("node", (object)p2);
			m_operateLog.OutputGDTribulationOperateLog(p1, 1, gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId, 1, dictionary);
		}
	}

	public bool _0024KVD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		if (!_0024KUB(p1, out p4))
		{
			return false;
		}
		if (p3 < 0)
		{
			p4 = -33;
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
		int num = gDTribulationEntryInfo._0024ejb(p2);
		int num2 = 0;
		int num3 = 0;
		if (p3 == 0)
		{
			FaBaoStrengthLevelInfo faBaoStrengthLevelInfo = _0024sUB(faBaoSetupCfg.FaBaoStrengthIds, p2, num + 1);
			if (faBaoStrengthLevelInfo == null)
			{
				p4 = 15285;
				return false;
			}
			num2 = faBaoStrengthLevelInfo.NeedPoints;
			num3 = faBaoStrengthLevelInfo.FaBaoLevel;
		}
		else
		{
			if (p3 <= num)
			{
				p4 = -33;
				return false;
			}
			if (_0024sUB(faBaoSetupCfg.FaBaoStrengthIds, p2, p3) == null)
			{
				p4 = -33;
				return false;
			}
			for (int i = num + 1; i <= p3; i++)
			{
				FaBaoStrengthLevelInfo faBaoStrengthLevelInfo2 = _0024sUB(faBaoSetupCfg.FaBaoStrengthIds, p2, i);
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
				p4 = 3005;
				return false;
			}
			if (!m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataItemInfo.ID, num2))
			{
				p4 = 15286;
				return false;
			}
		}
		if (num3 > 0 && num3 > gDTribulationEntryInfo.FaBaoLevel)
		{
			p4 = 15290;
			return false;
		}
		return true;
	}

	protected FaBaoStrengthLevelInfo _0024sUB(List<int> p1, int p2, int p3)
	{
		if (p1 == null || p3 < 0)
		{
			return null;
		}
		foreach (int item in p1)
		{
			ConfigDataGDTribulationFabaoStrengthInfo configDataGDTribulationFabaoStrengthInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFabaoStrengthInfo(item);
			if (configDataGDTribulationFabaoStrengthInfo != null && configDataGDTribulationFabaoStrengthInfo.SType == (GDTribulationFabaoStrengthType)p2)
			{
				if (p3 + 1 > configDataGDTribulationFabaoStrengthInfo.LevelInfos.Count)
				{
					return null;
				}
				return configDataGDTribulationFabaoStrengthInfo.LevelInfos.get_Item(p3);
			}
		}
		return null;
	}

	protected void _0024SUB(int p1, int p2, int p3)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
		int num = gDTribulationEntryInfo._0024ejb(p2);
		int num2 = 0;
		if (p3 == 0)
		{
			num2 = _0024sUB(faBaoSetupCfg.FaBaoStrengthIds, p2, num + 1).NeedPoints;
		}
		else
		{
			for (int i = num + 1; i <= p3; i++)
			{
				FaBaoStrengthLevelInfo faBaoStrengthLevelInfo = _0024sUB(faBaoSetupCfg.FaBaoStrengthIds, p2, i);
				if (faBaoStrengthLevelInfo != null)
				{
					num2 += faBaoStrengthLevelInfo.NeedPoints;
				}
			}
		}
		if (num2 > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.StrengthPointItemId);
			m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, num2, GameFunctionType.GameFunctionType_GDTribulationFaBao);
		}
		_0024ilb._0024NAE(p1, p2, (p3 == 0) ? (num + 1) : p3);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("node", (object)p2);
		m_operateLog.OutputGDTribulationOperateLog(p1, 1, gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId, 1, dictionary);
	}

	protected void _0024tUB(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return;
		}
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
		if ((p2 & 1) > 0)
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
				m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, num, GameFunctionType.GameFunctionType_GDTribulationFaBao);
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
			_0024ilb._0024oAE(p1, list);
		}
		if ((p2 & 2) > 0)
		{
			int num2 = 0;
			foreach (KeyValuePair<int, int> strengthLevelInfo in gDTribulationEntryInfo.StrengthLevelInfos)
			{
				int value = strengthLevelInfo.Value;
				for (int i = 1; i <= value; i++)
				{
					FaBaoStrengthLevelInfo faBaoStrengthLevelInfo = _0024sUB(faBaoSetupCfg.FaBaoStrengthIds, strengthLevelInfo.Key, i);
					if (faBaoStrengthLevelInfo != null)
					{
						num2 += faBaoStrengthLevelInfo.NeedPoints;
					}
				}
			}
			if (num2 > 0)
			{
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.StrengthPointItemId);
				m_compBagBase._0024oiD(configDataItemInfo2.ItemType, configDataItemInfo2.ID, num2, GameFunctionType.GameFunctionType_GDTribulationFaBao);
			}
			_0024ilb._0024OAE(p1);
		}
		m_operateLog.OutputGDTribulationOperateLog(p1, 1, gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId, 2, null);
	}

	public IStaticActor _0024lVD(int p1, int p2)
	{
		if (!_0024KUB(p1, out var _))
		{
			return null;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		return _0024avB(gDTribulationEntryInfo.Config.ESType, p2);
	}

	public bool _0024LVD(int p1, int p2, out int p3)
	{
		if (!_0024KUB(p1, out p3))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			p3 = 15260;
			return false;
		}
		IStaticActor staticActor = _0024lVD(p1, p2);
		if (staticActor == null)
		{
			p3 = 1026;
			return false;
		}
		ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
		if (staticActor._0024Cnd().Point + value.UpInnerCosts >= sPCharSetupCfg.SkillPointMax)
		{
			p3 = 15261;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		int needSPPoints = sPCharSetupCfg.GetNeedSPPoints(value.UpInnerCosts + 1);
		if (configDataItemInfo == null || !m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataItemInfo.ID, needSPPoints))
		{
			p3 = 15262;
			return false;
		}
		return true;
	}

	protected void _0024TUB(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			int num = _0024lVD(p1, p2)._0024Cnd().Point + value.UpInnerCosts + 1;
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
			int needSPPoints = sPCharSetupCfg.GetNeedSPPoints(value.UpInnerCosts + 1);
			m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, needSPPoints, GameFunctionType.GameFunctionType_GDTribulationSPChar, $"{p2}_{num}");
			_0024ilb._0024pAE(p1, p2);
		}
	}

	private void _0024uUB(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			return;
		}
		IStaticActor staticActor = _0024lVD(p1, p2);
		if (staticActor == null)
		{
			return;
		}
		ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		int num = staticActor._0024Cnd().Point + value.UpInnerCosts;
		if (num <= sPCharSetupCfg.SkillPointMax)
		{
			return;
		}
		int num2 = 20;
		while (num - sPCharSetupCfg.SkillPointMax > 0 && num2 > 0)
		{
			int p3 = num - staticActor._0024Cnd().Point;
			int needSPPoints = sPCharSetupCfg.GetNeedSPPoints(p3);
			_0024ilb._0024PAE(p1, p2, 1);
			if (configDataItemInfo != null)
			{
				m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, needSPPoints, GameFunctionType.GameFunctionType_GDTribulationSPChar, $"{p2}_{num - 1}");
			}
			num--;
			num2--;
		}
	}

	public bool _0024mVD(int p1, int p2, int p3, bool p4, out int p5)
	{
		if (!_0024KUB(p1, out p5))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			p5 = 15260;
			return false;
		}
		IStaticActor staticActor = _0024lVD(p1, p2);
		if (staticActor == null)
		{
			p5 = 1026;
			return false;
		}
		if (p4)
		{
			if (staticActor._0024IiC().ContainsNoLinq(p3))
			{
				p5 = 15263;
				return false;
			}
			if (value.Study3CActiveSkillIds.ContainsNoLinq(p3))
			{
				p5 = 15264;
				return false;
			}
		}
		else
		{
			if (staticActor._0024MiC().ContainsNoLinq(p3))
			{
				p5 = 15263;
				return false;
			}
			if (value.Study3CPassiveSkillIds.ContainsNoLinq(p3))
			{
				p5 = 15264;
				return false;
			}
		}
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(p2, p3);
		if (innerForceArcaneSkillConf == null || innerForceArcaneSkillConf.Skill2 != p3)
		{
			p5 = 15265;
			return false;
		}
		if (innerForceArcaneSkillConf.IsActive2 != p4)
		{
			p5 = 15265;
			return false;
		}
		ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		if (configDataItemInfo == null || !m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataItemInfo.ID, sPCharSetupCfg.Study3CNeedSp))
		{
			p5 = 15262;
			return false;
		}
		return true;
	}

	protected void _0024UUB(int p1, int p2, int p3, bool p4)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var _))
		{
			_0024ilb._0024qAE(p1, p2, p3, p4);
			m_compEquipSeparatorBase._0024MtD(gDTribulationEntryInfo.Config.ESType, p2, p3, p4);
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
			if (configDataItemInfo != null)
			{
				m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, sPCharSetupCfg.Study3CNeedSp, GameFunctionType.GameFunctionType_GDTribulationSPCharSkill, $"{p2}_{p3}");
			}
		}
	}

	private void _0024vUB(int p1, int p2, int p3, bool p4)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var _) && _0024ilb._0024QAE(p1, p2, p3, p4))
		{
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
			if (configDataItemInfo != null)
			{
				m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, sPCharSetupCfg.Study3CNeedSp, GameFunctionType.GameFunctionType_GDTribulationSPCharSkill, $"{p2}_{p3}");
			}
		}
	}

	public bool _0024MVD(int p1, int p2, int p3, bool p4, out List<int> p5, out int p6)
	{
		p5 = new List<int>();
		if (!_0024KUB(p1, out p6))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			p6 = 15260;
			return false;
		}
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(p3);
		if (!gDTribulationEntryInfo.Config.TreasureIds.ContainsNoLinq(p3) || configDataGDTribulationTreasureInfo == null)
		{
			p6 = 15266;
			return false;
		}
		int num = gDTribulationEntryInfo._0024Cjb(p3);
		if (p4)
		{
			if (num == p2)
			{
				p6 = 15267;
				return false;
			}
		}
		else if (num <= 0 || num != p2)
		{
			p6 = 15268;
			return false;
		}
		if (p4)
		{
			IStaticActor staticActor = _0024lVD(p1, p2);
			if (staticActor == null)
			{
				p6 = 1026;
				return false;
			}
			if (configDataGDTribulationTreasureInfo.LimitCareers.Count > 0)
			{
				bool flag = false;
				foreach (CareerType limitCareer in configDataGDTribulationTreasureInfo.LimitCareers)
				{
					if (staticActor._0024ZgC() == limitCareer)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					p6 = 15269;
					return false;
				}
			}
			if (configDataGDTribulationTreasureInfo.LimitAchievementIds.Count > 0)
			{
				foreach (int limitAchievementId in configDataGDTribulationTreasureInfo.LimitAchievementIds)
				{
					if (!m_compBattleBase._0024yKd(limitAchievementId))
					{
						p6 = 15269;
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
				if (configDataItemInfo == null || !m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataItemInfo.ID, num2))
				{
					p6 = 15262;
					return false;
				}
			}
			if (num > 0)
			{
				_0024VUB(gDTribulationEntryInfo, num, out var p7);
				if (p7 != null && p7.Count > 0)
				{
					foreach (int item in p7)
					{
						if (!p5.Contains(item))
						{
							p5.Add(item);
						}
					}
				}
			}
			if (value.TreasureIdEquiped > 0)
			{
				_0024VUB(gDTribulationEntryInfo, value.CharId, out var p8);
				if (p8 != null && p8.Count > 0)
				{
					foreach (int item2 in p8)
					{
						if (!p5.Contains(item2))
						{
							p5.Add(item2);
						}
					}
				}
			}
		}
		else
		{
			_0024VUB(gDTribulationEntryInfo, value.CharId, out p5);
		}
		return true;
	}

	private void _0024VUB(GDTribulationEntryInfo p1, int p2, out List<int> p3)
	{
		p3 = new List<int>();
		if (p1 == null || p1.Config == null || p2 <= 0)
		{
			return;
		}
		foreach (int bossBattleLevelId in p1.Config.BossBattleLevelIds)
		{
			if (!p1.LevelInfos.TryGetValue(bossBattleLevelId, out var value))
			{
				continue;
			}
			foreach (GDTribulationBattleRecordInfo battleRecordInfo in value.BattleRecordInfos)
			{
				if (battleRecordInfo.SPCharIds.ContainsKey(p2))
				{
					p3.Add(bossBattleLevelId);
					break;
				}
			}
		}
	}

	protected void _0024wUB(int p1, int p2, int p3, bool p4, List<int> p5)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			return;
		}
		int num = gDTribulationEntryInfo._0024Cjb(p3);
		int treasureIdEquiped = value.TreasureIdEquiped;
		int num2 = 0;
		if (p4 && value.TreasureIdEquiped > 0)
		{
			ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(value.TreasureIdEquiped);
			if (configDataGDTribulationTreasureInfo != null)
			{
				num2 -= configDataGDTribulationTreasureInfo.EquipNeedSp;
			}
		}
		_0024ilb._0024rAE(p1, p2, p3, p4, p5);
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(p3);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		if (configDataItemInfo != null)
		{
			if (p4)
			{
				if (num <= 0)
				{
					num2 += configDataGDTribulationTreasureInfo2.EquipNeedSp;
				}
				if (num2 > 0)
				{
					m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, num2, GameFunctionType.GameFunctionType_GDTribulationTreasure, $"{p2}_{p3}");
				}
				else if (num2 < 0)
				{
					m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, -1 * num2, GameFunctionType.GameFunctionType_GDTribulationTreasure, $"{p2}_{p3}");
				}
			}
			else
			{
				m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataGDTribulationTreasureInfo2.EquipNeedSp, GameFunctionType.GameFunctionType_GDTribulationTreasure, $"{p2}_{p3}");
			}
		}
		if (p4)
		{
			if (num > 0)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.set_Item("character", (object)num);
				dictionary.set_Item("treasure", (object)p3);
				m_operateLog.OutputGDTribulationOperateLog(p1, 2, num, 2, dictionary);
			}
			if (treasureIdEquiped > 0)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.set_Item("character", (object)p2);
				dictionary2.set_Item("treasure", (object)treasureIdEquiped);
				m_operateLog.OutputGDTribulationOperateLog(p1, 2, p2, 2, dictionary2);
			}
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
			dictionary3.set_Item("character", (object)p2);
			dictionary3.set_Item("treasure", (object)p3);
			m_operateLog.OutputGDTribulationOperateLog(p1, 2, p2, 1, dictionary3);
		}
		else
		{
			Dictionary<string, object> dictionary4 = new Dictionary<string, object>();
			dictionary4.set_Item("character", (object)p2);
			dictionary4.set_Item("treasure", (object)p3);
			m_operateLog.OutputGDTribulationOperateLog(p1, 2, p2, 2, dictionary4);
		}
	}

	public bool _0024nVD(int p1, int p2, out List<int> p3, out int p4)
	{
		p3 = new List<int>();
		if (!_0024KUB(p1, out p4))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var _))
		{
			p4 = 15260;
			return false;
		}
		_0024VUB(gDTribulationEntryInfo, p2, out p3);
		return true;
	}

	protected void _0024WUB(int p1, int p2, List<int> p3)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			return;
		}
		int treasureIdEquiped = value.TreasureIdEquiped;
		List<int> list = new List<int>(value.Study3CActiveSkillIds);
		list.AddRange(value.Study3CPassiveSkillIds);
		int num = value.UpInnerCosts;
		_0024ilb._0024RAE(p1, p2, p3);
		m_compEquipSeparatorBase._0024mtD(gDTribulationEntryInfo.Config.ESType, p2);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		if (configDataItemInfo == null)
		{
			return;
		}
		if (treasureIdEquiped > 0)
		{
			ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(treasureIdEquiped);
			m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataGDTribulationTreasureInfo.EquipNeedSp, GameFunctionType.GameFunctionType_GDTribulationTreasure, $"{p2}_{treasureIdEquiped}");
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("character", (object)p2);
			dictionary.set_Item("treasure", (object)treasureIdEquiped);
			m_operateLog.OutputGDTribulationOperateLog(p1, 2, p2, 2, dictionary);
		}
		if (list.Count > 0)
		{
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			foreach (int item in list)
			{
				int study3CNeedSp = sPCharSetupCfg.Study3CNeedSp;
				m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, study3CNeedSp, GameFunctionType.GameFunctionType_GDTribulationSPCharSkill, $"{p2}_{item}");
			}
		}
		if (num > 0)
		{
			IStaticActor staticActor = _0024lVD(p1, p2);
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg2 = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			int num2 = 20;
			while (num > 0 && num2 > 0)
			{
				int num3 = staticActor?._0024Cnd().Point ?? 0;
				num3 += num;
				int needSPPoints = sPCharSetupCfg2.GetNeedSPPoints(num);
				m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, needSPPoints, GameFunctionType.GameFunctionType_GDTribulationSPChar, $"{p2}_{num3}");
				num--;
				num2--;
			}
		}
	}

	public bool _0024NVD(int p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataGDTribulationChallengeInfo configDataGDTribulationChallengeInfo = _0024XUB();
		if (configDataGDTribulationChallengeInfo == null)
		{
			p3 = 6907;
			return false;
		}
		if (p1 < 1 || p1 > configDataGDTribulationChallengeInfo.Rewards.Count)
		{
			p3 = -33;
			return false;
		}
		if (_0024ilb._0024YAE(configDataGDTribulationChallengeInfo.ActivityId).RewardGet >= p1)
		{
			p3 = 15287;
			return false;
		}
		if (configDataGDTribulationChallengeInfo.Rewards.get_Item(p1 - 1).UserNum > p2)
		{
			p3 = 15288;
			return false;
		}
		return true;
	}

	protected int _0024xUB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return 0;
		}
		return iLBOperationalActivityBase._0024eke();
	}

	public ConfigDataGDTribulationChallengeInfo _0024XUB()
	{
		int num = _0024xUB();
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

	public GDTribulationEntryInfo _0024oVD(int p1)
	{
		return _0024ilb._0024lAE(p1);
	}

	public void _0024OVD(int p1)
	{
		_0024ilb._0024ZAE(p1);
	}

	public void _0024pVD(int p1, int p2)
	{
		_0024ilb._0024abE(p1, p2);
	}

	public void _0024PVD(int p1)
	{
		_0024ilb._0024AbE(p1);
	}

	public void _0024qVD(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.Config.Levelds.Contains(p2))
		{
			return;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		while (configDataGDTribulationLevelInfo != null)
		{
			_0024ilb._0024SAE(p1, configDataGDTribulationLevelInfo.ID);
			if (configDataGDTribulationLevelInfo.PreLevelID > 0)
			{
				configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(configDataGDTribulationLevelInfo.PreLevelID);
				continue;
			}
			break;
		}
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_GDTribulation;
	}

	private bool _0024QVD(BattleType p1, out int p2)
	{
		if (p1 == BattleType.BattleType_GDTribulation)
		{
			int p3 = _0024nUB();
			int num = _0024NUB();
			_0024ilb._0024sAE(p3, num);
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(num);
			if (configDataGDTribulationLevelInfo != null && configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_NormalBattle)
			{
				p2 = 0;
				return true;
			}
		}
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QVD
		return this._0024QVD(p1, out p2);
	}

	private IEnumerable<int> _0024rVD(BattleType p1)
	{
		if (p1 == BattleType.BattleType_GDTribulation)
		{
			int p2 = _0024nUB();
			int p3 = _0024NUB();
			return _0024yUB(p2, p3);
		}
		return new List<int>();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rVD
		return this._0024rVD(p1);
	}

	private List<int> _0024yUB(int p1, int p2)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024ilb._0024sAE(p1, p2);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null || (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle && configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle))
		{
			return new List<int>();
		}
		HashSet<int> hashSet = new HashSet<int>();
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			gDTribulationLevelInfo._0024Fjb(hashSet);
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
			gDTribulationEntryInfo._0024Djb(gDTribulationEntryInfo.Config.BossBattleLevelIds, hashSet);
		}
		return hashSet.ToList();
	}

	private BattleBase _0024RVD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4GDTribulation(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RVD
		return this._0024RVD(p1, p2);
	}

	private void _0024sVD(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sVD
		this._0024sVD(p1);
	}

	private void _0024SVD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SVD
		this._0024SVD(p1, out p2);
	}

	private BattleCamp _0024tVD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tVD
		return this._0024tVD(p1);
	}

	private bool _0024TVD(BattleType p1)
	{
		if (p1 == BattleType.BattleType_GDTribulation)
		{
			int p2 = _0024nUB();
			int p3 = _0024NUB();
			return _0024YUB(p2, p3);
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TVD
		return this._0024TVD(p1);
	}

	private bool _0024YUB(int p1, int p2)
	{
		if (!_0024LUB(p1, p2))
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_0024MUB());
		if (configDataBattleSceneInfo == null)
		{
			return true;
		}
		return !configDataBattleSceneInfo.IsSkipInit;
	}

	private bool _0024uVD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		if (p1 == BattleType.BattleType_GDTribulation)
		{
			int p4 = _0024nUB();
			int p5 = _0024NUB();
			GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p4);
			if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
			{
				throw new NotImplementedException();
			}
			p3 = 0;
			if (_0024YUB(p4, p5))
			{
				int p6 = _0024MUB();
				if (_0024zUB(p4, p5, p6, p2) <= 0)
				{
					p3 = 15293;
					return false;
				}
			}
			return true;
		}
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uVD
		return this._0024uVD(p1, p2, out p3);
	}

	private int _0024zUB(int p1, int p2, int p3, List<PlayerTeamBattleFormationInfo.Item> p4)
	{
		int num = 0;
		if (p4 == null)
		{
			return num;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p1);
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024ilb._0024sAE(p1, p2);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo == null)
		{
			return num;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(gDTribulationEntryInfo.LeaderCharId);
		if (configDataGDTribulationLeaderInfo == null)
		{
			return num;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p3);
		if (configDataBattleSceneInfo == null || configDataGDTribulationLevelInfo.LeaderFormationPos < 0 || configDataGDTribulationLevelInfo.LeaderFormationPos >= configDataBattleSceneInfo.AttackTeamFormationGrids.Count)
		{
			return num;
		}
		ConfActorPose confActorPose = configDataBattleSceneInfo.AttackTeamFormationGrids.get_Item(configDataGDTribulationLevelInfo.LeaderFormationPos);
		foreach (PlayerTeamBattleFormationInfo.Item item in p4)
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

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024UVD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UVD
		this._0024UVD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024vVD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vVD
		this._0024vVD(p1, ref p2, ref p3, p4);
	}

	private void _0024VVD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		if (p1 != BattleType.BattleType_GDTribulation)
		{
			return;
		}
		int p5 = _0024nUB();
		int num = _0024NUB();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p5);
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024ilb._0024sAE(p5, num);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(num);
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
					p3.Add(item);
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
				p3.Add(item2);
			}
		}
		if (gDTribulationEntryInfo.LeaderCharId > 0 && _0024LUB(p5, num))
		{
			ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(gDTribulationEntryInfo.LeaderCharId);
			if (configDataGDTribulationLeaderInfo != null && configDataGDTribulationLeaderInfo.SkillIds != null)
			{
				foreach (int skillId in configDataGDTribulationLeaderInfo.SkillIds)
				{
					ConfigDataGDTribulationLeaderSkillInfo configDataGDTribulationLeaderSkillInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderSkillInfo(skillId);
					if (configDataGDTribulationLeaderSkillInfo != null && configDataGDTribulationLeaderSkillInfo.BufId > 0 && _0024HVD(skillId))
					{
						ParticularBufInfo item3 = new ParticularBufInfo
						{
							CharId = configDataGDTribulationLeaderInfo.CharId,
							BufId = configDataGDTribulationLeaderSkillInfo.BufId,
							BufSrcType = BufSrcType.GDTribulation
						};
						p3.Add(item3);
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
				p3.Add(item4);
			}
		}
		int num2 = _0024Eyd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SkillBuf);
		if (num2 > 0)
		{
			ParticularBufInfo item5 = new ParticularBufInfo
			{
				CharId = configDataFaBaoInfo.CharacterID,
				BufId = num2,
				BufSrcType = BufSrcType.GDTribulation
			};
			p3.Add(item5);
		}
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VVD
		this._0024VVD(p1, p2, ref p3, ref p4);
	}

	private void _0024wVD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		_ = 63;
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wVD
		this._0024wVD(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024WVD(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WVD
		return this._0024WVD(p1);
	}

	private IEnumerable<BattleType> _0024xVD()
	{
		yield return BattleType.BattleType_GDTribulation;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024cLd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xVD
		return this._0024xVD();
	}

	private bool _0024XVD(BattleType p1)
	{
		if (p1 == BattleType.BattleType_GDTribulation)
		{
			int p2 = _0024nUB();
			GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p2);
			if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024CLd(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XVD
		return this._0024XVD(p1);
	}

	private void _0024yVD(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		if (p1 != BattleType.BattleType_GDTribulation)
		{
			return;
		}
		int p3 = _0024nUB();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p3);
		if (gDTribulationEntryInfo == null)
		{
			return;
		}
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024ZUB();
		if (list.Count <= 0)
		{
			return;
		}
		foreach (PlayerTeamBattleFormationInfo.FaBaoItem item in list)
		{
			p2.m_fabaoItems.Add(item);
		}
		p2.m_fabaoRuleId = gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoRuleId;
		int num = gDTribulationEntryInfo._0024cjb();
		foreach (int item2 in gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoExtChar)
		{
			ConfigDataGDTribulationFaBaoCharExtInfo configDataGDTribulationFaBaoCharExtInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoCharExtInfo(item2);
			if (configDataGDTribulationFaBaoCharExtInfo != null && configDataGDTribulationFaBaoCharExtInfo.StudyFaBaoNum == num && configDataGDTribulationFaBaoCharExtInfo.CarryId > 0)
			{
				p2.m_fabaoCarryId = configDataGDTribulationFaBaoCharExtInfo.CarryId;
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
			int num2 = _0024Eyd(gDTribulationEntryInfo, item3.Key);
			if (num2 > 0)
			{
				p2.m_fabaoCustomized.set_Item(item3.Value, num2);
			}
		}
	}

	void ICustomizedFaBaoProviderForBattle._0024dLd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yVD
		this._0024yVD(p1, p2);
	}

	public int _0024Eyd(GDTribulationEntryInfo p1, GDTribulationFabaoStrengthType p2)
	{
		int p3 = p1._0024ejb((int)p2);
		return _0024sUB(p1.Config.FaBaoSetupCfg.FaBaoStrengthIds, (int)p2, p3)?.EffectNum ?? 0;
	}

	private bool _0024YVD(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		p3 = 0;
		if (p1 == BattleType.BattleType_GDTribulation)
		{
			int p4 = _0024nUB();
			GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p4);
			if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || gDTribulationEntryInfo.Config.FaBaoSetupCfg == null)
			{
				p3 = 15251;
				return false;
			}
			List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024ZUB();
			if (list.Count != p2.m_fabaoItems.Count)
			{
				p3 = 15281;
				return false;
			}
			Dictionary<GDTribulationFabaoStrengthType, int> dictionary = new Dictionary<GDTribulationFabaoStrengthType, int>
			{
				[GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SKillFaBaoPoint] = 2,
				[GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_CoolDown] = 1,
				[GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_TurnRecover] = 3
			};
			int num = 0;
			foreach (KeyValuePair<GDTribulationFabaoStrengthType, int> item in dictionary)
			{
				int num2 = _0024Eyd(gDTribulationEntryInfo, item.Key);
				if (num2 > 0)
				{
					num++;
					int value = 0;
					p2.m_fabaoCustomized.TryGetValue(item.Value, out value);
					if (value != num2)
					{
						p3 = 15281;
						return false;
					}
				}
			}
			if (num != p2.m_fabaoCustomized.Count)
			{
				p3 = 15281;
				return false;
			}
			if (list.Count > 0 && gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoRuleId != p2.m_fabaoRuleId)
			{
				p3 = 15281;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedFaBaoProviderForBattle._0024DLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YVD
		return this._0024YVD(p1, p2, out p3);
	}

	private List<PlayerTeamBattleFormationInfo.FaBaoItem> _0024ZUB()
	{
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();
		int p = _0024nUB();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024ilb._0024lAE(p);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return list;
		}
		FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo(gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId);
		faBaoInstanceInfo.CurLevel = new FaBaoLevelInfo
		{
			Level = gDTribulationEntryInfo._0024cjb()
		};
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId);
		int num = _0024Eyd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SlotLevel);
		if (num > 0 && configDataFaBaoInfo != null && configDataFaBaoInfo.SoulSlots.Count > 0)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024hib(configDataFaBaoInfo.GetSoulSlotInfo(0).ID);
			faBaoSoulSlotInfo.Unlock = true;
			faBaoSoulSlotInfo.PointLevel = num;
			faBaoInstanceInfo.SoulSlotInfos.set_Item(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
		}
		PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = new PlayerTeamBattleFormationInfo.FaBaoItem();
		faBaoItem.m_faBaoInstanceInfo = faBaoInstanceInfo;
		faBaoItem.m_slotId = 1;
		list.Add(faBaoItem);
		return list;
	}

	protected IStaticActor _0024avB(EquipSeparatorType p1, int p2)
	{
		return m_compEquipSeparatorBase._0024ItD(p1, p2);
	}

	private GameFunctionType _0024zVD()
	{
		return GameFunctionType.GameFunctionType_GDTribulation;
	}

	GameFunctionType ICustomizedProviderForEquipSeparator._0024OtD()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zVD
		return this._0024zVD();
	}

	private bool _0024ZVD(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024JUB(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return false;
		}
		if (!gDTribulationEntryInfo.SPCharInfos.ContainsKey(p2))
		{
			return false;
		}
		return true;
	}

	bool ICustomizedProviderForEquipSeparator._0024ptD(int p1, int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZVD
		return this._0024ZVD(p1, p2);
	}

	private int _0024awD(int p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024JUB(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return 0;
		}
		return gDTribulationEntryInfo.Config.SPCharSetupCfg.SkillPointMax;
	}

	int ICustomizedProviderForEquipSeparator._0024PtD(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $awD
		return this._0024awD(p1);
	}

	private int _0024AwD(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024JUB(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null)
		{
			return 0;
		}
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			return 0;
		}
		return value.UpInnerCosts;
	}

	int ICustomizedProviderForEquipSeparator._0024qtD(int p1, int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AwD
		return this._0024AwD(p1, p2);
	}

	private void _0024bwD(int p1, int p2, out List<int> p3, out List<int> p4)
	{
		p3 = new List<int>();
		p4 = new List<int>();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024JUB(p1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			if (value.Study3CActiveSkillIds != null)
			{
				p3.AddRange(value.Study3CActiveSkillIds);
			}
			if (value.Study3CPassiveSkillIds != null)
			{
				p4.AddRange(value.Study3CPassiveSkillIds);
			}
		}
	}

	void ICustomizedProviderForEquipSeparator._0024QtD(int p1, int p2, out List<int> p3, out List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bwD
		this._0024bwD(p1, p2, out p3, out p4);
	}

	protected virtual void _0024BwD(uint p1)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			return;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024kUB();
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.Config != null && !gDTribulationEntryInfo.Config.IsResident)
		{
			ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = gDTribulationEntryInfo.Config.FaBaoSetupCfg;
			DateTime dateTime = m_compBasicCtxBase._0024PUd();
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
				_0024ilb._0024MAE(gDTribulationEntryInfo.Id, faBaoSetupCfg.GiveFaBaoLevel, dateTime2);
				dateTime2 = dateTime2.AddDays(faBaoSetupCfg.GiveFaBaoLevelStep);
			}
			if (num > 0)
			{
				_0024OrB("[GDTrib] OnFaBaoLevelRefresh fabaoLevel:{0} giveLevel:{1} lastFreshTime:{2}", gDTribulationEntryInfo.FaBaoLevel, num, gDTribulationEntryInfo.FaBaoPointLastFreshTime);
			}
		}
	}

	protected void _0024AvB(int p1, int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			return;
		}
		foreach (GDTribulationEntryInfo item in _0024ilb._0024kAE())
		{
			if (item.SPCharInfos.ContainsKey(p1) && !m_compEquipSeparatorBase._0024ltD(item.Config.ESType, p1))
			{
				_0024uUB(item.Id, p1);
			}
		}
	}

	protected void _0024bvB(int p1, int p2, bool p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			return;
		}
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(p1, p2);
		if (innerForceArcaneSkillConf == null || innerForceArcaneSkillConf.Skill2 != p2 || innerForceArcaneSkillConf.IsActive2 != p3)
		{
			return;
		}
		foreach (GDTribulationEntryInfo item in _0024ilb._0024kAE())
		{
			if (item.SPCharInfos.ContainsKey(p1) && !m_compEquipSeparatorBase._0024ltD(item.Config.ESType, p1))
			{
				_0024vUB(item.Id, p1, p2, p3);
			}
		}
	}

	protected void _0024BvB(int p1, int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			return;
		}
		foreach (GDTribulationEntryInfo item in _0024ilb._0024kAE())
		{
			ConfigDataEquipSeparatorKongFuSetupInfo configDataEquipSeparatorKongFuSetupInfo = m_compEquipSeparatorBase._0024LtD(item.Config.ESType, p1);
			ConfigDataEquipSeparatorKongFuSetupInfo configDataEquipSeparatorKongFuSetupInfo2 = m_compEquipSeparatorBase._0024LtD(item.Config.ESType, p2);
			if (configDataEquipSeparatorKongFuSetupInfo == null || configDataEquipSeparatorKongFuSetupInfo2 == null)
			{
				continue;
			}
			bool flag = configDataEquipSeparatorKongFuSetupInfo.InnerForcePoint > configDataEquipSeparatorKongFuSetupInfo2.InnerForcePoint;
			bool flag2 = configDataEquipSeparatorKongFuSetupInfo2.InnerArcaneSkills != 2 && configDataEquipSeparatorKongFuSetupInfo.InnerArcaneSkills == 2;
			foreach (KeyValuePair<int, GDTribulationSPCharInfo> sPCharInfo in item.SPCharInfos)
			{
				int key = sPCharInfo.Key;
				if (!m_compEquipSeparatorBase._0024ltD(item.Config.ESType, key))
				{
					continue;
				}
				if (flag)
				{
					_0024uUB(item.Id, key);
				}
				if (!flag2)
				{
					continue;
				}
				GDTribulationSPCharInfo value = sPCharInfo.Value;
				foreach (int item2 in new List<int>(value.Study3CActiveSkillIds))
				{
					_0024vUB(item.Id, key, item2, p4: true);
				}
				foreach (int item3 in new List<int>(value.Study3CPassiveSkillIds))
				{
					_0024vUB(item.Id, key, item3, p4: false);
				}
			}
		}
	}

	protected void _0024cvB(int p1)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			return;
		}
		foreach (GDTribulationEntryInfo item in _0024ilb._0024kAE())
		{
			_0024lUB(item.Id, p1);
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CharacterInnerPointChange:
			if (p1 is GameEventDefault gameEventDefault4)
			{
				_0024AvB(gameEventDefault4.m_p1, gameEventDefault4.m_p2);
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (p1 is GameEventDefault gameEventDefault2)
			{
				_0024bvB(gameEventDefault2.m_p1, gameEventDefault2.m_p2, gameEventDefault2.m_p3 == 1);
			}
			break;
		case GameEventIdDefine.CharacterAdd:
			if (p1 is GameEventDefault gameEventDefault3)
			{
				_0024cvB(gameEventDefault3.m_p1);
			}
			break;
		case GameEventIdDefine.PlayerLevelUp:
			if (p1 is GameEventDefault gameEventDefault)
			{
				_0024BvB(gameEventDefault.m_p1, gameEventDefault.m_p2);
			}
			break;
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Ilb;
	}

	private void _0024CvB(ConfigDataGDTribulationEntryInfo p1, DateTime p2)
	{
		int iD = p1.ID;
		if (_0024ilb._0024lAE(iD) != null)
		{
			return;
		}
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = p1.FaBaoSetupCfg;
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
		foreach (int sPCharId in p1.SPCharSetupCfg.SPCharIds)
		{
			if (m_compCharacterBase._0024snD(sPCharId) != null && !list2.Contains(sPCharId))
			{
				list2.Add(sPCharId);
			}
		}
		_0024ilb._0024LAE(iD, p2, faBaoSetupCfg.InitFaBaoLevel, list, list2, p6: false);
	}

	private void _0024dvB(ConfigDataGDTribulationEntryInfo p1, DateTime p2)
	{
		int iD = p1.ID;
		if (_0024ilb._0024lAE(iD) != null)
		{
			return;
		}
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = p1.FaBaoSetupCfg;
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
		foreach (int sPCharId in p1.SPCharSetupCfg.SPCharIds)
		{
			if (m_compCharacterBase._0024snD(sPCharId) != null && !list2.Contains(sPCharId))
			{
				list2.Add(sPCharId);
			}
		}
		_0024ilb._0024LAE(iD, p2, faBaoSetupCfg.InitFaBaoLevel, list, list2, p6: true);
		for (int i = 0; i < faBaoSetupCfg.GiveFaBaoLevelWeeks; i++)
		{
			_0024ilb._0024MAE(iD, faBaoSetupCfg.GiveFaBaoLevel, DateTime.MinValue);
		}
	}

	protected void _0024DvB(ConfigDataGDTribulationEntryInfo p1)
	{
		if (p1 != null && p1.IsResident && p1.KillEffectId > 0 && m_compCharacterBase._0024qoD(p1.KillEffectId) == null)
		{
			m_compCharacterBase._0024RoD(p1.KillEffectId);
		}
	}

	protected List<GDTribulationEntryInfo> _0024evB()
	{
		List<GDTribulationEntryInfo> list = new List<GDTribulationEntryInfo>();
		foreach (GDTribulationEntryInfo item in _0024ilb._0024kAE())
		{
			if (item.Config != null && item.Config.IsResident)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected void _0024EvB()
	{
		foreach (GDTribulationEntryInfo item in _0024evB())
		{
			foreach (int sPCharId in item.Config.SPCharSetupCfg.SPCharIds)
			{
				_0024lUB(item.Id, sPCharId);
			}
			if (!item.ResidentConverted)
			{
				_0024fvB(item);
			}
		}
	}

	private void _0024fvB(GDTribulationEntryInfo p1)
	{
		if (p1 == null || p1.ResidentConverted)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		ConfigDataGDTribulationFaBaoSetupInfo faBaoSetupCfg = p1.Config.FaBaoSetupCfg;
		_ = p1.Config.SPCharSetupCfg;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.Config.SPItemID);
		int num4 = (int)m_compBagBase._0024gID(configDataItemInfo.ID);
		if (num4 > 0)
		{
			m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, num4, GameFunctionType.GameFunctionType_GDTribulationSPChar);
		}
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.SlotPointItemId);
		int num5 = (int)m_compBagBase._0024gID(configDataItemInfo2.ID);
		if (num5 > 0)
		{
			m_compBagBase._0024OiD(configDataItemInfo2.ItemType, configDataItemInfo2.ID, num5, GameFunctionType.GameFunctionType_GDTribulationFaBao);
		}
		ConfigDataItemInfo configDataItemInfo3 = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.StrengthPointItemId);
		int num6 = (int)m_compBagBase._0024gID(configDataItemInfo3.ID);
		if (num6 > 0)
		{
			m_compBagBase._0024OiD(configDataItemInfo3.ItemType, configDataItemInfo3.ID, num6, GameFunctionType.GameFunctionType_GDTribulationFaBao);
		}
		foreach (GDTribulationLevelInfo value in p1.LevelInfos.Values)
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
					_0024ilb._0024zAE(p1.Id, value.LevelID);
				}
				if (configDataGDTribulationLevelInfo.ResidentCompensation.Count == 3)
				{
					num += configDataGDTribulationLevelInfo.ResidentCompensation.get_Item(0);
					num2 += configDataGDTribulationLevelInfo.ResidentCompensation.get_Item(1);
					num3 += configDataGDTribulationLevelInfo.ResidentCompensation.get_Item(2);
				}
			}
		}
		foreach (ConfigDataGDTribulationCreditRewardInfo creditReward in ConfigDataGDTribulationCreditRewardInfo.GetCreditRewards(p1.Config.BossCreditGroupId))
		{
			if (p1.BossBattleGetCreditStage >= creditReward.StageIndex && creditReward.ResidentCompensation.Count == 3)
			{
				num += creditReward.ResidentCompensation.get_Item(0);
				num2 += creditReward.ResidentCompensation.get_Item(1);
				num3 += creditReward.ResidentCompensation.get_Item(2);
			}
		}
		int num7 = 1 + faBaoSetupCfg.GiveFaBaoLevel * faBaoSetupCfg.GiveFaBaoLevelWeeks - p1.FaBaoLevel;
		if (num7 > 0)
		{
			_0024ilb._0024MAE(p1.Id, num7, DateTime.MinValue);
		}
		_0024ilb._0024KAE(p1.Id);
		foreach (int faBaoSlotId in faBaoSetupCfg.FaBaoSlotIds)
		{
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(faBaoSlotId);
			if (configDataGDTribulationFaBaoInfo != null && configDataGDTribulationFaBaoInfo.PreFaBaoID <= 0 && configDataGDTribulationFaBaoInfo.StudyNeedPoints <= 0)
			{
				_0024ilb._0024nAE(p1.Id, faBaoSlotId);
			}
		}
		if (num > 0)
		{
			ConfigDataItemInfo configDataItemInfo4 = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.Config.SPItemID);
			m_compBagBase._0024oiD(configDataItemInfo4.ItemType, configDataItemInfo4.ID, num, GameFunctionType.GameFunctionType_GDTribulationSPChar);
		}
		if (num2 > 0)
		{
			ConfigDataItemInfo configDataItemInfo5 = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.SlotPointItemId);
			m_compBagBase._0024oiD(configDataItemInfo5.ItemType, configDataItemInfo5.ID, num2, GameFunctionType.GameFunctionType_GDTribulationFaBao);
		}
		if (num3 > 0)
		{
			ConfigDataItemInfo configDataItemInfo6 = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSetupCfg.StrengthPointItemId);
			m_compBagBase._0024oiD(configDataItemInfo6.ItemType, configDataItemInfo6.ID, num3, GameFunctionType.GameFunctionType_GDTribulationFaBao);
		}
	}
}

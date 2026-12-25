using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRelicBattleBase : GamePlayerCompBase, IGamePlayerCompRelicBattleBase, IGamePlayerComp, IGamePlayerRelicBattleBase, ICustomizedProviderForBattle, IGameEventPipeListener
{
	private IRelicBattleDataContainerBase _0024Zob;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IOperateLog m_operateLog;

	private static readonly List<GameEventIdDefine> _0024aOb = new List<GameEventIdDefine> { GameEventIdDefine.CharacterInnerPointChange };

	protected GamePlayerCompRelicBattleBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "RelicBattle";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024NrB()._0024aQD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compPipeBase._0024RtD(this);
		_0024Zob = _0024NrB()._0024sRd();
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024wfc(p1);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024Wfc(p1);
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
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

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024wfc(p1);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024Wfc(p1);
			}
		};
	}

	public RelicBattleEntryInfo _0024gee(int p1)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Zob._0024GgE(p1);
		if (relicBattleEntryInfo == null)
		{
			if (!_0024Ofc(p1, out var _))
			{
				return relicBattleEntryInfo;
			}
			relicBattleEntryInfo = _0024Zob._0024GgE(p1);
		}
		return relicBattleEntryInfo;
	}

	public ConfigDataRelicBattleEntryInfo _0024Gee()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_RelicBattle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return null;
		}
		return ConfigDataRelicBattleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024eke());
	}

	protected RelicBattleEntryInfo _0024ofc()
	{
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = _0024Gee();
		if (configDataRelicBattleEntryInfo == null)
		{
			return null;
		}
		if (!_0024Ofc(configDataRelicBattleEntryInfo.ID, out var _))
		{
			return null;
		}
		return _0024Zob._0024GgE(configDataRelicBattleEntryInfo.ID);
	}

	protected bool _0024Ofc(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = _0024Gee();
		if (configDataRelicBattleEntryInfo == null)
		{
			p2 = 6906;
			return false;
		}
		if (configDataRelicBattleEntryInfo.ID != p1)
		{
			p2 = 15301;
			return false;
		}
		if (_0024Zob._0024GgE(p1) == null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_RelicBattle);
			_0024pfc(configDataRelicBattleEntryInfo, iLBOperationalActivityBase._0024Gke(), iLBOperationalActivityBase._0024hke());
		}
		return true;
	}

	private void _0024pfc(ConfigDataRelicBattleEntryInfo p1, DateTime p2, DateTime p3)
	{
		int iD = p1.ID;
		if (_0024Zob._0024GgE(iD) == null)
		{
			_0024Zob._0024HgE(iD, p2, p3);
		}
	}

	public bool _0024hee(int p1, int p2, out int p3)
	{
		if (!_0024Ofc(p1, out p3))
		{
			return false;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Zob._0024GgE(p1);
		if (!relicBattleEntryInfo.Config.LevelIds.Contains(p2))
		{
			p3 = 15302;
			return false;
		}
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(p2);
		if (configDataRelicBattleLevelInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (configDataRelicBattleLevelInfo.PreLevelId > 0 && (!relicBattleEntryInfo.LevelInfos.TryGetValue(configDataRelicBattleLevelInfo.PreLevelId, out var value) || !value.FirstPass))
		{
			p3 = 15303;
			return false;
		}
		RelicBattleLevelInfo relicBattleLevelInfo = _0024Zob._0024IgE(p1, p2);
		if (relicBattleLevelInfo.BattleRecordInfo != null)
		{
			p3 = 15305;
			return false;
		}
		if (!relicBattleLevelInfo.FirstPass && !m_compBasicCtxBase._0024BJD(configDataRelicBattleLevelInfo.FirstPassEnergy))
		{
			p3 = 2005;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024Pfc(int p1, int p2)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Zob._0024GgE(p1);
		if (relicBattleEntryInfo != null && relicBattleEntryInfo.Config != null)
		{
			ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(p2);
			if (configDataRelicBattleLevelInfo != null)
			{
				int battleSceneId = configDataRelicBattleLevelInfo.BattleSceneId;
				int relicIdOfDifficulty = relicBattleEntryInfo.Config.GetRelicIdOfDifficulty(configDataRelicBattleLevelInfo.Difficulty);
				m_compBattleBase._0024LKd(BattleType.BattleType_RelicBattle, p1, p2, battleSceneId, relicIdOfDifficulty);
				m_operateLog.OutputFightOperateLog(battleSceneId, BattleType.BattleType_RelicBattle, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			}
		}
	}

	protected int _0024qfc()
	{
		return m_compBattleBase._0024KKd(2);
	}

	protected int _0024Qfc()
	{
		return m_compBattleBase._0024KKd(0);
	}

	protected int _0024rfc()
	{
		return m_compBattleBase._0024KKd(1);
	}

	protected int _0024Rfc()
	{
		return m_compBattleBase._0024KKd(3);
	}

	protected RelicBattleLevelRecordInfo _0024sfc(int p1, int p2, int p3, List<int> p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Zob._0024GgE(p1);
		if (relicBattleEntryInfo == null || relicBattleEntryInfo.Config == null)
		{
			return null;
		}
		RelicBattleLevelInfo relicBattleLevelInfo = _0024Zob._0024IgE(p1, p2);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(p2);
		if (relicBattleLevelInfo == null || configDataRelicBattleLevelInfo == null)
		{
			return null;
		}
		if (!relicBattleLevelInfo.FirstPass)
		{
			if (configDataRelicBattleLevelInfo.FirstPassEnergy > 0)
			{
				m_compBasicCtxBase._0024DkD(-configDataRelicBattleLevelInfo.FirstPassEnergy, GameFunctionType.GameFunctionType_RelicBattle, p3: true, p2.ToString() ?? "");
			}
			foreach (int item in p6._0024Rfb(m_compBasicCtxBase._0024qkD()))
			{
				m_compCharacterBase._0024unD(item, configDataRelicBattleLevelInfo.CharacterExp, GameFunctionType.GameFunctionType_RelicBattle);
			}
			m_compBasicCtxBase._0024dkD(configDataRelicBattleLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_RelicBattle, p2.ToString() ?? "");
			foreach (int lowDifficultyLevel in relicBattleEntryInfo.Config.GetLowDifficultyLevels(configDataRelicBattleLevelInfo))
			{
				_0024Zob._0024JgE(p1, lowDifficultyLevel);
			}
		}
		RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = _0024tfc(relicBattleEntryInfo.Config, configDataRelicBattleLevelInfo, p4, p5, p6);
		_0024Zob._0024jgE(p1, relicBattleLevelRecordInfo);
		if (relicBattleLevelRecordInfo != null)
		{
			_0024OrB("entryId:{0} recordInfo:{1}", p1, relicBattleLevelRecordInfo.ToString());
		}
		return relicBattleLevelRecordInfo;
	}

	protected void _0024Sfc(int p1, int p2, int p3, BattleRecord p4, BattleResultStatInfo p5)
	{
		m_compBattleBase._0024Eld(BattleType.BattleType_RelicBattle, p4, p5._0024Sfb());
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.RelicBattleFinished, p1, p2));
		Dictionary<string, object> dictionary = p4._0024jfb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		string p6 = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(p3, BattleType.BattleType_RelicBattle, p4.m_controlTypes.get_Item(0), BattleResult.Win, p4, p5._0024Sfb(), null, null, p6);
		m_compBattleBase._0024rKd();
	}

	private RelicBattleLevelRecordInfo _0024tfc(ConfigDataRelicBattleEntryInfo p1, ConfigDataRelicBattleLevelInfo p2, List<int> p3, BattleRecord p4, BattleResultStatInfo p5)
	{
		RelicBattleLevelRecordInfo recordInfo = new RelicBattleLevelRecordInfo(p2.ID);
		recordInfo.RelicId = p1.GetRelicIdOfDifficulty(p2.Difficulty);
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = p4.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtxBase._0024qkD());
		recordInfo.RelicCharId = _0024Tfc(p1.ID, p2.ID, p4.m_battleSceneId, playerTeamBattleFormationInfo?.m_members);
		int p6 = m_compBattleBase._0024Ild(p4.m_battleSceneId);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024GND(p1.StaticPoolId, p6);
		foreach (int item2 in p5._0024Rfb(m_compBasicCtxBase._0024qkD()))
		{
			IStaticActor staticActor = staticActorPool._0024tQd(item2);
			if (staticActor != null)
			{
				CharSimpleInfo item = staticActor._0024pMD();
				recordInfo.CharInfos.Add(item);
			}
		}
		if (recordInfo.RelicCharId > 0 && p5.m_userId2BattleStatistics.TryGetValue(m_compBasicCtxBase._0024qkD(), out var value))
		{
			CharacterBattleStatistics characterBattleStatistics = value.ChacterBattleStatisticsInfos.Find((CharacterBattleStatistics characterBattleStatistics2) => characterBattleStatistics2.CharId == recordInfo.RelicCharId && characterBattleStatistics2.MasterCharId == 0);
			if (characterBattleStatistics != null)
			{
				recordInfo.Damage = characterBattleStatistics.Damage;
				if (characterBattleStatistics.MaxDamageSource != null && characterBattleStatistics.MaxDamageSource.m_srcType == DamageSourceType.Skill)
				{
					recordInfo.SkillDamage = characterBattleStatistics.MaxDamage;
					recordInfo.SkillId = characterBattleStatistics.MaxDamageSource.m_srcParam1;
				}
			}
		}
		recordInfo.CompleteAchIds.AddRange(p3);
		return recordInfo;
	}

	private int _0024Tfc(int p1, int p2, int p3, List<PlayerTeamBattleFormationInfo.Item> p4)
	{
		int num = 0;
		if (p4 == null)
		{
			return num;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Zob._0024GgE(p1);
		RelicBattleLevelInfo relicBattleLevelInfo = _0024Zob._0024IgE(p1, p2);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(p2);
		if (relicBattleEntryInfo == null || relicBattleEntryInfo.Config == null || relicBattleLevelInfo == null || configDataRelicBattleLevelInfo == null)
		{
			return num;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p3);
		if (configDataBattleSceneInfo == null || configDataRelicBattleLevelInfo.RelicPos < 0 || configDataRelicBattleLevelInfo.RelicPos >= configDataBattleSceneInfo.AttackTeamFormationGrids.Count)
		{
			return num;
		}
		ConfActorPose confActorPose = configDataBattleSceneInfo.AttackTeamFormationGrids.get_Item(configDataRelicBattleLevelInfo.RelicPos);
		foreach (PlayerTeamBattleFormationInfo.Item item in p4)
		{
			if (item.m_location.HasValue && item.m_location.HasValue && item.m_location.Value.X == confActorPose.X && item.m_location.Value.Y == confActorPose.Y)
			{
				num = item.m_charIntanceInfo.m_charId;
				break;
			}
		}
		if (!relicBattleEntryInfo.Config.RelicCharIds.Contains(num) && !relicBattleEntryInfo.Config.YongCharIds.Contains(num))
		{
			num = 0;
		}
		return num;
	}

	public bool _0024Hee(int p1, int p2, out int p3)
	{
		if (!_0024Ofc(p1, out p3))
		{
			return false;
		}
		RelicBattleLevelInfo relicBattleLevelInfo = _0024Zob._0024IgE(p1, p2, p3: false);
		if (relicBattleLevelInfo == null || relicBattleLevelInfo.BattleRecordInfo == null)
		{
			p3 = 15304;
			return false;
		}
		return true;
	}

	protected void _0024ufc(int p1, int p2)
	{
		_0024Zob._0024kgE(p1, p2);
	}

	public void _0024iee(List<RelicBattleEntryRankInfo> p1)
	{
		if (p1 != null && p1.Count != 0)
		{
			_0024Zob._0024ngE(p1);
		}
	}

	public int _0024nLe(int p1, int p2, int p3)
	{
		int num = 0;
		if (p3 < 1 || p3 > 3)
		{
			return num;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024ofc();
		if (relicBattleEntryInfo == null || relicBattleEntryInfo.Config == null)
		{
			return num;
		}
		List<int> list = new List<int>();
		if (p1 == 0)
		{
			list.AddRange(relicBattleEntryInfo.Config.Difficuties);
		}
		else
		{
			list.Add(p1);
		}
		if (p3 == 1)
		{
			foreach (int item in list)
			{
				int num2 = relicBattleEntryInfo._0024plb(item);
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		else
		{
			foreach (int item2 in list)
			{
				if (p2 == 0)
				{
					switch (p3)
					{
					case 2:
					{
						int num4 = relicBattleEntryInfo._0024Plb(item2);
						if (num4 > num)
						{
							num = num4;
						}
						break;
					}
					case 3:
					{
						int num3 = relicBattleEntryInfo._0024qlb(item2);
						if (num3 > num)
						{
							num = num3;
						}
						break;
					}
					}
					continue;
				}
				int num5 = 0;
				foreach (ConfigDataRelicBattleLevelInfo item3 in relicBattleEntryInfo.Config.GetLevelIdsOfDiff(item2))
				{
					num5++;
					if (p2 != num5)
					{
						continue;
					}
					RelicBattleLevelInfo relicBattleLevelInfo = _0024Zob._0024IgE(relicBattleEntryInfo.Id, item3.ID, p3: false);
					if (relicBattleLevelInfo == null)
					{
						continue;
					}
					switch (p3)
					{
					case 2:
						if (relicBattleLevelInfo._0024Qlb() > num)
						{
							num = relicBattleLevelInfo._0024Qlb();
						}
						break;
					case 3:
						if (relicBattleLevelInfo._0024rlb() > num)
						{
							num = relicBattleLevelInfo._0024rlb();
						}
						break;
					}
				}
			}
		}
		return num;
	}

	public void _0024NLe(int p1)
	{
		_0024Zob._0024hgE(p1);
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_RelicBattle;
	}

	private bool _0024oLe(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oLe
		return this._0024oLe(p1, out p2);
	}

	private IEnumerable<int> _0024OLe(BattleType p1)
	{
		if (p1 != BattleType.BattleType_RelicBattle)
		{
			yield break;
		}
		int p2 = _0024Qfc();
		int num = _0024rfc();
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Zob._0024GgE(p2);
		RelicBattleLevelInfo relicBattleLevelInfo = _0024Zob._0024IgE(p2, num);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(num);
		if (relicBattleEntryInfo == null || relicBattleEntryInfo.Config == null || relicBattleLevelInfo == null || configDataRelicBattleLevelInfo == null)
		{
			yield break;
		}
		if (configDataRelicBattleLevelInfo.LevelType == RelicBattleLevelType.RelicBattleLevelType_ShareBattle)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (ConfigDataRelicBattleLevelInfo item in relicBattleEntryInfo.Config.GetLevelIdsOfDiff(configDataRelicBattleLevelInfo.Difficulty))
			{
				if (item.ID == configDataRelicBattleLevelInfo.ID)
				{
					continue;
				}
				if (item.LevelType == RelicBattleLevelType.RelicBattleLevelType_ShareBattle)
				{
					RelicBattleLevelInfo relicBattleLevelInfo2 = _0024Zob._0024IgE(p2, item.ID, p3: false);
					if (relicBattleLevelInfo2 == null || relicBattleLevelInfo2.BattleRecordInfo == null)
					{
						continue;
					}
					foreach (CharSimpleInfo charInfo in relicBattleLevelInfo2.BattleRecordInfo.CharInfos)
					{
						_0024Ufc(relicBattleEntryInfo.Config, hashSet, charInfo.CharId);
					}
				}
				else if (item.LevelType == RelicBattleLevelType.RelicBattleLevelType_FreeBattle)
				{
					RelicBattleLevelInfo relicBattleLevelInfo3 = _0024Zob._0024IgE(p2, item.ID, p3: false);
					if (relicBattleLevelInfo3 != null && relicBattleLevelInfo3.BattleRecordInfo != null && relicBattleLevelInfo3.BattleRecordInfo.RelicCharId > 0)
					{
						_0024Ufc(relicBattleEntryInfo.Config, hashSet, relicBattleLevelInfo3.BattleRecordInfo.RelicCharId);
					}
				}
			}
			foreach (int item2 in hashSet)
			{
				yield return item2;
			}
		}
		else
		{
			if (configDataRelicBattleLevelInfo.LevelType != RelicBattleLevelType.RelicBattleLevelType_FreeBattle)
			{
				yield break;
			}
			HashSet<int> hashSet2 = new HashSet<int>();
			foreach (ConfigDataRelicBattleLevelInfo item3 in relicBattleEntryInfo.Config.GetLevelIdsOfDiff(configDataRelicBattleLevelInfo.Difficulty))
			{
				if (item3.ID != configDataRelicBattleLevelInfo.ID && item3.LevelType == RelicBattleLevelType.RelicBattleLevelType_ShareBattle)
				{
					RelicBattleLevelInfo relicBattleLevelInfo4 = _0024Zob._0024IgE(p2, item3.ID, p3: false);
					if (relicBattleLevelInfo4 != null && relicBattleLevelInfo4.BattleRecordInfo != null && relicBattleLevelInfo4.BattleRecordInfo.RelicCharId > 0)
					{
						_0024Ufc(relicBattleEntryInfo.Config, hashSet2, relicBattleLevelInfo4.BattleRecordInfo.RelicCharId);
					}
				}
			}
			foreach (int item4 in hashSet2)
			{
				yield return item4;
			}
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OLe
		return this._0024OLe(p1);
	}

	private void _0024Ufc(ConfigDataRelicBattleEntryInfo p1, HashSet<int> p2, int p3)
	{
		if (p3 <= 0 || p2 == null || p1 == null)
		{
			return;
		}
		p2.Add(p3);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p3);
		if (configDataCharacterInfo.IsYongCharacter())
		{
			p2.Add(configDataCharacterInfo.RelationalBasicCharacterId);
		}
		if (configDataCharacterBaseInfo == null)
		{
			return;
		}
		ConfigDataCharacterRelationshipInfo configDataCharacterRelationshipInfo = ConfigDataLoader.Instance.GetConfigDataCharacterRelationshipInfo(p3);
		if (configDataCharacterRelationshipInfo == null)
		{
			return;
		}
		foreach (int charId in configDataCharacterRelationshipInfo.CharIds)
		{
			if (p1.AllYongCharIds.Contains(charId))
			{
				p2.Add(charId);
			}
		}
	}

	private BattleBase _0024pLe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4Relic(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pLe
		return this._0024pLe(p1, p2);
	}

	private void _0024PLe(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PLe
		this._0024PLe(p1);
	}

	private void _0024qLe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qLe
		this._0024qLe(p1, out p2);
	}

	private BattleCamp _0024QLe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QLe
		return this._0024QLe(p1);
	}

	private bool _0024rLe(BattleType p1)
	{
		if (p1 == BattleType.BattleType_RelicBattle)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rLe
		return this._0024rLe(p1);
	}

	private bool _0024RLe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		if (p1 == BattleType.BattleType_RelicBattle)
		{
			p3 = 0;
			int p4 = _0024Qfc();
			int p5 = _0024rfc();
			int p6 = _0024qfc();
			if (_0024Tfc(p4, p5, p6, p2) <= 0)
			{
				p3 = 15306;
				return false;
			}
			return true;
		}
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RLe
		return this._0024RLe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024sLe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sLe
		this._0024sLe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024SLe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SLe
		this._0024SLe(p1, ref p2, ref p3, p4);
	}

	private void _0024tLe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		_ = 64;
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tLe
		this._0024tLe(p1, p2, ref p3, ref p4);
	}

	private void _0024TLe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TLe
		this._0024TLe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024uLe(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uLe
		return this._0024uLe(p1);
	}

	protected void _0024vfc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RelicBattle)
		{
			_0024wfc(p1);
		}
	}

	protected void _0024Vfc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RelicBattle)
		{
			_0024Wfc(p1);
		}
	}

	private void _0024wfc(ILBOperationalActivityBase p1)
	{
		ConfigDataRelicBattleEntryInfo entryConfigByActivityId = ConfigDataRelicBattleEntryInfo.GetEntryConfigByActivityId(p1._0024eke());
		if (entryConfigByActivityId == null)
		{
			return;
		}
		foreach (int missionId in entryConfigByActivityId.MissionIds)
		{
			if (!m_compMissionBase._0024VYD(missionId, out var _, out var p3, p4: false) && p3 != 4601)
			{
				_0024qrB("StartActivityTasks mission:{0} Accept failed, err:{1}", missionId, p3);
			}
		}
		_0024OrB("StartActivityTasks");
	}

	private void _0024Wfc(ILBOperationalActivityBase p1)
	{
		m_compMissionBase._0024LIe(MissionType.MissionType_RelicBattle);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent p1)
	{
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024aOb;
	}
}

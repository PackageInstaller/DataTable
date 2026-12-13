using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRelicBattleBase : GamePlayerCompBase, IGamePlayerCompRelicBattleBase, IGamePlayerComp, IGamePlayerRelicBattleBase, ICustomizedProviderForBattle, IGameEventPipeListener
{
	private IRelicBattleDataContainerBase _0024BLb;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IOperateLog m_operateLog;

	private static readonly List<GameEventIdDefine> _0024cLb = new List<GameEventIdDefine> { GameEventIdDefine.CharacterInnerPointChange };

	protected GamePlayerCompRelicBattleBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024kPB()._0024ikD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compPipeBase._0024ZMD(this);
		_0024BLb = _0024kPB()._0024nmd();
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024Icc(iLBOperationalActivityBase);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024jcc(iLBOperationalActivityBase);
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024Icc(iLBOperationalActivityBase);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024jcc(iLBOperationalActivityBase);
			}
		};
	}

	public RelicBattleEntryInfo _0024ZxD(int _1)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024BLb._0024Hye(_1);
		if (relicBattleEntryInfo == null)
		{
			if (!_0024bcc(_1, out var _))
			{
				return relicBattleEntryInfo;
			}
			relicBattleEntryInfo = _0024BLb._0024Hye(_1);
		}
		return relicBattleEntryInfo;
	}

	public ConfigDataRelicBattleEntryInfo _0024aXD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_RelicBattle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return null;
		}
		return ConfigDataRelicBattleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024dCe());
	}

	protected RelicBattleEntryInfo _0024Acc()
	{
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = _0024aXD();
		if (configDataRelicBattleEntryInfo == null)
		{
			return null;
		}
		if (!_0024bcc(configDataRelicBattleEntryInfo.ID, out var _))
		{
			return null;
		}
		return _0024BLb._0024Hye(configDataRelicBattleEntryInfo.ID);
	}

	protected bool _0024bcc(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = _0024aXD();
		if (configDataRelicBattleEntryInfo == null)
		{
			_1 = 6906;
			return false;
		}
		if (configDataRelicBattleEntryInfo.ID != _1)
		{
			_1 = 15301;
			return false;
		}
		if (_0024BLb._0024Hye(_1) == null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_RelicBattle);
			_0024Bcc(configDataRelicBattleEntryInfo, iLBOperationalActivityBase._0024FCe(), iLBOperationalActivityBase._0024gCe());
		}
		return true;
	}

	private void _0024Bcc(ConfigDataRelicBattleEntryInfo _1, DateTime _1, DateTime _1)
	{
		int iD = _1.ID;
		if (_0024BLb._0024Hye(iD) == null)
		{
			_0024BLb._0024Iye(iD, _1, _1);
		}
	}

	public bool _0024AXD(int _1, int _1, out int _1)
	{
		if (!_0024bcc(_1, out _1))
		{
			return false;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024BLb._0024Hye(_1);
		if (!relicBattleEntryInfo.Config.LevelIds.Contains(_1))
		{
			_1 = 15302;
			return false;
		}
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(_1);
		if (configDataRelicBattleLevelInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (configDataRelicBattleLevelInfo.PreLevelId > 0 && (!relicBattleEntryInfo.LevelInfos.TryGetValue(configDataRelicBattleLevelInfo.PreLevelId, out var value) || !value.FirstPass))
		{
			_1 = 15303;
			return false;
		}
		RelicBattleLevelInfo relicBattleLevelInfo = _0024BLb._0024Jye(_1, _1);
		if (relicBattleLevelInfo.BattleRecordInfo != null)
		{
			_1 = 15305;
			return false;
		}
		if (!relicBattleLevelInfo.FirstPass && !m_compBasicCtxBase._0024bDD(configDataRelicBattleLevelInfo.FirstPassEnergy))
		{
			_1 = 2005;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024ccc(int _1, int _1)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024BLb._0024Hye(_1);
		if (relicBattleEntryInfo != null && relicBattleEntryInfo.Config != null)
		{
			ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(_1);
			if (configDataRelicBattleLevelInfo != null)
			{
				int battleSceneId = configDataRelicBattleLevelInfo.BattleSceneId;
				int relicIdOfDifficulty = relicBattleEntryInfo.Config.GetRelicIdOfDifficulty(configDataRelicBattleLevelInfo.Difficulty);
				m_compBattleBase._0024Hfd(BattleType.BattleType_RelicBattle, _1, _1, battleSceneId, relicIdOfDifficulty);
				m_operateLog.OutputFightOperateLog(battleSceneId, BattleType.BattleType_RelicBattle, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			}
		}
	}

	protected int _0024Ccc()
	{
		return m_compBattleBase._0024Gfd(2);
	}

	protected int _0024dcc()
	{
		return m_compBattleBase._0024Gfd(0);
	}

	protected int _0024Dcc()
	{
		return m_compBattleBase._0024Gfd(1);
	}

	protected int _0024ecc()
	{
		return m_compBattleBase._0024Gfd(3);
	}

	protected RelicBattleLevelRecordInfo _0024Ecc(int _1, int _1, int _1, List<int> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024BLb._0024Hye(_1);
		if (relicBattleEntryInfo == null || relicBattleEntryInfo.Config == null)
		{
			return null;
		}
		RelicBattleLevelInfo relicBattleLevelInfo = _0024BLb._0024Jye(_1, _1);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(_1);
		if (relicBattleLevelInfo == null || configDataRelicBattleLevelInfo == null)
		{
			return null;
		}
		if (!relicBattleLevelInfo.FirstPass)
		{
			if (configDataRelicBattleLevelInfo.FirstPassEnergy > 0)
			{
				m_compBasicCtxBase._0024deD(-configDataRelicBattleLevelInfo.FirstPassEnergy, GameFunctionType.GameFunctionType_RelicBattle, _1: true, _1.ToString() ?? "");
			}
			foreach (int item in _1._0024kEb(m_compBasicCtxBase._0024PeD()))
			{
				m_compCharacterBase._0024chD(item, configDataRelicBattleLevelInfo.CharacterExp, GameFunctionType.GameFunctionType_RelicBattle);
			}
			m_compBasicCtxBase._0024CeD(configDataRelicBattleLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_RelicBattle, _1.ToString() ?? "");
			foreach (int lowDifficultyLevel in relicBattleEntryInfo.Config.GetLowDifficultyLevels(configDataRelicBattleLevelInfo))
			{
				_0024BLb._0024Kye(_1, lowDifficultyLevel);
			}
		}
		RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = _0024Fcc(relicBattleEntryInfo.Config, configDataRelicBattleLevelInfo, _1, _1, _1);
		_0024BLb._0024kye(_1, relicBattleLevelRecordInfo);
		if (relicBattleLevelRecordInfo != null)
		{
			_0024lPB("entryId:{0} recordInfo:{1}", _1, relicBattleLevelRecordInfo.ToString());
		}
		return relicBattleLevelRecordInfo;
	}

	protected void _0024fcc(int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		m_compBattleBase._0024aFd(BattleType.BattleType_RelicBattle, _1, _1._0024lEb());
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.RelicBattleFinished, _1, _1));
		Dictionary<string, object> dictionary = _1._0024BEb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_RelicBattle, _1.m_controlTypes.get_Item(0), BattleResult.Win, _1, _1._0024lEb(), null, null, text);
		m_compBattleBase._0024nfd();
	}

	private RelicBattleLevelRecordInfo _0024Fcc(ConfigDataRelicBattleEntryInfo _1, ConfigDataRelicBattleLevelInfo _1, List<int> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		RelicBattleLevelRecordInfo recordInfo = new RelicBattleLevelRecordInfo(_1.ID);
		recordInfo.RelicId = _1.GetRelicIdOfDifficulty(_1.Difficulty);
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtxBase._0024PeD());
		recordInfo.RelicCharId = _0024gcc(_1.ID, _1.ID, _1.m_battleSceneId, playerTeamBattleFormationInfo?.m_members);
		int num = m_compBattleBase._0024eFd(_1.m_battleSceneId);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024OhD(_1.StaticPoolId, num);
		foreach (int item2 in _1._0024kEb(m_compBasicCtxBase._0024PeD()))
		{
			IStaticActor staticActor = staticActorPool._0024old(item2);
			if (staticActor != null)
			{
				CharSimpleInfo item = staticActor._0024OGD();
				recordInfo.CharInfos.Add(item);
			}
		}
		if (recordInfo.RelicCharId > 0 && _1.m_userId2BattleStatistics.TryGetValue(m_compBasicCtxBase._0024PeD(), out var value))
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
		recordInfo.CompleteAchIds.AddRange(_1);
		return recordInfo;
	}

	private int _0024gcc(int _1, int _1, int _1, List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024BLb._0024Hye(_1);
		RelicBattleLevelInfo relicBattleLevelInfo = _0024BLb._0024Jye(_1, _1);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(_1);
		if (relicBattleEntryInfo == null || relicBattleEntryInfo.Config == null || relicBattleLevelInfo == null || configDataRelicBattleLevelInfo == null)
		{
			return num;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null || configDataRelicBattleLevelInfo.RelicPos < 0 || configDataRelicBattleLevelInfo.RelicPos >= configDataBattleSceneInfo.AttackTeamFormationGrids.Count)
		{
			return num;
		}
		ConfActorPose confActorPose = configDataBattleSceneInfo.AttackTeamFormationGrids.get_Item(configDataRelicBattleLevelInfo.RelicPos);
		foreach (PlayerTeamBattleFormationInfo.Item item in _1)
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

	public bool _0024bXD(int _1, int _1, out int _1)
	{
		if (!_0024bcc(_1, out _1))
		{
			return false;
		}
		RelicBattleLevelInfo relicBattleLevelInfo = _0024BLb._0024Jye(_1, _1, _1: false);
		if (relicBattleLevelInfo == null || relicBattleLevelInfo.BattleRecordInfo == null)
		{
			_1 = 15304;
			return false;
		}
		return true;
	}

	protected void _0024Gcc(int _1, int _1)
	{
		_0024BLb._0024lye(_1, _1);
	}

	public void _0024BXD(List<RelicBattleEntryRankInfo> _1)
	{
		if (_1 != null && _1.Count != 0)
		{
			_0024BLb._0024oye(_1);
		}
	}

	public int _0024mee(int _1, int _1, int _1)
	{
		int num = 0;
		if (_1 < 1 || _1 > 3)
		{
			return num;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Acc();
		if (relicBattleEntryInfo == null || relicBattleEntryInfo.Config == null)
		{
			return num;
		}
		List<int> list = new List<int>();
		if (_1 == 0)
		{
			list.AddRange(relicBattleEntryInfo.Config.Difficuties);
		}
		else
		{
			list.Add(_1);
		}
		if (_1 == 1)
		{
			foreach (int item in list)
			{
				int num2 = relicBattleEntryInfo._0024FKb(item);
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
				if (_1 == 0)
				{
					switch (_1)
					{
					case 2:
					{
						int num4 = relicBattleEntryInfo._0024gKb(item2);
						if (num4 > num)
						{
							num = num4;
						}
						break;
					}
					case 3:
					{
						int num3 = relicBattleEntryInfo._0024GKb(item2);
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
					if (_1 != num5)
					{
						continue;
					}
					RelicBattleLevelInfo relicBattleLevelInfo = _0024BLb._0024Jye(relicBattleEntryInfo.Id, item3.ID, _1: false);
					if (relicBattleLevelInfo == null)
					{
						continue;
					}
					switch (_1)
					{
					case 2:
						if (relicBattleLevelInfo._0024hKb() > num)
						{
							num = relicBattleLevelInfo._0024hKb();
						}
						break;
					case 3:
						if (relicBattleLevelInfo._0024HKb() > num)
						{
							num = relicBattleLevelInfo._0024HKb();
						}
						break;
					}
				}
			}
		}
		return num;
	}

	public void _0024Mee(int _1)
	{
		_0024BLb._0024iye(_1);
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_RelicBattle;
	}

	private bool _0024nee(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nee
		return this._0024nee(_1, out _1);
	}

	private IEnumerable<int> _0024Nee(BattleType _1)
	{
		if (_1 != BattleType.BattleType_RelicBattle)
		{
			yield break;
		}
		int num = _0024dcc();
		int num2 = _0024Dcc();
		RelicBattleEntryInfo relicBattleEntryInfo = _0024BLb._0024Hye(num);
		RelicBattleLevelInfo relicBattleLevelInfo = _0024BLb._0024Jye(num, num2);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(num2);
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
					RelicBattleLevelInfo relicBattleLevelInfo2 = _0024BLb._0024Jye(num, item.ID, _1: false);
					if (relicBattleLevelInfo2 == null || relicBattleLevelInfo2.BattleRecordInfo == null)
					{
						continue;
					}
					foreach (CharSimpleInfo charInfo in relicBattleLevelInfo2.BattleRecordInfo.CharInfos)
					{
						_0024hcc(relicBattleEntryInfo.Config, hashSet, charInfo.CharId);
					}
				}
				else if (item.LevelType == RelicBattleLevelType.RelicBattleLevelType_FreeBattle)
				{
					RelicBattleLevelInfo relicBattleLevelInfo3 = _0024BLb._0024Jye(num, item.ID, _1: false);
					if (relicBattleLevelInfo3 != null && relicBattleLevelInfo3.BattleRecordInfo != null && relicBattleLevelInfo3.BattleRecordInfo.RelicCharId > 0)
					{
						_0024hcc(relicBattleEntryInfo.Config, hashSet, relicBattleLevelInfo3.BattleRecordInfo.RelicCharId);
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
					RelicBattleLevelInfo relicBattleLevelInfo4 = _0024BLb._0024Jye(num, item3.ID, _1: false);
					if (relicBattleLevelInfo4 != null && relicBattleLevelInfo4.BattleRecordInfo != null && relicBattleLevelInfo4.BattleRecordInfo.RelicCharId > 0)
					{
						_0024hcc(relicBattleEntryInfo.Config, hashSet2, relicBattleLevelInfo4.BattleRecordInfo.RelicCharId);
					}
				}
			}
			foreach (int item4 in hashSet2)
			{
				yield return item4;
			}
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Nee
		return this._0024Nee(_1);
	}

	private void _0024hcc(ConfigDataRelicBattleEntryInfo _1, HashSet<int> _1, int _1)
	{
		if (_1 <= 0 || _1 == null || _1 == null)
		{
			return;
		}
		_1.Add(_1);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		if (configDataCharacterInfo.IsYongCharacter())
		{
			_1.Add(configDataCharacterInfo.RelationalBasicCharacterId);
		}
		if (configDataCharacterBaseInfo == null)
		{
			return;
		}
		ConfigDataCharacterRelationshipInfo configDataCharacterRelationshipInfo = ConfigDataLoader.Instance.GetConfigDataCharacterRelationshipInfo(_1);
		if (configDataCharacterRelationshipInfo == null)
		{
			return;
		}
		foreach (int charId in configDataCharacterRelationshipInfo.CharIds)
		{
			if (_1.AllYongCharIds.Contains(charId))
			{
				_1.Add(charId);
			}
		}
	}

	private BattleBase _0024oee(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4Relic(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oee
		return this._0024oee(_1, _1);
	}

	private void _0024Oee(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Oee
		this._0024Oee(_1);
	}

	private void _0024pee(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pee
		this._0024pee(_1, out _1);
	}

	private BattleCamp _0024Pee(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Pee
		return this._0024Pee(_1);
	}

	private bool _0024qee(BattleType _1)
	{
		if (_1 == BattleType.BattleType_RelicBattle)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qee
		return this._0024qee(_1);
	}

	private bool _0024Qee(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		if (_1 == BattleType.BattleType_RelicBattle)
		{
			_1 = 0;
			int num = _0024dcc();
			int num2 = _0024Dcc();
			int num3 = _0024Ccc();
			if (_0024gcc(num, num2, num3, _1) <= 0)
			{
				_1 = 15306;
				return false;
			}
			return true;
		}
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qee
		return this._0024Qee(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024ree(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ree
		this._0024ree(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Ree(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ree
		this._0024Ree(_1, ref _1, ref _1, _1);
	}

	private void _0024see(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		_ = 64;
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $see
		this._0024see(_1, _1, ref _1, ref _1);
	}

	private void _0024See(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $See
		this._0024See(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024tee(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tee
		return this._0024tee(_1);
	}

	protected void _0024Hcc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_RelicBattle)
		{
			_0024Icc(_1);
		}
	}

	protected void _0024icc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_RelicBattle)
		{
			_0024jcc(_1);
		}
	}

	private void _0024Icc(ILBOperationalActivityBase _1)
	{
		ConfigDataRelicBattleEntryInfo entryConfigByActivityId = ConfigDataRelicBattleEntryInfo.GetEntryConfigByActivityId(_1._0024dCe());
		if (entryConfigByActivityId == null)
		{
			return;
		}
		foreach (int missionId in entryConfigByActivityId.MissionIds)
		{
			if (!m_compMissionBase._0024cSD(missionId, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024MPB("StartActivityTasks mission:{0} Accept failed, err:{1}", missionId, _3);
			}
		}
		_0024lPB("StartActivityTasks");
	}

	private void _0024jcc(ILBOperationalActivityBase _1)
	{
		m_compMissionBase._0024Kbe(MissionType.MissionType_RelicBattle);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent _1)
	{
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024cLb;
	}
}

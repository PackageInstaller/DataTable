using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRelicBattleBase : GamePlayerCompBase, IGamePlayerCompRelicBattleBase, IGamePlayerComp, IGamePlayerRelicBattleBase, ICustomizedProviderForBattle, IGameEventPipeListener
{
	private IRelicBattleDataContainerBase _0024cob;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IOperateLog m_operateLog;

	private static readonly List<GameEventIdDefine> _0024Cob = new List<GameEventIdDefine> { GameEventIdDefine.CharacterInnerPointChange };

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
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024fQB()._0024ypD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compPipeBase._0024PsD(this);
		_0024cob = _0024fQB()._0024qQd();
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024iEc(iLBOperationalActivityBase);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024IEc(iLBOperationalActivityBase);
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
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

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024iEc(iLBOperationalActivityBase);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024IEc(iLBOperationalActivityBase);
			}
		};
	}

	public RelicBattleEntryInfo _0024XCe(int _1)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024cob._0024qEE(_1);
		if (relicBattleEntryInfo == null)
		{
			if (!_0024AEc(_1, out var _))
			{
				return relicBattleEntryInfo;
			}
			relicBattleEntryInfo = _0024cob._0024qEE(_1);
		}
		return relicBattleEntryInfo;
	}

	public ConfigDataRelicBattleEntryInfo _0024yCe()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_RelicBattle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			return null;
		}
		return ConfigDataRelicBattleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024pIe());
	}

	protected RelicBattleEntryInfo _0024aEc()
	{
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = _0024yCe();
		if (configDataRelicBattleEntryInfo == null)
		{
			return null;
		}
		if (!_0024AEc(configDataRelicBattleEntryInfo.ID, out var _))
		{
			return null;
		}
		return _0024cob._0024qEE(configDataRelicBattleEntryInfo.ID);
	}

	protected bool _0024AEc(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = _0024yCe();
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
		if (_0024cob._0024qEE(_1) == null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_RelicBattle);
			_0024bEc(configDataRelicBattleEntryInfo, iLBOperationalActivityBase._0024RIe(), iLBOperationalActivityBase._0024sIe());
		}
		return true;
	}

	private void _0024bEc(ConfigDataRelicBattleEntryInfo _1, DateTime _1, DateTime _1)
	{
		int iD = _1.ID;
		if (_0024cob._0024qEE(iD) == null)
		{
			_0024cob._0024rEE(iD, _1, _1);
		}
	}

	public bool _0024YCe(int _1, int _1, out int _1)
	{
		if (!_0024AEc(_1, out _1))
		{
			return false;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024cob._0024qEE(_1);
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
		RelicBattleLevelInfo relicBattleLevelInfo = _0024cob._0024sEE(_1, _1);
		if (relicBattleLevelInfo.BattleRecordInfo != null)
		{
			_1 = 15305;
			return false;
		}
		if (!relicBattleLevelInfo.FirstPass && !m_compBasicCtxBase._0024ZiD(configDataRelicBattleLevelInfo.FirstPassEnergy))
		{
			_1 = 2005;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024BEc(int _1, int _1)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024cob._0024qEE(_1);
		if (relicBattleEntryInfo != null && relicBattleEntryInfo.Config != null)
		{
			ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(_1);
			if (configDataRelicBattleLevelInfo != null)
			{
				int battleSceneId = configDataRelicBattleLevelInfo.BattleSceneId;
				int relicIdOfDifficulty = relicBattleEntryInfo.Config.GetRelicIdOfDifficulty(configDataRelicBattleLevelInfo.Difficulty);
				m_compBattleBase._0024JJd(BattleType.BattleType_RelicBattle, _1, _1, battleSceneId, relicIdOfDifficulty);
				m_operateLog.OutputFightOperateLog(battleSceneId, BattleType.BattleType_RelicBattle, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			}
		}
	}

	protected int _0024cEc()
	{
		return m_compBattleBase._0024IJd(2);
	}

	protected int _0024CEc()
	{
		return m_compBattleBase._0024IJd(0);
	}

	protected int _0024dEc()
	{
		return m_compBattleBase._0024IJd(1);
	}

	protected int _0024DEc()
	{
		return m_compBattleBase._0024IJd(3);
	}

	protected RelicBattleLevelRecordInfo _0024eEc(int _1, int _1, int _1, List<int> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024cob._0024qEE(_1);
		if (relicBattleEntryInfo == null || relicBattleEntryInfo.Config == null)
		{
			return null;
		}
		RelicBattleLevelInfo relicBattleLevelInfo = _0024cob._0024sEE(_1, _1);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(_1);
		if (relicBattleLevelInfo == null || configDataRelicBattleLevelInfo == null)
		{
			return null;
		}
		if (!relicBattleLevelInfo.FirstPass)
		{
			if (configDataRelicBattleLevelInfo.FirstPassEnergy > 0)
			{
				m_compBasicCtxBase._0024BjD(-configDataRelicBattleLevelInfo.FirstPassEnergy, GameFunctionType.GameFunctionType_RelicBattle, _1: true, _1.ToString() ?? "");
			}
			foreach (int item in _1._0024LEb(m_compBasicCtxBase._0024ojD()))
			{
				m_compCharacterBase._0024smD(item, configDataRelicBattleLevelInfo.CharacterExp, GameFunctionType.GameFunctionType_RelicBattle);
			}
			m_compBasicCtxBase._0024bjD(configDataRelicBattleLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_RelicBattle, _1.ToString() ?? "");
			foreach (int lowDifficultyLevel in relicBattleEntryInfo.Config.GetLowDifficultyLevels(configDataRelicBattleLevelInfo))
			{
				_0024cob._0024tEE(_1, lowDifficultyLevel);
			}
		}
		RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = _0024fEc(relicBattleEntryInfo.Config, configDataRelicBattleLevelInfo, _1, _1, _1);
		_0024cob._0024SEE(_1, relicBattleLevelRecordInfo);
		if (relicBattleLevelRecordInfo != null)
		{
			_0024gQB("entryId:{0} recordInfo:{1}", _1, relicBattleLevelRecordInfo.ToString());
		}
		return relicBattleLevelRecordInfo;
	}

	protected void _0024EEc(int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		m_compBattleBase._0024Ckd(BattleType.BattleType_RelicBattle, _1, _1._0024MEb());
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.RelicBattleFinished, _1, _1));
		Dictionary<string, object> dictionary = _1._0024dEb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_RelicBattle, _1.m_controlTypes.get_Item(0), BattleResult.Win, _1, _1._0024MEb(), null, null, text);
		m_compBattleBase._0024pJd();
	}

	private RelicBattleLevelRecordInfo _0024fEc(ConfigDataRelicBattleEntryInfo _1, ConfigDataRelicBattleLevelInfo _1, List<int> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		RelicBattleLevelRecordInfo recordInfo = new RelicBattleLevelRecordInfo(_1.ID);
		recordInfo.RelicId = _1.GetRelicIdOfDifficulty(_1.Difficulty);
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtxBase._0024ojD());
		recordInfo.RelicCharId = _0024FEc(_1.ID, _1.ID, _1.m_battleSceneId, playerTeamBattleFormationInfo?.m_members);
		int num = m_compBattleBase._0024Gkd(_1.m_battleSceneId);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024EMD(_1.StaticPoolId, num);
		foreach (int item2 in _1._0024LEb(m_compBasicCtxBase._0024ojD()))
		{
			IStaticActor staticActor = staticActorPool._0024rPd(item2);
			if (staticActor != null)
			{
				CharSimpleInfo item = staticActor._0024nLD();
				recordInfo.CharInfos.Add(item);
			}
		}
		if (recordInfo.RelicCharId > 0 && _1.m_userId2BattleStatistics.TryGetValue(m_compBasicCtxBase._0024ojD(), out var value))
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

	private int _0024FEc(int _1, int _1, int _1, List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024cob._0024qEE(_1);
		RelicBattleLevelInfo relicBattleLevelInfo = _0024cob._0024sEE(_1, _1);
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

	public bool _0024zCe(int _1, int _1, out int _1)
	{
		if (!_0024AEc(_1, out _1))
		{
			return false;
		}
		RelicBattleLevelInfo relicBattleLevelInfo = _0024cob._0024sEE(_1, _1, _1: false);
		if (relicBattleLevelInfo == null || relicBattleLevelInfo.BattleRecordInfo == null)
		{
			_1 = 15304;
			return false;
		}
		return true;
	}

	protected void _0024gEc(int _1, int _1)
	{
		_0024cob._0024TEE(_1, _1);
	}

	public void _0024ZCe(List<RelicBattleEntryRankInfo> _1)
	{
		if (_1 != null && _1.Count != 0)
		{
			_0024cob._0024WEE(_1);
		}
	}

	public int _0024yke(int _1, int _1, int _1)
	{
		int num = 0;
		if (_1 < 1 || _1 > 3)
		{
			return num;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024aEc();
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
				int num2 = relicBattleEntryInfo._0024jKb(item);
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
						int num4 = relicBattleEntryInfo._0024JKb(item2);
						if (num4 > num)
						{
							num = num4;
						}
						break;
					}
					case 3:
					{
						int num3 = relicBattleEntryInfo._0024kKb(item2);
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
					RelicBattleLevelInfo relicBattleLevelInfo = _0024cob._0024sEE(relicBattleEntryInfo.Id, item3.ID, _1: false);
					if (relicBattleLevelInfo == null)
					{
						continue;
					}
					switch (_1)
					{
					case 2:
						if (relicBattleLevelInfo._0024KKb() > num)
						{
							num = relicBattleLevelInfo._0024KKb();
						}
						break;
					case 3:
						if (relicBattleLevelInfo._0024lKb() > num)
						{
							num = relicBattleLevelInfo._0024lKb();
						}
						break;
					}
				}
			}
		}
		return num;
	}

	public void _0024Yke(int _1)
	{
		_0024cob._0024QEE(_1);
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_RelicBattle;
	}

	private bool _0024zke(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zke
		return this._0024zke(_1, out _1);
	}

	private IEnumerable<int> _0024Zke(BattleType _1)
	{
		if (_1 != BattleType.BattleType_RelicBattle)
		{
			yield break;
		}
		int num = _0024CEc();
		int num2 = _0024dEc();
		RelicBattleEntryInfo relicBattleEntryInfo = _0024cob._0024qEE(num);
		RelicBattleLevelInfo relicBattleLevelInfo = _0024cob._0024sEE(num, num2);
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
					RelicBattleLevelInfo relicBattleLevelInfo2 = _0024cob._0024sEE(num, item.ID, _1: false);
					if (relicBattleLevelInfo2 == null || relicBattleLevelInfo2.BattleRecordInfo == null)
					{
						continue;
					}
					foreach (CharSimpleInfo charInfo in relicBattleLevelInfo2.BattleRecordInfo.CharInfos)
					{
						_0024GEc(relicBattleEntryInfo.Config, hashSet, charInfo.CharId);
					}
				}
				else if (item.LevelType == RelicBattleLevelType.RelicBattleLevelType_FreeBattle)
				{
					RelicBattleLevelInfo relicBattleLevelInfo3 = _0024cob._0024sEE(num, item.ID, _1: false);
					if (relicBattleLevelInfo3 != null && relicBattleLevelInfo3.BattleRecordInfo != null && relicBattleLevelInfo3.BattleRecordInfo.RelicCharId > 0)
					{
						_0024GEc(relicBattleEntryInfo.Config, hashSet, relicBattleLevelInfo3.BattleRecordInfo.RelicCharId);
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
					RelicBattleLevelInfo relicBattleLevelInfo4 = _0024cob._0024sEE(num, item3.ID, _1: false);
					if (relicBattleLevelInfo4 != null && relicBattleLevelInfo4.BattleRecordInfo != null && relicBattleLevelInfo4.BattleRecordInfo.RelicCharId > 0)
					{
						_0024GEc(relicBattleEntryInfo.Config, hashSet2, relicBattleLevelInfo4.BattleRecordInfo.RelicCharId);
					}
				}
			}
			foreach (int item4 in hashSet2)
			{
				yield return item4;
			}
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zke
		return this._0024Zke(_1);
	}

	private void _0024GEc(ConfigDataRelicBattleEntryInfo _1, HashSet<int> _1, int _1)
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

	private BattleBase _0024aKe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4Relic(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aKe
		return this._0024aKe(_1, _1);
	}

	private void _0024AKe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AKe
		this._0024AKe(_1);
	}

	private void _0024bKe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bKe
		this._0024bKe(_1, out _1);
	}

	private BattleCamp _0024BKe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BKe
		return this._0024BKe(_1);
	}

	private bool _0024cKe(BattleType _1)
	{
		if (_1 == BattleType.BattleType_RelicBattle)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cKe
		return this._0024cKe(_1);
	}

	private bool _0024CKe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		if (_1 == BattleType.BattleType_RelicBattle)
		{
			_1 = 0;
			int num = _0024CEc();
			int num2 = _0024dEc();
			int num3 = _0024cEc();
			if (_0024FEc(num, num2, num3, _1) <= 0)
			{
				_1 = 15306;
				return false;
			}
			return true;
		}
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CKe
		return this._0024CKe(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024dKe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dKe
		this._0024dKe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024DKe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DKe
		this._0024DKe(_1, ref _1, ref _1, _1);
	}

	private void _0024eKe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		_ = 64;
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eKe
		this._0024eKe(_1, _1, ref _1, ref _1);
	}

	private void _0024EKe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EKe
		this._0024EKe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024fKe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fKe
		return this._0024fKe(_1);
	}

	protected void _0024hEc(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_RelicBattle)
		{
			_0024iEc(_1);
		}
	}

	protected void _0024HEc(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_RelicBattle)
		{
			_0024IEc(_1);
		}
	}

	private void _0024iEc(ILBOperationalActivityBase _1)
	{
		ConfigDataRelicBattleEntryInfo entryConfigByActivityId = ConfigDataRelicBattleEntryInfo.GetEntryConfigByActivityId(_1._0024pIe());
		if (entryConfigByActivityId == null)
		{
			return;
		}
		foreach (int missionId in entryConfigByActivityId.MissionIds)
		{
			if (!m_compMissionBase._0024TXD(missionId, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024HQB("StartActivityTasks mission:{0} Accept failed, err:{1}", missionId, _3);
			}
		}
		_0024gQB("StartActivityTasks");
	}

	private void _0024IEc(ILBOperationalActivityBase _1)
	{
		m_compMissionBase._0024Whe(MissionType.MissionType_RelicBattle);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent _1)
	{
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Cob;
	}
}

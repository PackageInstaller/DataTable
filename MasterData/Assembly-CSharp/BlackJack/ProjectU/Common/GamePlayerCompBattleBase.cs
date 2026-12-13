using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class GamePlayerCompBattleBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompBattleBase, IGamePlayerComp, IGamePlayerBattleBase
{
	private Dictionary<BattleType, ICustomizedProviderForBattle> _0024TYA = new Dictionary<BattleType, ICustomizedProviderForBattle>(EqualityComparer.s_battleTypeComparer);

	private Dictionary<BattleType, ISouShenProviderForBattle> _0024uYA = new Dictionary<BattleType, ISouShenProviderForBattle>(EqualityComparer.s_battleTypeComparer);

	private Dictionary<BattleType, ICustomizedFaBaoProviderForBattle> _0024UYA = new Dictionary<BattleType, ICustomizedFaBaoProviderForBattle>(EqualityComparer.s_battleTypeComparer);

	private bool _0024vYA = true;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtx;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IBattleDataContainerBase m_battleInfoDcBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompChatBase m_compChatBase;

	protected IGamePlayerCompFaBaoBase m_compFaBaoBase;

	private IGamePlayerCompSelfBuildSectBase _0024VYA;

	private IGamePlayerCompSouShenBase _0024wYA;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	private IGamePlayerCompFuncOpenBase _0024WYA;

	protected IGamePlayerCompPeakArenaBase m_compPeakArenaBase;

	private List<string> _0024xYA = new List<string>();

	public sealed override string GetName()
	{
		return "Battle";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_battleInfoDcBase = _0024fQB()._0024xPd();
		m_compBasicCtx = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compChatBase = _0024fQB()._0024ypD<IGamePlayerCompChatBase>("Chat");
		m_compFaBaoBase = _0024fQB()._0024ypD<IGamePlayerCompFaBaoBase>("FaBao");
		_0024VYA = _0024fQB()._0024ypD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		_0024wYA = _0024fQB()._0024ypD<IGamePlayerCompSouShenBase>("SouShen");
		m_compActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024WYA = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		return true;
	}

	public BattleType _0024iJd()
	{
		return m_battleInfoDcBase._0024XQd().m_battleType;
	}

	public int _0024IJd(int _1)
	{
		int num = m_battleInfoDcBase._0024XQd().m_params.Length;
		if (_1 >= num || _1 < 0)
		{
			_0024HQB("GamePlayerCompBattleBase.GetProcessBattleParam index:{0} OutOfRange", _1);
			return -1;
		}
		return m_battleInfoDcBase._0024XQd().m_params[_1];
	}

	public int[] _0024jJd()
	{
		return m_battleInfoDcBase._0024XQd().m_params;
	}

	public virtual void _0024JJd(BattleType _1, params int[] _1)
	{
		m_battleInfoDcBase._0024yQd(_1, _1);
		m_battleInfoDcBase._0024erd();
	}

	public int _0024kJd()
	{
		return m_battleInfoDcBase._0024YQd();
	}

	public void _0024KJd(int _1)
	{
		m_battleInfoDcBase._0024zQd(_1);
	}

	public ControllerId _0024lJd()
	{
		return m_battleInfoDcBase._0024ZQd();
	}

	public virtual bool _0024LJd(ControllerId _1)
	{
		if (_0024lJd() == _1)
		{
			return true;
		}
		return false;
	}

	public void _0024mJd(ControllerId _1)
	{
		m_battleInfoDcBase._0024ard(_1);
	}

	public void _0024MJd(string _1, string _1, bool _1, CharInstanceInfo _1, long _1)
	{
		m_battleInfoDcBase._0024Ard(_1, _1, _1, _1, _1);
		m_battleInfoDcBase._0024erd();
	}

	public FriendAidBattleInfo _0024nJd()
	{
		return m_battleInfoDcBase._0024brd();
	}

	public void _0024NJd()
	{
		m_battleInfoDcBase._0024Brd();
	}

	public void _0024oJd()
	{
		m_battleInfoDcBase._0024crd();
	}

	public bool _0024OJd(out int _1)
	{
		_1 = 4181;
		BattleType battleType = _0024iJd();
		_0024jkd(battleType)?._0024qkd(battleType, out _1);
		return _1 == 0;
	}

	public void _0024pJd()
	{
		m_battleInfoDcBase._0024Erd();
	}

	public void _0024PJd()
	{
		BattleType battleType = _0024iJd();
		_0024jkd(battleType)?._0024Rkd(battleType);
		_0024pJd();
		_0024Bkd(_1: true);
	}

	public List<int> _0024qJd()
	{
		return m_battleInfoDcBase._0024frd();
	}

	public List<int> _0024QJd()
	{
		return m_battleInfoDcBase._0024hrd();
	}

	public BattleFormationArchiveInfo _0024rJd(BattleFormationArchiveType _1)
	{
		return m_battleInfoDcBase._0024jrd(_1);
	}

	public void _0024RJd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		m_battleInfoDcBase._0024Jrd(_1, _1, _1, _1, _1);
	}

	public int _0024sJd()
	{
		int result = 0;
		FriendAidBattleInfo friendAidBattleInfo = m_battleInfoDcBase._0024brd();
		if (friendAidBattleInfo != null && friendAidBattleInfo.m_isConfirm)
		{
			result = friendAidBattleInfo.m_charInfo.m_charId;
		}
		return result;
	}

	public bool _0024SJd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1, out int _1)
	{
		List<int> list = _1.Where((int num) => num > 0).ToList();
		if (list.Distinct().Count() != Enumerable.Count(list))
		{
			_1 = 1088;
			return false;
		}
		if (_1 != 0)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
			if (configDataBattleAssistInfo == null)
			{
				_1 = 3101;
				return false;
			}
			if (configDataBattleAssistInfo.AssistType != BattleAssistType.BattleAssistType_PlayerAssist)
			{
				_1 = 1052;
				return false;
			}
		}
		if (!_1.Equal(list, _1: false))
		{
			_1 = 1043;
			return false;
		}
		if (_1 != null && _1.Count() > ConfigDataCharacterReInforceInfo.S_FORMATION_NUM_MAX)
		{
			_1 = 1123;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024tJd(BattleRecord _1, out int _1, out BattleResultStatInfo _1)
	{
		_1 = null;
		_1 = 0;
		if (_1.m_version != ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value)
		{
			_0024gQB("---------------- BattleReplay begin battleSceneId:{0} userId:{1} battle record version not match", _1.m_battleSceneId, m_compBasicCtx._0024ojD());
			_1 = 1038;
			return false;
		}
		BattleBase battleBase = null;
		IPropertiesCalculaterPool propertiesCalculaterPool = null;
		try
		{
			if (_0024vYA)
			{
				if (!_0024nqb(_1, out var _2))
				{
					_0024HQB("---------------- BattleReplay CheckCharacterFormationValid Fail battleSceneId:{0} userId:{1} errCode:{2}", _1.m_battleSceneId, m_compBasicCtx._0024ojD(), _2);
					_1 = 1043;
					return false;
				}
				if (_1.m_isGiveUp && _1.m_battleState == 4)
				{
					_1 = new BattleResultStatInfo();
					foreach (PlayerTeamBattleFormationInfo playerFormation in _1.m_playerFormationList)
					{
						List<int> list = new List<int>();
						foreach (PlayerTeamBattleFormationInfo.Item member in playerFormation.m_members)
						{
							list.Add(member.m_charIntanceInfo.m_charId);
						}
						_1.m_userId2FormationCharIds.set_Item(playerFormation.m_playerCtxKey, list);
					}
					_0024gQB("---------------- BattleReplay begin battleSceneId:{0} userId:{1} battle giveUp InFromationSetup", _1.m_battleSceneId, m_compBasicCtx._0024ojD());
				}
				else
				{
					_0024gQB("---------------- BattleReplay begin battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024ojD());
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					BattleType battleType = m_battleInfoDcBase._0024XQd().m_battleType;
					propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true);
					battleBase = _0024Lkd(battleType, propertiesCalculaterPool);
					ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.m_battleSceneId);
					battleBase._0024nwA(_1, _1: true);
					BattleBeginInfo battleBeginInfo = new BattleBeginInfo
					{
						m_randomSeed = _1.m_randomSeed
					};
					BattleInitInfo battleInitInfo = BattleInitInfoHelper._0024jYA(_1, configDataBattleSceneInfo, m_battleInfoDcBase._0024frd(), m_battleInfoDcBase._0024hrd(), battleBeginInfo);
					battleBase._0024ACd(battleInitInfo);
					_0024gQB("BattleReplay battleSceneId:{0} userId:{1} InitInfo:{2}", _1.m_battleSceneId, m_compBasicCtx._0024ojD(), _1._0024xeb());
					battleBase._0024eCd();
					LoopGuard loopGuard = new LoopGuard("GamePlayerCompBattleBase", "BattleReplay Tick battleSceneId:{0} userId:{1}", 1000, 500000, (string text2, params object[] array) =>
					{
						base._0024tjb._0024zpD().LogWarnFormatEx(text2, array);
					}, _1.m_battleSceneId, m_compBasicCtx._0024ojD());
					using (loopGuard)
					{
						while (!battleBase._0024wwA() && !loopGuard._0024sdb())
						{
							battleBase._0024FCd(0u);
							loopGuard._0024Rdb();
						}
						if (loopGuard._0024sdb())
						{
							_0024HQB("---------------- BattleReplay Dead Loop battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024ojD());
							throw new Exception($"BattleReplay Dead Loop battleSceneId:{_1.m_battleSceneId} userId:{m_compBasicCtx._0024ojD()}");
						}
					}
					if (battleBase._0024jXA() != _1.m_winTeam)
					{
						_0024HQB("---------------- BattleReplay fail battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024ojD());
					}
					stopwatch.Stop();
					_0024gQB("---------------- BattleReplay end battleSceneId:{0} userId:{1} Elapsed:{2}", _1.m_battleSceneId, m_compBasicCtx._0024ojD(), stopwatch.Elapsed);
					_1 = battleBase._0024gCd();
				}
			}
			else
			{
				_0024gQB("---------------- BattleReplay Skip battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024ojD());
				_0024Bkd(_1: true);
				_1 = new BattleResultStatInfo();
				_1.m_grade = 3;
				foreach (PlayerTeamBattleFormationInfo playerFormation2 in _1.m_playerFormationList)
				{
					List<int> list2 = new List<int>();
					foreach (PlayerTeamBattleFormationInfo.Item member2 in playerFormation2.m_members)
					{
						list2.Add(member2.m_charIntanceInfo.m_charId);
					}
					_1.m_userId2FormationCharIds.set_Item(playerFormation2.m_playerCtxKey, list2);
				}
			}
		}
		catch (Exception ex)
		{
			_0024gQB("---------------- BattleReplay Fail battleSceneId:{0} userId:{1} exception:{2}", _1.m_battleSceneId, m_compBasicCtx._0024ojD(), ex);
			if (battleBase != null)
			{
				_0024gQB("---------------- BattleReplay FailLogBegin battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024ojD());
				string text = JsonConvert.SerializeObject(_1, Formatting.Indented);
				_0024gQB("battleRecord:{0}", text);
				_0024gQB("---------------- BattleReplay battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024ojD());
				_0024gQB(battleBase._0024HCd());
				_0024gQB("---------------- BattleReplay FailLogEnd battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024ojD());
			}
			_1 = new BattleResultStatInfo();
			_1.m_grade = _1.m_star;
			_1.m_attackerKillEnemyList.AddRange(_1.m_attackerKillEnemyList);
			_1.m_completedAchievementIds.AddRange(_1.m_achievements);
			_1.m_gainedTreasureBoxIds.AddRange(_1.m_treasureBoxIds);
			foreach (PlayerTeamBattleFormationInfo playerFormation3 in _1.m_playerFormationList)
			{
				List<int> list3 = new List<int>();
				foreach (PlayerTeamBattleFormationInfo.Item member3 in playerFormation3.m_members)
				{
					list3.Add(member3.m_charIntanceInfo.m_charId);
				}
				_1.m_userId2FormationCharIds.set_Item(playerFormation3.m_playerCtxKey, list3);
			}
			_1 = 1037;
			return false;
		}
		finally
		{
			if (propertiesCalculaterPool != null)
			{
				propertiesCalculaterPool._0024qpC();
				PropertiesCalculaterPoolManager.Instance._0024sw(propertiesCalculaterPool);
			}
		}
		return true;
	}

	public bool _0024nqb(BattleRecord _1, out int _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_battleCamp == BattleCamp.Attack);
		return _0024pqb(_1.m_battleSceneId, playerTeamBattleFormationInfo.m_members, playerTeamBattleFormationInfo.m_fabaoItems, playerTeamBattleFormationInfo.m_huanShouItem, playerTeamBattleFormationInfo.m_reforceItems, out _1);
	}

	protected BattleTeamType _0024Nqb(BattleType _1)
	{
		return BattleTeamType.TeamA;
	}

	protected CharInstanceInfo _0024oqb()
	{
		FriendAidBattleInfo friendAidBattleInfo = _0024nJd();
		if (friendAidBattleInfo != null && friendAidBattleInfo.m_isConfirm)
		{
			return friendAidBattleInfo.m_charInfo;
		}
		return null;
	}

	protected List<CharInstanceInfo> _0024Oqb()
	{
		List<CharInstanceInfo> cinfos = new List<CharInstanceInfo>();
		_0024Mkd(_1: true).ForEach((BotGameAidBattleInfo botGameAidBattleInfo) =>
		{
			cinfos.Add(botGameAidBattleInfo.CharInfo);
		});
		return cinfos;
	}

	public bool _0024pqb(int _1, List<PlayerTeamBattleFormationInfo.Item> _1, List<PlayerTeamBattleFormationInfo.FaBaoItem> _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		}
		List<int> list = new List<int>();
		foreach (PlayerTeamBattleFormationInfo.Item item3 in _1)
		{
			int charId = item3.m_charIntanceInfo.m_charId;
			list.Add(CharacterHelper.GetRelationalBasicCharacterId(charId));
		}
		if (list.Distinct().Count() != _1.Count)
		{
			_1 = 1088;
			return false;
		}
		BattleType battleType = _0024iJd();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = null;
		configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			_1 = -101;
			return false;
		}
		BattleTeamType battleTeamType = _0024Nqb(battleType);
		Dictionary<int, Grid2D> dictionary = configDataBattleSceneInfo._0024JnA(battleTeamType);
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, Grid2D> pair in dictionary)
			{
				PlayerTeamBattleFormationInfo.Item item = _1.FirstOrDefault((PlayerTeamBattleFormationInfo.Item item3) => item3.m_charIntanceInfo.m_charId == pair.Key);
				if (item != null)
				{
					Grid2D? location = item.m_location;
					Grid2D value = pair.Value;
					if (location.HasValue && (!location.HasValue || !Grid2D._0024Bfb(location.GetValueOrDefault(), value)))
					{
						continue;
					}
				}
				_1 = 1048;
				return false;
			}
		}
		if (battleType == BattleType.BattleType_GDTribulation)
		{
			if (configDataBattleSceneInfo.AttackTeamFormationMin > 0 && _1.Count < configDataBattleSceneInfo.AttackTeamFormationMin)
			{
				_1 = 1028;
				return false;
			}
			if (configDataBattleSceneInfo.AttackTeamFormationMax > 0 && _1.Count > configDataBattleSceneInfo.AttackTeamFormationMax)
			{
				_1 = 1028;
				return false;
			}
		}
		IEnumerable<int> enumerable = _0024VJd(battleType);
		if (enumerable != null)
		{
			foreach (int item4 in enumerable)
			{
				if (list.Contains(item4))
				{
					_1 = 1048;
					return false;
				}
			}
		}
		bool flag = false;
		List<CharInstanceInfo> list2 = new List<CharInstanceInfo>();
		ICustomizedProviderForBattle customizedProviderForBattle = _0024jkd(battleType);
		if (customizedProviderForBattle != null)
		{
			if (customizedProviderForBattle._0024tkd(battleType) && !customizedProviderForBattle._0024Tkd(battleType, _1, out _1))
			{
				return false;
			}
			if (customizedProviderForBattle._0024qkd(battleType, out var _))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			if (_0024oqb() != null)
			{
				_1 = 4181;
				return false;
			}
			List<CharInstanceInfo> list3 = _0024Oqb();
			if (list3 != null && list3.Count > 0)
			{
				_1 = 4181;
				return false;
			}
		}
		else
		{
			CharInstanceInfo charInstanceInfo = _0024oqb();
			List<CharInstanceInfo> list4 = _0024Oqb();
			if (charInstanceInfo != null && list4 != null && list4.Count > 0)
			{
				_1 = 4183;
				return false;
			}
			if (charInstanceInfo != null)
			{
				list2.Add(charInstanceInfo);
			}
			if (list4 != null && list4.Count > 0)
			{
				list2.AddRange(list4);
			}
		}
		if (list2.Count == 0)
		{
			flag = false;
		}
		bool flag2 = m_compFaBaoBase._0024ESD(_1);
		bool flag3 = false;
		ICustomizedFaBaoProviderForBattle customizedFaBaoProviderForBattle = _0024lkd(battleType);
		if (customizedFaBaoProviderForBattle != null && customizedFaBaoProviderForBattle._0024AKd(battleType))
		{
			flag3 = true;
		}
		if (flag2 & flag3)
		{
			_1 = 1111;
			return false;
		}
		if (!(flag2 | flag3) && _1.Count > 0)
		{
			_1 = 1091;
			return false;
		}
		if (_1.Count == 0)
		{
			flag2 = false;
			flag3 = false;
		}
		if (_1.Count > 0 && !_0024pkd(battleType))
		{
			_1 = 1119;
			return false;
		}
		int num = _0024hkd(configDataBattleSceneInfo);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024EMD(configDataBattleSceneInfo.AttackStaticActorPoolId, num);
		if (staticActorPool == null)
		{
			_1 = 1105;
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo.Item member in _1)
		{
			CharInstanceInfo charInstanceInfo2 = null;
			bool flag4 = false;
			CharInstanceInfo charInstanceInfo3 = list2.Find((CharInstanceInfo charInstanceInfo4) => charInstanceInfo4.m_charId == member.m_charIntanceInfo.m_charId);
			if (charInstanceInfo3 != null)
			{
				charInstanceInfo2 = charInstanceInfo3;
				flag4 = true;
			}
			else
			{
				IStaticActor staticActor = staticActorPool._0024rPd(member.m_charIntanceInfo.m_charId);
				if (staticActor == null)
				{
					_1 = 3200;
					return false;
				}
				charInstanceInfo2 = staticActor._0024MLD();
			}
			if (flag4)
			{
				if (!charInstanceInfo2._0024MFb(member.m_charIntanceInfo) || !member.m_charIntanceInfo._0024QFb())
				{
					_0024hQB("friendAid charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtx._0024ojD(), charInstanceInfo2.m_charId);
					_1 = 1048;
					return false;
				}
			}
			else if (!charInstanceInfo2.Equals(member.m_charIntanceInfo))
			{
				_0024hQB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtx._0024ojD(), charInstanceInfo2.m_charId);
				_1 = 1048;
				return false;
			}
			if (_1.Count > 0 && _1.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == member.m_charIntanceInfo.m_charId) != null)
			{
				_1 = 1120;
				return false;
			}
		}
		if (_1.Count > 0)
		{
			if (_1.Count > ConfigDataCharacterReInforceInfo.S_FORMATION_NUM_MAX)
			{
				_1 = 1123;
				return false;
			}
			HashSet<CareerType> hashSet = new HashSet<CareerType>();
			foreach (PlayerTeamBattleFormationInfo.ReInforceItem item5 in _1)
			{
				IStaticActor staticActor2 = m_compCharacterBase._0024qmD(item5.m_charId);
				if (staticActor2 == null || !staticActor2._0024ChC())
				{
					_1 = 1121;
					return false;
				}
				if (!staticActor2._0024EhC().Values.Contains(item5.m_skillId))
				{
					_1 = 1122;
					return false;
				}
				CareerType item2 = staticActor2._0024eFC();
				if (hashSet.Contains(item2))
				{
					_1 = 1124;
					return false;
				}
				hashSet.Add(item2);
			}
		}
		if (flag2 && !_0024Pqb(_1, _1, out _1))
		{
			return false;
		}
		if (flag3 && !_0024qqb(battleType, _1, out _1))
		{
			return false;
		}
		if (!_0024Qqb(_1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024Pqb(int _1, List<PlayerTeamBattleFormationInfo.FaBaoItem> _1, out int _1)
	{
		if (_1.Count == 0)
		{
			_1 = 0;
			return true;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1) == null)
		{
			_1 = -101;
			return false;
		}
		if (!m_compFaBaoBase._0024ESD(_1))
		{
			_1 = 1091;
			return false;
		}
		List<int> allFabaoIds = new List<int>();
		_1.ForEach((PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem) =>
		{
			allFabaoIds.Add(faBaoItem.m_faBaoInstanceInfo.FaBaoId);
		});
		if (allFabaoIds.Distinct().Count() != _1.Count)
		{
			_1 = 1094;
			return false;
		}
		List<int> list = new List<int>();
		foreach (PlayerTeamBattleFormationInfo.FaBaoItem item in _1)
		{
			FaBaoInstanceInfo faBaoInstanceInfo = item.m_faBaoInstanceInfo;
			IFaBaoActor faBaoActor = m_compFaBaoBase._0024WsD(faBaoInstanceInfo.FaBaoId);
			if (faBaoActor == null || !faBaoActor._0024SNC())
			{
				_1 = 13003;
				return false;
			}
			if (!m_compFaBaoBase._0024DSD(item.m_slotId))
			{
				_1 = 1093;
				return false;
			}
			list.Add(item.m_slotId);
			if (!faBaoActor._0024Zpd().Equals(faBaoInstanceInfo))
			{
				_1 = 1095;
				return false;
			}
		}
		if (list.Distinct().Count() != list.Count)
		{
			_1 = 1099;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024qqb(BattleType _1, List<PlayerTeamBattleFormationInfo.FaBaoItem> _1, out int _1)
	{
		_1 = 0;
		if (_1.Count == 0)
		{
			return true;
		}
		List<int> allFabaoIds = new List<int>();
		_1.ForEach((PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem) =>
		{
			allFabaoIds.Add(faBaoItem.m_faBaoInstanceInfo.FaBaoId);
		});
		if (allFabaoIds.Distinct().Count() != _1.Count)
		{
			_1 = 1094;
			return false;
		}
		return true;
	}

	private bool _0024Qqb(int _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1)
	{
		if (_1 == null || _1.m_huanShouInstanceInfo == null)
		{
			_1 = 0;
			return true;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1) == null)
		{
			_1 = -101;
			return false;
		}
		if (!_0024VYA._0024fde(_1))
		{
			_1 = 13651;
			return false;
		}
		SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = _0024VYA._0024fLe(_1.m_prefabIndex);
		if (sBSectHuanShouPrefabInstance == null)
		{
			_1 = 13662;
			return false;
		}
		if (!_1.m_huanShouInstanceInfo.Equals(sBSectHuanShouPrefabInstance._0024Whc()))
		{
			_1 = 13662;
			return false;
		}
		_1 = 0;
		return true;
	}

	public ulong _0024TJd()
	{
		return m_battleInfoDcBase._0024krd();
	}

	public void _0024uJd(ulong _1)
	{
		m_battleInfoDcBase._0024Krd(_1);
	}

	public bool _0024UJd()
	{
		return _0024TJd() != 0;
	}

	public void _0024rqb(BattleType _1, bool _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		bool flag = _1._0024bEb(m_compBasicCtx._0024ojD());
		foreach (PlayerTeamBattleFormationInfo playerFormation in _1.m_playerFormationList)
		{
			if (playerFormation.IsRealPlayer && playerFormation.m_playerCtxKey != m_compBasicCtx._0024ojD() && ulong.TryParse(playerFormation.m_playerCtxKey, out var _))
			{
				m_compChatBase._0024doD(playerFormation.m_playerCtxKey);
			}
		}
		if (flag)
		{
			_0024Ckd(_1, _1, _1);
		}
		if (_1._0024geb())
		{
			int num = _0024IJd(0);
			if (_1._0024Geb())
			{
				if (!num._0024keb())
				{
					m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaPlusCompleteBattle, flag ? 1 : 0));
				}
			}
			else if (_1._0024heb())
			{
				if (!num._0024keb())
				{
					m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaOldWorldCompleteBattle, flag ? 1 : 0));
				}
			}
			else if (!num._0024keb())
			{
				m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaCompleteBattle));
			}
		}
		else if (_1._0024Heb())
		{
			_0024IJd(0);
			int num2 = 2;
			if (flag)
			{
				num2 = 1;
			}
			else if (_1._0024BEb())
			{
				num2 = 3;
			}
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.SouShenPVPFastCompleteBattle, num2));
		}
		else if (_1)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.BattleWithTeam));
		}
		_0024pJd();
	}

	public virtual void _0024vJd(bool _1)
	{
		BattleType battleType = _0024iJd();
		int num = _0024IJd(0);
		GameFunctionType gameFunctionType = TeamHelper._0024Smb(battleType);
		int num2 = 0;
		ICustomizedProviderForBattle customizedProviderForBattle = _0024jkd(battleType);
		if (customizedProviderForBattle != null)
		{
			int _2 = 0;
			customizedProviderForBattle._0024skd(battleType, out _2);
			num2 = _2;
		}
		if (!_1 && num2 > 0)
		{
			m_compBasicCtx._0024BjD(-num2, gameFunctionType, _1: true, num.ToString());
		}
		if (battleType._0024geb())
		{
			int num3 = num;
			if (battleType._0024Geb())
			{
				if (!num3._0024keb())
				{
					m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaPlusCompleteBattle, 2));
				}
			}
			else if (battleType._0024heb())
			{
				if (!num3._0024keb())
				{
					m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaOldWorldCompleteBattle, 2));
				}
			}
			else if (!num3._0024keb())
			{
				m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaCompleteBattle));
			}
		}
		else if (battleType._0024Heb())
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.SouShenPVPFastCompleteBattle, 2));
		}
		_0024pJd();
	}

	public IEnumerable<int> _0024VJd(BattleType _1)
	{
		ICustomizedProviderForBattle customizedProviderForBattle = _0024jkd(_1);
		if (customizedProviderForBattle != null)
		{
			return customizedProviderForBattle._0024Qkd(_1);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public bool _0024wJd(int _1)
	{
		return m_battleInfoDcBase._0024grd(_1);
	}

	public void _0024WJd(int _1)
	{
		if (!_0024wJd(_1))
		{
			m_battleInfoDcBase._0024Frd(_1);
			_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.CompleteBattleAchievement, _1));
		}
	}

	public void _0024xJd(int _1)
	{
		m_battleInfoDcBase._0024Grd(_1);
	}

	public void _0024XJd(int _1, bool _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			_0024xJd(battleAchievementId);
		}
		if (!_1)
		{
			return;
		}
		foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
		{
			_0024ZJd(battleTreasureBoxId);
		}
	}

	public List<int> _0024yJd(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			if (_0024wJd(battleAchievementId))
			{
				list.Add(battleAchievementId);
			}
		}
		return list;
	}

	public bool _0024YJd(int _1)
	{
		return m_battleInfoDcBase._0024ird(_1);
	}

	public void _0024zJd(int _1)
	{
		if (!_0024YJd(_1))
		{
			m_battleInfoDcBase._0024Hrd(_1);
		}
	}

	public void _0024ZJd(int _1)
	{
		m_battleInfoDcBase._0024Ird(_1);
	}

	public bool _0024Akd()
	{
		return _0024vYA;
	}

	public List<int> _0024bkd(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
		{
			if (_0024YJd(battleTreasureBoxId))
			{
				list.Add(battleTreasureBoxId);
			}
		}
		return list;
	}

	public void _0024Bkd(bool _1)
	{
		_0024vYA = _1;
	}

	public bool _0024ckd()
	{
		BattleProcessInfo battleProcessInfo = m_battleInfoDcBase._0024XQd();
		if (battleProcessInfo != null && battleProcessInfo.m_battleType != BattleType.BattleType_None)
		{
			return true;
		}
		return false;
	}

	public void _0024Ckd(BattleType _1, BattleRecord _1, BattleStatisticsInfo _1, BattleResultExtraInfo _1 = null)
	{
		string userId = m_compBasicCtx._0024ojD();
		if (_1 == null)
		{
			return;
		}
		bool flag = _1._0024bEb(userId);
		if (flag)
		{
			if (_1 != null)
			{
				PlayerBattleStatistics playerBattleStatistics = _1._0024Ueb(m_compBasicCtx._0024ojD());
				if (playerBattleStatistics != null)
				{
					foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in playerBattleStatistics.ChacterBattleStatisticsInfos)
					{
						ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.CharacterBattleStatistics, 1);
						objectGameEvent._0024chb(0, chacterBattleStatisticsInfo);
						m_compEventPipeBase._0024QsD(objectGameEvent);
					}
				}
				int num = ((_1 != null) ? 4 : 3);
				ObjectGameEvent objectGameEvent2 = new ObjectGameEvent(GameEventIdDefine.BattleStatistics, num);
				objectGameEvent2._0024chb(0, _1);
				objectGameEvent2._0024chb(1, _1);
				objectGameEvent2._0024chb(2, _1);
				if (_1 != null)
				{
					objectGameEvent2._0024chb(3, _1);
				}
				m_compEventPipeBase._0024QsD(objectGameEvent2);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.BattleWinWithinTurn, _1.m_battleSceneId, _1.BattleTurnCount);
				m_compEventPipeBase._0024QsD(gameEventDefault);
			}
			_0024dkd(_1.m_battleType, _1.m_battleSceneId);
		}
		if (_1 == BattleType.BattleType_ArenaAttack)
		{
			return;
		}
		List<int> list = new List<int>();
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == userId);
		if (playerTeamBattleFormationInfo != null)
		{
			foreach (PlayerTeamBattleFormationInfo.Item member in playerTeamBattleFormationInfo.m_members)
			{
				list.Add(member.m_charIntanceInfo.m_charId);
			}
		}
		m_compEventPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.CharacterBattle, flag ? 1 : 0, 0, 0, 0, 0, 0, list));
	}

	protected virtual void _0024dkd(BattleType _1, int _1)
	{
	}

	public FriendAidRewardInfo _0024Dkd()
	{
		FriendAidBattleInfo friendAidBattleInfo = _0024nJd();
		if (friendAidBattleInfo == null || !friendAidBattleInfo.m_isConfirm || friendAidBattleInfo.m_charInfo == null)
		{
			return null;
		}
		int num = (friendAidBattleInfo.m_isFriend ? ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FriendAssistanceSelfRewardWithFriend) : ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FriendAssistanceSelfRewardWithStranger));
		int reputation = (int)m_compBasicCtx._0024nID(CurrencyType.CurrencyType_OldWorldCoin2, num);
		CharInstanceInfo charInfo = friendAidBattleInfo.m_charInfo;
		int headFrame = HeadIconTools.GetHeadFrame(friendAidBattleInfo.m_headIcon);
		int rarity = (int)CharacterHelper.GetRarity(charInfo.m_charId, charInfo.m_star);
		long  = HeadIconTools.GenerateHeadIcon(charInfo.m_charId, headFrame);
		HeadIconTools.SetCharRarity(ref , rarity);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(charInfo.m_currentSkin);
		if (configDataCharacterShowInfo != null)
		{
			HeadIconTools.SetCharSkin(ref , configDataCharacterShowInfo.SkinId);
		}
		return new FriendAidRewardInfo
		{
			Reputation = reputation,
			FriendUserId = friendAidBattleInfo.m_userId,
			FriendUserName = friendAidBattleInfo.m_userName,
			IsFriend = friendAidBattleInfo.m_isFriend,
			CharId = charInfo.m_charId,
			CharLevel = charInfo.m_level,
			HeadIcon = 
		};
	}

	public PlayerEnvironmentInfo _0024ekd(BattleType _1, params int[] _1)
	{
		PlayerEnvironmentInfo _2 = new PlayerEnvironmentInfo
		{
			UserId = m_compBasicCtx._0024ojD()
		};
		int _3 = 0;
		_0024jkd(_1)?._0024Ukd(_1, ref _2, ref _3, _1);
		_0024Rqb(_3, _2);
		_0024sqb(_3, _2);
		_2.HXSkins.AddRange(m_compCharacterBase._0024cMD());
		return _2;
	}

	public IEnumerable<int> _0024Ekd(BattleType _1, params int[] _1)
	{
		ICustomizedProviderForBattle customizedProviderForBattle = _0024jkd(_1);
		if (customizedProviderForBattle != null)
		{
			return customizedProviderForBattle._0024wkd(_1);
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	public void _0024fkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<int> _1, out List<int> _1)
	{
		_1 = new List<int>();
		_1 = new List<int>();
		_0024jkd(_1)?._0024Vkd(_1, _1, ref _1, ref _1);
		_1.Sort();
		_1.Sort();
	}

	public void _0024Fkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<ParticularBufInfo> _1, out List<ParticularBufInfo> _1)
	{
		_1 = new List<ParticularBufInfo>();
		_1 = new List<ParticularBufInfo>();
		_0024jkd(_1)?._0024vkd(_1, _1, ref _1, ref _1);
	}

	public void _0024gkd(BattleType _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1)
	{
		_1 = new Dictionary<int, int>();
		_1 = new Dictionary<int, int>();
		_1 = new Dictionary<int, int>();
		_1 = new Dictionary<int, int>();
		_0024jkd(_1)?._0024ukd(_1, ref _1, ref _1, ref _1, ref _1);
	}

	public int _0024Gkd(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		return _0024hkd(configDataBattleSceneInfo);
	}

	public int _0024hkd(ConfigDataBattleSceneInfo _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		ConfigDataBattleSceneExtInfo configDataBattleSceneExtInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneExtInfo(_1.ID);
		if (configDataBattleSceneExtInfo == null)
		{
			return 0;
		}
		if (configDataBattleSceneExtInfo.YongLevel <= 0)
		{
			return 0;
		}
		return configDataBattleSceneExtInfo.YongLevel;
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024Hkd(BattleRecord _1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		if (_1 == null)
		{
			return list;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtx._0024ojD());
		if (playerTeamBattleFormationInfo == null)
		{
			return list;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems != null)
		{
			list.AddRange(playerTeamBattleFormationInfo.m_reforceItems);
		}
		return list;
	}

	public void _0024ikd(BattleResultStatInfo _1, int _1)
	{
		if (_1 != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
			if (configDataBattleSceneInfo != null)
			{
				_1.m_completedAchievementIds.AddRange(configDataBattleSceneInfo.BattleAchievementIds);
				_1.m_gainedTreasureBoxIds.AddRange(configDataBattleSceneInfo.BattleTreasureBoxIds);
			}
		}
	}

	protected void _0024Rqb(int _1, PlayerEnvironmentInfo _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null || !configDataBattleSceneInfo.CrushingBlowFlag)
		{
			return;
		}
		int num = m_compBasicCtx._0024uiD() - configDataBattleSceneInfo.DefaultNpcLevel;
		if (num <= 0)
		{
			return;
		}
		List<int> crushingBlowBufIdsByLevelDiff = ConfigDataLoader.Instance.GetCrushingBlowBufIdsByLevelDiff(num);
		if (crushingBlowBufIdsByLevelDiff == null)
		{
			return;
		}
		foreach (int item in crushingBlowBufIdsByLevelDiff)
		{
			_1.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = item,
				SrcType = BufSrcType.CrushingBlow
			});
		}
	}

	protected void _0024sqb(int _1, PlayerEnvironmentInfo _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo != null && configDataBattleSceneInfo.IsOpenNoviceBuff)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_NoviceSpeedBattleBufId);
			if (configDataConfigableConstInt != 0)
			{
				_1.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
				{
					BuffId = configDataConfigableConstInt,
					SrcType = BufSrcType.NoviceSpeedBattle
				});
			}
		}
	}

	public void _0024Ikd(ICustomizedProviderForBattle _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BattleType item in _1._0024Pkd())
		{
			if (!_0024TYA.ContainsKey(item))
			{
				_0024TYA.set_Item(item, _1);
			}
		}
	}

	public ICustomizedProviderForBattle _0024jkd(BattleType _1)
	{
		if (!_0024TYA.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024Jkd(ISouShenProviderForBattle _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BattleType item in _1._0024Wkd())
		{
			if (!_0024uYA.ContainsKey(item))
			{
				_0024uYA.set_Item(item, _1);
			}
		}
	}

	public ISouShenProviderForBattle _0024kkd(BattleType _1)
	{
		if (!_0024uYA.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024Kkd(ICustomizedFaBaoProviderForBattle _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BattleType item in _1._0024aKd())
		{
			if (!_0024UYA.ContainsKey(item))
			{
				_0024UYA.set_Item(item, _1);
			}
		}
	}

	public ICustomizedFaBaoProviderForBattle _0024lkd(BattleType _1)
	{
		if (!_0024UYA.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public BattleBase _0024Lkd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		BattleBase battleBase = null;
		ICustomizedProviderForBattle customizedProviderForBattle = _0024jkd(_1);
		if (customizedProviderForBattle != null)
		{
			return customizedProviderForBattle._0024rkd(_1, _1);
		}
		return _1 switch
		{
			BattleType.BattleType_PVP => (BattleBase)new Battle4PVPOnline(_1), 
			BattleType.BattleType_GMTest => new Battle4GMTest(_1), 
			_ => new Battle4SinglePlayer(_1), 
		};
	}

	public bool _0024mkd()
	{
		return m_compActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_BotGameAssistance, ActivtyOpenLimitFlag.InOperation) != null;
	}

	public List<BotGameAidBattleInfo> _0024Mkd(bool _1)
	{
		List<BotGameAidBattleInfo> list = new List<BotGameAidBattleInfo>();
		foreach (BotGameAidBattleInfo item in m_battleInfoDcBase._0024drd())
		{
			if (_1)
			{
				if (item.IsConfirm)
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool _0024nkd(string _1, CharInstanceInfo _1, out int _1)
	{
		_1 = 0;
		if (!_0024mkd())
		{
			_1 = 6907;
			return false;
		}
		if (_1 == null)
		{
			_1 = 15422;
			return false;
		}
		BotGameAidBattleInfo._0024aFb(_1, out var _2, out var _3);
		if (_3 != _1.m_charId)
		{
			_1 = 15422;
			return false;
		}
		List<BotGameAidBattleInfo> list = m_battleInfoDcBase._0024drd();
		if (list.Count >= ConfigDataBotGameBattleHelperSetupInfo.Setup.AssistNum)
		{
			_1 = 15423;
			return false;
		}
		foreach (BotGameAidBattleInfo item in list)
		{
			if (item.UserId == _2 && item._0024bFb() == _3)
			{
				_1 = 15424;
				return false;
			}
			if (item._0024bFb() == _3)
			{
				_1 = 15426;
				return false;
			}
		}
		m_battleInfoDcBase._0024Crd(_2, _3, _1);
		return true;
	}

	public bool _0024Nkd(List<string> _1, out int _1)
	{
		_1 = 0;
		if (!_0024mkd())
		{
			_1 = 6907;
			return false;
		}
		if (_1 == null || _1.Count == 0)
		{
			_1 = -33;
			return false;
		}
		if (_1.Count > ConfigDataBotGameBattleHelperSetupInfo.Setup.AssistNum)
		{
			_1 = -33;
			return false;
		}
		List<BotGameAidBattleInfo> list = m_battleInfoDcBase._0024drd();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string k in _1)
		{
			if (list.Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo._0024AFb() == k) == null)
			{
				_1 = 15425;
				return false;
			}
			hashSet.Add(k);
		}
		if (hashSet.Count != _1.Count)
		{
			_1 = -33;
			return false;
		}
		foreach (string item in _1)
		{
			BotGameAidBattleInfo._0024aFb(item, out var _2, out var _3);
			m_battleInfoDcBase._0024Crd(_2, _3, null);
		}
		return true;
	}

	public bool _0024okd(List<string> _1, out int _1)
	{
		_1 = 0;
		if (!_0024mkd())
		{
			_1 = 6907;
			return false;
		}
		_0024xYA.Clear();
		foreach (string k in _1)
		{
			BotGameAidBattleInfo._0024aFb(k, out var _, out var _);
			if (m_battleInfoDcBase._0024drd().Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo._0024AFb() == k) == null)
			{
				_1 = 15425;
				return false;
			}
		}
		foreach (string item in _1)
		{
			BotGameAidBattleInfo._0024aFb(item, out var _4, out var _5);
			m_battleInfoDcBase._0024Drd(_4, _5, _1: true);
			_0024xYA.Add(item);
		}
		return true;
	}

	public List<Dictionary<string, object>> _0024Okd()
	{
		if (_0024xYA == null || _0024xYA.Count == 0)
		{
			return null;
		}
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (string item in _0024xYA)
		{
			BotGameAidBattleInfo._0024aFb(item, out var , out var _2);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("tycoonid", (object));
			dictionary.set_Item("heroid", (object)_2);
			list.Add(dictionary);
		}
		_0024xYA.Clear();
		return list;
	}

	public bool _0024pkd(BattleType _1)
	{
		if (!_0024WYA._0024bUD(GameFunctionType.GameFunctionType_ReInforceSystem, out var _))
		{
			return false;
		}
		return ConfigDataCharacterReInforceInfo.BattleIsSupportReInforce(_1);
	}

	protected void _0024Sqb(List<PlayerTeamBattleFormationInfo.ReInforceItem> _1, List<int> _1)
	{
		int s_FORMATION_NUM_MAX = ConfigDataCharacterReInforceInfo.S_FORMATION_NUM_MAX;
		if (_1 == null || _1.Count == s_FORMATION_NUM_MAX)
		{
			return;
		}
		if (_1.Count > s_FORMATION_NUM_MAX)
		{
			_1.RemoveRange(s_FORMATION_NUM_MAX, _1.Count - s_FORMATION_NUM_MAX);
			return;
		}
		List<CareerType> list = new List<CareerType>();
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in _1)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.m_charId);
			list.Add(configDataCharacterInfo.Career);
		}
		foreach (IStaticActor item2 in m_compCharacterBase._0024QmD())
		{
			int charId = item2._0024MIC();
			if (_1.Contains(charId) || list.Contains(item2._0024eFC()) || _1.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == charId) != null)
			{
				continue;
			}
			Dictionary<int, int> dictionary = item2._0024EhC();
			if (dictionary.Count > 0)
			{
				list.Add(item2._0024eFC());
			}
			foreach (KeyValuePair<int, int> item3 in dictionary)
			{
				_1.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
				{
					m_charId = charId,
					m_skillId = item3.Value,
					m_skinId = item2._0024NIC(),
					m_star = item2._0024BFC()
				});
				if (_1.Count >= s_FORMATION_NUM_MAX)
				{
					return;
				}
			}
		}
	}
}

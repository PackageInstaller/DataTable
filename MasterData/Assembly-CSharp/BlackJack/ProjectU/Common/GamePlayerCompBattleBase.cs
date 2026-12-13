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
	private Dictionary<BattleType, ICustomizedProviderForBattle> _0024CxA = new Dictionary<BattleType, ICustomizedProviderForBattle>(EqualityComparer.s_battleTypeComparer);

	private Dictionary<BattleType, ISouShenProviderForBattle> _0024dxA = new Dictionary<BattleType, ISouShenProviderForBattle>(EqualityComparer.s_battleTypeComparer);

	private Dictionary<BattleType, ICustomizedFaBaoProviderForBattle> _0024DxA = new Dictionary<BattleType, ICustomizedFaBaoProviderForBattle>(EqualityComparer.s_battleTypeComparer);

	private bool _0024exA = true;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtx;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IBattleDataContainerBase m_battleInfoDcBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompChatBase m_compChatBase;

	protected IGamePlayerCompFaBaoBase m_compFaBaoBase;

	private IGamePlayerCompSelfBuildSectBase _0024ExA;

	private IGamePlayerCompSouShenBase _0024fxA;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	private IGamePlayerCompFuncOpenBase _0024FxA;

	protected IGamePlayerCompPeakArenaBase m_compPeakArenaBase;

	private List<string> _0024gxA = new List<string>();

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
		m_battleInfoDcBase = _0024kPB()._0024uld();
		m_compBasicCtx = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compChatBase = _0024kPB()._0024ikD<IGamePlayerCompChatBase>("Chat");
		m_compFaBaoBase = _0024kPB()._0024ikD<IGamePlayerCompFaBaoBase>("FaBao");
		_0024ExA = _0024kPB()._0024ikD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		_0024fxA = _0024kPB()._0024ikD<IGamePlayerCompSouShenBase>("SouShen");
		m_compActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024FxA = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		return true;
	}

	public BattleType _0024gfd()
	{
		return m_battleInfoDcBase._0024Tmd().m_battleType;
	}

	public int _0024Gfd(int _1)
	{
		int num = m_battleInfoDcBase._0024Tmd().m_params.Length;
		if (_1 >= num || _1 < 0)
		{
			_0024MPB("GamePlayerCompBattleBase.GetProcessBattleParam index:{0} OutOfRange", _1);
			return -1;
		}
		return m_battleInfoDcBase._0024Tmd().m_params[_1];
	}

	public int[] _0024hfd()
	{
		return m_battleInfoDcBase._0024Tmd().m_params;
	}

	public virtual void _0024Hfd(BattleType _1, params int[] _1)
	{
		m_battleInfoDcBase._0024umd(_1, _1);
		m_battleInfoDcBase._0024aMd();
	}

	public int _0024ifd()
	{
		return m_battleInfoDcBase._0024Umd();
	}

	public void _0024Ifd(int _1)
	{
		m_battleInfoDcBase._0024vmd(_1);
	}

	public ControllerId _0024jfd()
	{
		return m_battleInfoDcBase._0024Vmd();
	}

	public virtual bool _0024Jfd(ControllerId _1)
	{
		if (_0024jfd() == _1)
		{
			return true;
		}
		return false;
	}

	public void _0024kfd(ControllerId _1)
	{
		m_battleInfoDcBase._0024wmd(_1);
	}

	public void _0024Kfd(string _1, string _1, bool _1, CharInstanceInfo _1, long _1)
	{
		m_battleInfoDcBase._0024Wmd(_1, _1, _1, _1, _1);
		m_battleInfoDcBase._0024aMd();
	}

	public FriendAidBattleInfo _0024lfd()
	{
		return m_battleInfoDcBase._0024xmd();
	}

	public void _0024Lfd()
	{
		m_battleInfoDcBase._0024Xmd();
	}

	public void _0024mfd()
	{
		m_battleInfoDcBase._0024ymd();
	}

	public bool _0024Mfd(out int _1)
	{
		_1 = 4181;
		BattleType battleType = _0024gfd();
		_0024GFd(battleType)?._0024NFd(battleType, out _1);
		return _1 == 0;
	}

	public void _0024nfd()
	{
		m_battleInfoDcBase._0024AMd();
	}

	public void _0024Nfd()
	{
		BattleType battleType = _0024gfd();
		_0024GFd(battleType)?._0024pFd(battleType);
		_0024nfd();
		_0024zfd(_1: true);
	}

	public List<int> _0024ofd()
	{
		return m_battleInfoDcBase._0024bMd();
	}

	public List<int> _0024Ofd()
	{
		return m_battleInfoDcBase._0024dMd();
	}

	public BattleFormationArchiveInfo _0024pfd(BattleFormationArchiveType _1)
	{
		return m_battleInfoDcBase._0024fMd(_1);
	}

	public void _0024Pfd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		m_battleInfoDcBase._0024FMd(_1, _1, _1, _1, _1);
	}

	public int _0024qfd()
	{
		int result = 0;
		FriendAidBattleInfo friendAidBattleInfo = m_battleInfoDcBase._0024xmd();
		if (friendAidBattleInfo != null && friendAidBattleInfo.m_isConfirm)
		{
			result = friendAidBattleInfo.m_charInfo.m_charId;
		}
		return result;
	}

	public bool _0024Qfd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1, out int _1)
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

	public bool _0024rfd(BattleRecord _1, out int _1, out BattleResultStatInfo _1)
	{
		_1 = null;
		_1 = 0;
		if (_1.m_version != ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value)
		{
			_0024lPB("---------------- BattleReplay begin battleSceneId:{0} userId:{1} battle record version not match", _1.m_battleSceneId, m_compBasicCtx._0024PeD());
			_1 = 1038;
			return false;
		}
		BattleBase battleBase = null;
		IPropertiesCalculaterPool propertiesCalculaterPool = null;
		try
		{
			if (_0024exA)
			{
				if (!_0024Jqb(_1, out var _2))
				{
					_0024MPB("---------------- BattleReplay CheckCharacterFormationValid Fail battleSceneId:{0} userId:{1} errCode:{2}", _1.m_battleSceneId, m_compBasicCtx._0024PeD(), _2);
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
					_0024lPB("---------------- BattleReplay begin battleSceneId:{0} userId:{1} battle giveUp InFromationSetup", _1.m_battleSceneId, m_compBasicCtx._0024PeD());
				}
				else
				{
					_0024lPB("---------------- BattleReplay begin battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024PeD());
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					BattleType battleType = m_battleInfoDcBase._0024Tmd().m_battleType;
					propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true);
					battleBase = _0024jFd(battleType, propertiesCalculaterPool);
					ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.m_battleSceneId);
					battleBase._0024LwA(_1, _1: true);
					BattleBeginInfo battleBeginInfo = new BattleBeginInfo
					{
						m_randomSeed = _1.m_randomSeed
					};
					BattleInitInfo battleInitInfo = BattleInitInfoHelper._0024iYA(_1, configDataBattleSceneInfo, m_battleInfoDcBase._0024bMd(), m_battleInfoDcBase._0024dMd(), battleBeginInfo);
					battleBase._0024YXC(battleInitInfo);
					_0024lPB("BattleReplay battleSceneId:{0} userId:{1} InitInfo:{2}", _1.m_battleSceneId, m_compBasicCtx._0024PeD(), _1._0024Veb());
					battleBase._0024cyC();
					LoopGuard loopGuard = new LoopGuard("GamePlayerCompBattleBase", "BattleReplay Tick battleSceneId:{0} userId:{1}", 1000, 500000, (string text2, params object[] array) =>
					{
						base._0024thb._0024jkD().LogWarnFormatEx(text2, array);
					}, _1.m_battleSceneId, m_compBasicCtx._0024PeD());
					using (loopGuard)
					{
						while (!battleBase._0024UwA() && !loopGuard._0024Qdb())
						{
							battleBase._0024DyC(0u);
							loopGuard._0024qdb();
						}
						if (loopGuard._0024Qdb())
						{
							_0024MPB("---------------- BattleReplay Dead Loop battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024PeD());
							throw new Exception($"BattleReplay Dead Loop battleSceneId:{_1.m_battleSceneId} userId:{m_compBasicCtx._0024PeD()}");
						}
					}
					if (battleBase._0024HXA() != _1.m_winTeam)
					{
						_0024MPB("---------------- BattleReplay fail battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024PeD());
					}
					stopwatch.Stop();
					_0024lPB("---------------- BattleReplay end battleSceneId:{0} userId:{1} Elapsed:{2}", _1.m_battleSceneId, m_compBasicCtx._0024PeD(), stopwatch.Elapsed);
					_1 = battleBase._0024eyC();
				}
			}
			else
			{
				_0024lPB("---------------- BattleReplay Skip battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024PeD());
				_0024zfd(_1: true);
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
			_0024lPB("---------------- BattleReplay Fail battleSceneId:{0} userId:{1} exception:{2}", _1.m_battleSceneId, m_compBasicCtx._0024PeD(), ex);
			if (battleBase != null)
			{
				_0024lPB("---------------- BattleReplay FailLogBegin battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024PeD());
				string text = JsonConvert.SerializeObject(_1, Formatting.Indented);
				_0024lPB("battleRecord:{0}", text);
				_0024lPB("---------------- BattleReplay battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024PeD());
				_0024lPB(battleBase._0024FyC());
				_0024lPB("---------------- BattleReplay FailLogEnd battleSceneId:{0} userId:{1}", _1.m_battleSceneId, m_compBasicCtx._0024PeD());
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
				propertiesCalculaterPool._0024TKC();
				PropertiesCalculaterPoolManager.Instance._0024Sw(propertiesCalculaterPool);
			}
		}
		return true;
	}

	public bool _0024Jqb(BattleRecord _1, out int _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_battleCamp == BattleCamp.Attack);
		return _0024Lqb(_1.m_battleSceneId, playerTeamBattleFormationInfo.m_members, playerTeamBattleFormationInfo.m_fabaoItems, playerTeamBattleFormationInfo.m_huanShouItem, playerTeamBattleFormationInfo.m_reforceItems, out _1);
	}

	protected BattleTeamType _0024kqb(BattleType _1)
	{
		return BattleTeamType.TeamA;
	}

	protected CharInstanceInfo _0024Kqb()
	{
		FriendAidBattleInfo friendAidBattleInfo = _0024lfd();
		if (friendAidBattleInfo != null && friendAidBattleInfo.m_isConfirm)
		{
			return friendAidBattleInfo.m_charInfo;
		}
		return null;
	}

	protected List<CharInstanceInfo> _0024lqb()
	{
		List<CharInstanceInfo> cinfos = new List<CharInstanceInfo>();
		_0024kFd(_1: true).ForEach((BotGameAidBattleInfo botGameAidBattleInfo) =>
		{
			cinfos.Add(botGameAidBattleInfo.CharInfo);
		});
		return cinfos;
	}

	public bool _0024Lqb(int _1, List<PlayerTeamBattleFormationInfo.Item> _1, List<PlayerTeamBattleFormationInfo.FaBaoItem> _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1, out int _1)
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
		BattleType battleType = _0024gfd();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = null;
		configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			_1 = -101;
			return false;
		}
		BattleTeamType battleTeamType = _0024kqb(battleType);
		Dictionary<int, Grid2D> dictionary = configDataBattleSceneInfo._0024fnA(battleTeamType);
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, Grid2D> pair in dictionary)
			{
				PlayerTeamBattleFormationInfo.Item item = _1.FirstOrDefault((PlayerTeamBattleFormationInfo.Item item3) => item3.m_charIntanceInfo.m_charId == pair.Key);
				if (item != null)
				{
					Grid2D? location = item.m_location;
					Grid2D value = pair.Value;
					if (location.HasValue && (!location.HasValue || !Grid2D._0024afb(location.GetValueOrDefault(), value)))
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
		IEnumerable<int> enumerable = _0024Tfd(battleType);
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
		ICustomizedProviderForBattle customizedProviderForBattle = _0024GFd(battleType);
		if (customizedProviderForBattle != null)
		{
			if (customizedProviderForBattle._0024QFd(battleType) && !customizedProviderForBattle._0024rFd(battleType, _1, out _1))
			{
				return false;
			}
			if (customizedProviderForBattle._0024NFd(battleType, out var _))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			if (_0024Kqb() != null)
			{
				_1 = 4181;
				return false;
			}
			List<CharInstanceInfo> list3 = _0024lqb();
			if (list3 != null && list3.Count > 0)
			{
				_1 = 4181;
				return false;
			}
		}
		else
		{
			CharInstanceInfo charInstanceInfo = _0024Kqb();
			List<CharInstanceInfo> list4 = _0024lqb();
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
		bool flag2 = m_compFaBaoBase._0024OnD(_1);
		bool flag3 = false;
		ICustomizedFaBaoProviderForBattle customizedFaBaoProviderForBattle = _0024IFd(battleType);
		if (customizedFaBaoProviderForBattle != null && customizedFaBaoProviderForBattle._0024yFd(battleType))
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
		if (_1.Count > 0 && !_0024MFd(battleType))
		{
			_1 = 1119;
			return false;
		}
		int num = _0024EFd(configDataBattleSceneInfo);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024OhD(configDataBattleSceneInfo.AttackStaticActorPoolId, num);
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
				IStaticActor staticActor = staticActorPool._0024old(member.m_charIntanceInfo.m_charId);
				if (staticActor == null)
				{
					_1 = 3200;
					return false;
				}
				charInstanceInfo2 = staticActor._0024oGD();
			}
			if (flag4)
			{
				if (!charInstanceInfo2._0024lFb(member.m_charIntanceInfo) || !member.m_charIntanceInfo._0024oFb())
				{
					_0024mPB("friendAid charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtx._0024PeD(), charInstanceInfo2.m_charId);
					_1 = 1048;
					return false;
				}
			}
			else if (!charInstanceInfo2.Equals(member.m_charIntanceInfo))
			{
				_0024mPB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtx._0024PeD(), charInstanceInfo2.m_charId);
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
				IStaticActor staticActor2 = m_compCharacterBase._0024ahD(item5.m_charId);
				if (staticActor2 == null || !staticActor2._0024hCC())
				{
					_1 = 1121;
					return false;
				}
				if (!staticActor2._0024jCC().Values.Contains(item5.m_skillId))
				{
					_1 = 1122;
					return false;
				}
				CareerType item2 = staticActor2._0024ibC();
				if (hashSet.Contains(item2))
				{
					_1 = 1124;
					return false;
				}
				hashSet.Add(item2);
			}
		}
		if (flag2 && !_0024mqb(_1, _1, out _1))
		{
			return false;
		}
		if (flag3 && !_0024Mqb(battleType, _1, out _1))
		{
			return false;
		}
		if (!_0024nqb(_1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024mqb(int _1, List<PlayerTeamBattleFormationInfo.FaBaoItem> _1, out int _1)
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
		if (!m_compFaBaoBase._0024OnD(_1))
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
			IFaBaoActor faBaoActor = m_compFaBaoBase._0024GnD(faBaoInstanceInfo.FaBaoId);
			if (faBaoActor == null || !faBaoActor._0024wjC())
			{
				_1 = 13003;
				return false;
			}
			if (!m_compFaBaoBase._0024NnD(item.m_slotId))
			{
				_1 = 1093;
				return false;
			}
			list.Add(item.m_slotId);
			if (!faBaoActor._0024WKd().Equals(faBaoInstanceInfo))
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

	private bool _0024Mqb(BattleType _1, List<PlayerTeamBattleFormationInfo.FaBaoItem> _1, out int _1)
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

	private bool _0024nqb(int _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1)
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
		if (!_0024ExA._0024hXD(_1))
		{
			_1 = 13651;
			return false;
		}
		SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = _0024ExA._0024tfe(_1.m_prefabIndex);
		if (sBSectHuanShouPrefabInstance == null)
		{
			_1 = 13662;
			return false;
		}
		if (!_1.m_huanShouInstanceInfo.Equals(sBSectHuanShouPrefabInstance._0024xEc()))
		{
			_1 = 13662;
			return false;
		}
		_1 = 0;
		return true;
	}

	public ulong _0024Rfd()
	{
		return m_battleInfoDcBase._0024gMd();
	}

	public void _0024sfd(ulong _1)
	{
		m_battleInfoDcBase._0024GMd(_1);
	}

	public bool _0024Sfd()
	{
		return _0024Rfd() != 0;
	}

	public void _0024Nqb(BattleType _1, bool _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		bool flag = _1._0024Zeb(m_compBasicCtx._0024PeD());
		foreach (PlayerTeamBattleFormationInfo playerFormation in _1.m_playerFormationList)
		{
			if (playerFormation.IsRealPlayer && playerFormation.m_playerCtxKey != m_compBasicCtx._0024PeD() && ulong.TryParse(playerFormation.m_playerCtxKey, out var _))
			{
				m_compChatBase._0024nID(playerFormation.m_playerCtxKey);
			}
		}
		if (flag)
		{
			_0024aFd(_1, _1, _1);
		}
		if (_1._0024Eeb())
		{
			int num = _0024Gfd(0);
			if (_1._0024feb())
			{
				if (!num._0024Ieb())
				{
					m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaPlusCompleteBattle, flag ? 1 : 0));
				}
			}
			else if (_1._0024Feb())
			{
				if (!num._0024Ieb())
				{
					m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaOldWorldCompleteBattle, flag ? 1 : 0));
				}
			}
			else if (!num._0024Ieb())
			{
				m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaCompleteBattle));
			}
		}
		else if (_1._0024geb())
		{
			_0024Gfd(0);
			int num2 = 2;
			if (flag)
			{
				num2 = 1;
			}
			else if (_1._0024aEb())
			{
				num2 = 3;
			}
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.SouShenPVPFastCompleteBattle, num2));
		}
		else if (_1)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.BattleWithTeam));
		}
		_0024nfd();
	}

	public virtual void _0024tfd(bool _1)
	{
		BattleType battleType = _0024gfd();
		int num = _0024Gfd(0);
		GameFunctionType gameFunctionType = TeamHelper._0024pmb(battleType);
		int num2 = 0;
		ICustomizedProviderForBattle customizedProviderForBattle = _0024GFd(battleType);
		if (customizedProviderForBattle != null)
		{
			int _2 = 0;
			customizedProviderForBattle._0024PFd(battleType, out _2);
			num2 = _2;
		}
		if (!_1 && num2 > 0)
		{
			m_compBasicCtx._0024deD(-num2, gameFunctionType, _1: true, num.ToString());
		}
		if (battleType._0024Eeb())
		{
			int num3 = num;
			if (battleType._0024feb())
			{
				if (!num3._0024Ieb())
				{
					m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaPlusCompleteBattle, 2));
				}
			}
			else if (battleType._0024Feb())
			{
				if (!num3._0024Ieb())
				{
					m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaOldWorldCompleteBattle, 2));
				}
			}
			else if (!num3._0024Ieb())
			{
				m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaCompleteBattle));
			}
		}
		else if (battleType._0024geb())
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.SouShenPVPFastCompleteBattle, 2));
		}
		_0024nfd();
	}

	public IEnumerable<int> _0024Tfd(BattleType _1)
	{
		ICustomizedProviderForBattle customizedProviderForBattle = _0024GFd(_1);
		if (customizedProviderForBattle != null)
		{
			return customizedProviderForBattle._0024oFd(_1);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public bool _0024ufd(int _1)
	{
		return m_battleInfoDcBase._0024cMd(_1);
	}

	public void _0024Ufd(int _1)
	{
		if (!_0024ufd(_1))
		{
			m_battleInfoDcBase._0024BMd(_1);
			_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.CompleteBattleAchievement, _1));
		}
	}

	public void _0024vfd(int _1)
	{
		m_battleInfoDcBase._0024CMd(_1);
	}

	public void _0024Vfd(int _1, bool _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			_0024vfd(battleAchievementId);
		}
		if (!_1)
		{
			return;
		}
		foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
		{
			_0024Xfd(battleTreasureBoxId);
		}
	}

	public List<int> _0024wfd(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			if (_0024ufd(battleAchievementId))
			{
				list.Add(battleAchievementId);
			}
		}
		return list;
	}

	public bool _0024Wfd(int _1)
	{
		return m_battleInfoDcBase._0024eMd(_1);
	}

	public void _0024xfd(int _1)
	{
		if (!_0024Wfd(_1))
		{
			m_battleInfoDcBase._0024DMd(_1);
		}
	}

	public void _0024Xfd(int _1)
	{
		m_battleInfoDcBase._0024EMd(_1);
	}

	public bool _0024yfd()
	{
		return _0024exA;
	}

	public List<int> _0024Yfd(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
		{
			if (_0024Wfd(battleTreasureBoxId))
			{
				list.Add(battleTreasureBoxId);
			}
		}
		return list;
	}

	public void _0024zfd(bool _1)
	{
		_0024exA = _1;
	}

	public bool _0024Zfd()
	{
		BattleProcessInfo battleProcessInfo = m_battleInfoDcBase._0024Tmd();
		if (battleProcessInfo != null && battleProcessInfo.m_battleType != BattleType.BattleType_None)
		{
			return true;
		}
		return false;
	}

	public void _0024aFd(BattleType _1, BattleRecord _1, BattleStatisticsInfo _1, BattleResultExtraInfo _1 = null)
	{
		string userId = m_compBasicCtx._0024PeD();
		if (_1 == null)
		{
			return;
		}
		bool flag = _1._0024Zeb(userId);
		if (flag)
		{
			if (_1 != null)
			{
				PlayerBattleStatistics playerBattleStatistics = _1._0024teb(m_compBasicCtx._0024PeD());
				if (playerBattleStatistics != null)
				{
					foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in playerBattleStatistics.ChacterBattleStatisticsInfos)
					{
						ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.CharacterBattleStatistics, 1);
						objectGameEvent._0024ZGb(0, chacterBattleStatisticsInfo);
						m_compEventPipeBase._0024AnD(objectGameEvent);
					}
				}
				int num = ((_1 != null) ? 4 : 3);
				ObjectGameEvent objectGameEvent2 = new ObjectGameEvent(GameEventIdDefine.BattleStatistics, num);
				objectGameEvent2._0024ZGb(0, _1);
				objectGameEvent2._0024ZGb(1, _1);
				objectGameEvent2._0024ZGb(2, _1);
				if (_1 != null)
				{
					objectGameEvent2._0024ZGb(3, _1);
				}
				m_compEventPipeBase._0024AnD(objectGameEvent2);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.BattleWinWithinTurn, _1.m_battleSceneId, _1.BattleTurnCount);
				m_compEventPipeBase._0024AnD(gameEventDefault);
			}
			_0024AFd(_1.m_battleType, _1.m_battleSceneId);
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
		m_compEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.CharacterBattle, flag ? 1 : 0, 0, 0, 0, 0, 0, list));
	}

	protected virtual void _0024AFd(BattleType _1, int _1)
	{
	}

	public FriendAidRewardInfo _0024bFd()
	{
		FriendAidBattleInfo friendAidBattleInfo = _0024lfd();
		if (friendAidBattleInfo == null || !friendAidBattleInfo.m_isConfirm || friendAidBattleInfo.m_charInfo == null)
		{
			return null;
		}
		int num = (friendAidBattleInfo.m_isFriend ? ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FriendAssistanceSelfRewardWithFriend) : ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FriendAssistanceSelfRewardWithStranger));
		int reputation = (int)m_compBasicCtx._0024ODD(CurrencyType.CurrencyType_OldWorldCoin2, num);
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

	public PlayerEnvironmentInfo _0024BFd(BattleType _1, params int[] _1)
	{
		PlayerEnvironmentInfo _2 = new PlayerEnvironmentInfo
		{
			UserId = m_compBasicCtx._0024PeD()
		};
		int _3 = 0;
		_0024GFd(_1)?._0024sFd(_1, ref _2, ref _3, _1);
		_0024oqb(_3, _2);
		_0024Oqb(_3, _2);
		_2.HXSkins.AddRange(m_compCharacterBase._0024mhD());
		return _2;
	}

	public IEnumerable<int> _0024cFd(BattleType _1, params int[] _1)
	{
		ICustomizedProviderForBattle customizedProviderForBattle = _0024GFd(_1);
		if (customizedProviderForBattle != null)
		{
			return customizedProviderForBattle._0024TFd(_1);
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	public void _0024CFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<int> _1, out List<int> _1)
	{
		_1 = new List<int>();
		_1 = new List<int>();
		_0024GFd(_1)?._0024tFd(_1, _1, ref _1, ref _1);
		_1.Sort();
		_1.Sort();
	}

	public void _0024dFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<ParticularBufInfo> _1, out List<ParticularBufInfo> _1)
	{
		_1 = new List<ParticularBufInfo>();
		_1 = new List<ParticularBufInfo>();
		_0024GFd(_1)?._0024SFd(_1, _1, ref _1, ref _1);
	}

	public void _0024DFd(BattleType _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1)
	{
		_1 = new Dictionary<int, int>();
		_1 = new Dictionary<int, int>();
		_1 = new Dictionary<int, int>();
		_1 = new Dictionary<int, int>();
		_0024GFd(_1)?._0024RFd(_1, ref _1, ref _1, ref _1, ref _1);
	}

	public int _0024eFd(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		return _0024EFd(configDataBattleSceneInfo);
	}

	public int _0024EFd(ConfigDataBattleSceneInfo _1)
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

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024fFd(BattleRecord _1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		if (_1 == null)
		{
			return list;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtx._0024PeD());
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

	public void _0024FFd(BattleResultStatInfo _1, int _1)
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

	protected void _0024oqb(int _1, PlayerEnvironmentInfo _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null || !configDataBattleSceneInfo.CrushingBlowFlag)
		{
			return;
		}
		int num = m_compBasicCtx._0024VdD() - configDataBattleSceneInfo.DefaultNpcLevel;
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

	protected void _0024Oqb(int _1, PlayerEnvironmentInfo _1)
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

	public void _0024gFd(ICustomizedProviderForBattle _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BattleType item in _1._0024nFd())
		{
			if (!_0024CxA.ContainsKey(item))
			{
				_0024CxA.set_Item(item, _1);
			}
		}
	}

	public ICustomizedProviderForBattle _0024GFd(BattleType _1)
	{
		if (!_0024CxA.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024hFd(ISouShenProviderForBattle _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BattleType item in _1._0024uFd())
		{
			if (!_0024dxA.ContainsKey(item))
			{
				_0024dxA.set_Item(item, _1);
			}
		}
	}

	public ISouShenProviderForBattle _0024HFd(BattleType _1)
	{
		if (!_0024dxA.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024iFd(ICustomizedFaBaoProviderForBattle _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BattleType item in _1._0024XFd())
		{
			if (!_0024DxA.ContainsKey(item))
			{
				_0024DxA.set_Item(item, _1);
			}
		}
	}

	public ICustomizedFaBaoProviderForBattle _0024IFd(BattleType _1)
	{
		if (!_0024DxA.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public BattleBase _0024jFd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		BattleBase battleBase = null;
		ICustomizedProviderForBattle customizedProviderForBattle = _0024GFd(_1);
		if (customizedProviderForBattle != null)
		{
			return customizedProviderForBattle._0024OFd(_1, _1);
		}
		return _1 switch
		{
			BattleType.BattleType_PVP => (BattleBase)new Battle4PVPOnline(_1), 
			BattleType.BattleType_GMTest => new Battle4GMTest(_1), 
			_ => new Battle4SinglePlayer(_1), 
		};
	}

	public bool _0024JFd()
	{
		return m_compActivityBase._0024dTD(OperationalActivityType.OperationalActivityType_BotGameAssistance, ActivtyOpenLimitFlag.InOperation) != null;
	}

	public List<BotGameAidBattleInfo> _0024kFd(bool _1)
	{
		List<BotGameAidBattleInfo> list = new List<BotGameAidBattleInfo>();
		foreach (BotGameAidBattleInfo item in m_battleInfoDcBase._0024zmd())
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

	public bool _0024KFd(string _1, CharInstanceInfo _1, out int _1)
	{
		_1 = 0;
		if (!_0024JFd())
		{
			_1 = 6907;
			return false;
		}
		if (_1 == null)
		{
			_1 = 15422;
			return false;
		}
		BotGameAidBattleInfo._0024Yfb(_1, out var _2, out var _3);
		if (_3 != _1.m_charId)
		{
			_1 = 15422;
			return false;
		}
		List<BotGameAidBattleInfo> list = m_battleInfoDcBase._0024zmd();
		if (list.Count >= ConfigDataBotGameBattleHelperSetupInfo.Setup.AssistNum)
		{
			_1 = 15423;
			return false;
		}
		foreach (BotGameAidBattleInfo item in list)
		{
			if (item.UserId == _2 && item._0024Zfb() == _3)
			{
				_1 = 15424;
				return false;
			}
			if (item._0024Zfb() == _3)
			{
				_1 = 15426;
				return false;
			}
		}
		m_battleInfoDcBase._0024Ymd(_2, _3, _1);
		return true;
	}

	public bool _0024lFd(List<string> _1, out int _1)
	{
		_1 = 0;
		if (!_0024JFd())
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
		List<BotGameAidBattleInfo> list = m_battleInfoDcBase._0024zmd();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string k in _1)
		{
			if (list.Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo._0024zfb() == k) == null)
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
			BotGameAidBattleInfo._0024Yfb(item, out var _2, out var _3);
			m_battleInfoDcBase._0024Ymd(_2, _3, null);
		}
		return true;
	}

	public bool _0024LFd(List<string> _1, out int _1)
	{
		_1 = 0;
		if (!_0024JFd())
		{
			_1 = 6907;
			return false;
		}
		_0024gxA.Clear();
		foreach (string k in _1)
		{
			BotGameAidBattleInfo._0024Yfb(k, out var _, out var _);
			if (m_battleInfoDcBase._0024zmd().Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo._0024zfb() == k) == null)
			{
				_1 = 15425;
				return false;
			}
		}
		foreach (string item in _1)
		{
			BotGameAidBattleInfo._0024Yfb(item, out var _4, out var _5);
			m_battleInfoDcBase._0024Zmd(_4, _5, _1: true);
			_0024gxA.Add(item);
		}
		return true;
	}

	public List<Dictionary<string, object>> _0024mFd()
	{
		if (_0024gxA == null || _0024gxA.Count == 0)
		{
			return null;
		}
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (string item in _0024gxA)
		{
			BotGameAidBattleInfo._0024Yfb(item, out var , out var _2);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("tycoonid", (object));
			dictionary.set_Item("heroid", (object)_2);
			list.Add(dictionary);
		}
		_0024gxA.Clear();
		return list;
	}

	public bool _0024MFd(BattleType _1)
	{
		if (!_0024FxA._0024lpD(GameFunctionType.GameFunctionType_ReInforceSystem, out var _))
		{
			return false;
		}
		return ConfigDataCharacterReInforceInfo.BattleIsSupportReInforce(_1);
	}

	protected void _0024pqb(List<PlayerTeamBattleFormationInfo.ReInforceItem> _1, List<int> _1)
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
		foreach (IStaticActor item2 in m_compCharacterBase._0024AhD())
		{
			int charId = item2._0024QeC();
			if (_1.Contains(charId) || list.Contains(item2._0024ibC()) || _1.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == charId) != null)
			{
				continue;
			}
			Dictionary<int, int> dictionary = item2._0024jCC();
			if (dictionary.Count > 0)
			{
				list.Add(item2._0024ibC());
			}
			foreach (KeyValuePair<int, int> item3 in dictionary)
			{
				_1.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
				{
					m_charId = charId,
					m_skillId = item3.Value,
					m_skinId = item2._0024ReC(),
					m_star = item2._0024FbC()
				});
				if (_1.Count >= s_FORMATION_NUM_MAX)
				{
					return;
				}
			}
		}
	}
}

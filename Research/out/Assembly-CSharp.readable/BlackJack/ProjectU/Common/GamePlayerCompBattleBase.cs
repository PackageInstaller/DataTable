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

public class GamePlayerCompBattleBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompBattleBase, IGamePlayerComp, IGamePlayerBattleBase
{
	private Dictionary<BattleType, ICustomizedProviderForBattle> _0024rzA = new Dictionary<BattleType, ICustomizedProviderForBattle>(EqualityComparer.s_battleTypeComparer);

	private Dictionary<BattleType, ISouShenProviderForBattle> _0024RzA = new Dictionary<BattleType, ISouShenProviderForBattle>(EqualityComparer.s_battleTypeComparer);

	private Dictionary<BattleType, ICustomizedFaBaoProviderForBattle> _0024szA = new Dictionary<BattleType, ICustomizedFaBaoProviderForBattle>(EqualityComparer.s_battleTypeComparer);

	private bool _0024SzA = true;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtx;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IBattleDataContainerBase m_battleInfoDcBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompChatBase m_compChatBase;

	protected IGamePlayerCompFaBaoBase m_compFaBaoBase;

	private IGamePlayerCompSelfBuildSectBase _0024tzA;

	private IGamePlayerCompSouShenBase _0024TzA;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	private IGamePlayerCompFuncOpenBase _0024uzA;

	protected IGamePlayerCompPeakArenaBase m_compPeakArenaBase;

	private List<string> _0024UzA = new List<string>();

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
		m_battleInfoDcBase = _0024NrB()._0024zQd();
		m_compBasicCtx = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compChatBase = _0024NrB()._0024aQD<IGamePlayerCompChatBase>("Chat");
		m_compFaBaoBase = _0024NrB()._0024aQD<IGamePlayerCompFaBaoBase>("FaBao");
		_0024tzA = _0024NrB()._0024aQD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		_0024TzA = _0024NrB()._0024aQD<IGamePlayerCompSouShenBase>("SouShen");
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024uzA = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		return true;
	}

	public BattleType _0024kKd()
	{
		return m_battleInfoDcBase._0024ZRd().m_battleType;
	}

	public int _0024KKd(int p1)
	{
		int num = m_battleInfoDcBase._0024ZRd().m_params.Length;
		if (p1 >= num || p1 < 0)
		{
			_0024qrB("GamePlayerCompBattleBase.GetProcessBattleParam index:{0} OutOfRange", p1);
			return -1;
		}
		return m_battleInfoDcBase._0024ZRd().m_params[p1];
	}

	public int[] _0024lKd()
	{
		return m_battleInfoDcBase._0024ZRd().m_params;
	}

	public virtual void _0024LKd(BattleType p1, params int[] p2)
	{
		m_battleInfoDcBase._0024asd(p1, p2);
		m_battleInfoDcBase._0024gsd();
	}

	public int _0024mKd()
	{
		return m_battleInfoDcBase._0024Asd();
	}

	public void _0024MKd(int p1)
	{
		m_battleInfoDcBase._0024bsd(p1);
	}

	public ControllerId _0024nKd()
	{
		return m_battleInfoDcBase._0024Bsd();
	}

	public virtual bool _0024NKd(ControllerId p1)
	{
		if (_0024nKd() == p1)
		{
			return true;
		}
		return false;
	}

	public void _0024oKd(ControllerId p1)
	{
		m_battleInfoDcBase._0024csd(p1);
	}

	public void _0024OKd(string p1, string p2, bool p3, CharInstanceInfo p4, long p5)
	{
		m_battleInfoDcBase._0024Csd(p1, p2, p3, p4, p5);
		m_battleInfoDcBase._0024gsd();
	}

	public FriendAidBattleInfo _0024pKd()
	{
		return m_battleInfoDcBase._0024dsd();
	}

	public void _0024PKd()
	{
		m_battleInfoDcBase._0024Dsd();
	}

	public void _0024qKd()
	{
		m_battleInfoDcBase._0024esd();
	}

	public bool _0024QKd(out int p1)
	{
		p1 = 4181;
		BattleType p2 = _0024kKd();
		_0024lld(p2)?._0024sld(p2, out p1);
		return p1 == 0;
	}

	public void _0024rKd()
	{
		m_battleInfoDcBase._0024Gsd();
	}

	public void _0024RKd()
	{
		BattleType p = _0024kKd();
		_0024lld(p)?._0024Tld(p);
		_0024rKd();
		_0024Dld(p1: true);
	}

	public List<int> _0024sKd()
	{
		return m_battleInfoDcBase._0024hsd();
	}

	public List<int> _0024SKd()
	{
		return m_battleInfoDcBase._0024jsd();
	}

	public BattleFormationArchiveInfo _0024tKd(BattleFormationArchiveType p1)
	{
		return m_battleInfoDcBase._0024lsd(p1);
	}

	public void _0024TKd(BattleFormationArchiveType p1, IEnumerable<int> p2, int p3, IEnumerable<int> p4, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> p5)
	{
		m_battleInfoDcBase._0024Lsd(p1, p2, p3, p4, p5);
	}

	public int _0024uKd()
	{
		int result = 0;
		FriendAidBattleInfo friendAidBattleInfo = m_battleInfoDcBase._0024dsd();
		if (friendAidBattleInfo != null && friendAidBattleInfo.m_isConfirm)
		{
			result = friendAidBattleInfo.m_charInfo.m_charId;
		}
		return result;
	}

	public bool _0024UKd(BattleFormationArchiveType p1, IEnumerable<int> p2, int p3, IEnumerable<int> p4, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> p5, out int p6)
	{
		List<int> list = p2.Where((int num) => num > 0).ToList();
		if (list.Distinct().Count() != Enumerable.Count(list))
		{
			p6 = 1088;
			return false;
		}
		if (p3 != 0)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p3);
			if (configDataBattleAssistInfo == null)
			{
				p6 = 3101;
				return false;
			}
			if (configDataBattleAssistInfo.AssistType != BattleAssistType.BattleAssistType_PlayerAssist)
			{
				p6 = 1052;
				return false;
			}
		}
		if (!p4.Equal(list, p3: false))
		{
			p6 = 1043;
			return false;
		}
		if (p5 != null && p5.Count() > ConfigDataCharacterReInforceInfo.S_FORMATION_NUM_MAX)
		{
			p6 = 1123;
			return false;
		}
		p6 = 0;
		return true;
	}

	public bool _0024vKd(BattleRecord p1, out int p2, out BattleResultStatInfo p3)
	{
		p3 = null;
		p2 = 0;
		if (p1.m_version != ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value)
		{
			_0024OrB("---------------- BattleReplay begin battleSceneId:{0} userId:{1} battle record version not match", p1.m_battleSceneId, m_compBasicCtx._0024qkD());
			p2 = 1038;
			return false;
		}
		BattleBase battleBase = null;
		IPropertiesCalculaterPool propertiesCalculaterPool = null;
		try
		{
			if (_0024SzA)
			{
				if (!_0024UQb(p1, out var p4))
				{
					_0024qrB("---------------- BattleReplay CheckCharacterFormationValid Fail battleSceneId:{0} userId:{1} errCode:{2}", p1.m_battleSceneId, m_compBasicCtx._0024qkD(), p4);
					p2 = 1043;
					return false;
				}
				if (p1.m_isGiveUp && p1.m_battleState == 4)
				{
					p3 = new BattleResultStatInfo();
					foreach (PlayerTeamBattleFormationInfo playerFormation in p1.m_playerFormationList)
					{
						List<int> list = new List<int>();
						foreach (PlayerTeamBattleFormationInfo.Item member in playerFormation.m_members)
						{
							list.Add(member.m_charIntanceInfo.m_charId);
						}
						p3.m_userId2FormationCharIds.set_Item(playerFormation.m_playerCtxKey, list);
					}
					_0024OrB("---------------- BattleReplay begin battleSceneId:{0} userId:{1} battle giveUp InFromationSetup", p1.m_battleSceneId, m_compBasicCtx._0024qkD());
				}
				else
				{
					_0024OrB("---------------- BattleReplay begin battleSceneId:{0} userId:{1}", p1.m_battleSceneId, m_compBasicCtx._0024qkD());
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					BattleType battleType = m_battleInfoDcBase._0024ZRd().m_battleType;
					propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true);
					battleBase = _0024Nld(battleType, propertiesCalculaterPool);
					ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.m_battleSceneId);
					battleBase._0024hWA(p1, p2: true);
					BattleBeginInfo p5 = new BattleBeginInfo
					{
						m_randomSeed = p1.m_randomSeed
					};
					BattleInitInfo p6 = BattleInitInfoHelper._0024DzA(p1, configDataBattleSceneInfo, m_battleInfoDcBase._0024hsd(), m_battleInfoDcBase._0024jsd(), p5);
					battleBase._0024CDd(p6);
					_0024OrB("BattleReplay battleSceneId:{0} userId:{1} InitInfo:{2}", p1.m_battleSceneId, m_compBasicCtx._0024qkD(), p1._0024dfb());
					battleBase._0024gDd();
					LoopGuard loopGuard = new LoopGuard("GamePlayerCompBattleBase", "BattleReplay Tick battleSceneId:{0} userId:{1}", 1000, 500000, (string p7, params object[] p8) =>
					{
						base._0024QJb._0024bQD().LogWarnFormatEx(p7, p8);
					}, p1.m_battleSceneId, m_compBasicCtx._0024qkD());
					using (loopGuard)
					{
						while (!battleBase._0024qWA() && !loopGuard._0024XDb())
						{
							battleBase._0024HDd(0u);
							loopGuard._0024xDb();
						}
						if (loopGuard._0024XDb())
						{
							_0024qrB("---------------- BattleReplay Dead Loop battleSceneId:{0} userId:{1}", p1.m_battleSceneId, m_compBasicCtx._0024qkD());
							throw new Exception($"BattleReplay Dead Loop battleSceneId:{p1.m_battleSceneId} userId:{m_compBasicCtx._0024qkD()}");
						}
					}
					if (battleBase._0024dyA() != p1.m_winTeam)
					{
						_0024qrB("---------------- BattleReplay fail battleSceneId:{0} userId:{1}", p1.m_battleSceneId, m_compBasicCtx._0024qkD());
					}
					stopwatch.Stop();
					_0024OrB("---------------- BattleReplay end battleSceneId:{0} userId:{1} Elapsed:{2}", p1.m_battleSceneId, m_compBasicCtx._0024qkD(), stopwatch.Elapsed);
					p3 = battleBase._0024iDd();
				}
			}
			else
			{
				_0024OrB("---------------- BattleReplay Skip battleSceneId:{0} userId:{1}", p1.m_battleSceneId, m_compBasicCtx._0024qkD());
				_0024Dld(p1: true);
				p3 = new BattleResultStatInfo();
				p3.m_grade = 3;
				foreach (PlayerTeamBattleFormationInfo playerFormation2 in p1.m_playerFormationList)
				{
					List<int> list2 = new List<int>();
					foreach (PlayerTeamBattleFormationInfo.Item member2 in playerFormation2.m_members)
					{
						list2.Add(member2.m_charIntanceInfo.m_charId);
					}
					p3.m_userId2FormationCharIds.set_Item(playerFormation2.m_playerCtxKey, list2);
				}
			}
		}
		catch (Exception ex)
		{
			_0024OrB("---------------- BattleReplay Fail battleSceneId:{0} userId:{1} exception:{2}", p1.m_battleSceneId, m_compBasicCtx._0024qkD(), ex);
			if (battleBase != null)
			{
				_0024OrB("---------------- BattleReplay FailLogBegin battleSceneId:{0} userId:{1}", p1.m_battleSceneId, m_compBasicCtx._0024qkD());
				string text = JsonConvert.SerializeObject(p1, Formatting.Indented);
				_0024OrB("battleRecord:{0}", text);
				_0024OrB("---------------- BattleReplay battleSceneId:{0} userId:{1}", p1.m_battleSceneId, m_compBasicCtx._0024qkD());
				_0024OrB(battleBase._0024JDd());
				_0024OrB("---------------- BattleReplay FailLogEnd battleSceneId:{0} userId:{1}", p1.m_battleSceneId, m_compBasicCtx._0024qkD());
			}
			p3 = new BattleResultStatInfo();
			p3.m_grade = p1.m_star;
			p3.m_attackerKillEnemyList.AddRange(p1.m_attackerKillEnemyList);
			p3.m_completedAchievementIds.AddRange(p1.m_achievements);
			p3.m_gainedTreasureBoxIds.AddRange(p1.m_treasureBoxIds);
			foreach (PlayerTeamBattleFormationInfo playerFormation3 in p1.m_playerFormationList)
			{
				List<int> list3 = new List<int>();
				foreach (PlayerTeamBattleFormationInfo.Item member3 in playerFormation3.m_members)
				{
					list3.Add(member3.m_charIntanceInfo.m_charId);
				}
				p3.m_userId2FormationCharIds.set_Item(playerFormation3.m_playerCtxKey, list3);
			}
			p2 = 1037;
			return false;
		}
		finally
		{
			if (propertiesCalculaterPool != null)
			{
				propertiesCalculaterPool._0024OqC();
				PropertiesCalculaterPoolManager.Instance._0024Tw(propertiesCalculaterPool);
			}
		}
		return true;
	}

	public bool _0024UQb(BattleRecord p1, out int p2)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = p1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_battleCamp == BattleCamp.Attack);
		return _0024WQb(p1.m_battleSceneId, playerTeamBattleFormationInfo.m_members, playerTeamBattleFormationInfo.m_fabaoItems, playerTeamBattleFormationInfo.m_huanShouItem, playerTeamBattleFormationInfo.m_reforceItems, out p2);
	}

	protected BattleTeamType _0024vQb(BattleType p1)
	{
		return BattleTeamType.TeamA;
	}

	protected CharInstanceInfo _0024VQb()
	{
		FriendAidBattleInfo friendAidBattleInfo = _0024pKd();
		if (friendAidBattleInfo != null && friendAidBattleInfo.m_isConfirm)
		{
			return friendAidBattleInfo.m_charInfo;
		}
		return null;
	}

	protected List<CharInstanceInfo> _0024wQb()
	{
		List<CharInstanceInfo> cinfos = new List<CharInstanceInfo>();
		_0024Old(p1: true).ForEach((BotGameAidBattleInfo p1) =>
		{
			cinfos.Add(p1.CharInfo);
		});
		return cinfos;
	}

	public bool _0024WQb(int p1, List<PlayerTeamBattleFormationInfo.Item> p2, List<PlayerTeamBattleFormationInfo.FaBaoItem> p3, PlayerTeamBattleFormationInfo.HuanShouItem p4, List<PlayerTeamBattleFormationInfo.ReInforceItem> p5, out int p6)
	{
		if (p5 == null)
		{
			p5 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		}
		List<int> list = new List<int>();
		foreach (PlayerTeamBattleFormationInfo.Item item3 in p2)
		{
			int charId = item3.m_charIntanceInfo.m_charId;
			list.Add(CharacterHelper.GetRelationalBasicCharacterId(charId));
		}
		if (list.Distinct().Count() != p2.Count)
		{
			p6 = 1088;
			return false;
		}
		BattleType battleType = _0024kKd();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = null;
		configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo == null)
		{
			p6 = -101;
			return false;
		}
		BattleTeamType p7 = _0024vQb(battleType);
		Dictionary<int, Grid2D> dictionary = configDataBattleSceneInfo._0024ZnA(p7);
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, Grid2D> pair in dictionary)
			{
				PlayerTeamBattleFormationInfo.Item item = p2.FirstOrDefault((PlayerTeamBattleFormationInfo.Item item3) => item3.m_charIntanceInfo.m_charId == pair.Key);
				if (item != null)
				{
					Grid2D? location = item.m_location;
					Grid2D value = pair.Value;
					if (location.HasValue && (!location.HasValue || !Grid2D._0024HFb(location.GetValueOrDefault(), value)))
					{
						continue;
					}
				}
				p6 = 1048;
				return false;
			}
		}
		if (battleType == BattleType.BattleType_GDTribulation)
		{
			if (configDataBattleSceneInfo.AttackTeamFormationMin > 0 && p2.Count < configDataBattleSceneInfo.AttackTeamFormationMin)
			{
				p6 = 1028;
				return false;
			}
			if (configDataBattleSceneInfo.AttackTeamFormationMax > 0 && p2.Count > configDataBattleSceneInfo.AttackTeamFormationMax)
			{
				p6 = 1028;
				return false;
			}
		}
		IEnumerable<int> enumerable = _0024XKd(battleType);
		if (enumerable != null)
		{
			foreach (int item4 in enumerable)
			{
				if (list.Contains(item4))
				{
					p6 = 1048;
					return false;
				}
			}
		}
		bool flag = false;
		List<CharInstanceInfo> list2 = new List<CharInstanceInfo>();
		ICustomizedProviderForBattle customizedProviderForBattle = _0024lld(battleType);
		if (customizedProviderForBattle != null)
		{
			if (customizedProviderForBattle._0024vld(battleType) && !customizedProviderForBattle._0024Vld(battleType, p2, out p6))
			{
				return false;
			}
			if (customizedProviderForBattle._0024sld(battleType, out var _))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			if (_0024VQb() != null)
			{
				p6 = 4181;
				return false;
			}
			List<CharInstanceInfo> list3 = _0024wQb();
			if (list3 != null && list3.Count > 0)
			{
				p6 = 4181;
				return false;
			}
		}
		else
		{
			CharInstanceInfo charInstanceInfo = _0024VQb();
			List<CharInstanceInfo> list4 = _0024wQb();
			if (charInstanceInfo != null && list4 != null && list4.Count > 0)
			{
				p6 = 4183;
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
		bool flag2 = m_compFaBaoBase._0024GTD(p1);
		bool flag3 = false;
		ICustomizedFaBaoProviderForBattle customizedFaBaoProviderForBattle = _0024nld(battleType);
		if (customizedFaBaoProviderForBattle != null && customizedFaBaoProviderForBattle._0024CLd(battleType))
		{
			flag3 = true;
		}
		if (flag2 & flag3)
		{
			p6 = 1111;
			return false;
		}
		if (!(flag2 | flag3) && p3.Count > 0)
		{
			p6 = 1091;
			return false;
		}
		if (p3.Count == 0)
		{
			flag2 = false;
			flag3 = false;
		}
		if (p5.Count > 0 && !_0024rld(battleType))
		{
			p6 = 1119;
			return false;
		}
		int p9 = _0024jld(configDataBattleSceneInfo);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024GND(configDataBattleSceneInfo.AttackStaticActorPoolId, p9);
		if (staticActorPool == null)
		{
			p6 = 1105;
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo.Item member in p2)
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
				IStaticActor staticActor = staticActorPool._0024tQd(member.m_charIntanceInfo.m_charId);
				if (staticActor == null)
				{
					p6 = 3200;
					return false;
				}
				charInstanceInfo2 = staticActor._0024OMD();
			}
			if (flag4)
			{
				if (!charInstanceInfo2._0024Sgb(member.m_charIntanceInfo) || !member.m_charIntanceInfo._0024Wgb())
				{
					_0024PrB("friendAid charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtx._0024qkD(), charInstanceInfo2.m_charId);
					p6 = 1048;
					return false;
				}
			}
			else if (!charInstanceInfo2.Equals(member.m_charIntanceInfo))
			{
				_0024PrB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtx._0024qkD(), charInstanceInfo2.m_charId);
				p6 = 1048;
				return false;
			}
			if (p5.Count > 0 && p5.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == member.m_charIntanceInfo.m_charId) != null)
			{
				p6 = 1120;
				return false;
			}
		}
		if (p5.Count > 0)
		{
			if (p5.Count > ConfigDataCharacterReInforceInfo.S_FORMATION_NUM_MAX)
			{
				p6 = 1123;
				return false;
			}
			HashSet<CareerType> hashSet = new HashSet<CareerType>();
			foreach (PlayerTeamBattleFormationInfo.ReInforceItem item5 in p5)
			{
				IStaticActor staticActor2 = m_compCharacterBase._0024snD(item5.m_charId);
				if (staticActor2 == null || !staticActor2._0024YHC())
				{
					p6 = 1121;
					return false;
				}
				if (!staticActor2._0024AiC().Values.Contains(item5.m_skillId))
				{
					p6 = 1122;
					return false;
				}
				CareerType item2 = staticActor2._0024ZgC();
				if (hashSet.Contains(item2))
				{
					p6 = 1124;
					return false;
				}
				hashSet.Add(item2);
			}
		}
		if (flag2 && !_0024xQb(p1, p3, out p6))
		{
			return false;
		}
		if (flag3 && !_0024XQb(battleType, p3, out p6))
		{
			return false;
		}
		if (!_0024yQb(p1, p4, out p6))
		{
			return false;
		}
		return true;
	}

	private bool _0024xQb(int p1, List<PlayerTeamBattleFormationInfo.FaBaoItem> p2, out int p3)
	{
		if (p2.Count == 0)
		{
			p3 = 0;
			return true;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1) == null)
		{
			p3 = -101;
			return false;
		}
		if (!m_compFaBaoBase._0024GTD(p1))
		{
			p3 = 1091;
			return false;
		}
		List<int> allFabaoIds = new List<int>();
		p2.ForEach((PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem) =>
		{
			allFabaoIds.Add(faBaoItem.m_faBaoInstanceInfo.FaBaoId);
		});
		if (allFabaoIds.Distinct().Count() != p2.Count)
		{
			p3 = 1094;
			return false;
		}
		List<int> list = new List<int>();
		foreach (PlayerTeamBattleFormationInfo.FaBaoItem item in p2)
		{
			FaBaoInstanceInfo faBaoInstanceInfo = item.m_faBaoInstanceInfo;
			IFaBaoActor faBaoActor = m_compFaBaoBase._0024YtD(faBaoInstanceInfo.FaBaoId);
			if (faBaoActor == null || !faBaoActor._0024rOC())
			{
				p3 = 13003;
				return false;
			}
			if (!m_compFaBaoBase._0024FTD(item.m_slotId))
			{
				p3 = 1093;
				return false;
			}
			list.Add(item.m_slotId);
			if (!faBaoActor._0024BQd().Equals(faBaoInstanceInfo))
			{
				p3 = 1095;
				return false;
			}
		}
		if (list.Distinct().Count() != list.Count)
		{
			p3 = 1099;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool _0024XQb(BattleType p1, List<PlayerTeamBattleFormationInfo.FaBaoItem> p2, out int p3)
	{
		p3 = 0;
		if (p2.Count == 0)
		{
			return true;
		}
		List<int> allFabaoIds = new List<int>();
		p2.ForEach((PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem) =>
		{
			allFabaoIds.Add(faBaoItem.m_faBaoInstanceInfo.FaBaoId);
		});
		if (allFabaoIds.Distinct().Count() != p2.Count)
		{
			p3 = 1094;
			return false;
		}
		return true;
	}

	private bool _0024yQb(int p1, PlayerTeamBattleFormationInfo.HuanShouItem p2, out int p3)
	{
		if (p2 == null || p2.m_huanShouInstanceInfo == null)
		{
			p3 = 0;
			return true;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1) == null)
		{
			p3 = -101;
			return false;
		}
		if (!_0024tzA._0024Nee(p1))
		{
			p3 = 13651;
			return false;
		}
		SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = _0024tzA._0024uMe(p2.m_prefabIndex);
		if (sBSectHuanShouPrefabInstance == null)
		{
			p3 = 13662;
			return false;
		}
		if (!p2.m_huanShouInstanceInfo.Equals(sBSectHuanShouPrefabInstance._0024Kic()))
		{
			p3 = 13662;
			return false;
		}
		p3 = 0;
		return true;
	}

	public ulong _0024VKd()
	{
		return m_battleInfoDcBase._0024msd();
	}

	public void _0024wKd(ulong p1)
	{
		m_battleInfoDcBase._0024Msd(p1);
	}

	public bool _0024WKd()
	{
		return _0024VKd() != 0;
	}

	public void _0024YQb(BattleType p1, bool p2, BattleRecord p3, BattleStatisticsInfo p4)
	{
		bool flag = p3._0024hfb(m_compBasicCtx._0024qkD());
		foreach (PlayerTeamBattleFormationInfo playerFormation in p3.m_playerFormationList)
		{
			if (playerFormation.IsRealPlayer && playerFormation.m_playerCtxKey != m_compBasicCtx._0024qkD() && ulong.TryParse(playerFormation.m_playerCtxKey, out var _))
			{
				m_compChatBase._0024fpD(playerFormation.m_playerCtxKey);
			}
		}
		if (flag)
		{
			_0024Eld(p1, p3, p4);
		}
		if (p1._0024LEb())
		{
			int p5 = _0024KKd(0);
			if (p1._0024mEb())
			{
				if (!p5._0024PEb())
				{
					m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaPlusCompleteBattle, flag ? 1 : 0));
				}
			}
			else if (p1._0024MEb())
			{
				if (!p5._0024PEb())
				{
					m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaOldWorldCompleteBattle, flag ? 1 : 0));
				}
			}
			else if (!p5._0024PEb())
			{
				m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaCompleteBattle));
			}
		}
		else if (p1._0024nEb())
		{
			_0024KKd(0);
			int p6 = 2;
			if (flag)
			{
				p6 = 1;
			}
			else if (p3._0024Hfb())
			{
				p6 = 3;
			}
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.SouShenPVPFastCompleteBattle, p6));
		}
		else if (p2)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.BattleWithTeam));
		}
		_0024rKd();
	}

	public virtual void _0024xKd(bool p1)
	{
		BattleType p2 = _0024kKd();
		int num = _0024KKd(0);
		GameFunctionType p3 = TeamHelper._0024YMb(p2);
		int num2 = 0;
		ICustomizedProviderForBattle customizedProviderForBattle = _0024lld(p2);
		if (customizedProviderForBattle != null)
		{
			int p4 = 0;
			customizedProviderForBattle._0024uld(p2, out p4);
			num2 = p4;
		}
		if (!p1 && num2 > 0)
		{
			m_compBasicCtx._0024DkD(-num2, p3, p3: true, num.ToString());
		}
		if (p2._0024LEb())
		{
			int p5 = num;
			if (p2._0024mEb())
			{
				if (!p5._0024PEb())
				{
					m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaPlusCompleteBattle, 2));
				}
			}
			else if (p2._0024MEb())
			{
				if (!p5._0024PEb())
				{
					m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaOldWorldCompleteBattle, 2));
				}
			}
			else if (!p5._0024PEb())
			{
				m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaCompleteBattle));
			}
		}
		else if (p2._0024nEb())
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.SouShenPVPFastCompleteBattle, 2));
		}
		_0024rKd();
	}

	public IEnumerable<int> _0024XKd(BattleType p1)
	{
		ICustomizedProviderForBattle customizedProviderForBattle = _0024lld(p1);
		if (customizedProviderForBattle != null)
		{
			return customizedProviderForBattle._0024Sld(p1);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public bool _0024yKd(int p1)
	{
		return m_battleInfoDcBase._0024isd(p1);
	}

	public void _0024YKd(int p1)
	{
		if (!_0024yKd(p1))
		{
			m_battleInfoDcBase._0024Hsd(p1);
			_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.CompleteBattleAchievement, p1));
		}
	}

	public void _0024zKd(int p1)
	{
		m_battleInfoDcBase._0024Isd(p1);
	}

	public void _0024ZKd(int p1, bool p2)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			_0024zKd(battleAchievementId);
		}
		if (!p2)
		{
			return;
		}
		foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
		{
			_0024Bld(battleTreasureBoxId);
		}
	}

	public List<int> _0024ald(int p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			if (_0024yKd(battleAchievementId))
			{
				list.Add(battleAchievementId);
			}
		}
		return list;
	}

	public bool _0024Ald(int p1)
	{
		return m_battleInfoDcBase._0024ksd(p1);
	}

	public void _0024bld(int p1)
	{
		if (!_0024Ald(p1))
		{
			m_battleInfoDcBase._0024Jsd(p1);
		}
	}

	public void _0024Bld(int p1)
	{
		m_battleInfoDcBase._0024Ksd(p1);
	}

	public bool _0024cld(BattleType p1, out int p2, params int[] p3)
	{
		if (!_0024Cld())
		{
			p2 = 0;
			return true;
		}
		if (_0024kKd() != p1)
		{
			p2 = 1041;
			return false;
		}
		for (int i = 0; i < p3.Length; i++)
		{
			if (_0024KKd(i) != p3[i])
			{
				p2 = 1042;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public bool _0024Cld()
	{
		return _0024SzA;
	}

	public List<int> _0024dld(int p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
		{
			if (_0024Ald(battleTreasureBoxId))
			{
				list.Add(battleTreasureBoxId);
			}
		}
		return list;
	}

	public void _0024Dld(bool p1)
	{
		_0024SzA = p1;
	}

	public bool _0024eld()
	{
		BattleProcessInfo battleProcessInfo = m_battleInfoDcBase._0024ZRd();
		if (battleProcessInfo != null && battleProcessInfo.m_battleType != BattleType.BattleType_None)
		{
			return true;
		}
		return false;
	}

	public void _0024Eld(BattleType p1, BattleRecord p2, BattleStatisticsInfo p3, BattleResultExtraInfo p4 = null)
	{
		string userId = m_compBasicCtx._0024qkD();
		if (p2 == null)
		{
			return;
		}
		bool flag = p2._0024hfb(userId);
		if (flag)
		{
			if (p3 != null)
			{
				PlayerBattleStatistics playerBattleStatistics = p3._0024Afb(m_compBasicCtx._0024qkD());
				if (playerBattleStatistics != null)
				{
					foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in playerBattleStatistics.ChacterBattleStatisticsInfos)
					{
						ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.CharacterBattleStatistics, 1);
						objectGameEvent._0024iHb(0, chacterBattleStatisticsInfo);
						m_compEventPipeBase._0024StD(objectGameEvent);
					}
				}
				int p5 = ((p4 != null) ? 4 : 3);
				ObjectGameEvent objectGameEvent2 = new ObjectGameEvent(GameEventIdDefine.BattleStatistics, p5);
				objectGameEvent2._0024iHb(0, p1);
				objectGameEvent2._0024iHb(1, p3);
				objectGameEvent2._0024iHb(2, p2);
				if (p4 != null)
				{
					objectGameEvent2._0024iHb(3, p4);
				}
				m_compEventPipeBase._0024StD(objectGameEvent2);
				GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.BattleWinWithinTurn, p2.m_battleSceneId, p3.BattleTurnCount);
				m_compEventPipeBase._0024StD(p6);
			}
			_0024fld(p2.m_battleType, p2.m_battleSceneId);
		}
		if (p1 == BattleType.BattleType_ArenaAttack)
		{
			return;
		}
		List<int> list = new List<int>();
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = p2.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == userId);
		if (playerTeamBattleFormationInfo != null)
		{
			foreach (PlayerTeamBattleFormationInfo.Item member in playerTeamBattleFormationInfo.m_members)
			{
				list.Add(member.m_charIntanceInfo.m_charId);
			}
		}
		m_compEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.CharacterBattle, flag ? 1 : 0, 0, 0, 0, 0, 0, list));
	}

	protected virtual void _0024fld(BattleType p1, int p2)
	{
	}

	public FriendAidRewardInfo _0024Fld()
	{
		FriendAidBattleInfo friendAidBattleInfo = _0024pKd();
		if (friendAidBattleInfo == null || !friendAidBattleInfo.m_isConfirm || friendAidBattleInfo.m_charInfo == null)
		{
			return null;
		}
		int num = (friendAidBattleInfo.m_isFriend ? ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FriendAssistanceSelfRewardWithFriend) : ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FriendAssistanceSelfRewardWithStranger));
		int reputation = (int)m_compBasicCtx._0024pJD(CurrencyType.CurrencyType_OldWorldCoin2, num);
		CharInstanceInfo charInfo = friendAidBattleInfo.m_charInfo;
		int headFrame = HeadIconTools.GetHeadFrame(friendAidBattleInfo.m_headIcon);
		int rarity = (int)CharacterHelper.GetRarity(charInfo.m_charId, charInfo.m_star);
		long p = HeadIconTools.GenerateHeadIcon(charInfo.m_charId, headFrame);
		HeadIconTools.SetCharRarity(ref p, rarity);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(charInfo.m_currentSkin);
		if (configDataCharacterShowInfo != null)
		{
			HeadIconTools.SetCharSkin(ref p, configDataCharacterShowInfo.SkinId);
		}
		return new FriendAidRewardInfo
		{
			Reputation = reputation,
			FriendUserId = friendAidBattleInfo.m_userId,
			FriendUserName = friendAidBattleInfo.m_userName,
			IsFriend = friendAidBattleInfo.m_isFriend,
			CharId = charInfo.m_charId,
			CharLevel = charInfo.m_level,
			HeadIcon = p
		};
	}

	public PlayerEnvironmentInfo _0024gld(BattleType p1, params int[] p2)
	{
		PlayerEnvironmentInfo p3 = new PlayerEnvironmentInfo
		{
			UserId = m_compBasicCtx._0024qkD()
		};
		int p4 = 0;
		_0024lld(p1)?._0024Wld(p1, ref p3, ref p4, p2);
		_0024zQb(p4, p3);
		_0024ZQb(p4, p3);
		p3.HXSkins.AddRange(m_compCharacterBase._0024eND());
		return p3;
	}

	public IEnumerable<int> _0024Gld(BattleType p1, params int[] p2)
	{
		ICustomizedProviderForBattle customizedProviderForBattle = _0024lld(p1);
		if (customizedProviderForBattle != null)
		{
			return customizedProviderForBattle._0024yld(p1);
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	public void _0024hld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, out List<int> p3, out List<int> p4)
	{
		p3 = new List<int>();
		p4 = new List<int>();
		_0024lld(p1)?._0024Xld(p1, p2, ref p3, ref p4);
		p3.Sort();
		p4.Sort();
	}

	public void _0024Hld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, out List<ParticularBufInfo> p3, out List<ParticularBufInfo> p4)
	{
		p3 = new List<ParticularBufInfo>();
		p4 = new List<ParticularBufInfo>();
		_0024lld(p1)?._0024xld(p1, p2, ref p3, ref p4);
	}

	public void _0024ild(BattleType p1, out Dictionary<int, int> p2, out Dictionary<int, int> p3, out Dictionary<int, int> p4, out Dictionary<int, int> p5)
	{
		p2 = new Dictionary<int, int>();
		p3 = new Dictionary<int, int>();
		p4 = new Dictionary<int, int>();
		p5 = new Dictionary<int, int>();
		_0024lld(p1)?._0024wld(p1, ref p2, ref p3, ref p4, ref p5);
	}

	public int _0024Ild(int p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		return _0024jld(configDataBattleSceneInfo);
	}

	public int _0024jld(ConfigDataBattleSceneInfo p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		ConfigDataBattleSceneExtInfo configDataBattleSceneExtInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneExtInfo(p1.ID);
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

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024Jld(BattleRecord p1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		if (p1 == null)
		{
			return list;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = p1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtx._0024qkD());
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

	public void _0024kld(BattleResultStatInfo p1, int p2)
	{
		if (p1 != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2);
			if (configDataBattleSceneInfo != null)
			{
				p1.m_completedAchievementIds.AddRange(configDataBattleSceneInfo.BattleAchievementIds);
				p1.m_gainedTreasureBoxIds.AddRange(configDataBattleSceneInfo.BattleTreasureBoxIds);
			}
		}
	}

	protected void _0024zQb(int p1, PlayerEnvironmentInfo p2)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo == null || !configDataBattleSceneInfo.CrushingBlowFlag)
		{
			return;
		}
		int num = m_compBasicCtx._0024wjD() - configDataBattleSceneInfo.DefaultNpcLevel;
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
			p2.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = item,
				SrcType = BufSrcType.CrushingBlow
			});
		}
	}

	protected void _0024ZQb(int p1, PlayerEnvironmentInfo p2)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo != null && configDataBattleSceneInfo.IsOpenNoviceBuff)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_NoviceSpeedBattleBufId);
			if (configDataConfigableConstInt != 0)
			{
				p2.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
				{
					BuffId = configDataConfigableConstInt,
					SrcType = BufSrcType.NoviceSpeedBattle
				});
			}
		}
	}

	public void _0024Kld(ICustomizedProviderForBattle p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (BattleType item in p1._0024Rld())
		{
			if (!_0024rzA.ContainsKey(item))
			{
				_0024rzA.set_Item(item, p1);
			}
		}
	}

	public ICustomizedProviderForBattle _0024lld(BattleType p1)
	{
		if (!_0024rzA.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024Lld(ISouShenProviderForBattle p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (BattleType item in p1._0024Yld())
		{
			if (!_0024RzA.ContainsKey(item))
			{
				_0024RzA.set_Item(item, p1);
			}
		}
	}

	public ISouShenProviderForBattle _0024mld(BattleType p1)
	{
		if (!_0024RzA.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024Mld(ICustomizedFaBaoProviderForBattle p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (BattleType item in p1._0024cLd())
		{
			if (!_0024szA.ContainsKey(item))
			{
				_0024szA.set_Item(item, p1);
			}
		}
	}

	public ICustomizedFaBaoProviderForBattle _0024nld(BattleType p1)
	{
		if (!_0024szA.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public BattleBase _0024Nld(BattleType p1, IPropertiesCalculaterPool p2 = null)
	{
		BattleBase battleBase = null;
		ICustomizedProviderForBattle customizedProviderForBattle = _0024lld(p1);
		if (customizedProviderForBattle != null)
		{
			return customizedProviderForBattle._0024tld(p1, p2);
		}
		return p1 switch
		{
			BattleType.BattleType_PVP => (BattleBase)new Battle4PVPOnline(p2), 
			BattleType.BattleType_GMTest => new Battle4GMTest(p2), 
			_ => new Battle4SinglePlayer(p2), 
		};
	}

	public bool _0024old()
	{
		return m_compActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_BotGameAssistance, ActivtyOpenLimitFlag.InOperation) != null;
	}

	public List<BotGameAidBattleInfo> _0024Old(bool p1)
	{
		List<BotGameAidBattleInfo> list = new List<BotGameAidBattleInfo>();
		foreach (BotGameAidBattleInfo item in m_battleInfoDcBase._0024fsd())
		{
			if (p1)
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

	public bool _0024pld(string p1, CharInstanceInfo p2, out int p3)
	{
		p3 = 0;
		if (!_0024old())
		{
			p3 = 6907;
			return false;
		}
		if (p2 == null)
		{
			p3 = 15422;
			return false;
		}
		BotGameAidBattleInfo._0024ggb(p1, out var p4, out var p5);
		if (p5 != p2.m_charId)
		{
			p3 = 15422;
			return false;
		}
		List<BotGameAidBattleInfo> list = m_battleInfoDcBase._0024fsd();
		if (list.Count >= ConfigDataBotGameBattleHelperSetupInfo.Setup.AssistNum)
		{
			p3 = 15423;
			return false;
		}
		foreach (BotGameAidBattleInfo item in list)
		{
			if (item.UserId == p4 && item._0024hgb() == p5)
			{
				p3 = 15424;
				return false;
			}
			if (item._0024hgb() == p5)
			{
				p3 = 15426;
				return false;
			}
		}
		m_battleInfoDcBase._0024Esd(p4, p5, p2);
		return true;
	}

	public bool _0024Pld(List<string> p1, out int p2)
	{
		p2 = 0;
		if (!_0024old())
		{
			p2 = 6907;
			return false;
		}
		if (p1 == null || p1.Count == 0)
		{
			p2 = -33;
			return false;
		}
		if (p1.Count > ConfigDataBotGameBattleHelperSetupInfo.Setup.AssistNum)
		{
			p2 = -33;
			return false;
		}
		List<BotGameAidBattleInfo> list = m_battleInfoDcBase._0024fsd();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string k in p1)
		{
			if (list.Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo._0024Ggb() == k) == null)
			{
				p2 = 15425;
				return false;
			}
			hashSet.Add(k);
		}
		if (hashSet.Count != p1.Count)
		{
			p2 = -33;
			return false;
		}
		foreach (string item in p1)
		{
			BotGameAidBattleInfo._0024ggb(item, out var p3, out var p4);
			m_battleInfoDcBase._0024Esd(p3, p4, null);
		}
		return true;
	}

	public bool _0024qld(List<string> p1, out int p2)
	{
		p2 = 0;
		if (!_0024old())
		{
			p2 = 6907;
			return false;
		}
		_0024UzA.Clear();
		foreach (string k in p1)
		{
			BotGameAidBattleInfo._0024ggb(k, out var _, out var _);
			if (m_battleInfoDcBase._0024fsd().Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo._0024Ggb() == k) == null)
			{
				p2 = 15425;
				return false;
			}
		}
		foreach (string item in p1)
		{
			BotGameAidBattleInfo._0024ggb(item, out var p5, out var p6);
			m_battleInfoDcBase._0024Fsd(p5, p6, p3: true);
			_0024UzA.Add(item);
		}
		return true;
	}

	public List<Dictionary<string, object>> _0024Qld()
	{
		if (_0024UzA == null || _0024UzA.Count == 0)
		{
			return null;
		}
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (string item in _0024UzA)
		{
			BotGameAidBattleInfo._0024ggb(item, out var p, out var p2);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("tycoonid", (object)p);
			dictionary.set_Item("heroid", (object)p2);
			list.Add(dictionary);
		}
		_0024UzA.Clear();
		return list;
	}

	public bool _0024rld(BattleType p1)
	{
		if (!_0024uzA._0024dVD(GameFunctionType.GameFunctionType_ReInforceSystem, out var _))
		{
			return false;
		}
		return ConfigDataCharacterReInforceInfo.BattleIsSupportReInforce(p1);
	}

	protected void _0024arb(List<PlayerTeamBattleFormationInfo.ReInforceItem> p1, List<int> p2)
	{
		int s_FORMATION_NUM_MAX = ConfigDataCharacterReInforceInfo.S_FORMATION_NUM_MAX;
		if (p1 == null || p1.Count == s_FORMATION_NUM_MAX)
		{
			return;
		}
		if (p1.Count > s_FORMATION_NUM_MAX)
		{
			p1.RemoveRange(s_FORMATION_NUM_MAX, p1.Count - s_FORMATION_NUM_MAX);
			return;
		}
		List<CareerType> list = new List<CareerType>();
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in p1)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.m_charId);
			list.Add(configDataCharacterInfo.Career);
		}
		foreach (IStaticActor item2 in m_compCharacterBase._0024SnD())
		{
			int charId = item2._0024IJC();
			if (p2.Contains(charId) || list.Contains(item2._0024ZgC()) || p1.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == charId) != null)
			{
				continue;
			}
			Dictionary<int, int> dictionary = item2._0024AiC();
			if (dictionary.Count > 0)
			{
				list.Add(item2._0024ZgC());
			}
			foreach (KeyValuePair<int, int> item3 in dictionary)
			{
				p1.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
				{
					m_charId = charId,
					m_skillId = item3.Value,
					m_skinId = item2._0024JJC(),
					m_star = item2._0024xgC()
				});
				if (p1.Count >= s_FORMATION_NUM_MAX)
				{
					return;
				}
			}
		}
	}
}

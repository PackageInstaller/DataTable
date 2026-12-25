using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBuddhaBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompBuddhaBase, IGamePlayerComp, IGamePlayerBuddhaBase, ICustomizedProviderForBattle
{
	private IBuddhaDataContainerBase _0024yIb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompOldRegionBase m_compOldRegionBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private readonly List<ConfigDataOldRegionCopyInfo> _0024YIb = new List<ConfigDataOldRegionCopyInfo>();

	private readonly List<ConfigDataOldRegionCopyInfo> _0024zIb = new List<ConfigDataOldRegionCopyInfo>();

	protected const int BuddhaQuickChallengeDifficultyMax = 30;

	public override string GetName()
	{
		return "Buddha";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024yIb = _0024NrB()._0024urd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOldRegionBase = _0024NrB()._0024aQD<IGamePlayerCompOldRegionBase>("OldRegion");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_Buddha)
			{
				RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
				if (operationalActivityParms.Count != 0)
				{
					int p2 = operationalActivityParms.get_Item(0).P1;
					DateTime dateTime = m_compBasicBase._0024PUd();
					if (_0024SoB(p2, dateTime))
					{
						_0024toB(p2, p1._0024Gke(), dateTime);
					}
					_0024WoB(p2);
				}
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_Buddha)
			{
				RepeatedField<ActivityParam> operationalActivityParms = configDataOperationalActivityInfo.OperationalActivityParms;
				if (operationalActivityParms.Count != 0)
				{
					_0024xoB(operationalActivityParms.get_Item(0).P1);
				}
			}
		};
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			_0024soB();
		};
		_0024RoB();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024voB();
		m_compBattleBase._0024Kld(this);
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		_0024UoB();
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		_0024VoB();
		_0024woB();
	}

	protected void _0024ioB()
	{
		_0024soB();
	}

	protected void _0024IoB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() != OperationalActivityType.OperationalActivityType_Buddha)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
		if (operationalActivityParms.Count != 0)
		{
			int p2 = operationalActivityParms.get_Item(0).P1;
			DateTime dateTime = m_compBasicBase._0024PUd();
			if (_0024SoB(p2, dateTime))
			{
				_0024toB(p2, p1._0024Gke(), dateTime);
			}
			_0024WoB(p2);
		}
	}

	protected void _0024joB(ILBOperationalActivityBase p1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_Buddha)
		{
			RepeatedField<ActivityParam> operationalActivityParms = configDataOperationalActivityInfo.OperationalActivityParms;
			if (operationalActivityParms.Count != 0)
			{
				_0024xoB(operationalActivityParms.get_Item(0).P1);
			}
		}
	}

	public bool _0024LLD(int p1, int p2, out int p3)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p2);
		if (configDataBuddhaAffixInfo == null)
		{
			p3 = 3101;
			return false;
		}
		DateTime p4 = m_compBasicBase._0024PUd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024uLD(p1);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(p4))
		{
			p3 = 8001;
			return false;
		}
		if (configDataBuddhaAffixInfo.Price == 0)
		{
			p3 = 8003;
			return false;
		}
		List<int> list = _0024yIb._0024kVe(p1);
		if (list != null && list.Contains(p2))
		{
			p3 = 8004;
			return false;
		}
		if (_0024yIb._0024KVe(p1) < configDataBuddhaAffixInfo.Price)
		{
			p3 = 8002;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024mLD(int p1, int p2)
	{
		int num = _0024yIb._0024KVe(p1);
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p2);
		int p3 = num - configDataBuddhaAffixInfo.Price;
		_0024yIb._0024lVe(p1, p3);
		_0024yIb._0024JVe(p1, p2);
	}

	public bool _0024MLD(int p1, List<int> p2, List<int> p3, out int p4)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			p4 = 3101;
			return false;
		}
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId);
		if (configDataBuddhaCityInfo == null)
		{
			p4 = 8014;
			return false;
		}
		switch (configDataBuddhaCityInfo.Type)
		{
		case BuddhaType.BuddhaType_Activity:
		{
			DateTime p6 = m_compBasicBase._0024PUd();
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024uLD(configDataBuddhaAffixLevelInfo.BuddhaId);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(p6))
			{
				p4 = 8001;
				return false;
			}
			break;
		}
		case BuddhaType.BuddhaType_Normal:
		{
			int p5 = -1;
			foreach (KeyValuePair<int, ConfigDataOldRegionCopyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldRegionCopyInfo())
			{
				if (item.Value.TypeParam == configDataBuddhaAffixLevelInfo.BuddhaId)
				{
					p5 = item.Key;
					break;
				}
			}
			if (!m_compOldRegionBase._0024iJe(p5, out p4))
			{
				return false;
			}
			break;
		}
		}
		if (!m_compBasicBase._0024BJD(configDataBuddhaAffixLevelInfo.Energy))
		{
			p4 = 2005;
			return false;
		}
		switch (ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group).Type)
		{
		case BuddhaLevelType.BuddhaLevelType_Daily:
			if (_0024ULD(configDataBuddhaAffixLevelInfo.BuddhaId) != p1)
			{
				p4 = 8007;
				return false;
			}
			break;
		case BuddhaLevelType.BuddhaLevelType_Challenge:
		{
			int num = m_compBasicBase._0024wjD();
			int num2 = _0024rLD(configDataBuddhaAffixLevelInfo.Group);
			if (configDataBuddhaAffixLevelInfo.MinLevel > num && configDataBuddhaAffixLevelInfo.UnlockMaxScore > num2)
			{
				p4 = 8017;
				return false;
			}
			break;
		}
		}
		BuddhaLevelAffixSelector buddhaLevelAffixSelector = new BuddhaLevelAffixSelector(p1, _0024yIb._0024oVe(configDataBuddhaAffixLevelInfo.BuddhaId));
		foreach (int item2 in p2)
		{
			if (!buddhaLevelAffixSelector._0024BoB(item2, out p4))
			{
				return false;
			}
		}
		foreach (int item3 in p3)
		{
			if (!buddhaLevelAffixSelector._0024coB(item3, out p4))
			{
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p4 = 8946;
			return false;
		}
		p4 = 0;
		return true;
	}

	public void _0024nLD(int p1, List<int> p2, List<int> p3)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		m_compBattleBase._0024LKd(configDataBuddhaAffixLevelInfo.BattleType, p1);
		_0024yIb._0024iVe(p1, p2);
		_0024yIb._0024jVe(p1, p3);
	}

	public void _0024NLD(int p1, bool p2, BattleResultStatInfo p3, int p4)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (p2)
		{
			m_compBasicBase._0024DkD(-configDataBuddhaAffixLevelInfo.Energy, GameFunctionType.GameFunctionType_Buddha, p3: true, p1.ToString());
			m_compBasicBase._0024dkD(configDataBuddhaAffixLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_Buddha, p1.ToString());
			string text = m_compBasicBase._0024qkD();
			List<int> value = null;
			if (!p3.m_userId2FormationCharIds.TryGetValue(text, out value))
			{
				_0024qrB("Player:{0} LevelId:{1} OnBuddhaBattleFinish get formation character id list filed!", text, p1);
			}
			if (value != null && value.Count > 0)
			{
				foreach (int item in value)
				{
					m_compCharacterBase._0024unD(item, configDataBuddhaAffixLevelInfo.CharacterExp, GameFunctionType.GameFunctionType_Buddha);
				}
			}
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			List<int> list3 = _0024yIb._0024HVe(p1);
			List<int> list4 = _0024yIb._0024IVe(p1);
			if (list3 != null)
			{
				list.AddRange(list3);
			}
			if (list4 != null)
			{
				list2.AddRange(list4);
			}
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.BuddhaChallengeComplete, 7);
			objectGameEvent._0024iHb(0, p1);
			objectGameEvent._0024iHb(1, list);
			objectGameEvent._0024iHb(2, list2);
			objectGameEvent._0024iHb(3, p3.m_battleTurnCount);
			objectGameEvent._0024iHb(4, p3._0024rfb(m_compBasicBase._0024qkD()).Count);
			objectGameEvent._0024iHb(5, p4);
			objectGameEvent._0024iHb(6, configDataBuddhaAffixLevelInfo.BuddhaId);
			m_compEventPipeBase._0024StD(objectGameEvent);
			_0024koB(p1, p4);
		}
		m_compBattleBase._0024rKd();
	}

	public void _0024oLD(int p1, int p2)
	{
		int num = _0024yIb._0024KVe(p1);
		_0024yIb._0024lVe(p1, num + p2);
	}

	public void _0024OLD(int p1, int p2)
	{
		_0024yIb._0024lVe(p1, p2);
	}

	public void _0024pLD(int p1, int p2)
	{
		_0024yIb._0024FVe(p1, p2);
	}

	public int _0024PLD(int p1)
	{
		return _0024yIb._0024KVe(p1);
	}

	public BuddhaUnitInfo _0024qLD(int p1)
	{
		return _0024yIb._0024oVe(p1);
	}

	public BuddhaLevelInfo _0024QLD(int p1)
	{
		return _0024yIb._0024NVe(p1);
	}

	public int _0024rLD(int p1)
	{
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(p1);
		if (configDataBuddhaLevelGroupInfo == null)
		{
			return 0;
		}
		BuddhaUnitInfo buddhaUnitInfo = _0024yIb._0024oVe(configDataBuddhaLevelGroupInfo.BuddhaId);
		if (buddhaUnitInfo == null)
		{
			return 0;
		}
		if (!buddhaUnitInfo.LevelGroupId2Infos.ContainsKey(p1))
		{
			return 0;
		}
		return buddhaUnitInfo.LevelGroupId2Infos.get_Item(p1)._0024igb();
	}

	public int _0024RLD(int p1)
	{
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(p1);
		if (configDataBuddhaLevelGroupInfo == null)
		{
			return 0;
		}
		BuddhaUnitInfo buddhaUnitInfo = _0024yIb._0024oVe(configDataBuddhaLevelGroupInfo.BuddhaId);
		if (buddhaUnitInfo == null)
		{
			return 0;
		}
		if (!buddhaUnitInfo.LevelGroupId2Infos.ContainsKey(p1))
		{
			return 0;
		}
		return buddhaUnitInfo.LevelGroupId2Infos.get_Item(p1)._0024Igb();
	}

	public int _0024sLD(int p1)
	{
		return _0024yIb._0024gVe(p1);
	}

	public void _0024SLD(int p1, int p2)
	{
		_0024yIb._0024nVe(p1, p2);
	}

	protected OldRegionCopyBattleType _0024JoB(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (configDataBuddhaAffixLevelInfo == null || configDataBuddhaAffixLevelInfo.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
		{
			return OldRegionCopyBattleType.OldRegionCopyBattleType_None;
		}
		return configDataBuddhaAffixLevelInfo.CopyBattleType;
	}

	public bool _0024tLD(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_BuddhaQuickChallenge, out p2))
		{
			return false;
		}
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024JoB(p1);
		if (oldRegionCopyBattleType == OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			p2 = 8019;
			return false;
		}
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (!_0024uoB(configDataBuddhaAffixLevelInfo.BuddhaId))
		{
			p2 = 8022;
			return false;
		}
		BuddhaHighestInfo buddhaHighestInfo = _0024yIb._0024PVe(oldRegionCopyBattleType);
		if (buddhaHighestInfo == null)
		{
			p2 = 8020;
			return false;
		}
		bool flag = false;
		int num = _0024rLD(configDataBuddhaAffixLevelInfo.Group);
		if (num < buddhaHighestInfo.Difficulty && num < 30)
		{
			flag = true;
		}
		if (!_0024MoB(p1, buddhaHighestInfo.BattleAchievementIndexes))
		{
			flag = true;
		}
		if (!_0024noB(p1, buddhaHighestInfo.MissionIndexes))
		{
			flag = true;
		}
		if (!flag)
		{
			p2 = 8021;
			return false;
		}
		p2 = 0;
		return true;
	}

	public BuddhaHighestInfo _0024TLD(OldRegionCopyBattleType p1)
	{
		return _0024yIb._0024PVe(p1);
	}

	protected void _0024koB(int p1, int p2)
	{
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024JoB(p1);
		if (oldRegionCopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			BuddhaHighestInfo buddhaHighestInfo = _0024yIb._0024PVe(oldRegionCopyBattleType);
			if (buddhaHighestInfo == null || p2 > buddhaHighestInfo.Difficulty)
			{
				_0024yIb._0024qVe(oldRegionCopyBattleType, p2);
			}
			List<int> list = _0024KoB(p1);
			if (list.Count > 0)
			{
				_0024yIb._0024QVe(oldRegionCopyBattleType, list);
			}
			List<int> list2 = _0024loB(p1);
			if (list2.Count > 0)
			{
				_0024yIb._0024rVe(oldRegionCopyBattleType, list2);
			}
		}
	}

	protected List<int> _0024KoB(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataBuddhaAffixLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < configDataBattleSceneInfo.BattleAchievementIds.Count; i++)
		{
			int p2 = configDataBattleSceneInfo.BattleAchievementIds.get_Item(i);
			if (m_compBattleBase._0024yKd(p2))
			{
				list.Add(i);
			}
		}
		return list;
	}

	protected List<int> _0024loB(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId);
		if (configDataBuddhaCityInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < configDataBuddhaCityInfo.BuddhaTaskList.Count; i++)
		{
			int p2 = configDataBuddhaCityInfo.BuddhaTaskList.get_Item(i);
			if (m_compMissionBase._0024TyD(p2))
			{
				list.Add(i);
			}
		}
		return list;
	}

	protected List<int> _0024LoB(int p1, IEnumerable<int> p2)
	{
		if (!p2.Any())
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataBuddhaAffixLevelInfo.BattleSceneId);
		int count = configDataBattleSceneInfo.BattleAchievementIds.Count;
		foreach (int item in p2)
		{
			if (item < count)
			{
				list.Add(configDataBattleSceneInfo.BattleAchievementIds.get_Item(item));
			}
		}
		return list;
	}

	protected List<int> _0024moB(int p1, IEnumerable<int> p2)
	{
		if (!p2.Any())
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId);
		int count = configDataBuddhaCityInfo.BuddhaTaskList.Count;
		foreach (int item in p2)
		{
			if (item < count)
			{
				list.Add(configDataBuddhaCityInfo.BuddhaTaskList.get_Item(item));
			}
		}
		return list;
	}

	protected bool _0024MoB(int p1, IEnumerable<int> p2)
	{
		foreach (int item in _0024LoB(p1, p2))
		{
			if (!m_compBattleBase._0024yKd(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024noB(int p1, IEnumerable<int> p2)
	{
		foreach (int item in _0024moB(p1, p2))
		{
			if (!m_compMissionBase._0024TyD(item))
			{
				return false;
			}
		}
		return true;
	}

	public ILBOperationalActivityBase _0024uLD(int p1)
	{
		return m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_Buddha, (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024Fke().OperationalActivityParms;
			return operationalActivityParms != null && operationalActivityParms.Count > 0 && operationalActivityParms.get_Item(0).P1 == p1;
		});
	}

	public int _0024ULD(int p1)
	{
		return _0024yIb._0024MVe(p1);
	}

	public int _0024vLD(int p1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
		if (configDataBuddhaCityInfo == null)
		{
			return 0;
		}
		if (configDataBuddhaCityInfo.ChallengeGroups.Count > 0)
		{
			return configDataBuddhaCityInfo.ChallengeGroups.get_Item(0).ID;
		}
		return 0;
	}

	public int _0024VLD(int p1)
	{
		return _0024yIb._0024NVe(p1)?.Score ?? 0;
	}

	protected int _0024NoB(int p1, List<int> p2, List<int> p3)
	{
		int num = 0;
		foreach (int item in p3)
		{
			num += BuddhaHelper._0024AoB(p1, item);
		}
		return num;
	}

	public List<int> _0024wLD(int p1)
	{
		return _0024yIb._0024HVe(p1);
	}

	public List<int> _0024WLD(int p1)
	{
		return _0024yIb._0024IVe(p1);
	}

	private IEnumerable<int> _0024ooB(int p1)
	{
		BuddhaLevelInfo buddhaLevelInfo = _0024yIb._0024NVe(p1);
		if (buddhaLevelInfo == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		foreach (int curSelectedOurAffixId in buddhaLevelInfo.CurSelectedOurAffixIds)
		{
			if (_0024PoB(curSelectedOurAffixId))
			{
				ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(curSelectedOurAffixId);
				if (configDataBuddhaAffixInfo.Type == BuddhaAffixType.BuddhaAffixType_Buff)
				{
					list.AddRange(configDataBuddhaAffixInfo.ParamList);
				}
			}
		}
		foreach (int curSelectedEnemyAffixId in buddhaLevelInfo.CurSelectedEnemyAffixIds)
		{
			if (_0024PoB(curSelectedEnemyAffixId))
			{
				ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo2 = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(curSelectedEnemyAffixId);
				if (configDataBuddhaAffixInfo2.Type == BuddhaAffixType.BuddhaAffixType_Buff)
				{
					list.AddRange(configDataBuddhaAffixInfo2.ParamList);
				}
			}
		}
		return list;
	}

	private IEnumerable<int> _0024OoB(int p1)
	{
		BuddhaLevelInfo buddhaLevelInfo = _0024yIb._0024NVe(p1);
		if (buddhaLevelInfo == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		foreach (int curSelectedOurAffixId in buddhaLevelInfo.CurSelectedOurAffixIds)
		{
			if (_0024qoB(curSelectedOurAffixId))
			{
				ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(curSelectedOurAffixId);
				if (configDataBuddhaAffixInfo.Type == BuddhaAffixType.BuddhaAffixType_Buff)
				{
					list.AddRange(configDataBuddhaAffixInfo.ParamList);
				}
			}
		}
		foreach (int curSelectedEnemyAffixId in buddhaLevelInfo.CurSelectedEnemyAffixIds)
		{
			if (_0024qoB(curSelectedEnemyAffixId))
			{
				ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo2 = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(curSelectedEnemyAffixId);
				if (configDataBuddhaAffixInfo2.Type == BuddhaAffixType.BuddhaAffixType_Buff)
				{
					list.AddRange(configDataBuddhaAffixInfo2.ParamList);
				}
			}
		}
		int num = _0024NoB(p1, buddhaLevelInfo.CurSelectedOurAffixIds, buddhaLevelInfo.CurSelectedEnemyAffixIds) - 1;
		RepeatedField<int> difficultyScoreBattleAssistIds = buddhaLevelInfo.Config.DifficultyScoreBattleAssistIds;
		if (difficultyScoreBattleAssistIds.Count > 0 && difficultyScoreBattleAssistIds.Count > num && num >= 0)
		{
			list.Add(difficultyScoreBattleAssistIds.get_Item(num));
		}
		return list;
	}

	private IEnumerable<int> _0024poB(int p1)
	{
		BuddhaLevelInfo buddhaLevelInfo = _0024yIb._0024NVe(p1);
		if (buddhaLevelInfo == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		foreach (int curSelectedOurAffixId in buddhaLevelInfo.CurSelectedOurAffixIds)
		{
			ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(curSelectedOurAffixId);
			if (configDataBuddhaAffixInfo.Type == BuddhaAffixType.BuddhaAffixType_EventTrigger)
			{
				list.AddRange(configDataBuddhaAffixInfo.ParamList);
			}
		}
		foreach (int curSelectedEnemyAffixId in buddhaLevelInfo.CurSelectedEnemyAffixIds)
		{
			ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo2 = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(curSelectedEnemyAffixId);
			if (configDataBuddhaAffixInfo2.Type == BuddhaAffixType.BuddhaAffixType_EventTrigger)
			{
				list.AddRange(configDataBuddhaAffixInfo2.ParamList);
			}
		}
		return list;
	}

	protected bool _0024PoB(int p1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p1);
		if (configDataBuddhaAffixInfo == null)
		{
			return false;
		}
		if (configDataBuddhaAffixInfo.EffectTarget != BuddhaAffixEffectTarget.BuddhaAffixEffectTarget_Both)
		{
			return configDataBuddhaAffixInfo.EffectTarget == BuddhaAffixEffectTarget.BuddhaAffixEffectTarget_Side;
		}
		return true;
	}

	protected bool _0024qoB(int p1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p1);
		if (configDataBuddhaAffixInfo == null)
		{
			return false;
		}
		if (configDataBuddhaAffixInfo.EffectTarget != BuddhaAffixEffectTarget.BuddhaAffixEffectTarget_Both)
		{
			return configDataBuddhaAffixInfo.EffectTarget == BuddhaAffixEffectTarget.BuddhaAffixEffectTarget_Enemy;
		}
		return true;
	}

	protected ConfigDataBuddhaLevelGroupInfo _0024QoB(ConfigDataBuddhaCityInfo p1, DateTime p2, DateTime p3)
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024bNb(p2);
		foreach (ConfigDataBuddhaLevelGroupInfo dailyGroup in p1.DailyGroups)
		{
			DateTime dateTime2 = dateTime.AddDays(dailyGroup.DelayDaysFromStart - 1);
			DateTime dateTime3 = dateTime2.AddDays(dailyGroup.Duration);
			if (p3 > dateTime2 && p3 < dateTime3)
			{
				return dailyGroup;
			}
		}
		return null;
	}

	protected void _0024roB(int p1, int p2)
	{
		int num = _0024yIb._0024hVe(p1);
		_0024OrB("UpdateLevelHighestScoreIfGreater user:{0} level:{1} oldScore:{2} newScore:{3}", m_compBasicBase._0024qkD(), p1, num, p2);
		if (num < p2)
		{
			_0024yIb._0024GVe(p1, p2);
			ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
			if (configDataBuddhaAffixLevelInfo.LevelType == BuddhaLevelType.BuddhaLevelType_Challenge)
			{
				m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.BuddhaChallengeLevelGroupHighestScoreUp, configDataBuddhaAffixLevelInfo.Group, _0024RLD(configDataBuddhaAffixLevelInfo.Group)));
			}
		}
	}

	protected void _0024RoB()
	{
		if (_0024yIb._0024RVe())
		{
			return;
		}
		_0024yIb._0024pVe();
		foreach (KeyValuePair<int, BuddhaUnitInfo> item in _0024yIb._0024OVe())
		{
			if (ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(item.Key) == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, BuddhaLevelGroupInfo> levelGroupId2Info in item.Value.LevelGroupId2Infos)
			{
				foreach (KeyValuePair<int, BuddhaLevelInfo> levelId2Info in levelGroupId2Info.Value.LevelId2Infos)
				{
					_0024yIb._0024GVe(levelId2Info.Key, levelId2Info.Value.HighestDifficulty);
					if (_0024JoB(levelId2Info.Key) != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
					{
						_0024koB(levelId2Info.Key, levelId2Info.Value.HighestDifficulty);
					}
				}
			}
		}
		_0024yIb._0024sVe(p1: true);
	}

	private void _0024soB()
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = m_compOperationalActivityBase._0024VZD(OperationalActivityType.OperationalActivityType_Buddha);
		DateTime dateTime = m_compBasicBase._0024PUd();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (!item._0024ike(dateTime))
			{
				continue;
			}
			RepeatedField<ActivityParam> operationalActivityParms = item._0024Fke().OperationalActivityParms;
			if (operationalActivityParms.Count != 0)
			{
				int p = operationalActivityParms.get_Item(0).P1;
				if (_0024SoB(p, dateTime))
				{
					_0024toB(p, item._0024Gke(), dateTime);
				}
			}
		}
	}

	private bool _0024SoB(int p1, DateTime p2)
	{
		DateTime dateTime = _0024yIb._0024LVe(p1);
		return p2 >= dateTime;
	}

	private void _0024toB(int p1, DateTime p2, DateTime p3)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
		if (configDataBuddhaCityInfo != null)
		{
			ConfigDataBuddhaLevelGroupInfo p4 = _0024QoB(configDataBuddhaCityInfo, p2, p3);
			int num = _0024ToB(p4);
			if (num > 0)
			{
				DateTime p5 = UnnaturalTimeCalculator._0024bNb(p3).AddDays(1.0);
				_0024yIb._0024mVe(p1, p5);
				_0024yIb._0024nVe(p1, num);
			}
		}
	}

	private int _0024ToB(ConfigDataBuddhaLevelGroupInfo p1)
	{
		if (p1 == null)
		{
			return -1;
		}
		int num = m_compBasicBase._0024wjD();
		foreach (ConfigDataBuddhaAffixLevelInfo value in p1.LevelId2Infos.Values)
		{
			if (value.MinLevel <= num && num <= value.MaxLevel)
			{
				return value.ID;
			}
		}
		return -1;
	}

	private bool _0024uoB(int p1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
		if (configDataBuddhaCityInfo == null)
		{
			return false;
		}
		switch (configDataBuddhaCityInfo.Type)
		{
		case BuddhaType.BuddhaType_Activity:
		{
			DateTime p2 = m_compBasicBase._0024PUd();
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024uLD(p1);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(p2))
			{
				return true;
			}
			break;
		}
		case BuddhaType.BuddhaType_Normal:
			foreach (ConfigDataOldRegionCopyInfo item in _0024YIb)
			{
				if (item.TypeParam == p1)
				{
					return true;
				}
			}
			break;
		}
		return false;
	}

	private void _0024UoB()
	{
		DateTime dateTime = m_compBasicBase._0024PUd();
		foreach (KeyValuePair<int, ConfigDataOldRegionCopyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldRegionCopyInfo())
		{
			ConfigDataOldRegionCopyInfo value = item.Value;
			if (value.CopyType == OldRegionCopyType.OldRegionCopyType_Buddha)
			{
				int p;
				if (!value.IsOpen || value.EndTime <= dateTime)
				{
					_0024xoB(value.TypeParam);
				}
				else if (m_compOldRegionBase._0024iJe(value.ID, out p))
				{
					_0024YIb.Add(value);
					_0024WoB(value.TypeParam);
				}
				else
				{
					_0024zIb.Add(value);
				}
			}
		}
	}

	private void _0024voB()
	{
		m_compBasicBase._0024PUd();
		foreach (KeyValuePair<int, ConfigDataBuddhaCityInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaCityInfo())
		{
			ConfigDataBuddhaCityInfo value = item.Value;
			if (value.Type == BuddhaType.BuddhaType_Activity && _0024uLD(value.ID) == null)
			{
				_0024xoB(value.ID);
			}
		}
	}

	private void _0024VoB()
	{
		DateTime dateTime = m_compBasicBase._0024PUd();
		List<ConfigDataOldRegionCopyInfo> list = new List<ConfigDataOldRegionCopyInfo>();
		foreach (ConfigDataOldRegionCopyInfo item in _0024YIb)
		{
			if (item.EndTime <= dateTime)
			{
				_0024xoB(item.TypeParam);
				list.Add(item);
			}
		}
		foreach (ConfigDataOldRegionCopyInfo item2 in list)
		{
			_0024YIb.Remove(item2);
		}
	}

	private void _0024woB()
	{
		m_compBasicBase._0024PUd();
		List<ConfigDataOldRegionCopyInfo> list = new List<ConfigDataOldRegionCopyInfo>();
		foreach (ConfigDataOldRegionCopyInfo item in _0024zIb)
		{
			if (m_compOldRegionBase._0024iJe(item.ID, out var _))
			{
				_0024YIb.Add(item);
				list.Add(item);
				_0024WoB(item.TypeParam);
			}
		}
		foreach (ConfigDataOldRegionCopyInfo item2 in list)
		{
			_0024zIb.Remove(item2);
		}
	}

	private void _0024WoB(int p1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
		if (configDataBuddhaCityInfo == null)
		{
			return;
		}
		foreach (int buddhaTask in configDataBuddhaCityInfo.BuddhaTaskList)
		{
			m_compMissionBase._0024VYD(buddhaTask, out var _, out var _);
		}
	}

	private void _0024xoB(int p1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
		if (configDataBuddhaCityInfo == null)
		{
			return;
		}
		foreach (int buddhaTask in configDataBuddhaCityInfo.BuddhaTaskList)
		{
			m_compMissionBase._0024jIe(buddhaTask);
		}
	}

	private IEnumerable<BattleType> _0024xLD()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_BuddhaChallenge,
			BattleType.BattleType_BuddhaDaily
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xLD
		return this._0024xLD();
	}

	private bool _0024XLD(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XLD
		return this._0024XLD(p1, out p2);
	}

	private IEnumerable<int> _0024yLD(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yLD
		return this._0024yLD(p1);
	}

	private BattleBase _0024YLD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YLD
		return this._0024YLD(p1, p2);
	}

	private void _0024zLD(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zLD
		this._0024zLD(p1);
	}

	private void _0024ZLD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZLD
		this._0024ZLD(p1, out p2);
	}

	private BattleCamp _0024amD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $amD
		return this._0024amD(p1);
	}

	private bool _0024AmD(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AmD
		return this._0024AmD(p1);
	}

	private bool _0024bmD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bmD
		return this._0024bmD(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024BmD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BmD
		this._0024BmD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024cmD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		int[] array = m_compBattleBase._0024lKd();
		if (array.Length != 0)
		{
			int p5 = array[0];
			ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p5);
			if (configDataBuddhaAffixLevelInfo != null)
			{
				p3 = configDataBuddhaAffixLevelInfo.BattleSceneId;
			}
		}
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cmD
		this._0024cmD(p1, ref p2, ref p3, p4);
	}

	private void _0024CmD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CmD
		this._0024CmD(p1, p2, ref p3, ref p4);
	}

	private void _0024dmD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		int p5 = m_compBattleBase._0024KKd(0);
		p3.AddRange(_0024ooB(p5));
		p4.AddRange(_0024OoB(p5));
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dmD
		this._0024dmD(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024DmD(BattleType p1)
	{
		int[] array = m_compBattleBase._0024lKd();
		if (array == null || array.Length == 0)
		{
			_0024qrB("BattleType:{0} Params Error!", p1);
			return EnumerableEmptyRefs.EmptyInts;
		}
		int p2 = array[0];
		return _0024poB(p2);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DmD
		return this._0024DmD(p1);
	}
}

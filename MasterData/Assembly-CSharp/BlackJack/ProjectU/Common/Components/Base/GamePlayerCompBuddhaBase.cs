using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBuddhaBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompBuddhaBase, IGamePlayerComp, IGamePlayerBuddhaBase, ICustomizedProviderForBattle
{
	private IBuddhaDataContainerBase _0024AIb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompOldRegionBase m_compOldRegionBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private readonly List<ConfigDataOldRegionCopyInfo> _0024bIb = new List<ConfigDataOldRegionCopyInfo>();

	private readonly List<ConfigDataOldRegionCopyInfo> _0024BIb = new List<ConfigDataOldRegionCopyInfo>();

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
		_0024AIb = _0024fQB()._0024sqd();
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOldRegionBase = _0024fQB()._0024ypD<IGamePlayerCompOldRegionBase>("OldRegion");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_Buddha)
			{
				RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024QIe().OperationalActivityParms;
				if (operationalActivityParms.Count != 0)
				{
					int p = operationalActivityParms.get_Item(0).P1;
					DateTime dateTime = m_compBasicBase._0024NTd();
					if (_0024kNB(p, dateTime))
					{
						_0024KNB(p, iLBOperationalActivityBase._0024RIe(), dateTime);
					}
					_0024oNB(p);
				}
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_Buddha)
			{
				RepeatedField<ActivityParam> operationalActivityParms = configDataOperationalActivityInfo.OperationalActivityParms;
				if (operationalActivityParms.Count != 0)
				{
					_0024ONB(operationalActivityParms.get_Item(0).P1);
				}
			}
		};
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			_0024JNB();
		};
		_0024jNB();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024MNB();
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		_0024mNB();
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		_0024nNB();
		_0024NNB();
	}

	protected void _0024ZnB()
	{
		_0024JNB();
	}

	protected void _0024aNB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() != OperationalActivityType.OperationalActivityType_Buddha)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024QIe().OperationalActivityParms;
		if (operationalActivityParms.Count != 0)
		{
			int p = operationalActivityParms.get_Item(0).P1;
			DateTime dateTime = m_compBasicBase._0024NTd();
			if (_0024kNB(p, dateTime))
			{
				_0024KNB(p, _1._0024RIe(), dateTime);
			}
			_0024oNB(p);
		}
	}

	protected void _0024ANB(ILBOperationalActivityBase _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = _1._0024QIe();
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_Buddha)
		{
			RepeatedField<ActivityParam> operationalActivityParms = configDataOperationalActivityInfo.OperationalActivityParms;
			if (operationalActivityParms.Count != 0)
			{
				_0024ONB(operationalActivityParms.get_Item(0).P1);
			}
		}
	}

	public bool _0024JKD(int _1, int _1, out int _1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		if (configDataBuddhaAffixInfo == null)
		{
			_1 = 3101;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024sKD(_1);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(dateTime))
		{
			_1 = 8001;
			return false;
		}
		if (configDataBuddhaAffixInfo.Price == 0)
		{
			_1 = 8003;
			return false;
		}
		List<int> list = _0024AIb._0024vue(_1);
		if (list != null && list.Contains(_1))
		{
			_1 = 8004;
			return false;
		}
		if (_0024AIb._0024Vue(_1) < configDataBuddhaAffixInfo.Price)
		{
			_1 = 8002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024kKD(int _1, int _1)
	{
		int num = _0024AIb._0024Vue(_1);
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		int num2 = num - configDataBuddhaAffixInfo.Price;
		_0024AIb._0024wue(_1, num2);
		_0024AIb._0024Uue(_1, _1);
	}

	public bool _0024KKD(int _1, List<int> _1, List<int> _1, out int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			_1 = 3101;
			return false;
		}
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId);
		if (configDataBuddhaCityInfo == null)
		{
			_1 = 8014;
			return false;
		}
		switch (configDataBuddhaCityInfo.Type)
		{
		case BuddhaType.BuddhaType_Activity:
		{
			DateTime dateTime = m_compBasicBase._0024NTd();
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024sKD(configDataBuddhaAffixLevelInfo.BuddhaId);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(dateTime))
			{
				_1 = 8001;
				return false;
			}
			break;
		}
		case BuddhaType.BuddhaType_Normal:
		{
			int num = -1;
			foreach (KeyValuePair<int, ConfigDataOldRegionCopyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldRegionCopyInfo())
			{
				if (item.Value.TypeParam == configDataBuddhaAffixLevelInfo.BuddhaId)
				{
					num = item.Key;
					break;
				}
			}
			if (!m_compOldRegionBase._0024tie(num, out _1))
			{
				return false;
			}
			break;
		}
		}
		if (!m_compBasicBase._0024ZiD(configDataBuddhaAffixLevelInfo.Energy))
		{
			_1 = 2005;
			return false;
		}
		switch (ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group).Type)
		{
		case BuddhaLevelType.BuddhaLevelType_Daily:
			if (_0024SKD(configDataBuddhaAffixLevelInfo.BuddhaId) != _1)
			{
				_1 = 8007;
				return false;
			}
			break;
		case BuddhaLevelType.BuddhaLevelType_Challenge:
		{
			int num2 = m_compBasicBase._0024uiD();
			int num3 = _0024pKD(configDataBuddhaAffixLevelInfo.Group);
			if (configDataBuddhaAffixLevelInfo.MinLevel > num2 && configDataBuddhaAffixLevelInfo.UnlockMaxScore > num3)
			{
				_1 = 8017;
				return false;
			}
			break;
		}
		}
		BuddhaLevelAffixSelector buddhaLevelAffixSelector = new BuddhaLevelAffixSelector(_1, _0024AIb._0024zue(configDataBuddhaAffixLevelInfo.BuddhaId));
		foreach (int item2 in _1)
		{
			if (!buddhaLevelAffixSelector._0024tnB(item2, out _1))
			{
				return false;
			}
		}
		foreach (int item3 in _1)
		{
			if (!buddhaLevelAffixSelector._0024TnB(item3, out _1))
			{
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024lKD(int _1, List<int> _1, List<int> _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		m_compBattleBase._0024JJd(configDataBuddhaAffixLevelInfo.BattleType, _1);
		_0024AIb._0024tue(_1, _1);
		_0024AIb._0024uue(_1, _1);
	}

	public void _0024LKD(int _1, bool _1, BattleResultStatInfo _1, int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		if (_1)
		{
			m_compBasicBase._0024BjD(-configDataBuddhaAffixLevelInfo.Energy, GameFunctionType.GameFunctionType_Buddha, _1: true, _1.ToString());
			m_compBasicBase._0024bjD(configDataBuddhaAffixLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_Buddha, _1.ToString());
			string text = m_compBasicBase._0024ojD();
			List<int> value = null;
			if (!_1.m_userId2FormationCharIds.TryGetValue(text, out value))
			{
				_0024HQB("Player:{0} LevelId:{1} OnBuddhaBattleFinish get formation character id list filed!", text, _1);
			}
			if (value != null && value.Count > 0)
			{
				foreach (int item in value)
				{
					m_compCharacterBase._0024smD(item, configDataBuddhaAffixLevelInfo.CharacterExp, GameFunctionType.GameFunctionType_Buddha);
				}
			}
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			List<int> list3 = _0024AIb._0024Sue(_1);
			List<int> list4 = _0024AIb._0024Tue(_1);
			if (list3 != null)
			{
				list.AddRange(list3);
			}
			if (list4 != null)
			{
				list2.AddRange(list4);
			}
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.BuddhaChallengeComplete, 7);
			objectGameEvent._0024chb(0, _1);
			objectGameEvent._0024chb(1, list);
			objectGameEvent._0024chb(2, list2);
			objectGameEvent._0024chb(3, _1.m_battleTurnCount);
			objectGameEvent._0024chb(4, _1._0024lEb(m_compBasicBase._0024ojD()).Count);
			objectGameEvent._0024chb(5, _1);
			objectGameEvent._0024chb(6, configDataBuddhaAffixLevelInfo.BuddhaId);
			m_compEventPipeBase._0024QsD(objectGameEvent);
			_0024BNB(_1, _1);
		}
		m_compBattleBase._0024pJd();
	}

	public void _0024mKD(int _1, int _1)
	{
		int num = _0024AIb._0024Vue(_1);
		_0024AIb._0024wue(_1, num + _1);
	}

	public void _0024MKD(int _1, int _1)
	{
		_0024AIb._0024wue(_1, _1);
	}

	public void _0024nKD(int _1, int _1)
	{
		_0024AIb._0024Que(_1, _1);
	}

	public int _0024NKD(int _1)
	{
		return _0024AIb._0024Vue(_1);
	}

	public BuddhaUnitInfo _0024oKD(int _1)
	{
		return _0024AIb._0024zue(_1);
	}

	public BuddhaLevelInfo _0024OKD(int _1)
	{
		return _0024AIb._0024Yue(_1);
	}

	public int _0024pKD(int _1)
	{
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(_1);
		if (configDataBuddhaLevelGroupInfo == null)
		{
			return 0;
		}
		BuddhaUnitInfo buddhaUnitInfo = _0024AIb._0024zue(configDataBuddhaLevelGroupInfo.BuddhaId);
		if (buddhaUnitInfo == null)
		{
			return 0;
		}
		if (!buddhaUnitInfo.LevelGroupId2Infos.ContainsKey(_1))
		{
			return 0;
		}
		return buddhaUnitInfo.LevelGroupId2Infos.get_Item(_1)._0024cFb();
	}

	public int _0024PKD(int _1)
	{
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(_1);
		if (configDataBuddhaLevelGroupInfo == null)
		{
			return 0;
		}
		BuddhaUnitInfo buddhaUnitInfo = _0024AIb._0024zue(configDataBuddhaLevelGroupInfo.BuddhaId);
		if (buddhaUnitInfo == null)
		{
			return 0;
		}
		if (!buddhaUnitInfo.LevelGroupId2Infos.ContainsKey(_1))
		{
			return 0;
		}
		return buddhaUnitInfo.LevelGroupId2Infos.get_Item(_1)._0024CFb();
	}

	public int _0024qKD(int _1)
	{
		return _0024AIb._0024rue(_1);
	}

	public void _0024QKD(int _1, int _1)
	{
		_0024AIb._0024yue(_1, _1);
	}

	protected OldRegionCopyBattleType _0024bNB(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		if (configDataBuddhaAffixLevelInfo == null || configDataBuddhaAffixLevelInfo.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
		{
			return OldRegionCopyBattleType.OldRegionCopyBattleType_None;
		}
		return configDataBuddhaAffixLevelInfo.CopyBattleType;
	}

	public bool _0024rKD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_BuddhaQuickChallenge, out _1))
		{
			return false;
		}
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024bNB(_1);
		if (oldRegionCopyBattleType == OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			_1 = 8019;
			return false;
		}
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		if (!_0024LNB(configDataBuddhaAffixLevelInfo.BuddhaId))
		{
			_1 = 8022;
			return false;
		}
		BuddhaHighestInfo buddhaHighestInfo = _0024AIb._0024AUe(oldRegionCopyBattleType);
		if (buddhaHighestInfo == null)
		{
			_1 = 8020;
			return false;
		}
		bool flag = false;
		int num = _0024pKD(configDataBuddhaAffixLevelInfo.Group);
		if (num < buddhaHighestInfo.Difficulty && num < 30)
		{
			flag = true;
		}
		if (!_0024eNB(_1, buddhaHighestInfo.BattleAchievementIndexes))
		{
			flag = true;
		}
		if (!_0024ENB(_1, buddhaHighestInfo.MissionIndexes))
		{
			flag = true;
		}
		if (!flag)
		{
			_1 = 8021;
			return false;
		}
		_1 = 0;
		return true;
	}

	public BuddhaHighestInfo _0024RKD(OldRegionCopyBattleType _1)
	{
		return _0024AIb._0024AUe(_1);
	}

	protected void _0024BNB(int _1, int _1)
	{
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024bNB(_1);
		if (oldRegionCopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			BuddhaHighestInfo buddhaHighestInfo = _0024AIb._0024AUe(oldRegionCopyBattleType);
			if (buddhaHighestInfo == null || _1 > buddhaHighestInfo.Difficulty)
			{
				_0024AIb._0024bUe(oldRegionCopyBattleType, _1);
			}
			List<int> list = _0024cNB(_1);
			if (list.Count > 0)
			{
				_0024AIb._0024BUe(oldRegionCopyBattleType, list);
			}
			List<int> list2 = _0024CNB(_1);
			if (list2.Count > 0)
			{
				_0024AIb._0024cUe(oldRegionCopyBattleType, list2);
			}
		}
	}

	protected List<int> _0024cNB(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataBuddhaAffixLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < configDataBattleSceneInfo.BattleAchievementIds.Count; i++)
		{
			int num = configDataBattleSceneInfo.BattleAchievementIds.get_Item(i);
			if (m_compBattleBase._0024wJd(num))
			{
				list.Add(i);
			}
		}
		return list;
	}

	protected List<int> _0024CNB(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId);
		if (configDataBuddhaCityInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < configDataBuddhaCityInfo.BuddhaTaskList.Count; i++)
		{
			int num = configDataBuddhaCityInfo.BuddhaTaskList.get_Item(i);
			if (m_compMissionBase._0024RxD(num))
			{
				list.Add(i);
			}
		}
		return list;
	}

	protected List<int> _0024dNB(int _1, IEnumerable<int> _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataBuddhaAffixLevelInfo.BattleSceneId);
		int count = configDataBattleSceneInfo.BattleAchievementIds.Count;
		foreach (int item in _1)
		{
			if (item < count)
			{
				list.Add(configDataBattleSceneInfo.BattleAchievementIds.get_Item(item));
			}
		}
		return list;
	}

	protected List<int> _0024DNB(int _1, IEnumerable<int> _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId);
		int count = configDataBuddhaCityInfo.BuddhaTaskList.Count;
		foreach (int item in _1)
		{
			if (item < count)
			{
				list.Add(configDataBuddhaCityInfo.BuddhaTaskList.get_Item(item));
			}
		}
		return list;
	}

	protected bool _0024eNB(int _1, IEnumerable<int> _1)
	{
		foreach (int item in _0024dNB(_1, _1))
		{
			if (!m_compBattleBase._0024wJd(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024ENB(int _1, IEnumerable<int> _1)
	{
		foreach (int item in _0024DNB(_1, _1))
		{
			if (!m_compMissionBase._0024RxD(item))
			{
				return false;
			}
		}
		return true;
	}

	public ILBOperationalActivityBase _0024sKD(int _1)
	{
		return m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_Buddha, (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024QIe().OperationalActivityParms;
			return operationalActivityParms != null && operationalActivityParms.Count > 0 && operationalActivityParms.get_Item(0).P1 == _1;
		});
	}

	public int _0024SKD(int _1)
	{
		return _0024AIb._0024Xue(_1);
	}

	public int _0024tKD(int _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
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

	public int _0024TKD(int _1)
	{
		return _0024AIb._0024Yue(_1)?.Score ?? 0;
	}

	protected int _0024fNB(int _1, List<int> _1, List<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			num += BuddhaHelper._0024snB(_1, item);
		}
		return num;
	}

	public List<int> _0024uKD(int _1)
	{
		return _0024AIb._0024Sue(_1);
	}

	public List<int> _0024UKD(int _1)
	{
		return _0024AIb._0024Tue(_1);
	}

	private IEnumerable<int> _0024FNB(int _1)
	{
		BuddhaLevelInfo buddhaLevelInfo = _0024AIb._0024Yue(_1);
		if (buddhaLevelInfo == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		foreach (int curSelectedOurAffixId in buddhaLevelInfo.CurSelectedOurAffixIds)
		{
			if (_0024hNB(curSelectedOurAffixId))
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
			if (_0024hNB(curSelectedEnemyAffixId))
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

	private IEnumerable<int> _0024gNB(int _1)
	{
		BuddhaLevelInfo buddhaLevelInfo = _0024AIb._0024Yue(_1);
		if (buddhaLevelInfo == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		foreach (int curSelectedOurAffixId in buddhaLevelInfo.CurSelectedOurAffixIds)
		{
			if (_0024HNB(curSelectedOurAffixId))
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
			if (_0024HNB(curSelectedEnemyAffixId))
			{
				ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo2 = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(curSelectedEnemyAffixId);
				if (configDataBuddhaAffixInfo2.Type == BuddhaAffixType.BuddhaAffixType_Buff)
				{
					list.AddRange(configDataBuddhaAffixInfo2.ParamList);
				}
			}
		}
		int num = _0024fNB(_1, buddhaLevelInfo.CurSelectedOurAffixIds, buddhaLevelInfo.CurSelectedEnemyAffixIds) - 1;
		RepeatedField<int> difficultyScoreBattleAssistIds = buddhaLevelInfo.Config.DifficultyScoreBattleAssistIds;
		if (difficultyScoreBattleAssistIds.Count > 0 && difficultyScoreBattleAssistIds.Count > num && num >= 0)
		{
			list.Add(difficultyScoreBattleAssistIds.get_Item(num));
		}
		return list;
	}

	private IEnumerable<int> _0024GNB(int _1)
	{
		BuddhaLevelInfo buddhaLevelInfo = _0024AIb._0024Yue(_1);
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

	protected bool _0024hNB(int _1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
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

	protected bool _0024HNB(int _1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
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

	protected ConfigDataBuddhaLevelGroupInfo _0024iNB(ConfigDataBuddhaCityInfo _1, DateTime _1, DateTime _1)
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024vMb(_1);
		foreach (ConfigDataBuddhaLevelGroupInfo dailyGroup in _1.DailyGroups)
		{
			DateTime dateTime2 = dateTime.AddDays(dailyGroup.DelayDaysFromStart - 1);
			DateTime dateTime3 = dateTime2.AddDays(dailyGroup.Duration);
			if (_1 > dateTime2 && _1 < dateTime3)
			{
				return dailyGroup;
			}
		}
		return null;
	}

	protected void _0024INB(int _1, int _1)
	{
		int num = _0024AIb._0024sue(_1);
		_0024gQB("UpdateLevelHighestScoreIfGreater user:{0} level:{1} oldScore:{2} newScore:{3}", m_compBasicBase._0024ojD(), _1, num, _1);
		if (num < _1)
		{
			_0024AIb._0024Rue(_1, _1);
			ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
			if (configDataBuddhaAffixLevelInfo.LevelType == BuddhaLevelType.BuddhaLevelType_Challenge)
			{
				m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.BuddhaChallengeLevelGroupHighestScoreUp, configDataBuddhaAffixLevelInfo.Group, _0024PKD(configDataBuddhaAffixLevelInfo.Group)));
			}
		}
	}

	protected void _0024jNB()
	{
		if (_0024AIb._0024CUe())
		{
			return;
		}
		_0024AIb._0024aUe();
		foreach (KeyValuePair<int, BuddhaUnitInfo> item in _0024AIb._0024Zue())
		{
			if (ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(item.Key) == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, BuddhaLevelGroupInfo> levelGroupId2Info in item.Value.LevelGroupId2Infos)
			{
				foreach (KeyValuePair<int, BuddhaLevelInfo> levelId2Info in levelGroupId2Info.Value.LevelId2Infos)
				{
					_0024AIb._0024Rue(levelId2Info.Key, levelId2Info.Value.HighestDifficulty);
					if (_0024bNB(levelId2Info.Key) != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
					{
						_0024BNB(levelId2Info.Key, levelId2Info.Value.HighestDifficulty);
					}
				}
			}
		}
		_0024AIb._0024dUe(_1: true);
	}

	private void _0024JNB()
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = m_compOperationalActivityBase._0024TYD(OperationalActivityType.OperationalActivityType_Buddha);
		DateTime dateTime = m_compBasicBase._0024NTd();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (!item._0024tIe(dateTime))
			{
				continue;
			}
			RepeatedField<ActivityParam> operationalActivityParms = item._0024QIe().OperationalActivityParms;
			if (operationalActivityParms.Count != 0)
			{
				int p = operationalActivityParms.get_Item(0).P1;
				if (_0024kNB(p, dateTime))
				{
					_0024KNB(p, item._0024RIe(), dateTime);
				}
			}
		}
	}

	private bool _0024kNB(int _1, DateTime _1)
	{
		DateTime dateTime = _0024AIb._0024Wue(_1);
		return _1 >= dateTime;
	}

	private void _0024KNB(int _1, DateTime _1, DateTime _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo != null)
		{
			ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = _0024iNB(configDataBuddhaCityInfo, _1, _1);
			int num = _0024lNB(configDataBuddhaLevelGroupInfo);
			if (num > 0)
			{
				DateTime dateTime = UnnaturalTimeCalculator._0024vMb(_1).AddDays(1.0);
				_0024AIb._0024xue(_1, dateTime);
				_0024AIb._0024yue(_1, num);
			}
		}
	}

	private int _0024lNB(ConfigDataBuddhaLevelGroupInfo _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		int num = m_compBasicBase._0024uiD();
		foreach (ConfigDataBuddhaAffixLevelInfo value in _1.LevelId2Infos.Values)
		{
			if (value.MinLevel <= num && num <= value.MaxLevel)
			{
				return value.ID;
			}
		}
		return -1;
	}

	private bool _0024LNB(int _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo == null)
		{
			return false;
		}
		switch (configDataBuddhaCityInfo.Type)
		{
		case BuddhaType.BuddhaType_Activity:
		{
			DateTime dateTime = m_compBasicBase._0024NTd();
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024sKD(_1);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024tIe(dateTime))
			{
				return true;
			}
			break;
		}
		case BuddhaType.BuddhaType_Normal:
			foreach (ConfigDataOldRegionCopyInfo item in _0024bIb)
			{
				if (item.TypeParam == _1)
				{
					return true;
				}
			}
			break;
		}
		return false;
	}

	private void _0024mNB()
	{
		DateTime dateTime = m_compBasicBase._0024NTd();
		foreach (KeyValuePair<int, ConfigDataOldRegionCopyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldRegionCopyInfo())
		{
			ConfigDataOldRegionCopyInfo value = item.Value;
			if (value.CopyType == OldRegionCopyType.OldRegionCopyType_Buddha)
			{
				int ;
				if (!value.IsOpen || value.EndTime <= dateTime)
				{
					_0024ONB(value.TypeParam);
				}
				else if (m_compOldRegionBase._0024tie(value.ID, out ))
				{
					_0024bIb.Add(value);
					_0024oNB(value.TypeParam);
				}
				else
				{
					_0024BIb.Add(value);
				}
			}
		}
	}

	private void _0024MNB()
	{
		m_compBasicBase._0024NTd();
		foreach (KeyValuePair<int, ConfigDataBuddhaCityInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaCityInfo())
		{
			ConfigDataBuddhaCityInfo value = item.Value;
			if (value.Type == BuddhaType.BuddhaType_Activity && _0024sKD(value.ID) == null)
			{
				_0024ONB(value.ID);
			}
		}
	}

	private void _0024nNB()
	{
		DateTime dateTime = m_compBasicBase._0024NTd();
		List<ConfigDataOldRegionCopyInfo> list = new List<ConfigDataOldRegionCopyInfo>();
		foreach (ConfigDataOldRegionCopyInfo item in _0024bIb)
		{
			if (item.EndTime <= dateTime)
			{
				_0024ONB(item.TypeParam);
				list.Add(item);
			}
		}
		foreach (ConfigDataOldRegionCopyInfo item2 in list)
		{
			_0024bIb.Remove(item2);
		}
	}

	private void _0024NNB()
	{
		m_compBasicBase._0024NTd();
		List<ConfigDataOldRegionCopyInfo> list = new List<ConfigDataOldRegionCopyInfo>();
		foreach (ConfigDataOldRegionCopyInfo item in _0024BIb)
		{
			if (m_compOldRegionBase._0024tie(item.ID, out var _))
			{
				_0024bIb.Add(item);
				list.Add(item);
				_0024oNB(item.TypeParam);
			}
		}
		foreach (ConfigDataOldRegionCopyInfo item2 in list)
		{
			_0024BIb.Remove(item2);
		}
	}

	private void _0024oNB(int _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo == null)
		{
			return;
		}
		foreach (int buddhaTask in configDataBuddhaCityInfo.BuddhaTaskList)
		{
			m_compMissionBase._0024TXD(buddhaTask, out var _, out var _);
		}
	}

	private void _0024ONB(int _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo == null)
		{
			return;
		}
		foreach (int buddhaTask in configDataBuddhaCityInfo.BuddhaTaskList)
		{
			m_compMissionBase._0024uhe(buddhaTask);
		}
	}

	private IEnumerable<BattleType> _0024vKD()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_BuddhaChallenge,
			BattleType.BattleType_BuddhaDaily
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vKD
		return this._0024vKD();
	}

	private bool _0024VKD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VKD
		return this._0024VKD(_1, out _1);
	}

	private IEnumerable<int> _0024wKD(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wKD
		return this._0024wKD(_1);
	}

	private BattleBase _0024WKD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WKD
		return this._0024WKD(_1, _1);
	}

	private void _0024xKD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xKD
		this._0024xKD(_1);
	}

	private void _0024XKD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XKD
		this._0024XKD(_1, out _1);
	}

	private BattleCamp _0024yKD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yKD
		return this._0024yKD(_1);
	}

	private bool _0024YKD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YKD
		return this._0024YKD(_1);
	}

	private bool _0024zKD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zKD
		return this._0024zKD(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024ZKD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZKD
		this._0024ZKD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024alD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		int[] array = m_compBattleBase._0024jJd();
		if (array.Length != 0)
		{
			int num = array[0];
			ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(num);
			if (configDataBuddhaAffixLevelInfo != null)
			{
				_1 = configDataBuddhaAffixLevelInfo.BattleSceneId;
			}
		}
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $alD
		this._0024alD(_1, ref _1, ref _1, _1);
	}

	private void _0024AlD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AlD
		this._0024AlD(_1, _1, ref _1, ref _1);
	}

	private void _0024blD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024IJd(0);
		_1.AddRange(_0024FNB(num));
		_1.AddRange(_0024gNB(num));
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $blD
		this._0024blD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024BlD(BattleType _1)
	{
		int[] array = m_compBattleBase._0024jJd();
		if (array == null || array.Length == 0)
		{
			_0024HQB("BattleType:{0} Params Error!", _1);
			return EnumerableEmptyRefs.EmptyInts;
		}
		int num = array[0];
		return _0024GNB(num);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BlD
		return this._0024BlD(_1);
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBuddhaBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompBuddhaBase, IGamePlayerComp, IGamePlayerBuddhaBase, ICustomizedProviderForBattle
{
	private IBuddhaDataContainerBase _0024bGb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompOldRegionBase m_compOldRegionBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private readonly List<ConfigDataOldRegionCopyInfo> _0024BGb = new List<ConfigDataOldRegionCopyInfo>();

	private readonly List<ConfigDataOldRegionCopyInfo> _0024cGb = new List<ConfigDataOldRegionCopyInfo>();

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
		_0024bGb = _0024kPB()._0024pLd();
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOldRegionBase = _0024kPB()._0024ikD<IGamePlayerCompOldRegionBase>("OldRegion");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_Buddha)
			{
				RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024ECe().OperationalActivityParms;
				if (operationalActivityParms.Count != 0)
				{
					int p = operationalActivityParms.get_Item(0).P1;
					DateTime dateTime = m_compBasicBase._0024Jpd();
					if (_0024lMB(p, dateTime))
					{
						_0024LMB(p, iLBOperationalActivityBase._0024FCe(), dateTime);
					}
					_0024pMB(p);
				}
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_Buddha)
			{
				RepeatedField<ActivityParam> operationalActivityParms = configDataOperationalActivityInfo.OperationalActivityParms;
				if (operationalActivityParms.Count != 0)
				{
					_0024PMB(operationalActivityParms.get_Item(0).P1);
				}
			}
		};
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			_0024KMB();
		};
		_0024kMB();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024NMB();
		m_compBattleBase._0024gFd(this);
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		_0024nMB();
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		_0024oMB();
		_0024OMB();
	}

	protected void _0024AMB()
	{
		_0024KMB();
	}

	protected void _0024bMB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() != OperationalActivityType.OperationalActivityType_Buddha)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024ECe().OperationalActivityParms;
		if (operationalActivityParms.Count != 0)
		{
			int p = operationalActivityParms.get_Item(0).P1;
			DateTime dateTime = m_compBasicBase._0024Jpd();
			if (_0024lMB(p, dateTime))
			{
				_0024LMB(p, _1._0024FCe(), dateTime);
			}
			_0024pMB(p);
		}
	}

	protected void _0024BMB(ILBOperationalActivityBase _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = _1._0024ECe();
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_Buddha)
		{
			RepeatedField<ActivityParam> operationalActivityParms = configDataOperationalActivityInfo.OperationalActivityParms;
			if (operationalActivityParms.Count != 0)
			{
				_0024PMB(operationalActivityParms.get_Item(0).P1);
			}
		}
	}

	public bool _0024lFD(int _1, int _1, out int _1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		if (configDataBuddhaAffixInfo == null)
		{
			_1 = 3101;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024TFD(_1);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(dateTime))
		{
			_1 = 8001;
			return false;
		}
		if (configDataBuddhaAffixInfo.Price == 0)
		{
			_1 = 8003;
			return false;
		}
		List<int> list = _0024bGb._0024boe(_1);
		if (list != null && list.Contains(_1))
		{
			_1 = 8004;
			return false;
		}
		if (_0024bGb._0024Boe(_1) < configDataBuddhaAffixInfo.Price)
		{
			_1 = 8002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024LFD(int _1, int _1)
	{
		int num = _0024bGb._0024Boe(_1);
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		int num2 = num - configDataBuddhaAffixInfo.Price;
		_0024bGb._0024coe(_1, num2);
		_0024bGb._0024Aoe(_1, _1);
	}

	public bool _0024mFD(int _1, List<int> _1, List<int> _1, out int _1)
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
			DateTime dateTime = m_compBasicBase._0024Jpd();
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024TFD(configDataBuddhaAffixLevelInfo.BuddhaId);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(dateTime))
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
			if (!m_compOldRegionBase._0024hce(num, out _1))
			{
				return false;
			}
			break;
		}
		}
		if (!m_compBasicBase._0024bDD(configDataBuddhaAffixLevelInfo.Energy))
		{
			_1 = 2005;
			return false;
		}
		switch (ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group).Type)
		{
		case BuddhaLevelType.BuddhaLevelType_Daily:
			if (_0024uFD(configDataBuddhaAffixLevelInfo.BuddhaId) != _1)
			{
				_1 = 8007;
				return false;
			}
			break;
		case BuddhaLevelType.BuddhaLevelType_Challenge:
		{
			int num2 = m_compBasicBase._0024VdD();
			int num3 = _0024QFD(configDataBuddhaAffixLevelInfo.Group);
			if (configDataBuddhaAffixLevelInfo.MinLevel > num2 && configDataBuddhaAffixLevelInfo.UnlockMaxScore > num3)
			{
				_1 = 8017;
				return false;
			}
			break;
		}
		}
		BuddhaLevelAffixSelector buddhaLevelAffixSelector = new BuddhaLevelAffixSelector(_1, _0024bGb._0024foe(configDataBuddhaAffixLevelInfo.BuddhaId));
		foreach (int item2 in _1)
		{
			if (!buddhaLevelAffixSelector._0024umB(item2, out _1))
			{
				return false;
			}
		}
		foreach (int item3 in _1)
		{
			if (!buddhaLevelAffixSelector._0024UmB(item3, out _1))
			{
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024MFD(int _1, List<int> _1, List<int> _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		m_compBattleBase._0024Hfd(configDataBuddhaAffixLevelInfo.BattleType, _1);
		_0024bGb._0024zNe(_1, _1);
		_0024bGb._0024aoe(_1, _1);
	}

	public void _0024nFD(int _1, bool _1, BattleResultStatInfo _1, int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		if (_1)
		{
			m_compBasicBase._0024deD(-configDataBuddhaAffixLevelInfo.Energy, GameFunctionType.GameFunctionType_Buddha, _1: true, _1.ToString());
			m_compBasicBase._0024CeD(configDataBuddhaAffixLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_Buddha, _1.ToString());
			string text = m_compBasicBase._0024PeD();
			List<int> value = null;
			if (!_1.m_userId2FormationCharIds.TryGetValue(text, out value))
			{
				_0024MPB("Player:{0} LevelId:{1} OnBuddhaBattleFinish get formation character id list filed!", text, _1);
			}
			if (value != null && value.Count > 0)
			{
				foreach (int item in value)
				{
					m_compCharacterBase._0024chD(item, configDataBuddhaAffixLevelInfo.CharacterExp, GameFunctionType.GameFunctionType_Buddha);
				}
			}
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			List<int> list3 = _0024bGb._0024YNe(_1);
			List<int> list4 = _0024bGb._0024ZNe(_1);
			if (list3 != null)
			{
				list.AddRange(list3);
			}
			if (list4 != null)
			{
				list2.AddRange(list4);
			}
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.BuddhaChallengeComplete, 7);
			objectGameEvent._0024ZGb(0, _1);
			objectGameEvent._0024ZGb(1, list);
			objectGameEvent._0024ZGb(2, list2);
			objectGameEvent._0024ZGb(3, _1.m_battleTurnCount);
			objectGameEvent._0024ZGb(4, _1._0024JEb(m_compBasicBase._0024PeD()).Count);
			objectGameEvent._0024ZGb(5, _1);
			objectGameEvent._0024ZGb(6, configDataBuddhaAffixLevelInfo.BuddhaId);
			m_compEventPipeBase._0024AnD(objectGameEvent);
			_0024CMB(_1, _1);
		}
		m_compBattleBase._0024nfd();
	}

	public void _0024NFD(int _1, int _1)
	{
		int num = _0024bGb._0024Boe(_1);
		_0024bGb._0024coe(_1, num + _1);
	}

	public void _0024oFD(int _1, int _1)
	{
		_0024bGb._0024coe(_1, _1);
	}

	public void _0024OFD(int _1, int _1)
	{
		_0024bGb._0024WNe(_1, _1);
	}

	public int _0024pFD(int _1)
	{
		return _0024bGb._0024Boe(_1);
	}

	public BuddhaUnitInfo _0024PFD(int _1)
	{
		return _0024bGb._0024foe(_1);
	}

	public BuddhaLevelInfo _0024qFD(int _1)
	{
		return _0024bGb._0024Eoe(_1);
	}

	public int _0024QFD(int _1)
	{
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(_1);
		if (configDataBuddhaLevelGroupInfo == null)
		{
			return 0;
		}
		BuddhaUnitInfo buddhaUnitInfo = _0024bGb._0024foe(configDataBuddhaLevelGroupInfo.BuddhaId);
		if (buddhaUnitInfo == null)
		{
			return 0;
		}
		if (!buddhaUnitInfo.LevelGroupId2Infos.ContainsKey(_1))
		{
			return 0;
		}
		return buddhaUnitInfo.LevelGroupId2Infos.get_Item(_1)._0024AFb();
	}

	public int _0024rFD(int _1)
	{
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(_1);
		if (configDataBuddhaLevelGroupInfo == null)
		{
			return 0;
		}
		BuddhaUnitInfo buddhaUnitInfo = _0024bGb._0024foe(configDataBuddhaLevelGroupInfo.BuddhaId);
		if (buddhaUnitInfo == null)
		{
			return 0;
		}
		if (!buddhaUnitInfo.LevelGroupId2Infos.ContainsKey(_1))
		{
			return 0;
		}
		return buddhaUnitInfo.LevelGroupId2Infos.get_Item(_1)._0024bFb();
	}

	public int _0024RFD(int _1)
	{
		return _0024bGb._0024xNe(_1);
	}

	public void _0024sFD(int _1, int _1)
	{
		_0024bGb._0024eoe(_1, _1);
	}

	protected OldRegionCopyBattleType _0024cMB(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		if (configDataBuddhaAffixLevelInfo == null || configDataBuddhaAffixLevelInfo.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
		{
			return OldRegionCopyBattleType.OldRegionCopyBattleType_None;
		}
		return configDataBuddhaAffixLevelInfo.CopyBattleType;
	}

	public bool _0024SFD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_BuddhaQuickChallenge, out _1))
		{
			return false;
		}
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024cMB(_1);
		if (oldRegionCopyBattleType == OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			_1 = 8019;
			return false;
		}
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		if (!_0024MMB(configDataBuddhaAffixLevelInfo.BuddhaId))
		{
			_1 = 8022;
			return false;
		}
		BuddhaHighestInfo buddhaHighestInfo = _0024bGb._0024Goe(oldRegionCopyBattleType);
		if (buddhaHighestInfo == null)
		{
			_1 = 8020;
			return false;
		}
		bool flag = false;
		int num = _0024QFD(configDataBuddhaAffixLevelInfo.Group);
		if (num < buddhaHighestInfo.Difficulty && num < 30)
		{
			flag = true;
		}
		if (!_0024fMB(_1, buddhaHighestInfo.BattleAchievementIndexes))
		{
			flag = true;
		}
		if (!_0024FMB(_1, buddhaHighestInfo.MissionIndexes))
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

	public BuddhaHighestInfo _0024tFD(OldRegionCopyBattleType _1)
	{
		return _0024bGb._0024Goe(_1);
	}

	protected void _0024CMB(int _1, int _1)
	{
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024cMB(_1);
		if (oldRegionCopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			BuddhaHighestInfo buddhaHighestInfo = _0024bGb._0024Goe(oldRegionCopyBattleType);
			if (buddhaHighestInfo == null || _1 > buddhaHighestInfo.Difficulty)
			{
				_0024bGb._0024hoe(oldRegionCopyBattleType, _1);
			}
			List<int> list = _0024dMB(_1);
			if (list.Count > 0)
			{
				_0024bGb._0024Hoe(oldRegionCopyBattleType, list);
			}
			List<int> list2 = _0024DMB(_1);
			if (list2.Count > 0)
			{
				_0024bGb._0024ioe(oldRegionCopyBattleType, list2);
			}
		}
	}

	protected List<int> _0024dMB(int _1)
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
			if (m_compBattleBase._0024ufd(num))
			{
				list.Add(i);
			}
		}
		return list;
	}

	protected List<int> _0024DMB(int _1)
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
			if (m_compMissionBase._0024asD(num))
			{
				list.Add(i);
			}
		}
		return list;
	}

	protected List<int> _0024eMB(int _1, IEnumerable<int> _1)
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

	protected List<int> _0024EMB(int _1, IEnumerable<int> _1)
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

	protected bool _0024fMB(int _1, IEnumerable<int> _1)
	{
		foreach (int item in _0024eMB(_1, _1))
		{
			if (!m_compBattleBase._0024ufd(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024FMB(int _1, IEnumerable<int> _1)
	{
		foreach (int item in _0024EMB(_1, _1))
		{
			if (!m_compMissionBase._0024asD(item))
			{
				return false;
			}
		}
		return true;
	}

	public ILBOperationalActivityBase _0024TFD(int _1)
	{
		return m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_Buddha, (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024ECe().OperationalActivityParms;
			return operationalActivityParms != null && operationalActivityParms.Count > 0 && operationalActivityParms.get_Item(0).P1 == _1;
		});
	}

	public int _0024uFD(int _1)
	{
		return _0024bGb._0024Doe(_1);
	}

	public int _0024UFD(int _1)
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

	public int _0024vFD(int _1)
	{
		return _0024bGb._0024Eoe(_1)?.Score ?? 0;
	}

	protected int _0024gMB(int _1, List<int> _1, List<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			num += BuddhaHelper._0024tmB(_1, item);
		}
		return num;
	}

	public List<int> _0024VFD(int _1)
	{
		return _0024bGb._0024YNe(_1);
	}

	public List<int> _0024wFD(int _1)
	{
		return _0024bGb._0024ZNe(_1);
	}

	private IEnumerable<int> _0024GMB(int _1)
	{
		BuddhaLevelInfo buddhaLevelInfo = _0024bGb._0024Eoe(_1);
		if (buddhaLevelInfo == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		foreach (int curSelectedOurAffixId in buddhaLevelInfo.CurSelectedOurAffixIds)
		{
			if (_0024iMB(curSelectedOurAffixId))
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
			if (_0024iMB(curSelectedEnemyAffixId))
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

	private IEnumerable<int> _0024hMB(int _1)
	{
		BuddhaLevelInfo buddhaLevelInfo = _0024bGb._0024Eoe(_1);
		if (buddhaLevelInfo == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		foreach (int curSelectedOurAffixId in buddhaLevelInfo.CurSelectedOurAffixIds)
		{
			if (_0024IMB(curSelectedOurAffixId))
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
			if (_0024IMB(curSelectedEnemyAffixId))
			{
				ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo2 = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(curSelectedEnemyAffixId);
				if (configDataBuddhaAffixInfo2.Type == BuddhaAffixType.BuddhaAffixType_Buff)
				{
					list.AddRange(configDataBuddhaAffixInfo2.ParamList);
				}
			}
		}
		int num = _0024gMB(_1, buddhaLevelInfo.CurSelectedOurAffixIds, buddhaLevelInfo.CurSelectedEnemyAffixIds) - 1;
		RepeatedField<int> difficultyScoreBattleAssistIds = buddhaLevelInfo.Config.DifficultyScoreBattleAssistIds;
		if (difficultyScoreBattleAssistIds.Count > 0 && difficultyScoreBattleAssistIds.Count > num && num >= 0)
		{
			list.Add(difficultyScoreBattleAssistIds.get_Item(num));
		}
		return list;
	}

	private IEnumerable<int> _0024HMB(int _1)
	{
		BuddhaLevelInfo buddhaLevelInfo = _0024bGb._0024Eoe(_1);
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

	protected bool _0024iMB(int _1)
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

	protected bool _0024IMB(int _1)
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

	protected ConfigDataBuddhaLevelGroupInfo _0024jMB(ConfigDataBuddhaCityInfo _1, DateTime _1, DateTime _1)
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024RMb(_1);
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

	protected void _0024JMB(int _1, int _1)
	{
		int num = _0024bGb._0024yNe(_1);
		_0024lPB("UpdateLevelHighestScoreIfGreater user:{0} level:{1} oldScore:{2} newScore:{3}", m_compBasicBase._0024PeD(), _1, num, _1);
		if (num < _1)
		{
			_0024bGb._0024XNe(_1, _1);
			ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
			if (configDataBuddhaAffixLevelInfo.LevelType == BuddhaLevelType.BuddhaLevelType_Challenge)
			{
				m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.BuddhaChallengeLevelGroupHighestScoreUp, configDataBuddhaAffixLevelInfo.Group, _0024rFD(configDataBuddhaAffixLevelInfo.Group)));
			}
		}
	}

	protected void _0024kMB()
	{
		if (_0024bGb._0024Ioe())
		{
			return;
		}
		_0024bGb._0024goe();
		foreach (KeyValuePair<int, BuddhaUnitInfo> item in _0024bGb._0024Foe())
		{
			if (ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(item.Key) == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, BuddhaLevelGroupInfo> levelGroupId2Info in item.Value.LevelGroupId2Infos)
			{
				foreach (KeyValuePair<int, BuddhaLevelInfo> levelId2Info in levelGroupId2Info.Value.LevelId2Infos)
				{
					_0024bGb._0024XNe(levelId2Info.Key, levelId2Info.Value.HighestDifficulty);
					if (_0024cMB(levelId2Info.Key) != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
					{
						_0024CMB(levelId2Info.Key, levelId2Info.Value.HighestDifficulty);
					}
				}
			}
		}
		_0024bGb._0024joe(_1: true);
	}

	private void _0024KMB()
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = m_compOperationalActivityBase._0024cTD(OperationalActivityType.OperationalActivityType_Buddha);
		DateTime dateTime = m_compBasicBase._0024Jpd();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (!item._0024hCe(dateTime))
			{
				continue;
			}
			RepeatedField<ActivityParam> operationalActivityParms = item._0024ECe().OperationalActivityParms;
			if (operationalActivityParms.Count != 0)
			{
				int p = operationalActivityParms.get_Item(0).P1;
				if (_0024lMB(p, dateTime))
				{
					_0024LMB(p, item._0024FCe(), dateTime);
				}
			}
		}
	}

	private bool _0024lMB(int _1, DateTime _1)
	{
		DateTime dateTime = _0024bGb._0024Coe(_1);
		return _1 >= dateTime;
	}

	private void _0024LMB(int _1, DateTime _1, DateTime _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo != null)
		{
			ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = _0024jMB(configDataBuddhaCityInfo, _1, _1);
			int num = _0024mMB(configDataBuddhaLevelGroupInfo);
			if (num > 0)
			{
				DateTime dateTime = UnnaturalTimeCalculator._0024RMb(_1).AddDays(1.0);
				_0024bGb._0024doe(_1, dateTime);
				_0024bGb._0024eoe(_1, num);
			}
		}
	}

	private int _0024mMB(ConfigDataBuddhaLevelGroupInfo _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		int num = m_compBasicBase._0024VdD();
		foreach (ConfigDataBuddhaAffixLevelInfo value in _1.LevelId2Infos.Values)
		{
			if (value.MinLevel <= num && num <= value.MaxLevel)
			{
				return value.ID;
			}
		}
		return -1;
	}

	private bool _0024MMB(int _1)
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
			DateTime dateTime = m_compBasicBase._0024Jpd();
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024TFD(_1);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024hCe(dateTime))
			{
				return true;
			}
			break;
		}
		case BuddhaType.BuddhaType_Normal:
			foreach (ConfigDataOldRegionCopyInfo item in _0024BGb)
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

	private void _0024nMB()
	{
		DateTime dateTime = m_compBasicBase._0024Jpd();
		foreach (KeyValuePair<int, ConfigDataOldRegionCopyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldRegionCopyInfo())
		{
			ConfigDataOldRegionCopyInfo value = item.Value;
			if (value.CopyType == OldRegionCopyType.OldRegionCopyType_Buddha)
			{
				int ;
				if (!value.IsOpen || value.EndTime <= dateTime)
				{
					_0024PMB(value.TypeParam);
				}
				else if (m_compOldRegionBase._0024hce(value.ID, out ))
				{
					_0024BGb.Add(value);
					_0024pMB(value.TypeParam);
				}
				else
				{
					_0024cGb.Add(value);
				}
			}
		}
	}

	private void _0024NMB()
	{
		m_compBasicBase._0024Jpd();
		foreach (KeyValuePair<int, ConfigDataBuddhaCityInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaCityInfo())
		{
			ConfigDataBuddhaCityInfo value = item.Value;
			if (value.Type == BuddhaType.BuddhaType_Activity && _0024TFD(value.ID) == null)
			{
				_0024PMB(value.ID);
			}
		}
	}

	private void _0024oMB()
	{
		DateTime dateTime = m_compBasicBase._0024Jpd();
		List<ConfigDataOldRegionCopyInfo> list = new List<ConfigDataOldRegionCopyInfo>();
		foreach (ConfigDataOldRegionCopyInfo item in _0024BGb)
		{
			if (item.EndTime <= dateTime)
			{
				_0024PMB(item.TypeParam);
				list.Add(item);
			}
		}
		foreach (ConfigDataOldRegionCopyInfo item2 in list)
		{
			_0024BGb.Remove(item2);
		}
	}

	private void _0024OMB()
	{
		m_compBasicBase._0024Jpd();
		List<ConfigDataOldRegionCopyInfo> list = new List<ConfigDataOldRegionCopyInfo>();
		foreach (ConfigDataOldRegionCopyInfo item in _0024cGb)
		{
			if (m_compOldRegionBase._0024hce(item.ID, out var _))
			{
				_0024BGb.Add(item);
				list.Add(item);
				_0024pMB(item.TypeParam);
			}
		}
		foreach (ConfigDataOldRegionCopyInfo item2 in list)
		{
			_0024cGb.Remove(item2);
		}
	}

	private void _0024pMB(int _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo == null)
		{
			return;
		}
		foreach (int buddhaTask in configDataBuddhaCityInfo.BuddhaTaskList)
		{
			m_compMissionBase._0024cSD(buddhaTask, out var _, out var _);
		}
	}

	private void _0024PMB(int _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo == null)
		{
			return;
		}
		foreach (int buddhaTask in configDataBuddhaCityInfo.BuddhaTaskList)
		{
			m_compMissionBase._0024ibe(buddhaTask);
		}
	}

	private IEnumerable<BattleType> _0024WFD()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_BuddhaChallenge,
			BattleType.BattleType_BuddhaDaily
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WFD
		return this._0024WFD();
	}

	private bool _0024xFD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xFD
		return this._0024xFD(_1, out _1);
	}

	private IEnumerable<int> _0024XFD(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XFD
		return this._0024XFD(_1);
	}

	private BattleBase _0024yFD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yFD
		return this._0024yFD(_1, _1);
	}

	private void _0024YFD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YFD
		this._0024YFD(_1);
	}

	private void _0024zFD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zFD
		this._0024zFD(_1, out _1);
	}

	private BattleCamp _0024ZFD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZFD
		return this._0024ZFD(_1);
	}

	private bool _0024agD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $agD
		return this._0024agD(_1);
	}

	private bool _0024AgD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AgD
		return this._0024AgD(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024bgD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bgD
		this._0024bgD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024BgD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		int[] array = m_compBattleBase._0024hfd();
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

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BgD
		this._0024BgD(_1, ref _1, ref _1, _1);
	}

	private void _0024cgD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cgD
		this._0024cgD(_1, _1, ref _1, ref _1);
	}

	private void _0024CgD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024Gfd(0);
		_1.AddRange(_0024GMB(num));
		_1.AddRange(_0024hMB(num));
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CgD
		this._0024CgD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024dgD(BattleType _1)
	{
		int[] array = m_compBattleBase._0024hfd();
		if (array == null || array.Length == 0)
		{
			_0024MPB("BattleType:{0} Params Error!", _1);
			return EnumerableEmptyRefs.EmptyInts;
		}
		int num = array[0];
		return _0024HMB(num);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dgD
		return this._0024dgD(_1);
	}
}

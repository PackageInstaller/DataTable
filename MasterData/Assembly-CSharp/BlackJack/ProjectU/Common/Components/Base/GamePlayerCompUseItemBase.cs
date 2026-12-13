using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompUseItemBase : GamePlayerCompBase, IGamePlayerCompUseItemBase, IGamePlayerUseItemBase, IGamePlayerComp
{
	protected IGamePlayerCompBagBase m_compBagBase;

	private IGamePlayerCompBasicCtxBase _0024IQb;

	private IGamePlayerCompCharacterBase _0024jQb;

	private IGamePlayerCompCampsiteBase _0024JQb;

	private IGamePlayerCompArenaBase _0024kQb;

	private IGamePlayerCompMountainBase _0024KQb;

	private IGamePlayerCompDelegateMissionBase _0024lQb;

	private IGamePlayerCompBuddhaBase _0024LQb;

	private IGamePlayerCompBattlePassBase _0024mQb;

	private IGamePlayerCompActivityCampBase _0024MQb;

	private IGamePlayerCompJiuruTowerBase _0024nQb;

	private IGamePlayerCompOperationalActivityBase _0024NQb;

	private IGamePlayerCompConditionBase _0024oQb;

	private IGamePlayerCompSecretsDailyCopyBase _0024OQb;

	protected IGamePlayerCompHomeBase m_compHomeBase;

	protected IGamePlayerCompAbysslChallengeBase m_compAbysslChallengeBase;

	protected IGamePlayerCompCliqueChallengeBase m_compCliqueChallengeBase;

	protected IGamePlayerCompYunShanBase m_compYunShanBase;

	protected IGamePlayerCompSelfBuildSectBase m_compSelfBuildSectBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompUseItemBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "UserItem";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBagBase = _0024fQB()._0024ypD<GamePlayerCompBagBase>("Bag");
		_0024IQb = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024jQb = _0024fQB()._0024ypD<GamePlayerCompCharacterBase>("Character");
		_0024JQb = _0024fQB()._0024ypD<GamePlayerCompCampsiteBase>("Campsite");
		_0024kQb = _0024fQB()._0024ypD<GamePlayerCompArenaBase>("Arena");
		_0024KQb = _0024fQB()._0024ypD<GamePlayerCompMountainBase>("Mountain");
		_0024lQb = _0024fQB()._0024ypD<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		_0024LQb = _0024fQB()._0024ypD<IGamePlayerCompBuddhaBase>("Buddha");
		_0024MQb = _0024fQB()._0024ypD<IGamePlayerCompActivityCampBase>("ActivityCamp");
		_0024mQb = _0024fQB()._0024ypD<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024nQb = _0024fQB()._0024ypD<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		_0024NQb = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024oQb = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		_0024OQb = _0024fQB()._0024ypD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		m_compHomeBase = _0024fQB()._0024ypD<IGamePlayerCompHomeBase>("Home");
		m_compAbysslChallengeBase = _0024fQB()._0024ypD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		m_compCliqueChallengeBase = _0024fQB()._0024ypD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compYunShanBase = _0024fQB()._0024ypD<IGamePlayerCompYunShanBase>("YunShan");
		m_compSelfBuildSectBase = _0024fQB()._0024ypD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		return true;
	}

	public bool _0024dFD(int _1, int _1, out int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			_1 = 3101;
			return false;
		}
		return _0024Xpc(configDataItemInfo.ItemType, _1, 0L, _1, configDataItemInfo.FunParams, out _1, _1: false);
	}

	protected bool _0024Xpc(ItemType _1, int _1, long _1, int _1, List<int> _1, out int _1, bool _1)
	{
		if (!_0024ypc(_1, _1, _1, _1, _1, out _1))
		{
			return false;
		}
		if (!_0024uPe(_1, _1, _1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024ypc(ItemType _1, int _1, long _1, int _1, bool _1, out int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			_0024HQB("使用的物品找不到 type:{0} id:{1} ", _1, _1);
			_1 = 3101;
			return false;
		}
		if (configDataItemInfo.ItemType != _1)
		{
			_1 = 3007;
			return false;
		}
		if (!_1)
		{
			InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(_1);
			if (instanceBagItem == null)
			{
				BagItem bagItem = m_compBagBase._0024jhD<BagItem>(_1, _1);
				if (bagItem == null)
				{
					_1 = 3002;
					return false;
				}
				if (bagItem.m_count < _1)
				{
					_1 = 3002;
					return false;
				}
				if (bagItem.IsLocked)
				{
					_1 = 3010;
					return false;
				}
			}
			else
			{
				if (instanceBagItem.m_type != _1 || instanceBagItem.m_itemId != _1)
				{
					_1 = 3007;
					return false;
				}
				if (instanceBagItem.m_count < _1)
				{
					_1 = 3002;
					return false;
				}
				if (!m_compBagBase._0024xhD(_1))
				{
					_1 = 3002;
					return false;
				}
			}
		}
		if (!_0024oQb._0024aPD(configDataItemInfo.UseCondition, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024uPe(ItemType _1, int _1, int _1, List<int> _1, out int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		switch (_1)
		{
		case ItemType.ItemType_MountainArtifact:
		{
			ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(_1);
			if (configDataMountainItemInfo.Type == MountainItemType.MountainItemType_Resurgence)
			{
				int num = ((_1 != null && _1.Count > 0) ? _1.get_Item(0) : 0);
				return _0024KQb._0024Jie(out _1, num);
			}
			_0024HQB("FunType:{0} NotImplement", configDataMountainItemInfo.Type);
			_1 = 3101;
			return false;
		}
		case ItemType.ItemType_Shenlinjindan:
			return _0024bPc(_1, _1, _1, out _1);
		default:
			switch (configDataItemInfo.FunType)
			{
			case ItemFunType.ItemFunType_AddCharacterExp:
				return _0024cPc(_1, configDataItemInfo, _1, out _1);
			case ItemFunType.ItemFunType_AddEnergy:
				return _0024dPc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddPlayerExp:
				return _0024ePc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddCampPlayerExp:
				return _0024fPc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddArenaTicket:
				return _0024gPc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddArenaExp:
				return _0024hPc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddPet:
				return _0024IPc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddFrame:
				return _0024JPc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_DecDelegateMissionTime:
				return _0024KPc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_TriggerDialog:
				return _0024LPc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddBuddhaAffixPoint:
				return _0024MPc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddBattlePassExp:
				return _0024NPc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_BPWeekTaskAddExp:
				return _0024oPc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddJiuruTowerLeftTimes:
				return _0024PPc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddFestiveVale:
				return _0024Ypc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddGuildConveneContribution:
				return _0024rPc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddSecretsDailyRewardTimes:
				return _0024sPc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddAbysslChallengeSweepNum:
				return _0024SPc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddTitle:
				return _0024TPc(configDataItemInfo.ID, out _1);
			case ItemFunType.ItemFunType_AddBadge:
				return _0024uPc(configDataItemInfo.ID, out _1);
			case ItemFunType.ItemFunType_AddCliqueChallengeSweep:
				return _0024xPc(configDataItemInfo, _1, out _1);
			case ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes:
				return _0024XPc(configDataItemInfo, _1, out _1);
			case ItemFunType.ItemFunType_AddPrize:
				_1 = 0;
				return true;
			case ItemFunType.ItemFunType_UnlockDelegateMission:
				return _0024wPc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddYunShanGuard:
				return _0024ZPc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_UnlockHeadIcon:
				return _0024Aqc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_UnlockHomeMusicGameSong:
			case ItemFunType.ItemFunType_UnlockHomeBGMSong:
			case ItemFunType.ItemFunType_UnlockHomeCookingRecipes:
			case ItemFunType.ItemFunType_SBSectHomePlaqueUnlock:
			case ItemFunType.ItemFunType_UnlockCamp:
			case ItemFunType.ItemFunType_GenerateHuanShouCrystal:
			case ItemFunType.ItemFunType_UnlockKillEffectSkin:
				_1 = 0;
				return true;
			default:
				_0024HQB("FunType:{0} NotImplement", configDataItemInfo.FunType);
				_1 = 3101;
				return false;
			}
		}
	}

	private bool _0024Ypc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams == null || _1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		if (_1.FunType != ItemFunType.ItemFunType_AddFestiveVale)
		{
			_1 = 3007;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024IDD(ItemType _1, int _1, long _1, int _1, List<int> _1, List<BagItem> _1, out int _1, GameFunctionType _1, string _1)
	{
		_1 = 0;
		switch (_1)
		{
		case ItemType.ItemType_MountainArtifact:
		{
			ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(_1);
			if (configDataMountainItemInfo.Type == MountainItemType.MountainItemType_Resurgence)
			{
				int num = ((_1 != null && _1.Count > 0) ? _1.get_Item(0) : 0);
				_0024iPc(num);
				return true;
			}
			_0024HQB("FunType:{0} NotImplement", configDataMountainItemInfo.Type);
			_1 = 6412;
			return false;
		}
		case ItemType.ItemType_Shenlinjindan:
			return _0024BPc(_1, _1, out _1);
		default:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			if (configDataItemInfo == null)
			{
				_0024HQB("使用的物品找不到 type:{0} id:{1} ", _1, _1);
				_1 = 3005;
				return false;
			}
			switch (configDataItemInfo.FunType)
			{
			case ItemFunType.ItemFunType_AddCharacterExp:
				_0024CPc(_1, configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_AddEnergy:
				_0024DPc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddPlayerExp:
				_0024EPc(_1, configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_AddCampPlayerExp:
				_0024FPc(_1, configDataItemInfo, _1, _1);
				break;
			case ItemFunType.ItemFunType_AddArenaTicket:
				_0024GPc(_1, configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_AddArenaExp:
				_0024HPc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddPet:
				_0024jPc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddFrame:
				_0024kPc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_DecDelegateMissionTime:
				_0024lPc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_TriggerDialog:
				_0024mPc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddBuddhaAffixPoint:
				_0024nPc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddBattlePassExp:
				_0024OPc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_BPWeekTaskAddExp:
				_0024pPc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddJiuruTowerLeftTimes:
				_0024qPc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddFestiveVale:
				_0024QPc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddGuildConveneContribution:
				_0024RPc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddSecretsDailyRewardTimes:
				_0024tPc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_UnlockHomeMusicGameSong:
				configDataItemInfo.FunParams.ForEach((int num2) =>
				{
					m_compHomeBase._0024hge(num2);
				});
				break;
			case ItemFunType.ItemFunType_UnlockHomeBGMSong:
				configDataItemInfo.FunParams.ForEach((int num2) =>
				{
					m_compHomeBase._0024Hge(num2);
				});
				break;
			case ItemFunType.ItemFunType_UnlockHomeCookingRecipes:
				configDataItemInfo.FunParams.ForEach((int num2) =>
				{
					m_compHomeBase._0024Ige(num2);
				});
				break;
			case ItemFunType.ItemFunType_AddAbysslChallengeSweepNum:
				m_compAbysslChallengeBase._0024TFD(_1);
				break;
			case ItemFunType.ItemFunType_AddTitle:
				_0024UPc(configDataItemInfo.ID);
				break;
			case ItemFunType.ItemFunType_AddBadge:
				_0024vPc(configDataItemInfo.ID);
				break;
			case ItemFunType.ItemFunType_AddPrize:
				_0024VPc(configDataItemInfo.Rarity, _1);
				break;
			case ItemFunType.ItemFunType_UnlockDelegateMission:
				_0024WPc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddCliqueChallengeSweep:
				_0024yPc(configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes:
				_0024YPc(configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_AddYunShanGuard:
				_0024aqc(configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_UnlockHeadIcon:
				_0024bqc(configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_SBSectHomePlaqueUnlock:
				if (_1 != null && _1.Count == 2)
				{
					_0024Bqc(_1.get_Item(0), _1.get_Item(1));
				}
				break;
			case ItemFunType.ItemFunType_UnlockCamp:
				_0024zPc(configDataItemInfo);
				break;
			default:
				_0024HQB("FunType:{0} NotImplement", configDataItemInfo.FunType);
				break;
			}
			return true;
		}
		}
	}

	protected void _0024APc(ItemType _1, int _1, int _1, long _1, string _1)
	{
		if (m_compBagBase._0024JhD<InstanceBagItem>(_1) != null)
		{
			m_compBagBase._0024ohD(_1, _1, GameFunctionType.GameFunctionType_UseItem, _1);
		}
		else
		{
			m_compBagBase._0024MhD(_1, _1, _1, GameFunctionType.GameFunctionType_UseItem, _1);
		}
	}

	private bool _0024bPc(int _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(_1) == null)
		{
			_1 = 3022;
			return false;
		}
		if (_1 != 1)
		{
			_1 = 3023;
			return false;
		}
		if (_1 == null || _1.Count != 1)
		{
			_1 = 3004;
			return false;
		}
		return _0024jQb._0024aMD(_1.get_Item(0), _1, out _1);
	}

	private bool _0024BPc(int _1, List<int> _1, out int _1)
	{
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(_1);
		int num = _1.get_Item(0);
		return _0024jQb._0024AMD(num, configDataShenlinjindanInfo, out _1);
	}

	private bool _0024cPc(int _1, ConfigDataItemInfo _1, List<int> _1, out int _1)
	{
		if (_1 == null || _1.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		if (_1.FunType != ItemFunType.ItemFunType_AddCharacterExp)
		{
			_1 = 3004;
			return false;
		}
		int num = _1.get_Item(0);
		if (_0024jQb._0024qmD(num) == null)
		{
			_1 = 3200;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024CPc(int _1, ConfigDataItemInfo _1, List<int> _1)
	{
		if (_1.FunParams.Count > 0)
		{
			IStaticActor staticActor = _0024jQb._0024qmD(_1.get_Item(0));
			int num = _1.FunParams.get_Item(0) * _1;
			staticActor._0024dld(num, GameFunctionType.GameFunctionType_UseItem);
			_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.CharacterUseAddExpItem, _1.get_Item(0), num));
		}
	}

	private bool _0024dPc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024DPc(int _1, ConfigDataItemInfo _1)
	{
		_0024IQb._0024BjD(_1.FunParams.get_Item(0) * _1, GameFunctionType.GameFunctionType_UseItem, true);
	}

	private bool _0024ePc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024EPc(int _1, ConfigDataItemInfo _1, string _1)
	{
		_0024IQb._0024bjD(_1 * _1.FunParams.get_Item(0), GameFunctionType.GameFunctionType_UseItem, _1);
	}

	private bool _0024fPc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 2)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024FPc(int _1, ConfigDataItemInfo _1, GameFunctionType _1, string _1)
	{
		if (_1.FunParams.get_Item(1) == 0)
		{
			_0024JQb._0024ELD(_1 * _1.FunParams.get_Item(0), _1, _1);
			return;
		}
		int num = _1 * _1.FunParams.get_Item(0);
		int num2 = _1.FunParams.get_Item(1);
		_0024MQb._0024QgD(num2, num, _1, _1);
	}

	private bool _0024gPc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024GPc(int _1, ConfigDataItemInfo _1, GameFunctionType _1)
	{
		_0024kQb._0024pGD(_1 * _1.FunParams.get_Item(0), _1);
	}

	private bool _0024hPc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024HPc(int _1, ConfigDataItemInfo _1)
	{
		_0024kQb._0024WGD(_1 * _1.FunParams.get_Item(0));
	}

	private void _0024iPc(int _1)
	{
		_0024KQb._0024kie(_1);
	}

	private bool _0024IPc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(_1.FunParams.get_Item(0));
		if (configDataPetInfo == null)
		{
			_1 = 3101;
			return false;
		}
		int iD = configDataPetInfo.ID;
		return _0024IQb._0024lID(iD, out _1);
	}

	private void _0024jPc(ConfigDataItemInfo _1)
	{
		ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(_1.FunParams.get_Item(0));
		_0024IQb._0024LID(configDataPetInfo.ID, out var _);
	}

	private bool _0024JPc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		int num = _1.FunParams.get_Item(0);
		if (ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(num) == null)
		{
			_1 = 3101;
			return false;
		}
		if (_1 != 1)
		{
			_1 = -107;
			return false;
		}
		return _0024IQb._0024KID(num, out _1);
	}

	private void _0024kPc(ConfigDataItemInfo _1)
	{
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(_1.FunParams.get_Item(0));
		_0024IQb._0024kID(configDataHeadFrameInfo.ID, out var _);
	}

	private bool _0024KPc(List<int> _1, ConfigDataItemInfo _1, out int _1)
	{
		_1 = 0;
		if (_1.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		int num = _1.get_Item(0);
		if (!_0024lQb._0024MqD(num, out _1))
		{
			return false;
		}
		return true;
	}

	private void _0024lPc(List<int> _1, ConfigDataItemInfo _1)
	{
		int num = _1.get_Item(0);
		int num2 = _1.FunParams.get_Item(0);
		_0024lQb._0024qqD(num, num2, out var _);
	}

	private bool _0024LPc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 3101;
			return false;
		}
		if (_1.FunParams.Count < 2)
		{
			_1 = 3004;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(_1.FunParams.get_Item(0)) == null)
		{
			_1 = 5412;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1.FunParams.get_Item(1)) == null)
		{
			_1 = 5413;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024mPc(ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(0);
		int num2 = _1.FunParams.get_Item(1);
		_0024JQb._0024HLD(num, num2, 0, _1: false);
	}

	private bool _0024MPc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 3101;
			return false;
		}
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		DateTime dateTime = _0024IQb._0024NTd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024LQb._0024sKD(_1.FunParams.get_Item(0));
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(dateTime))
		{
			_1 = 8001;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1.FunParams.get_Item(0)) == null)
		{
			_1 = 8014;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024nPc(int _1, ConfigDataItemInfo _1)
	{
		_0024LQb._0024mKD(_1.FunParams.get_Item(0), _1);
	}

	private bool _0024NPc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 3101;
			return false;
		}
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		if (_0024mQb._0024NJD() <= 0)
		{
			_1 = 9406;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024oPc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 3101;
			return false;
		}
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		if (_0024mQb._0024NJD() <= 0)
		{
			_1 = 9406;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024OPc(int _1, ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(0) * _1;
		_0024mQb._0024sJD(num);
	}

	private void _0024pPc(int _1, ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(0) * _1;
		_0024mQb._0024sJD(num, _1: false);
	}

	private bool _0024PPc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 2)
		{
			_1 = 3004;
			return false;
		}
		if (!Enum.IsDefined(typeof(JiuruTowerType), _1.FunParams.get_Item(0)))
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024qPc(int _1, ConfigDataItemInfo _1)
	{
		_0024nQb._0024WGe((JiuruTowerType)_1.FunParams.get_Item(0), _1.FunParams.get_Item(1) * _1);
	}

	private void _0024QPc(int _1, ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(0) * _1;
		_0024NQb._0024pJe(num);
	}

	private bool _0024rPc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunType != ItemFunType.ItemFunType_AddGuildConveneContribution)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024RPc(int _1, ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(0) * _1;
		_0024NQb._0024qJe(num);
	}

	private bool _0024sPc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunType != ItemFunType.ItemFunType_AddSecretsDailyRewardTimes)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024SPc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1 || _1.FunParams.get_Item(0) <= 0)
		{
			_1 = 3004;
			return false;
		}
		return m_compAbysslChallengeBase._0024WFD(_1 * _1.FunParams.get_Item(0), out _1);
	}

	private void _0024tPc(int _1, ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(1) * _1;
		_0024OQb._0024Fle((SecretsCopyType)_1.FunParams.get_Item(0), num);
	}

	private bool _0024TPc(int _1, out int _1)
	{
		if (_0024IQb._0024qjD().Contains(_1))
		{
			_1 = 12650;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024uPc(int _1, out int _1)
	{
		if (_0024IQb._0024QjD().Keys.Contains(_1))
		{
			_1 = 12651;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024UPc(int _1)
	{
		_0024IQb._0024rjD(_1);
	}

	private void _0024vPc(int _1)
	{
		_0024IQb._0024RjD(_1, _0024IQb._0024NTd());
	}

	private void _0024VPc(Rarity _1, int _1)
	{
		_0024IQb._0024sjD(_1, _1);
	}

	private bool _0024wPc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1 > 1)
		{
			_1 = 3023;
			return false;
		}
		if (_1.FunParams.Count != 1)
		{
			_1 = 3004;
			return false;
		}
		return _0024lQb._0024pqD(_1.FunParams.get_Item(0), out _1);
	}

	private void _0024WPc(ConfigDataItemInfo _1)
	{
		_0024lQb._0024PqD(_1.FunParams.get_Item(0));
	}

	private bool _0024xPc(ConfigDataItemInfo _1, int _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		return m_compCliqueChallengeBase._0024XOD(_1.FunParams.First() * _1, out _1);
	}

	private bool _0024XPc(ConfigDataItemInfo _1, int _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		return m_compCliqueChallengeBase._0024YOD(_1.FunParams.First() * _1, out _1);
	}

	private void _0024yPc(ConfigDataItemInfo _1, int _1)
	{
		m_compCliqueChallengeBase._0024yOD(_1.FunParams.First() * _1);
	}

	private void _0024YPc(ConfigDataItemInfo _1, int _1)
	{
		m_compCliqueChallengeBase._0024zOD(_1.FunParams.First() * _1);
	}

	private void _0024zPc(ConfigDataItemInfo _1)
	{
		_0024JQb._0024zlD(_1.FunParams.First());
	}

	private bool _0024ZPc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count != 1)
		{
			_1 = 3004;
			return false;
		}
		return m_compYunShanBase._0024qre(_1.FunParams.get_Item(0), _1.ID, out _1);
	}

	private void _0024aqc(ConfigDataItemInfo _1, int _1)
	{
		m_compYunShanBase._0024Qre(_1.FunParams.get_Item(0), _1.ID, _1);
	}

	private bool _0024Aqc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count != 1)
		{
			_1 = 3004;
			return false;
		}
		return _0024IQb._0024WjD(_1.FunParams.get_Item(0), out _1);
	}

	private void _0024bqc(ConfigDataItemInfo _1, int _1)
	{
		_0024IQb._0024xjD(_1.FunParams.get_Item(0), _1);
	}

	private void _0024Bqc(int _1, int _1)
	{
		switch (_1)
		{
		case 1:
			m_compSelfBuildSectBase._0024Qle(_1);
			break;
		case 2:
			m_compSelfBuildSectBase._0024rle(_1);
			break;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompUseItemBase : GamePlayerCompBase, IGamePlayerCompUseItemBase, IGamePlayerUseItemBase, IGamePlayerComp
{
	protected IGamePlayerCompBagBase m_compBagBase;

	private IGamePlayerCompBasicCtxBase _0024mNb;

	private IGamePlayerCompCharacterBase _0024MNb;

	private IGamePlayerCompCampsiteBase _0024nNb;

	private IGamePlayerCompArenaBase _0024NNb;

	private IGamePlayerCompMountainBase _0024oNb;

	private IGamePlayerCompDelegateMissionBase _0024ONb;

	private IGamePlayerCompBuddhaBase _0024pNb;

	private IGamePlayerCompBattlePassBase _0024PNb;

	private IGamePlayerCompActivityCampBase _0024qNb;

	private IGamePlayerCompJiuruTowerBase _0024QNb;

	private IGamePlayerCompOperationalActivityBase _0024rNb;

	private IGamePlayerCompConditionBase _0024RNb;

	private IGamePlayerCompSecretsDailyCopyBase _0024sNb;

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
		m_compBagBase = _0024kPB()._0024ikD<GamePlayerCompBagBase>("Bag");
		_0024mNb = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024MNb = _0024kPB()._0024ikD<GamePlayerCompCharacterBase>("Character");
		_0024nNb = _0024kPB()._0024ikD<GamePlayerCompCampsiteBase>("Campsite");
		_0024NNb = _0024kPB()._0024ikD<GamePlayerCompArenaBase>("Arena");
		_0024oNb = _0024kPB()._0024ikD<GamePlayerCompMountainBase>("Mountain");
		_0024ONb = _0024kPB()._0024ikD<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		_0024pNb = _0024kPB()._0024ikD<IGamePlayerCompBuddhaBase>("Buddha");
		_0024qNb = _0024kPB()._0024ikD<IGamePlayerCompActivityCampBase>("ActivityCamp");
		_0024PNb = _0024kPB()._0024ikD<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024QNb = _0024kPB()._0024ikD<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		_0024rNb = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024RNb = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		_0024sNb = _0024kPB()._0024ikD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		m_compHomeBase = _0024kPB()._0024ikD<IGamePlayerCompHomeBase>("Home");
		m_compAbysslChallengeBase = _0024kPB()._0024ikD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		m_compCliqueChallengeBase = _0024kPB()._0024ikD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compYunShanBase = _0024kPB()._0024ikD<IGamePlayerCompYunShanBase>("YunShan");
		m_compSelfBuildSectBase = _0024kPB()._0024ikD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		return true;
	}

	public bool _0024EAD(int _1, int _1, out int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			_1 = 3101;
			return false;
		}
		return _0024hLc(configDataItemInfo.ItemType, _1, 0L, _1, configDataItemInfo.FunParams, out _1, _1: false);
	}

	protected bool _0024hLc(ItemType _1, int _1, long _1, int _1, List<int> _1, out int _1, bool _1)
	{
		if (!_0024HLc(_1, _1, _1, _1, _1, out _1))
		{
			return false;
		}
		if (!_0024aJe(_1, _1, _1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024HLc(ItemType _1, int _1, long _1, int _1, bool _1, out int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			_0024MPB("使用的物品找不到 type:{0} id:{1} ", _1, _1);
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
			InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(_1);
			if (instanceBagItem == null)
			{
				BagItem bagItem = m_compBagBase._0024KcD<BagItem>(_1, _1);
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
				if (!m_compBagBase._0024YcD(_1))
				{
					_1 = 3002;
					return false;
				}
			}
		}
		if (!_0024RNb._0024kkD(configDataItemInfo.UseCondition, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024aJe(ItemType _1, int _1, int _1, List<int> _1, out int _1)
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
				return _0024oNb._0024XBe(out _1, num);
			}
			_0024MPB("FunType:{0} NotImplement", configDataMountainItemInfo.Type);
			_1 = 3101;
			return false;
		}
		case ItemType.ItemType_Shenlinjindan:
			return _0024jLc(_1, _1, _1, out _1);
		default:
			switch (configDataItemInfo.FunType)
			{
			case ItemFunType.ItemFunType_AddCharacterExp:
				return _0024kLc(_1, configDataItemInfo, _1, out _1);
			case ItemFunType.ItemFunType_AddEnergy:
				return _0024lLc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddPlayerExp:
				return _0024mLc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddCampPlayerExp:
				return _0024nLc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddArenaTicket:
				return _0024oLc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddArenaExp:
				return _0024pLc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddPet:
				return _0024QLc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddFrame:
				return _0024RLc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_DecDelegateMissionTime:
				return _0024SLc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_TriggerDialog:
				return _0024TLc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddBuddhaAffixPoint:
				return _0024ULc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddBattlePassExp:
				return _0024VLc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_BPWeekTaskAddExp:
				return _0024wLc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddJiuruTowerLeftTimes:
				return _0024XLc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddFestiveVale:
				return _0024iLc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddGuildConveneContribution:
				return _0024zLc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddSecretsDailyRewardTimes:
				return _0024amc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddAbysslChallengeSweepNum:
				return _0024Amc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddTitle:
				return _0024Bmc(configDataItemInfo.ID, out _1);
			case ItemFunType.ItemFunType_AddBadge:
				return _0024cmc(configDataItemInfo.ID, out _1);
			case ItemFunType.ItemFunType_AddCliqueChallengeSweep:
				return _0024fmc(configDataItemInfo, _1, out _1);
			case ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes:
				return _0024Fmc(configDataItemInfo, _1, out _1);
			case ItemFunType.ItemFunType_AddPrize:
				_1 = 0;
				return true;
			case ItemFunType.ItemFunType_UnlockDelegateMission:
				return _0024emc(_1, configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_AddYunShanGuard:
				return _0024Hmc(configDataItemInfo, out _1);
			case ItemFunType.ItemFunType_UnlockHeadIcon:
				return _0024Imc(configDataItemInfo, out _1);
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
				_0024MPB("FunType:{0} NotImplement", configDataItemInfo.FunType);
				_1 = 3101;
				return false;
			}
		}
	}

	private bool _0024iLc(ConfigDataItemInfo _1, out int _1)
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

	protected virtual bool _0024lYd(ItemType _1, int _1, long _1, int _1, List<int> _1, List<BagItem> _1, out int _1, GameFunctionType _1, string _1)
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
				_0024qLc(num);
				return true;
			}
			_0024MPB("FunType:{0} NotImplement", configDataMountainItemInfo.Type);
			_1 = 6412;
			return false;
		}
		case ItemType.ItemType_Shenlinjindan:
			return _0024JLc(_1, _1, out _1);
		default:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			if (configDataItemInfo == null)
			{
				_0024MPB("使用的物品找不到 type:{0} id:{1} ", _1, _1);
				_1 = 3005;
				return false;
			}
			switch (configDataItemInfo.FunType)
			{
			case ItemFunType.ItemFunType_AddCharacterExp:
				_0024KLc(_1, configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_AddEnergy:
				_0024LLc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddPlayerExp:
				_0024MLc(_1, configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_AddCampPlayerExp:
				_0024NLc(_1, configDataItemInfo, _1, _1);
				break;
			case ItemFunType.ItemFunType_AddArenaTicket:
				_0024OLc(_1, configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_AddArenaExp:
				_0024PLc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddPet:
				_0024rLc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddFrame:
				_0024sLc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_DecDelegateMissionTime:
				_0024tLc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_TriggerDialog:
				_0024uLc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddBuddhaAffixPoint:
				_0024vLc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddBattlePassExp:
				_0024WLc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_BPWeekTaskAddExp:
				_0024xLc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddJiuruTowerLeftTimes:
				_0024yLc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddFestiveVale:
				_0024YLc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddGuildConveneContribution:
				_0024ZLc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddSecretsDailyRewardTimes:
				_0024bmc(_1, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_UnlockHomeMusicGameSong:
				configDataItemInfo.FunParams.ForEach((int num2) =>
				{
					m_compHomeBase._0024kae(num2);
				});
				break;
			case ItemFunType.ItemFunType_UnlockHomeBGMSong:
				configDataItemInfo.FunParams.ForEach((int num2) =>
				{
					m_compHomeBase._0024Kae(num2);
				});
				break;
			case ItemFunType.ItemFunType_UnlockHomeCookingRecipes:
				configDataItemInfo.FunParams.ForEach((int num2) =>
				{
					m_compHomeBase._0024Lae(num2);
				});
				break;
			case ItemFunType.ItemFunType_AddAbysslChallengeSweepNum:
				m_compAbysslChallengeBase._0024vAD(_1);
				break;
			case ItemFunType.ItemFunType_AddTitle:
				_0024Cmc(configDataItemInfo.ID);
				break;
			case ItemFunType.ItemFunType_AddBadge:
				_0024dmc(configDataItemInfo.ID);
				break;
			case ItemFunType.ItemFunType_AddPrize:
				_0024Dmc(configDataItemInfo.Rarity, _1);
				break;
			case ItemFunType.ItemFunType_UnlockDelegateMission:
				_0024Emc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddCliqueChallengeSweep:
				_0024gmc(configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes:
				_0024Gmc(configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_AddYunShanGuard:
				_0024imc(configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_UnlockHeadIcon:
				_0024jmc(configDataItemInfo, _1);
				break;
			case ItemFunType.ItemFunType_SBSectHomePlaqueUnlock:
				if (_1 != null && _1.Count == 2)
				{
					_0024Jmc(_1.get_Item(0), _1.get_Item(1));
				}
				break;
			case ItemFunType.ItemFunType_UnlockCamp:
				_0024hmc(configDataItemInfo);
				break;
			default:
				_0024MPB("FunType:{0} NotImplement", configDataItemInfo.FunType);
				break;
			}
			return true;
		}
		}
	}

	protected void _0024ILc(ItemType _1, int _1, int _1, long _1, string _1)
	{
		if (m_compBagBase._0024lcD<InstanceBagItem>(_1) != null)
		{
			m_compBagBase._0024PcD(_1, _1, GameFunctionType.GameFunctionType_UseItem, _1);
		}
		else
		{
			m_compBagBase._0024ocD(_1, _1, _1, GameFunctionType.GameFunctionType_UseItem, _1);
		}
	}

	private bool _0024jLc(int _1, int _1, List<int> _1, out int _1)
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
		return _0024MNb._0024khD(_1.get_Item(0), _1, out _1);
	}

	private bool _0024JLc(int _1, List<int> _1, out int _1)
	{
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(_1);
		int num = _1.get_Item(0);
		return _0024MNb._0024KhD(num, configDataShenlinjindanInfo, out _1);
	}

	private bool _0024kLc(int _1, ConfigDataItemInfo _1, List<int> _1, out int _1)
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
		if (_0024MNb._0024ahD(num) == null)
		{
			_1 = 3200;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024KLc(int _1, ConfigDataItemInfo _1, List<int> _1)
	{
		if (_1.FunParams.Count > 0)
		{
			IStaticActor staticActor = _0024MNb._0024ahD(_1.get_Item(0));
			int num = _1.FunParams.get_Item(0) * _1;
			staticActor._0024AGd(num, GameFunctionType.GameFunctionType_UseItem);
			_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.CharacterUseAddExpItem, _1.get_Item(0), num));
		}
	}

	private bool _0024lLc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024LLc(int _1, ConfigDataItemInfo _1)
	{
		_0024mNb._0024deD(_1.FunParams.get_Item(0) * _1, GameFunctionType.GameFunctionType_UseItem, true);
	}

	private bool _0024mLc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024MLc(int _1, ConfigDataItemInfo _1, string _1)
	{
		_0024mNb._0024CeD(_1 * _1.FunParams.get_Item(0), GameFunctionType.GameFunctionType_UseItem, _1);
	}

	private bool _0024nLc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 2)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024NLc(int _1, ConfigDataItemInfo _1, GameFunctionType _1, string _1)
	{
		if (_1.FunParams.get_Item(1) == 0)
		{
			_0024nNb._0024gGD(_1 * _1.FunParams.get_Item(0), _1, _1);
			return;
		}
		int num = _1 * _1.FunParams.get_Item(0);
		int num2 = _1.FunParams.get_Item(1);
		_0024qNb._0024sbD(num2, num, _1, _1);
	}

	private bool _0024oLc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024OLc(int _1, ConfigDataItemInfo _1, GameFunctionType _1)
	{
		_0024NNb._0024QBD(_1 * _1.FunParams.get_Item(0), _1);
	}

	private bool _0024pLc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024PLc(int _1, ConfigDataItemInfo _1)
	{
		_0024NNb._0024yBD(_1 * _1.FunParams.get_Item(0));
	}

	private void _0024qLc(int _1)
	{
		_0024oNb._0024yBe(_1);
	}

	private bool _0024QLc(ConfigDataItemInfo _1, out int _1)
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
		return _0024mNb._0024MDD(iD, out _1);
	}

	private void _0024rLc(ConfigDataItemInfo _1)
	{
		ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(_1.FunParams.get_Item(0));
		_0024mNb._0024nDD(configDataPetInfo.ID, out var _);
	}

	private bool _0024RLc(int _1, ConfigDataItemInfo _1, out int _1)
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
		return _0024mNb._0024mDD(num, out _1);
	}

	private void _0024sLc(ConfigDataItemInfo _1)
	{
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(_1.FunParams.get_Item(0));
		_0024mNb._0024LDD(configDataHeadFrameInfo.ID, out var _);
	}

	private bool _0024SLc(List<int> _1, ConfigDataItemInfo _1, out int _1)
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
		if (!_0024ONb._0024WKD(num, out _1))
		{
			return false;
		}
		return true;
	}

	private void _0024tLc(List<int> _1, ConfigDataItemInfo _1)
	{
		int num = _1.get_Item(0);
		int num2 = _1.FunParams.get_Item(0);
		_0024ONb._0024alD(num, num2, out var _);
	}

	private bool _0024TLc(ConfigDataItemInfo _1, out int _1)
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

	private void _0024uLc(ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(0);
		int num2 = _1.FunParams.get_Item(1);
		_0024nNb._0024jGD(num, num2, 0, _1: false);
	}

	private bool _0024ULc(ConfigDataItemInfo _1, out int _1)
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
		DateTime dateTime = _0024mNb._0024Jpd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024pNb._0024TFD(_1.FunParams.get_Item(0));
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(dateTime))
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

	private void _0024vLc(int _1, ConfigDataItemInfo _1)
	{
		_0024pNb._0024NFD(_1.FunParams.get_Item(0), _1);
	}

	private bool _0024VLc(ConfigDataItemInfo _1, out int _1)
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
		if (_0024PNb._0024pED() <= 0)
		{
			_1 = 9406;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024wLc(ConfigDataItemInfo _1, out int _1)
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
		if (_0024PNb._0024pED() <= 0)
		{
			_1 = 9406;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024WLc(int _1, ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(0) * _1;
		_0024PNb._0024TED(num);
	}

	private void _0024xLc(int _1, ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(0) * _1;
		_0024PNb._0024TED(num, _1: false);
	}

	private bool _0024XLc(ConfigDataItemInfo _1, out int _1)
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

	private void _0024yLc(int _1, ConfigDataItemInfo _1)
	{
		_0024QNb._0024zAe((JiuruTowerType)_1.FunParams.get_Item(0), _1.FunParams.get_Item(1) * _1);
	}

	private void _0024YLc(int _1, ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(0) * _1;
		_0024rNb._0024dDe(num);
	}

	private bool _0024zLc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunType != ItemFunType.ItemFunType_AddGuildConveneContribution)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024ZLc(int _1, ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(0) * _1;
		_0024rNb._0024eDe(num);
	}

	private bool _0024amc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunType != ItemFunType.ItemFunType_AddSecretsDailyRewardTimes)
		{
			_1 = 3004;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024Amc(int _1, ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count < 1 || _1.FunParams.get_Item(0) <= 0)
		{
			_1 = 3004;
			return false;
		}
		return m_compAbysslChallengeBase._0024yAD(_1 * _1.FunParams.get_Item(0), out _1);
	}

	private void _0024bmc(int _1, ConfigDataItemInfo _1)
	{
		int num = _1.FunParams.get_Item(1) * _1;
		_0024sNb._0024TEe((SecretsCopyType)_1.FunParams.get_Item(0), num);
	}

	private bool _0024Bmc(int _1, out int _1)
	{
		if (_0024mNb._0024ReD().Contains(_1))
		{
			_1 = 12650;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024cmc(int _1, out int _1)
	{
		if (_0024mNb._0024seD().Keys.Contains(_1))
		{
			_1 = 12651;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024Cmc(int _1)
	{
		_0024mNb._0024SeD(_1);
	}

	private void _0024dmc(int _1)
	{
		_0024mNb._0024teD(_1, _0024mNb._0024Jpd());
	}

	private void _0024Dmc(Rarity _1, int _1)
	{
		_0024mNb._0024TeD(_1, _1);
	}

	private bool _0024emc(int _1, ConfigDataItemInfo _1, out int _1)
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
		return _0024ONb._0024zKD(_1.FunParams.get_Item(0), out _1);
	}

	private void _0024Emc(ConfigDataItemInfo _1)
	{
		_0024ONb._0024ZKD(_1.FunParams.get_Item(0));
	}

	private bool _0024fmc(ConfigDataItemInfo _1, int _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		return m_compCliqueChallengeBase._0024HJD(_1.FunParams.First() * _1, out _1);
	}

	private bool _0024Fmc(ConfigDataItemInfo _1, int _1, out int _1)
	{
		if (_1.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		return m_compCliqueChallengeBase._0024IJD(_1.FunParams.First() * _1, out _1);
	}

	private void _0024gmc(ConfigDataItemInfo _1, int _1)
	{
		m_compCliqueChallengeBase._0024iJD(_1.FunParams.First() * _1);
	}

	private void _0024Gmc(ConfigDataItemInfo _1, int _1)
	{
		m_compCliqueChallengeBase._0024jJD(_1.FunParams.First() * _1);
	}

	private void _0024hmc(ConfigDataItemInfo _1)
	{
		_0024nNb._0024AGD(_1.FunParams.First());
	}

	private bool _0024Hmc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count != 1)
		{
			_1 = 3004;
			return false;
		}
		return m_compYunShanBase._0024wKe(_1.FunParams.get_Item(0), _1.ID, out _1);
	}

	private void _0024imc(ConfigDataItemInfo _1, int _1)
	{
		m_compYunShanBase._0024WKe(_1.FunParams.get_Item(0), _1.ID, _1);
	}

	private bool _0024Imc(ConfigDataItemInfo _1, out int _1)
	{
		if (_1.FunParams.Count != 1)
		{
			_1 = 3004;
			return false;
		}
		return _0024mNb._0024yeD(_1.FunParams.get_Item(0), out _1);
	}

	private void _0024jmc(ConfigDataItemInfo _1, int _1)
	{
		_0024mNb._0024YeD(_1.FunParams.get_Item(0), _1);
	}

	private void _0024Jmc(int _1, int _1)
	{
		switch (_1)
		{
		case 1:
			m_compSelfBuildSectBase._0024Efe(_1);
			break;
		case 2:
			m_compSelfBuildSectBase._0024ffe(_1);
			break;
		}
	}
}

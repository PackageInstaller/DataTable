using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompUseItemBase : GamePlayerCompBase, IGamePlayerCompUseItemBase, IGamePlayerUseItemBase, IGamePlayerComp
{
	protected IGamePlayerCompBagBase m_compBagBase;

	private IGamePlayerCompBasicCtxBase _0024frb;

	private IGamePlayerCompCharacterBase _0024Frb;

	private IGamePlayerCompCampsiteBase _0024grb;

	private IGamePlayerCompArenaBase _0024Grb;

	private IGamePlayerCompMountainBase _0024hrb;

	private IGamePlayerCompDelegateMissionBase _0024Hrb;

	private IGamePlayerCompBuddhaBase _0024irb;

	private IGamePlayerCompBattlePassBase _0024Irb;

	private IGamePlayerCompActivityCampBase _0024jrb;

	private IGamePlayerCompJiuruTowerBase _0024Jrb;

	private IGamePlayerCompOperationalActivityBase _0024krb;

	private IGamePlayerCompConditionBase _0024Krb;

	private IGamePlayerCompSecretsDailyCopyBase _0024lrb;

	protected IGamePlayerCompHomeBase m_compHomeBase;

	protected IGamePlayerCompAbysslChallengeBase m_compAbysslChallengeBase;

	protected IGamePlayerCompCliqueChallengeBase m_compCliqueChallengeBase;

	protected IGamePlayerCompYunShanBase m_compYunShanBase;

	protected IGamePlayerCompSelfBuildSectBase m_compSelfBuildSectBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompUseItemBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_compBagBase = _0024NrB()._0024aQD<GamePlayerCompBagBase>("Bag");
		_0024frb = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024Frb = _0024NrB()._0024aQD<GamePlayerCompCharacterBase>("Character");
		_0024grb = _0024NrB()._0024aQD<GamePlayerCompCampsiteBase>("Campsite");
		_0024Grb = _0024NrB()._0024aQD<GamePlayerCompArenaBase>("Arena");
		_0024hrb = _0024NrB()._0024aQD<GamePlayerCompMountainBase>("Mountain");
		_0024Hrb = _0024NrB()._0024aQD<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		_0024irb = _0024NrB()._0024aQD<IGamePlayerCompBuddhaBase>("Buddha");
		_0024jrb = _0024NrB()._0024aQD<IGamePlayerCompActivityCampBase>("ActivityCamp");
		_0024Irb = _0024NrB()._0024aQD<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024Jrb = _0024NrB()._0024aQD<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		_0024krb = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024Krb = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		_0024lrb = _0024NrB()._0024aQD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		m_compHomeBase = _0024NrB()._0024aQD<IGamePlayerCompHomeBase>("Home");
		m_compAbysslChallengeBase = _0024NrB()._0024aQD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		m_compCliqueChallengeBase = _0024NrB()._0024aQD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compYunShanBase = _0024NrB()._0024aQD<IGamePlayerCompYunShanBase>("YunShan");
		m_compSelfBuildSectBase = _0024NrB()._0024aQD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		return true;
	}

	public bool _0024fGD(int p1, int p2, out int p3)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			p3 = 3101;
			return false;
		}
		return _0024Rqc(configDataItemInfo.ItemType, p1, 0L, p2, configDataItemInfo.FunParams, out p3, p7: false);
	}

	protected bool _0024Rqc(ItemType p1, int p2, long p3, int p4, List<int> p5, out int p6, bool p7)
	{
		if (!_0024sqc(p1, p2, p3, p4, p7, out p6))
		{
			return false;
		}
		if (!_0024jre(p1, p2, p4, p5, out p6))
		{
			return false;
		}
		return true;
	}

	private bool _0024sqc(ItemType p1, int p2, long p3, int p4, bool p5, out int p6)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		if (configDataItemInfo == null)
		{
			_0024qrB("使用的物品找不到 type:{0} id:{1} ", p1, p2);
			p6 = 3101;
			return false;
		}
		if (configDataItemInfo.ItemType != p1)
		{
			p6 = 3007;
			return false;
		}
		if (!p5)
		{
			InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p3);
			if (instanceBagItem == null)
			{
				BagItem bagItem = m_compBagBase._0024liD<BagItem>(p1, p2);
				if (bagItem == null)
				{
					p6 = 3002;
					return false;
				}
				if (bagItem.m_count < p4)
				{
					p6 = 3002;
					return false;
				}
				if (bagItem.IsLocked)
				{
					p6 = 3010;
					return false;
				}
			}
			else
			{
				if (instanceBagItem.m_type != p1 || instanceBagItem.m_itemId != p2)
				{
					p6 = 3007;
					return false;
				}
				if (instanceBagItem.m_count < p4)
				{
					p6 = 3002;
					return false;
				}
				if (!m_compBagBase._0024ziD(p3))
				{
					p6 = 3002;
					return false;
				}
			}
		}
		if (!_0024Krb._0024cQD(configDataItemInfo.UseCondition, out p6))
		{
			return false;
		}
		p6 = 0;
		return true;
	}

	protected virtual bool _0024jre(ItemType p1, int p2, int p3, List<int> p4, out int p5)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		switch (p1)
		{
		case ItemType.ItemType_MountainArtifact:
		{
			ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(p2);
			if (configDataMountainItemInfo.Type == MountainItemType.MountainItemType_Resurgence)
			{
				int p6 = ((p4 != null && p4.Count > 0) ? p4.get_Item(0) : 0);
				return _0024hrb._0024Yje(out p5, p6);
			}
			_0024qrB("FunType:{0} NotImplement", configDataMountainItemInfo.Type);
			p5 = 3101;
			return false;
		}
		case ItemType.ItemType_Shenlinjindan:
			return _0024vqc(p2, p3, p4, out p5);
		default:
			switch (configDataItemInfo.FunType)
			{
			case ItemFunType.ItemFunType_AddCharacterExp:
				return _0024wqc(p3, configDataItemInfo, p4, out p5);
			case ItemFunType.ItemFunType_AddEnergy:
				return _0024xqc(p3, configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddPlayerExp:
				return _0024yqc(p3, configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddCampPlayerExp:
				return _0024zqc(p3, configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddArenaTicket:
				return _0024aQc(p3, configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddArenaExp:
				return _0024bQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddPet:
				return _0024CQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddFrame:
				return _0024DQc(p3, configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_DecDelegateMissionTime:
				return _0024EQc(p4, configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_TriggerDialog:
				return _0024FQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddBuddhaAffixPoint:
				return _0024GQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddBattlePassExp:
				return _0024HQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_BPWeekTaskAddExp:
				return _0024iQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddJiuruTowerLeftTimes:
				return _0024JQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddFestiveVale:
				return _0024Sqc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddGuildConveneContribution:
				return _0024lQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddSecretsDailyRewardTimes:
				return _0024mQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddAbysslChallengeSweepNum:
				return _0024MQc(p3, configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddTitle:
				return _0024NQc(configDataItemInfo.ID, out p5);
			case ItemFunType.ItemFunType_AddBadge:
				return _0024oQc(configDataItemInfo.ID, out p5);
			case ItemFunType.ItemFunType_AddCliqueChallengeSweep:
				return _0024rQc(configDataItemInfo, p3, out p5);
			case ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes:
				return _0024RQc(configDataItemInfo, p3, out p5);
			case ItemFunType.ItemFunType_AddPrize:
				p5 = 0;
				return true;
			case ItemFunType.ItemFunType_UnlockDelegateMission:
				return _0024qQc(p3, configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_AddYunShanGuard:
				return _0024TQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_UnlockHeadIcon:
				return _0024UQc(configDataItemInfo, out p5);
			case ItemFunType.ItemFunType_UnlockHomeMusicGameSong:
			case ItemFunType.ItemFunType_UnlockHomeBGMSong:
			case ItemFunType.ItemFunType_UnlockHomeCookingRecipes:
			case ItemFunType.ItemFunType_SBSectHomePlaqueUnlock:
			case ItemFunType.ItemFunType_UnlockCamp:
			case ItemFunType.ItemFunType_GenerateHuanShouCrystal:
			case ItemFunType.ItemFunType_UnlockKillEffectSkin:
				p5 = 0;
				return true;
			default:
				_0024qrB("FunType:{0} NotImplement", configDataItemInfo.FunType);
				p5 = 3101;
				return false;
			}
		}
	}

	private bool _0024Sqc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1.FunParams == null || p1.FunParams.Count < 1)
		{
			p2 = 3004;
			return false;
		}
		if (p1.FunType != ItemFunType.ItemFunType_AddFestiveVale)
		{
			p2 = 3007;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected virtual bool _0024KED(ItemType p1, int p2, long p3, int p4, List<int> p5, List<BagItem> p6, out int p7, GameFunctionType p8, string p9)
	{
		p7 = 0;
		switch (p1)
		{
		case ItemType.ItemType_MountainArtifact:
		{
			ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(p2);
			if (configDataMountainItemInfo.Type == MountainItemType.MountainItemType_Resurgence)
			{
				int p10 = ((p5 != null && p5.Count > 0) ? p5.get_Item(0) : 0);
				_0024cQc(p10);
				return true;
			}
			_0024qrB("FunType:{0} NotImplement", configDataMountainItemInfo.Type);
			p7 = 6412;
			return false;
		}
		case ItemType.ItemType_Shenlinjindan:
			return _0024Vqc(p2, p5, out p7);
		default:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
			if (configDataItemInfo == null)
			{
				_0024qrB("使用的物品找不到 type:{0} id:{1} ", p1, p2);
				p7 = 3005;
				return false;
			}
			switch (configDataItemInfo.FunType)
			{
			case ItemFunType.ItemFunType_AddCharacterExp:
				_0024Wqc(p4, configDataItemInfo, p5);
				break;
			case ItemFunType.ItemFunType_AddEnergy:
				_0024Xqc(p4, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddPlayerExp:
				_0024Yqc(p4, configDataItemInfo, p9);
				break;
			case ItemFunType.ItemFunType_AddCampPlayerExp:
				_0024Zqc(p4, configDataItemInfo, p8, p9);
				break;
			case ItemFunType.ItemFunType_AddArenaTicket:
				_0024AQc(p4, configDataItemInfo, p8);
				break;
			case ItemFunType.ItemFunType_AddArenaExp:
				_0024BQc(p4, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddPet:
				_0024dQc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddFrame:
				_0024eQc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_DecDelegateMissionTime:
				_0024fQc(p5, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_TriggerDialog:
				_0024gQc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddBuddhaAffixPoint:
				_0024hQc(p4, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddBattlePassExp:
				_0024IQc(p4, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_BPWeekTaskAddExp:
				_0024jQc(p4, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddJiuruTowerLeftTimes:
				_0024kQc(p4, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddFestiveVale:
				_0024KQc(p4, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddGuildConveneContribution:
				_0024LQc(p4, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddSecretsDailyRewardTimes:
				_0024nQc(p4, configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_UnlockHomeMusicGameSong:
				configDataItemInfo.FunParams.ForEach((int p11) =>
				{
					m_compHomeBase._0024Rhe(p11);
				});
				break;
			case ItemFunType.ItemFunType_UnlockHomeBGMSong:
				configDataItemInfo.FunParams.ForEach((int p11) =>
				{
					m_compHomeBase._0024she(p11);
				});
				break;
			case ItemFunType.ItemFunType_UnlockHomeCookingRecipes:
				configDataItemInfo.FunParams.ForEach((int p11) =>
				{
					m_compHomeBase._0024the(p11);
				});
				break;
			case ItemFunType.ItemFunType_AddAbysslChallengeSweepNum:
				m_compAbysslChallengeBase._0024VGD(p4);
				break;
			case ItemFunType.ItemFunType_AddTitle:
				_0024OQc(configDataItemInfo.ID);
				break;
			case ItemFunType.ItemFunType_AddBadge:
				_0024pQc(configDataItemInfo.ID);
				break;
			case ItemFunType.ItemFunType_AddPrize:
				_0024PQc(configDataItemInfo.Rarity, p4);
				break;
			case ItemFunType.ItemFunType_UnlockDelegateMission:
				_0024QQc(configDataItemInfo);
				break;
			case ItemFunType.ItemFunType_AddCliqueChallengeSweep:
				_0024sQc(configDataItemInfo, p4);
				break;
			case ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes:
				_0024SQc(configDataItemInfo, p4);
				break;
			case ItemFunType.ItemFunType_AddYunShanGuard:
				_0024uQc(configDataItemInfo, p4);
				break;
			case ItemFunType.ItemFunType_UnlockHeadIcon:
				_0024vQc(configDataItemInfo, p4);
				break;
			case ItemFunType.ItemFunType_SBSectHomePlaqueUnlock:
				if (p5 != null && p5.Count == 2)
				{
					_0024VQc(p5.get_Item(0), p5.get_Item(1));
				}
				break;
			case ItemFunType.ItemFunType_UnlockCamp:
				_0024tQc(configDataItemInfo);
				break;
			default:
				_0024qrB("FunType:{0} NotImplement", configDataItemInfo.FunType);
				break;
			}
			return true;
		}
		}
	}

	protected void _0024Uqc(ItemType p1, int p2, int p3, long p4, string p5)
	{
		if (m_compBagBase._0024LiD<InstanceBagItem>(p4) != null)
		{
			m_compBagBase._0024qiD(p4, p3, GameFunctionType.GameFunctionType_UseItem, p5);
		}
		else
		{
			m_compBagBase._0024OiD(p1, p2, p3, GameFunctionType.GameFunctionType_UseItem, p5);
		}
	}

	private bool _0024vqc(int p1, int p2, List<int> p3, out int p4)
	{
		p4 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(p1) == null)
		{
			p4 = 3022;
			return false;
		}
		if (p2 != 1)
		{
			p4 = 3023;
			return false;
		}
		if (p3 == null || p3.Count != 1)
		{
			p4 = 3004;
			return false;
		}
		return _0024Frb._0024cND(p3.get_Item(0), p1, out p4);
	}

	private bool _0024Vqc(int p1, List<int> p2, out int p3)
	{
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(p1);
		int p4 = p2.get_Item(0);
		return _0024Frb._0024CND(p4, configDataShenlinjindanInfo, out p3);
	}

	private bool _0024wqc(int p1, ConfigDataItemInfo p2, List<int> p3, out int p4)
	{
		if (p3 == null || p3.Count < 1)
		{
			p4 = 3004;
			return false;
		}
		if (p2.FunType != ItemFunType.ItemFunType_AddCharacterExp)
		{
			p4 = 3004;
			return false;
		}
		int p5 = p3.get_Item(0);
		if (_0024Frb._0024snD(p5) == null)
		{
			p4 = 3200;
			return false;
		}
		p4 = 0;
		return true;
	}

	private void _0024Wqc(int p1, ConfigDataItemInfo p2, List<int> p3)
	{
		if (p2.FunParams.Count > 0)
		{
			IStaticActor staticActor = _0024Frb._0024snD(p3.get_Item(0));
			int num = p2.FunParams.get_Item(0) * p1;
			staticActor._0024fmd(num, GameFunctionType.GameFunctionType_UseItem);
			_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.CharacterUseAddExpItem, p3.get_Item(0), num));
		}
	}

	private bool _0024xqc(int p1, ConfigDataItemInfo p2, out int p3)
	{
		if (p2.FunParams.Count < 1)
		{
			p3 = 3004;
			return false;
		}
		p3 = 0;
		return true;
	}

	private void _0024Xqc(int p1, ConfigDataItemInfo p2)
	{
		_0024frb._0024DkD(p2.FunParams.get_Item(0) * p1, GameFunctionType.GameFunctionType_UseItem, p3: true);
	}

	private bool _0024yqc(int p1, ConfigDataItemInfo p2, out int p3)
	{
		if (p2.FunParams.Count < 1)
		{
			p3 = 3004;
			return false;
		}
		p3 = 0;
		return true;
	}

	private void _0024Yqc(int p1, ConfigDataItemInfo p2, string p3)
	{
		_0024frb._0024dkD(p1 * p2.FunParams.get_Item(0), GameFunctionType.GameFunctionType_UseItem, p3);
	}

	private bool _0024zqc(int p1, ConfigDataItemInfo p2, out int p3)
	{
		if (p2.FunParams.Count < 2)
		{
			p3 = 3004;
			return false;
		}
		p3 = 0;
		return true;
	}

	private void _0024Zqc(int p1, ConfigDataItemInfo p2, GameFunctionType p3, string p4)
	{
		if (p2.FunParams.get_Item(1) == 0)
		{
			_0024grb._0024GMD(p1 * p2.FunParams.get_Item(0), p3, p4);
			return;
		}
		int p5 = p1 * p2.FunParams.get_Item(0);
		int p6 = p2.FunParams.get_Item(1);
		_0024jrb._0024ShD(p6, p5, p3, p4);
	}

	private bool _0024aQc(int p1, ConfigDataItemInfo p2, out int p3)
	{
		if (p2.FunParams.Count < 1)
		{
			p3 = 3004;
			return false;
		}
		p3 = 0;
		return true;
	}

	private void _0024AQc(int p1, ConfigDataItemInfo p2, GameFunctionType p3)
	{
		_0024Grb._0024rHD(p1 * p2.FunParams.get_Item(0), p3);
	}

	private bool _0024bQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1.FunParams.Count < 1)
		{
			p2 = 3004;
			return false;
		}
		p2 = 0;
		return true;
	}

	private void _0024BQc(int p1, ConfigDataItemInfo p2)
	{
		_0024Grb._0024YHD(p1 * p2.FunParams.get_Item(0));
	}

	private void _0024cQc(int p1)
	{
		_0024hrb._0024zje(p1);
	}

	private bool _0024CQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1.FunParams.Count < 1)
		{
			p2 = 3004;
			return false;
		}
		ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(p1.FunParams.get_Item(0));
		if (configDataPetInfo == null)
		{
			p2 = 3101;
			return false;
		}
		int iD = configDataPetInfo.ID;
		return _0024frb._0024nJD(iD, out p2);
	}

	private void _0024dQc(ConfigDataItemInfo p1)
	{
		ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(p1.FunParams.get_Item(0));
		_0024frb._0024NJD(configDataPetInfo.ID, out var _);
	}

	private bool _0024DQc(int p1, ConfigDataItemInfo p2, out int p3)
	{
		if (p2.FunParams.Count < 1)
		{
			p3 = 3004;
			return false;
		}
		int p4 = p2.FunParams.get_Item(0);
		if (ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(p4) == null)
		{
			p3 = 3101;
			return false;
		}
		if (p1 != 1)
		{
			p3 = -107;
			return false;
		}
		return _0024frb._0024MJD(p4, out p3);
	}

	private void _0024eQc(ConfigDataItemInfo p1)
	{
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(p1.FunParams.get_Item(0));
		_0024frb._0024mJD(configDataHeadFrameInfo.ID, out var _);
	}

	private bool _0024EQc(List<int> p1, ConfigDataItemInfo p2, out int p3)
	{
		p3 = 0;
		if (p1.Count < 1)
		{
			p3 = 3004;
			return false;
		}
		if (p2.FunParams.Count < 1)
		{
			p3 = 3004;
			return false;
		}
		int p4 = p1.get_Item(0);
		if (!_0024Hrb._0024OrD(p4, out p3))
		{
			return false;
		}
		return true;
	}

	private void _0024fQc(List<int> p1, ConfigDataItemInfo p2)
	{
		int p3 = p1.get_Item(0);
		int p4 = p2.FunParams.get_Item(0);
		_0024Hrb._0024srD(p3, p4, out var _);
	}

	private bool _0024FQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = 3101;
			return false;
		}
		if (p1.FunParams.Count < 2)
		{
			p2 = 3004;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(p1.FunParams.get_Item(0)) == null)
		{
			p2 = 5412;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p1.FunParams.get_Item(1)) == null)
		{
			p2 = 5413;
			return false;
		}
		p2 = 0;
		return true;
	}

	private void _0024gQc(ConfigDataItemInfo p1)
	{
		int p2 = p1.FunParams.get_Item(0);
		int p3 = p1.FunParams.get_Item(1);
		_0024grb._0024JMD(p2, p3, 0, p4: false);
	}

	private bool _0024GQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = 3101;
			return false;
		}
		if (p1.FunParams.Count < 1)
		{
			p2 = 3004;
			return false;
		}
		DateTime p3 = _0024frb._0024PUd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024irb._0024uLD(p1.FunParams.get_Item(0));
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(p3))
		{
			p2 = 8001;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1.FunParams.get_Item(0)) == null)
		{
			p2 = 8014;
			return false;
		}
		p2 = 0;
		return true;
	}

	private void _0024hQc(int p1, ConfigDataItemInfo p2)
	{
		_0024irb._0024oLD(p2.FunParams.get_Item(0), p1);
	}

	private bool _0024HQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = 3101;
			return false;
		}
		if (p1.FunParams.Count < 1)
		{
			p2 = 3004;
			return false;
		}
		if (_0024Irb._0024PKD() <= 0)
		{
			p2 = 9406;
			return false;
		}
		p2 = 0;
		return true;
	}

	private bool _0024iQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = 3101;
			return false;
		}
		if (p1.FunParams.Count < 1)
		{
			p2 = 3004;
			return false;
		}
		if (_0024Irb._0024PKD() <= 0)
		{
			p2 = 9406;
			return false;
		}
		p2 = 0;
		return true;
	}

	private void _0024IQc(int p1, ConfigDataItemInfo p2)
	{
		int p3 = p2.FunParams.get_Item(0) * p1;
		_0024Irb._0024uKD(p3);
	}

	private void _0024jQc(int p1, ConfigDataItemInfo p2)
	{
		int p3 = p2.FunParams.get_Item(0) * p1;
		_0024Irb._0024uKD(p3, p2: false);
	}

	private bool _0024JQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1.FunParams.Count < 2)
		{
			p2 = 3004;
			return false;
		}
		if (!Enum.IsDefined(typeof(JiuruTowerType), p1.FunParams.get_Item(0)))
		{
			p2 = 3004;
			return false;
		}
		p2 = 0;
		return true;
	}

	private void _0024kQc(int p1, ConfigDataItemInfo p2)
	{
		_0024Jrb._0024hie((JiuruTowerType)p2.FunParams.get_Item(0), p2.FunParams.get_Item(1) * p1);
	}

	private void _0024KQc(int p1, ConfigDataItemInfo p2)
	{
		int p3 = p2.FunParams.get_Item(0) * p1;
		_0024krb._0024ele(p3);
	}

	private bool _0024lQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1.FunType != ItemFunType.ItemFunType_AddGuildConveneContribution)
		{
			p2 = 3004;
			return false;
		}
		p2 = 0;
		return true;
	}

	private void _0024LQc(int p1, ConfigDataItemInfo p2)
	{
		int p3 = p2.FunParams.get_Item(0) * p1;
		_0024krb._0024fle(p3);
	}

	private bool _0024mQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1.FunType != ItemFunType.ItemFunType_AddSecretsDailyRewardTimes)
		{
			p2 = 3004;
			return false;
		}
		p2 = 0;
		return true;
	}

	private bool _0024MQc(int p1, ConfigDataItemInfo p2, out int p3)
	{
		if (p2.FunParams.Count < 1 || p2.FunParams.get_Item(0) <= 0)
		{
			p3 = 3004;
			return false;
		}
		return m_compAbysslChallengeBase._0024YGD(p1 * p2.FunParams.get_Item(0), out p3);
	}

	private void _0024nQc(int p1, ConfigDataItemInfo p2)
	{
		int p3 = p2.FunParams.get_Item(1) * p1;
		_0024lrb._0024Ume((SecretsCopyType)p2.FunParams.get_Item(0), p3);
	}

	private bool _0024NQc(int p1, out int p2)
	{
		if (_0024frb._0024skD().Contains(p1))
		{
			p2 = 12650;
			return false;
		}
		p2 = 0;
		return true;
	}

	private bool _0024oQc(int p1, out int p2)
	{
		if (_0024frb._0024SkD().Keys.Contains(p1))
		{
			p2 = 12651;
			return false;
		}
		p2 = 0;
		return true;
	}

	private void _0024OQc(int p1)
	{
		_0024frb._0024tkD(p1);
	}

	private void _0024pQc(int p1)
	{
		_0024frb._0024TkD(p1, _0024frb._0024PUd());
	}

	private void _0024PQc(Rarity p1, int p2)
	{
		_0024frb._0024ukD(p1, p2);
	}

	private bool _0024qQc(int p1, ConfigDataItemInfo p2, out int p3)
	{
		if (p1 > 1)
		{
			p3 = 3023;
			return false;
		}
		if (p2.FunParams.Count != 1)
		{
			p3 = 3004;
			return false;
		}
		return _0024Hrb._0024rrD(p2.FunParams.get_Item(0), out p3);
	}

	private void _0024QQc(ConfigDataItemInfo p1)
	{
		_0024Hrb._0024RrD(p1.FunParams.get_Item(0));
	}

	private bool _0024rQc(ConfigDataItemInfo p1, int p2, out int p3)
	{
		if (p1.FunParams.Count < 1)
		{
			p3 = 3004;
			return false;
		}
		return m_compCliqueChallengeBase._0024ZPD(p1.FunParams.First() * p2, out p3);
	}

	private bool _0024RQc(ConfigDataItemInfo p1, int p2, out int p3)
	{
		if (p1.FunParams.Count < 1)
		{
			p3 = 3004;
			return false;
		}
		return m_compCliqueChallengeBase._0024AqD(p1.FunParams.First() * p2, out p3);
	}

	private void _0024sQc(ConfigDataItemInfo p1, int p2)
	{
		m_compCliqueChallengeBase._0024aqD(p1.FunParams.First() * p2);
	}

	private void _0024SQc(ConfigDataItemInfo p1, int p2)
	{
		m_compCliqueChallengeBase._0024bqD(p1.FunParams.First() * p2);
	}

	private void _0024tQc(ConfigDataItemInfo p1)
	{
		_0024grb._0024bMD(p1.FunParams.First());
	}

	private bool _0024TQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1.FunParams.Count != 1)
		{
			p2 = 3004;
			return false;
		}
		return m_compYunShanBase._0024fSe(p1.FunParams.get_Item(0), p1.ID, out p2);
	}

	private void _0024uQc(ConfigDataItemInfo p1, int p2)
	{
		m_compYunShanBase._0024FSe(p1.FunParams.get_Item(0), p1.ID, p2);
	}

	private bool _0024UQc(ConfigDataItemInfo p1, out int p2)
	{
		if (p1.FunParams.Count != 1)
		{
			p2 = 3004;
			return false;
		}
		return _0024frb._0024YkD(p1.FunParams.get_Item(0), out p2);
	}

	private void _0024vQc(ConfigDataItemInfo p1, int p2)
	{
		_0024frb._0024zkD(p1.FunParams.get_Item(0), p2);
	}

	private void _0024VQc(int p1, int p2)
	{
		switch (p1)
		{
		case 1:
			m_compSelfBuildSectBase._0024FMe(p2);
			break;
		case 2:
			m_compSelfBuildSectBase._0024gMe(p2);
			break;
		}
	}
}

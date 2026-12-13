using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSelfBuildSectBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompSelfBuildSectBase, IGamePlayerComp, IGamePlayerSelfBuildSectBase, IGameEventPipeListener, ICustomizedProviderForBattle, ISBSectHuanShouPrefabInstanceEnv, ISBSectHuanShouCrystalInstanceEnv
{
	private uint _0024OLb;

	private uint _0024pLb = _0024PLb;

	private static uint _0024PLb = 10000u;

	private static List<GameEventIdDefine> _0024qLb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.CharacterAdd,
		GameEventIdDefine.ItemRemove,
		GameEventIdDefine.CharacterBattlePowerUp,
		GameEventIdDefine.CharacterLearnSkill,
		GameEventIdDefine.CompleteMission
	};

	private Dictionary<long, int> _0024QLb = new Dictionary<long, int>();

	private Dictionary<long, int> _0024rLb = new Dictionary<long, int>();

	protected Dictionary<int, IStaticActor> m_sbsectActorCache = new Dictionary<int, IStaticActor>();

	private ISelfBuildSectDataContainerBase _0024RLb;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerFuncOpenBase m_compGameFunBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompGuildBase m_compGuildBase;

	protected IOperateLog m_operateLog;

	protected Dictionary<ulong, SBSectChallengeReportInfo> m_reports = new Dictionary<ulong, SBSectChallengeReportInfo>();

	protected IPropertiesCalculaterPool m_propertiesCalculaterPool;

	protected List<SBSectHuanShouPrefabInstance> m_prefabInstanceSlots = new List<SBSectHuanShouPrefabInstance>();

	protected Dictionary<long, SBSectHuanShouCrystalInstance> m_crystalInstanceDict = new Dictionary<long, SBSectHuanShouCrystalInstance>();

	protected DateTime m_lastHuanShouSnapshotTickTime;

	protected int s_HuanShouSnapshotTickPeriodSeconds = 60;

	private Dictionary<int, SBSectBattleSceneGridManager> _0024sLb;

	private readonly ListPool<SBSectBattleGrid> _0024SLb = new ListPool<SBSectBattleGrid>();

	private OrganSurgeryEffectManager _0024tLb;

	protected int m_cachedLevel;

	public override string GetName()
	{
		return "SelfBuildSect";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024RLb = _0024kPB()._0024Dmd();
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compGameFunBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024kPB()._0024ikD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compGuildBase = _0024kPB()._0024ikD<IGamePlayerCompGuildBase>("Guild");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compPipeBase._0024ZMD(this);
		_0024Lec();
		_0024yec();
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024Aec();
			_0024AEc();
			_0024xDc();
			m_compMissionBase._0024Pbe();
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		m_compBasicCtxBase.EventOnCurrencyChange += (CurrencyType currencyType, long num2) =>
		{
			if (currencyType == CurrencyType.CurrencyType_SBSectReputation)
			{
				int num = _0024Yec();
				if (num != m_cachedLevel)
				{
					List<SBSReputationUnlockInfo> sBSectReputationUnlockInfos = ConfigDataSBSectReputationInfo.GetSBSectReputationUnlockInfos(_0024RLb._0024kze(), m_cachedLevel, num);
					if (sBSectReputationUnlockInfos != null)
					{
						foreach (SBSReputationUnlockInfo item in sBSectReputationUnlockInfos)
						{
							if (item.UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City)
							{
								_0024gDc(item.Param1);
							}
						}
					}
					List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(_0024RLb._0024kze());
					if (seasonAllHuanShouResourcePoint != null)
					{
						foreach (ConfigDataSBSectHuanShouResourcePointInfo item2 in seasonAllHuanShouResourcePoint)
						{
							if (!(_0024RLb._0024YZe(item2.ID) != DateTime.MinValue) && num >= item2.UnlockSectLevel)
							{
								_0024RLb._0024yZe(item2.ID, m_compBasicCtxBase._0024Jpd());
							}
						}
					}
					m_cachedLevel = num;
					_0024Xec(num);
				}
			}
		};
		_0024aec();
		m_compMissionBase._0024Pbe();
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compBasicCtxBase == null)
		{
			return;
		}
		m_compBasicCtxBase.EventOnDailyRefresh -= () =>
		{
			_0024Aec();
			_0024AEc();
			_0024xDc();
			m_compMissionBase._0024Pbe();
		};
		m_compBasicCtxBase.EventOnCurrencyChange -= (CurrencyType currencyType, long num2) =>
		{
			if (currencyType == CurrencyType.CurrencyType_SBSectReputation)
			{
				int num = _0024Yec();
				if (num != m_cachedLevel)
				{
					List<SBSReputationUnlockInfo> sBSectReputationUnlockInfos = ConfigDataSBSectReputationInfo.GetSBSectReputationUnlockInfos(_0024RLb._0024kze(), m_cachedLevel, num);
					if (sBSectReputationUnlockInfos != null)
					{
						foreach (SBSReputationUnlockInfo item in sBSectReputationUnlockInfos)
						{
							if (item.UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City)
							{
								_0024gDc(item.Param1);
							}
						}
					}
					List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(_0024RLb._0024kze());
					if (seasonAllHuanShouResourcePoint != null)
					{
						foreach (ConfigDataSBSectHuanShouResourcePointInfo item2 in seasonAllHuanShouResourcePoint)
						{
							if (!(_0024RLb._0024YZe(item2.ID) != DateTime.MinValue) && num >= item2.UnlockSectLevel)
							{
								_0024RLb._0024yZe(item2.ID, m_compBasicCtxBase._0024Jpd());
							}
						}
					}
					m_cachedLevel = num;
					_0024Xec(num);
				}
			}
		};
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		_0024ZDc();
		_0024ddc(_1);
		_0024Ddc(_1);
	}

	private void _0024ddc(uint _1)
	{
		_0024OLb += _1;
		if (_0024OLb >= 10000)
		{
			_0024OLb = 0u;
			_0024bEc();
		}
	}

	private void _0024Ddc(uint _1)
	{
		_0024pLb += _1;
		if (_0024pLb >= _0024PLb)
		{
			_0024pLb = 0u;
			_0024hdc();
		}
	}

	public bool _0024ZXD()
	{
		if (!_0024ByD(out var ))
		{
			return false;
		}
		if (!_0024RLb._0024gze())
		{
			 = 13506;
			return false;
		}
		return true;
	}

	public IStaticActor _0024ayD(int _1)
	{
		if (!_0024RLb._0024JYe())
		{
			return null;
		}
		IStaticActor value = null;
		if (m_sbsectActorCache.TryGetValue(_1, out value))
		{
			return value;
		}
		SBSectCharacterInfo sBSectCharacterInfo = _0024RLb._0024cze(_1);
		if (sBSectCharacterInfo == null)
		{
			sBSectCharacterInfo = SBSectCharacterInfo._0024Flb(_1);
		}
		value = _0024edc(_1, sBSectCharacterInfo);
		if (value == null)
		{
			return null;
		}
		m_sbsectActorCache.set_Item(_1, value);
		return value;
	}

	protected IStaticActor _0024edc(int _1, SBSectCharacterInfo _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		if (staticActor == null)
		{
			return null;
		}
		if (_1 == null)
		{
			_1 = SBSectCharacterInfo._0024Flb(_1);
		}
		IStaticActor staticActor2 = null;
		if (_0024RLb._0024PYe())
		{
			if (_0024RLb._0024rYe(_1))
			{
				SBSectShiTuType sBSectShiTuType = _0024RLb._0024RYe(_1);
				return SelfBuildActorHelper._0024Mfc(staticActor, sBSectShiTuType, _0024RLb._0024tYe(), _1, (long num) =>
				{
					SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(num);
					return (soulItemInfo == null) ? null : ((SoulItemInfo)soulItemInfo._0024bCd());
				}, (long num) =>
				{
					InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(num);
					return (instanceBagItem == null) ? null : ((InstanceBagItem)instanceBagItem._0024bCd());
				});
			}
			return SelfBuildActorHelper._0024nfc(staticActor, _1, (long num) =>
			{
				SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(num);
				return (soulItemInfo == null) ? null : ((SoulItemInfo)soulItemInfo._0024bCd());
			}, (long num) =>
			{
				InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(num);
				return (instanceBagItem == null) ? null : ((InstanceBagItem)instanceBagItem._0024bCd());
			});
		}
		return SelfBuildActorHelper._0024nfc(staticActor, _1, (long num) =>
		{
			SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(num);
			return (soulItemInfo == null) ? null : ((SoulItemInfo)soulItemInfo._0024bCd());
		}, (long num) =>
		{
			InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(num);
			return (instanceBagItem == null) ? null : ((InstanceBagItem)instanceBagItem._0024bCd());
		});
	}

	private SoulItemInfo _0024Edc(long _1)
	{
		SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			return null;
		}
		return (SoulItemInfo)soulItemInfo._0024bCd();
	}

	private InstanceBagItem _0024fdc(long _1)
	{
		InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(_1);
		if (instanceBagItem == null)
		{
			return null;
		}
		return (InstanceBagItem)instanceBagItem._0024bCd();
	}

	public IEnumerable<IStaticActor> _0024AyD()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024RLb._0024JYe())
		{
			return list;
		}
		foreach (SBSectCharacterInfo item in _0024RLb._0024Aze())
		{
			IStaticActor staticActor = _0024ayD(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public bool _0024byD(out int _1)
	{
		if (!m_compGameFunBase._0024lpD(GameFunctionType.GameFunctionType_SelfBuildSect, out _1))
		{
			return false;
		}
		if (!_0024RLb._0024JYe())
		{
			_1 = 13501;
			return false;
		}
		return true;
	}

	public bool _0024ByD(out int _1)
	{
		if (!_0024byD(out _1))
		{
			return false;
		}
		if (!_0024qyD())
		{
			_1 = 13504;
			return false;
		}
		return true;
	}

	public bool _0024cyD(out int _1)
	{
		if (!_0024byD(out _1))
		{
			return false;
		}
		if (!_0024QyD())
		{
			_1 = 13505;
			return false;
		}
		return true;
	}

	public bool _0024CyD(out int _1)
	{
		if (!_0024byD(out _1))
		{
			return false;
		}
		if (!_0024OyD())
		{
			_1 = 13531;
			return false;
		}
		if (SelfBuildSectSeasonHelper._0024Jlb(_0024RLb._0024ize()))
		{
			_1 = 13531;
			return false;
		}
		return true;
	}

	public bool _0024dyD(out int _1)
	{
		_1 = 0;
		if (!m_compGameFunBase._0024lpD(GameFunctionType.GameFunctionType_SelfBuildSect, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024Fdc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectHomeStyleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectHomeStyleInfo())
		{
			ConfigDataSelfBuildSectHomeStyleInfo value = item.Value;
			if (value.Locked <= 0)
			{
				_0024RLb._0024vYe(value.ID);
			}
		}
		if (_0024RLb._0024TYe() == 0)
		{
			_0024RLb._0024wYe(ConfigDataSelfBuildSectHomeStyleInfo.DefaultHomeStyleId);
		}
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectPlaqueStyleInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectPlaqueStyleInfo())
		{
			ConfigDataSelfBuildSectPlaqueStyleInfo value2 = item2.Value;
			if (value2.Locked <= 0)
			{
				_0024RLb._0024XYe(value2.ID);
				if (_0024RLb._0024WYe() == 0)
				{
					_0024RLb._0024YYe(value2.ID);
				}
			}
		}
		m_compMissionBase._0024Pbe();
	}

	protected void _0024gdc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectHomeStyleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectHomeStyleInfo())
		{
			ConfigDataSelfBuildSectHomeStyleInfo value = item.Value;
			if (value.Locked <= 0 && !_0024RLb._0024UYe(value.ID))
			{
				_0024RLb._0024vYe(value.ID);
			}
		}
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectPlaqueStyleInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectPlaqueStyleInfo())
		{
			ConfigDataSelfBuildSectPlaqueStyleInfo value2 = item2.Value;
			if (value2.Locked <= 0 && !_0024RLb._0024xYe(value2.ID))
			{
				_0024RLb._0024XYe(value2.ID);
			}
		}
		m_compMissionBase._0024Pbe();
	}

	public bool _0024DyD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024byD(out _1))
		{
			return false;
		}
		ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(_1);
		if (configDataSelfBuildSectHomeStyleInfo == null)
		{
			_1 = 13512;
			return false;
		}
		if (_0024RLb._0024TYe() == _1)
		{
			_1 = 13514;
			return false;
		}
		if (!_0024RLb._0024UYe(_1))
		{
			_1 = 13513;
			return false;
		}
		if (configDataSelfBuildSectHomeStyleInfo.IsTimeLimited() && !configDataSelfBuildSectHomeStyleInfo.IsTimeValid(m_compBasicCtxBase._0024Jpd()))
		{
			_1 = 13538;
			return false;
		}
		return true;
	}

	protected void _0024Gdc(int _1)
	{
		_0024RLb._0024wYe(_1);
		_0024vDc();
	}

	protected void _0024hdc()
	{
		int num = _0024RLb._0024TYe();
		if (num > 0)
		{
			ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(num);
			if (configDataSelfBuildSectHomeStyleInfo != null && configDataSelfBuildSectHomeStyleInfo.IsTimeLimited() && !configDataSelfBuildSectHomeStyleInfo.IsTimeValid(m_compBasicCtxBase._0024Jpd()))
			{
				_0024Gdc(ConfigDataSelfBuildSectHomeStyleInfo.DefaultHomeStyleId);
			}
		}
	}

	public bool _0024eyD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024byD(out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(_1) == null)
		{
			_1 = 13515;
			return false;
		}
		if (_0024RLb._0024WYe() == _1)
		{
			_1 = 13517;
			return false;
		}
		if (!_0024RLb._0024xYe(_1))
		{
			_1 = 13516;
			return false;
		}
		return true;
	}

	protected void _0024Hdc(int _1)
	{
		_0024RLb._0024YYe(_1);
		_0024vDc();
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.SBSectPlaqueStyleChange));
	}

	public bool _0024EyD(out int _1)
	{
		_1 = 0;
		if (!_0024byD(out _1))
		{
			return false;
		}
		if (!m_compGameFunBase._0024lpD(GameFunctionType.GameFunctionType_SelfBuildShiTu, out _1))
		{
			return false;
		}
		if (_0024UyD())
		{
			_1 = 13537;
			return false;
		}
		return true;
	}

	public bool _0024fyD(Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024EyD(out _1))
		{
			return false;
		}
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectShiFuInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectShiFuInfo())
		{
			num2++;
			if (_1.TryGetValue(item.Key, out var value) && value > 0)
			{
				if (!_0024RLb._0024bze(value))
				{
					_1 = -33;
					return false;
				}
				if (_0024RLb._0024rYe(value))
				{
					_1 = -33;
					return false;
				}
				num++;
			}
		}
		if (_1.Count != num2)
		{
			if (_0024RLb._0024PYe())
			{
				_1 = 13547;
			}
			else
			{
				_1 = 13507;
			}
			return false;
		}
		if (num != num2)
		{
			if (_0024RLb._0024PYe())
			{
				_1 = 13547;
			}
			else
			{
				_1 = 13507;
			}
			return false;
		}
		foreach (KeyValuePair<int, int> item2 in _1)
		{
			if (!_0024RLb._0024QYe(item2.Value))
			{
				IStaticActor staticActor = _0024ayD(item2.Value);
				if (staticActor == null)
				{
					_1 = -33;
					return false;
				}
				if (!_0024NyD(staticActor, out var _))
				{
					_1 = 13508;
					return false;
				}
			}
		}
		return true;
	}

	protected IStaticActor _0024idc()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectShiFuInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectShiFuInfo())
		{
			if (item.Value.ShiFuType == SBSectShiTuType.SBSectShiTuType_Chief)
			{
				num = _0024RLb._0024OYe(item.Key);
				break;
			}
		}
		if (num == 0)
		{
			return null;
		}
		return _0024ayD(num);
	}

	protected bool _0024Idc(Dictionary<int, int> _1)
	{
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (KeyValuePair<int, int> item in _1)
		{
			IStaticActor staticActor = _0024ayD(item.Value);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = _0024nyD();
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo2 = _0024oyD(list);
		if (sBSectCustomizedActorInfo2 == null)
		{
			return false;
		}
		_0024RLb._0024sYe(sBSectCustomizedActorInfo2, _1);
		if (sBSectCustomizedActorInfo == null || !sBSectCustomizedActorInfo.Equals(sBSectCustomizedActorInfo2))
		{
			Dictionary<int, int> _2 = new Dictionary<int, int>();
			_0024RLb._0024NYe(ref _2);
			foreach (KeyValuePair<int, int> item2 in _2)
			{
				_0024Jdc(item2.Value);
				_0024UDc(item2.Value);
			}
		}
		foreach (KeyValuePair<int, int> item3 in _1)
		{
			int value = item3.Value;
			if (_0024RLb._0024pYe(value) == SBSectShiTuType.SBSectShiTuType_Chief)
			{
				_0024VDc(value, _1: false);
				break;
			}
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectSetShiFu);
		m_compPipeBase._0024AnD(gameEventDefault);
		return true;
	}

	public bool _0024FyD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024EyD(out _1))
		{
			return false;
		}
		if (!_0024RLb._0024PYe())
		{
			_1 = 13502;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectTuDiInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (!_0024LyD(_1))
		{
			_1 = 13510;
			return false;
		}
		if (_1 <= 0)
		{
			if (_0024RLb._0024lYe(_1) == 0)
			{
				_1 = 13511;
				return false;
			}
		}
		else
		{
			if (_0024RLb._0024lYe(_1) == _1)
			{
				_1 = -33;
				return false;
			}
			if (!_0024RLb._0024bze(_1) || _0024RLb._0024QYe(_1))
			{
				_1 = 13509;
				return false;
			}
		}
		return true;
	}

	protected void _0024jdc(int _1, int _1)
	{
		int num = _0024RLb._0024lYe(_1);
		if (num > 0)
		{
			_0024RLb._0024MYe(num);
		}
		if (_1 > 0)
		{
			if (_0024RLb._0024rYe(_1))
			{
				int num2 = _0024RLb._0024LYe(_1);
				_0024RLb._0024MYe(_1);
				if (num > 0)
				{
					_0024RLb._0024nYe(num2, num);
				}
			}
			_0024RLb._0024nYe(_1, _1);
		}
		if (num > 0)
		{
			_0024Jdc(num);
			_0024UDc(num);
		}
		if (_1 > 0)
		{
			_0024Jdc(_1);
			_0024UDc(_1);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectSetTuDi);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	public bool _0024gyD(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024byD(out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024kHd(_1, _1, out _1);
	}

	public bool _0024GyD(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024byD(out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024LHd(_1, _1, out _1);
	}

	public bool _0024hyD(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024byD(out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(_1);
		if (instanceBagItem == null)
		{
			_1 = 3504;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId) == null)
		{
			_1 = 3504;
			return false;
		}
		if (!staticActor._0024ahd(instanceBagItem, out _1))
		{
			return false;
		}
		if (!m_compBagBase._0024YcD(_1))
		{
			_1 = 3502;
			return false;
		}
		return true;
	}

	public bool _0024HyD(int _1, CharacterEquipType _1, out int _1)
	{
		_1 = 0;
		if (!_0024byD(out _1))
		{
			return false;
		}
		if (_0024ayD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		return _0024mdc(_1, _1, out _1);
	}

	public bool _0024iyD(int _1, long _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024byD(out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			_1 = 3003;
			return false;
		}
		if (!staticActor._0024Bid(soulItemInfo, _1, out _1))
		{
			return false;
		}
		if (!staticActor._0024bid(soulItemInfo, _1, out _1))
		{
			return false;
		}
		long num = staticActor._0024eid(_1);
		if (_1 == num)
		{
			_1 = 3715;
			return false;
		}
		return true;
	}

	public bool _0024IyD(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024byD(out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024Cid(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public int _0024jyD()
	{
		return _0024RLb._0024TYe();
	}

	public IEnumerable<int> _0024JyD()
	{
		return _0024RLb._0024uYe();
	}

	public int _0024kyD()
	{
		return _0024RLb._0024WYe();
	}

	public IEnumerable<int> _0024KyD()
	{
		return _0024RLb._0024zYe();
	}

	public bool _0024lyD(ref Dictionary<int, int> _1)
	{
		_0024RLb._0024NYe(ref _1);
		return true;
	}

	public bool _0024LyD(int _1)
	{
		ConfigDataSelfBuildSectTuDiInfo configDataSelfBuildSectTuDiInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectTuDiInfo(_1);
		if (configDataSelfBuildSectTuDiInfo == null || (configDataSelfBuildSectTuDiInfo.ShiFuType != SBSectShiTuType.SBSectShiTuType_FirstDisciple && configDataSelfBuildSectTuDiInfo.ShiFuType != SBSectShiTuType.SBSectShiTuType_SecondDisciple))
		{
			return false;
		}
		if (configDataSelfBuildSectTuDiInfo.ReputationLevel <= 0)
		{
			return true;
		}
		return _0024xyD() >= configDataSelfBuildSectTuDiInfo.ReputationLevel;
	}

	public bool _0024myD(ref Dictionary<int, int> _1)
	{
		_0024RLb._0024oYe(ref _1);
		return true;
	}

	public bool _0024MyD()
	{
		return _0024RLb._0024PYe();
	}

	public SBSectCustomizedActorInfo _0024nyD()
	{
		return _0024RLb._0024tYe();
	}

	public bool _0024NyD(IStaticActor _1, out int _1)
	{
		_1 = 0;
		if (!_0024byD(out _1))
		{
			return false;
		}
		if (_1 == null)
		{
			_1 = 1026;
			return false;
		}
		int num = _1._0024QeC();
		if (_0024RLb._0024rYe(num))
		{
			_1 = 13508;
			return false;
		}
		return SelfBuildActorHelper._0024ifc(_1, out _1);
	}

	public SBSectCustomizedActorInfo _0024oyD(List<IStaticActor> _1)
	{
		return SelfBuildActorHelper._0024Ifc(_1);
	}

	protected void _0024Jdc(int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		SBSectCharacterInfo sBSectCharacterInfo = _0024RLb._0024cze(_1);
		if (sBSectCharacterInfo == null)
		{
			return;
		}
		m_sbsectActorCache.Remove(_1);
		IStaticActor staticActor = _0024edc(_1, null);
		SBSectCharacterInfo sBSectCharacterInfo2 = SBSectCharacterInfo._0024Flb(_1);
		bool flag = false;
		if (sBSectCharacterInfo.SelectedActiveSkillIds.Count > 0)
		{
			foreach (int selectedActiveSkillId in sBSectCharacterInfo.SelectedActiveSkillIds)
			{
				if (staticActor._0024kHd(_1: true, selectedActiveSkillId, out var _))
				{
					sBSectCharacterInfo2.SelectedActiveSkillIds.Add(selectedActiveSkillId);
				}
				else
				{
					flag = true;
				}
			}
		}
		if (sBSectCharacterInfo.SelectedPassiveSkillIds.Count > 0)
		{
			foreach (int selectedPassiveSkillId in sBSectCharacterInfo.SelectedPassiveSkillIds)
			{
				if (staticActor._0024kHd(_1: false, selectedPassiveSkillId, out var _))
				{
					sBSectCharacterInfo2.SelectedPassiveSkillIds.Add(selectedPassiveSkillId);
				}
				else
				{
					flag = true;
				}
			}
		}
		List<long> list = new List<long>();
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in sBSectCharacterInfo.EquipInfos)
		{
			long value = equipInfo.Value;
			if (value != 0L)
			{
				InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(value);
				int _4;
				if (instanceBagItem == null)
				{
					list.Add(value);
					flag = true;
				}
				else if (staticActor._0024ahd(instanceBagItem, out _4))
				{
					sBSectCharacterInfo2.EquipInfos.Add(equipInfo.Key, equipInfo.Value);
				}
				else
				{
					list.Add(value);
					flag = true;
				}
			}
		}
		List<long> list2 = new List<long>();
		for (int i = 0; i < sBSectCharacterInfo.SoulStoneInstanceIds.Length; i++)
		{
			long num = sBSectCharacterInfo.SoulStoneInstanceIds[i];
			if (num != 0L)
			{
				SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(num);
				int _5;
				if (soulItemInfo == null)
				{
					list2.Add(num);
					flag = true;
				}
				else if (!staticActor._0024Bid(soulItemInfo, i, out _5))
				{
					list2.Add(num);
					flag = true;
				}
				else if (!staticActor._0024bid(soulItemInfo, i, out _5))
				{
					list2.Add(num);
					flag = true;
				}
				else
				{
					sBSectCharacterInfo2.SoulStoneInstanceIds[i] = num;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		if (list.Count > 0)
		{
			foreach (long item in list)
			{
				_0024rLb.set_Item(item, 0);
				_0024lPB("[SBSect] FixCharacterCustomizedActorInfo charId:{0} scrollid:{1} removed from character", _1, item);
			}
		}
		if (list2.Count > 0)
		{
			foreach (long item2 in list2)
			{
				_0024QLb.set_Item(item2, 0);
				_0024lPB("[SBSect] FixCharacterCustomizedActorInfo charId:{0} soulid:{1} removed from character", _1, item2);
			}
		}
		_0024RLb._0024Cze(sBSectCharacterInfo2);
	}

	protected bool _0024kdc(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024KHd(_1, _1, out _1))
		{
			return false;
		}
		_0024aDc(staticActor);
		return true;
	}

	protected bool _0024Kdc(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024mHd(_1, _1, out _1))
		{
			return false;
		}
		_0024aDc(staticActor);
		return true;
	}

	protected bool _0024ldc(int _1, long _1, out int _1)
	{
		_1 = 0;
		InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(_1);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		int num = _0024Ydc(_1);
		if (num > 0)
		{
			if (!_0024mdc(num, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024Mdc(num, configDataEnchantmentScrollInfo.Equip);
		}
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor._0024chd(configDataEnchantmentScrollInfo.Equip) != null)
		{
			if (!_0024mdc(_1, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024Mdc(_1, configDataEnchantmentScrollInfo.Equip);
		}
		staticActor._0024Ahd(instanceBagItem);
		_0024Zdc(_1, _1);
		if (num > 0)
		{
			_0024ADc(num);
		}
		_0024aDc(staticActor);
		return true;
	}

	protected void _0024Ldc(int _1, CharacterEquipType _1)
	{
		_0024Mdc(_1, _1);
		_0024ADc(_1);
	}

	private bool _0024mdc(int _1, CharacterEquipType _1, out int _1)
	{
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024Fhd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	private void _0024Mdc(int _1, CharacterEquipType _1)
	{
		IStaticActor staticActor = _0024ayD(_1);
		long scrollInstanceId = staticActor._0024bhd(_1).ScrollInstanceId;
		staticActor._0024ghd(_1);
		_0024zdc(scrollInstanceId);
	}

	protected bool _0024ndc(int _1, long _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ayD(_1);
		int num = _0024xdc(_1);
		if (num > 0 && !_0024odc(num, _1, out _1))
		{
			return false;
		}
		long num2 = staticActor._0024eid(_1);
		if (num2 != 0L && num2 != long.MinValue && num2 != long.MaxValue && !_0024Odc(_1, num2, out _1))
		{
			return false;
		}
		if (num > 0 && !_0024Odc(num, _1, out _1))
		{
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(_1);
		if (!staticActor._0024cid(soulItemInfo, _1, out _1))
		{
			return false;
		}
		_0024Xdc(_1, _1);
		if (num > 0)
		{
			_0024ADc(num);
		}
		_0024aDc(staticActor);
		return true;
	}

	protected bool _0024Ndc(int _1, long _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ayD(_1);
		if (!staticActor._0024did(_1, out _1))
		{
			return false;
		}
		_0024ydc(_1);
		_0024aDc(staticActor);
		return true;
	}

	private bool _0024odc(int _1, long _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024Cid(_1, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024Odc(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024odc(_1, _1, out _1))
		{
			return false;
		}
		if (!_0024ayD(_1)._0024did(_1, out _1))
		{
			return false;
		}
		_0024ydc(_1);
		return true;
	}

	public bool _0024tyD(out int _1, out bool _1)
	{
		_1 = 0;
		_1 = false;
		if (!_0024ByD(out _1))
		{
			return false;
		}
		if (!_0024PyD())
		{
			_1 = 13525;
			return false;
		}
		if (!_0024RLb._0024gze())
		{
			_1 = 13506;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		if (!_0024RLb._0024Fze())
		{
			_1 = 13518;
			return false;
		}
		if (_0024lDc())
		{
			_1 = 13529;
			return false;
		}
		if (m_compBasicCtxBase._0024Jpd() <= _0024RLb._0024pze())
		{
			_1 = 13527;
			return false;
		}
		if (_0024UyD())
		{
			_1 = 13532;
			return false;
		}
		if (_0024RLb._0024Mze() <= 0)
		{
			_1 = 13526;
			return false;
		}
		SBSectSeasonInfo sBSectSeasonInfo = _0024RLb._0024mze();
		if (sBSectSeasonInfo.FirstMatch)
		{
			_1 = true;
		}
		if (sBSectSeasonInfo.ForceReachMatchRobotNum > 0)
		{
			_1 = true;
		}
		if (sBSectSeasonInfo.ForceBattleFailRobotNum > 0)
		{
			_1 = true;
		}
		return true;
	}

	public bool _0024TyD(ulong _1, out int _1)
	{
		_1 = 0;
		if (!_0024ByD(out _1))
		{
			return false;
		}
		if (!_0024PyD())
		{
			_1 = 13525;
			return false;
		}
		if (!_0024RLb._0024gze())
		{
			_1 = 13506;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		if (!_0024lDc())
		{
			_1 = 13528;
			return false;
		}
		if (_0024RLb._0024gZe().InstanceId != _1)
		{
			_1 = 13534;
			return false;
		}
		return true;
	}

	protected void _0024pdc(ulong _1, bool _1)
	{
		if (_1)
		{
			try
			{
				_0024RLb._0024nze(-1);
				_0024RLb._0024Qze();
				SBSectChallengeInfo sBSectChallengeInfo = _0024RLb._0024gZe();
				if (sBSectChallengeInfo.DefenderInfo.PlayerInfo.IsRobot)
				{
					_0024RLb._0024rze();
				}
				else
				{
					_0024RLb._0024Rze(sBSectChallengeInfo.DefenderInfo.PlayerInfo.UserId);
				}
				_0024RLb._0024qze(0, DateTime.MinValue);
				DateTime dateTime = TimeCaculate.CopyDateTimeToSecond(m_compBasicCtxBase._0024Jpd());
				_0024nfe(dateTime);
				return;
			}
			catch (Exception ex)
			{
				_0024MPB("[SBSect] ConfirmBattleMatchBase exception:{0}", ex);
				return;
			}
		}
		string text = _0024pDc();
		_0024Dfe();
		int num = _0024SyD();
		m_operateLog.OutputSBSectBattleMatchRefusal(num, text);
	}

	protected void _0024Pdc()
	{
		string text = _0024pDc();
		_0024Dfe();
		int num = _0024SyD();
		m_operateLog.OutputSBSectBattleMatchTimeout(num, text);
	}

	protected int _0024qdc()
	{
		int  = _0024RLb._0024Pze();
		return _0024Qdc(ref );
	}

	protected virtual void _0024Dfe()
	{
		int  = _0024RLb._0024Pze();
		int num = _0024Qdc(ref );
		DateTime dateTime = m_compBasicCtxBase._0024Jpd().AddSeconds(num);
		_0024RLb._0024qze(, dateTime);
		_0024RLb._0024hZe();
		_0024lPB("[SBSect] battle confirm refused, giveupnum:{0} coolDownEnd:{1}", , dateTime);
	}

	private int _0024Qdc(ref int _1)
	{
		int num = _1 + 1;
		ConfigDataSBSectMatchPunishInfo configDataSBSectMatchPunishInfo = ConfigDataLoader.Instance.GetConfigDataSBSectMatchPunishInfo(num);
		if (configDataSBSectMatchPunishInfo == null)
		{
			List<ConfigDataSBSectMatchPunishInfo> list = new List<ConfigDataSBSectMatchPunishInfo>();
			foreach (KeyValuePair<int, ConfigDataSBSectMatchPunishInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSBSectMatchPunishInfo())
			{
				list.Add(item.Value);
			}
			list.Sort((ConfigDataSBSectMatchPunishInfo configDataSBSectMatchPunishInfo2, ConfigDataSBSectMatchPunishInfo configDataSBSectMatchPunishInfo3) => configDataSBSectMatchPunishInfo2.ID - configDataSBSectMatchPunishInfo3.ID);
			using (List<ConfigDataSBSectMatchPunishInfo>.Enumerator enumerator2 = list.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					configDataSBSectMatchPunishInfo = enumerator2.Current;
				}
			}
			if (configDataSBSectMatchPunishInfo == null)
			{
				_0024MPB("[SBSect] SBSectMatchRulesHelper - GetMatchCancelPunish, not config any SBSectMatchPunishInfo");
				return 0;
			}
		}
		_1 = configDataSBSectMatchPunishInfo.ID;
		return configDataSBSectMatchPunishInfo.MatchCoolDown;
	}

	public bool _0024uyD(ulong _1, out int _1, out SBSectChallengeReportInfo _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024tyD(out _1, out var _))
		{
			return false;
		}
		_1 = _0024WDc(_1);
		if (_1 == null)
		{
			_1 = 13670;
			return false;
		}
		if (!_1._0024Rlb(m_compBasicCtxBase._0024PeD()))
		{
			_1 = 13671;
			return false;
		}
		return true;
	}

	public virtual bool _0024UyD()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024RLb._0024gZe();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.End)
		{
			return false;
		}
		return true;
	}

	public DateTime _0024vyD()
	{
		return _0024RLb._0024pze();
	}

	public int _0024VyD()
	{
		return _0024RLb._0024Mze();
	}

	public IEnumerable<IStaticActor> _0024efe()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024RLb._0024JYe())
		{
			return list;
		}
		m_sbsectActorCache.Clear();
		foreach (SBSectCharacterInfo item in _0024RLb._0024Aze())
		{
			IStaticActor staticActor = _0024ayD(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public void _0024Efe(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(_1) != null && !_0024RLb._0024UYe(_1))
		{
			_0024RLb._0024vYe(_1);
		}
	}

	public void _0024ffe(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(_1) != null && !_0024RLb._0024xYe(_1))
		{
			_0024RLb._0024XYe(_1);
		}
	}

	public bool _0024Ffe(out int _1)
	{
		if (!m_compGameFunBase._0024lpD(GameFunctionType.GameFunctionType_SelfBuildSect, out _1))
		{
			return false;
		}
		if (!SelfBuildSectSeasonHelper._0024Klb(m_compBasicCtxBase._0024Jpd()))
		{
			_1 = 13504;
			return false;
		}
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024qLb;
	}

	public virtual void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024udc(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.ItemRemove:
			if (_1 is ObjectGameEvent objectGameEvent)
			{
				int num = objectGameEvent._0024zGb<int>(0);
				int num2 = objectGameEvent._0024zGb<int>(1);
				long num3 = objectGameEvent._0024zGb<long>(2);
				if (num > 0 && num2 == 1 && num3 > 0)
				{
					_0024Udc(num3, num2, num);
				}
			}
			break;
		case GameEventIdDefine.CharacterBattlePowerUp:
			if (_1 is GameEventDefault gameEventDefault3)
			{
				_0024Rdc(gameEventDefault3.m_p1);
				_0024Sdc(gameEventDefault3.m_p1);
				_0024tdc(gameEventDefault3.m_p1, _1: true);
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024rdc(gameEventDefault2.m_p1, gameEventDefault2.m_p2, gameEventDefault2.m_p3 == 1);
			}
			break;
		case GameEventIdDefine.CompleteMission:
			if (_1 is GameEventDefault)
			{
				_0024mec();
			}
			break;
		}
	}

	protected void _0024rdc(int _1, int _1, bool _1)
	{
		if (_0024byD(out var _) && _0024sdc(_1, _1))
		{
			_0024Rdc(_1);
		}
	}

	protected void _0024Rdc(int _1)
	{
		if (!_0024byD(out var _) || !_0024RLb._0024PYe() || !_0024RLb._0024QYe(_1))
		{
			return;
		}
		m_sbsectActorCache.Clear();
		List<IStaticActor> list = new List<IStaticActor>();
		Dictionary<int, int> _3 = new Dictionary<int, int>();
		_0024RLb._0024oYe(ref _3);
		foreach (KeyValuePair<int, int> item in _3)
		{
			int value = item.Value;
			IStaticActor staticActor = _0024ayD(value);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = _0024oyD(list);
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo2 = _0024RLb._0024tYe();
		if (sBSectCustomizedActorInfo == null || (sBSectCustomizedActorInfo2 != null && sBSectCustomizedActorInfo2.Equals(sBSectCustomizedActorInfo)))
		{
			m_sbsectActorCache.Clear();
			return;
		}
		_0024RLb._0024SYe(sBSectCustomizedActorInfo);
		Dictionary<int, int> _4 = new Dictionary<int, int>();
		_0024RLb._0024NYe(ref _4);
		foreach (KeyValuePair<int, int> item2 in _4)
		{
			_0024Jdc(item2.Value);
			_0024UDc(item2.Value);
		}
		m_sbsectActorCache.Clear();
	}

	protected bool _0024sdc(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(_1, _1) == null && !ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			return false;
		}
		m_sbsectActorCache.Remove(_1);
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor == null)
		{
			return false;
		}
		bool flag = false;
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1);
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			bool _2 = false;
			if (staticActor._0024FHd(innerForceArcaneSkillPreSkill, out _2))
			{
				int _3 = 0;
				if (staticActor._0024LHd(_2, innerForceArcaneSkillPreSkill, out _3) && staticActor._0024mHd(_2, innerForceArcaneSkillPreSkill, out _3))
				{
					flag = true;
				}
			}
			bool _4 = false;
			if (staticActor._0024FHd(_1, out _4))
			{
				int _5 = 0;
				if (staticActor._0024kHd(_4, _1, out _5) && staticActor._0024KHd(_4, _1, out _5))
				{
					flag = true;
				}
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			_0024aDc(staticActor);
		}
		m_sbsectActorCache.Remove(_1);
		return true;
	}

	protected void _0024Sdc(int _1)
	{
		if (_0024RLb._0024aZe(_1) != -1)
		{
			m_sbsectActorCache.Remove(_1);
			_0024UDc(_1);
			m_sbsectActorCache.Remove(_1);
		}
	}

	protected void _0024tdc(int _1, bool _1)
	{
		if (_0024RLb._0024BZe() != null)
		{
			m_sbsectActorCache.Remove(_1);
			_0024VDc(_1, _1);
			m_sbsectActorCache.Remove(_1);
		}
	}

	protected void _0024Tdc()
	{
		_0024Aec();
		_0024AEc();
		_0024xDc();
		m_compMissionBase._0024Pbe();
	}

	protected void _0024udc(int _1)
	{
		if (!_0024byD(out var _))
		{
			return;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		if (staticActor != null && !_0024RLb._0024bze(_1))
		{
			CharInstanceInfo charInstanceInfo = staticActor._0024oGD();
			SBSectCharacterInfo sBSectCharacterInfo = _0024vdc(charInstanceInfo);
			if (sBSectCharacterInfo != null)
			{
				_0024RLb._0024Bze(sBSectCharacterInfo);
				_0024Wdc(sBSectCharacterInfo);
			}
			m_sbsectActorCache.Remove(_1);
		}
	}

	protected void _0024Udc(long _1, int _1, int _1)
	{
		if (!_0024RLb._0024JYe())
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || (configDataItemInfo.ItemType != ItemType.ItemType_Soul && configDataItemInfo.ItemType != ItemType.ItemType_EnchantmentScroll))
		{
			return;
		}
		_0024lPB("[SelfBuildSect] OnSoulOrScrollRemovedNotify recv a removed notification. type:{0} instanceId:{1}", configDataItemInfo.ItemType, _1);
		if (configDataItemInfo.ItemType == ItemType.ItemType_Soul)
		{
			int num = _0024xdc(_1);
			if (num > 0)
			{
				_0024lPB("[SelfBuildSect] OnSoulOrScrollRemovedNotify SoulInstanceId:{0} is removed from charId:{1}", _1, num);
				_0024RLb._0024dze(num, _1);
				_0024ydc(_1);
				m_sbsectActorCache.Remove(num);
			}
		}
		else
		{
			int num2 = _0024Ydc(_1);
			if (num2 > 0)
			{
				_0024lPB("[SelfBuildSect] OnSoulOrScrollRemovedNotify ScrollInstanceId:{0} is removed from charId:{1}", _1, num2);
				_0024RLb._0024Dze(num2, _1);
				_0024ydc(_1);
				m_sbsectActorCache.Remove(num2);
			}
		}
	}

	protected SBSectCharacterInfo _0024vdc(CharInstanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SBSectCharacterInfo sBSectCharacterInfo = new SBSectCharacterInfo();
		sBSectCharacterInfo.CharId = _1.m_charId;
		if (_1.m_selectedSkillIds.Count > 0)
		{
			sBSectCharacterInfo.SelectedActiveSkillIds.AddRange(_1.m_selectedSkillIds);
		}
		if (_1.m_selectedPassiveSkillIds.Count > 0)
		{
			sBSectCharacterInfo.SelectedPassiveSkillIds.AddRange(_1.m_selectedPassiveSkillIds);
		}
		if (_1.m_weapon != null)
		{
			for (int i = 0; i < sBSectCharacterInfo.SoulStoneInstanceIds.Length; i++)
			{
				if (i < _1.m_weapon.SoulItemInfos.Length && _1.m_weapon.SoulItemInfos[i] != null)
				{
					sBSectCharacterInfo.SoulStoneInstanceIds[i] = _1.m_weapon.SoulItemInfos[i].InstanceId;
				}
			}
		}
		foreach (CharacterEquipInstanceInfo equip in _1.m_equips)
		{
			long value = 0L;
			if (equip.m_scrollInfo != null)
			{
				value = equip.m_scrollInfo.InstanceId;
			}
			sBSectCharacterInfo.EquipInfos.set_Item(equip.m_equipType, value);
		}
		return sBSectCharacterInfo;
	}

	protected SBSectCharacterInfo _0024Vdc(IStaticActor _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = _1._0024oGD();
		return _0024vdc(charInstanceInfo);
	}

	protected void _0024wdc()
	{
		_0024QLb.Clear();
		_0024rLb.Clear();
		foreach (SBSectCharacterInfo item in _0024RLb._0024Aze())
		{
			_0024Wdc(item);
		}
	}

	private void _0024Wdc(SBSectCharacterInfo _1)
	{
		for (int i = 0; i < _1.SoulStoneInstanceIds.Length; i++)
		{
			long num = _1.SoulStoneInstanceIds[i];
			if (num > 0)
			{
				if (m_compBagBase._0024lcD<SoulItemInfo>(num) == null)
				{
					_0024RLb._0024eze(_1.CharId, 0L, i);
				}
				else if (_0024QLb.ContainsKey(num))
				{
					_0024RLb._0024eze(_1.CharId, 0L, i);
				}
				else
				{
					_0024QLb.set_Item(num, _1.CharId);
				}
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> item in _1._0024Glb())
		{
			long value = item.Value;
			if (value > 0)
			{
				if (m_compBagBase._0024lcD<InstanceBagItem>(value) == null)
				{
					_0024RLb._0024Eze(_1.CharId, item.Key, 0L);
				}
				else if (_0024rLb.ContainsKey(value))
				{
					_0024RLb._0024Eze(_1.CharId, item.Key, 0L);
				}
				else
				{
					_0024rLb.set_Item(value, _1.CharId);
				}
			}
		}
	}

	protected int _0024xdc(long _1)
	{
		int value = 0;
		if (!_0024QLb.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024Xdc(long _1, int _1)
	{
		_0024QLb.set_Item(_1, _1);
	}

	protected void _0024ydc(long _1)
	{
		if (_0024QLb.TryGetValue(_1, out var _))
		{
			_0024QLb.Remove(_1);
		}
	}

	protected int _0024Ydc(long _1)
	{
		int value = 0;
		if (!_0024rLb.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024zdc(long _1)
	{
		if (_0024rLb.TryGetValue(_1, out var _))
		{
			_0024rLb.Remove(_1);
		}
	}

	protected void _0024Zdc(long _1, int _1)
	{
		_0024rLb.set_Item(_1, _1);
	}

	protected void _0024aDc(IStaticActor _1)
	{
		if (_1 != null)
		{
			SBSectCharacterInfo sBSectCharacterInfo = _0024Vdc(_1);
			if (sBSectCharacterInfo != null)
			{
				_0024RLb._0024Cze(sBSectCharacterInfo);
				_0024UDc(sBSectCharacterInfo.CharId);
				_0024VDc(sBSectCharacterInfo.CharId, _1: true);
			}
		}
	}

	protected void _0024ADc(int _1)
	{
		IStaticActor staticActor = _0024ayD(_1);
		if (staticActor != null)
		{
			_0024aDc(staticActor);
		}
	}

	private IEnumerable<BattleType> _0024gfe()
	{
		yield return BattleType.BattleType_SelfBuildSect;
		yield return BattleType.BattleType_SelfBuildSect_DefenceTest;
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gfe
		return this._0024gfe();
	}

	private bool _0024Gfe(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gfe
		return this._0024Gfe(_1, out _1);
	}

	private IEnumerable<int> _0024hfe(BattleType _1)
	{
		if (_1 == BattleType.BattleType_SelfBuildSect)
		{
			SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
			if (sBSectChallengeInfo != null)
			{
				return sBSectChallengeInfo.DeadCharIds;
			}
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hfe
		return this._0024hfe(_1);
	}

	private BattleBase _0024Hfe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		int num = m_compBattleBase._0024Gfd(1);
		List<SBSectDefenceOrganInfo> list = null;
		SBSectCityDefenceInfo sBSectCityDefenceInfo = null;
		switch (_1)
		{
		case BattleType.BattleType_SelfBuildSect:
			sBSectCityDefenceInfo = _0024PDc(num);
			break;
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			sBSectCityDefenceInfo = _0024RLb._0024CZe(num);
			break;
		}
		if (sBSectCityDefenceInfo != null)
		{
			list = new List<SBSectDefenceOrganInfo>();
			foreach (SBSectDefenceOrganInfo organInfo in sBSectCityDefenceInfo.OrganInfos)
			{
				list.Add(organInfo._0024mlb());
			}
		}
		return new Battle4SeflBuildSect(list, _1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hfe
		return this._0024Hfe(_1, _1);
	}

	private void _0024ife(BattleType _1)
	{
		_0024NDc();
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ife
		this._0024ife(_1);
	}

	private void _0024Ife(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ife
		this._0024Ife(_1, out _1);
	}

	private BattleCamp _0024jfe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jfe
		return this._0024jfe(_1);
	}

	private bool _0024Jfe(BattleType _1)
	{
		return true;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jfe
		return this._0024Jfe(_1);
	}

	private bool _0024kfe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		int num = m_compBattleBase._0024Gfd(2);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num);
		if (configDataBattleSceneInfo == null)
		{
			_1 = -101;
			return false;
		}
		int num2 = m_compBattleBase._0024eFd(num);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024OhD(configDataBattleSceneInfo.AttackStaticActorPoolId, num2);
		if (staticActorPool == null)
		{
			_1 = 13663;
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo.Item item in _1)
		{
			IStaticActor staticActor = staticActorPool._0024old(item.m_charIntanceInfo.m_charId);
			if (staticActor == null)
			{
				_1 = 13664;
				return false;
			}
			CharInstanceInfo charInstanceInfo = staticActor._0024oGD();
			if (!charInstanceInfo.Equals(item.m_charIntanceInfo))
			{
				_0024mPB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtxBase._0024PeD(), charInstanceInfo.m_charId);
				_1 = 1048;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kfe
		return this._0024kfe(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Kfe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kfe
		this._0024Kfe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024lfe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lfe
		this._0024lfe(_1, ref _1, ref _1, _1);
	}

	private void _0024Lfe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		int num = m_compBattleBase._0024Gfd(1);
		SBSectCityDefenceInfo sBSectCityDefenceInfo = null;
		switch (_1)
		{
		case BattleType.BattleType_SelfBuildSect:
			sBSectCityDefenceInfo = _0024PDc(num);
			break;
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			sBSectCityDefenceInfo = _0024RLb._0024CZe(num);
			break;
		}
		_0024sec(sBSectCityDefenceInfo, ref _1);
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lfe
		this._0024Lfe(_1, _1, ref _1, ref _1);
	}

	private void _0024mfe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024Gfd(1);
		SBSectCityDefenceInfo sBSectCityDefenceInfo = null;
		switch (_1)
		{
		case BattleType.BattleType_SelfBuildSect:
			sBSectCityDefenceInfo = _0024PDc(num);
			break;
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			sBSectCityDefenceInfo = _0024RLb._0024CZe(num);
			break;
		}
		_0024rDc(sBSectCityDefenceInfo, ref _1);
		_0024RDc(sBSectCityDefenceInfo, ref _1, ref _1);
		if (num == 1)
		{
			IEnumerable<SBSectCityDefenceInfo> enumerable = null;
			switch (_1)
			{
			case BattleType.BattleType_SelfBuildSect:
				enumerable = _0024qDc(num);
				break;
			case BattleType.BattleType_SelfBuildSect_DefenceTest:
				enumerable = _0024QDc(num);
				break;
			}
			_0024sDc(enumerable, ref _1, ref _1);
		}
		_0024Rec(sBSectCityDefenceInfo, ref _1, ref _1);
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mfe
		this._0024mfe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024Mfe(BattleType _1)
	{
		int num = m_compBattleBase._0024Gfd(1);
		if (num == 1)
		{
			IEnumerable<SBSectCityDefenceInfo> enumerable = null;
			switch (_1)
			{
			case BattleType.BattleType_SelfBuildSect:
				enumerable = _0024qDc(num);
				break;
			case BattleType.BattleType_SelfBuildSect_DefenceTest:
				enumerable = _0024QDc(num);
				break;
			}
			return _0024SDc(enumerable);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mfe
		return this._0024Mfe(_1);
	}

	public int _0024ZyD(int _1)
	{
		return _0024RLb._0024Yze(_1);
	}

	public bool _0024aYD(out int _1)
	{
		if (!_0024cyD(out _1))
		{
			return false;
		}
		int num = _0024RLb._0024Hze();
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(num) == null)
		{
			_1 = 13503;
			return false;
		}
		if (!_0024pyD())
		{
			_1 = 13601;
			return false;
		}
		if (_0024RLb._0024zze())
		{
			_1 = 13602;
			return false;
		}
		return true;
	}

	public int _0024AYD(int _1)
	{
		return _0024RLb._0024aZe(_1);
	}

	public bool _0024bYD(SBSectCityDefenceSimpleInfo _1, out int _1)
	{
		if (!_0024byD(out _1))
		{
			return false;
		}
		if (!_0024qyD())
		{
			_1 = 13504;
			return false;
		}
		if (!_0024RLb._0024Fze())
		{
			_1 = 13518;
			return false;
		}
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		int id = _1.Id;
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(id);
		if (configDataSelfBuildSectCityInfo == null)
		{
			_1 = 13603;
			return false;
		}
		int num = _0024ZyD(id);
		if (num == -1)
		{
			_1 = 13603;
			return false;
		}
		ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(id, num);
		if (cityLevelInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (_1.Strategy != 0 && cityLevelInfo.GetStrategyInfo(_1.Strategy) == null)
		{
			_1 = 13604;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		if (!_0024HDc(_1.CharSimpleInfos, hashSet, cityLevelInfo, configDataSelfBuildSectCityInfo, out _1))
		{
			return false;
		}
		if (!_0024iDc(_1.OrganSimpleInfos, hashSet, cityLevelInfo, configDataSelfBuildSectCityInfo, out _1))
		{
			return false;
		}
		return true;
	}

	public SBSectChallengeInfo _0024BYD()
	{
		return _0024RLb._0024gZe();
	}

	public bool _0024cYD(int _1, out int _1)
	{
		if (!_0024ByD(out _1))
		{
			return false;
		}
		SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
		if (sBSectChallengeInfo == null)
		{
			_1 = 13614;
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			_1 = 13615;
			return false;
		}
		if (sBSectChallengeInfo.Status != SBSectChallengeStatus.Challenging || sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024Jpd())
		{
			_1 = 13616;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectMaxBattleTimes);
		if (sBSectChallengeInfo.BattleTimes >= configDataConfigableConstInt)
		{
			_1 = 13627;
			return false;
		}
		if (sBSectChallengeInfo.CityChallengeInfos.TryGetValue(_1, out var value) && value.Status == SBSectCityChallengeStatus.Win)
		{
			_1 = 13628;
			return false;
		}
		SBSectDefenceInfo defenderInfo = sBSectChallengeInfo.DefenderInfo;
		if (defenderInfo == null)
		{
			_1 = 13618;
			return false;
		}
		if (!defenderInfo.CityDefenceInfos.ContainsKey(_1))
		{
			_1 = 13619;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1) == null)
		{
			_1 = -111;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024CYD(out int _1)
	{
		if (!_0024ByD(out _1))
		{
			return false;
		}
		SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
		if (sBSectChallengeInfo == null)
		{
			_1 = 13614;
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			_1 = 13615;
			return false;
		}
		if (sBSectChallengeInfo.Status != SBSectChallengeStatus.Challenging || sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024Jpd())
		{
			_1 = 13616;
			return false;
		}
		return true;
	}

	public void _0024OXD(SBSectChallengeReportInfo _1)
	{
		m_reports.set_Item(_1.Id, _1);
		_0024RLb._0024MZe(_1.Id, _1.EndTime);
		if (!_1.IsWin)
		{
			return;
		}
		if (_1.AttackPlayer.UserId == m_compBasicCtxBase._0024PeD())
		{
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectChallengeSuccess);
			m_compPipeBase._0024AnD(gameEventDefault);
			if (_1.ChangeForce < 3)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			if (_1.CityReports != null)
			{
				foreach (SBSectChallengeReportCityInfo cityReport in _1.CityReports)
				{
					if (cityReport.IsWin)
					{
						if (cityReport.CityId == 1)
						{
							flag = true;
						}
						else
						{
							flag2 = true;
						}
					}
				}
			}
			if (flag && !flag2)
			{
				GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.SBSectOnlyWinMainCityAnd3Star);
				m_compPipeBase._0024AnD(gameEventDefault2);
			}
			if (!flag & flag2)
			{
				GameEventDefault gameEventDefault3 = new GameEventDefault(GameEventIdDefine.SBSectOnlyWinLittleCityAnd3Star);
				m_compPipeBase._0024AnD(gameEventDefault3);
			}
		}
		else if (_1.DefencePlayer.UserId == m_compBasicCtxBase._0024PeD())
		{
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.SBSectDefendSuccess, 1);
			objectGameEvent._0024ZGb(0, _1);
			m_compPipeBase._0024AnD(objectGameEvent);
		}
	}

	public bool _0024dYD(int _1, out int _1)
	{
		if (!_0024ByD(out _1))
		{
			return false;
		}
		SBSectDefenceInfo sBSectDefenceInfo = _0024RLb._0024BZe();
		if (sBSectDefenceInfo == null)
		{
			_1 = 13618;
			return false;
		}
		if (!sBSectDefenceInfo.CityDefenceInfos.ContainsKey(_1))
		{
			_1 = 13619;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1) == null)
		{
			_1 = -111;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024DYD(int _1, out int _1)
	{
		_1 = 0;
		if (m_compBattleBase._0024gfd() != BattleType.BattleType_SelfBuildSect_DefenceTest)
		{
			_1 = 13534;
			return false;
		}
		if (m_compBattleBase._0024Gfd(1) != _1)
		{
			_1 = 13534;
			return false;
		}
		return true;
	}

	protected void _0024bDc()
	{
		_0024RLb._0024Zze();
	}

	protected void _0024BDc(SBSectCityDefenceSimpleInfo _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024JDc(_1);
		if (sBSectCityDefenceInfo != null)
		{
			if (_0024RLb._0024BZe() == null)
			{
				SBSectDefencePlayerInfo sBSectDefencePlayerInfo = _0024IDc();
				_0024RLb._0024cZe(sBSectDefencePlayerInfo);
			}
			SBSectCityDefenceInfo sBSectCityDefenceInfo2 = _0024RLb._0024CZe(_1.Id);
			_0024RLb._0024dZe(sBSectCityDefenceInfo);
			_0024KDc(sBSectCityDefenceInfo2);
			_0024kDc(sBSectCityDefenceInfo);
			_0024tec(sBSectCityDefenceInfo.Id);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectDefendEmbattle, _1.Id);
			m_compPipeBase._0024AnD(gameEventDefault);
		}
	}

	protected void _0024cDc(int _1)
	{
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1);
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024PDc(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_SelfBuildSect, _0024SyD(), _1, configDataSelfBuildSectCityInfo.BattleSceneId, sBSectCityDefenceInfo.Strategy);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectChallenge);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	protected void _0024CDc(int _1, SBSectAttackCityBattleResult _1, List<int> _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1)
	{
		bool flag = false;
		int num = _0024dDc(_1, _1);
		_0024EDc(_1, _1);
		if (_1 != null)
		{
			flag = _1.IsWin;
			if (!_1.IsTimeout)
			{
				_0024qVd(_1, flag, _1: false, _1.AddMorale, _1.AddReputation, _1.GetReputation, _1.BattleReportId, _1, _1, _1.Rewards);
				_0024ODc(_1, _1, out var _2, out var _3);
				Dictionary<int, int> _4 = new Dictionary<int, int>();
				_0024RLb._0024NYe(ref _4);
				SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
				string text = _0024pDc();
				int num2 = _0024SyD();
				bool flag2 = sBSectChallengeInfo.FromRevengeId != 0;
				SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024PDc(_1);
				SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = null;
				PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtxBase._0024PeD());
				if (playerTeamBattleFormationInfo != null && playerTeamBattleFormationInfo.m_huanShouItem != null)
				{
					sBSectHuanShouPrefabInstance = _0024tfe(playerTeamBattleFormationInfo.m_huanShouItem.m_prefabIndex);
				}
				m_operateLog.OutputSBSectCityChallengeFinish(num2, flag, text, flag2, sBSectCityDefenceInfo, _1, _1, _2, _3, _1.GetReputation, sBSectChallengeInfo.GetTotalReputation, _1.Rewards, _1, _4, sBSectHuanShouPrefabInstance);
			}
		}
		m_compBattleBase._0024nfd();
		if (flag)
		{
			m_compBattleBase._0024aFd(BattleType.BattleType_SelfBuildSect, _1, _1);
		}
		if (flag)
		{
			_0024fDc(_1, num, _1, _1, _1);
		}
	}

	private int _0024dDc(int _1, List<int> _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024PDc(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (SBSectDefenceCharInfo charInfo in sBSectCityDefenceInfo.CharInfos)
		{
			if (charInfo.InstanceInfo != null && (_1 == null || !_1.Contains(charInfo.InstanceInfo.m_charId)))
			{
				num++;
			}
		}
		return num;
	}

	protected void _0024DDc(int _1)
	{
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1);
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024RLb._0024CZe(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_SelfBuildSect_DefenceTest, _0024SyD(), _1, configDataSelfBuildSectCityInfo.BattleSceneId, sBSectCityDefenceInfo.Strategy);
	}

	protected void _0024eDc(int _1)
	{
		m_compBattleBase._0024nfd();
	}

	private void _0024EDc(int _1, List<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024PDc(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (SBSectDefenceCharInfo charInfo in sBSectCityDefenceInfo.CharInfos)
		{
			if (charInfo.InstanceInfo != null && _1.Contains(charInfo.InstanceInfo.m_charId))
			{
				num++;
			}
		}
		if (num > 0)
		{
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectKillCharAccum, num);
			m_compPipeBase._0024AnD(gameEventDefault);
		}
		int num2 = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num3 = 0;
		int num4 = 0;
		foreach (SBSectDefenceOrganInfo organInfo in sBSectCityDefenceInfo.OrganInfos)
		{
			ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024Tlb(organInfo.Id, organInfo.Level);
			if (configDataSelfBuildSectOrganLevelInfo != null && configDataSelfBuildSectOrganLevelInfo.CharacterId != 0 && _1.Contains(configDataSelfBuildSectOrganLevelInfo.CharacterId))
			{
				num2++;
				switch (organInfo._0024Mlb().Type)
				{
				case SBSectOrganType.SBSectOrganType_Organ:
					num3++;
					break;
				case SBSectOrganType.SBSectOrganType_Trap:
					num4++;
					break;
				}
				if (dictionary.TryGetValue(configDataSelfBuildSectOrganLevelInfo.CharacterId, out var value))
				{
					dictionary.set_Item(configDataSelfBuildSectOrganLevelInfo.CharacterId, value + 1);
				}
				else
				{
					dictionary.set_Item(configDataSelfBuildSectOrganLevelInfo.CharacterId, 1);
				}
			}
		}
		if (num2 > 0)
		{
			GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.SBSectKillOrganAccum, num2);
			m_compPipeBase._0024AnD(gameEventDefault2);
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			GameEventDefault gameEventDefault3 = new GameEventDefault(GameEventIdDefine.SBSectKillSpecialOrgan, item.Key, item.Value);
			m_compPipeBase._0024AnD(gameEventDefault3);
		}
		if (num3 > 0)
		{
			GameEventDefault gameEventDefault4 = new GameEventDefault(GameEventIdDefine.SBSectKillBuilding, num3);
			m_compPipeBase._0024AnD(gameEventDefault4);
		}
		if (num4 > 0)
		{
			GameEventDefault gameEventDefault5 = new GameEventDefault(GameEventIdDefine.SBSectKillTrap, num4);
			m_compPipeBase._0024AnD(gameEventDefault5);
		}
	}

	private void _0024fDc(int _1, int _1, List<int> _1, List<int> _1, BattleRecord _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectBattleSuccess);
		m_compPipeBase._0024AnD(gameEventDefault);
		if (_1 > 0)
		{
			GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.SBSectWinWithEnemyAlive, _1);
			m_compPipeBase._0024AnD(gameEventDefault2);
		}
		if (_1 == 0)
		{
			if (_1 == 1)
			{
				if (_1 != null && _1.Count == 3)
				{
					GameEventDefault gameEventDefault3 = new GameEventDefault(GameEventIdDefine.SBSectKillAllAndMainCity3Star);
					m_compPipeBase._0024AnD(gameEventDefault3);
				}
			}
			else
			{
				GameEventDefault gameEventDefault4 = new GameEventDefault(GameEventIdDefine.SBSectKillAllAndWinLittleCity);
				m_compPipeBase._0024AnD(gameEventDefault4);
			}
		}
		if (_1 != null && !_1.m_fightCmdList.Exists((FightCmd fightCmd) => fightCmd.m_cmdType == FightCmdType.SummonHuanShou))
		{
			GameEventDefault gameEventDefault5 = new GameEventDefault(GameEventIdDefine.SBSectWinWithoutHuanShou);
			m_compPipeBase._0024AnD(gameEventDefault5);
		}
		if (_1 == null || _1.Count == 0)
		{
			GameEventDefault gameEventDefault6 = new GameEventDefault(GameEventIdDefine.SBSectWinAndAllCharacterAlive);
			m_compPipeBase._0024AnD(gameEventDefault6);
		}
	}

	private void _0024FDc()
	{
		foreach (int item in ConfigDataSelfBuildSectCityInfo.GetInitUnlockCity())
		{
			_0024gDc(item);
		}
	}

	private void _0024gDc(int _1)
	{
		if (_0024RLb._0024xze(_1))
		{
			_0024GDc(_1);
			int num = _0024SyD();
			int num2 = _0024xyD();
			m_operateLog.OutputSBSectCityInfo(num, num2, _1, 1);
		}
	}

	private void _0024GDc(int _1)
	{
		if (_1 != 1)
		{
			if (_0024RLb._0024BZe() == null)
			{
				SBSectDefencePlayerInfo sBSectDefencePlayerInfo = _0024IDc();
				_0024RLb._0024cZe(sBSectDefencePlayerInfo);
			}
			SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024jDc(_1);
			_0024RLb._0024dZe(sBSectCityDefenceInfo);
		}
	}

	private void _0024hDc(int _1)
	{
		_0024RLb._0024Xze(_1);
		int num = _0024RLb._0024Yze(_1);
		_0024RLb._0024DZe(_1, num, _1: true);
		int num2 = _0024SyD();
		int num3 = _0024xyD();
		m_operateLog.OutputSBSectCityInfo(num2, num3, _1, num);
	}

	private bool _0024HDc(List<SBSectDefenceCharSimpleInfo> _1, HashSet<int> _1, ConfigDataSelfBuildSectCityLevelInfo _1, ConfigDataSelfBuildSectCityInfo _1, out int _1)
	{
		if (_1.Count == 0)
		{
			_1 = 13605;
			return false;
		}
		if (_1.Count > _1.MaxActor)
		{
			_1 = 13606;
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			_1 = -111;
			return false;
		}
		int num = m_compBattleBase._0024EFd(configDataBattleSceneInfo);
		if (m_compCharacterBase._0024OhD(configDataBattleSceneInfo.DefendStaticActorPoolId, num) == null)
		{
			_1 = 13663;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		int cityId = _1.CityId;
		foreach (SBSectDefenceCharSimpleInfo item in _1)
		{
			int charId = item.CharId;
			if (_0024ayD(charId) == null)
			{
				_1 = 3200;
				return false;
			}
			if (!hashSet.Add(charId))
			{
				_1 = 13607;
				return false;
			}
			int num2 = _0024RLb._0024aZe(charId);
			if (num2 != -1 && num2 != cityId)
			{
				_1 = 13608;
				return false;
			}
			int num3 = Grid2D._0024Ffb(item.Position);
			if (!_1.HasDefendFormationGrid(num3))
			{
				_1 = 13611;
				return false;
			}
			if (!_1.Add(num3))
			{
				_1 = 13612;
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataSBSectActorAiTacticInfo(item.AiTacticId) == null)
			{
				_1 = 13622;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024iDc(List<SBSectDefenceOrganSimpleInfo> _1, HashSet<int> _1, ConfigDataSelfBuildSectCityLevelInfo _1, ConfigDataSelfBuildSectCityInfo _1, out int _1)
	{
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, HashSet<int>> dictionary2 = new Dictionary<int, HashSet<int>>();
		foreach (SBSectDefenceOrganSimpleInfo item in _1)
		{
			int id = item.Id;
			if (_0024lXD(id) == null)
			{
				_1 = 13556;
				return false;
			}
			ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(id);
			if (configDataSelfBuildSectOrganInfo == null)
			{
				_1 = -111;
				return false;
			}
			num += configDataSelfBuildSectOrganInfo.Cost;
			if (num > _1.MaxOrganCost)
			{
				_1 = 13609;
				return false;
			}
			int battleSceneId = _1.BattleSceneId;
			foreach (SBSectBattleGrid item2 in _0024qec(battleSceneId, id, item.Position))
			{
				int num2 = Grid2D._0024ffb(item2._0024YZc(), item2._0024zZc());
				if (!_1.HasDefendFormationGrid(num2))
				{
					_1 = 13611;
					return false;
				}
				if (!_1.Add(num2))
				{
					_1 = 13612;
					return false;
				}
				if (dictionary2.TryGetValue(num2, out var value) && value.Contains((int)configDataSelfBuildSectOrganInfo.Type))
				{
					_1 = 13613;
					return false;
				}
			}
			foreach (SBSectBattleGridRepelInfo item3 in _0024Qec(battleSceneId, id, item.Position))
			{
				SBSectBattleGrid pos = item3.Pos;
				int key = Grid2D._0024ffb(pos._0024YZc(), pos._0024zZc());
				if (!dictionary2.TryGetValue(key, out var value2))
				{
					value2 = new HashSet<int>();
					dictionary2.Add(key, value2);
				}
				foreach (int repelType in item3.RepelTypes)
				{
					value2.Add(repelType);
				}
			}
			if (!dictionary.ContainsKey(id))
			{
				dictionary.set_Item(id, 1);
			}
			else
			{
				dictionary.get_Item(id)++;
			}
		}
		foreach (KeyValuePair<int, int> item4 in dictionary)
		{
			if (item4.Value > _0024kXD(item4.Key))
			{
				_1 = 13610;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private SBSectDefencePlayerInfo _0024IDc()
	{
		SBSectDefencePlayerInfo sBSectDefencePlayerInfo = new SBSectDefencePlayerInfo();
		sBSectDefencePlayerInfo.UserId = m_compBasicCtxBase._0024PeD();
		sBSectDefencePlayerInfo.IsRobot = false;
		IStaticActor staticActor = _0024idc();
		if (staticActor != null)
		{
			sBSectDefencePlayerInfo.ChiefId = staticActor._0024QeC();
			sBSectDefencePlayerInfo.ChiefSkinId = staticActor._0024ReC();
		}
		sBSectDefencePlayerInfo.HomeStyleId = _0024RLb._0024TYe();
		sBSectDefencePlayerInfo.PlaqueStyleId = _0024RLb._0024WYe();
		sBSectDefencePlayerInfo.Force = _0024RLb._0024Ize();
		return sBSectDefencePlayerInfo;
	}

	private SBSectCityDefenceInfo _0024jDc(int _1)
	{
		return new SBSectCityDefenceInfo
		{
			Id = _1,
			Level = _0024RLb._0024Yze(_1),
			Strategy = 0,
			BattleAssistId = 0
		};
	}

	private SBSectCityDefenceInfo _0024JDc(SBSectCityDefenceSimpleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SBSectCityDefenceInfo sBSectCityDefenceInfo = new SBSectCityDefenceInfo();
		sBSectCityDefenceInfo.Id = _1.Id;
		sBSectCityDefenceInfo.Level = _0024RLb._0024Yze(_1.Id);
		sBSectCityDefenceInfo.Strategy = _1.Strategy;
		sBSectCityDefenceInfo.BattleAssistId = _1.BattleAssistId;
		foreach (SBSectDefenceCharSimpleInfo charSimpleInfo in _1.CharSimpleInfos)
		{
			IStaticActor staticActor = _0024ayD(charSimpleInfo.CharId);
			SBSectDefenceCharInfo item = new SBSectDefenceCharInfo
			{
				InstanceInfo = staticActor._0024oGD(),
				Position = charSimpleInfo.Position,
				ActionValue = charSimpleInfo.ActionValue,
				AiTacticId = charSimpleInfo.AiTacticId
			};
			sBSectCityDefenceInfo.CharInfos.Add(item);
		}
		foreach (SBSectDefenceOrganSimpleInfo organSimpleInfo in _1.OrganSimpleInfos)
		{
			SBSectOrganInfo sBSectOrganInfo = _0024lXD(organSimpleInfo.Id);
			SBSectDefenceOrganInfo item2 = new SBSectDefenceOrganInfo
			{
				Id = sBSectOrganInfo.Id,
				Level = sBSectOrganInfo.Level,
				Position = organSimpleInfo.Position
			};
			sBSectCityDefenceInfo.OrganInfos.Add(item2);
		}
		return sBSectCityDefenceInfo;
	}

	private void _0024kDc(SBSectCityDefenceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		int id = _1.Id;
		foreach (SBSectDefenceCharInfo charInfo in _1.CharInfos)
		{
			if (charInfo.InstanceInfo != null)
			{
				_0024RLb._0024AZe(charInfo.InstanceInfo.m_charId, id);
			}
		}
	}

	private void _0024KDc(SBSectCityDefenceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (SBSectDefenceCharInfo charInfo in _1.CharInfos)
		{
			if (charInfo.InstanceInfo != null)
			{
				_0024RLb._0024bZe(charInfo.InstanceInfo.m_charId);
			}
		}
	}

	private bool _0024lDc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024RLb._0024gZe();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			return m_compBasicCtxBase._0024Jpd() < sBSectChallengeInfo.StatusTimeoutTime;
		}
		return false;
	}

	private bool _0024LDc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024RLb._0024gZe();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			return sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024Jpd();
		}
		return false;
	}

	protected void _0024mDc(SetChallengeEndType _1, bool _1 = false)
	{
		_0024lPB("SetChallengeEnd type:{0} cancel:{1}", _1, _1);
		_0024RLb._0024HZe();
	}

	protected virtual void _0024nfe(DateTime _1)
	{
		DateTime dateTime = _1;
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SBSectBattleChallengeTime;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (configDataConfigableConstInt > 0)
		{
			dateTime = dateTime.AddMinutes(configDataConfigableConstInt);
		}
		_0024RLb._0024iZe(dateTime, _0024RyD());
	}

	protected virtual void _0024qVd(int _1, bool _1, bool _1, int _1, int _1, int _1, ulong _1, List<int> _1, List<int> _1, List<BagItem> _1)
	{
		if (_1 > 0)
		{
			m_compBasicCtxBase._0024FDD(CurrencyType.CurrencyType_SBSectReputation, _1, GameFunctionType.GameFunctionType_SelfBuildSect);
		}
		_0024RLb._0024JZe(_1, _1, _1);
		bool flag = true;
		foreach (int item in _0024MDc(_1))
		{
			if (!_0024RLb._0024IZe(_1, item))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			_0024RLb._0024jZe(_1, SBSectCityChallengeStatus.Win);
		}
		_0024RLb._0024kZe(_1, _1, _1, _1);
	}

	private IEnumerable<int> _0024MDc(int _1)
	{
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1);
		if (configDataSelfBuildSectCityInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSelfBuildSectCityInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return configDataBattleSceneInfo.BattleAchievementIds;
	}

	protected bool _0024nDc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SBSectMaxMoraleForForceSettle;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (sBSectChallengeInfo.GetTotalMorale >= configDataConfigableConstInt)
		{
			return true;
		}
		configableConstId = ConfigableConstId.ConfigableConstId_SBSectMaxBattleTimes;
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (sBSectChallengeInfo.BattleTimes >= configDataConfigableConstInt2)
		{
			return true;
		}
		return false;
	}

	private void _0024NDc()
	{
		int num = m_compBattleBase._0024Gfd(0);
		if (num == _0024SyD() && _0024ByD(out var _))
		{
			SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
			if (sBSectChallengeInfo != null && sBSectChallengeInfo.Status == SBSectChallengeStatus.Challenging && !(sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024Jpd()))
			{
				int num2 = m_compBattleBase._0024Gfd(1);
				_0024qVd(num2, _1: false, _1: true, 0, 0, 0, 0uL, null, null, null);
				string text = _0024pDc();
				bool flag = sBSectChallengeInfo.FromRevengeId != 0;
				SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024PDc(num2);
				m_operateLog.OutputSBSectCityChallengeFinish(num, _1: false, text, flag, sBSectCityDefenceInfo, null, null, 0, 0, 0, sBSectChallengeInfo.GetTotalReputation, null, null, null, null);
			}
		}
	}

	protected int _0024oDc(bool _1)
	{
		ConfigableConstId configableConstId = (_1 ? ConfigableConstId.ConfigableConstId_SBSectBattleWinReputation : ConfigableConstId.ConfigableConstId_SBSectBattleFailReputation);
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
	}

	protected void _0024ODc(int _1, List<int> _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024PDc(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SBSectKillCharReputation;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (configDataConfigableConstInt > 0)
		{
			foreach (SBSectDefenceCharInfo charInfo in sBSectCityDefenceInfo.CharInfos)
			{
				if (charInfo.InstanceInfo != null && _1.Contains(charInfo.InstanceInfo.m_charId))
				{
					_1 += configDataConfigableConstInt;
				}
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SBSectDefenceOrganInfo organInfo in sBSectCityDefenceInfo.OrganInfos)
		{
			if (!hashSet.Add(organInfo.Id))
			{
				continue;
			}
			ConfigDataSelfBuildSectOrganLevelInfo confOrganLvInfo = SelfBuildSectHelper._0024Tlb(organInfo.Id, organInfo.Level);
			if (confOrganLvInfo != null && confOrganLvInfo.CharacterId != 0 && confOrganLvInfo.KillReputation != 0)
			{
				int num = Enumerable.Count(_1, (int num2) => num2 == confOrganLvInfo.CharacterId);
				if (num != 0)
				{
					_1 += num * confOrganLvInfo.KillReputation;
				}
			}
		}
	}

	protected string _0024pDc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.DefenderInfo != null && sBSectChallengeInfo.DefenderInfo.PlayerInfo != null)
		{
			return sBSectChallengeInfo.DefenderInfo.PlayerInfo.UserId;
		}
		return null;
	}

	protected SBSectCityDefenceInfo _0024PDc(int _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
		if (sBSectChallengeInfo == null || sBSectChallengeInfo.DefenderInfo == null)
		{
			return null;
		}
		sBSectChallengeInfo.DefenderInfo.CityDefenceInfos.TryGetValue(_1, out var value);
		return value;
	}

	private IEnumerable<SBSectCityDefenceInfo> _0024qDc(int _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
		if (sBSectChallengeInfo == null || sBSectChallengeInfo.DefenderInfo == null)
		{
			yield break;
		}
		foreach (SBSectCityDefenceInfo value2 in sBSectChallengeInfo.DefenderInfo.CityDefenceInfos.Values)
		{
			if (value2.Id != _1 && (!sBSectChallengeInfo.CityChallengeInfos.TryGetValue(value2.Id, out var value) || value.Status != SBSectCityChallengeStatus.Win))
			{
				yield return value2;
			}
		}
	}

	private IEnumerable<SBSectCityDefenceInfo> _0024QDc(int _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024RLb._0024BZe();
		if (sBSectDefenceInfo == null)
		{
			yield break;
		}
		foreach (SBSectCityDefenceInfo value in sBSectDefenceInfo.CityDefenceInfos.Values)
		{
			if (value.Id != _1)
			{
				yield return value;
			}
		}
	}

	private void _0024rDc(SBSectCityDefenceInfo _1, ref List<int> _1)
	{
		if (_1 != null && _1.BattleAssistId > 0)
		{
			_1.Add(_1.BattleAssistId);
		}
	}

	private void _0024RDc(SBSectCityDefenceInfo _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 == null || _1.Strategy == 0)
		{
			return;
		}
		ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(_1.Id, _1.Level);
		if (cityLevelInfo == null)
		{
			return;
		}
		AssistTargetInfo strategyInfo = cityLevelInfo.GetStrategyInfo(_1.Strategy);
		if (strategyInfo != null)
		{
			switch (strategyInfo.Target)
			{
			case AssistEffectTarget.AssistEffectTarget_Self:
				_1.Add(strategyInfo.AssistId);
				break;
			case AssistEffectTarget.AssistEffectTarget_Enemy:
				_1.Add(strategyInfo.AssistId);
				break;
			case AssistEffectTarget.AssistEffectTarget_Both:
				_1.Add(strategyInfo.AssistId);
				_1.Add(strategyInfo.AssistId);
				break;
			}
		}
	}

	private void _0024sDc(IEnumerable<SBSectCityDefenceInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (SBSectCityDefenceInfo item in _1)
		{
			ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(item.Id, item.Level);
			if (cityLevelInfo == null)
			{
				continue;
			}
			foreach (AssistTargetInfo item2 in cityLevelInfo.MajorCityAssist)
			{
				switch (item2.Target)
				{
				case AssistEffectTarget.AssistEffectTarget_Self:
					_1.Add(item2.AssistId);
					break;
				case AssistEffectTarget.AssistEffectTarget_Enemy:
					_1.Add(item2.AssistId);
					break;
				case AssistEffectTarget.AssistEffectTarget_Both:
					_1.Add(item2.AssistId);
					_1.Add(item2.AssistId);
					break;
				}
			}
		}
	}

	private IEnumerable<int> _0024SDc(IEnumerable<SBSectCityDefenceInfo> _1)
	{
		if (_1 == null)
		{
			yield break;
		}
		foreach (SBSectCityDefenceInfo item in _1)
		{
			ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(item.Id, item.Level);
			if (cityLevelInfo == null)
			{
				continue;
			}
			foreach (int item2 in cityLevelInfo.MajorCityTrigger)
			{
				if (item2 > 0)
				{
					yield return item2;
				}
			}
		}
	}

	protected List<PlayerTeamBattleFormationInfo.Item> _0024tDc(int _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024PDc(_1);
		return _0024uDc(sBSectCityDefenceInfo);
	}

	protected List<PlayerTeamBattleFormationInfo.Item> _0024TDc(int _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024RLb._0024CZe(_1);
		return _0024uDc(sBSectCityDefenceInfo);
	}

	protected List<PlayerTeamBattleFormationInfo.Item> _0024uDc(SBSectCityDefenceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		List<PlayerTeamBattleFormationInfo.Item> list = new List<PlayerTeamBattleFormationInfo.Item>();
		if (_1.CharInfos.Count == 0)
		{
			return list;
		}
		foreach (SBSectDefenceCharInfo charInfo in _1.CharInfos)
		{
			PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
			item.m_charIntanceInfo = charInfo.InstanceInfo;
			item.m_location = charInfo.Position;
			item.m_actionValue = charInfo.ActionValue;
			item.m_aiTacticId = charInfo.AiTacticId;
			list.Add(item);
		}
		return list;
	}

	protected void _0024UDc(int _1)
	{
		int num = _0024RLb._0024aZe(_1);
		if (num != -1)
		{
			IStaticActor staticActor = _0024ayD(_1);
			if (staticActor != null)
			{
				CharInstanceInfo charInstanceInfo = staticActor._0024oGD();
				_0024RLb._0024eZe(num, charInstanceInfo);
				_0024lPB("[SBSect] UpdateDefenceCharInstanceInfo cityId:{0} charId:{1}", num, _1);
			}
		}
	}

	protected void _0024vDc()
	{
		if (_0024RLb._0024BZe() != null)
		{
			_0024RLb._0024fZe(_0024RLb._0024TYe(), _0024RLb._0024WYe());
			_0024lPB("[SBSect] UpdateMyDefenceHomeAndPlauqe homeStyleId:{0} plaqueStyleId:{1}", _0024RLb._0024TYe(), _0024RLb._0024WYe());
		}
	}

	protected void _0024VDc(int _1, bool _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024RLb._0024BZe();
		if (sBSectDefenceInfo != null && (!_1 || (sBSectDefenceInfo.PlayerInfo.ChiefId != 0 && sBSectDefenceInfo.PlayerInfo.ChiefId == _1)))
		{
			IStaticActor staticActor = _0024ayD(_1);
			if (staticActor != null)
			{
				_0024RLb._0024FZe(staticActor);
				_0024lPB("[SBSect] UpdateMyDefenceChiefInfo chielId:{0}", _1);
			}
		}
	}

	protected void _0024wDc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024RLb._0024gZe();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.FromRevengeId != 0)
		{
			_0024Nfe(sBSectChallengeInfo.FromRevengeId);
		}
	}

	protected virtual void _0024Nfe(ulong _1)
	{
		SBSectChallengeReportInfo sBSectChallengeReportInfo = _0024WDc(_1);
		if (sBSectChallengeReportInfo != null)
		{
			sBSectChallengeReportInfo.IsRevenged = true;
		}
	}

	protected virtual Dictionary<ulong, SBSectChallengeReportInfo> _0024ofe()
	{
		return m_reports;
	}

	protected SBSectChallengeReportInfo _0024WDc(ulong _1)
	{
		SBSectChallengeReportInfo value = null;
		if (_0024ofe().TryGetValue(_1, out value))
		{
			return value;
		}
		return null;
	}

	public bool _0024pXD(ulong _1, ulong _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_SelfBuildSect, out _1))
		{
			return false;
		}
		SBSectChallengeReportInfo sBSectChallengeReportInfo = _0024WDc(_1);
		if (sBSectChallengeReportInfo == null)
		{
			_1 = 13670;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectCityReportDailySharedLimit);
		if (_0024rXD() >= configDataConfigableConstInt)
		{
			_1 = 13672;
			return false;
		}
		if (sBSectChallengeReportInfo.CityReports.Find((SBSectChallengeReportCityInfo sBSectChallengeReportCityInfo) => sBSectChallengeReportCityInfo.BattleReportId == _1) == null)
		{
			_1 = 13673;
			return false;
		}
		if (_1 == 0 && !m_compGuildBase._0024YSD())
		{
			_1 = 6105;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024PXD(ulong _1, ulong _1, out SBSectChallengeReportInfo _1, out SBSectChallengeReportCityInfo _1)
	{
		_1 = null;
		_1 = null;
		_1 = _0024WDc(_1);
		if (_1 == null)
		{
			return false;
		}
		_1 = _1.CityReports.Find((SBSectChallengeReportCityInfo sBSectChallengeReportCityInfo) => sBSectChallengeReportCityInfo.BattleReportId == _1);
		if (_1 == null)
		{
			return false;
		}
		return true;
	}

	public void _0024qXD(ulong _1, ulong _1)
	{
		int num = _0024rXD();
		_0024RLb._0024nZe(num + 1);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024QXD()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024RLb._0024mze();
		if (sBSectSeasonInfo == null)
		{
			yield break;
		}
		Dictionary<ulong, SBSectChallengeReportInfo> dictionary = _0024ofe();
		foreach (ulong reportId in sBSectSeasonInfo.ReportIds)
		{
			SBSectChallengeReportInfo value = null;
			if (dictionary.TryGetValue(reportId, out value))
			{
				yield return value;
			}
		}
	}

	public int _0024rXD()
	{
		return _0024RLb._0024mze()?.ReportTodaySharedNum ?? 0;
	}

	private void _0024xDc()
	{
		_0024RLb._0024nZe(0);
	}

	public void _0024Ofe(int _1)
	{
		_0024gDc(_1);
	}

	public bool _0024pfe(int _1, int _1, out int _1)
	{
		if (ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(_1, _1) == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024ZyD(_1) == -1)
		{
			_1 = 13603;
			return false;
		}
		_0024RLb._0024yze(_1, _1);
		_0024RLb._0024DZe(_1, _1, _1: false);
		_1 = 0;
		return true;
	}

	public bool _0024Pfe(int _1, out int _1)
	{
		if (!_0024ByD(out _1))
		{
			return false;
		}
		SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
		if (sBSectChallengeInfo == null)
		{
			_1 = 13614;
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			_1 = 13615;
			return false;
		}
		if (sBSectChallengeInfo.Status != SBSectChallengeStatus.Challenging || sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024Jpd())
		{
			_1 = 13616;
			return false;
		}
		_0024RLb._0024KZe(_1);
		return true;
	}

	protected virtual void _0024qfe()
	{
		_0024XDc();
		_0024yDc();
		_0024YDc();
	}

	protected void _0024XDc()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouDailyPrayTime);
		if (configDataConfigableConstInt > 0)
		{
			_0024RLb._0024zZe(configDataConfigableConstInt);
		}
		else
		{
			_0024RLb._0024zZe(0);
		}
	}

	protected void _0024yDc()
	{
		int num = _0024RLb._0024kze();
		List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(num);
		if (seasonAllHuanShouResourcePoint == null || seasonAllHuanShouResourcePoint.Count == 0)
		{
			return;
		}
		foreach (ConfigDataSBSectHuanShouResourcePointInfo item in seasonAllHuanShouResourcePoint)
		{
			if (item.UnlockSectLevel == 0)
			{
				ConfigDataSelfBuildSectSeasonInfo configDataSelfBuildSectSeasonInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(num);
				if (configDataSelfBuildSectSeasonInfo != null)
				{
					_0024RLb._0024yZe(item.ID, configDataSelfBuildSectSeasonInfo.StartDate);
				}
			}
		}
	}

	protected void _0024YDc()
	{
		int num = _0024kec();
		m_prefabInstanceSlots.Clear();
		for (int i = 0; i < num; i++)
		{
			m_prefabInstanceSlots.Add(null);
		}
		Dictionary<int, SBSectHuanShouPrefabInfo> dictionary = _0024RLb._0024NZe();
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, SBSectHuanShouPrefabInfo> item in dictionary)
		{
			m_prefabInstanceSlots.set_Item(item.Key, new SBSectHuanShouPrefabInstance(item.Value, this));
		}
	}

	public SBSectHuanShouCrystalInstance _0024RXD(long _1)
	{
		if (m_crystalInstanceDict.TryGetValue(_1, out var value))
		{
			return value;
		}
		SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo = m_compBagBase._0024lcD<SBSectHuanShouCrystalItemInfo>(_1);
		if (sBSectHuanShouCrystalItemInfo == null)
		{
			return null;
		}
		value = new SBSectHuanShouCrystalInstance(sBSectHuanShouCrystalItemInfo, this);
		value._0024pEc((SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo2) =>
		{
			if (sBSectHuanShouCrystalItemInfo2 == null)
			{
				return;
			}
			m_compBagBase._0024eCD(sBSectHuanShouCrystalItemInfo2);
			foreach (SBSectHuanShouPrefabInstance prefabInstanceSlot in m_prefabInstanceSlots)
			{
				if (prefabInstanceSlot != null)
				{
					SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024ufe(prefabInstanceSlot._0024Ege());
					if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(sBSectHuanShouCrystalItemInfo2.InstanceId))
					{
						prefabInstanceSlot._0024XEc();
					}
				}
			}
		});
		m_crystalInstanceDict.set_Item(_1, value);
		return value;
	}

	public bool _0024sXD(int _1)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			return false;
		}
		_0024RLb._0024kze();
		if (_0024xyD() < configDataSBSectHuanShouBaseInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public bool _0024SXD(int _1)
	{
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(_1);
		if (configDataSBSectHuanShouCrystalPlateInfo == null)
		{
			return false;
		}
		int num = _0024RLb._0024kze();
		if (configDataSBSectHuanShouCrystalPlateInfo.SeasonId != num)
		{
			return false;
		}
		if (_0024xyD() < configDataSBSectHuanShouCrystalPlateInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public bool _0024tXD(long _1, List<ItemInfo> _1, out int _1)
	{
		_1 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			_1 = 13571;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = sBSectHuanShouCrystalInstance._0024TFe();
		if (sBSectHuanShouCrystalInstance._0024UFe() >= configDataSBSectHuanShouCrystalInfo.GetMaxLevel(sBSectHuanShouCrystalInstance._0024vFe()))
		{
			_1 = 13573;
			return false;
		}
		foreach (ItemInfo item in _1)
		{
			if (item.Count > SelfBuildHelper4HuanShou.s_HuanShouCrystalStrengthenMaxUseItemCount)
			{
				_1 = 13574;
				return false;
			}
			if (item.ItemType != ItemType.ItemType_Item)
			{
				_1 = 13574;
				return false;
			}
			ConfigDataSBSectHuanShouCrystalStrengthenExpInfo configDataSBSectHuanShouCrystalStrengthenExpInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalStrengthenExpInfo(item.ItemId);
			if (configDataSBSectHuanShouCrystalStrengthenExpInfo == null || configDataSBSectHuanShouCrystalStrengthenExpInfo.Exp <= 0)
			{
				_1 = 13574;
				return false;
			}
			if (!m_compBagBase._0024ycD(item.ItemType, item.ItemId, item.Count))
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	public bool _0024TXD(long _1, out int _1)
	{
		_1 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance == null || sBSectHuanShouCrystalInstance._0024TFe() == null)
		{
			_1 = 13571;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo commonConfByEvolveTimes = ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(sBSectHuanShouCrystalInstance._0024vFe() + 1);
		if (commonConfByEvolveTimes == null)
		{
			_1 = 13583;
			return false;
		}
		if (commonConfByEvolveTimes.UnlockSectLevel != 0 && _0024xyD() < commonConfByEvolveTimes.UnlockSectLevel)
		{
			_1 = 13600;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionInfo evolutionDataByEvolveTimes = sBSectHuanShouCrystalInstance._0024TFe().GetEvolutionDataByEvolveTimes(sBSectHuanShouCrystalInstance._0024vFe() + 1);
		if (evolutionDataByEvolveTimes == null)
		{
			_1 = 13583;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024UFe() < commonConfByEvolveTimes.NeedLevel)
		{
			_1 = 13576;
			return false;
		}
		foreach (ItemInfo item in evolutionDataByEvolveTimes.NeedItem)
		{
			if (!m_compBagBase._0024UcD(item))
			{
				if (item.ItemType == ItemType.ItemType_Currency)
				{
					_1 = 2007;
				}
				else
				{
					_1 = 3002;
				}
				break;
			}
		}
		return true;
	}

	public bool _0024zDc(long _1, List<int> _1, out int _1)
	{
		_1 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance == null || sBSectHuanShouCrystalInstance._0024TFe() == null)
		{
			_1 = 13571;
			return false;
		}
		if (_1.Distinct().Count() != _1.Count)
		{
			_1 = 13577;
			return false;
		}
		List<int> list = sBSectHuanShouCrystalInstance._0024WFe();
		Dictionary<SBSectHuanShouCrystalTermGroupType, int> dictionary = new Dictionary<SBSectHuanShouCrystalTermGroupType, int>();
		foreach (int item in _1)
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item);
			if (configDataSBSectHuanShouCrystalTermInfo == null)
			{
				_1 = 13572;
				return false;
			}
			if (configDataSBSectHuanShouCrystalTermInfo.SpecificCrystalType != sBSectHuanShouCrystalInstance._0024TFe().Type)
			{
				_1 = 13578;
				return false;
			}
			if (list.Contains(item))
			{
				_1 = 13577;
				return false;
			}
			if (dictionary.ContainsKey(configDataSBSectHuanShouCrystalTermInfo.TermGroup))
			{
				dictionary.get_Item(configDataSBSectHuanShouCrystalTermInfo.TermGroup)++;
			}
			else
			{
				dictionary.set_Item(configDataSBSectHuanShouCrystalTermInfo.TermGroup, 1);
			}
		}
		ConfigDataSBSectHuanShouCrystalEvolutionInfo evolutionDataByEvolveTimes = sBSectHuanShouCrystalInstance._0024TFe().GetEvolutionDataByEvolveTimes(sBSectHuanShouCrystalInstance._0024vFe() + 1);
		if (dictionary.Count != evolutionDataByEvolveTimes.RemoveAbility.Count)
		{
			_1 = 13578;
			return false;
		}
		foreach (RemoveTermInfo item2 in evolutionDataByEvolveTimes.RemoveAbility)
		{
			if (!dictionary.ContainsKey(item2.TermGroup))
			{
				_1 = 13578;
				return false;
			}
			if (dictionary.get_Item(item2.TermGroup) != item2.Count)
			{
				_1 = 13578;
				return false;
			}
		}
		return true;
	}

	public bool _0024uXD(long _1, int _1, out int _1)
	{
		_1 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			_1 = 13571;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalReforgeEvolveReq);
		if (configDataConfigableConstInt != 0 && sBSectHuanShouCrystalInstance._0024vFe() < configDataConfigableConstInt)
		{
			_1 = 13665;
			return false;
		}
		if (_1 < SelfBuildHelper4HuanShou.s_HuanShouCrystalTermIdxMin || _1 > SelfBuildHelper4HuanShou.s_HuanShouCrystalTermIdxMax)
		{
			_1 = 13579;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalTermSlotInfo configDataSBSectHuanShouCrystalTermSlotInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermSlotInfo(_1);
		if (configDataSBSectHuanShouCrystalTermSlotInfo == null)
		{
			_1 = 13572;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024yFe() != null)
		{
			_1 = 13580;
			return false;
		}
		if (!sBSectHuanShouCrystalInstance._0024YFe(_1))
		{
			_1 = 13581;
			return false;
		}
		if (!m_compBagBase._0024ucD(configDataSBSectHuanShouCrystalTermSlotInfo.ReforgeCost))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024UXD(long _1, out int _1)
	{
		_1 = 0;
		if (!_0024RLb._0024Fze() || !_0024qyD())
		{
			_1 = 13504;
			return false;
		}
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			_1 = 13571;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024yFe() == null)
		{
			_1 = 13582;
			return false;
		}
		return true;
	}

	public bool _0024VXD(long _1, out int _1)
	{
		_1 = 0;
		if (!_0024RLb._0024Fze() || !_0024qyD())
		{
			_1 = 13504;
			return false;
		}
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			_1 = 13571;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024zFe().IsLocked)
		{
			_1 = 3010;
			return false;
		}
		return true;
	}

	public bool _0024vXD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024RLb._0024Fze() || !_0024qyD())
		{
			_1 = 13504;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalComposeInfo configDataSBSectHuanShouCrystalComposeInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalComposeInfo(_1);
		if (configDataSBSectHuanShouCrystalComposeInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (_0024RLb._0024UZe(_1))
		{
			_1 = 13624;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalFragId);
		BagItem bagItem = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_Item, configDataConfigableConstInt);
		if (bagItem == null || bagItem.m_count < configDataSBSectHuanShouCrystalComposeInfo.FragmentCount)
		{
			_1 = 13625;
			return false;
		}
		return true;
	}

	public List<SBSectHuanShouCrystalPlanInfo> _0024wXD()
	{
		List<SBSectHuanShouCrystalPlanInfo> list = new List<SBSectHuanShouCrystalPlanInfo>();
		int num = _0024lec();
		for (int i = 0; i < num; i++)
		{
			list.Add(_0024RLb._0024OZe(i));
		}
		return list;
	}

	public List<SBSectHuanShouPrefabInstance> _0024WXD()
	{
		return m_prefabInstanceSlots;
	}

	public List<KeyValuePair<int, int>> _0024xXD(int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024ufe(_1);
		if (sBSectHuanShouCrystalPlanInfo == null)
		{
			return dictionary.ToList();
		}
		foreach (long slotCrystalId in sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList)
		{
			if (slotCrystalId == 0L)
			{
				continue;
			}
			SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Tfe(slotCrystalId);
			if (sBSectHuanShouCrystalInstance == null)
			{
				continue;
			}
			foreach (SBSectHuanShouCrystalTermInfo item in sBSectHuanShouCrystalInstance._0024XFe())
			{
				if (item == null || !sBSectHuanShouCrystalInstance._0024YFe(item.SlotIdx))
				{
					continue;
				}
				ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item.TermType);
				if (configDataSBSectHuanShouCrystalTermInfo == null)
				{
					continue;
				}
				switch (configDataSBSectHuanShouCrystalTermInfo.TermFuncType)
				{
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixHp:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixPAtk:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixPDef:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixMAtk:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixMDef:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixCrit:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultHp:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultPAtk:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultPDef:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultMAtk:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultMDef:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultCrit:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementFire:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementIce:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementElectricity:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementLight:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementShadow:
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementDusk:
				{
					ConfigDataSBSectHuanShouCrystalTermEffectInfo effectInfoByRarity = configDataSBSectHuanShouCrystalTermInfo.GetEffectInfoByRarity(item.Rarity);
					if (effectInfoByRarity != null && effectInfoByRarity.PropertyValue.Count != 0)
					{
						int num = configDataSBSectHuanShouCrystalTermInfo.GetEffectInfoByRarity(item.Rarity).PropertyValue.get_Item(0);
						if (dictionary.ContainsKey(item.TermType))
						{
							dictionary.get_Item(item.TermType) += num;
						}
						else
						{
							dictionary.set_Item(item.TermType, num);
						}
					}
					break;
				}
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_AddBuff:
					if (dictionary.ContainsKey(item.TermType))
					{
						dictionary.set_Item(item.TermType, Math.Max(dictionary.get_Item(item.TermType), (int)item.Rarity));
					}
					else
					{
						dictionary.set_Item(item.TermType, (int)item.Rarity);
					}
					break;
				}
			}
		}
		return dictionary.ToList();
	}

	public bool _0024XXD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024jec(_1))
		{
			_1 = 13584;
			return false;
		}
		SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(_1);
		if (sBSectHuanShouPrefabInstance == null || !sBSectHuanShouPrefabInstance._0024zEc())
		{
			_1 = 13584;
			return false;
		}
		if (sBSectHuanShouPrefabInstance._0024hge())
		{
			_1 = 13585;
			return false;
		}
		return true;
	}

	public bool _0024yXD(int _1, out int _1)
	{
		_1 = 0;
		if (_1 < 0 || _1 >= SelfBuildHelper4HuanShou.s_HuanShouSnapshotMaxSlot)
		{
			_1 = 13586;
			return false;
		}
		SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = _0024RLb._0024xZe(_1);
		int num = _0024RLb._0024kze();
		if (sBSectHuanShouSnapshotInfo != null && sBSectHuanShouSnapshotInfo.SavedSeason == num)
		{
			_1 = 13585;
			return false;
		}
		return true;
	}

	public bool _0024YXD(int _1)
	{
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(_1);
		if (configDataSBSectHuanShouResourcePointInfo == null)
		{
			return false;
		}
		int num = _0024RLb._0024kze();
		if (configDataSBSectHuanShouResourcePointInfo.SeasonId != num)
		{
			return false;
		}
		if (_0024xyD() < configDataSBSectHuanShouResourcePointInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public bool _0024zXD(int _1)
	{
		ConfigDataSBSectHuanShouPrayPointInfo configDataSBSectHuanShouPrayPointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouPrayPointInfo(_1);
		if (configDataSBSectHuanShouPrayPointInfo == null)
		{
			return false;
		}
		int num = _0024RLb._0024kze();
		if (configDataSBSectHuanShouPrayPointInfo.SeasonId != num)
		{
			return false;
		}
		if (_0024xyD() < configDataSBSectHuanShouPrayPointInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public int _0024fXD()
	{
		return _0024RLb._0024ZZe();
	}

	public int _0024FXD(int _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouResourceProduceSeconds);
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(_1);
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		DateTime dateTime2 = _0024RLb._0024YZe(_1);
		if (dateTime2 == DateTime.MinValue)
		{
			return 0;
		}
		double totalSeconds = (dateTime - dateTime2).TotalSeconds;
		double num = configDataConfigableConstInt * configDataSBSectHuanShouResourcePointInfo.MaxStoreAmount;
		if (totalSeconds >= num)
		{
			return configDataSBSectHuanShouResourcePointInfo.MaxStoreAmount;
		}
		return (int)(totalSeconds / (double)configDataConfigableConstInt);
	}

	public SBSectHuanShouSnapshotInfo _0024gXD(int _1)
	{
		return _0024RLb._0024xZe(_1);
	}

	public bool _0024GXD(int _1, out int _1)
	{
		if (!m_compGameFunBase._0024lpD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, out _1))
		{
			return false;
		}
		if (!_0024qyD())
		{
			_1 = 13504;
			return false;
		}
		if (_1 >= 0 && _0024tfe(_1) == null)
		{
			_1 = 13584;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024hXD(int _1)
	{
		if (!m_compGameFunBase._0024lpD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, out var _))
		{
			return false;
		}
		if (m_compBattleBase._0024gfd() == BattleType.BattleType_SelfBuildSect)
		{
			return true;
		}
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1)?.IsHuanShouOpen ?? false;
	}

	public void _0024Qfe(int _1)
	{
		List<BagItem> list = m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_HuanShouCrystal).ToList();
		if (list.Count != 0)
		{
			BagItem bagItem = list.First();
			_0024RLb._0024sZe(0, 1);
			_0024RLb._0024SZe(0, 0, bagItem.InstanceId);
			_0024Cec(0);
			for (int i = 0; i < _1; i++)
			{
				_0024RLb._0024PZe(i, 1);
				_0024RLb._0024QZe(i, 0);
				_0024cec(i);
			}
		}
	}

	public void _0024rfe()
	{
		foreach (SBSectHuanShouCrystalItemInfo item in m_compBagBase._0024LcD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal))
		{
			if (item.InstanceInfo.TotalExp > 0)
			{
				item.InstanceInfo.TotalExp = 0;
				item.InstanceInfo.EvolveTimes = 0;
				item.InstanceInfo.ReforgeTerm = null;
				item.InstanceInfo.IsReset = true;
			}
			m_compBagBase._0024eCD(item);
		}
	}

	public void _0024Rfe(int _1)
	{
		_0024RLb._0024XZe(null, _1);
	}

	public int _0024sfe(Predicate<SBSectHuanShouCrystalItemInfo> _1)
	{
		IEnumerable<SBSectHuanShouCrystalItemInfo> enumerable = m_compBagBase._0024LcD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal);
		if (_1 == null)
		{
			return enumerable.Count();
		}
		int num = 0;
		foreach (SBSectHuanShouCrystalItemInfo item in enumerable)
		{
			if (_1(item))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024Sfe()
	{
		int num = 0;
		foreach (SBSectHuanShouCrystalItemInfo item in m_compBagBase._0024LcD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal))
		{
			int num2 = SBSectHuanShouCrystalInstance._0024SEc(item);
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	public SBSectHuanShouPrefabInstance _0024tfe(int _1)
	{
		if (!_0024jec(_1))
		{
			return null;
		}
		SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(_1);
		if (sBSectHuanShouPrefabInstance == null || !sBSectHuanShouPrefabInstance._0024zEc())
		{
			return null;
		}
		return sBSectHuanShouPrefabInstance;
	}

	public SBSectHuanShouCrystalInstance _0024Tfe(long _1)
	{
		return _0024RXD(_1);
	}

	public SBSectHuanShouCrystalPlanInfo _0024ufe(int _1)
	{
		return _0024RLb._0024OZe(_1);
	}

	private List<KeyValuePair<int, int>> _0024Ufe(int _1)
	{
		return _0024xXD(_1);
	}

	List<KeyValuePair<int, int>> ISBSectHuanShouPrefabInstanceEnv._0024dge(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ufe
		return this._0024Ufe(_1);
	}

	public PropertiesCalculater _0024vfe()
	{
		return m_propertiesCalculaterPool._0024SKC() as PropertiesCalculater;
	}

	protected void _0024ZDc()
	{
		if (_0024RLb._0024Fze())
		{
			int num = _0024RLb._0024Hze();
			ConfigDataSelfBuildSectSeasonInfo configDataSelfBuildSectSeasonInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(num);
			if (configDataSelfBuildSectSeasonInfo != null && !(m_compBasicCtxBase._0024Jpd() < configDataSelfBuildSectSeasonInfo.RewardEndDate) && !(m_compBasicCtxBase._0024Jpd() < m_lastHuanShouSnapshotTickTime.AddSeconds(s_HuanShouSnapshotTickPeriodSeconds)))
			{
				_0024Bec(num);
				m_lastHuanShouSnapshotTickTime = m_compBasicCtxBase._0024Jpd();
			}
		}
	}

	protected void _0024aec()
	{
		m_propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true);
		_0024YDc();
		m_crystalInstanceDict.Clear();
	}

	protected void _0024Aec()
	{
		if (_0024qyD())
		{
			_0024XDc();
		}
	}

	protected void _0024bec(int _1, int _1)
	{
		foreach (SBSectHuanShouCrystalItemInfo item in m_compBagBase._0024LcD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal))
		{
			if (item.InstanceInfo.TotalExp > 0)
			{
				item.InstanceInfo.TotalExp = 0;
				item.InstanceInfo.EvolveTimes = 0;
				item.InstanceInfo.ReforgeTerm = null;
				item.InstanceInfo.IsReset = true;
			}
			m_compBagBase._0024eCD(item);
		}
		ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(667);
		if (configDataConfigableConst != null)
		{
			string[] array = configDataConfigableConst.StringValue.Split('/');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					BagItem bagItem = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_Item, result);
					if (bagItem != null && bagItem.m_count != 0)
					{
						m_compBagBase._0024ocD(ItemType.ItemType_Item, result, bagItem.m_count, GameFunctionType.GameFunctionType_None);
					}
				}
			}
		}
		_0024Bec(_1);
		for (int j = 0; j < m_prefabInstanceSlots.Count; j++)
		{
			m_prefabInstanceSlots.set_Item(j, (SBSectHuanShouPrefabInstance)null);
		}
		m_crystalInstanceDict.Clear();
	}

	protected void _0024Bec(int _1)
	{
		int num = 0;
		int num2 = _0024kec();
		for (int i = 0; i < SelfBuildHelper4HuanShou.s_HuanShouSnapshotMaxSlot; i++)
		{
			SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = _0024RLb._0024xZe(i);
			if ((sBSectHuanShouSnapshotInfo != null && sBSectHuanShouSnapshotInfo.HuanShouId != 0) || (sBSectHuanShouSnapshotInfo != null && sBSectHuanShouSnapshotInfo.SavedSeason == _1))
			{
				continue;
			}
			for (int j = num; j < num2; j++)
			{
				if (_0024XXD(j, out var _))
				{
					SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo2 = m_prefabInstanceSlots.get_Item(j)._0024ZEc();
					sBSectHuanShouSnapshotInfo2.SavedSeason = _1;
					_0024RLb._0024XZe(sBSectHuanShouSnapshotInfo2, i);
					_0024RLb._0024qZe(j);
					num = j + 1;
					break;
				}
			}
		}
	}

	protected void _0024cec(int _1)
	{
		SBSectHuanShouPrefabInfo sBSectHuanShouPrefabInfo = _0024RLb._0024oZe(_1);
		if (sBSectHuanShouPrefabInfo == null)
		{
			m_prefabInstanceSlots.set_Item(_1, (SBSectHuanShouPrefabInstance)null);
		}
		else if (m_prefabInstanceSlots.get_Item(_1) == null)
		{
			m_prefabInstanceSlots.set_Item(_1, new SBSectHuanShouPrefabInstance(sBSectHuanShouPrefabInfo, this));
		}
		else
		{
			m_prefabInstanceSlots.get_Item(_1)._0024XEc();
		}
	}

	protected void _0024Cec(int _1)
	{
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024ufe(_1);
		for (int i = 0; i < m_prefabInstanceSlots.Count; i++)
		{
			if (m_prefabInstanceSlots.get_Item(i) != null && m_prefabInstanceSlots.get_Item(i)._0024Ege() == _1)
			{
				if (sBSectHuanShouCrystalPlanInfo == null)
				{
					_0024RLb._0024QZe(i, 0);
				}
				m_prefabInstanceSlots.get_Item(i)._0024XEc();
			}
		}
	}

	protected void _0024dec(SBSectHuanShouCrystalItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_compBagBase._0024eCD(_1);
		foreach (SBSectHuanShouPrefabInstance prefabInstanceSlot in m_prefabInstanceSlots)
		{
			if (prefabInstanceSlot != null)
			{
				SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024ufe(prefabInstanceSlot._0024Ege());
				if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(_1.InstanceId))
				{
					prefabInstanceSlot._0024XEc();
				}
			}
		}
	}

	protected void _0024Dec(int _1, int _1, long _1)
	{
		if (!_0024RLb._0024JYe())
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_HuanShouCrystal)
		{
			return;
		}
		int num = _0024lec();
		for (int i = 0; i < num; i++)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024RLb._0024OZe(i);
			if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(_1))
			{
				_0024RLb._0024uZe(i, _1);
				_0024Cec(i);
			}
		}
		m_crystalInstanceDict.Remove(_1);
	}

	protected void _0024eec(long _1, int _1)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance != null)
		{
			sBSectHuanShouCrystalInstance._0024PEc(_1);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectHuanShouEnhance);
			m_compPipeBase._0024AnD(gameEventDefault);
		}
	}

	protected void _0024Eec(long _1, int _1, List<int> _1, SBSectHuanShouCrystalTermInfo _1)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			return;
		}
		if (_1 != null)
		{
			sBSectHuanShouCrystalInstance._0024QEc(_1.SlotIdx, _1);
		}
		sBSectHuanShouCrystalInstance._0024qEc(_1);
		foreach (int item in _1)
		{
			sBSectHuanShouCrystalInstance._0024rEc(item);
		}
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.SBSectHuanShouCrystalEvolve));
	}

	protected void _0024fec(long _1, int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance != null)
		{
			sBSectHuanShouCrystalInstance._0024REc(_1);
			m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.SBSectHuanShouCrystalReforge));
		}
	}

	protected void _0024Fec(long _1, bool _1)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			return;
		}
		SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo = sBSectHuanShouCrystalInstance._0024yFe();
		if (sBSectHuanShouCrystalTermInfo != null)
		{
			if (_1)
			{
				sBSectHuanShouCrystalInstance._0024QEc(sBSectHuanShouCrystalTermInfo.SlotIdx, sBSectHuanShouCrystalTermInfo);
			}
			sBSectHuanShouCrystalInstance._0024REc(null);
		}
	}

	protected void _0024gec(int _1)
	{
		_0024RLb._0024vZe(_1, _1: true);
		bool flag = true;
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSBSectHuanShouCrystalComposeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalComposeInfo())
		{
			if (!_0024RLb._0024UZe(item.Value.ID))
			{
				flag = false;
			}
			if (item.Value.FragmentCount > num)
			{
				num = item.Value.FragmentCount;
			}
		}
		if (flag)
		{
			_0024RLb._0024VZe();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalFragId);
			if (configDataConfigableConstInt != 0 && num > 0)
			{
				m_compBagBase._0024ocD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
			}
		}
	}

	protected void _0024Gec(long _1)
	{
		m_compBagBase._0024OcD(_1, GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
		int num = _0024lec();
		for (int i = 0; i < num; i++)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024RLb._0024OZe(i);
			if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(_1))
			{
				_0024RLb._0024uZe(i, _1);
				_0024Cec(i);
			}
		}
		m_crystalInstanceDict.Remove(_1);
	}

	protected void _0024hec(int _1, int _1, long _1)
	{
		_0024RLb._0024SZe(_1, _1, _1);
		_0024Cec(_1);
	}

	protected void _0024Hec(int _1, int _1)
	{
		_0024RLb._0024tZe(_1, _1);
		_0024Cec(_1);
	}

	protected void _0024iec(int _1, int _1)
	{
		_0024RLb._0024QZe(_1, _1);
		_0024cec(_1);
	}

	protected void _0024Iec(List<KeyValuePair<int, int>> _1)
	{
		int savedSeason = _0024RLb._0024kze();
		foreach (KeyValuePair<int, int> item in _1)
		{
			int key = item.Key;
			int value = item.Value;
			if (value == -1)
			{
				SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = _0024RLb._0024xZe(key);
				if (sBSectHuanShouSnapshotInfo == null || sBSectHuanShouSnapshotInfo.HuanShouId == 0)
				{
					SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo2 = new SBSectHuanShouSnapshotInfo();
					sBSectHuanShouSnapshotInfo2.SavedSeason = savedSeason;
					_0024RLb._0024XZe(sBSectHuanShouSnapshotInfo2, key);
				}
				else
				{
					sBSectHuanShouSnapshotInfo.SavedSeason = savedSeason;
					_0024RLb._0024XZe(sBSectHuanShouSnapshotInfo, key);
				}
				continue;
			}
			SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(value);
			if (sBSectHuanShouPrefabInstance != null)
			{
				SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo3 = sBSectHuanShouPrefabInstance._0024ZEc();
				sBSectHuanShouSnapshotInfo3.SavedSeason = savedSeason;
				_0024RLb._0024qZe(value);
				_0024RLb._0024XZe(sBSectHuanShouSnapshotInfo3, key);
			}
			else
			{
				_0024lPB("[SBSect] HuanShouSnapshotSaveImpl Invalid Prefab idx:{0}", value);
			}
		}
	}

	protected bool _0024jec(int _1)
	{
		int num = _0024kec();
		if (_1 < 0 || _1 >= num)
		{
			return false;
		}
		return true;
	}

	protected bool _0024Jec(int _1)
	{
		int num = _0024lec();
		if (_1 < 0 || _1 > num)
		{
			return false;
		}
		return true;
	}

	protected int _0024kec()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouPrefabSlotCount);
	}

	protected int _0024Kec()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouNameMaxLength);
	}

	protected int _0024lec()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalPlanIdMax);
	}

	protected void _0024Lec()
	{
		_0024tLb = new OrganSurgeryEffectManager(_0024RLb._0024sze());
		_0024mec();
		_0024Mec();
	}

	protected void _0024mec()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganSurgeryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganSurgeryInfo())
		{
			if (_0024RLb._0024Sze(item.Key) == null)
			{
				SBSectOrganSurgeryState state = item.Value.State;
				int ;
				if (state == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock || state == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
				{
					_0024Nec(item.Key, state);
				}
				else if (m_compConditionBase._0024kkD(item.Value.UnlockConditions, out ))
				{
					_0024Nec(item.Key, SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock);
				}
			}
		}
		_0024tLb._0024LEc();
	}

	protected void _0024Mec()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo())
		{
			if (_0024RLb._0024Uze(item.Key) == null && (item.Value.DefaultUnlock || m_compConditionBase._0024kkD(item.Value.UnlockConditions, out var _)))
			{
				_0024oec(item.Key, 1);
				_0024pec(item.Key);
			}
		}
	}

	protected void _0024nec()
	{
		_0024RLb._0024Tze();
		_0024RLb._0024Vze();
		_0024lPB("[SBSect][Organ] reset OrganSurgeryInfos and Organs");
	}

	protected void _0024Nec(int _1, SBSectOrganSurgeryState _1)
	{
		_0024RLb._0024tze(_1, _1);
		_0024lPB("[SBSect][Organ] UpdateOrganSurgeryState id:{0} state:{1}", _1, _1);
		int num = ((_1 == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock) ? 1 : 2);
		int num2 = _0024RLb._0024kze();
		m_operateLog.OutputSBSectOrganOperateLog(num2, 2, _1, num, string.Empty);
	}

	protected void _0024oec(int _1, int _1)
	{
		_0024RLb._0024vze(_1, _1);
		_0024lPB("[SBSect][Organ] UpdateOrganLevel id:{0} level:{1}", _1, _1);
		int num = ((_1 == 1) ? 1 : 2);
		int num2 = _0024RLb._0024kze();
		m_operateLog.OutputSBSectOrganOperateLog(num2, 1, _1, num, _1.ToString());
	}

	public SBSectOrganSurgeryState _0024KXD(int _1)
	{
		return _0024RLb._0024Sze(_1)?.State ?? ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1)?.State ?? SBSectOrganSurgeryState.SBSectOrganSurgeryState_None;
	}

	public bool _0024HXD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_SelfBuildSectOrgan, out _1))
		{
			return false;
		}
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1);
		if (configDataSelfBuildSectOrganSurgeryInfo == null)
		{
			_1 = 13551;
			return false;
		}
		if (_0024KXD(_1) != SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock)
		{
			_1 = 13552;
			return false;
		}
		if (!m_compBagBase._0024ucD(configDataSelfBuildSectOrganSurgeryInfo.StudyCost))
		{
			_1 = 13553;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024iXD(int _1)
	{
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1);
		string text = $"OrganSurgeryStudy:{_1}";
		m_compBagBase._0024rcD(configDataSelfBuildSectOrganSurgeryInfo.StudyCost, GameFunctionType.GameFunctionType_SelfBuildSect, text);
		_0024Nec(_1, SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp);
		_0024Oec(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectOrganSurgeryStudy);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	public bool _0024IXD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_SelfBuildSectOrgan, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1) == null)
		{
			_1 = 13556;
			return false;
		}
		SBSectOrganInfo sBSectOrganInfo = _0024RLb._0024Uze(_1);
		if (sBSectOrganInfo == null)
		{
			_1 = 13557;
			return false;
		}
		if (sBSectOrganInfo.Level >= _0024JXD(_1))
		{
			_1 = 13558;
			return false;
		}
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024Tlb(_1, sBSectOrganInfo.Level);
		if (!m_compConditionBase._0024kkD(configDataSelfBuildSectOrganLevelInfo.UpgradationConditions, out _1))
		{
			_1 = 13559;
			return false;
		}
		if (!m_compBagBase._0024ucD(configDataSelfBuildSectOrganLevelInfo.UpgradationCost))
		{
			_1 = 13560;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024jXD(int _1)
	{
		SBSectOrganInfo sBSectOrganInfo = _0024RLb._0024Uze(_1);
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024Tlb(_1, sBSectOrganInfo.Level);
		JObject jObject = new JObject();
		jObject.Add("OrganUpgrade", _1);
		jObject.Add("level", sBSectOrganInfo.Level);
		m_compBagBase._0024rcD(configDataSelfBuildSectOrganLevelInfo.UpgradationCost, GameFunctionType.GameFunctionType_SelfBuildSect, JsonConvert.SerializeObject(jObject));
		_0024oec(_1, sBSectOrganInfo.Level + 1);
		_0024Pec(sBSectOrganInfo);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectOrganUpgrade);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	public int _0024JXD(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1).DefaultMaxLevel + _0024tLb._0024nEc(SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UpgradeOrganLevelMax, _1);
	}

	public int _0024kXD(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1).DefaultDefenceCount + _0024tLb._0024nEc(SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UpgradeOrganDefenceCount, _1);
	}

	public SBSectOrganInfo _0024lXD(int _1)
	{
		return _0024RLb._0024Uze(_1);
	}

	public IEnumerable<SBSectOrganInfo> _0024Vfe()
	{
		return _0024RLb._0024uze();
	}

	public int _0024wfe(int _1, Predicate<SBSectDefenceOrganInfo> _1)
	{
		int num = 0;
		SBSectDefenceInfo sBSectDefenceInfo = _0024RLb._0024BZe();
		if (sBSectDefenceInfo != null)
		{
			foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in sBSectDefenceInfo.CityDefenceInfos)
			{
				if (_1 != 0 && _1 != cityDefenceInfo.Value.Id)
				{
					continue;
				}
				List<SBSectDefenceOrganInfo> organInfos = cityDefenceInfo.Value.OrganInfos;
				if (_1 == null)
				{
					num += organInfos.Count;
					continue;
				}
				foreach (SBSectDefenceOrganInfo item in organInfos)
				{
					if (_1(item))
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	protected void _0024Oec(int _1)
	{
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1);
		switch (configDataSelfBuildSectOrganSurgeryInfo.EffectType)
		{
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UpgradeCityLevel:
			_0024hDc(configDataSelfBuildSectOrganSurgeryInfo.Params.get_Item(0));
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UnlockOrgan:
			_0024Mec();
			break;
		}
		_0024Sec(_1);
		_0024mec();
	}

	protected void _0024pec(int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectGetOrgan);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	protected void _0024Pec(SBSectOrganInfo _1)
	{
		_0024RLb._0024EZe(_1.Id, _1.Level);
	}

	protected IEnumerable<SBSectBattleGrid> _0024qec(int _1, int _1, Grid2D _1)
	{
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1);
		if (configDataSelfBuildSectOrganInfo == null)
		{
			yield break;
		}
		SBSectBattleSceneGridManager sBSectBattleSceneGridManager = _0024rec(_1);
		SBSectBattleGrid sBSectBattleGrid = sBSectBattleSceneGridManager._0024nUc(_1.X, _1.Y);
		if (sBSectBattleGrid == null)
		{
			yield break;
		}
		if (!configDataSelfBuildSectOrganInfo.IsGiantism)
		{
			yield return sBSectBattleGrid;
			yield break;
		}
		ListUsePool<SBSectBattleGrid> listUsePool = SkillFormHelper._0024By(sBSectBattleSceneGridManager, sBSectBattleGrid, SkillFormType.SkillFormType_Square1);
		foreach (SBSectBattleGrid item in listUsePool)
		{
			yield return item;
		}
		listUsePool._0024Hf();
	}

	protected IEnumerable<SBSectBattleGridRepelInfo> _0024Qec(int _1, int _1, Grid2D _1)
	{
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1);
		if (configDataSelfBuildSectOrganInfo == null)
		{
			yield break;
		}
		SBSectBattleSceneGridManager sBSectBattleSceneGridManager = _0024rec(_1);
		SBSectBattleGrid sBSectBattleGrid = sBSectBattleSceneGridManager._0024nUc(_1.X, _1.Y);
		if (sBSectBattleGrid == null)
		{
			yield break;
		}
		ConfigDataSelfBuildSectOrganRepelInfo configDataSelfBuildSectOrganRepelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganRepelInfo((int)configDataSelfBuildSectOrganInfo.Type);
		Dictionary<SBSectBattleGrid, HashSet<int>> dictionary = new Dictionary<SBSectBattleGrid, HashSet<int>>();
		foreach (SBSectOrganRepelInfo repelInfo in configDataSelfBuildSectOrganRepelInfo.RepelInfos)
		{
			ListUsePool<SBSectBattleGrid> listUsePool = SkillFormHelper._0024By(sBSectBattleSceneGridManager, sBSectBattleGrid, (SkillFormType)repelInfo.Form);
			foreach (SBSectBattleGrid item in listUsePool)
			{
				HashSet<int> value = null;
				if (!dictionary.TryGetValue(item, out value))
				{
					value = new HashSet<int>();
					dictionary.set_Item(item, value);
				}
				value.Add(repelInfo.Type);
			}
			listUsePool._0024Hf();
		}
		foreach (KeyValuePair<SBSectBattleGrid, HashSet<int>> item2 in dictionary)
		{
			yield return new SBSectBattleGridRepelInfo
			{
				Pos = item2.Key,
				RepelTypes = item2.Value
			};
		}
	}

	private SBSectBattleSceneGridManager _0024rec(int _1)
	{
		if (_0024sLb == null)
		{
			_0024sLb = new Dictionary<int, SBSectBattleSceneGridManager>();
		}
		if (!_0024sLb.TryGetValue(_1, out var value))
		{
			value = new SBSectBattleSceneGridManager(_1, _0024SLb);
			_0024sLb.set_Item(_1, value);
		}
		return value;
	}

	private void _0024Rec(SBSectCityDefenceInfo _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != null)
		{
			_1.AddRange(_1.AttackAssistsByOrganSurgery);
			_1.AddRange(_1.DefenceAssistsByOrganSurgery);
		}
	}

	private void _0024sec(SBSectCityDefenceInfo _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (SBSectDefenceOrganInfo organInfo in _1.OrganInfos)
		{
			if (organInfo.Bufs.Count == 0)
			{
				continue;
			}
			ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024Tlb(organInfo.Id, organInfo.Level);
			if (configDataSelfBuildSectOrganLevelInfo.CharacterId == 0)
			{
				continue;
			}
			foreach (int buf in organInfo.Bufs)
			{
				_1.Add(new ParticularBufInfo
				{
					BufId = buf,
					BufSrcType = BufSrcType.SBSectOrganSurgery,
					CharId = configDataSelfBuildSectOrganLevelInfo.CharacterId,
					Pos = organInfo.Position
				});
			}
		}
	}

	private void _0024Sec(int _1)
	{
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1);
		SBSectDefenceInfo sBSectDefenceInfo = _0024RLb._0024BZe();
		if (sBSectDefenceInfo == null || sBSectDefenceInfo.CityDefenceInfos.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in sBSectDefenceInfo.CityDefenceInfos)
		{
			_0024Tec(cityDefenceInfo.Value, configDataSelfBuildSectOrganSurgeryInfo);
		}
	}

	private void _0024tec(int _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024RLb._0024CZe(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		foreach (SBSectOrganSurgeryInfo item in _0024RLb._0024sze())
		{
			if (item.State == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
			{
				ConfigDataSelfBuildSectOrganSurgeryInfo config = item.Config;
				if (config != null)
				{
					_0024Tec(sBSectCityDefenceInfo, config);
				}
			}
		}
	}

	private void _0024Tec(SBSectCityDefenceInfo _1, ConfigDataSelfBuildSectOrganSurgeryInfo _1)
	{
		switch (_1.EffectType)
		{
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_BattleAssist:
			_0024uec(_1, _1);
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_AssistByOrganCount:
			_0024Uec(_1, _1);
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_BufByOrganRangeContainOtherOrgan:
			_0024vec(_1, _1);
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_BufByOrganRangeContainCharacter:
			_0024Vec(_1, _1);
			break;
		}
	}

	private void _0024uec(SBSectCityDefenceInfo _1, ConfigDataSelfBuildSectOrganSurgeryInfo _1)
	{
		int num = _1.Params.get_Item(0);
		if (num == 0 || num == _1.Id)
		{
			_0024RLb._0024lZe(_1.Id, _1.Params.get_Item(1), _1.Params.get_Item(2) == 1);
		}
	}

	private void _0024Uec(SBSectCityDefenceInfo _1, ConfigDataSelfBuildSectOrganSurgeryInfo _1)
	{
		int num = _1.Params.get_Item(0);
		if (num == 0 || num == _1.Id)
		{
			SBSectOrganType type = (SBSectOrganType)_1.Params.get_Item(1);
			int num2 = _1.Params.get_Item(2);
			int num3 = _1.Params.get_Item(3);
			bool flag = _1.Params.get_Item(4) == 1;
			if (Enumerable.Count(_1.OrganInfos, (SBSectDefenceOrganInfo sBSectDefenceOrganInfo) => sBSectDefenceOrganInfo._0024Mlb().Type == type) < num2)
			{
				_0024RLb._0024lZe(_1.Id, num3, flag);
			}
		}
	}

	private void _0024vec(SBSectCityDefenceInfo _1, ConfigDataSelfBuildSectOrganSurgeryInfo _1)
	{
		int num = _1.Params.get_Item(0);
		if (num != 0 && num != _1.Id)
		{
			return;
		}
		SBSectOrganType sBSectOrganType = (SBSectOrganType)_1.Params.get_Item(1);
		int num2 = _1.Params.get_Item(2);
		bool flag = _1.Params.get_Item(3) == 1;
		SBSectOrganType sBSectOrganType2 = (SBSectOrganType)_1.Params.get_Item(4);
		int num3 = _1.Params.get_Item(5);
		bool flag2 = false;
		List<SBSectDefenceOrganInfo> list = null;
		foreach (SBSectDefenceOrganInfo organInfo in _1.OrganInfos)
		{
			if (organInfo._0024Mlb().Type != sBSectOrganType)
			{
				continue;
			}
			foreach (SBSectDefenceOrganInfo organInfo2 in _1.OrganInfos)
			{
				if (organInfo._0024Mlb().Type == sBSectOrganType2 && organInfo != organInfo2 && organInfo.Position._0024Bf(organInfo2.Position) <= num2)
				{
					flag2 = true;
					if (list == null)
					{
						list = new List<SBSectDefenceOrganInfo>();
					}
					list.Add(organInfo);
				}
			}
		}
		if (flag2 ^ flag)
		{
			return;
		}
		foreach (SBSectDefenceOrganInfo item in list)
		{
			_0024RLb._0024LZe(_1.Id, item.Position, num3);
		}
	}

	private void _0024Vec(SBSectCityDefenceInfo _1, ConfigDataSelfBuildSectOrganSurgeryInfo _1)
	{
		int num = _1.Params.get_Item(0);
		if (num != 0 && num != _1.Id)
		{
			return;
		}
		SBSectOrganType sBSectOrganType = (SBSectOrganType)_1.Params.get_Item(1);
		int num2 = _1.Params.get_Item(2);
		int num3 = _1.Params.get_Item(3);
		foreach (SBSectDefenceOrganInfo organInfo in _1.OrganInfos)
		{
			if (organInfo._0024Mlb().Type != sBSectOrganType)
			{
				continue;
			}
			foreach (SBSectDefenceCharInfo charInfo in _1.CharInfos)
			{
				if (organInfo.Position._0024Bf(charInfo.Position) <= num2)
				{
					_0024RLb._0024mZe(_1.Id, charInfo.Position, num3);
				}
			}
		}
	}

	public void _0024Wfe(int _1, SBSectOrganSurgeryState _1)
	{
		if (_1 == 0)
		{
			foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganSurgeryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganSurgeryInfo())
			{
				SBSectOrganSurgeryInfo sBSectOrganSurgeryInfo = _0024RLb._0024Sze(item.Key);
				if (sBSectOrganSurgeryInfo == null || sBSectOrganSurgeryInfo.State != _1)
				{
					_0024Nec(item.Key, _1);
					if (_1 == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
					{
						_0024Oec(item.Key);
					}
				}
			}
			return;
		}
		_0024Nec(_1, _1);
		if (_1 == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
		{
			_0024Oec(_1);
		}
	}

	public void _0024xfe(int _1, int _1)
	{
		if (_1 == 0)
		{
			foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo())
			{
				SBSectOrganInfo sBSectOrganInfo = _0024RLb._0024Uze(item.Key);
				if (sBSectOrganInfo == null || sBSectOrganInfo.Level != _1)
				{
					_0024oec(item.Key, _1);
				}
			}
			return;
		}
		_0024oec(_1, _1);
	}

	public bool _0024wyD(out int _1)
	{
		if (!_0024cyD(out _1))
		{
			return false;
		}
		int num = _0024WyD();
		if (_0024xyD() > num)
		{
			_1 = 0;
			return true;
		}
		_1 = 13535;
		return false;
	}

	public int _0024WyD()
	{
		return _0024RLb._0024wze();
	}

	public int _0024xyD()
	{
		return m_cachedLevel;
	}

	public int _0024XyD()
	{
		_0024yyD(out var _, out var _2);
		return _2;
	}

	public void _0024yyD(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		int num = _0024RLb._0024kze();
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(num);
		if (sBSectReputationSeasonInfo == null)
		{
			return;
		}
		int num2 = _0024wec();
		for (int i = 0; i < sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level; i++)
		{
			if (!sBSectReputationSeasonInfo.ReputationLevelInfoMap.TryGetValue(i, out var value))
			{
				_0024MPB("GetSelfBuildSectReputationInfo, no reputation info for season:{0}, level:{1}", num, i);
				return;
			}
			if (num2 < value.Exp)
			{
				_1 = i;
				_1 = num2;
				return;
			}
			num2 -= value.Exp;
		}
		int num3 = (int)Math.Floor((double)num2 / (double)sBSectReputationSeasonInfo.MaxLevelReputationInfo.Exp);
		_1 = sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level + num3;
		_1 = num2 % sBSectReputationSeasonInfo.MaxLevelReputationInfo.Exp;
	}

	public int _0024YyD()
	{
		return m_compBasicCtxBase._0024gDD(CurrencyType.CurrencyType_SBSectReputation);
	}

	public int _0024zyD()
	{
		return (int)m_compBasicCtxBase._0024IED(CurrencyType.CurrencyType_SBSectReputation);
	}

	protected int _0024wec()
	{
		return (int)m_compBasicCtxBase._0024BeD(CurrencyType.CurrencyType_SBSectReputation);
	}

	protected void _0024Wec()
	{
		m_compBasicCtxBase._0024PDD(CurrencyType.CurrencyType_SBSectReputation);
		_0024RLb._0024Wze(0);
		m_cachedLevel = 0;
	}

	protected void _0024xec(CurrencyType _1, long _1)
	{
		if (_1 != CurrencyType.CurrencyType_SBSectReputation)
		{
			return;
		}
		int num = _0024Yec();
		if (num == m_cachedLevel)
		{
			return;
		}
		List<SBSReputationUnlockInfo> sBSectReputationUnlockInfos = ConfigDataSBSectReputationInfo.GetSBSectReputationUnlockInfos(_0024RLb._0024kze(), m_cachedLevel, num);
		if (sBSectReputationUnlockInfos != null)
		{
			foreach (SBSReputationUnlockInfo item in sBSectReputationUnlockInfos)
			{
				if (item.UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City)
				{
					_0024gDc(item.Param1);
				}
			}
		}
		List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(_0024RLb._0024kze());
		if (seasonAllHuanShouResourcePoint != null)
		{
			foreach (ConfigDataSBSectHuanShouResourcePointInfo item2 in seasonAllHuanShouResourcePoint)
			{
				if (!(_0024RLb._0024YZe(item2.ID) != DateTime.MinValue) && num >= item2.UnlockSectLevel)
				{
					_0024RLb._0024yZe(item2.ID, m_compBasicCtxBase._0024Jpd());
				}
			}
		}
		m_cachedLevel = num;
		_0024Xec(num);
	}

	protected void _0024Xec(int _1)
	{
		_0024mec();
	}

	protected void _0024yec()
	{
		m_cachedLevel = _0024Yec();
	}

	protected int _0024Yec()
	{
		_0024yyD(out var , out var _);
		return ;
	}

	public bool _0024OyD()
	{
		return _0024RLb._0024Hze() > 0;
	}

	public bool _0024pyD()
	{
		return _0024RLb._0024gze();
	}

	public bool _0024PyD()
	{
		return SelfBuildSectSeasonHelper._0024ilb(_0024RLb._0024ize());
	}

	public bool _0024qyD()
	{
		return SelfBuildSectSeasonHelper._0024Ilb(_0024RLb._0024ize());
	}

	public bool _0024QyD()
	{
		return SelfBuildSectSeasonHelper._0024jlb(_0024RLb._0024ize());
	}

	public bool _0024ryD()
	{
		return SelfBuildSectSeasonHelper._0024klb(_0024RLb._0024ize());
	}

	public int _0024RyD()
	{
		return _0024RLb._0024Ize();
	}

	public int _0024syD()
	{
		return _0024RLb._0024Mze();
	}

	public int _0024SyD()
	{
		return _0024RLb._0024Hze();
	}

	protected void _0024zec(int _1, int _1)
	{
		_0024lPB("[SBSect] ResetWhenSeasonSwitch oldSeason:{0} newSeason:{1}", _1, _1);
		_0024Zec();
		_0024nec();
		_0024Wec();
		_0024bec(_1, _1);
		_0024dEc();
	}

	private void _0024Zec()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectTuDiInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectTuDiInfo())
		{
			ConfigDataSelfBuildSectTuDiInfo value = item.Value;
			if (value.ReputationLevel > 0)
			{
				int num = _0024RLb._0024lYe(value.ID);
				if (_0024RLb._0024rYe(num))
				{
					_0024RLb._0024MYe(num);
					_0024Jdc(num);
				}
			}
		}
	}

	protected void _0024aEc(int _1, int _1)
	{
		_0024lPB("[SBSect] InitWhenSeasonSwitch oldSeason:{0} newSeason:{1}", _1, _1);
		_0024FDc();
		_0024qfe();
		_0024Lec();
	}

	protected void _0024AEc()
	{
		if (_0024RLb._0024Fze() && _0024RLb._0024gze() && _0024qyD())
		{
			DateTime dateTime = m_compBasicCtxBase._0024Jpd();
			DateTime dateTime2 = _0024RLb._0024oze(dateTime);
			DateTime dateTime3 = _0024RLb._0024Nze();
			int num = 0;
			num = (dateTime2 - dateTime3).Days;
			if (num < 0)
			{
				num = 0;
			}
			int num2 = _0024RLb._0024Mze();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeRestoreEveryDay);
			int num3 = _0024RLb._0024Mze() + configDataConfigableConstInt * num;
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeMax);
			if (num3 > configDataConfigableConstInt2)
			{
				num3 = configDataConfigableConstInt2;
			}
			_0024RLb._0024Oze(dateTime2, num3);
			_0024lPB("[SBSect] ChallengeRestoreBase oldnum:{0} newnum:{1} max:{2}", num2, num3, configDataConfigableConstInt2);
		}
	}

	protected void _0024bEc()
	{
		if (_0024RLb._0024Fze() && _0024RLb._0024gze() && _0024qyD() && _0024LDc())
		{
			_0024Pdc();
		}
	}

	protected void _0024BEc()
	{
		if (!_0024RLb._0024Fze())
		{
			return;
		}
		if (_0024RLb._0024Gze())
		{
			int num = _0024RLb._0024Hze();
			int num2 = _0024RLb._0024kze();
			if (_0024RLb._0024Jze())
			{
				if (num2 != num)
				{
					_0024zec(num2, num);
					_0024RLb._0024Lze();
					_0024RLb._0024Kze(num);
					_0024aEc(num2, num);
				}
			}
			else
			{
				_0024RLb._0024Kze(num);
				_0024aEc(num2, num);
			}
		}
		else if (_0024RLb._0024Jze())
		{
			_0024zec(_0024RLb._0024kze(), -1);
			_0024RLb._0024Lze();
		}
	}

	protected void _0024cEc(int _1, int _1)
	{
		_0024lPB("[SBSect] user:{0} join season:{1} force:{2}.", m_compBasicCtxBase._0024PeD(), _1, _1);
		_0024RLb._0024lze(_1, m_compBasicCtxBase._0024Jpd());
		_0024CEc(_1);
	}

	protected void _0024CEc(int _1)
	{
		int num = _0024RLb._0024Ize();
		_0024RLb._0024jze(_1);
		if (_0024RLb._0024gze())
		{
			_0024Xfe(num, _1);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectForceHighestScoreUpdate, _1);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	protected virtual void _0024Xfe(int _1, int _1)
	{
	}

	protected void _0024dEc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectRecycleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectRecycleInfo())
		{
			foreach (ItemInfo recycleItem in item.Value.RecycleItems)
			{
				BagItem bagItem = m_compBagBase._0024KcD<BagItem>(recycleItem.ItemType, recycleItem.ItemId);
				if (bagItem != null)
				{
					m_compBagBase._0024QcD(bagItem, GameFunctionType.GameFunctionType_SelfBuildSect);
				}
			}
		}
	}
}

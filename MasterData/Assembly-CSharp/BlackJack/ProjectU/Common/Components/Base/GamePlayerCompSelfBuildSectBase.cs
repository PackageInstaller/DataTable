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
	private uint _0024pob;

	private uint _0024Pob = _0024qob;

	private static uint _0024qob = 10000u;

	private static List<GameEventIdDefine> _0024Qob = new List<GameEventIdDefine>
	{
		GameEventIdDefine.CharacterAdd,
		GameEventIdDefine.ItemRemove,
		GameEventIdDefine.CharacterBattlePowerUp,
		GameEventIdDefine.CharacterLearnSkill,
		GameEventIdDefine.CompleteMission
	};

	private Dictionary<long, int> _0024rob = new Dictionary<long, int>();

	private Dictionary<long, int> _0024Rob = new Dictionary<long, int>();

	protected Dictionary<int, IStaticActor> m_sbsectActorCache = new Dictionary<int, IStaticActor>();

	private ISelfBuildSectDataContainerBase _0024sob;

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

	private Dictionary<int, SBSectBattleSceneGridManager> _0024Sob;

	private readonly ListPool<SBSectBattleGrid> _0024tob = new ListPool<SBSectBattleGrid>();

	private OrganSurgeryEffectManager _0024Tob;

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
		_0024sob = _0024fQB()._0024GQd();
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compGameFunBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024fQB()._0024ypD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compGuildBase = _0024fQB()._0024ypD<IGamePlayerCompGuildBase>("Guild");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compPipeBase._0024PsD(this);
		_0024lGc();
		_0024XGc();
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024aGc();
			_0024ahc();
			_0024Wgc();
			m_compMissionBase._0024BHe();
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		m_compBasicCtxBase.EventOnCurrencyChange += (CurrencyType currencyType, long num2) =>
		{
			if (currencyType == CurrencyType.CurrencyType_SBSectReputation)
			{
				int num = _0024yGc();
				if (num != m_cachedLevel)
				{
					List<SBSReputationUnlockInfo> sBSectReputationUnlockInfos = ConfigDataSBSectReputationInfo.GetSBSectReputationUnlockInfos(_0024sob._0024SFE(), m_cachedLevel, num);
					if (sBSectReputationUnlockInfos != null)
					{
						foreach (SBSReputationUnlockInfo item in sBSectReputationUnlockInfos)
						{
							if (item.UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City)
							{
								_0024Fgc(item.Param1);
							}
						}
					}
					List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(_0024sob._0024SFE());
					if (seasonAllHuanShouResourcePoint != null)
					{
						foreach (ConfigDataSBSectHuanShouResourcePointInfo item2 in seasonAllHuanShouResourcePoint)
						{
							if (!(_0024sob._0024hGE(item2.ID) != DateTime.MinValue) && num >= item2.UnlockSectLevel)
							{
								_0024sob._0024GGE(item2.ID, m_compBasicCtxBase._0024NTd());
							}
						}
					}
					m_cachedLevel = num;
					_0024xGc(num);
				}
			}
		};
		_0024Zgc();
		m_compMissionBase._0024BHe();
		return true;
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compBasicCtxBase == null)
		{
			return;
		}
		m_compBasicCtxBase.EventOnDailyRefresh -= () =>
		{
			_0024aGc();
			_0024ahc();
			_0024Wgc();
			m_compMissionBase._0024BHe();
		};
		m_compBasicCtxBase.EventOnCurrencyChange -= (CurrencyType currencyType, long num2) =>
		{
			if (currencyType == CurrencyType.CurrencyType_SBSectReputation)
			{
				int num = _0024yGc();
				if (num != m_cachedLevel)
				{
					List<SBSReputationUnlockInfo> sBSectReputationUnlockInfos = ConfigDataSBSectReputationInfo.GetSBSectReputationUnlockInfos(_0024sob._0024SFE(), m_cachedLevel, num);
					if (sBSectReputationUnlockInfos != null)
					{
						foreach (SBSReputationUnlockInfo item in sBSectReputationUnlockInfos)
						{
							if (item.UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City)
							{
								_0024Fgc(item.Param1);
							}
						}
					}
					List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(_0024sob._0024SFE());
					if (seasonAllHuanShouResourcePoint != null)
					{
						foreach (ConfigDataSBSectHuanShouResourcePointInfo item2 in seasonAllHuanShouResourcePoint)
						{
							if (!(_0024sob._0024hGE(item2.ID) != DateTime.MinValue) && num >= item2.UnlockSectLevel)
							{
								_0024sob._0024GGE(item2.ID, m_compBasicCtxBase._0024NTd());
							}
						}
					}
					m_cachedLevel = num;
					_0024xGc(num);
				}
			}
		};
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		_0024zgc();
		_0024CFc(_1);
		_0024dFc(_1);
	}

	private void _0024CFc(uint _1)
	{
		_0024pob += _1;
		if (_0024pob >= 10000)
		{
			_0024pob = 0u;
			_0024Ahc();
		}
	}

	private void _0024dFc(uint _1)
	{
		_0024Pob += _1;
		if (_0024Pob >= _0024qob)
		{
			_0024Pob = 0u;
			_0024GFc();
		}
	}

	public bool _0024Xde()
	{
		if (!_0024Zde(out var ))
		{
			return false;
		}
		if (!_0024sob._0024OFE())
		{
			 = 13506;
			return false;
		}
		return true;
	}

	public IStaticActor _0024yde(int _1)
	{
		if (!_0024sob._0024sfE())
		{
			return null;
		}
		IStaticActor value = null;
		if (m_sbsectActorCache.TryGetValue(_1, out value))
		{
			return value;
		}
		SBSectCharacterInfo sBSectCharacterInfo = _0024sob._0024KFE(_1);
		if (sBSectCharacterInfo == null)
		{
			sBSectCharacterInfo = SBSectCharacterInfo._0024jlb(_1);
		}
		value = _0024DFc(_1, sBSectCharacterInfo);
		if (value == null)
		{
			return null;
		}
		m_sbsectActorCache.set_Item(_1, value);
		return value;
	}

	protected IStaticActor _0024DFc(int _1, SBSectCharacterInfo _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor == null)
		{
			return null;
		}
		if (_1 == null)
		{
			_1 = SBSectCharacterInfo._0024jlb(_1);
		}
		IStaticActor staticActor2 = null;
		if (_0024sob._0024yfE())
		{
			if (_0024sob._0024ZfE(_1))
			{
				SBSectShiTuType sBSectShiTuType = _0024sob._0024aFE(_1);
				return SelfBuildActorHelper._0024mHc(staticActor, sBSectShiTuType, _0024sob._0024BFE(), _1, (long num) =>
				{
					SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(num);
					return (soulItemInfo == null) ? null : ((SoulItemInfo)soulItemInfo._0024dhd());
				}, (long num) =>
				{
					InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(num);
					return (instanceBagItem == null) ? null : ((InstanceBagItem)instanceBagItem._0024dhd());
				});
			}
			return SelfBuildActorHelper._0024MHc(staticActor, _1, (long num) =>
			{
				SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(num);
				return (soulItemInfo == null) ? null : ((SoulItemInfo)soulItemInfo._0024dhd());
			}, (long num) =>
			{
				InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(num);
				return (instanceBagItem == null) ? null : ((InstanceBagItem)instanceBagItem._0024dhd());
			});
		}
		return SelfBuildActorHelper._0024MHc(staticActor, _1, (long num) =>
		{
			SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(num);
			return (soulItemInfo == null) ? null : ((SoulItemInfo)soulItemInfo._0024dhd());
		}, (long num) =>
		{
			InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(num);
			return (instanceBagItem == null) ? null : ((InstanceBagItem)instanceBagItem._0024dhd());
		});
	}

	private SoulItemInfo _0024eFc(long _1)
	{
		SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			return null;
		}
		return (SoulItemInfo)soulItemInfo._0024dhd();
	}

	private InstanceBagItem _0024EFc(long _1)
	{
		InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(_1);
		if (instanceBagItem == null)
		{
			return null;
		}
		return (InstanceBagItem)instanceBagItem._0024dhd();
	}

	public IEnumerable<IStaticActor> _0024Yde()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024sob._0024sfE())
		{
			return list;
		}
		foreach (SBSectCharacterInfo item in _0024sob._0024jFE())
		{
			IStaticActor staticActor = _0024yde(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public bool _0024zde(out int _1)
	{
		if (!m_compGameFunBase._0024bUD(GameFunctionType.GameFunctionType_SelfBuildSect, out _1))
		{
			return false;
		}
		if (!_0024sob._0024sfE())
		{
			_1 = 13501;
			return false;
		}
		return true;
	}

	public bool _0024Zde(out int _1)
	{
		if (!_0024zde(out _1))
		{
			return false;
		}
		if (!_0024oDe())
		{
			_1 = 13504;
			return false;
		}
		return true;
	}

	public bool _0024aDe(out int _1)
	{
		if (!_0024zde(out _1))
		{
			return false;
		}
		if (!_0024ODe())
		{
			_1 = 13505;
			return false;
		}
		return true;
	}

	public bool _0024ADe(out int _1)
	{
		if (!_0024zde(out _1))
		{
			return false;
		}
		if (!_0024MDe())
		{
			_1 = 13531;
			return false;
		}
		if (SelfBuildSectSeasonHelper._0024nlb(_0024sob._0024QFE()))
		{
			_1 = 13531;
			return false;
		}
		return true;
	}

	public bool _0024bDe(out int _1)
	{
		_1 = 0;
		if (!m_compGameFunBase._0024bUD(GameFunctionType.GameFunctionType_SelfBuildSect, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024fFc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectHomeStyleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectHomeStyleInfo())
		{
			ConfigDataSelfBuildSectHomeStyleInfo value = item.Value;
			if (value.Locked <= 0)
			{
				_0024sob._0024DFE(value.ID);
			}
		}
		if (_0024sob._0024cFE() == 0)
		{
			_0024sob._0024EFE(ConfigDataSelfBuildSectHomeStyleInfo.DefaultHomeStyleId);
		}
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectPlaqueStyleInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectPlaqueStyleInfo())
		{
			ConfigDataSelfBuildSectPlaqueStyleInfo value2 = item2.Value;
			if (value2.Locked <= 0)
			{
				_0024sob._0024gFE(value2.ID);
				if (_0024sob._0024fFE() == 0)
				{
					_0024sob._0024hFE(value2.ID);
				}
			}
		}
		m_compMissionBase._0024BHe();
	}

	protected void _0024FFc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectHomeStyleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectHomeStyleInfo())
		{
			ConfigDataSelfBuildSectHomeStyleInfo value = item.Value;
			if (value.Locked <= 0 && !_0024sob._0024dFE(value.ID))
			{
				_0024sob._0024DFE(value.ID);
			}
		}
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectPlaqueStyleInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectPlaqueStyleInfo())
		{
			ConfigDataSelfBuildSectPlaqueStyleInfo value2 = item2.Value;
			if (value2.Locked <= 0 && !_0024sob._0024FFE(value2.ID))
			{
				_0024sob._0024gFE(value2.ID);
			}
		}
		m_compMissionBase._0024BHe();
	}

	public bool _0024BDe(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024zde(out _1))
		{
			return false;
		}
		ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(_1);
		if (configDataSelfBuildSectHomeStyleInfo == null)
		{
			_1 = 13512;
			return false;
		}
		if (_0024sob._0024cFE() == _1)
		{
			_1 = 13514;
			return false;
		}
		if (!_0024sob._0024dFE(_1))
		{
			_1 = 13513;
			return false;
		}
		if (configDataSelfBuildSectHomeStyleInfo.IsTimeLimited() && !configDataSelfBuildSectHomeStyleInfo.IsTimeValid(m_compBasicCtxBase._0024NTd()))
		{
			_1 = 13538;
			return false;
		}
		return true;
	}

	protected void _0024gFc(int _1)
	{
		_0024sob._0024EFE(_1);
		_0024Ugc();
	}

	protected void _0024GFc()
	{
		int num = _0024sob._0024cFE();
		if (num > 0)
		{
			ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(num);
			if (configDataSelfBuildSectHomeStyleInfo != null && configDataSelfBuildSectHomeStyleInfo.IsTimeLimited() && !configDataSelfBuildSectHomeStyleInfo.IsTimeValid(m_compBasicCtxBase._0024NTd()))
			{
				_0024gFc(ConfigDataSelfBuildSectHomeStyleInfo.DefaultHomeStyleId);
			}
		}
	}

	public bool _0024cDe(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024zde(out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(_1) == null)
		{
			_1 = 13515;
			return false;
		}
		if (_0024sob._0024fFE() == _1)
		{
			_1 = 13517;
			return false;
		}
		if (!_0024sob._0024FFE(_1))
		{
			_1 = 13516;
			return false;
		}
		return true;
	}

	protected void _0024hFc(int _1)
	{
		_0024sob._0024hFE(_1);
		_0024Ugc();
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.SBSectPlaqueStyleChange));
	}

	public bool _0024CDe(out int _1)
	{
		_1 = 0;
		if (!_0024zde(out _1))
		{
			return false;
		}
		if (!m_compGameFunBase._0024bUD(GameFunctionType.GameFunctionType_SelfBuildShiTu, out _1))
		{
			return false;
		}
		if (_0024SDe())
		{
			_1 = 13537;
			return false;
		}
		return true;
	}

	public bool _0024dDe(Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024CDe(out _1))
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
				if (!_0024sob._0024JFE(value))
				{
					_1 = -33;
					return false;
				}
				if (_0024sob._0024ZfE(value))
				{
					_1 = -33;
					return false;
				}
				num++;
			}
		}
		if (_1.Count != num2)
		{
			if (_0024sob._0024yfE())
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
			if (_0024sob._0024yfE())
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
			if (!_0024sob._0024zfE(item2.Value))
			{
				IStaticActor staticActor = _0024yde(item2.Value);
				if (staticActor == null)
				{
					_1 = -33;
					return false;
				}
				if (!_0024LDe(staticActor, out var _))
				{
					_1 = 13508;
					return false;
				}
			}
		}
		return true;
	}

	protected IStaticActor _0024HFc()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectShiFuInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectShiFuInfo())
		{
			if (item.Value.ShiFuType == SBSectShiTuType.SBSectShiTuType_Chief)
			{
				num = _0024sob._0024xfE(item.Key);
				break;
			}
		}
		if (num == 0)
		{
			return null;
		}
		return _0024yde(num);
	}

	protected bool _0024iFc(Dictionary<int, int> _1)
	{
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (KeyValuePair<int, int> item in _1)
		{
			IStaticActor staticActor = _0024yde(item.Value);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = _0024lDe();
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo2 = _0024mDe(list);
		if (sBSectCustomizedActorInfo2 == null)
		{
			return false;
		}
		_0024sob._0024AFE(sBSectCustomizedActorInfo2, _1);
		if (sBSectCustomizedActorInfo == null || !sBSectCustomizedActorInfo.Equals(sBSectCustomizedActorInfo2))
		{
			Dictionary<int, int> _2 = new Dictionary<int, int>();
			_0024sob._0024wfE(ref _2);
			foreach (KeyValuePair<int, int> item2 in _2)
			{
				_0024jFc(item2.Value);
				_0024ugc(item2.Value);
			}
		}
		foreach (KeyValuePair<int, int> item3 in _1)
		{
			int value = item3.Value;
			if (_0024sob._0024XfE(value) == SBSectShiTuType.SBSectShiTuType_Chief)
			{
				_0024vgc(value, _1: false);
				break;
			}
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectSetShiFu);
		m_compPipeBase._0024QsD(gameEventDefault);
		return true;
	}

	public bool _0024DDe(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024CDe(out _1))
		{
			return false;
		}
		if (!_0024sob._0024yfE())
		{
			_1 = 13502;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectTuDiInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (!_0024JDe(_1))
		{
			_1 = 13510;
			return false;
		}
		if (_1 <= 0)
		{
			if (_0024sob._0024TfE(_1) == 0)
			{
				_1 = 13511;
				return false;
			}
		}
		else
		{
			if (_0024sob._0024TfE(_1) == _1)
			{
				_1 = -33;
				return false;
			}
			if (!_0024sob._0024JFE(_1) || _0024sob._0024zfE(_1))
			{
				_1 = 13509;
				return false;
			}
		}
		return true;
	}

	protected void _0024IFc(int _1, int _1)
	{
		int num = _0024sob._0024TfE(_1);
		if (num > 0)
		{
			_0024sob._0024vfE(num);
		}
		if (_1 > 0)
		{
			if (_0024sob._0024ZfE(_1))
			{
				int num2 = _0024sob._0024ufE(_1);
				_0024sob._0024vfE(_1);
				if (num > 0)
				{
					_0024sob._0024VfE(num2, num);
				}
			}
			_0024sob._0024VfE(_1, _1);
		}
		if (num > 0)
		{
			_0024jFc(num);
			_0024ugc(num);
		}
		if (_1 > 0)
		{
			_0024jFc(_1);
			_0024ugc(_1);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectSetTuDi);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	public bool _0024eDe(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024zde(out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024Mmd(_1, _1, out _1);
	}

	public bool _0024EDe(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024zde(out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024omd(_1, _1, out _1);
	}

	public bool _0024fDe(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024zde(out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(_1);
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
		if (!staticActor._0024CLd(instanceBagItem, out _1))
		{
			return false;
		}
		if (!m_compBagBase._0024xhD(_1))
		{
			_1 = 3502;
			return false;
		}
		return true;
	}

	public bool _0024FDe(int _1, CharacterEquipType _1, out int _1)
	{
		_1 = 0;
		if (!_0024zde(out _1))
		{
			return false;
		}
		if (_0024yde(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		return _0024LFc(_1, _1, out _1);
	}

	public bool _0024gDe(int _1, long _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024zde(out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			_1 = 3003;
			return false;
		}
		if (!staticActor._0024eMd(soulItemInfo, _1, out _1))
		{
			return false;
		}
		if (!staticActor._0024DMd(soulItemInfo, _1, out _1))
		{
			return false;
		}
		long num = staticActor._0024GMd(_1);
		if (_1 == num)
		{
			_1 = 3715;
			return false;
		}
		return true;
	}

	public bool _0024GDe(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024zde(out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024fMd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public int _0024hDe()
	{
		return _0024sob._0024cFE();
	}

	public IEnumerable<int> _0024HDe()
	{
		return _0024sob._0024CFE();
	}

	public int _0024iDe()
	{
		return _0024sob._0024fFE();
	}

	public IEnumerable<int> _0024IDe()
	{
		return _0024sob._0024HFE();
	}

	public bool _0024jDe(ref Dictionary<int, int> _1)
	{
		_0024sob._0024wfE(ref _1);
		return true;
	}

	public bool _0024JDe(int _1)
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
		return _0024vDe() >= configDataSelfBuildSectTuDiInfo.ReputationLevel;
	}

	public bool _0024kDe(ref Dictionary<int, int> _1)
	{
		_0024sob._0024WfE(ref _1);
		return true;
	}

	public bool _0024KDe()
	{
		return _0024sob._0024yfE();
	}

	public SBSectCustomizedActorInfo _0024lDe()
	{
		return _0024sob._0024BFE();
	}

	public bool _0024LDe(IStaticActor _1, out int _1)
	{
		_1 = 0;
		if (!_0024zde(out _1))
		{
			return false;
		}
		if (_1 == null)
		{
			_1 = 1026;
			return false;
		}
		int num = _1._0024MIC();
		if (_0024sob._0024ZfE(num))
		{
			_1 = 13508;
			return false;
		}
		return SelfBuildActorHelper._0024HHc(_1, out _1);
	}

	public SBSectCustomizedActorInfo _0024mDe(List<IStaticActor> _1)
	{
		return SelfBuildActorHelper._0024iHc(_1);
	}

	protected void _0024jFc(int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		SBSectCharacterInfo sBSectCharacterInfo = _0024sob._0024KFE(_1);
		if (sBSectCharacterInfo == null)
		{
			return;
		}
		m_sbsectActorCache.Remove(_1);
		IStaticActor staticActor = _0024DFc(_1, null);
		SBSectCharacterInfo sBSectCharacterInfo2 = SBSectCharacterInfo._0024jlb(_1);
		bool flag = false;
		if (sBSectCharacterInfo.SelectedActiveSkillIds.Count > 0)
		{
			foreach (int selectedActiveSkillId in sBSectCharacterInfo.SelectedActiveSkillIds)
			{
				if (staticActor._0024Mmd(_1: true, selectedActiveSkillId, out var _))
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
				if (staticActor._0024Mmd(_1: false, selectedPassiveSkillId, out var _))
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
				InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(value);
				int _4;
				if (instanceBagItem == null)
				{
					list.Add(value);
					flag = true;
				}
				else if (staticActor._0024CLd(instanceBagItem, out _4))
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
				SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(num);
				int _5;
				if (soulItemInfo == null)
				{
					list2.Add(num);
					flag = true;
				}
				else if (!staticActor._0024eMd(soulItemInfo, i, out _5))
				{
					list2.Add(num);
					flag = true;
				}
				else if (!staticActor._0024DMd(soulItemInfo, i, out _5))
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
				_0024Rob.set_Item(item, 0);
				_0024gQB("[SBSect] FixCharacterCustomizedActorInfo charId:{0} scrollid:{1} removed from character", _1, item);
			}
		}
		if (list2.Count > 0)
		{
			foreach (long item2 in list2)
			{
				_0024rob.set_Item(item2, 0);
				_0024gQB("[SBSect] FixCharacterCustomizedActorInfo charId:{0} soulid:{1} removed from character", _1, item2);
			}
		}
		_0024sob._0024lFE(sBSectCharacterInfo2);
	}

	protected bool _0024JFc(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024nmd(_1, _1, out _1))
		{
			return false;
		}
		_0024ZFc(staticActor);
		return true;
	}

	protected bool _0024kFc(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024Omd(_1, _1, out _1))
		{
			return false;
		}
		_0024ZFc(staticActor);
		return true;
	}

	protected bool _0024KFc(int _1, long _1, out int _1)
	{
		_1 = 0;
		InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(_1);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		int num = _0024yFc(_1);
		if (num > 0)
		{
			if (!_0024LFc(num, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024mFc(num, configDataEnchantmentScrollInfo.Equip);
		}
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor._0024ELd(configDataEnchantmentScrollInfo.Equip) != null)
		{
			if (!_0024LFc(_1, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024mFc(_1, configDataEnchantmentScrollInfo.Equip);
		}
		staticActor._0024dLd(instanceBagItem);
		_0024zFc(_1, _1);
		if (num > 0)
		{
			_0024agc(num);
		}
		_0024ZFc(staticActor);
		return true;
	}

	protected void _0024lFc(int _1, CharacterEquipType _1)
	{
		_0024mFc(_1, _1);
		_0024agc(_1);
	}

	private bool _0024LFc(int _1, CharacterEquipType _1, out int _1)
	{
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024iLd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	private void _0024mFc(int _1, CharacterEquipType _1)
	{
		IStaticActor staticActor = _0024yde(_1);
		long scrollInstanceId = staticActor._0024DLd(_1).ScrollInstanceId;
		staticActor._0024ILd(_1);
		_0024YFc(scrollInstanceId);
	}

	protected bool _0024MFc(int _1, long _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024yde(_1);
		int num = _0024WFc(_1);
		if (num > 0 && !_0024NFc(num, _1, out _1))
		{
			return false;
		}
		long num2 = staticActor._0024GMd(_1);
		if (num2 != 0L && num2 != long.MinValue && num2 != long.MaxValue && !_0024oFc(_1, num2, out _1))
		{
			return false;
		}
		if (num > 0 && !_0024oFc(num, _1, out _1))
		{
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(_1);
		if (!staticActor._0024EMd(soulItemInfo, _1, out _1))
		{
			return false;
		}
		_0024xFc(_1, _1);
		if (num > 0)
		{
			_0024agc(num);
		}
		_0024ZFc(staticActor);
		return true;
	}

	protected bool _0024nFc(int _1, long _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024yde(_1);
		if (!staticActor._0024FMd(_1, out _1))
		{
			return false;
		}
		_0024XFc(_1);
		_0024ZFc(staticActor);
		return true;
	}

	private bool _0024NFc(int _1, long _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024fMd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024oFc(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024NFc(_1, _1, out _1))
		{
			return false;
		}
		if (!_0024yde(_1)._0024FMd(_1, out _1))
		{
			return false;
		}
		_0024XFc(_1);
		return true;
	}

	public bool _0024rDe(out int _1, out bool _1)
	{
		_1 = 0;
		_1 = false;
		if (!_0024Zde(out _1))
		{
			return false;
		}
		if (!_0024NDe())
		{
			_1 = 13525;
			return false;
		}
		if (!_0024sob._0024OFE())
		{
			_1 = 13506;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		if (!_0024sob._0024oFE())
		{
			_1 = 13518;
			return false;
		}
		if (_0024Kgc())
		{
			_1 = 13529;
			return false;
		}
		if (m_compBasicCtxBase._0024NTd() <= _0024sob._0024XFE())
		{
			_1 = 13527;
			return false;
		}
		if (_0024SDe())
		{
			_1 = 13532;
			return false;
		}
		if (_0024sob._0024vFE() <= 0)
		{
			_1 = 13526;
			return false;
		}
		SBSectSeasonInfo sBSectSeasonInfo = _0024sob._0024UFE();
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

	public bool _0024RDe(ulong _1, out int _1)
	{
		_1 = 0;
		if (!_0024Zde(out _1))
		{
			return false;
		}
		if (!_0024NDe())
		{
			_1 = 13525;
			return false;
		}
		if (!_0024sob._0024OFE())
		{
			_1 = 13506;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		if (!_0024Kgc())
		{
			_1 = 13528;
			return false;
		}
		if (_0024sob._0024OgE().InstanceId != _1)
		{
			_1 = 13534;
			return false;
		}
		return true;
	}

	protected void _0024OFc(ulong _1, bool _1)
	{
		if (_1)
		{
			try
			{
				_0024sob._0024VFE(-1);
				_0024sob._0024zFE();
				SBSectChallengeInfo sBSectChallengeInfo = _0024sob._0024OgE();
				if (sBSectChallengeInfo.DefenderInfo.PlayerInfo.IsRobot)
				{
					_0024sob._0024ZFE();
				}
				else
				{
					_0024sob._0024agE(sBSectChallengeInfo.DefenderInfo.PlayerInfo.UserId);
				}
				_0024sob._0024YFE(0, DateTime.MinValue);
				DateTime dateTime = TimeCaculate.CopyDateTimeToSecond(m_compBasicCtxBase._0024NTd());
				_0024zle(dateTime);
				return;
			}
			catch (Exception ex)
			{
				_0024HQB("[SBSect] ConfirmBattleMatchBase exception:{0}", ex);
				return;
			}
		}
		string text = _0024Ogc();
		_0024Ple();
		int num = _0024QDe();
		m_operateLog.OutputSBSectBattleMatchRefusal(num, text);
	}

	protected void _0024pFc()
	{
		string text = _0024Ogc();
		_0024Ple();
		int num = _0024QDe();
		m_operateLog.OutputSBSectBattleMatchTimeout(num, text);
	}

	protected int _0024PFc()
	{
		int  = _0024sob._0024yFE();
		return _0024qFc(ref );
	}

	protected virtual void _0024Ple()
	{
		int  = _0024sob._0024yFE();
		int num = _0024qFc(ref );
		DateTime dateTime = m_compBasicCtxBase._0024NTd().AddSeconds(num);
		_0024sob._0024YFE(, dateTime);
		_0024sob._0024PgE();
		_0024gQB("[SBSect] battle confirm refused, giveupnum:{0} coolDownEnd:{1}", , dateTime);
	}

	private int _0024qFc(ref int _1)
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
				_0024HQB("[SBSect] SBSectMatchRulesHelper - GetMatchCancelPunish, not config any SBSectMatchPunishInfo");
				return 0;
			}
		}
		_1 = configDataSBSectMatchPunishInfo.ID;
		return configDataSBSectMatchPunishInfo.MatchCoolDown;
	}

	public bool _0024sDe(ulong _1, out int _1, out SBSectChallengeReportInfo _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024rDe(out _1, out var _))
		{
			return false;
		}
		_1 = _0024wgc(_1);
		if (_1 == null)
		{
			_1 = 13670;
			return false;
		}
		if (!_1._0024vlb(m_compBasicCtxBase._0024ojD()))
		{
			_1 = 13671;
			return false;
		}
		return true;
	}

	public virtual bool _0024SDe()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024sob._0024OgE();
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

	public DateTime _0024tDe()
	{
		return _0024sob._0024XFE();
	}

	public int _0024TDe()
	{
		return _0024sob._0024vFE();
	}

	public IEnumerable<IStaticActor> _0024qle()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024sob._0024sfE())
		{
			return list;
		}
		m_sbsectActorCache.Clear();
		foreach (SBSectCharacterInfo item in _0024sob._0024jFE())
		{
			IStaticActor staticActor = _0024yde(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public void _0024Qle(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(_1) != null && !_0024sob._0024dFE(_1))
		{
			_0024sob._0024DFE(_1);
		}
	}

	public void _0024rle(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(_1) != null && !_0024sob._0024FFE(_1))
		{
			_0024sob._0024gFE(_1);
		}
	}

	public bool _0024Rle(out int _1)
	{
		if (!m_compGameFunBase._0024bUD(GameFunctionType.GameFunctionType_SelfBuildSect, out _1))
		{
			return false;
		}
		if (!SelfBuildSectSeasonHelper._0024olb(m_compBasicCtxBase._0024NTd()))
		{
			_1 = 13504;
			return false;
		}
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Qob;
	}

	public virtual void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024TFc(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.ItemRemove:
			if (_1 is ObjectGameEvent objectGameEvent)
			{
				int num = objectGameEvent._0024Bhb<int>(0);
				int num2 = objectGameEvent._0024Bhb<int>(1);
				long num3 = objectGameEvent._0024Bhb<long>(2);
				if (num > 0 && num2 == 1 && num3 > 0)
				{
					_0024uFc(num3, num2, num);
				}
			}
			break;
		case GameEventIdDefine.CharacterBattlePowerUp:
			if (_1 is GameEventDefault gameEventDefault3)
			{
				_0024rFc(gameEventDefault3.m_p1);
				_0024sFc(gameEventDefault3.m_p1);
				_0024SFc(gameEventDefault3.m_p1, _1: true);
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024QFc(gameEventDefault2.m_p1, gameEventDefault2.m_p2, gameEventDefault2.m_p3 == 1);
			}
			break;
		case GameEventIdDefine.CompleteMission:
			if (_1 is GameEventDefault)
			{
				_0024LGc();
			}
			break;
		}
	}

	protected void _0024QFc(int _1, int _1, bool _1)
	{
		if (_0024zde(out var _) && _0024RFc(_1, _1))
		{
			_0024rFc(_1);
		}
	}

	protected void _0024rFc(int _1)
	{
		if (!_0024zde(out var _) || !_0024sob._0024yfE() || !_0024sob._0024zfE(_1))
		{
			return;
		}
		m_sbsectActorCache.Clear();
		List<IStaticActor> list = new List<IStaticActor>();
		Dictionary<int, int> _3 = new Dictionary<int, int>();
		_0024sob._0024WfE(ref _3);
		foreach (KeyValuePair<int, int> item in _3)
		{
			int value = item.Value;
			IStaticActor staticActor = _0024yde(value);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = _0024mDe(list);
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo2 = _0024sob._0024BFE();
		if (sBSectCustomizedActorInfo == null || (sBSectCustomizedActorInfo2 != null && sBSectCustomizedActorInfo2.Equals(sBSectCustomizedActorInfo)))
		{
			m_sbsectActorCache.Clear();
			return;
		}
		_0024sob._0024bFE(sBSectCustomizedActorInfo);
		Dictionary<int, int> _4 = new Dictionary<int, int>();
		_0024sob._0024wfE(ref _4);
		foreach (KeyValuePair<int, int> item2 in _4)
		{
			_0024jFc(item2.Value);
			_0024ugc(item2.Value);
		}
		m_sbsectActorCache.Clear();
	}

	protected bool _0024RFc(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(_1, _1) == null && !ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			return false;
		}
		m_sbsectActorCache.Remove(_1);
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor == null)
		{
			return false;
		}
		bool flag = false;
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1);
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			bool _2 = false;
			if (staticActor._0024imd(innerForceArcaneSkillPreSkill, out _2))
			{
				int _3 = 0;
				if (staticActor._0024omd(_2, innerForceArcaneSkillPreSkill, out _3) && staticActor._0024Omd(_2, innerForceArcaneSkillPreSkill, out _3))
				{
					flag = true;
				}
			}
			bool _4 = false;
			if (staticActor._0024imd(_1, out _4))
			{
				int _5 = 0;
				if (staticActor._0024Mmd(_4, _1, out _5) && staticActor._0024nmd(_4, _1, out _5))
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
			_0024ZFc(staticActor);
		}
		m_sbsectActorCache.Remove(_1);
		return true;
	}

	protected void _0024sFc(int _1)
	{
		if (_0024sob._0024IgE(_1) != -1)
		{
			m_sbsectActorCache.Remove(_1);
			_0024ugc(_1);
			m_sbsectActorCache.Remove(_1);
		}
	}

	protected void _0024SFc(int _1, bool _1)
	{
		if (_0024sob._0024kgE() != null)
		{
			m_sbsectActorCache.Remove(_1);
			_0024vgc(_1, _1);
			m_sbsectActorCache.Remove(_1);
		}
	}

	protected void _0024tFc()
	{
		_0024aGc();
		_0024ahc();
		_0024Wgc();
		m_compMissionBase._0024BHe();
	}

	protected void _0024TFc(int _1)
	{
		if (!_0024zde(out var _))
		{
			return;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor != null && !_0024sob._0024JFE(_1))
		{
			CharInstanceInfo charInstanceInfo = staticActor._0024MLD();
			SBSectCharacterInfo sBSectCharacterInfo = _0024UFc(charInstanceInfo);
			if (sBSectCharacterInfo != null)
			{
				_0024sob._0024kFE(sBSectCharacterInfo);
				_0024wFc(sBSectCharacterInfo);
			}
			m_sbsectActorCache.Remove(_1);
		}
	}

	protected void _0024uFc(long _1, int _1, int _1)
	{
		if (!_0024sob._0024sfE())
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || (configDataItemInfo.ItemType != ItemType.ItemType_Soul && configDataItemInfo.ItemType != ItemType.ItemType_EnchantmentScroll))
		{
			return;
		}
		_0024gQB("[SelfBuildSect] OnSoulOrScrollRemovedNotify recv a removed notification. type:{0} instanceId:{1}", configDataItemInfo.ItemType, _1);
		if (configDataItemInfo.ItemType == ItemType.ItemType_Soul)
		{
			int num = _0024WFc(_1);
			if (num > 0)
			{
				_0024gQB("[SelfBuildSect] OnSoulOrScrollRemovedNotify SoulInstanceId:{0} is removed from charId:{1}", _1, num);
				_0024sob._0024LFE(num, _1);
				_0024XFc(_1);
				m_sbsectActorCache.Remove(num);
			}
		}
		else
		{
			int num2 = _0024yFc(_1);
			if (num2 > 0)
			{
				_0024gQB("[SelfBuildSect] OnSoulOrScrollRemovedNotify ScrollInstanceId:{0} is removed from charId:{1}", _1, num2);
				_0024sob._0024mFE(num2, _1);
				_0024XFc(_1);
				m_sbsectActorCache.Remove(num2);
			}
		}
	}

	protected SBSectCharacterInfo _0024UFc(CharInstanceInfo _1)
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

	protected SBSectCharacterInfo _0024vFc(IStaticActor _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = _1._0024MLD();
		return _0024UFc(charInstanceInfo);
	}

	protected void _0024VFc()
	{
		_0024rob.Clear();
		_0024Rob.Clear();
		foreach (SBSectCharacterInfo item in _0024sob._0024jFE())
		{
			_0024wFc(item);
		}
	}

	private void _0024wFc(SBSectCharacterInfo _1)
	{
		for (int i = 0; i < _1.SoulStoneInstanceIds.Length; i++)
		{
			long num = _1.SoulStoneInstanceIds[i];
			if (num > 0)
			{
				if (m_compBagBase._0024JhD<SoulItemInfo>(num) == null)
				{
					_0024sob._0024MFE(_1.CharId, 0L, i);
				}
				else if (_0024rob.ContainsKey(num))
				{
					_0024sob._0024MFE(_1.CharId, 0L, i);
				}
				else
				{
					_0024rob.set_Item(num, _1.CharId);
				}
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> item in _1._0024klb())
		{
			long value = item.Value;
			if (value > 0)
			{
				if (m_compBagBase._0024JhD<InstanceBagItem>(value) == null)
				{
					_0024sob._0024nFE(_1.CharId, item.Key, 0L);
				}
				else if (_0024Rob.ContainsKey(value))
				{
					_0024sob._0024nFE(_1.CharId, item.Key, 0L);
				}
				else
				{
					_0024Rob.set_Item(value, _1.CharId);
				}
			}
		}
	}

	protected int _0024WFc(long _1)
	{
		int value = 0;
		if (!_0024rob.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024xFc(long _1, int _1)
	{
		_0024rob.set_Item(_1, _1);
	}

	protected void _0024XFc(long _1)
	{
		if (_0024rob.TryGetValue(_1, out var _))
		{
			_0024rob.Remove(_1);
		}
	}

	protected int _0024yFc(long _1)
	{
		int value = 0;
		if (!_0024Rob.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024YFc(long _1)
	{
		if (_0024Rob.TryGetValue(_1, out var _))
		{
			_0024Rob.Remove(_1);
		}
	}

	protected void _0024zFc(long _1, int _1)
	{
		_0024Rob.set_Item(_1, _1);
	}

	protected void _0024ZFc(IStaticActor _1)
	{
		if (_1 != null)
		{
			SBSectCharacterInfo sBSectCharacterInfo = _0024vFc(_1);
			if (sBSectCharacterInfo != null)
			{
				_0024sob._0024lFE(sBSectCharacterInfo);
				_0024ugc(sBSectCharacterInfo.CharId);
				_0024vgc(sBSectCharacterInfo.CharId, _1: true);
			}
		}
	}

	protected void _0024agc(int _1)
	{
		IStaticActor staticActor = _0024yde(_1);
		if (staticActor != null)
		{
			_0024ZFc(staticActor);
		}
	}

	private IEnumerable<BattleType> _0024sle()
	{
		yield return BattleType.BattleType_SelfBuildSect;
		yield return BattleType.BattleType_SelfBuildSect_DefenceTest;
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sle
		return this._0024sle();
	}

	private bool _0024Sle(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Sle
		return this._0024Sle(_1, out _1);
	}

	private IEnumerable<int> _0024tle(BattleType _1)
	{
		if (_1 == BattleType.BattleType_SelfBuildSect)
		{
			SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
			if (sBSectChallengeInfo != null)
			{
				return sBSectChallengeInfo.DeadCharIds;
			}
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tle
		return this._0024tle(_1);
	}

	private BattleBase _0024Tle(BattleType _1, IPropertiesCalculaterPool _1)
	{
		int num = m_compBattleBase._0024IJd(1);
		List<SBSectDefenceOrganInfo> list = null;
		SBSectCityDefenceInfo sBSectCityDefenceInfo = null;
		switch (_1)
		{
		case BattleType.BattleType_SelfBuildSect:
			sBSectCityDefenceInfo = _0024pgc(num);
			break;
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			sBSectCityDefenceInfo = _0024sob._0024lgE(num);
			break;
		}
		if (sBSectCityDefenceInfo != null)
		{
			list = new List<SBSectDefenceOrganInfo>();
			foreach (SBSectDefenceOrganInfo organInfo in sBSectCityDefenceInfo.OrganInfos)
			{
				list.Add(organInfo._0024Plb());
			}
		}
		return new Battle4SeflBuildSect(list, _1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Tle
		return this._0024Tle(_1, _1);
	}

	private void _0024ule(BattleType _1)
	{
		_0024ngc();
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ule
		this._0024ule(_1);
	}

	private void _0024Ule(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ule
		this._0024Ule(_1, out _1);
	}

	private BattleCamp _0024vle(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vle
		return this._0024vle(_1);
	}

	private bool _0024Vle(BattleType _1)
	{
		return true;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Vle
		return this._0024Vle(_1);
	}

	private bool _0024wle(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		int num = m_compBattleBase._0024IJd(2);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num);
		if (configDataBattleSceneInfo == null)
		{
			_1 = -101;
			return false;
		}
		int num2 = m_compBattleBase._0024Gkd(num);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024EMD(configDataBattleSceneInfo.AttackStaticActorPoolId, num2);
		if (staticActorPool == null)
		{
			_1 = 13663;
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo.Item item in _1)
		{
			IStaticActor staticActor = staticActorPool._0024rPd(item.m_charIntanceInfo.m_charId);
			if (staticActor == null)
			{
				_1 = 13664;
				return false;
			}
			CharInstanceInfo charInstanceInfo = staticActor._0024MLD();
			if (!charInstanceInfo.Equals(item.m_charIntanceInfo))
			{
				_0024hQB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtxBase._0024ojD(), charInstanceInfo.m_charId);
				_1 = 1048;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wle
		return this._0024wle(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Wle(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Wle
		this._0024Wle(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024xle(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xle
		this._0024xle(_1, ref _1, ref _1, _1);
	}

	private void _0024Xle(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		int num = m_compBattleBase._0024IJd(1);
		SBSectCityDefenceInfo sBSectCityDefenceInfo = null;
		switch (_1)
		{
		case BattleType.BattleType_SelfBuildSect:
			sBSectCityDefenceInfo = _0024pgc(num);
			break;
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			sBSectCityDefenceInfo = _0024sob._0024lgE(num);
			break;
		}
		_0024RGc(sBSectCityDefenceInfo, ref _1);
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Xle
		this._0024Xle(_1, _1, ref _1, ref _1);
	}

	private void _0024yle(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024IJd(1);
		SBSectCityDefenceInfo sBSectCityDefenceInfo = null;
		switch (_1)
		{
		case BattleType.BattleType_SelfBuildSect:
			sBSectCityDefenceInfo = _0024pgc(num);
			break;
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			sBSectCityDefenceInfo = _0024sob._0024lgE(num);
			break;
		}
		_0024Qgc(sBSectCityDefenceInfo, ref _1);
		_0024rgc(sBSectCityDefenceInfo, ref _1, ref _1);
		if (num == 1)
		{
			IEnumerable<SBSectCityDefenceInfo> enumerable = null;
			switch (_1)
			{
			case BattleType.BattleType_SelfBuildSect:
				enumerable = _0024Pgc(num);
				break;
			case BattleType.BattleType_SelfBuildSect_DefenceTest:
				enumerable = _0024qgc(num);
				break;
			}
			_0024Rgc(enumerable, ref _1, ref _1);
		}
		_0024rGc(sBSectCityDefenceInfo, ref _1, ref _1);
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yle
		this._0024yle(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024Yle(BattleType _1)
	{
		int num = m_compBattleBase._0024IJd(1);
		if (num == 1)
		{
			IEnumerable<SBSectCityDefenceInfo> enumerable = null;
			switch (_1)
			{
			case BattleType.BattleType_SelfBuildSect:
				enumerable = _0024Pgc(num);
				break;
			case BattleType.BattleType_SelfBuildSect_DefenceTest:
				enumerable = _0024qgc(num);
				break;
			}
			return _0024sgc(enumerable);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Yle
		return this._0024Yle(_1);
	}

	public int _0024XDe(int _1)
	{
		return _0024sob._0024hgE(_1);
	}

	public bool _0024yDe(out int _1)
	{
		if (!_0024aDe(out _1))
		{
			return false;
		}
		int num = _0024sob._0024qFE();
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(num) == null)
		{
			_1 = 13503;
			return false;
		}
		if (!_0024nDe())
		{
			_1 = 13601;
			return false;
		}
		if (_0024sob._0024HgE())
		{
			_1 = 13602;
			return false;
		}
		return true;
	}

	public int _0024YDe(int _1)
	{
		return _0024sob._0024IgE(_1);
	}

	public bool _0024zDe(SBSectCityDefenceSimpleInfo _1, out int _1)
	{
		if (!_0024zde(out _1))
		{
			return false;
		}
		if (!_0024oDe())
		{
			_1 = 13504;
			return false;
		}
		if (!_0024sob._0024oFE())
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
		int num = _0024XDe(id);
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
		if (!_0024hgc(_1.CharSimpleInfos, hashSet, cityLevelInfo, configDataSelfBuildSectCityInfo, out _1))
		{
			return false;
		}
		if (!_0024Hgc(_1.OrganSimpleInfos, hashSet, cityLevelInfo, configDataSelfBuildSectCityInfo, out _1))
		{
			return false;
		}
		return true;
	}

	public SBSectChallengeInfo _0024ZDe()
	{
		return _0024sob._0024OgE();
	}

	public bool _0024aee(int _1, out int _1)
	{
		if (!_0024Zde(out _1))
		{
			return false;
		}
		SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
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
		if (sBSectChallengeInfo.Status != SBSectChallengeStatus.Challenging || sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024NTd())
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
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024Aee(out int _1)
	{
		if (!_0024Zde(out _1))
		{
			return false;
		}
		SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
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
		if (sBSectChallengeInfo.Status != SBSectChallengeStatus.Challenging || sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024NTd())
		{
			_1 = 13616;
			return false;
		}
		return true;
	}

	public void _0024Mde(SBSectChallengeReportInfo _1)
	{
		m_reports.set_Item(_1.Id, _1);
		_0024sob._0024vgE(_1.Id, _1.EndTime);
		if (!_1.IsWin)
		{
			return;
		}
		if (_1.AttackPlayer.UserId == m_compBasicCtxBase._0024ojD())
		{
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectChallengeSuccess);
			m_compPipeBase._0024QsD(gameEventDefault);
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
				m_compPipeBase._0024QsD(gameEventDefault2);
			}
			if (!flag & flag2)
			{
				GameEventDefault gameEventDefault3 = new GameEventDefault(GameEventIdDefine.SBSectOnlyWinLittleCityAnd3Star);
				m_compPipeBase._0024QsD(gameEventDefault3);
			}
		}
		else if (_1.DefencePlayer.UserId == m_compBasicCtxBase._0024ojD())
		{
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.SBSectDefendSuccess, 1);
			objectGameEvent._0024chb(0, _1);
			m_compPipeBase._0024QsD(objectGameEvent);
		}
	}

	public bool _0024bee(int _1, out int _1)
	{
		if (!_0024Zde(out _1))
		{
			return false;
		}
		SBSectDefenceInfo sBSectDefenceInfo = _0024sob._0024kgE();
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
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024Bee(int _1, out int _1)
	{
		_1 = 0;
		if (m_compBattleBase._0024iJd() != BattleType.BattleType_SelfBuildSect_DefenceTest)
		{
			_1 = 13534;
			return false;
		}
		if (m_compBattleBase._0024IJd(1) != _1)
		{
			_1 = 13534;
			return false;
		}
		return true;
	}

	protected void _0024Agc()
	{
		_0024sob._0024igE();
	}

	protected void _0024bgc(SBSectCityDefenceSimpleInfo _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024jgc(_1);
		if (sBSectCityDefenceInfo != null)
		{
			if (_0024sob._0024kgE() == null)
			{
				SBSectDefencePlayerInfo sBSectDefencePlayerInfo = _0024igc();
				_0024sob._0024KgE(sBSectDefencePlayerInfo);
			}
			SBSectCityDefenceInfo sBSectCityDefenceInfo2 = _0024sob._0024lgE(_1.Id);
			_0024sob._0024LgE(sBSectCityDefenceInfo);
			_0024kgc(sBSectCityDefenceInfo2);
			_0024Jgc(sBSectCityDefenceInfo);
			_0024SGc(sBSectCityDefenceInfo.Id);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectDefendEmbattle, _1.Id);
			m_compPipeBase._0024QsD(gameEventDefault);
		}
	}

	protected void _0024Bgc(int _1)
	{
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1);
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024pgc(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_SelfBuildSect, _0024QDe(), _1, configDataSelfBuildSectCityInfo.BattleSceneId, sBSectCityDefenceInfo.Strategy);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectChallenge);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	protected void _0024cgc(int _1, SBSectAttackCityBattleResult _1, List<int> _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1)
	{
		bool flag = false;
		int num = _0024Cgc(_1, _1);
		_0024egc(_1, _1);
		if (_1 != null)
		{
			flag = _1.IsWin;
			if (!_1.IsTimeout)
			{
				_0024aAD(_1, flag, _1: false, _1.AddMorale, _1.AddReputation, _1.GetReputation, _1.BattleReportId, _1, _1, _1.Rewards);
				_0024ogc(_1, _1, out var _2, out var _3);
				Dictionary<int, int> _4 = new Dictionary<int, int>();
				_0024sob._0024wfE(ref _4);
				SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
				string text = _0024Ogc();
				int num2 = _0024QDe();
				bool flag2 = sBSectChallengeInfo.FromRevengeId != 0;
				SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024pgc(_1);
				SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = null;
				PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtxBase._0024ojD());
				if (playerTeamBattleFormationInfo != null && playerTeamBattleFormationInfo.m_huanShouItem != null)
				{
					sBSectHuanShouPrefabInstance = _0024fLe(playerTeamBattleFormationInfo.m_huanShouItem.m_prefabIndex);
				}
				m_operateLog.OutputSBSectCityChallengeFinish(num2, flag, text, flag2, sBSectCityDefenceInfo, _1, _1, _2, _3, _1.GetReputation, sBSectChallengeInfo.GetTotalReputation, _1.Rewards, _1, _4, sBSectHuanShouPrefabInstance);
			}
		}
		m_compBattleBase._0024pJd();
		if (flag)
		{
			m_compBattleBase._0024Ckd(BattleType.BattleType_SelfBuildSect, _1, _1);
		}
		if (flag)
		{
			_0024Egc(_1, num, _1, _1, _1);
		}
	}

	private int _0024Cgc(int _1, List<int> _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024pgc(_1);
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

	protected void _0024dgc(int _1)
	{
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1);
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024sob._0024lgE(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_SelfBuildSect_DefenceTest, _0024QDe(), _1, configDataSelfBuildSectCityInfo.BattleSceneId, sBSectCityDefenceInfo.Strategy);
	}

	protected void _0024Dgc(int _1)
	{
		m_compBattleBase._0024pJd();
	}

	private void _0024egc(int _1, List<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024pgc(_1);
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
			m_compPipeBase._0024QsD(gameEventDefault);
		}
		int num2 = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num3 = 0;
		int num4 = 0;
		foreach (SBSectDefenceOrganInfo organInfo in sBSectCityDefenceInfo.OrganInfos)
		{
			ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024xlb(organInfo.Id, organInfo.Level);
			if (configDataSelfBuildSectOrganLevelInfo != null && configDataSelfBuildSectOrganLevelInfo.CharacterId != 0 && _1.Contains(configDataSelfBuildSectOrganLevelInfo.CharacterId))
			{
				num2++;
				switch (organInfo._0024qlb().Type)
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
			m_compPipeBase._0024QsD(gameEventDefault2);
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			GameEventDefault gameEventDefault3 = new GameEventDefault(GameEventIdDefine.SBSectKillSpecialOrgan, item.Key, item.Value);
			m_compPipeBase._0024QsD(gameEventDefault3);
		}
		if (num3 > 0)
		{
			GameEventDefault gameEventDefault4 = new GameEventDefault(GameEventIdDefine.SBSectKillBuilding, num3);
			m_compPipeBase._0024QsD(gameEventDefault4);
		}
		if (num4 > 0)
		{
			GameEventDefault gameEventDefault5 = new GameEventDefault(GameEventIdDefine.SBSectKillTrap, num4);
			m_compPipeBase._0024QsD(gameEventDefault5);
		}
	}

	private void _0024Egc(int _1, int _1, List<int> _1, List<int> _1, BattleRecord _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectBattleSuccess);
		m_compPipeBase._0024QsD(gameEventDefault);
		if (_1 > 0)
		{
			GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.SBSectWinWithEnemyAlive, _1);
			m_compPipeBase._0024QsD(gameEventDefault2);
		}
		if (_1 == 0)
		{
			if (_1 == 1)
			{
				if (_1 != null && _1.Count == 3)
				{
					GameEventDefault gameEventDefault3 = new GameEventDefault(GameEventIdDefine.SBSectKillAllAndMainCity3Star);
					m_compPipeBase._0024QsD(gameEventDefault3);
				}
			}
			else
			{
				GameEventDefault gameEventDefault4 = new GameEventDefault(GameEventIdDefine.SBSectKillAllAndWinLittleCity);
				m_compPipeBase._0024QsD(gameEventDefault4);
			}
		}
		if (_1 != null && !_1.m_fightCmdList.Exists((FightCmd fightCmd) => fightCmd.m_cmdType == FightCmdType.SummonHuanShou))
		{
			GameEventDefault gameEventDefault5 = new GameEventDefault(GameEventIdDefine.SBSectWinWithoutHuanShou);
			m_compPipeBase._0024QsD(gameEventDefault5);
		}
		if (_1 == null || _1.Count == 0)
		{
			GameEventDefault gameEventDefault6 = new GameEventDefault(GameEventIdDefine.SBSectWinAndAllCharacterAlive);
			m_compPipeBase._0024QsD(gameEventDefault6);
		}
	}

	private void _0024fgc()
	{
		foreach (int item in ConfigDataSelfBuildSectCityInfo.GetInitUnlockCity())
		{
			_0024Fgc(item);
		}
	}

	private void _0024Fgc(int _1)
	{
		if (_0024sob._0024FgE(_1))
		{
			_0024ggc(_1);
			int num = _0024QDe();
			int num2 = _0024vDe();
			m_operateLog.OutputSBSectCityInfo(num, num2, _1, 1);
		}
	}

	private void _0024ggc(int _1)
	{
		if (_1 != 1)
		{
			if (_0024sob._0024kgE() == null)
			{
				SBSectDefencePlayerInfo sBSectDefencePlayerInfo = _0024igc();
				_0024sob._0024KgE(sBSectDefencePlayerInfo);
			}
			SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024Igc(_1);
			_0024sob._0024LgE(sBSectCityDefenceInfo);
		}
	}

	private void _0024Ggc(int _1)
	{
		_0024sob._0024ggE(_1);
		int num = _0024sob._0024hgE(_1);
		_0024sob._0024mgE(_1, num, _1: true);
		int num2 = _0024QDe();
		int num3 = _0024vDe();
		m_operateLog.OutputSBSectCityInfo(num2, num3, _1, num);
	}

	private bool _0024hgc(List<SBSectDefenceCharSimpleInfo> _1, HashSet<int> _1, ConfigDataSelfBuildSectCityLevelInfo _1, ConfigDataSelfBuildSectCityInfo _1, out int _1)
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
		int num = m_compBattleBase._0024hkd(configDataBattleSceneInfo);
		if (m_compCharacterBase._0024EMD(configDataBattleSceneInfo.DefendStaticActorPoolId, num) == null)
		{
			_1 = 13663;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		int cityId = _1.CityId;
		foreach (SBSectDefenceCharSimpleInfo item in _1)
		{
			int charId = item.CharId;
			if (_0024yde(charId) == null)
			{
				_1 = 3200;
				return false;
			}
			if (!hashSet.Add(charId))
			{
				_1 = 13607;
				return false;
			}
			int num2 = _0024sob._0024IgE(charId);
			if (num2 != -1 && num2 != cityId)
			{
				_1 = 13608;
				return false;
			}
			int num3 = Grid2D._0024hfb(item.Position);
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

	private bool _0024Hgc(List<SBSectDefenceOrganSimpleInfo> _1, HashSet<int> _1, ConfigDataSelfBuildSectCityLevelInfo _1, ConfigDataSelfBuildSectCityInfo _1, out int _1)
	{
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, HashSet<int>> dictionary2 = new Dictionary<int, HashSet<int>>();
		foreach (SBSectDefenceOrganSimpleInfo item in _1)
		{
			int id = item.Id;
			if (_0024jde(id) == null)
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
			foreach (SBSectBattleGrid item2 in _0024PGc(battleSceneId, id, item.Position))
			{
				int num2 = Grid2D._0024Gfb(item2._0024ueC(), item2._0024UeC());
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
			foreach (SBSectBattleGridRepelInfo item3 in _0024qGc(battleSceneId, id, item.Position))
			{
				SBSectBattleGrid pos = item3.Pos;
				int key = Grid2D._0024Gfb(pos._0024ueC(), pos._0024UeC());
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
			if (item4.Value > _0024ide(item4.Key))
			{
				_1 = 13610;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private SBSectDefencePlayerInfo _0024igc()
	{
		SBSectDefencePlayerInfo sBSectDefencePlayerInfo = new SBSectDefencePlayerInfo();
		sBSectDefencePlayerInfo.UserId = m_compBasicCtxBase._0024ojD();
		sBSectDefencePlayerInfo.IsRobot = false;
		IStaticActor staticActor = _0024HFc();
		if (staticActor != null)
		{
			sBSectDefencePlayerInfo.ChiefId = staticActor._0024MIC();
			sBSectDefencePlayerInfo.ChiefSkinId = staticActor._0024NIC();
		}
		sBSectDefencePlayerInfo.HomeStyleId = _0024sob._0024cFE();
		sBSectDefencePlayerInfo.PlaqueStyleId = _0024sob._0024fFE();
		sBSectDefencePlayerInfo.Force = _0024sob._0024rFE();
		return sBSectDefencePlayerInfo;
	}

	private SBSectCityDefenceInfo _0024Igc(int _1)
	{
		return new SBSectCityDefenceInfo
		{
			Id = _1,
			Level = _0024sob._0024hgE(_1),
			Strategy = 0,
			BattleAssistId = 0
		};
	}

	private SBSectCityDefenceInfo _0024jgc(SBSectCityDefenceSimpleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SBSectCityDefenceInfo sBSectCityDefenceInfo = new SBSectCityDefenceInfo();
		sBSectCityDefenceInfo.Id = _1.Id;
		sBSectCityDefenceInfo.Level = _0024sob._0024hgE(_1.Id);
		sBSectCityDefenceInfo.Strategy = _1.Strategy;
		sBSectCityDefenceInfo.BattleAssistId = _1.BattleAssistId;
		foreach (SBSectDefenceCharSimpleInfo charSimpleInfo in _1.CharSimpleInfos)
		{
			IStaticActor staticActor = _0024yde(charSimpleInfo.CharId);
			SBSectDefenceCharInfo item = new SBSectDefenceCharInfo
			{
				InstanceInfo = staticActor._0024MLD(),
				Position = charSimpleInfo.Position,
				ActionValue = charSimpleInfo.ActionValue,
				AiTacticId = charSimpleInfo.AiTacticId
			};
			sBSectCityDefenceInfo.CharInfos.Add(item);
		}
		foreach (SBSectDefenceOrganSimpleInfo organSimpleInfo in _1.OrganSimpleInfos)
		{
			SBSectOrganInfo sBSectOrganInfo = _0024jde(organSimpleInfo.Id);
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

	private void _0024Jgc(SBSectCityDefenceInfo _1)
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
				_0024sob._0024jgE(charInfo.InstanceInfo.m_charId, id);
			}
		}
	}

	private void _0024kgc(SBSectCityDefenceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (SBSectDefenceCharInfo charInfo in _1.CharInfos)
		{
			if (charInfo.InstanceInfo != null)
			{
				_0024sob._0024JgE(charInfo.InstanceInfo.m_charId);
			}
		}
	}

	private bool _0024Kgc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024sob._0024OgE();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			return m_compBasicCtxBase._0024NTd() < sBSectChallengeInfo.StatusTimeoutTime;
		}
		return false;
	}

	private bool _0024lgc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024sob._0024OgE();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			return sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024NTd();
		}
		return false;
	}

	protected void _0024Lgc(SetChallengeEndType _1, bool _1 = false)
	{
		_0024gQB("SetChallengeEnd type:{0} cancel:{1}", _1, _1);
		_0024sob._0024qgE();
	}

	protected virtual void _0024zle(DateTime _1)
	{
		DateTime dateTime = _1;
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SBSectBattleChallengeTime;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (configDataConfigableConstInt > 0)
		{
			dateTime = dateTime.AddMinutes(configDataConfigableConstInt);
		}
		_0024sob._0024QgE(dateTime, _0024PDe());
	}

	protected virtual void _0024aAD(int _1, bool _1, bool _1, int _1, int _1, int _1, ulong _1, List<int> _1, List<int> _1, List<BagItem> _1)
	{
		if (_1 > 0)
		{
			m_compBasicCtxBase._0024eID(CurrencyType.CurrencyType_SBSectReputation, _1, GameFunctionType.GameFunctionType_SelfBuildSect);
		}
		_0024sob._0024sgE(_1, _1, _1);
		bool flag = true;
		foreach (int item in _0024mgc(_1))
		{
			if (!_0024sob._0024rgE(_1, item))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			_0024sob._0024RgE(_1, SBSectCityChallengeStatus.Win);
		}
		_0024sob._0024SgE(_1, _1, _1, _1);
	}

	private IEnumerable<int> _0024mgc(int _1)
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

	protected bool _0024Mgc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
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

	private void _0024ngc()
	{
		int num = m_compBattleBase._0024IJd(0);
		if (num == _0024QDe() && _0024Zde(out var _))
		{
			SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
			if (sBSectChallengeInfo != null && sBSectChallengeInfo.Status == SBSectChallengeStatus.Challenging && !(sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024NTd()))
			{
				int num2 = m_compBattleBase._0024IJd(1);
				_0024aAD(num2, _1: false, _1: true, 0, 0, 0, 0uL, null, null, null);
				string text = _0024Ogc();
				bool flag = sBSectChallengeInfo.FromRevengeId != 0;
				SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024pgc(num2);
				m_operateLog.OutputSBSectCityChallengeFinish(num, _1: false, text, flag, sBSectCityDefenceInfo, null, null, 0, 0, 0, sBSectChallengeInfo.GetTotalReputation, null, null, null, null);
			}
		}
	}

	protected int _0024Ngc(bool _1)
	{
		ConfigableConstId configableConstId = (_1 ? ConfigableConstId.ConfigableConstId_SBSectBattleWinReputation : ConfigableConstId.ConfigableConstId_SBSectBattleFailReputation);
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
	}

	protected void _0024ogc(int _1, List<int> _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024pgc(_1);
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
			ConfigDataSelfBuildSectOrganLevelInfo confOrganLvInfo = SelfBuildSectHelper._0024xlb(organInfo.Id, organInfo.Level);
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

	protected string _0024Ogc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.DefenderInfo != null && sBSectChallengeInfo.DefenderInfo.PlayerInfo != null)
		{
			return sBSectChallengeInfo.DefenderInfo.PlayerInfo.UserId;
		}
		return null;
	}

	protected SBSectCityDefenceInfo _0024pgc(int _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
		if (sBSectChallengeInfo == null || sBSectChallengeInfo.DefenderInfo == null)
		{
			return null;
		}
		sBSectChallengeInfo.DefenderInfo.CityDefenceInfos.TryGetValue(_1, out var value);
		return value;
	}

	private IEnumerable<SBSectCityDefenceInfo> _0024Pgc(int _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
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

	private IEnumerable<SBSectCityDefenceInfo> _0024qgc(int _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024sob._0024kgE();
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

	private void _0024Qgc(SBSectCityDefenceInfo _1, ref List<int> _1)
	{
		if (_1 != null && _1.BattleAssistId > 0)
		{
			_1.Add(_1.BattleAssistId);
		}
	}

	private void _0024rgc(SBSectCityDefenceInfo _1, ref List<int> _1, ref List<int> _1)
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

	private void _0024Rgc(IEnumerable<SBSectCityDefenceInfo> _1, ref List<int> _1, ref List<int> _1)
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

	private IEnumerable<int> _0024sgc(IEnumerable<SBSectCityDefenceInfo> _1)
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

	protected List<PlayerTeamBattleFormationInfo.Item> _0024Sgc(int _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024pgc(_1);
		return _0024Tgc(sBSectCityDefenceInfo);
	}

	protected List<PlayerTeamBattleFormationInfo.Item> _0024tgc(int _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024sob._0024lgE(_1);
		return _0024Tgc(sBSectCityDefenceInfo);
	}

	protected List<PlayerTeamBattleFormationInfo.Item> _0024Tgc(SBSectCityDefenceInfo _1)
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

	protected void _0024ugc(int _1)
	{
		int num = _0024sob._0024IgE(_1);
		if (num != -1)
		{
			IStaticActor staticActor = _0024yde(_1);
			if (staticActor != null)
			{
				CharInstanceInfo charInstanceInfo = staticActor._0024MLD();
				_0024sob._0024MgE(num, charInstanceInfo);
				_0024gQB("[SBSect] UpdateDefenceCharInstanceInfo cityId:{0} charId:{1}", num, _1);
			}
		}
	}

	protected void _0024Ugc()
	{
		if (_0024sob._0024kgE() != null)
		{
			_0024sob._0024NgE(_0024sob._0024cFE(), _0024sob._0024fFE());
			_0024gQB("[SBSect] UpdateMyDefenceHomeAndPlauqe homeStyleId:{0} plaqueStyleId:{1}", _0024sob._0024cFE(), _0024sob._0024fFE());
		}
	}

	protected void _0024vgc(int _1, bool _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024sob._0024kgE();
		if (sBSectDefenceInfo != null && (!_1 || (sBSectDefenceInfo.PlayerInfo.ChiefId != 0 && sBSectDefenceInfo.PlayerInfo.ChiefId == _1)))
		{
			IStaticActor staticActor = _0024yde(_1);
			if (staticActor != null)
			{
				_0024sob._0024ogE(staticActor);
				_0024gQB("[SBSect] UpdateMyDefenceChiefInfo chielId:{0}", _1);
			}
		}
	}

	protected void _0024Vgc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024sob._0024OgE();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.FromRevengeId != 0)
		{
			_0024Zle(sBSectChallengeInfo.FromRevengeId);
		}
	}

	protected virtual void _0024Zle(ulong _1)
	{
		SBSectChallengeReportInfo sBSectChallengeReportInfo = _0024wgc(_1);
		if (sBSectChallengeReportInfo != null)
		{
			sBSectChallengeReportInfo.IsRevenged = true;
		}
	}

	protected virtual Dictionary<ulong, SBSectChallengeReportInfo> _0024aLe()
	{
		return m_reports;
	}

	protected SBSectChallengeReportInfo _0024wgc(ulong _1)
	{
		SBSectChallengeReportInfo value = null;
		if (_0024aLe().TryGetValue(_1, out value))
		{
			return value;
		}
		return null;
	}

	public bool _0024nde(ulong _1, ulong _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SelfBuildSect, out _1))
		{
			return false;
		}
		SBSectChallengeReportInfo sBSectChallengeReportInfo = _0024wgc(_1);
		if (sBSectChallengeReportInfo == null)
		{
			_1 = 13670;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectCityReportDailySharedLimit);
		if (_0024pde() >= configDataConfigableConstInt)
		{
			_1 = 13672;
			return false;
		}
		if (sBSectChallengeReportInfo.CityReports.Find((SBSectChallengeReportCityInfo sBSectChallengeReportCityInfo) => sBSectChallengeReportCityInfo.BattleReportId == _1) == null)
		{
			_1 = 13673;
			return false;
		}
		if (_1 == 0 && !m_compGuildBase._0024qyD())
		{
			_1 = 6105;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Nde(ulong _1, ulong _1, out SBSectChallengeReportInfo _1, out SBSectChallengeReportCityInfo _1)
	{
		_1 = null;
		_1 = null;
		_1 = _0024wgc(_1);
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

	public void _0024ode(ulong _1, ulong _1)
	{
		int num = _0024pde();
		_0024sob._0024VgE(num + 1);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024Ode()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024sob._0024UFE();
		if (sBSectSeasonInfo == null)
		{
			yield break;
		}
		Dictionary<ulong, SBSectChallengeReportInfo> dictionary = _0024aLe();
		foreach (ulong reportId in sBSectSeasonInfo.ReportIds)
		{
			SBSectChallengeReportInfo value = null;
			if (dictionary.TryGetValue(reportId, out value))
			{
				yield return value;
			}
		}
	}

	public int _0024pde()
	{
		return _0024sob._0024UFE()?.ReportTodaySharedNum ?? 0;
	}

	private void _0024Wgc()
	{
		_0024sob._0024VgE(0);
	}

	public void _0024ALe(int _1)
	{
		_0024Fgc(_1);
	}

	public bool _0024bLe(int _1, int _1, out int _1)
	{
		if (ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(_1, _1) == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024XDe(_1) == -1)
		{
			_1 = 13603;
			return false;
		}
		_0024sob._0024GgE(_1, _1);
		_0024sob._0024mgE(_1, _1, _1: false);
		_1 = 0;
		return true;
	}

	public bool _0024BLe(int _1, out int _1)
	{
		if (!_0024Zde(out _1))
		{
			return false;
		}
		SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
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
		if (sBSectChallengeInfo.Status != SBSectChallengeStatus.Challenging || sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024NTd())
		{
			_1 = 13616;
			return false;
		}
		_0024sob._0024tgE(_1);
		return true;
	}

	protected virtual void _0024cLe()
	{
		_0024xgc();
		_0024Xgc();
		_0024ygc();
	}

	protected void _0024xgc()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouDailyPrayTime);
		if (configDataConfigableConstInt > 0)
		{
			_0024sob._0024HGE(configDataConfigableConstInt);
		}
		else
		{
			_0024sob._0024HGE(0);
		}
	}

	protected void _0024Xgc()
	{
		int num = _0024sob._0024SFE();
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
					_0024sob._0024GGE(item.ID, configDataSelfBuildSectSeasonInfo.StartDate);
				}
			}
		}
	}

	protected void _0024ygc()
	{
		int num = _0024JGc();
		m_prefabInstanceSlots.Clear();
		for (int i = 0; i < num; i++)
		{
			m_prefabInstanceSlots.Add(null);
		}
		Dictionary<int, SBSectHuanShouPrefabInfo> dictionary = _0024sob._0024wgE();
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, SBSectHuanShouPrefabInfo> item in dictionary)
		{
			m_prefabInstanceSlots.set_Item(item.Key, new SBSectHuanShouPrefabInstance(item.Value, this));
		}
	}

	public SBSectHuanShouCrystalInstance _0024Pde(long _1)
	{
		if (m_crystalInstanceDict.TryGetValue(_1, out var value))
		{
			return value;
		}
		SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo = m_compBagBase._0024JhD<SBSectHuanShouCrystalItemInfo>(_1);
		if (sBSectHuanShouCrystalItemInfo == null)
		{
			return null;
		}
		value = new SBSectHuanShouCrystalInstance(sBSectHuanShouCrystalItemInfo, this);
		value._0024Ohc((SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo2) =>
		{
			if (sBSectHuanShouCrystalItemInfo2 == null)
			{
				return;
			}
			m_compBagBase._0024CHD(sBSectHuanShouCrystalItemInfo2);
			foreach (SBSectHuanShouPrefabInstance prefabInstanceSlot in m_prefabInstanceSlots)
			{
				if (prefabInstanceSlot != null)
				{
					SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024gLe(prefabInstanceSlot._0024Qme());
					if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(sBSectHuanShouCrystalItemInfo2.InstanceId))
					{
						prefabInstanceSlot._0024xhc();
					}
				}
			}
		});
		m_crystalInstanceDict.set_Item(_1, value);
		return value;
	}

	public bool _0024qde(int _1)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			return false;
		}
		_0024sob._0024SFE();
		if (_0024vDe() < configDataSBSectHuanShouBaseInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public bool _0024Qde(int _1)
	{
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(_1);
		if (configDataSBSectHuanShouCrystalPlateInfo == null)
		{
			return false;
		}
		int num = _0024sob._0024SFE();
		if (configDataSBSectHuanShouCrystalPlateInfo.SeasonId != num)
		{
			return false;
		}
		if (_0024vDe() < configDataSBSectHuanShouCrystalPlateInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public bool _0024rde(long _1, List<ItemInfo> _1, out int _1)
	{
		_1 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			_1 = 13571;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = sBSectHuanShouCrystalInstance._0024Fme();
		if (sBSectHuanShouCrystalInstance._0024Gme() >= configDataSBSectHuanShouCrystalInfo.GetMaxLevel(sBSectHuanShouCrystalInstance._0024hme()))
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
			if (!m_compBagBase._0024WhD(item.ItemType, item.ItemId, item.Count))
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	public bool _0024Rde(long _1, out int _1)
	{
		_1 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance == null || sBSectHuanShouCrystalInstance._0024Fme() == null)
		{
			_1 = 13571;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo commonConfByEvolveTimes = ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(sBSectHuanShouCrystalInstance._0024hme() + 1);
		if (commonConfByEvolveTimes == null)
		{
			_1 = 13583;
			return false;
		}
		if (commonConfByEvolveTimes.UnlockSectLevel != 0 && _0024vDe() < commonConfByEvolveTimes.UnlockSectLevel)
		{
			_1 = 13600;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionInfo evolutionDataByEvolveTimes = sBSectHuanShouCrystalInstance._0024Fme().GetEvolutionDataByEvolveTimes(sBSectHuanShouCrystalInstance._0024hme() + 1);
		if (evolutionDataByEvolveTimes == null)
		{
			_1 = 13583;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024Gme() < commonConfByEvolveTimes.NeedLevel)
		{
			_1 = 13576;
			return false;
		}
		foreach (ItemInfo item in evolutionDataByEvolveTimes.NeedItem)
		{
			if (!m_compBagBase._0024thD(item))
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

	public bool _0024Ygc(long _1, List<int> _1, out int _1)
	{
		_1 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance == null || sBSectHuanShouCrystalInstance._0024Fme() == null)
		{
			_1 = 13571;
			return false;
		}
		if (_1.Distinct().Count() != _1.Count)
		{
			_1 = 13577;
			return false;
		}
		List<int> list = sBSectHuanShouCrystalInstance._0024Ime();
		Dictionary<SBSectHuanShouCrystalTermGroupType, int> dictionary = new Dictionary<SBSectHuanShouCrystalTermGroupType, int>();
		foreach (int item in _1)
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item);
			if (configDataSBSectHuanShouCrystalTermInfo == null)
			{
				_1 = 13572;
				return false;
			}
			if (configDataSBSectHuanShouCrystalTermInfo.SpecificCrystalType != sBSectHuanShouCrystalInstance._0024Fme().Type)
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
		ConfigDataSBSectHuanShouCrystalEvolutionInfo evolutionDataByEvolveTimes = sBSectHuanShouCrystalInstance._0024Fme().GetEvolutionDataByEvolveTimes(sBSectHuanShouCrystalInstance._0024hme() + 1);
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

	public bool _0024sde(long _1, int _1, out int _1)
	{
		_1 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			_1 = 13571;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalReforgeEvolveReq);
		if (configDataConfigableConstInt != 0 && sBSectHuanShouCrystalInstance._0024hme() < configDataConfigableConstInt)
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
		if (sBSectHuanShouCrystalInstance._0024kme() != null)
		{
			_1 = 13580;
			return false;
		}
		if (!sBSectHuanShouCrystalInstance._0024Kme(_1))
		{
			_1 = 13581;
			return false;
		}
		if (!m_compBagBase._0024ShD(configDataSBSectHuanShouCrystalTermSlotInfo.ReforgeCost))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024Sde(long _1, out int _1)
	{
		_1 = 0;
		if (!_0024sob._0024oFE() || !_0024oDe())
		{
			_1 = 13504;
			return false;
		}
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			_1 = 13571;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024kme() == null)
		{
			_1 = 13582;
			return false;
		}
		return true;
	}

	public bool _0024Tde(long _1, out int _1)
	{
		_1 = 0;
		if (!_0024sob._0024oFE() || !_0024oDe())
		{
			_1 = 13504;
			return false;
		}
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			_1 = 13571;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024lme().IsLocked)
		{
			_1 = 3010;
			return false;
		}
		return true;
	}

	public bool _0024tde(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024sob._0024oFE() || !_0024oDe())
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
		if (_0024sob._0024dGE(_1))
		{
			_1 = 13624;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalFragId);
		BagItem bagItem = m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_Item, configDataConfigableConstInt);
		if (bagItem == null || bagItem.m_count < configDataSBSectHuanShouCrystalComposeInfo.FragmentCount)
		{
			_1 = 13625;
			return false;
		}
		return true;
	}

	public List<SBSectHuanShouCrystalPlanInfo> _0024ude()
	{
		List<SBSectHuanShouCrystalPlanInfo> list = new List<SBSectHuanShouCrystalPlanInfo>();
		int num = _0024KGc();
		for (int i = 0; i < num; i++)
		{
			list.Add(_0024sob._0024xgE(i));
		}
		return list;
	}

	public List<SBSectHuanShouPrefabInstance> _0024Ude()
	{
		return m_prefabInstanceSlots;
	}

	public List<KeyValuePair<int, int>> _0024vde(int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024gLe(_1);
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
			SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024FLe(slotCrystalId);
			if (sBSectHuanShouCrystalInstance == null)
			{
				continue;
			}
			foreach (SBSectHuanShouCrystalTermInfo item in sBSectHuanShouCrystalInstance._0024Jme())
			{
				if (item == null || !sBSectHuanShouCrystalInstance._0024Kme(item.SlotIdx))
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

	public bool _0024Vde(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024IGc(_1))
		{
			_1 = 13584;
			return false;
		}
		SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(_1);
		if (sBSectHuanShouPrefabInstance == null || !sBSectHuanShouPrefabInstance._0024Yhc())
		{
			_1 = 13584;
			return false;
		}
		if (sBSectHuanShouPrefabInstance._0024tme())
		{
			_1 = 13585;
			return false;
		}
		return true;
	}

	public bool _0024wde(int _1, out int _1)
	{
		_1 = 0;
		if (_1 < 0 || _1 >= SelfBuildHelper4HuanShou.s_HuanShouSnapshotMaxSlot)
		{
			_1 = 13586;
			return false;
		}
		SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = _0024sob._0024FGE(_1);
		int num = _0024sob._0024SFE();
		if (sBSectHuanShouSnapshotInfo != null && sBSectHuanShouSnapshotInfo.SavedSeason == num)
		{
			_1 = 13585;
			return false;
		}
		return true;
	}

	public bool _0024Wde(int _1)
	{
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(_1);
		if (configDataSBSectHuanShouResourcePointInfo == null)
		{
			return false;
		}
		int num = _0024sob._0024SFE();
		if (configDataSBSectHuanShouResourcePointInfo.SeasonId != num)
		{
			return false;
		}
		if (_0024vDe() < configDataSBSectHuanShouResourcePointInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public bool _0024xde(int _1)
	{
		ConfigDataSBSectHuanShouPrayPointInfo configDataSBSectHuanShouPrayPointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouPrayPointInfo(_1);
		if (configDataSBSectHuanShouPrayPointInfo == null)
		{
			return false;
		}
		int num = _0024sob._0024SFE();
		if (configDataSBSectHuanShouPrayPointInfo.SeasonId != num)
		{
			return false;
		}
		if (_0024vDe() < configDataSBSectHuanShouPrayPointInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public int _0024dde()
	{
		return _0024sob._0024iGE();
	}

	public int _0024Dde(int _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouResourceProduceSeconds);
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(_1);
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		DateTime dateTime2 = _0024sob._0024hGE(_1);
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

	public SBSectHuanShouSnapshotInfo _0024ede(int _1)
	{
		return _0024sob._0024FGE(_1);
	}

	public bool _0024Ede(int _1, out int _1)
	{
		if (!m_compGameFunBase._0024bUD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, out _1))
		{
			return false;
		}
		if (!_0024oDe())
		{
			_1 = 13504;
			return false;
		}
		if (_1 >= 0 && _0024fLe(_1) == null)
		{
			_1 = 13584;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024fde(int _1)
	{
		if (!m_compGameFunBase._0024bUD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, out var _))
		{
			return false;
		}
		if (m_compBattleBase._0024iJd() == BattleType.BattleType_SelfBuildSect)
		{
			return true;
		}
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1)?.IsHuanShouOpen ?? false;
	}

	public void _0024CLe(int _1)
	{
		List<BagItem> list = m_compBagBase._0024khD<BagItem>(ItemType.ItemType_HuanShouCrystal).ToList();
		if (list.Count != 0)
		{
			BagItem bagItem = list.First();
			_0024sob._0024AGE(0, 1);
			_0024sob._0024bGE(0, 0, bagItem.InstanceId);
			_0024cGc(0);
			for (int i = 0; i < _1; i++)
			{
				_0024sob._0024ygE(i, 1);
				_0024sob._0024zgE(i, 0);
				_0024BGc(i);
			}
		}
	}

	public void _0024dLe()
	{
		foreach (SBSectHuanShouCrystalItemInfo item in m_compBagBase._0024khD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal))
		{
			if (item.InstanceInfo.TotalExp > 0)
			{
				item.InstanceInfo.TotalExp = 0;
				item.InstanceInfo.EvolveTimes = 0;
				item.InstanceInfo.ReforgeTerm = null;
				item.InstanceInfo.IsReset = true;
			}
			m_compBagBase._0024CHD(item);
		}
	}

	public void _0024DLe(int _1)
	{
		_0024sob._0024gGE(null, _1);
	}

	public int _0024eLe(Predicate<SBSectHuanShouCrystalItemInfo> _1)
	{
		IEnumerable<SBSectHuanShouCrystalItemInfo> enumerable = m_compBagBase._0024khD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal);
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

	public int _0024ELe()
	{
		int num = 0;
		foreach (SBSectHuanShouCrystalItemInfo item in m_compBagBase._0024khD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal))
		{
			int num2 = SBSectHuanShouCrystalInstance._0024shc(item);
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	public SBSectHuanShouPrefabInstance _0024fLe(int _1)
	{
		if (!_0024IGc(_1))
		{
			return null;
		}
		SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(_1);
		if (sBSectHuanShouPrefabInstance == null || !sBSectHuanShouPrefabInstance._0024Yhc())
		{
			return null;
		}
		return sBSectHuanShouPrefabInstance;
	}

	public SBSectHuanShouCrystalInstance _0024FLe(long _1)
	{
		return _0024Pde(_1);
	}

	public SBSectHuanShouCrystalPlanInfo _0024gLe(int _1)
	{
		return _0024sob._0024xgE(_1);
	}

	private List<KeyValuePair<int, int>> _0024GLe(int _1)
	{
		return _0024vde(_1);
	}

	List<KeyValuePair<int, int>> ISBSectHuanShouPrefabInstanceEnv._0024pme(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GLe
		return this._0024GLe(_1);
	}

	public PropertiesCalculater _0024hLe()
	{
		return m_propertiesCalculaterPool._0024ppC() as PropertiesCalculater;
	}

	protected void _0024zgc()
	{
		if (_0024sob._0024oFE())
		{
			int num = _0024sob._0024qFE();
			ConfigDataSelfBuildSectSeasonInfo configDataSelfBuildSectSeasonInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(num);
			if (configDataSelfBuildSectSeasonInfo != null && !(m_compBasicCtxBase._0024NTd() < configDataSelfBuildSectSeasonInfo.RewardEndDate) && !(m_compBasicCtxBase._0024NTd() < m_lastHuanShouSnapshotTickTime.AddSeconds(s_HuanShouSnapshotTickPeriodSeconds)))
			{
				_0024bGc(num);
				m_lastHuanShouSnapshotTickTime = m_compBasicCtxBase._0024NTd();
			}
		}
	}

	protected void _0024Zgc()
	{
		m_propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true);
		_0024ygc();
		m_crystalInstanceDict.Clear();
	}

	protected void _0024aGc()
	{
		if (_0024oDe())
		{
			_0024xgc();
		}
	}

	protected void _0024AGc(int _1, int _1)
	{
		foreach (SBSectHuanShouCrystalItemInfo item in m_compBagBase._0024khD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal))
		{
			if (item.InstanceInfo.TotalExp > 0)
			{
				item.InstanceInfo.TotalExp = 0;
				item.InstanceInfo.EvolveTimes = 0;
				item.InstanceInfo.ReforgeTerm = null;
				item.InstanceInfo.IsReset = true;
			}
			m_compBagBase._0024CHD(item);
		}
		ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(667);
		if (configDataConfigableConst != null)
		{
			string[] array = configDataConfigableConst.StringValue.Split('/');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					BagItem bagItem = m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_Item, result);
					if (bagItem != null && bagItem.m_count != 0)
					{
						m_compBagBase._0024MhD(ItemType.ItemType_Item, result, bagItem.m_count, GameFunctionType.GameFunctionType_None);
					}
				}
			}
		}
		_0024bGc(_1);
		for (int j = 0; j < m_prefabInstanceSlots.Count; j++)
		{
			m_prefabInstanceSlots.set_Item(j, (SBSectHuanShouPrefabInstance)null);
		}
		m_crystalInstanceDict.Clear();
	}

	protected void _0024bGc(int _1)
	{
		int num = 0;
		int num2 = _0024JGc();
		for (int i = 0; i < SelfBuildHelper4HuanShou.s_HuanShouSnapshotMaxSlot; i++)
		{
			SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = _0024sob._0024FGE(i);
			if ((sBSectHuanShouSnapshotInfo != null && sBSectHuanShouSnapshotInfo.HuanShouId != 0) || (sBSectHuanShouSnapshotInfo != null && sBSectHuanShouSnapshotInfo.SavedSeason == _1))
			{
				continue;
			}
			for (int j = num; j < num2; j++)
			{
				if (_0024Vde(j, out var _))
				{
					SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo2 = m_prefabInstanceSlots.get_Item(j)._0024zhc();
					sBSectHuanShouSnapshotInfo2.SavedSeason = _1;
					_0024sob._0024gGE(sBSectHuanShouSnapshotInfo2, i);
					_0024sob._0024YgE(j);
					num = j + 1;
					break;
				}
			}
		}
	}

	protected void _0024BGc(int _1)
	{
		SBSectHuanShouPrefabInfo sBSectHuanShouPrefabInfo = _0024sob._0024WgE(_1);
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
			m_prefabInstanceSlots.get_Item(_1)._0024xhc();
		}
	}

	protected void _0024cGc(int _1)
	{
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024gLe(_1);
		for (int i = 0; i < m_prefabInstanceSlots.Count; i++)
		{
			if (m_prefabInstanceSlots.get_Item(i) != null && m_prefabInstanceSlots.get_Item(i)._0024Qme() == _1)
			{
				if (sBSectHuanShouCrystalPlanInfo == null)
				{
					_0024sob._0024zgE(i, 0);
				}
				m_prefabInstanceSlots.get_Item(i)._0024xhc();
			}
		}
	}

	protected void _0024CGc(SBSectHuanShouCrystalItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_compBagBase._0024CHD(_1);
		foreach (SBSectHuanShouPrefabInstance prefabInstanceSlot in m_prefabInstanceSlots)
		{
			if (prefabInstanceSlot != null)
			{
				SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024gLe(prefabInstanceSlot._0024Qme());
				if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(_1.InstanceId))
				{
					prefabInstanceSlot._0024xhc();
				}
			}
		}
	}

	protected void _0024dGc(int _1, int _1, long _1)
	{
		if (!_0024sob._0024sfE())
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_HuanShouCrystal)
		{
			return;
		}
		int num = _0024KGc();
		for (int i = 0; i < num; i++)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024sob._0024xgE(i);
			if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(_1))
			{
				_0024sob._0024CGE(i, _1);
				_0024cGc(i);
			}
		}
		m_crystalInstanceDict.Remove(_1);
	}

	protected void _0024DGc(long _1, int _1)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance != null)
		{
			sBSectHuanShouCrystalInstance._0024phc(_1);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectHuanShouEnhance);
			m_compPipeBase._0024QsD(gameEventDefault);
		}
	}

	protected void _0024eGc(long _1, int _1, List<int> _1, SBSectHuanShouCrystalTermInfo _1)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			return;
		}
		if (_1 != null)
		{
			sBSectHuanShouCrystalInstance._0024qhc(_1.SlotIdx, _1);
		}
		sBSectHuanShouCrystalInstance._0024Phc(_1);
		foreach (int item in _1)
		{
			sBSectHuanShouCrystalInstance._0024Qhc(item);
		}
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.SBSectHuanShouCrystalEvolve));
	}

	protected void _0024EGc(long _1, int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance != null)
		{
			sBSectHuanShouCrystalInstance._0024rhc(_1);
			m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.SBSectHuanShouCrystalReforge));
		}
	}

	protected void _0024fGc(long _1, bool _1)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			return;
		}
		SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo = sBSectHuanShouCrystalInstance._0024kme();
		if (sBSectHuanShouCrystalTermInfo != null)
		{
			if (_1)
			{
				sBSectHuanShouCrystalInstance._0024qhc(sBSectHuanShouCrystalTermInfo.SlotIdx, sBSectHuanShouCrystalTermInfo);
			}
			sBSectHuanShouCrystalInstance._0024rhc(null);
		}
	}

	protected void _0024FGc(int _1)
	{
		_0024sob._0024DGE(_1, _1: true);
		bool flag = true;
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSBSectHuanShouCrystalComposeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalComposeInfo())
		{
			if (!_0024sob._0024dGE(item.Value.ID))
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
			_0024sob._0024eGE();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalFragId);
			if (configDataConfigableConstInt != 0 && num > 0)
			{
				m_compBagBase._0024MhD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
			}
		}
	}

	protected void _0024gGc(long _1)
	{
		m_compBagBase._0024nhD(_1, GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
		int num = _0024KGc();
		for (int i = 0; i < num; i++)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024sob._0024xgE(i);
			if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(_1))
			{
				_0024sob._0024CGE(i, _1);
				_0024cGc(i);
			}
		}
		m_crystalInstanceDict.Remove(_1);
	}

	protected void _0024GGc(int _1, int _1, long _1)
	{
		_0024sob._0024bGE(_1, _1, _1);
		_0024cGc(_1);
	}

	protected void _0024hGc(int _1, int _1)
	{
		_0024sob._0024BGE(_1, _1);
		_0024cGc(_1);
	}

	protected void _0024HGc(int _1, int _1)
	{
		_0024sob._0024zgE(_1, _1);
		_0024BGc(_1);
	}

	protected void _0024iGc(List<KeyValuePair<int, int>> _1)
	{
		int savedSeason = _0024sob._0024SFE();
		foreach (KeyValuePair<int, int> item in _1)
		{
			int key = item.Key;
			int value = item.Value;
			if (value == -1)
			{
				SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = _0024sob._0024FGE(key);
				if (sBSectHuanShouSnapshotInfo == null || sBSectHuanShouSnapshotInfo.HuanShouId == 0)
				{
					SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo2 = new SBSectHuanShouSnapshotInfo();
					sBSectHuanShouSnapshotInfo2.SavedSeason = savedSeason;
					_0024sob._0024gGE(sBSectHuanShouSnapshotInfo2, key);
				}
				else
				{
					sBSectHuanShouSnapshotInfo.SavedSeason = savedSeason;
					_0024sob._0024gGE(sBSectHuanShouSnapshotInfo, key);
				}
				continue;
			}
			SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(value);
			if (sBSectHuanShouPrefabInstance != null)
			{
				SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo3 = sBSectHuanShouPrefabInstance._0024zhc();
				sBSectHuanShouSnapshotInfo3.SavedSeason = savedSeason;
				_0024sob._0024YgE(value);
				_0024sob._0024gGE(sBSectHuanShouSnapshotInfo3, key);
			}
			else
			{
				_0024gQB("[SBSect] HuanShouSnapshotSaveImpl Invalid Prefab idx:{0}", value);
			}
		}
	}

	protected bool _0024IGc(int _1)
	{
		int num = _0024JGc();
		if (_1 < 0 || _1 >= num)
		{
			return false;
		}
		return true;
	}

	protected bool _0024jGc(int _1)
	{
		int num = _0024KGc();
		if (_1 < 0 || _1 > num)
		{
			return false;
		}
		return true;
	}

	protected int _0024JGc()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouPrefabSlotCount);
	}

	protected int _0024kGc()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouNameMaxLength);
	}

	protected int _0024KGc()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalPlanIdMax);
	}

	protected void _0024lGc()
	{
		_0024Tob = new OrganSurgeryEffectManager(_0024sob._0024AgE());
		_0024LGc();
		_0024mGc();
	}

	protected void _0024LGc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganSurgeryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganSurgeryInfo())
		{
			if (_0024sob._0024bgE(item.Key) == null)
			{
				SBSectOrganSurgeryState state = item.Value.State;
				int ;
				if (state == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock || state == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
				{
					_0024nGc(item.Key, state);
				}
				else if (m_compConditionBase._0024aPD(item.Value.UnlockConditions, out ))
				{
					_0024nGc(item.Key, SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock);
				}
			}
		}
		_0024Tob._0024lhc();
	}

	protected void _0024mGc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo())
		{
			if (_0024sob._0024dgE(item.Key) == null && (item.Value.DefaultUnlock || m_compConditionBase._0024aPD(item.Value.UnlockConditions, out var _)))
			{
				_0024NGc(item.Key, 1);
				_0024OGc(item.Key);
			}
		}
	}

	protected void _0024MGc()
	{
		_0024sob._0024cgE();
		_0024sob._0024egE();
		_0024gQB("[SBSect][Organ] reset OrganSurgeryInfos and Organs");
	}

	protected void _0024nGc(int _1, SBSectOrganSurgeryState _1)
	{
		_0024sob._0024BgE(_1, _1);
		_0024gQB("[SBSect][Organ] UpdateOrganSurgeryState id:{0} state:{1}", _1, _1);
		int num = ((_1 == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock) ? 1 : 2);
		int num2 = _0024sob._0024SFE();
		m_operateLog.OutputSBSectOrganOperateLog(num2, 2, _1, num, string.Empty);
	}

	protected void _0024NGc(int _1, int _1)
	{
		_0024sob._0024DgE(_1, _1);
		_0024gQB("[SBSect][Organ] UpdateOrganLevel id:{0} level:{1}", _1, _1);
		int num = ((_1 == 1) ? 1 : 2);
		int num2 = _0024sob._0024SFE();
		m_operateLog.OutputSBSectOrganOperateLog(num2, 1, _1, num, _1.ToString());
	}

	public SBSectOrganSurgeryState _0024Ide(int _1)
	{
		return _0024sob._0024bgE(_1)?.State ?? ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1)?.State ?? SBSectOrganSurgeryState.SBSectOrganSurgeryState_None;
	}

	public bool _0024Fde(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SelfBuildSectOrgan, out _1))
		{
			return false;
		}
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1);
		if (configDataSelfBuildSectOrganSurgeryInfo == null)
		{
			_1 = 13551;
			return false;
		}
		if (_0024Ide(_1) != SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock)
		{
			_1 = 13552;
			return false;
		}
		if (!m_compBagBase._0024ShD(configDataSelfBuildSectOrganSurgeryInfo.StudyCost))
		{
			_1 = 13553;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024gde(int _1)
	{
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1);
		string text = $"OrganSurgeryStudy:{_1}";
		m_compBagBase._0024PhD(configDataSelfBuildSectOrganSurgeryInfo.StudyCost, GameFunctionType.GameFunctionType_SelfBuildSect, text);
		_0024nGc(_1, SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp);
		_0024oGc(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectOrganSurgeryStudy);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	public bool _0024Gde(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SelfBuildSectOrgan, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1) == null)
		{
			_1 = 13556;
			return false;
		}
		SBSectOrganInfo sBSectOrganInfo = _0024sob._0024dgE(_1);
		if (sBSectOrganInfo == null)
		{
			_1 = 13557;
			return false;
		}
		if (sBSectOrganInfo.Level >= _0024Hde(_1))
		{
			_1 = 13558;
			return false;
		}
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024xlb(_1, sBSectOrganInfo.Level);
		if (!m_compConditionBase._0024aPD(configDataSelfBuildSectOrganLevelInfo.UpgradationConditions, out _1))
		{
			_1 = 13559;
			return false;
		}
		if (!m_compBagBase._0024ShD(configDataSelfBuildSectOrganLevelInfo.UpgradationCost))
		{
			_1 = 13560;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024hde(int _1)
	{
		SBSectOrganInfo sBSectOrganInfo = _0024sob._0024dgE(_1);
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024xlb(_1, sBSectOrganInfo.Level);
		JObject jObject = new JObject();
		jObject.Add("OrganUpgrade", _1);
		jObject.Add("level", sBSectOrganInfo.Level);
		m_compBagBase._0024PhD(configDataSelfBuildSectOrganLevelInfo.UpgradationCost, GameFunctionType.GameFunctionType_SelfBuildSect, JsonConvert.SerializeObject(jObject));
		_0024NGc(_1, sBSectOrganInfo.Level + 1);
		_0024pGc(sBSectOrganInfo);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectOrganUpgrade);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	public int _0024Hde(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1).DefaultMaxLevel + _0024Tob._0024Mhc(SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UpgradeOrganLevelMax, _1);
	}

	public int _0024ide(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1).DefaultDefenceCount + _0024Tob._0024Mhc(SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UpgradeOrganDefenceCount, _1);
	}

	public SBSectOrganInfo _0024jde(int _1)
	{
		return _0024sob._0024dgE(_1);
	}

	public IEnumerable<SBSectOrganInfo> _0024HLe()
	{
		return _0024sob._0024CgE();
	}

	public int _0024iLe(int _1, Predicate<SBSectDefenceOrganInfo> _1)
	{
		int num = 0;
		SBSectDefenceInfo sBSectDefenceInfo = _0024sob._0024kgE();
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

	protected void _0024oGc(int _1)
	{
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1);
		switch (configDataSelfBuildSectOrganSurgeryInfo.EffectType)
		{
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UpgradeCityLevel:
			_0024Ggc(configDataSelfBuildSectOrganSurgeryInfo.Params.get_Item(0));
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UnlockOrgan:
			_0024mGc();
			break;
		}
		_0024sGc(_1);
		_0024LGc();
	}

	protected void _0024OGc(int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectGetOrgan);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	protected void _0024pGc(SBSectOrganInfo _1)
	{
		_0024sob._0024ngE(_1.Id, _1.Level);
	}

	protected IEnumerable<SBSectBattleGrid> _0024PGc(int _1, int _1, Grid2D _1)
	{
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1);
		if (configDataSelfBuildSectOrganInfo == null)
		{
			yield break;
		}
		SBSectBattleSceneGridManager sBSectBattleSceneGridManager = _0024QGc(_1);
		SBSectBattleGrid sBSectBattleGrid = sBSectBattleSceneGridManager._0024jzc(_1.X, _1.Y);
		if (sBSectBattleGrid == null)
		{
			yield break;
		}
		if (!configDataSelfBuildSectOrganInfo.IsGiantism)
		{
			yield return sBSectBattleGrid;
			yield break;
		}
		ListUsePool<SBSectBattleGrid> listUsePool = SkillFormHelper._0024by(sBSectBattleSceneGridManager, sBSectBattleGrid, SkillFormType.SkillFormType_Square1);
		foreach (SBSectBattleGrid item in listUsePool)
		{
			yield return item;
		}
		listUsePool._0024if();
	}

	protected IEnumerable<SBSectBattleGridRepelInfo> _0024qGc(int _1, int _1, Grid2D _1)
	{
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1);
		if (configDataSelfBuildSectOrganInfo == null)
		{
			yield break;
		}
		SBSectBattleSceneGridManager sBSectBattleSceneGridManager = _0024QGc(_1);
		SBSectBattleGrid sBSectBattleGrid = sBSectBattleSceneGridManager._0024jzc(_1.X, _1.Y);
		if (sBSectBattleGrid == null)
		{
			yield break;
		}
		ConfigDataSelfBuildSectOrganRepelInfo configDataSelfBuildSectOrganRepelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganRepelInfo((int)configDataSelfBuildSectOrganInfo.Type);
		Dictionary<SBSectBattleGrid, HashSet<int>> dictionary = new Dictionary<SBSectBattleGrid, HashSet<int>>();
		foreach (SBSectOrganRepelInfo repelInfo in configDataSelfBuildSectOrganRepelInfo.RepelInfos)
		{
			ListUsePool<SBSectBattleGrid> listUsePool = SkillFormHelper._0024by(sBSectBattleSceneGridManager, sBSectBattleGrid, (SkillFormType)repelInfo.Form);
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
			listUsePool._0024if();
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

	private SBSectBattleSceneGridManager _0024QGc(int _1)
	{
		if (_0024Sob == null)
		{
			_0024Sob = new Dictionary<int, SBSectBattleSceneGridManager>();
		}
		if (!_0024Sob.TryGetValue(_1, out var value))
		{
			value = new SBSectBattleSceneGridManager(_1, _0024tob);
			_0024Sob.set_Item(_1, value);
		}
		return value;
	}

	private void _0024rGc(SBSectCityDefenceInfo _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != null)
		{
			_1.AddRange(_1.AttackAssistsByOrganSurgery);
			_1.AddRange(_1.DefenceAssistsByOrganSurgery);
		}
	}

	private void _0024RGc(SBSectCityDefenceInfo _1, ref List<ParticularBufInfo> _1)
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
			ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024xlb(organInfo.Id, organInfo.Level);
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

	private void _0024sGc(int _1)
	{
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(_1);
		SBSectDefenceInfo sBSectDefenceInfo = _0024sob._0024kgE();
		if (sBSectDefenceInfo == null || sBSectDefenceInfo.CityDefenceInfos.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in sBSectDefenceInfo.CityDefenceInfos)
		{
			_0024tGc(cityDefenceInfo.Value, configDataSelfBuildSectOrganSurgeryInfo);
		}
	}

	private void _0024SGc(int _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024sob._0024lgE(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		foreach (SBSectOrganSurgeryInfo item in _0024sob._0024AgE())
		{
			if (item.State == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
			{
				ConfigDataSelfBuildSectOrganSurgeryInfo config = item.Config;
				if (config != null)
				{
					_0024tGc(sBSectCityDefenceInfo, config);
				}
			}
		}
	}

	private void _0024tGc(SBSectCityDefenceInfo _1, ConfigDataSelfBuildSectOrganSurgeryInfo _1)
	{
		switch (_1.EffectType)
		{
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_BattleAssist:
			_0024TGc(_1, _1);
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_AssistByOrganCount:
			_0024uGc(_1, _1);
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_BufByOrganRangeContainOtherOrgan:
			_0024UGc(_1, _1);
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_BufByOrganRangeContainCharacter:
			_0024vGc(_1, _1);
			break;
		}
	}

	private void _0024TGc(SBSectCityDefenceInfo _1, ConfigDataSelfBuildSectOrganSurgeryInfo _1)
	{
		int num = _1.Params.get_Item(0);
		if (num == 0 || num == _1.Id)
		{
			_0024sob._0024TgE(_1.Id, _1.Params.get_Item(1), _1.Params.get_Item(2) == 1);
		}
	}

	private void _0024uGc(SBSectCityDefenceInfo _1, ConfigDataSelfBuildSectOrganSurgeryInfo _1)
	{
		int num = _1.Params.get_Item(0);
		if (num == 0 || num == _1.Id)
		{
			SBSectOrganType type = (SBSectOrganType)_1.Params.get_Item(1);
			int num2 = _1.Params.get_Item(2);
			int num3 = _1.Params.get_Item(3);
			bool flag = _1.Params.get_Item(4) == 1;
			if (Enumerable.Count(_1.OrganInfos, (SBSectDefenceOrganInfo sBSectDefenceOrganInfo) => sBSectDefenceOrganInfo._0024qlb().Type == type) < num2)
			{
				_0024sob._0024TgE(_1.Id, num3, flag);
			}
		}
	}

	private void _0024UGc(SBSectCityDefenceInfo _1, ConfigDataSelfBuildSectOrganSurgeryInfo _1)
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
			if (organInfo._0024qlb().Type != sBSectOrganType)
			{
				continue;
			}
			foreach (SBSectDefenceOrganInfo organInfo2 in _1.OrganInfos)
			{
				if (organInfo._0024qlb().Type == sBSectOrganType2 && organInfo != organInfo2 && organInfo.Position._0024cf(organInfo2.Position) <= num2)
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
			_0024sob._0024ugE(_1.Id, item.Position, num3);
		}
	}

	private void _0024vGc(SBSectCityDefenceInfo _1, ConfigDataSelfBuildSectOrganSurgeryInfo _1)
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
			if (organInfo._0024qlb().Type != sBSectOrganType)
			{
				continue;
			}
			foreach (SBSectDefenceCharInfo charInfo in _1.CharInfos)
			{
				if (organInfo.Position._0024cf(charInfo.Position) <= num2)
				{
					_0024sob._0024UgE(_1.Id, charInfo.Position, num3);
				}
			}
		}
	}

	public void _0024ILe(int _1, SBSectOrganSurgeryState _1)
	{
		if (_1 == 0)
		{
			foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganSurgeryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganSurgeryInfo())
			{
				SBSectOrganSurgeryInfo sBSectOrganSurgeryInfo = _0024sob._0024bgE(item.Key);
				if (sBSectOrganSurgeryInfo == null || sBSectOrganSurgeryInfo.State != _1)
				{
					_0024nGc(item.Key, _1);
					if (_1 == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
					{
						_0024oGc(item.Key);
					}
				}
			}
			return;
		}
		_0024nGc(_1, _1);
		if (_1 == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
		{
			_0024oGc(_1);
		}
	}

	public void _0024jLe(int _1, int _1)
	{
		if (_1 == 0)
		{
			foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo())
			{
				SBSectOrganInfo sBSectOrganInfo = _0024sob._0024dgE(item.Key);
				if (sBSectOrganInfo == null || sBSectOrganInfo.Level != _1)
				{
					_0024NGc(item.Key, _1);
				}
			}
			return;
		}
		_0024NGc(_1, _1);
	}

	public bool _0024uDe(out int _1)
	{
		if (!_0024aDe(out _1))
		{
			return false;
		}
		int num = _0024UDe();
		if (_0024vDe() > num)
		{
			_1 = 0;
			return true;
		}
		_1 = 13535;
		return false;
	}

	public int _0024UDe()
	{
		return _0024sob._0024EgE();
	}

	public int _0024vDe()
	{
		return m_cachedLevel;
	}

	public int _0024VDe()
	{
		_0024wDe(out var _, out var _2);
		return _2;
	}

	public void _0024wDe(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		int num = _0024sob._0024SFE();
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(num);
		if (sBSectReputationSeasonInfo == null)
		{
			return;
		}
		int num2 = _0024VGc();
		for (int i = 0; i < sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level; i++)
		{
			if (!sBSectReputationSeasonInfo.ReputationLevelInfoMap.TryGetValue(i, out var value))
			{
				_0024HQB("GetSelfBuildSectReputationInfo, no reputation info for season:{0}, level:{1}", num, i);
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

	public int _0024WDe()
	{
		return m_compBasicCtxBase._0024EID(CurrencyType.CurrencyType_SBSectReputation);
	}

	public int _0024xDe()
	{
		return (int)m_compBasicCtxBase._0024hJD(CurrencyType.CurrencyType_SBSectReputation);
	}

	protected int _0024VGc()
	{
		return (int)m_compBasicCtxBase._0024ajD(CurrencyType.CurrencyType_SBSectReputation);
	}

	protected void _0024wGc()
	{
		m_compBasicCtxBase._0024oID(CurrencyType.CurrencyType_SBSectReputation);
		_0024sob._0024fgE(0);
		m_cachedLevel = 0;
	}

	protected void _0024WGc(CurrencyType _1, long _1)
	{
		if (_1 != CurrencyType.CurrencyType_SBSectReputation)
		{
			return;
		}
		int num = _0024yGc();
		if (num == m_cachedLevel)
		{
			return;
		}
		List<SBSReputationUnlockInfo> sBSectReputationUnlockInfos = ConfigDataSBSectReputationInfo.GetSBSectReputationUnlockInfos(_0024sob._0024SFE(), m_cachedLevel, num);
		if (sBSectReputationUnlockInfos != null)
		{
			foreach (SBSReputationUnlockInfo item in sBSectReputationUnlockInfos)
			{
				if (item.UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City)
				{
					_0024Fgc(item.Param1);
				}
			}
		}
		List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(_0024sob._0024SFE());
		if (seasonAllHuanShouResourcePoint != null)
		{
			foreach (ConfigDataSBSectHuanShouResourcePointInfo item2 in seasonAllHuanShouResourcePoint)
			{
				if (!(_0024sob._0024hGE(item2.ID) != DateTime.MinValue) && num >= item2.UnlockSectLevel)
				{
					_0024sob._0024GGE(item2.ID, m_compBasicCtxBase._0024NTd());
				}
			}
		}
		m_cachedLevel = num;
		_0024xGc(num);
	}

	protected void _0024xGc(int _1)
	{
		_0024LGc();
	}

	protected void _0024XGc()
	{
		m_cachedLevel = _0024yGc();
	}

	protected int _0024yGc()
	{
		_0024wDe(out var , out var _);
		return ;
	}

	public bool _0024MDe()
	{
		return _0024sob._0024qFE() > 0;
	}

	public bool _0024nDe()
	{
		return _0024sob._0024OFE();
	}

	public bool _0024NDe()
	{
		return SelfBuildSectSeasonHelper._0024Llb(_0024sob._0024QFE());
	}

	public bool _0024oDe()
	{
		return SelfBuildSectSeasonHelper._0024mlb(_0024sob._0024QFE());
	}

	public bool _0024ODe()
	{
		return SelfBuildSectSeasonHelper._0024Mlb(_0024sob._0024QFE());
	}

	public bool _0024pDe()
	{
		return SelfBuildSectSeasonHelper._0024Nlb(_0024sob._0024QFE());
	}

	public int _0024PDe()
	{
		return _0024sob._0024rFE();
	}

	public int _0024qDe()
	{
		return _0024sob._0024vFE();
	}

	public int _0024QDe()
	{
		return _0024sob._0024qFE();
	}

	protected void _0024YGc(int _1, int _1)
	{
		_0024gQB("[SBSect] ResetWhenSeasonSwitch oldSeason:{0} newSeason:{1}", _1, _1);
		_0024zGc();
		_0024MGc();
		_0024wGc();
		_0024AGc(_1, _1);
		_0024Chc();
	}

	private void _0024zGc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectTuDiInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectTuDiInfo())
		{
			ConfigDataSelfBuildSectTuDiInfo value = item.Value;
			if (value.ReputationLevel > 0)
			{
				int num = _0024sob._0024TfE(value.ID);
				if (_0024sob._0024ZfE(num))
				{
					_0024sob._0024vfE(num);
					_0024jFc(num);
				}
			}
		}
	}

	protected void _0024ZGc(int _1, int _1)
	{
		_0024gQB("[SBSect] InitWhenSeasonSwitch oldSeason:{0} newSeason:{1}", _1, _1);
		_0024fgc();
		_0024cLe();
		_0024lGc();
	}

	protected void _0024ahc()
	{
		if (_0024sob._0024oFE() && _0024sob._0024OFE() && _0024oDe())
		{
			DateTime dateTime = m_compBasicCtxBase._0024NTd();
			DateTime dateTime2 = _0024sob._0024WFE(dateTime);
			DateTime dateTime3 = _0024sob._0024wFE();
			int num = 0;
			num = (dateTime2 - dateTime3).Days;
			if (num < 0)
			{
				num = 0;
			}
			int num2 = _0024sob._0024vFE();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeRestoreEveryDay);
			int num3 = _0024sob._0024vFE() + configDataConfigableConstInt * num;
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeMax);
			if (num3 > configDataConfigableConstInt2)
			{
				num3 = configDataConfigableConstInt2;
			}
			_0024sob._0024xFE(dateTime2, num3);
			_0024gQB("[SBSect] ChallengeRestoreBase oldnum:{0} newnum:{1} max:{2}", num2, num3, configDataConfigableConstInt2);
		}
	}

	protected void _0024Ahc()
	{
		if (_0024sob._0024oFE() && _0024sob._0024OFE() && _0024oDe() && _0024lgc())
		{
			_0024pFc();
		}
	}

	protected void _0024bhc()
	{
		if (!_0024sob._0024oFE())
		{
			return;
		}
		if (_0024sob._0024pFE())
		{
			int num = _0024sob._0024qFE();
			int num2 = _0024sob._0024SFE();
			if (_0024sob._0024sFE())
			{
				if (num2 != num)
				{
					_0024YGc(num2, num);
					_0024sob._0024uFE();
					_0024sob._0024tFE(num);
					_0024ZGc(num2, num);
				}
			}
			else
			{
				_0024sob._0024tFE(num);
				_0024ZGc(num2, num);
			}
		}
		else if (_0024sob._0024sFE())
		{
			_0024YGc(_0024sob._0024SFE(), -1);
			_0024sob._0024uFE();
		}
	}

	protected void _0024Bhc(int _1, int _1)
	{
		_0024gQB("[SBSect] user:{0} join season:{1} force:{2}.", m_compBasicCtxBase._0024ojD(), _1, _1);
		_0024sob._0024TFE(_1, m_compBasicCtxBase._0024NTd());
		_0024chc(_1);
	}

	protected void _0024chc(int _1)
	{
		int num = _0024sob._0024rFE();
		_0024sob._0024RFE(_1);
		if (_0024sob._0024OFE())
		{
			_0024JLe(num, _1);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SBSectForceHighestScoreUpdate, _1);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	protected virtual void _0024JLe(int _1, int _1)
	{
	}

	protected void _0024Chc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectRecycleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectRecycleInfo())
		{
			foreach (ItemInfo recycleItem in item.Value.RecycleItems)
			{
				BagItem bagItem = m_compBagBase._0024jhD<BagItem>(recycleItem.ItemType, recycleItem.ItemId);
				if (bagItem != null)
				{
					m_compBagBase._0024phD(bagItem, GameFunctionType.GameFunctionType_SelfBuildSect);
				}
			}
		}
	}
}

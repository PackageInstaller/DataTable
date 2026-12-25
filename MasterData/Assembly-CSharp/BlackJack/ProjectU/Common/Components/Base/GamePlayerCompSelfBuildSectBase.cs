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

public abstract class GamePlayerCompSelfBuildSectBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompSelfBuildSectBase, IGamePlayerComp, IGamePlayerSelfBuildSectBase, IGameEventPipeListener, ICustomizedProviderForBattle, ISBSectHuanShouPrefabInstanceEnv, ISBSectHuanShouCrystalInstanceEnv
{
	private uint _0024MOb;

	private uint _0024nOb = _0024NOb;

	private static uint _0024NOb = 10000u;

	private static List<GameEventIdDefine> _0024oOb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.CharacterAdd,
		GameEventIdDefine.ItemRemove,
		GameEventIdDefine.CharacterBattlePowerUp,
		GameEventIdDefine.CharacterLearnSkill,
		GameEventIdDefine.CompleteMission
	};

	private Dictionary<long, int> _0024OOb = new Dictionary<long, int>();

	private Dictionary<long, int> _0024pOb = new Dictionary<long, int>();

	protected Dictionary<int, IStaticActor> m_sbsectActorCache = new Dictionary<int, IStaticActor>();

	private ISelfBuildSectDataContainerBase _0024POb;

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

	private Dictionary<int, SBSectBattleSceneGridManager> _0024qOb;

	private readonly ListPool<SBSectBattleGrid> _0024QOb = new ListPool<SBSectBattleGrid>();

	private OrganSurgeryEffectManager _0024rOb;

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
		_0024POb = _0024NrB()._0024IRd();
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compGameFunBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024NrB()._0024aQD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compGuildBase = _0024NrB()._0024aQD<IGamePlayerCompGuildBase>("Guild");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compPipeBase._0024RtD(this);
		_0024zhc();
		_0024LHc();
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024ohc();
			_0024oHc();
			_0024Khc();
			m_compMissionBase._0024QIe();
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		m_compBasicCtxBase.EventOnCurrencyChange += (CurrencyType p1, long p2) =>
		{
			if (p1 == CurrencyType.CurrencyType_SBSectReputation)
			{
				int num = _0024mHc();
				if (num != m_cachedLevel)
				{
					List<SBSReputationUnlockInfo> sBSectReputationUnlockInfos = ConfigDataSBSectReputationInfo.GetSBSectReputationUnlockInfos(_0024POb._0024jhE(), m_cachedLevel, num);
					if (sBSectReputationUnlockInfos != null)
					{
						foreach (SBSReputationUnlockInfo item in sBSectReputationUnlockInfos)
						{
							if (item.UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City)
							{
								_0024TGc(item.Param1);
							}
						}
					}
					List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(_0024POb._0024jhE());
					if (seasonAllHuanShouResourcePoint != null)
					{
						foreach (ConfigDataSBSectHuanShouResourcePointInfo item2 in seasonAllHuanShouResourcePoint)
						{
							if (!(_0024POb._0024XHE(item2.ID) != DateTime.MinValue) && num >= item2.UnlockSectLevel)
							{
								_0024POb._0024xHE(item2.ID, m_compBasicCtxBase._0024PUd());
							}
						}
					}
					m_cachedLevel = num;
					_0024lHc(num);
				}
			}
		};
		_0024Nhc();
		m_compMissionBase._0024QIe();
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compBasicCtxBase == null)
		{
			return;
		}
		m_compBasicCtxBase.EventOnDailyRefresh -= () =>
		{
			_0024ohc();
			_0024oHc();
			_0024Khc();
			m_compMissionBase._0024QIe();
		};
		m_compBasicCtxBase.EventOnCurrencyChange -= (CurrencyType p1, long p2) =>
		{
			if (p1 == CurrencyType.CurrencyType_SBSectReputation)
			{
				int num = _0024mHc();
				if (num != m_cachedLevel)
				{
					List<SBSReputationUnlockInfo> sBSectReputationUnlockInfos = ConfigDataSBSectReputationInfo.GetSBSectReputationUnlockInfos(_0024POb._0024jhE(), m_cachedLevel, num);
					if (sBSectReputationUnlockInfos != null)
					{
						foreach (SBSReputationUnlockInfo item in sBSectReputationUnlockInfos)
						{
							if (item.UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City)
							{
								_0024TGc(item.Param1);
							}
						}
					}
					List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(_0024POb._0024jhE());
					if (seasonAllHuanShouResourcePoint != null)
					{
						foreach (ConfigDataSBSectHuanShouResourcePointInfo item2 in seasonAllHuanShouResourcePoint)
						{
							if (!(_0024POb._0024XHE(item2.ID) != DateTime.MinValue) && num >= item2.UnlockSectLevel)
							{
								_0024POb._0024xHE(item2.ID, m_compBasicCtxBase._0024PUd());
							}
						}
					}
					m_cachedLevel = num;
					_0024lHc(num);
				}
			}
		};
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		_0024nhc();
		_0024Qgc(p1);
		_0024rgc(p1);
	}

	private void _0024Qgc(uint p1)
	{
		_0024MOb += p1;
		if (_0024MOb >= 10000)
		{
			_0024MOb = 0u;
			_0024OHc();
		}
	}

	private void _0024rgc(uint p1)
	{
		_0024nOb += p1;
		if (_0024nOb >= _0024NOb)
		{
			_0024nOb = 0u;
			_0024Ugc();
		}
	}

	public bool _0024gEe()
	{
		if (!_0024iEe(out var p))
		{
			return false;
		}
		if (!_0024POb._0024fhE())
		{
			p = 13506;
			return false;
		}
		return true;
	}

	public IStaticActor _0024GEe(int p1)
	{
		if (!_0024POb._0024IGE())
		{
			return null;
		}
		IStaticActor value = null;
		if (m_sbsectActorCache.TryGetValue(p1, out value))
		{
			return value;
		}
		SBSectCharacterInfo sBSectCharacterInfo = _0024POb._0024bhE(p1);
		if (sBSectCharacterInfo == null)
		{
			sBSectCharacterInfo = SBSectCharacterInfo._0024pLb(p1);
		}
		value = _0024Rgc(p1, sBSectCharacterInfo);
		if (value == null)
		{
			return null;
		}
		m_sbsectActorCache.set_Item(p1, value);
		return value;
	}

	protected IStaticActor _0024Rgc(int p1, SBSectCharacterInfo p2)
	{
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		if (staticActor == null)
		{
			return null;
		}
		if (p2 == null)
		{
			p2 = SBSectCharacterInfo._0024pLb(p1);
		}
		IStaticActor staticActor2 = null;
		if (_0024POb._0024OGE())
		{
			if (_0024POb._0024qGE(p1))
			{
				SBSectShiTuType p3 = _0024POb._0024QGE(p1);
				return SelfBuildActorHelper._0024aIc(staticActor, p3, _0024POb._0024sGE(), p2, (long p4) =>
				{
					SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(p4);
					return (soulItemInfo == null) ? null : ((SoulItemInfo)soulItemInfo._0024fid());
				}, (long p4) =>
				{
					InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p4);
					return (instanceBagItem == null) ? null : ((InstanceBagItem)instanceBagItem._0024fid());
				});
			}
			return SelfBuildActorHelper._0024AIc(staticActor, p2, (long p4) =>
			{
				SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(p4);
				return (soulItemInfo == null) ? null : ((SoulItemInfo)soulItemInfo._0024fid());
			}, (long p4) =>
			{
				InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p4);
				return (instanceBagItem == null) ? null : ((InstanceBagItem)instanceBagItem._0024fid());
			});
		}
		return SelfBuildActorHelper._0024AIc(staticActor, p2, (long p4) =>
		{
			SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(p4);
			return (soulItemInfo == null) ? null : ((SoulItemInfo)soulItemInfo._0024fid());
		}, (long p4) =>
		{
			InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p4);
			return (instanceBagItem == null) ? null : ((InstanceBagItem)instanceBagItem._0024fid());
		});
	}

	private SoulItemInfo _0024sgc(long p1)
	{
		SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(p1);
		if (soulItemInfo == null)
		{
			return null;
		}
		return (SoulItemInfo)soulItemInfo._0024fid();
	}

	private InstanceBagItem _0024Sgc(long p1)
	{
		InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p1);
		if (instanceBagItem == null)
		{
			return null;
		}
		return (InstanceBagItem)instanceBagItem._0024fid();
	}

	public IEnumerable<IStaticActor> _0024hEe()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024POb._0024IGE())
		{
			return list;
		}
		foreach (SBSectCharacterInfo item in _0024POb._0024ZGE())
		{
			IStaticActor staticActor = _0024GEe(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public bool _0024HEe(out int p1)
	{
		if (!m_compGameFunBase._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSect, out p1))
		{
			return false;
		}
		if (!_0024POb._0024IGE())
		{
			p1 = 13501;
			return false;
		}
		return true;
	}

	public bool _0024iEe(out int p1)
	{
		if (!_0024HEe(out p1))
		{
			return false;
		}
		if (!_0024WEe())
		{
			p1 = 13504;
			return false;
		}
		return true;
	}

	public bool _0024IEe(out int p1)
	{
		if (!_0024HEe(out p1))
		{
			return false;
		}
		if (!_0024xEe())
		{
			p1 = 13505;
			return false;
		}
		return true;
	}

	public bool _0024jEe(out int p1)
	{
		if (!_0024HEe(out p1))
		{
			return false;
		}
		if (!_0024vEe())
		{
			p1 = 13531;
			return false;
		}
		if (SelfBuildSectSeasonHelper._0024tLb(_0024POb._0024hhE()))
		{
			p1 = 13531;
			return false;
		}
		return true;
	}

	public bool _0024JEe(out int p1)
	{
		p1 = 0;
		if (!m_compGameFunBase._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSect, out p1))
		{
			return false;
		}
		return true;
	}

	protected void _0024tgc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectHomeStyleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectHomeStyleInfo())
		{
			ConfigDataSelfBuildSectHomeStyleInfo value = item.Value;
			if (value.Locked <= 0)
			{
				_0024POb._0024uGE(value.ID);
			}
		}
		if (_0024POb._0024SGE() == 0)
		{
			_0024POb._0024vGE(ConfigDataSelfBuildSectHomeStyleInfo.DefaultHomeStyleId);
		}
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectPlaqueStyleInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectPlaqueStyleInfo())
		{
			ConfigDataSelfBuildSectPlaqueStyleInfo value2 = item2.Value;
			if (value2.Locked <= 0)
			{
				_0024POb._0024WGE(value2.ID);
				if (_0024POb._0024VGE() == 0)
				{
					_0024POb._0024XGE(value2.ID);
				}
			}
		}
		m_compMissionBase._0024QIe();
	}

	protected void _0024Tgc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectHomeStyleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectHomeStyleInfo())
		{
			ConfigDataSelfBuildSectHomeStyleInfo value = item.Value;
			if (value.Locked <= 0 && !_0024POb._0024TGE(value.ID))
			{
				_0024POb._0024uGE(value.ID);
			}
		}
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectPlaqueStyleInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectPlaqueStyleInfo())
		{
			ConfigDataSelfBuildSectPlaqueStyleInfo value2 = item2.Value;
			if (value2.Locked <= 0 && !_0024POb._0024wGE(value2.ID))
			{
				_0024POb._0024WGE(value2.ID);
			}
		}
		m_compMissionBase._0024QIe();
	}

	public bool _0024kEe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024HEe(out p2))
		{
			return false;
		}
		ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(p1);
		if (configDataSelfBuildSectHomeStyleInfo == null)
		{
			p2 = 13512;
			return false;
		}
		if (_0024POb._0024SGE() == p1)
		{
			p2 = 13514;
			return false;
		}
		if (!_0024POb._0024TGE(p1))
		{
			p2 = 13513;
			return false;
		}
		if (configDataSelfBuildSectHomeStyleInfo.IsTimeLimited() && !configDataSelfBuildSectHomeStyleInfo.IsTimeValid(m_compBasicCtxBase._0024PUd()))
		{
			p2 = 13538;
			return false;
		}
		return true;
	}

	protected void _0024ugc(int p1)
	{
		_0024POb._0024vGE(p1);
		_0024Ihc();
	}

	protected void _0024Ugc()
	{
		int num = _0024POb._0024SGE();
		if (num > 0)
		{
			ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(num);
			if (configDataSelfBuildSectHomeStyleInfo != null && configDataSelfBuildSectHomeStyleInfo.IsTimeLimited() && !configDataSelfBuildSectHomeStyleInfo.IsTimeValid(m_compBasicCtxBase._0024PUd()))
			{
				_0024ugc(ConfigDataSelfBuildSectHomeStyleInfo.DefaultHomeStyleId);
			}
		}
	}

	public bool _0024KEe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024HEe(out p2))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(p1) == null)
		{
			p2 = 13515;
			return false;
		}
		if (_0024POb._0024VGE() == p1)
		{
			p2 = 13517;
			return false;
		}
		if (!_0024POb._0024wGE(p1))
		{
			p2 = 13516;
			return false;
		}
		return true;
	}

	protected void _0024vgc(int p1)
	{
		_0024POb._0024XGE(p1);
		_0024Ihc();
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.SBSectPlaqueStyleChange));
	}

	public bool _0024lEe(out int p1)
	{
		p1 = 0;
		if (!_0024HEe(out p1))
		{
			return false;
		}
		if (!m_compGameFunBase._0024dVD(GameFunctionType.GameFunctionType_SelfBuildShiTu, out p1))
		{
			return false;
		}
		if (_0024bfe())
		{
			p1 = 13537;
			return false;
		}
		return true;
	}

	public bool _0024LEe(Dictionary<int, int> p1, out int p2)
	{
		p2 = 0;
		if (!_0024lEe(out p2))
		{
			return false;
		}
		if (p1 == null)
		{
			p2 = -33;
			return false;
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectShiFuInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectShiFuInfo())
		{
			num2++;
			if (p1.TryGetValue(item.Key, out var value) && value > 0)
			{
				if (!_0024POb._0024ahE(value))
				{
					p2 = -33;
					return false;
				}
				if (_0024POb._0024qGE(value))
				{
					p2 = -33;
					return false;
				}
				num++;
			}
		}
		if (p1.Count != num2)
		{
			if (_0024POb._0024OGE())
			{
				p2 = 13547;
			}
			else
			{
				p2 = 13507;
			}
			return false;
		}
		if (num != num2)
		{
			if (_0024POb._0024OGE())
			{
				p2 = 13547;
			}
			else
			{
				p2 = 13507;
			}
			return false;
		}
		foreach (KeyValuePair<int, int> item2 in p1)
		{
			if (!_0024POb._0024PGE(item2.Value))
			{
				IStaticActor staticActor = _0024GEe(item2.Value);
				if (staticActor == null)
				{
					p2 = -33;
					return false;
				}
				if (!_0024uEe(staticActor, out var _))
				{
					p2 = 13508;
					return false;
				}
			}
		}
		return true;
	}

	protected IStaticActor _0024Vgc()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectShiFuInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectShiFuInfo())
		{
			if (item.Value.ShiFuType == SBSectShiTuType.SBSectShiTuType_Chief)
			{
				num = _0024POb._0024NGE(item.Key);
				break;
			}
		}
		if (num == 0)
		{
			return null;
		}
		return _0024GEe(num);
	}

	protected bool _0024wgc(Dictionary<int, int> p1)
	{
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (KeyValuePair<int, int> item in p1)
		{
			IStaticActor staticActor = _0024GEe(item.Value);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = _0024TEe();
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo2 = _0024UEe(list);
		if (sBSectCustomizedActorInfo2 == null)
		{
			return false;
		}
		_0024POb._0024rGE(sBSectCustomizedActorInfo2, p1);
		if (sBSectCustomizedActorInfo == null || !sBSectCustomizedActorInfo.Equals(sBSectCustomizedActorInfo2))
		{
			Dictionary<int, int> p2 = new Dictionary<int, int>();
			_0024POb._0024MGE(ref p2);
			foreach (KeyValuePair<int, int> item2 in p2)
			{
				_0024xgc(item2.Value);
				_0024ihc(item2.Value);
			}
		}
		foreach (KeyValuePair<int, int> item3 in p1)
		{
			int value = item3.Value;
			if (_0024POb._0024oGE(value) == SBSectShiTuType.SBSectShiTuType_Chief)
			{
				_0024jhc(value, p2: false);
				break;
			}
		}
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.SBSectSetShiFu);
		m_compPipeBase._0024StD(p3);
		return true;
	}

	public bool _0024mEe(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024lEe(out p3))
		{
			return false;
		}
		if (!_0024POb._0024OGE())
		{
			p3 = 13502;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectTuDiInfo(p1) == null)
		{
			p3 = -33;
			return false;
		}
		if (!_0024sEe(p1))
		{
			p3 = 13510;
			return false;
		}
		if (p2 <= 0)
		{
			if (_0024POb._0024kGE(p1) == 0)
			{
				p3 = 13511;
				return false;
			}
		}
		else
		{
			if (_0024POb._0024kGE(p1) == p2)
			{
				p3 = -33;
				return false;
			}
			if (!_0024POb._0024ahE(p2) || _0024POb._0024PGE(p2))
			{
				p3 = 13509;
				return false;
			}
		}
		return true;
	}

	protected void _0024Wgc(int p1, int p2)
	{
		int num = _0024POb._0024kGE(p1);
		if (num > 0)
		{
			_0024POb._0024LGE(num);
		}
		if (p2 > 0)
		{
			if (_0024POb._0024qGE(p2))
			{
				int p3 = _0024POb._0024KGE(p2);
				_0024POb._0024LGE(p2);
				if (num > 0)
				{
					_0024POb._0024mGE(p3, num);
				}
			}
			_0024POb._0024mGE(p1, p2);
		}
		if (num > 0)
		{
			_0024xgc(num);
			_0024ihc(num);
		}
		if (p2 > 0)
		{
			_0024xgc(p2);
			_0024ihc(p2);
		}
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.SBSectSetTuDi);
		m_compPipeBase._0024StD(p4);
	}

	public bool _0024MEe(int p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		if (!_0024HEe(out p4))
		{
			return false;
		}
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		return staticActor._0024Ond(p3, p2, out p4);
	}

	public bool _0024nEe(int p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		if (!_0024HEe(out p4))
		{
			return false;
		}
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		return staticActor._0024qnd(p3, p2, out p4);
	}

	public bool _0024NEe(int p1, long p2, out int p3)
	{
		p3 = 0;
		if (!_0024HEe(out p3))
		{
			return false;
		}
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p2);
		if (instanceBagItem == null)
		{
			p3 = 3504;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId) == null)
		{
			p3 = 3504;
			return false;
		}
		if (!staticActor._0024EMd(instanceBagItem, out p3))
		{
			return false;
		}
		if (!m_compBagBase._0024ziD(p2))
		{
			p3 = 3502;
			return false;
		}
		return true;
	}

	public bool _0024oEe(int p1, CharacterEquipType p2, out int p3)
	{
		p3 = 0;
		if (!_0024HEe(out p3))
		{
			return false;
		}
		if (_0024GEe(p1) == null)
		{
			p3 = 3200;
			return false;
		}
		return _0024Zgc(p1, p2, out p3);
	}

	public bool _0024OEe(int p1, long p2, int p3, out int p4)
	{
		p4 = 0;
		if (!_0024HEe(out p4))
		{
			return false;
		}
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(p2);
		if (soulItemInfo == null)
		{
			p4 = 3003;
			return false;
		}
		if (!staticActor._0024gNd(soulItemInfo, p3, out p4))
		{
			return false;
		}
		if (!staticActor._0024FNd(soulItemInfo, p3, out p4))
		{
			return false;
		}
		long num = staticActor._0024INd(p3);
		if (p2 == num)
		{
			p4 = 3715;
			return false;
		}
		return true;
	}

	public bool _0024pEe(int p1, long p2, out int p3)
	{
		p3 = 0;
		if (!_0024HEe(out p3))
		{
			return false;
		}
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024hNd(p2, out p3))
		{
			return false;
		}
		return true;
	}

	public int _0024PEe()
	{
		return _0024POb._0024SGE();
	}

	public IEnumerable<int> _0024qEe()
	{
		return _0024POb._0024tGE();
	}

	public int _0024QEe()
	{
		return _0024POb._0024VGE();
	}

	public IEnumerable<int> _0024rEe()
	{
		return _0024POb._0024yGE();
	}

	public bool _0024REe(ref Dictionary<int, int> p1)
	{
		_0024POb._0024MGE(ref p1);
		return true;
	}

	public bool _0024sEe(int p1)
	{
		ConfigDataSelfBuildSectTuDiInfo configDataSelfBuildSectTuDiInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectTuDiInfo(p1);
		if (configDataSelfBuildSectTuDiInfo == null || (configDataSelfBuildSectTuDiInfo.ShiFuType != SBSectShiTuType.SBSectShiTuType_FirstDisciple && configDataSelfBuildSectTuDiInfo.ShiFuType != SBSectShiTuType.SBSectShiTuType_SecondDisciple))
		{
			return false;
		}
		if (configDataSelfBuildSectTuDiInfo.ReputationLevel <= 0)
		{
			return true;
		}
		return _0024Dfe() >= configDataSelfBuildSectTuDiInfo.ReputationLevel;
	}

	public bool _0024SEe(ref Dictionary<int, int> p1)
	{
		_0024POb._0024nGE(ref p1);
		return true;
	}

	public bool _0024tEe()
	{
		return _0024POb._0024OGE();
	}

	public SBSectCustomizedActorInfo _0024TEe()
	{
		return _0024POb._0024sGE();
	}

	public bool _0024uEe(IStaticActor p1, out int p2)
	{
		p2 = 0;
		if (!_0024HEe(out p2))
		{
			return false;
		}
		if (p1 == null)
		{
			p2 = 1026;
			return false;
		}
		int p3 = p1._0024IJC();
		if (_0024POb._0024qGE(p3))
		{
			p2 = 13508;
			return false;
		}
		return SelfBuildActorHelper._0024Vic(p1, out p2);
	}

	public SBSectCustomizedActorInfo _0024UEe(List<IStaticActor> p1)
	{
		return SelfBuildActorHelper._0024wic(p1);
	}

	protected void _0024xgc(int p1)
	{
		if (p1 <= 0)
		{
			return;
		}
		SBSectCharacterInfo sBSectCharacterInfo = _0024POb._0024bhE(p1);
		if (sBSectCharacterInfo == null)
		{
			return;
		}
		m_sbsectActorCache.Remove(p1);
		IStaticActor staticActor = _0024Rgc(p1, null);
		SBSectCharacterInfo sBSectCharacterInfo2 = SBSectCharacterInfo._0024pLb(p1);
		bool flag = false;
		if (sBSectCharacterInfo.SelectedActiveSkillIds.Count > 0)
		{
			foreach (int selectedActiveSkillId in sBSectCharacterInfo.SelectedActiveSkillIds)
			{
				if (staticActor._0024Ond(p1: true, selectedActiveSkillId, out var _))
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
				if (staticActor._0024Ond(p1: false, selectedPassiveSkillId, out var _))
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
				InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(value);
				int p4;
				if (instanceBagItem == null)
				{
					list.Add(value);
					flag = true;
				}
				else if (staticActor._0024EMd(instanceBagItem, out p4))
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
				SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(num);
				int p5;
				if (soulItemInfo == null)
				{
					list2.Add(num);
					flag = true;
				}
				else if (!staticActor._0024gNd(soulItemInfo, i, out p5))
				{
					list2.Add(num);
					flag = true;
				}
				else if (!staticActor._0024FNd(soulItemInfo, i, out p5))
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
				_0024pOb.set_Item(item, 0);
				_0024OrB("[SBSect] FixCharacterCustomizedActorInfo charId:{0} scrollid:{1} removed from character", p1, item);
			}
		}
		if (list2.Count > 0)
		{
			foreach (long item2 in list2)
			{
				_0024OOb.set_Item(item2, 0);
				_0024OrB("[SBSect] FixCharacterCustomizedActorInfo charId:{0} soulid:{1} removed from character", p1, item2);
			}
		}
		_0024POb._0024BhE(sBSectCharacterInfo2);
	}

	protected bool _0024Xgc(int p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024pnd(p3, p2, out p4))
		{
			return false;
		}
		_0024NGc(staticActor);
		return true;
	}

	protected bool _0024ygc(int p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024Qnd(p3, p2, out p4))
		{
			return false;
		}
		_0024NGc(staticActor);
		return true;
	}

	protected bool _0024Ygc(int p1, long p2, out int p3)
	{
		p3 = 0;
		InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p2);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		int num = _0024mGc(p2);
		if (num > 0)
		{
			if (!_0024Zgc(num, configDataEnchantmentScrollInfo.Equip, out p3))
			{
				return false;
			}
			_0024aGc(num, configDataEnchantmentScrollInfo.Equip);
		}
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor._0024GMd(configDataEnchantmentScrollInfo.Equip) != null)
		{
			if (!_0024Zgc(p1, configDataEnchantmentScrollInfo.Equip, out p3))
			{
				return false;
			}
			_0024aGc(p1, configDataEnchantmentScrollInfo.Equip);
		}
		staticActor._0024fMd(instanceBagItem);
		_0024nGc(p2, p1);
		if (num > 0)
		{
			_0024oGc(num);
		}
		_0024NGc(staticActor);
		return true;
	}

	protected void _0024zgc(int p1, CharacterEquipType p2)
	{
		_0024aGc(p1, p2);
		_0024oGc(p1);
	}

	private bool _0024Zgc(int p1, CharacterEquipType p2, out int p3)
	{
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024kMd(p2, out p3))
		{
			return false;
		}
		return true;
	}

	private void _0024aGc(int p1, CharacterEquipType p2)
	{
		IStaticActor staticActor = _0024GEe(p1);
		long scrollInstanceId = staticActor._0024FMd(p2).ScrollInstanceId;
		staticActor._0024KMd(p2);
		_0024MGc(scrollInstanceId);
	}

	protected bool _0024AGc(int p1, long p2, int p3, out int p4)
	{
		p4 = 0;
		IStaticActor staticActor = _0024GEe(p1);
		int num = _0024KGc(p2);
		if (num > 0 && !_0024BGc(num, p2, out p4))
		{
			return false;
		}
		long num2 = staticActor._0024INd(p3);
		if (num2 != 0L && num2 != long.MinValue && num2 != long.MaxValue && !_0024cGc(p1, num2, out p4))
		{
			return false;
		}
		if (num > 0 && !_0024cGc(num, p2, out p4))
		{
			return false;
		}
		SoulItemInfo p5 = m_compBagBase._0024LiD<SoulItemInfo>(p2);
		if (!staticActor._0024GNd(p5, p3, out p4))
		{
			return false;
		}
		_0024lGc(p2, p1);
		if (num > 0)
		{
			_0024oGc(num);
		}
		_0024NGc(staticActor);
		return true;
	}

	protected bool _0024bGc(int p1, long p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024GEe(p1);
		if (!staticActor._0024HNd(p2, out p3))
		{
			return false;
		}
		_0024LGc(p2);
		_0024NGc(staticActor);
		return true;
	}

	private bool _0024BGc(int p1, long p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024hNd(p2, out p3))
		{
			return false;
		}
		return true;
	}

	private bool _0024cGc(int p1, long p2, out int p3)
	{
		p3 = 0;
		if (!_0024BGc(p1, p2, out p3))
		{
			return false;
		}
		if (!_0024GEe(p1)._0024HNd(p2, out p3))
		{
			return false;
		}
		_0024LGc(p2);
		return true;
	}

	public bool _0024ZEe(out int p1, out bool p2)
	{
		p1 = 0;
		p2 = false;
		if (!_0024iEe(out p1))
		{
			return false;
		}
		if (!_0024wEe())
		{
			p1 = 13525;
			return false;
		}
		if (!_0024POb._0024fhE())
		{
			p1 = 13506;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p1 = 8946;
			return false;
		}
		if (!_0024POb._0024EhE())
		{
			p1 = 13518;
			return false;
		}
		if (_0024YGc())
		{
			p1 = 13529;
			return false;
		}
		if (m_compBasicCtxBase._0024PUd() <= _0024POb._0024ohE())
		{
			p1 = 13527;
			return false;
		}
		if (_0024bfe())
		{
			p1 = 13532;
			return false;
		}
		if (_0024POb._0024LhE() <= 0)
		{
			p1 = 13526;
			return false;
		}
		SBSectSeasonInfo sBSectSeasonInfo = _0024POb._0024lhE();
		if (sBSectSeasonInfo.FirstMatch)
		{
			p2 = true;
		}
		if (sBSectSeasonInfo.ForceReachMatchRobotNum > 0)
		{
			p2 = true;
		}
		if (sBSectSeasonInfo.ForceBattleFailRobotNum > 0)
		{
			p2 = true;
		}
		return true;
	}

	public bool _0024afe(ulong p1, out int p2)
	{
		p2 = 0;
		if (!_0024iEe(out p2))
		{
			return false;
		}
		if (!_0024wEe())
		{
			p2 = 13525;
			return false;
		}
		if (!_0024POb._0024fhE())
		{
			p2 = 13506;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		if (!_0024YGc())
		{
			p2 = 13528;
			return false;
		}
		if (_0024POb._0024fHE().InstanceId != p1)
		{
			p2 = 13534;
			return false;
		}
		return true;
	}

	protected void _0024CGc(ulong p1, bool p2)
	{
		if (p2)
		{
			try
			{
				_0024POb._0024mhE(-1);
				_0024POb._0024PhE();
				SBSectChallengeInfo sBSectChallengeInfo = _0024POb._0024fHE();
				if (sBSectChallengeInfo.DefenderInfo.PlayerInfo.IsRobot)
				{
					_0024POb._0024qhE();
				}
				else
				{
					_0024POb._0024QhE(sBSectChallengeInfo.DefenderInfo.PlayerInfo.UserId);
				}
				_0024POb._0024phE(0, DateTime.MinValue);
				DateTime p3 = TimeCaculate.CopyDateTimeToSecond(m_compBasicCtxBase._0024PUd());
				_0024oMe(p3);
				return;
			}
			catch (Exception ex)
			{
				_0024qrB("[SBSect] ConfirmBattleMatchBase exception:{0}", ex);
				return;
			}
		}
		string p4 = _0024Chc();
		_0024EMe();
		int p5 = _0024zEe();
		m_operateLog.OutputSBSectBattleMatchRefusal(p5, p4);
	}

	protected void _0024dGc()
	{
		string p = _0024Chc();
		_0024EMe();
		int p2 = _0024zEe();
		m_operateLog.OutputSBSectBattleMatchTimeout(p2, p);
	}

	protected int _0024DGc()
	{
		int p = _0024POb._0024OhE();
		return _0024eGc(ref p);
	}

	protected virtual void _0024EMe()
	{
		int p = _0024POb._0024OhE();
		int num = _0024eGc(ref p);
		DateTime dateTime = m_compBasicCtxBase._0024PUd().AddSeconds(num);
		_0024POb._0024phE(p, dateTime);
		_0024POb._0024gHE();
		_0024OrB("[SBSect] battle confirm refused, giveupnum:{0} coolDownEnd:{1}", p, dateTime);
	}

	private int _0024eGc(ref int p1)
	{
		int p2 = p1 + 1;
		ConfigDataSBSectMatchPunishInfo configDataSBSectMatchPunishInfo = ConfigDataLoader.Instance.GetConfigDataSBSectMatchPunishInfo(p2);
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
				_0024qrB("[SBSect] SBSectMatchRulesHelper - GetMatchCancelPunish, not config any SBSectMatchPunishInfo");
				return 0;
			}
		}
		p1 = configDataSBSectMatchPunishInfo.ID;
		return configDataSBSectMatchPunishInfo.MatchCoolDown;
	}

	public bool _0024Afe(ulong p1, out int p2, out SBSectChallengeReportInfo p3)
	{
		p2 = 0;
		p3 = null;
		if (!_0024ZEe(out p2, out var _))
		{
			return false;
		}
		p3 = _0024khc(p1);
		if (p3 == null)
		{
			p2 = 13670;
			return false;
		}
		if (!p3._0024bmb(m_compBasicCtxBase._0024qkD()))
		{
			p2 = 13671;
			return false;
		}
		return true;
	}

	public virtual bool _0024bfe()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024POb._0024fHE();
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

	public DateTime _0024Bfe()
	{
		return _0024POb._0024ohE();
	}

	public int _0024cfe()
	{
		return _0024POb._0024LhE();
	}

	public IEnumerable<IStaticActor> _0024fMe()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024POb._0024IGE())
		{
			return list;
		}
		m_sbsectActorCache.Clear();
		foreach (SBSectCharacterInfo item in _0024POb._0024ZGE())
		{
			IStaticActor staticActor = _0024GEe(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public void _0024FMe(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(p1) != null && !_0024POb._0024TGE(p1))
		{
			_0024POb._0024uGE(p1);
		}
	}

	public void _0024gMe(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(p1) != null && !_0024POb._0024wGE(p1))
		{
			_0024POb._0024WGE(p1);
		}
	}

	public bool _0024GMe(out int p1)
	{
		if (!m_compGameFunBase._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSect, out p1))
		{
			return false;
		}
		if (!SelfBuildSectSeasonHelper._0024uLb(m_compBasicCtxBase._0024PUd()))
		{
			p1 = 13504;
			return false;
		}
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024oOb;
	}

	public virtual void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
			if (p1 is GameEventDefault gameEventDefault)
			{
				_0024HGc(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.ItemRemove:
			if (p1 is ObjectGameEvent objectGameEvent)
			{
				int num = objectGameEvent._0024HHb<int>(0);
				int num2 = objectGameEvent._0024HHb<int>(1);
				long num3 = objectGameEvent._0024HHb<long>(2);
				if (num > 0 && num2 == 1 && num3 > 0)
				{
					_0024iGc(num3, num2, num);
				}
			}
			break;
		case GameEventIdDefine.CharacterBattlePowerUp:
			if (p1 is GameEventDefault gameEventDefault3)
			{
				_0024fGc(gameEventDefault3.m_p1);
				_0024gGc(gameEventDefault3.m_p1);
				_0024GGc(gameEventDefault3.m_p1, p2: true);
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (p1 is GameEventDefault gameEventDefault2)
			{
				_0024EGc(gameEventDefault2.m_p1, gameEventDefault2.m_p2, gameEventDefault2.m_p3 == 1);
			}
			break;
		case GameEventIdDefine.CompleteMission:
			if (p1 is GameEventDefault)
			{
				_0024Zhc();
			}
			break;
		}
	}

	protected void _0024EGc(int p1, int p2, bool p3)
	{
		if (_0024HEe(out var _) && _0024FGc(p1, p2))
		{
			_0024fGc(p1);
		}
	}

	protected void _0024fGc(int p1)
	{
		if (!_0024HEe(out var _) || !_0024POb._0024OGE() || !_0024POb._0024PGE(p1))
		{
			return;
		}
		m_sbsectActorCache.Clear();
		List<IStaticActor> list = new List<IStaticActor>();
		Dictionary<int, int> p3 = new Dictionary<int, int>();
		_0024POb._0024nGE(ref p3);
		foreach (KeyValuePair<int, int> item in p3)
		{
			int value = item.Value;
			IStaticActor staticActor = _0024GEe(value);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = _0024UEe(list);
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo2 = _0024POb._0024sGE();
		if (sBSectCustomizedActorInfo == null || (sBSectCustomizedActorInfo2 != null && sBSectCustomizedActorInfo2.Equals(sBSectCustomizedActorInfo)))
		{
			m_sbsectActorCache.Clear();
			return;
		}
		_0024POb._0024RGE(sBSectCustomizedActorInfo);
		Dictionary<int, int> p4 = new Dictionary<int, int>();
		_0024POb._0024MGE(ref p4);
		foreach (KeyValuePair<int, int> item2 in p4)
		{
			_0024xgc(item2.Value);
			_0024ihc(item2.Value);
		}
		m_sbsectActorCache.Clear();
	}

	protected bool _0024FGc(int p1, int p2)
	{
		if (ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(p1, p2) == null && !ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p2))
		{
			return false;
		}
		m_sbsectActorCache.Remove(p1);
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor == null)
		{
			return false;
		}
		bool flag = false;
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(p2);
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			bool p3 = false;
			if (staticActor._0024knd(innerForceArcaneSkillPreSkill, out p3))
			{
				int p4 = 0;
				if (staticActor._0024qnd(p3, innerForceArcaneSkillPreSkill, out p4) && staticActor._0024Qnd(p3, innerForceArcaneSkillPreSkill, out p4))
				{
					flag = true;
				}
			}
			bool p5 = false;
			if (staticActor._0024knd(p2, out p5))
			{
				int p6 = 0;
				if (staticActor._0024Ond(p5, p2, out p6) && staticActor._0024pnd(p5, p2, out p6))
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
			_0024NGc(staticActor);
		}
		m_sbsectActorCache.Remove(p1);
		return true;
	}

	protected void _0024gGc(int p1)
	{
		if (_0024POb._0024zhE(p1) != -1)
		{
			m_sbsectActorCache.Remove(p1);
			_0024ihc(p1);
			m_sbsectActorCache.Remove(p1);
		}
	}

	protected void _0024GGc(int p1, bool p2)
	{
		if (_0024POb._0024AHE() != null)
		{
			m_sbsectActorCache.Remove(p1);
			_0024jhc(p1, p2);
			m_sbsectActorCache.Remove(p1);
		}
	}

	protected void _0024hGc()
	{
		_0024ohc();
		_0024oHc();
		_0024Khc();
		m_compMissionBase._0024QIe();
	}

	protected void _0024HGc(int p1)
	{
		if (!_0024HEe(out var _))
		{
			return;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		if (staticActor != null && !_0024POb._0024ahE(p1))
		{
			CharInstanceInfo p3 = staticActor._0024OMD();
			SBSectCharacterInfo sBSectCharacterInfo = _0024IGc(p3);
			if (sBSectCharacterInfo != null)
			{
				_0024POb._0024AhE(sBSectCharacterInfo);
				_0024kGc(sBSectCharacterInfo);
			}
			m_sbsectActorCache.Remove(p1);
		}
	}

	protected void _0024iGc(long p1, int p2, int p3)
	{
		if (!_0024POb._0024IGE())
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3);
		if (configDataItemInfo == null || (configDataItemInfo.ItemType != ItemType.ItemType_Soul && configDataItemInfo.ItemType != ItemType.ItemType_EnchantmentScroll))
		{
			return;
		}
		_0024OrB("[SelfBuildSect] OnSoulOrScrollRemovedNotify recv a removed notification. type:{0} instanceId:{1}", configDataItemInfo.ItemType, p1);
		if (configDataItemInfo.ItemType == ItemType.ItemType_Soul)
		{
			int num = _0024KGc(p1);
			if (num > 0)
			{
				_0024OrB("[SelfBuildSect] OnSoulOrScrollRemovedNotify SoulInstanceId:{0} is removed from charId:{1}", p1, num);
				_0024POb._0024chE(num, p1);
				_0024LGc(p1);
				m_sbsectActorCache.Remove(num);
			}
		}
		else
		{
			int num2 = _0024mGc(p1);
			if (num2 > 0)
			{
				_0024OrB("[SelfBuildSect] OnSoulOrScrollRemovedNotify ScrollInstanceId:{0} is removed from charId:{1}", p1, num2);
				_0024POb._0024ChE(num2, p1);
				_0024LGc(p1);
				m_sbsectActorCache.Remove(num2);
			}
		}
	}

	protected SBSectCharacterInfo _0024IGc(CharInstanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SBSectCharacterInfo sBSectCharacterInfo = new SBSectCharacterInfo();
		sBSectCharacterInfo.CharId = p1.m_charId;
		if (p1.m_selectedSkillIds.Count > 0)
		{
			sBSectCharacterInfo.SelectedActiveSkillIds.AddRange(p1.m_selectedSkillIds);
		}
		if (p1.m_selectedPassiveSkillIds.Count > 0)
		{
			sBSectCharacterInfo.SelectedPassiveSkillIds.AddRange(p1.m_selectedPassiveSkillIds);
		}
		if (p1.m_weapon != null)
		{
			for (int i = 0; i < sBSectCharacterInfo.SoulStoneInstanceIds.Length; i++)
			{
				if (i < p1.m_weapon.SoulItemInfos.Length && p1.m_weapon.SoulItemInfos[i] != null)
				{
					sBSectCharacterInfo.SoulStoneInstanceIds[i] = p1.m_weapon.SoulItemInfos[i].InstanceId;
				}
			}
		}
		foreach (CharacterEquipInstanceInfo equip in p1.m_equips)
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

	protected SBSectCharacterInfo _0024jGc(IStaticActor p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CharInstanceInfo p2 = p1._0024OMD();
		return _0024IGc(p2);
	}

	protected void _0024JGc()
	{
		_0024OOb.Clear();
		_0024pOb.Clear();
		foreach (SBSectCharacterInfo item in _0024POb._0024ZGE())
		{
			_0024kGc(item);
		}
	}

	private void _0024kGc(SBSectCharacterInfo p1)
	{
		for (int i = 0; i < p1.SoulStoneInstanceIds.Length; i++)
		{
			long num = p1.SoulStoneInstanceIds[i];
			if (num > 0)
			{
				if (m_compBagBase._0024LiD<SoulItemInfo>(num) == null)
				{
					_0024POb._0024dhE(p1.CharId, 0L, i);
				}
				else if (_0024OOb.ContainsKey(num))
				{
					_0024POb._0024dhE(p1.CharId, 0L, i);
				}
				else
				{
					_0024OOb.set_Item(num, p1.CharId);
				}
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> item in p1._0024qLb())
		{
			long value = item.Value;
			if (value > 0)
			{
				if (m_compBagBase._0024LiD<InstanceBagItem>(value) == null)
				{
					_0024POb._0024DhE(p1.CharId, item.Key, 0L);
				}
				else if (_0024pOb.ContainsKey(value))
				{
					_0024POb._0024DhE(p1.CharId, item.Key, 0L);
				}
				else
				{
					_0024pOb.set_Item(value, p1.CharId);
				}
			}
		}
	}

	protected int _0024KGc(long p1)
	{
		int value = 0;
		if (!_0024OOb.TryGetValue(p1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024lGc(long p1, int p2)
	{
		_0024OOb.set_Item(p1, p2);
	}

	protected void _0024LGc(long p1)
	{
		if (_0024OOb.TryGetValue(p1, out var _))
		{
			_0024OOb.Remove(p1);
		}
	}

	protected int _0024mGc(long p1)
	{
		int value = 0;
		if (!_0024pOb.TryGetValue(p1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024MGc(long p1)
	{
		if (_0024pOb.TryGetValue(p1, out var _))
		{
			_0024pOb.Remove(p1);
		}
	}

	protected void _0024nGc(long p1, int p2)
	{
		_0024pOb.set_Item(p1, p2);
	}

	protected void _0024NGc(IStaticActor p1)
	{
		if (p1 != null)
		{
			SBSectCharacterInfo sBSectCharacterInfo = _0024jGc(p1);
			if (sBSectCharacterInfo != null)
			{
				_0024POb._0024BhE(sBSectCharacterInfo);
				_0024ihc(sBSectCharacterInfo.CharId);
				_0024jhc(sBSectCharacterInfo.CharId, p2: true);
			}
		}
	}

	protected void _0024oGc(int p1)
	{
		IStaticActor staticActor = _0024GEe(p1);
		if (staticActor != null)
		{
			_0024NGc(staticActor);
		}
	}

	private IEnumerable<BattleType> _0024hMe()
	{
		yield return BattleType.BattleType_SelfBuildSect;
		yield return BattleType.BattleType_SelfBuildSect_DefenceTest;
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hMe
		return this._0024hMe();
	}

	private bool _0024HMe(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HMe
		return this._0024HMe(p1, out p2);
	}

	private IEnumerable<int> _0024iMe(BattleType p1)
	{
		if (p1 == BattleType.BattleType_SelfBuildSect)
		{
			SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
			if (sBSectChallengeInfo != null)
			{
				return sBSectChallengeInfo.DeadCharIds;
			}
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iMe
		return this._0024iMe(p1);
	}

	private BattleBase _0024IMe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		int p3 = m_compBattleBase._0024KKd(1);
		List<SBSectDefenceOrganInfo> list = null;
		SBSectCityDefenceInfo sBSectCityDefenceInfo = null;
		switch (p1)
		{
		case BattleType.BattleType_SelfBuildSect:
			sBSectCityDefenceInfo = _0024dhc(p3);
			break;
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			sBSectCityDefenceInfo = _0024POb._0024BHE(p3);
			break;
		}
		if (sBSectCityDefenceInfo != null)
		{
			list = new List<SBSectDefenceOrganInfo>();
			foreach (SBSectDefenceOrganInfo organInfo in sBSectCityDefenceInfo.OrganInfos)
			{
				list.Add(organInfo._0024VLb());
			}
		}
		return new Battle4SeflBuildSect(list, p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IMe
		return this._0024IMe(p1, p2);
	}

	private void _0024jMe(BattleType p1)
	{
		_0024bhc();
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jMe
		this._0024jMe(p1);
	}

	private void _0024JMe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JMe
		this._0024JMe(p1, out p2);
	}

	private BattleCamp _0024kMe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kMe
		return this._0024kMe(p1);
	}

	private bool _0024KMe(BattleType p1)
	{
		return true;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KMe
		return this._0024KMe(p1);
	}

	private bool _0024lMe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		int p4 = m_compBattleBase._0024KKd(2);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p4);
		if (configDataBattleSceneInfo == null)
		{
			p3 = -101;
			return false;
		}
		int p5 = m_compBattleBase._0024Ild(p4);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024GND(configDataBattleSceneInfo.AttackStaticActorPoolId, p5);
		if (staticActorPool == null)
		{
			p3 = 13663;
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo.Item item in p2)
		{
			IStaticActor staticActor = staticActorPool._0024tQd(item.m_charIntanceInfo.m_charId);
			if (staticActor == null)
			{
				p3 = 13664;
				return false;
			}
			CharInstanceInfo charInstanceInfo = staticActor._0024OMD();
			if (!charInstanceInfo.Equals(item.m_charIntanceInfo))
			{
				_0024PrB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtxBase._0024qkD(), charInstanceInfo.m_charId);
				p3 = 1048;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lMe
		return this._0024lMe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024LMe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LMe
		this._0024LMe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024mMe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mMe
		this._0024mMe(p1, ref p2, ref p3, p4);
	}

	private void _0024MMe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		int p5 = m_compBattleBase._0024KKd(1);
		SBSectCityDefenceInfo p6 = null;
		switch (p1)
		{
		case BattleType.BattleType_SelfBuildSect:
			p6 = _0024dhc(p5);
			break;
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			p6 = _0024POb._0024BHE(p5);
			break;
		}
		_0024FHc(p6, ref p4);
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MMe
		this._0024MMe(p1, p2, ref p3, ref p4);
	}

	private void _0024nMe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		int num = m_compBattleBase._0024KKd(1);
		SBSectCityDefenceInfo p5 = null;
		switch (p1)
		{
		case BattleType.BattleType_SelfBuildSect:
			p5 = _0024dhc(num);
			break;
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			p5 = _0024POb._0024BHE(num);
			break;
		}
		_0024Ehc(p5, ref p4);
		_0024fhc(p5, ref p3, ref p4);
		if (num == 1)
		{
			IEnumerable<SBSectCityDefenceInfo> p6 = null;
			switch (p1)
			{
			case BattleType.BattleType_SelfBuildSect:
				p6 = _0024Dhc(num);
				break;
			case BattleType.BattleType_SelfBuildSect_DefenceTest:
				p6 = _0024ehc(num);
				break;
			}
			_0024Fhc(p6, ref p3, ref p4);
		}
		_0024fHc(p5, ref p3, ref p4);
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nMe
		this._0024nMe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024NMe(BattleType p1)
	{
		int num = m_compBattleBase._0024KKd(1);
		if (num == 1)
		{
			IEnumerable<SBSectCityDefenceInfo> p2 = null;
			switch (p1)
			{
			case BattleType.BattleType_SelfBuildSect:
				p2 = _0024Dhc(num);
				break;
			case BattleType.BattleType_SelfBuildSect_DefenceTest:
				p2 = _0024ehc(num);
				break;
			}
			return _0024ghc(p2);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NMe
		return this._0024NMe(p1);
	}

	public int _0024gfe(int p1)
	{
		return _0024POb._0024XhE(p1);
	}

	public bool _0024Gfe(out int p1)
	{
		if (!_0024IEe(out p1))
		{
			return false;
		}
		int p2 = _0024POb._0024GhE();
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(p2) == null)
		{
			p1 = 13503;
			return false;
		}
		if (!_0024VEe())
		{
			p1 = 13601;
			return false;
		}
		if (_0024POb._0024yhE())
		{
			p1 = 13602;
			return false;
		}
		return true;
	}

	public int _0024hfe(int p1)
	{
		return _0024POb._0024zhE(p1);
	}

	public bool _0024Hfe(SBSectCityDefenceSimpleInfo p1, out int p2)
	{
		if (!_0024HEe(out p2))
		{
			return false;
		}
		if (!_0024WEe())
		{
			p2 = 13504;
			return false;
		}
		if (!_0024POb._0024EhE())
		{
			p2 = 13518;
			return false;
		}
		if (p1 == null)
		{
			p2 = -33;
			return false;
		}
		int id = p1.Id;
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(id);
		if (configDataSelfBuildSectCityInfo == null)
		{
			p2 = 13603;
			return false;
		}
		int num = _0024gfe(id);
		if (num == -1)
		{
			p2 = 13603;
			return false;
		}
		ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(id, num);
		if (cityLevelInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (p1.Strategy != 0 && cityLevelInfo.GetStrategyInfo(p1.Strategy) == null)
		{
			p2 = 13604;
			return false;
		}
		HashSet<int> p3 = new HashSet<int>();
		if (!_0024vGc(p1.CharSimpleInfos, p3, cityLevelInfo, configDataSelfBuildSectCityInfo, out p2))
		{
			return false;
		}
		if (!_0024VGc(p1.OrganSimpleInfos, p3, cityLevelInfo, configDataSelfBuildSectCityInfo, out p2))
		{
			return false;
		}
		return true;
	}

	public SBSectChallengeInfo _0024ife()
	{
		return _0024POb._0024fHE();
	}

	public bool _0024Ife(int p1, out int p2)
	{
		if (!_0024iEe(out p2))
		{
			return false;
		}
		SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
		if (sBSectChallengeInfo == null)
		{
			p2 = 13614;
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			p2 = 13615;
			return false;
		}
		if (sBSectChallengeInfo.Status != SBSectChallengeStatus.Challenging || sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024PUd())
		{
			p2 = 13616;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectMaxBattleTimes);
		if (sBSectChallengeInfo.BattleTimes >= configDataConfigableConstInt)
		{
			p2 = 13627;
			return false;
		}
		if (sBSectChallengeInfo.CityChallengeInfos.TryGetValue(p1, out var value) && value.Status == SBSectCityChallengeStatus.Win)
		{
			p2 = 13628;
			return false;
		}
		SBSectDefenceInfo defenderInfo = sBSectChallengeInfo.DefenderInfo;
		if (defenderInfo == null)
		{
			p2 = 13618;
			return false;
		}
		if (!defenderInfo.CityDefenceInfos.ContainsKey(p1))
		{
			p2 = 13619;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1) == null)
		{
			p2 = -111;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024jfe(out int p1)
	{
		if (!_0024iEe(out p1))
		{
			return false;
		}
		SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
		if (sBSectChallengeInfo == null)
		{
			p1 = 13614;
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			p1 = 13615;
			return false;
		}
		if (sBSectChallengeInfo.Status != SBSectChallengeStatus.Challenging || sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024PUd())
		{
			p1 = 13616;
			return false;
		}
		return true;
	}

	public void _0024vee(SBSectChallengeReportInfo p1)
	{
		m_reports.set_Item(p1.Id, p1);
		_0024POb._0024LHE(p1.Id, p1.EndTime);
		if (!p1.IsWin)
		{
			return;
		}
		if (p1.AttackPlayer.UserId == m_compBasicCtxBase._0024qkD())
		{
			GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.SBSectChallengeSuccess);
			m_compPipeBase._0024StD(p2);
			if (p1.ChangeForce < 3)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			if (p1.CityReports != null)
			{
				foreach (SBSectChallengeReportCityInfo cityReport in p1.CityReports)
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
				GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.SBSectOnlyWinMainCityAnd3Star);
				m_compPipeBase._0024StD(p3);
			}
			if (!flag & flag2)
			{
				GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.SBSectOnlyWinLittleCityAnd3Star);
				m_compPipeBase._0024StD(p4);
			}
		}
		else if (p1.DefencePlayer.UserId == m_compBasicCtxBase._0024qkD())
		{
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.SBSectDefendSuccess, 1);
			objectGameEvent._0024iHb(0, p1);
			m_compPipeBase._0024StD(objectGameEvent);
		}
	}

	public bool _0024Jfe(int p1, out int p2)
	{
		if (!_0024iEe(out p2))
		{
			return false;
		}
		SBSectDefenceInfo sBSectDefenceInfo = _0024POb._0024AHE();
		if (sBSectDefenceInfo == null)
		{
			p2 = 13618;
			return false;
		}
		if (!sBSectDefenceInfo.CityDefenceInfos.ContainsKey(p1))
		{
			p2 = 13619;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1) == null)
		{
			p2 = -111;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024kfe(int p1, out int p2)
	{
		p2 = 0;
		if (m_compBattleBase._0024kKd() != BattleType.BattleType_SelfBuildSect_DefenceTest)
		{
			p2 = 13534;
			return false;
		}
		if (m_compBattleBase._0024KKd(1) != p1)
		{
			p2 = 13534;
			return false;
		}
		return true;
	}

	protected void _0024OGc()
	{
		_0024POb._0024YhE();
	}

	protected void _0024pGc(SBSectCityDefenceSimpleInfo p1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024xGc(p1);
		if (sBSectCityDefenceInfo != null)
		{
			if (_0024POb._0024AHE() == null)
			{
				SBSectDefencePlayerInfo p2 = _0024wGc();
				_0024POb._0024bHE(p2);
			}
			SBSectCityDefenceInfo p3 = _0024POb._0024BHE(p1.Id);
			_0024POb._0024cHE(sBSectCityDefenceInfo);
			_0024yGc(p3);
			_0024XGc(sBSectCityDefenceInfo);
			_0024GHc(sBSectCityDefenceInfo.Id);
			GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.SBSectDefendEmbattle, p1.Id);
			m_compPipeBase._0024StD(p4);
		}
	}

	protected void _0024PGc(int p1)
	{
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1);
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024dhc(p1);
		m_compBattleBase._0024LKd(BattleType.BattleType_SelfBuildSect, _0024zEe(), p1, configDataSelfBuildSectCityInfo.BattleSceneId, sBSectCityDefenceInfo.Strategy);
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.SBSectChallenge);
		m_compPipeBase._0024StD(p2);
	}

	protected void _0024qGc(int p1, SBSectAttackCityBattleResult p2, List<int> p3, List<int> p4, BattleRecord p5, BattleStatisticsInfo p6, List<int> p7)
	{
		bool flag = false;
		int p8 = _0024QGc(p1, p7);
		_0024sGc(p1, p7);
		if (p2 != null)
		{
			flag = p2.IsWin;
			if (!p2.IsTimeout)
			{
				_0024cBD(p1, flag, p3: false, p2.AddMorale, p2.AddReputation, p2.GetReputation, p2.BattleReportId, p3, p4, p2.Rewards);
				_0024chc(p1, p7, out var p9, out var p10);
				Dictionary<int, int> p11 = new Dictionary<int, int>();
				_0024POb._0024MGE(ref p11);
				SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
				string p12 = _0024Chc();
				int p13 = _0024zEe();
				bool p14 = sBSectChallengeInfo.FromRevengeId != 0;
				SBSectCityDefenceInfo p15 = _0024dhc(p1);
				SBSectHuanShouPrefabInstance p16 = null;
				PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = p5.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtxBase._0024qkD());
				if (playerTeamBattleFormationInfo != null && playerTeamBattleFormationInfo.m_huanShouItem != null)
				{
					p16 = _0024uMe(playerTeamBattleFormationInfo.m_huanShouItem.m_prefabIndex);
				}
				m_operateLog.OutputSBSectCityChallengeFinish(p13, flag, p12, p14, p15, p5, p6, p9, p10, p2.GetReputation, sBSectChallengeInfo.GetTotalReputation, p2.Rewards, p3, p11, p16);
			}
		}
		m_compBattleBase._0024rKd();
		if (flag)
		{
			m_compBattleBase._0024Eld(BattleType.BattleType_SelfBuildSect, p5, p6);
		}
		if (flag)
		{
			_0024SGc(p1, p8, p3, p4, p5);
		}
	}

	private int _0024QGc(int p1, List<int> p2)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024dhc(p1);
		if (sBSectCityDefenceInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (SBSectDefenceCharInfo charInfo in sBSectCityDefenceInfo.CharInfos)
		{
			if (charInfo.InstanceInfo != null && (p2 == null || !p2.Contains(charInfo.InstanceInfo.m_charId)))
			{
				num++;
			}
		}
		return num;
	}

	protected void _0024rGc(int p1)
	{
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1);
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024POb._0024BHE(p1);
		m_compBattleBase._0024LKd(BattleType.BattleType_SelfBuildSect_DefenceTest, _0024zEe(), p1, configDataSelfBuildSectCityInfo.BattleSceneId, sBSectCityDefenceInfo.Strategy);
	}

	protected void _0024RGc(int p1)
	{
		m_compBattleBase._0024rKd();
	}

	private void _0024sGc(int p1, List<int> p2)
	{
		if (p2 == null)
		{
			return;
		}
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024dhc(p1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (SBSectDefenceCharInfo charInfo in sBSectCityDefenceInfo.CharInfos)
		{
			if (charInfo.InstanceInfo != null && p2.Contains(charInfo.InstanceInfo.m_charId))
			{
				num++;
			}
		}
		if (num > 0)
		{
			GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.SBSectKillCharAccum, num);
			m_compPipeBase._0024StD(p3);
		}
		int num2 = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num3 = 0;
		int num4 = 0;
		foreach (SBSectDefenceOrganInfo organInfo in sBSectCityDefenceInfo.OrganInfos)
		{
			ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024dmb(organInfo.Id, organInfo.Level);
			if (configDataSelfBuildSectOrganLevelInfo != null && configDataSelfBuildSectOrganLevelInfo.CharacterId != 0 && p2.Contains(configDataSelfBuildSectOrganLevelInfo.CharacterId))
			{
				num2++;
				switch (organInfo._0024wLb().Type)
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
			GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.SBSectKillOrganAccum, num2);
			m_compPipeBase._0024StD(p4);
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.SBSectKillSpecialOrgan, item.Key, item.Value);
			m_compPipeBase._0024StD(p5);
		}
		if (num3 > 0)
		{
			GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.SBSectKillBuilding, num3);
			m_compPipeBase._0024StD(p6);
		}
		if (num4 > 0)
		{
			GameEventDefault p7 = new GameEventDefault(GameEventIdDefine.SBSectKillTrap, num4);
			m_compPipeBase._0024StD(p7);
		}
	}

	private void _0024SGc(int p1, int p2, List<int> p3, List<int> p4, BattleRecord p5)
	{
		GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.SBSectBattleSuccess);
		m_compPipeBase._0024StD(p6);
		if (p2 > 0)
		{
			GameEventDefault p7 = new GameEventDefault(GameEventIdDefine.SBSectWinWithEnemyAlive, p2);
			m_compPipeBase._0024StD(p7);
		}
		if (p2 == 0)
		{
			if (p1 == 1)
			{
				if (p3 != null && p3.Count == 3)
				{
					GameEventDefault p8 = new GameEventDefault(GameEventIdDefine.SBSectKillAllAndMainCity3Star);
					m_compPipeBase._0024StD(p8);
				}
			}
			else
			{
				GameEventDefault p9 = new GameEventDefault(GameEventIdDefine.SBSectKillAllAndWinLittleCity);
				m_compPipeBase._0024StD(p9);
			}
		}
		if (p5 != null && !p5.m_fightCmdList.Exists((FightCmd fightCmd) => fightCmd.m_cmdType == FightCmdType.SummonHuanShou))
		{
			GameEventDefault p10 = new GameEventDefault(GameEventIdDefine.SBSectWinWithoutHuanShou);
			m_compPipeBase._0024StD(p10);
		}
		if (p4 == null || p4.Count == 0)
		{
			GameEventDefault p11 = new GameEventDefault(GameEventIdDefine.SBSectWinAndAllCharacterAlive);
			m_compPipeBase._0024StD(p11);
		}
	}

	private void _0024tGc()
	{
		foreach (int item in ConfigDataSelfBuildSectCityInfo.GetInitUnlockCity())
		{
			_0024TGc(item);
		}
	}

	private void _0024TGc(int p1)
	{
		if (_0024POb._0024whE(p1))
		{
			_0024uGc(p1);
			int p2 = _0024zEe();
			int p3 = _0024Dfe();
			m_operateLog.OutputSBSectCityInfo(p2, p3, p1, 1);
		}
	}

	private void _0024uGc(int p1)
	{
		if (p1 != 1)
		{
			if (_0024POb._0024AHE() == null)
			{
				SBSectDefencePlayerInfo p2 = _0024wGc();
				_0024POb._0024bHE(p2);
			}
			SBSectCityDefenceInfo p3 = _0024WGc(p1);
			_0024POb._0024cHE(p3);
		}
	}

	private void _0024UGc(int p1)
	{
		_0024POb._0024WhE(p1);
		int num = _0024POb._0024XhE(p1);
		_0024POb._0024CHE(p1, num, p3: true);
		int p2 = _0024zEe();
		int p3 = _0024Dfe();
		m_operateLog.OutputSBSectCityInfo(p2, p3, p1, num);
	}

	private bool _0024vGc(List<SBSectDefenceCharSimpleInfo> p1, HashSet<int> p2, ConfigDataSelfBuildSectCityLevelInfo p3, ConfigDataSelfBuildSectCityInfo p4, out int p5)
	{
		if (p1.Count == 0)
		{
			p5 = 13605;
			return false;
		}
		if (p1.Count > p3.MaxActor)
		{
			p5 = 13606;
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p4.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			p5 = -111;
			return false;
		}
		int p6 = m_compBattleBase._0024jld(configDataBattleSceneInfo);
		if (m_compCharacterBase._0024GND(configDataBattleSceneInfo.DefendStaticActorPoolId, p6) == null)
		{
			p5 = 13663;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		int cityId = p3.CityId;
		foreach (SBSectDefenceCharSimpleInfo item in p1)
		{
			int charId = item.CharId;
			if (_0024GEe(charId) == null)
			{
				p5 = 3200;
				return false;
			}
			if (!hashSet.Add(charId))
			{
				p5 = 13607;
				return false;
			}
			int num = _0024POb._0024zhE(charId);
			if (num != -1 && num != cityId)
			{
				p5 = 13608;
				return false;
			}
			int num2 = Grid2D._0024nFb(item.Position);
			if (!p4.HasDefendFormationGrid(num2))
			{
				p5 = 13611;
				return false;
			}
			if (!p2.Add(num2))
			{
				p5 = 13612;
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataSBSectActorAiTacticInfo(item.AiTacticId) == null)
			{
				p5 = 13622;
				return false;
			}
		}
		p5 = 0;
		return true;
	}

	private bool _0024VGc(List<SBSectDefenceOrganSimpleInfo> p1, HashSet<int> p2, ConfigDataSelfBuildSectCityLevelInfo p3, ConfigDataSelfBuildSectCityInfo p4, out int p5)
	{
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, HashSet<int>> dictionary2 = new Dictionary<int, HashSet<int>>();
		foreach (SBSectDefenceOrganSimpleInfo item in p1)
		{
			int id = item.Id;
			if (_0024Ree(id) == null)
			{
				p5 = 13556;
				return false;
			}
			ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(id);
			if (configDataSelfBuildSectOrganInfo == null)
			{
				p5 = -111;
				return false;
			}
			num += configDataSelfBuildSectOrganInfo.Cost;
			if (num > p3.MaxOrganCost)
			{
				p5 = 13609;
				return false;
			}
			int battleSceneId = p4.BattleSceneId;
			foreach (SBSectBattleGrid item2 in _0024DHc(battleSceneId, id, item.Position))
			{
				int num2 = Grid2D._0024MFb(item2._0024PfC(), item2._0024qfC());
				if (!p4.HasDefendFormationGrid(num2))
				{
					p5 = 13611;
					return false;
				}
				if (!p2.Add(num2))
				{
					p5 = 13612;
					return false;
				}
				if (dictionary2.TryGetValue(num2, out var value) && value.Contains((int)configDataSelfBuildSectOrganInfo.Type))
				{
					p5 = 13613;
					return false;
				}
			}
			foreach (SBSectBattleGridRepelInfo item3 in _0024eHc(battleSceneId, id, item.Position))
			{
				SBSectBattleGrid pos = item3.Pos;
				int key = Grid2D._0024MFb(pos._0024PfC(), pos._0024qfC());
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
			if (item4.Value > _0024Qee(item4.Key))
			{
				p5 = 13610;
				return false;
			}
		}
		p5 = 0;
		return true;
	}

	private SBSectDefencePlayerInfo _0024wGc()
	{
		SBSectDefencePlayerInfo sBSectDefencePlayerInfo = new SBSectDefencePlayerInfo();
		sBSectDefencePlayerInfo.UserId = m_compBasicCtxBase._0024qkD();
		sBSectDefencePlayerInfo.IsRobot = false;
		IStaticActor staticActor = _0024Vgc();
		if (staticActor != null)
		{
			sBSectDefencePlayerInfo.ChiefId = staticActor._0024IJC();
			sBSectDefencePlayerInfo.ChiefSkinId = staticActor._0024JJC();
		}
		sBSectDefencePlayerInfo.HomeStyleId = _0024POb._0024SGE();
		sBSectDefencePlayerInfo.PlaqueStyleId = _0024POb._0024VGE();
		sBSectDefencePlayerInfo.Force = _0024POb._0024HhE();
		return sBSectDefencePlayerInfo;
	}

	private SBSectCityDefenceInfo _0024WGc(int p1)
	{
		return new SBSectCityDefenceInfo
		{
			Id = p1,
			Level = _0024POb._0024XhE(p1),
			Strategy = 0,
			BattleAssistId = 0
		};
	}

	private SBSectCityDefenceInfo _0024xGc(SBSectCityDefenceSimpleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SBSectCityDefenceInfo sBSectCityDefenceInfo = new SBSectCityDefenceInfo();
		sBSectCityDefenceInfo.Id = p1.Id;
		sBSectCityDefenceInfo.Level = _0024POb._0024XhE(p1.Id);
		sBSectCityDefenceInfo.Strategy = p1.Strategy;
		sBSectCityDefenceInfo.BattleAssistId = p1.BattleAssistId;
		foreach (SBSectDefenceCharSimpleInfo charSimpleInfo in p1.CharSimpleInfos)
		{
			IStaticActor staticActor = _0024GEe(charSimpleInfo.CharId);
			SBSectDefenceCharInfo item = new SBSectDefenceCharInfo
			{
				InstanceInfo = staticActor._0024OMD(),
				Position = charSimpleInfo.Position,
				ActionValue = charSimpleInfo.ActionValue,
				AiTacticId = charSimpleInfo.AiTacticId
			};
			sBSectCityDefenceInfo.CharInfos.Add(item);
		}
		foreach (SBSectDefenceOrganSimpleInfo organSimpleInfo in p1.OrganSimpleInfos)
		{
			SBSectOrganInfo sBSectOrganInfo = _0024Ree(organSimpleInfo.Id);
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

	private void _0024XGc(SBSectCityDefenceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		int id = p1.Id;
		foreach (SBSectDefenceCharInfo charInfo in p1.CharInfos)
		{
			if (charInfo.InstanceInfo != null)
			{
				_0024POb._0024ZhE(charInfo.InstanceInfo.m_charId, id);
			}
		}
	}

	private void _0024yGc(SBSectCityDefenceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (SBSectDefenceCharInfo charInfo in p1.CharInfos)
		{
			if (charInfo.InstanceInfo != null)
			{
				_0024POb._0024aHE(charInfo.InstanceInfo.m_charId);
			}
		}
	}

	private bool _0024YGc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024POb._0024fHE();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			return m_compBasicCtxBase._0024PUd() < sBSectChallengeInfo.StatusTimeoutTime;
		}
		return false;
	}

	private bool _0024zGc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024POb._0024fHE();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			return sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024PUd();
		}
		return false;
	}

	protected void _0024ZGc(SetChallengeEndType p1, bool p2 = false)
	{
		_0024OrB("SetChallengeEnd type:{0} cancel:{1}", p1, p2);
		_0024POb._0024GHE();
	}

	protected virtual void _0024oMe(DateTime p1)
	{
		DateTime p2 = p1;
		ConfigableConstId p3 = ConfigableConstId.ConfigableConstId_SBSectBattleChallengeTime;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		if (configDataConfigableConstInt > 0)
		{
			p2 = p2.AddMinutes(configDataConfigableConstInt);
		}
		_0024POb._0024hHE(p2, _0024yEe());
	}

	protected virtual void _0024cBD(int p1, bool p2, bool p3, int p4, int p5, int p6, ulong p7, List<int> p8, List<int> p9, List<BagItem> p10)
	{
		if (p6 > 0)
		{
			m_compBasicCtxBase._0024gJD(CurrencyType.CurrencyType_SBSectReputation, p6, GameFunctionType.GameFunctionType_SelfBuildSect);
		}
		_0024POb._0024IHE(p1, p5, p8);
		bool flag = true;
		foreach (int item in _0024ahc(p1))
		{
			if (!_0024POb._0024HHE(p1, item))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			_0024POb._0024iHE(p1, SBSectCityChallengeStatus.Win);
		}
		_0024POb._0024jHE(p4, p6, p9, p10);
	}

	private IEnumerable<int> _0024ahc(int p1)
	{
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1);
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

	protected bool _0024Ahc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		ConfigableConstId p = ConfigableConstId.ConfigableConstId_SBSectMaxMoraleForForceSettle;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
		if (sBSectChallengeInfo.GetTotalMorale >= configDataConfigableConstInt)
		{
			return true;
		}
		p = ConfigableConstId.ConfigableConstId_SBSectMaxBattleTimes;
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
		if (sBSectChallengeInfo.BattleTimes >= configDataConfigableConstInt2)
		{
			return true;
		}
		return false;
	}

	private void _0024bhc()
	{
		int num = m_compBattleBase._0024KKd(0);
		if (num == _0024zEe() && _0024iEe(out var _))
		{
			SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
			if (sBSectChallengeInfo != null && sBSectChallengeInfo.Status == SBSectChallengeStatus.Challenging && !(sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024PUd()))
			{
				int p2 = m_compBattleBase._0024KKd(1);
				_0024cBD(p2, p2: false, p3: true, 0, 0, 0, 0uL, null, null, null);
				string p3 = _0024Chc();
				bool p4 = sBSectChallengeInfo.FromRevengeId != 0;
				SBSectCityDefenceInfo p5 = _0024dhc(p2);
				m_operateLog.OutputSBSectCityChallengeFinish(num, p2: false, p3, p4, p5, null, null, 0, 0, 0, sBSectChallengeInfo.GetTotalReputation, null, null, null, null);
			}
		}
	}

	protected int _0024Bhc(bool p1)
	{
		ConfigableConstId p2 = (p1 ? ConfigableConstId.ConfigableConstId_SBSectBattleWinReputation : ConfigableConstId.ConfigableConstId_SBSectBattleFailReputation);
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
	}

	protected void _0024chc(int p1, List<int> p2, out int p3, out int p4)
	{
		p3 = 0;
		p4 = 0;
		if (p2 == null || p2.Count == 0)
		{
			return;
		}
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024dhc(p1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		ConfigableConstId p5 = ConfigableConstId.ConfigableConstId_SBSectKillCharReputation;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p5);
		if (configDataConfigableConstInt > 0)
		{
			foreach (SBSectDefenceCharInfo charInfo in sBSectCityDefenceInfo.CharInfos)
			{
				if (charInfo.InstanceInfo != null && p2.Contains(charInfo.InstanceInfo.m_charId))
				{
					p3 += configDataConfigableConstInt;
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
			ConfigDataSelfBuildSectOrganLevelInfo confOrganLvInfo = SelfBuildSectHelper._0024dmb(organInfo.Id, organInfo.Level);
			if (confOrganLvInfo != null && confOrganLvInfo.CharacterId != 0 && confOrganLvInfo.KillReputation != 0)
			{
				int num = Enumerable.Count(p2, (int num2) => num2 == confOrganLvInfo.CharacterId);
				if (num != 0)
				{
					p4 += num * confOrganLvInfo.KillReputation;
				}
			}
		}
	}

	protected string _0024Chc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.DefenderInfo != null && sBSectChallengeInfo.DefenderInfo.PlayerInfo != null)
		{
			return sBSectChallengeInfo.DefenderInfo.PlayerInfo.UserId;
		}
		return null;
	}

	protected SBSectCityDefenceInfo _0024dhc(int p1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
		if (sBSectChallengeInfo == null || sBSectChallengeInfo.DefenderInfo == null)
		{
			return null;
		}
		sBSectChallengeInfo.DefenderInfo.CityDefenceInfos.TryGetValue(p1, out var value);
		return value;
	}

	private IEnumerable<SBSectCityDefenceInfo> _0024Dhc(int p1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
		if (sBSectChallengeInfo == null || sBSectChallengeInfo.DefenderInfo == null)
		{
			yield break;
		}
		foreach (SBSectCityDefenceInfo value2 in sBSectChallengeInfo.DefenderInfo.CityDefenceInfos.Values)
		{
			if (value2.Id != p1 && (!sBSectChallengeInfo.CityChallengeInfos.TryGetValue(value2.Id, out var value) || value.Status != SBSectCityChallengeStatus.Win))
			{
				yield return value2;
			}
		}
	}

	private IEnumerable<SBSectCityDefenceInfo> _0024ehc(int p1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024POb._0024AHE();
		if (sBSectDefenceInfo == null)
		{
			yield break;
		}
		foreach (SBSectCityDefenceInfo value in sBSectDefenceInfo.CityDefenceInfos.Values)
		{
			if (value.Id != p1)
			{
				yield return value;
			}
		}
	}

	private void _0024Ehc(SBSectCityDefenceInfo p1, ref List<int> p2)
	{
		if (p1 != null && p1.BattleAssistId > 0)
		{
			p2.Add(p1.BattleAssistId);
		}
	}

	private void _0024fhc(SBSectCityDefenceInfo p1, ref List<int> p2, ref List<int> p3)
	{
		if (p1 == null || p1.Strategy == 0)
		{
			return;
		}
		ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(p1.Id, p1.Level);
		if (cityLevelInfo == null)
		{
			return;
		}
		AssistTargetInfo strategyInfo = cityLevelInfo.GetStrategyInfo(p1.Strategy);
		if (strategyInfo != null)
		{
			switch (strategyInfo.Target)
			{
			case AssistEffectTarget.AssistEffectTarget_Self:
				p3.Add(strategyInfo.AssistId);
				break;
			case AssistEffectTarget.AssistEffectTarget_Enemy:
				p2.Add(strategyInfo.AssistId);
				break;
			case AssistEffectTarget.AssistEffectTarget_Both:
				p2.Add(strategyInfo.AssistId);
				p3.Add(strategyInfo.AssistId);
				break;
			}
		}
	}

	private void _0024Fhc(IEnumerable<SBSectCityDefenceInfo> p1, ref List<int> p2, ref List<int> p3)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (SBSectCityDefenceInfo item in p1)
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
					p3.Add(item2.AssistId);
					break;
				case AssistEffectTarget.AssistEffectTarget_Enemy:
					p2.Add(item2.AssistId);
					break;
				case AssistEffectTarget.AssistEffectTarget_Both:
					p2.Add(item2.AssistId);
					p3.Add(item2.AssistId);
					break;
				}
			}
		}
	}

	private IEnumerable<int> _0024ghc(IEnumerable<SBSectCityDefenceInfo> p1)
	{
		if (p1 == null)
		{
			yield break;
		}
		foreach (SBSectCityDefenceInfo item in p1)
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

	protected List<PlayerTeamBattleFormationInfo.Item> _0024Ghc(int p1)
	{
		SBSectCityDefenceInfo p2 = _0024dhc(p1);
		return _0024Hhc(p2);
	}

	protected List<PlayerTeamBattleFormationInfo.Item> _0024hhc(int p1)
	{
		SBSectCityDefenceInfo p2 = _0024POb._0024BHE(p1);
		return _0024Hhc(p2);
	}

	protected List<PlayerTeamBattleFormationInfo.Item> _0024Hhc(SBSectCityDefenceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		List<PlayerTeamBattleFormationInfo.Item> list = new List<PlayerTeamBattleFormationInfo.Item>();
		if (p1.CharInfos.Count == 0)
		{
			return list;
		}
		foreach (SBSectDefenceCharInfo charInfo in p1.CharInfos)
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

	protected void _0024ihc(int p1)
	{
		int num = _0024POb._0024zhE(p1);
		if (num != -1)
		{
			IStaticActor staticActor = _0024GEe(p1);
			if (staticActor != null)
			{
				CharInstanceInfo p2 = staticActor._0024OMD();
				_0024POb._0024dHE(num, p2);
				_0024OrB("[SBSect] UpdateDefenceCharInstanceInfo cityId:{0} charId:{1}", num, p1);
			}
		}
	}

	protected void _0024Ihc()
	{
		if (_0024POb._0024AHE() != null)
		{
			_0024POb._0024eHE(_0024POb._0024SGE(), _0024POb._0024VGE());
			_0024OrB("[SBSect] UpdateMyDefenceHomeAndPlauqe homeStyleId:{0} plaqueStyleId:{1}", _0024POb._0024SGE(), _0024POb._0024VGE());
		}
	}

	protected void _0024jhc(int p1, bool p2)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024POb._0024AHE();
		if (sBSectDefenceInfo != null && (!p2 || (sBSectDefenceInfo.PlayerInfo.ChiefId != 0 && sBSectDefenceInfo.PlayerInfo.ChiefId == p1)))
		{
			IStaticActor staticActor = _0024GEe(p1);
			if (staticActor != null)
			{
				_0024POb._0024EHE(staticActor);
				_0024OrB("[SBSect] UpdateMyDefenceChiefInfo chielId:{0}", p1);
			}
		}
	}

	protected void _0024Jhc()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024POb._0024fHE();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.FromRevengeId != 0)
		{
			_0024OMe(sBSectChallengeInfo.FromRevengeId);
		}
	}

	protected virtual void _0024OMe(ulong p1)
	{
		SBSectChallengeReportInfo sBSectChallengeReportInfo = _0024khc(p1);
		if (sBSectChallengeReportInfo != null)
		{
			sBSectChallengeReportInfo.IsRevenged = true;
		}
	}

	protected virtual Dictionary<ulong, SBSectChallengeReportInfo> _0024pMe()
	{
		return m_reports;
	}

	protected SBSectChallengeReportInfo _0024khc(ulong p1)
	{
		SBSectChallengeReportInfo value = null;
		if (_0024pMe().TryGetValue(p1, out value))
		{
			return value;
		}
		return null;
	}

	public bool _0024Vee(ulong p1, ulong p2, int p3, out int p4)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSect, out p4))
		{
			return false;
		}
		SBSectChallengeReportInfo sBSectChallengeReportInfo = _0024khc(p1);
		if (sBSectChallengeReportInfo == null)
		{
			p4 = 13670;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectCityReportDailySharedLimit);
		if (_0024Xee() >= configDataConfigableConstInt)
		{
			p4 = 13672;
			return false;
		}
		if (sBSectChallengeReportInfo.CityReports.Find((SBSectChallengeReportCityInfo sBSectChallengeReportCityInfo) => sBSectChallengeReportCityInfo.BattleReportId == p2) == null)
		{
			p4 = 13673;
			return false;
		}
		if (p3 == 0 && !m_compGuildBase._0024szD())
		{
			p4 = 6105;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024wee(ulong p1, ulong p2, out SBSectChallengeReportInfo p3, out SBSectChallengeReportCityInfo p4)
	{
		p3 = null;
		p4 = null;
		p3 = _0024khc(p1);
		if (p3 == null)
		{
			return false;
		}
		p4 = p3.CityReports.Find((SBSectChallengeReportCityInfo sBSectChallengeReportCityInfo) => sBSectChallengeReportCityInfo.BattleReportId == p2);
		if (p4 == null)
		{
			return false;
		}
		return true;
	}

	public void _0024Wee(ulong p1, ulong p2)
	{
		int num = _0024Xee();
		_0024POb._0024mHE(num + 1);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024xee()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024POb._0024lhE();
		if (sBSectSeasonInfo == null)
		{
			yield break;
		}
		Dictionary<ulong, SBSectChallengeReportInfo> dictionary = _0024pMe();
		foreach (ulong reportId in sBSectSeasonInfo.ReportIds)
		{
			SBSectChallengeReportInfo value = null;
			if (dictionary.TryGetValue(reportId, out value))
			{
				yield return value;
			}
		}
	}

	public int _0024Xee()
	{
		return _0024POb._0024lhE()?.ReportTodaySharedNum ?? 0;
	}

	private void _0024Khc()
	{
		_0024POb._0024mHE(0);
	}

	public void _0024PMe(int p1)
	{
		_0024TGc(p1);
	}

	public bool _0024qMe(int p1, int p2, out int p3)
	{
		if (ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(p1, p2) == null)
		{
			p3 = -33;
			return false;
		}
		if (_0024gfe(p1) == -1)
		{
			p3 = 13603;
			return false;
		}
		_0024POb._0024xhE(p1, p2);
		_0024POb._0024CHE(p1, p2, p3: false);
		p3 = 0;
		return true;
	}

	public bool _0024QMe(int p1, out int p2)
	{
		if (!_0024iEe(out p2))
		{
			return false;
		}
		SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
		if (sBSectChallengeInfo == null)
		{
			p2 = 13614;
			return false;
		}
		if (sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			p2 = 13615;
			return false;
		}
		if (sBSectChallengeInfo.Status != SBSectChallengeStatus.Challenging || sBSectChallengeInfo.StatusTimeoutTime <= m_compBasicCtxBase._0024PUd())
		{
			p2 = 13616;
			return false;
		}
		_0024POb._0024JHE(p1);
		return true;
	}

	protected virtual void _0024rMe()
	{
		_0024lhc();
		_0024Lhc();
		_0024mhc();
	}

	protected void _0024lhc()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouDailyPrayTime);
		if (configDataConfigableConstInt > 0)
		{
			_0024POb._0024yHE(configDataConfigableConstInt);
		}
		else
		{
			_0024POb._0024yHE(0);
		}
	}

	protected void _0024Lhc()
	{
		int p = _0024POb._0024jhE();
		List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(p);
		if (seasonAllHuanShouResourcePoint == null || seasonAllHuanShouResourcePoint.Count == 0)
		{
			return;
		}
		foreach (ConfigDataSBSectHuanShouResourcePointInfo item in seasonAllHuanShouResourcePoint)
		{
			if (item.UnlockSectLevel == 0)
			{
				ConfigDataSelfBuildSectSeasonInfo configDataSelfBuildSectSeasonInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(p);
				if (configDataSelfBuildSectSeasonInfo != null)
				{
					_0024POb._0024xHE(item.ID, configDataSelfBuildSectSeasonInfo.StartDate);
				}
			}
		}
	}

	protected void _0024mhc()
	{
		int num = _0024Xhc();
		m_prefabInstanceSlots.Clear();
		for (int i = 0; i < num; i++)
		{
			m_prefabInstanceSlots.Add(null);
		}
		Dictionary<int, SBSectHuanShouPrefabInfo> dictionary = _0024POb._0024MHE();
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, SBSectHuanShouPrefabInfo> item in dictionary)
		{
			m_prefabInstanceSlots.set_Item(item.Key, new SBSectHuanShouPrefabInstance(item.Value, this));
		}
	}

	public SBSectHuanShouCrystalInstance _0024yee(long p1)
	{
		if (m_crystalInstanceDict.TryGetValue(p1, out var value))
		{
			return value;
		}
		SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo = m_compBagBase._0024LiD<SBSectHuanShouCrystalItemInfo>(p1);
		if (sBSectHuanShouCrystalItemInfo == null)
		{
			return null;
		}
		value = new SBSectHuanShouCrystalInstance(sBSectHuanShouCrystalItemInfo, this);
		value._0024Cic((SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo2) =>
		{
			if (sBSectHuanShouCrystalItemInfo2 == null)
			{
				return;
			}
			m_compBagBase._0024EID(sBSectHuanShouCrystalItemInfo2);
			foreach (SBSectHuanShouPrefabInstance prefabInstanceSlot in m_prefabInstanceSlots)
			{
				if (prefabInstanceSlot != null)
				{
					SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024vMe(prefabInstanceSlot._0024FNe());
					if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(sBSectHuanShouCrystalItemInfo2.InstanceId))
					{
						prefabInstanceSlot._0024lic();
					}
				}
			}
		});
		m_crystalInstanceDict.set_Item(p1, value);
		return value;
	}

	public bool _0024Yee(int p1)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p1);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			return false;
		}
		_0024POb._0024jhE();
		if (_0024Dfe() < configDataSBSectHuanShouBaseInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public bool _0024zee(int p1)
	{
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(p1);
		if (configDataSBSectHuanShouCrystalPlateInfo == null)
		{
			return false;
		}
		int num = _0024POb._0024jhE();
		if (configDataSBSectHuanShouCrystalPlateInfo.SeasonId != num)
		{
			return false;
		}
		if (_0024Dfe() < configDataSBSectHuanShouCrystalPlateInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public bool _0024Zee(long p1, List<ItemInfo> p2, out int p3)
	{
		p3 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			p3 = 13571;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = sBSectHuanShouCrystalInstance._0024Une();
		if (sBSectHuanShouCrystalInstance._0024Vne() >= configDataSBSectHuanShouCrystalInfo.GetMaxLevel(sBSectHuanShouCrystalInstance._0024wne()))
		{
			p3 = 13573;
			return false;
		}
		foreach (ItemInfo item in p2)
		{
			if (item.Count > SelfBuildHelper4HuanShou.s_HuanShouCrystalStrengthenMaxUseItemCount)
			{
				p3 = 13574;
				return false;
			}
			if (item.ItemType != ItemType.ItemType_Item)
			{
				p3 = 13574;
				return false;
			}
			ConfigDataSBSectHuanShouCrystalStrengthenExpInfo configDataSBSectHuanShouCrystalStrengthenExpInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalStrengthenExpInfo(item.ItemId);
			if (configDataSBSectHuanShouCrystalStrengthenExpInfo == null || configDataSBSectHuanShouCrystalStrengthenExpInfo.Exp <= 0)
			{
				p3 = 13574;
				return false;
			}
			if (!m_compBagBase._0024YiD(item.ItemType, item.ItemId, item.Count))
			{
				p3 = 3002;
				return false;
			}
		}
		return true;
	}

	public bool _0024aEe(long p1, out int p2)
	{
		p2 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance == null || sBSectHuanShouCrystalInstance._0024Une() == null)
		{
			p2 = 13571;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo commonConfByEvolveTimes = ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(sBSectHuanShouCrystalInstance._0024wne() + 1);
		if (commonConfByEvolveTimes == null)
		{
			p2 = 13583;
			return false;
		}
		if (commonConfByEvolveTimes.UnlockSectLevel != 0 && _0024Dfe() < commonConfByEvolveTimes.UnlockSectLevel)
		{
			p2 = 13600;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionInfo evolutionDataByEvolveTimes = sBSectHuanShouCrystalInstance._0024Une().GetEvolutionDataByEvolveTimes(sBSectHuanShouCrystalInstance._0024wne() + 1);
		if (evolutionDataByEvolveTimes == null)
		{
			p2 = 13583;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024Vne() < commonConfByEvolveTimes.NeedLevel)
		{
			p2 = 13576;
			return false;
		}
		foreach (ItemInfo item in evolutionDataByEvolveTimes.NeedItem)
		{
			if (!m_compBagBase._0024viD(item))
			{
				if (item.ItemType == ItemType.ItemType_Currency)
				{
					p2 = 2007;
				}
				else
				{
					p2 = 3002;
				}
				break;
			}
		}
		return true;
	}

	public bool _0024Mhc(long p1, List<int> p2, out int p3)
	{
		p3 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance == null || sBSectHuanShouCrystalInstance._0024Une() == null)
		{
			p3 = 13571;
			return false;
		}
		if (p2.Distinct().Count() != p2.Count)
		{
			p3 = 13577;
			return false;
		}
		List<int> list = sBSectHuanShouCrystalInstance._0024Xne();
		Dictionary<SBSectHuanShouCrystalTermGroupType, int> dictionary = new Dictionary<SBSectHuanShouCrystalTermGroupType, int>();
		foreach (int item in p2)
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item);
			if (configDataSBSectHuanShouCrystalTermInfo == null)
			{
				p3 = 13572;
				return false;
			}
			if (configDataSBSectHuanShouCrystalTermInfo.SpecificCrystalType != sBSectHuanShouCrystalInstance._0024Une().Type)
			{
				p3 = 13578;
				return false;
			}
			if (list.Contains(item))
			{
				p3 = 13577;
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
		ConfigDataSBSectHuanShouCrystalEvolutionInfo evolutionDataByEvolveTimes = sBSectHuanShouCrystalInstance._0024Une().GetEvolutionDataByEvolveTimes(sBSectHuanShouCrystalInstance._0024wne() + 1);
		if (dictionary.Count != evolutionDataByEvolveTimes.RemoveAbility.Count)
		{
			p3 = 13578;
			return false;
		}
		foreach (RemoveTermInfo item2 in evolutionDataByEvolveTimes.RemoveAbility)
		{
			if (!dictionary.ContainsKey(item2.TermGroup))
			{
				p3 = 13578;
				return false;
			}
			if (dictionary.get_Item(item2.TermGroup) != item2.Count)
			{
				p3 = 13578;
				return false;
			}
		}
		return true;
	}

	public bool _0024AEe(long p1, int p2, out int p3)
	{
		p3 = 0;
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			p3 = 13571;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalReforgeEvolveReq);
		if (configDataConfigableConstInt != 0 && sBSectHuanShouCrystalInstance._0024wne() < configDataConfigableConstInt)
		{
			p3 = 13665;
			return false;
		}
		if (p2 < SelfBuildHelper4HuanShou.s_HuanShouCrystalTermIdxMin || p2 > SelfBuildHelper4HuanShou.s_HuanShouCrystalTermIdxMax)
		{
			p3 = 13579;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalTermSlotInfo configDataSBSectHuanShouCrystalTermSlotInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermSlotInfo(p2);
		if (configDataSBSectHuanShouCrystalTermSlotInfo == null)
		{
			p3 = 13572;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024zne() != null)
		{
			p3 = 13580;
			return false;
		}
		if (!sBSectHuanShouCrystalInstance._0024Zne(p2))
		{
			p3 = 13581;
			return false;
		}
		if (!m_compBagBase._0024UiD(configDataSBSectHuanShouCrystalTermSlotInfo.ReforgeCost))
		{
			p3 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024bEe(long p1, out int p2)
	{
		p2 = 0;
		if (!_0024POb._0024EhE() || !_0024WEe())
		{
			p2 = 13504;
			return false;
		}
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			p2 = 13571;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024zne() == null)
		{
			p2 = 13582;
			return false;
		}
		return true;
	}

	public bool _0024cEe(long p1, out int p2)
	{
		p2 = 0;
		if (!_0024POb._0024EhE() || !_0024WEe())
		{
			p2 = 13504;
			return false;
		}
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			p2 = 13571;
			return false;
		}
		if (sBSectHuanShouCrystalInstance._0024aNe().IsLocked)
		{
			p2 = 3010;
			return false;
		}
		return true;
	}

	public bool _0024BEe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024POb._0024EhE() || !_0024WEe())
		{
			p2 = 13504;
			return false;
		}
		ConfigDataSBSectHuanShouCrystalComposeInfo configDataSBSectHuanShouCrystalComposeInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalComposeInfo(p1);
		if (configDataSBSectHuanShouCrystalComposeInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (_0024POb._0024THE(p1))
		{
			p2 = 13624;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalFragId);
		BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_Item, configDataConfigableConstInt);
		if (bagItem == null || bagItem.m_count < configDataSBSectHuanShouCrystalComposeInfo.FragmentCount)
		{
			p2 = 13625;
			return false;
		}
		return true;
	}

	public List<SBSectHuanShouCrystalPlanInfo> _0024CEe()
	{
		List<SBSectHuanShouCrystalPlanInfo> list = new List<SBSectHuanShouCrystalPlanInfo>();
		int num = _0024Yhc();
		for (int i = 0; i < num; i++)
		{
			list.Add(_0024POb._0024NHE(i));
		}
		return list;
	}

	public List<SBSectHuanShouPrefabInstance> _0024dEe()
	{
		return m_prefabInstanceSlots;
	}

	public List<KeyValuePair<int, int>> _0024DEe(int p1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024vMe(p1);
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
			SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024UMe(slotCrystalId);
			if (sBSectHuanShouCrystalInstance == null)
			{
				continue;
			}
			foreach (SBSectHuanShouCrystalTermInfo item in sBSectHuanShouCrystalInstance._0024Yne())
			{
				if (item == null || !sBSectHuanShouCrystalInstance._0024Zne(item.SlotIdx))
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

	public bool _0024eEe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024Whc(p1))
		{
			p2 = 13584;
			return false;
		}
		SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(p1);
		if (sBSectHuanShouPrefabInstance == null || !sBSectHuanShouPrefabInstance._0024Mic())
		{
			p2 = 13584;
			return false;
		}
		if (sBSectHuanShouPrefabInstance._0024iNe())
		{
			p2 = 13585;
			return false;
		}
		return true;
	}

	public bool _0024EEe(int p1, out int p2)
	{
		p2 = 0;
		if (p1 < 0 || p1 >= SelfBuildHelper4HuanShou.s_HuanShouSnapshotMaxSlot)
		{
			p2 = 13586;
			return false;
		}
		SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = _0024POb._0024wHE(p1);
		int num = _0024POb._0024jhE();
		if (sBSectHuanShouSnapshotInfo != null && sBSectHuanShouSnapshotInfo.SavedSeason == num)
		{
			p2 = 13585;
			return false;
		}
		return true;
	}

	public bool _0024fEe(int p1)
	{
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(p1);
		if (configDataSBSectHuanShouResourcePointInfo == null)
		{
			return false;
		}
		int num = _0024POb._0024jhE();
		if (configDataSBSectHuanShouResourcePointInfo.SeasonId != num)
		{
			return false;
		}
		if (_0024Dfe() < configDataSBSectHuanShouResourcePointInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public bool _0024FEe(int p1)
	{
		ConfigDataSBSectHuanShouPrayPointInfo configDataSBSectHuanShouPrayPointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouPrayPointInfo(p1);
		if (configDataSBSectHuanShouPrayPointInfo == null)
		{
			return false;
		}
		int num = _0024POb._0024jhE();
		if (configDataSBSectHuanShouPrayPointInfo.SeasonId != num)
		{
			return false;
		}
		if (_0024Dfe() < configDataSBSectHuanShouPrayPointInfo.UnlockSectLevel)
		{
			return false;
		}
		return true;
	}

	public int _0024Lee()
	{
		return _0024POb._0024YHE();
	}

	public int _0024mee(int p1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouResourceProduceSeconds);
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(p1);
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		DateTime dateTime2 = _0024POb._0024XHE(p1);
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

	public SBSectHuanShouSnapshotInfo _0024Mee(int p1)
	{
		return _0024POb._0024wHE(p1);
	}

	public bool _0024nee(int p1, out int p2)
	{
		if (!m_compGameFunBase._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, out p2))
		{
			return false;
		}
		if (!_0024WEe())
		{
			p2 = 13504;
			return false;
		}
		if (p1 >= 0 && _0024uMe(p1) == null)
		{
			p2 = 13584;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024Nee(int p1)
	{
		if (!m_compGameFunBase._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, out var _))
		{
			return false;
		}
		if (m_compBattleBase._0024kKd() == BattleType.BattleType_SelfBuildSect)
		{
			return true;
		}
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1)?.IsHuanShouOpen ?? false;
	}

	public void _0024RMe(int p1)
	{
		List<BagItem> list = m_compBagBase._0024miD<BagItem>(ItemType.ItemType_HuanShouCrystal).ToList();
		if (list.Count != 0)
		{
			BagItem bagItem = list.First();
			_0024POb._0024rHE(0, 1);
			_0024POb._0024RHE(0, 0, bagItem.InstanceId);
			_0024qhc(0);
			for (int i = 0; i < p1; i++)
			{
				_0024POb._0024OHE(i, 1);
				_0024POb._0024PHE(i, 0);
				_0024Phc(i);
			}
		}
	}

	public void _0024sMe()
	{
		foreach (SBSectHuanShouCrystalItemInfo item in m_compBagBase._0024miD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal))
		{
			if (item.InstanceInfo.TotalExp > 0)
			{
				item.InstanceInfo.TotalExp = 0;
				item.InstanceInfo.EvolveTimes = 0;
				item.InstanceInfo.ReforgeTerm = null;
				item.InstanceInfo.IsReset = true;
			}
			m_compBagBase._0024EID(item);
		}
	}

	public void _0024SMe(int p1)
	{
		_0024POb._0024WHE(null, p1);
	}

	public int _0024tMe(Predicate<SBSectHuanShouCrystalItemInfo> p1)
	{
		IEnumerable<SBSectHuanShouCrystalItemInfo> enumerable = m_compBagBase._0024miD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal);
		if (p1 == null)
		{
			return enumerable.Count();
		}
		int num = 0;
		foreach (SBSectHuanShouCrystalItemInfo item in enumerable)
		{
			if (p1(item))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024TMe()
	{
		int num = 0;
		foreach (SBSectHuanShouCrystalItemInfo item in m_compBagBase._0024miD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal))
		{
			int num2 = SBSectHuanShouCrystalInstance._0024gic(item);
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	public SBSectHuanShouPrefabInstance _0024uMe(int p1)
	{
		if (!_0024Whc(p1))
		{
			return null;
		}
		SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(p1);
		if (sBSectHuanShouPrefabInstance == null || !sBSectHuanShouPrefabInstance._0024Mic())
		{
			return null;
		}
		return sBSectHuanShouPrefabInstance;
	}

	public SBSectHuanShouCrystalInstance _0024UMe(long p1)
	{
		return _0024yee(p1);
	}

	public SBSectHuanShouCrystalPlanInfo _0024vMe(int p1)
	{
		return _0024POb._0024NHE(p1);
	}

	private List<KeyValuePair<int, int>> _0024VMe(int p1)
	{
		return _0024DEe(p1);
	}

	List<KeyValuePair<int, int>> ISBSectHuanShouPrefabInstanceEnv._0024eNe(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VMe
		return this._0024VMe(p1);
	}

	public PropertiesCalculater _0024wMe()
	{
		return m_propertiesCalculaterPool._0024NqC() as PropertiesCalculater;
	}

	protected void _0024nhc()
	{
		if (_0024POb._0024EhE())
		{
			int p = _0024POb._0024GhE();
			ConfigDataSelfBuildSectSeasonInfo configDataSelfBuildSectSeasonInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(p);
			if (configDataSelfBuildSectSeasonInfo != null && !(m_compBasicCtxBase._0024PUd() < configDataSelfBuildSectSeasonInfo.RewardEndDate) && !(m_compBasicCtxBase._0024PUd() < m_lastHuanShouSnapshotTickTime.AddSeconds(s_HuanShouSnapshotTickPeriodSeconds)))
			{
				_0024phc(p);
				m_lastHuanShouSnapshotTickTime = m_compBasicCtxBase._0024PUd();
			}
		}
	}

	protected void _0024Nhc()
	{
		m_propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true);
		_0024mhc();
		m_crystalInstanceDict.Clear();
	}

	protected void _0024ohc()
	{
		if (_0024WEe())
		{
			_0024lhc();
		}
	}

	protected void _0024Ohc(int p1, int p2)
	{
		foreach (SBSectHuanShouCrystalItemInfo item in m_compBagBase._0024miD<SBSectHuanShouCrystalItemInfo>(ItemType.ItemType_HuanShouCrystal))
		{
			if (item.InstanceInfo.TotalExp > 0)
			{
				item.InstanceInfo.TotalExp = 0;
				item.InstanceInfo.EvolveTimes = 0;
				item.InstanceInfo.ReforgeTerm = null;
				item.InstanceInfo.IsReset = true;
			}
			m_compBagBase._0024EID(item);
		}
		ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(667);
		if (configDataConfigableConst != null)
		{
			string[] array = configDataConfigableConst.StringValue.Split('/');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_Item, result);
					if (bagItem != null && bagItem.m_count != 0)
					{
						m_compBagBase._0024OiD(ItemType.ItemType_Item, result, bagItem.m_count, GameFunctionType.GameFunctionType_None);
					}
				}
			}
		}
		_0024phc(p1);
		for (int j = 0; j < m_prefabInstanceSlots.Count; j++)
		{
			m_prefabInstanceSlots.set_Item(j, (SBSectHuanShouPrefabInstance)null);
		}
		m_crystalInstanceDict.Clear();
	}

	protected void _0024phc(int p1)
	{
		int num = 0;
		int num2 = _0024Xhc();
		for (int i = 0; i < SelfBuildHelper4HuanShou.s_HuanShouSnapshotMaxSlot; i++)
		{
			SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = _0024POb._0024wHE(i);
			if ((sBSectHuanShouSnapshotInfo != null && sBSectHuanShouSnapshotInfo.HuanShouId != 0) || (sBSectHuanShouSnapshotInfo != null && sBSectHuanShouSnapshotInfo.SavedSeason == p1))
			{
				continue;
			}
			for (int j = num; j < num2; j++)
			{
				if (_0024eEe(j, out var _))
				{
					SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo2 = m_prefabInstanceSlots.get_Item(j)._0024nic();
					sBSectHuanShouSnapshotInfo2.SavedSeason = p1;
					_0024POb._0024WHE(sBSectHuanShouSnapshotInfo2, i);
					_0024POb._0024pHE(j);
					num = j + 1;
					break;
				}
			}
		}
	}

	protected void _0024Phc(int p1)
	{
		SBSectHuanShouPrefabInfo sBSectHuanShouPrefabInfo = _0024POb._0024nHE(p1);
		if (sBSectHuanShouPrefabInfo == null)
		{
			m_prefabInstanceSlots.set_Item(p1, (SBSectHuanShouPrefabInstance)null);
		}
		else if (m_prefabInstanceSlots.get_Item(p1) == null)
		{
			m_prefabInstanceSlots.set_Item(p1, new SBSectHuanShouPrefabInstance(sBSectHuanShouPrefabInfo, this));
		}
		else
		{
			m_prefabInstanceSlots.get_Item(p1)._0024lic();
		}
	}

	protected void _0024qhc(int p1)
	{
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024vMe(p1);
		for (int i = 0; i < m_prefabInstanceSlots.Count; i++)
		{
			if (m_prefabInstanceSlots.get_Item(i) != null && m_prefabInstanceSlots.get_Item(i)._0024FNe() == p1)
			{
				if (sBSectHuanShouCrystalPlanInfo == null)
				{
					_0024POb._0024PHE(i, 0);
				}
				m_prefabInstanceSlots.get_Item(i)._0024lic();
			}
		}
	}

	protected void _0024Qhc(SBSectHuanShouCrystalItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		m_compBagBase._0024EID(p1);
		foreach (SBSectHuanShouPrefabInstance prefabInstanceSlot in m_prefabInstanceSlots)
		{
			if (prefabInstanceSlot != null)
			{
				SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024vMe(prefabInstanceSlot._0024FNe());
				if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(p1.InstanceId))
				{
					prefabInstanceSlot._0024lic();
				}
			}
		}
	}

	protected void _0024rhc(int p1, int p2, long p3)
	{
		if (!_0024POb._0024IGE())
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_HuanShouCrystal)
		{
			return;
		}
		int num = _0024Yhc();
		for (int i = 0; i < num; i++)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024POb._0024NHE(i);
			if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(p3))
			{
				_0024POb._0024tHE(i, p3);
				_0024qhc(i);
			}
		}
		m_crystalInstanceDict.Remove(p3);
	}

	protected void _0024Rhc(long p1, int p2)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance != null)
		{
			sBSectHuanShouCrystalInstance._0024dic(p2);
			GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.SBSectHuanShouEnhance);
			m_compPipeBase._0024StD(p3);
		}
	}

	protected void _0024shc(long p1, int p2, List<int> p3, SBSectHuanShouCrystalTermInfo p4)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			return;
		}
		if (p4 != null)
		{
			sBSectHuanShouCrystalInstance._0024eic(p4.SlotIdx, p4);
		}
		sBSectHuanShouCrystalInstance._0024Dic(p2);
		foreach (int item in p3)
		{
			sBSectHuanShouCrystalInstance._0024Eic(item);
		}
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.SBSectHuanShouCrystalEvolve));
	}

	protected void _0024Shc(long p1, int p2, SBSectHuanShouCrystalTermInfo p3)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance != null)
		{
			sBSectHuanShouCrystalInstance._0024fic(p3);
			m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.SBSectHuanShouCrystalReforge));
		}
	}

	protected void _0024thc(long p1, bool p2)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance == null)
		{
			return;
		}
		SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo = sBSectHuanShouCrystalInstance._0024zne();
		if (sBSectHuanShouCrystalTermInfo != null)
		{
			if (p2)
			{
				sBSectHuanShouCrystalInstance._0024eic(sBSectHuanShouCrystalTermInfo.SlotIdx, sBSectHuanShouCrystalTermInfo);
			}
			sBSectHuanShouCrystalInstance._0024fic(null);
		}
	}

	protected void _0024Thc(int p1)
	{
		_0024POb._0024uHE(p1, p2: true);
		bool flag = true;
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSBSectHuanShouCrystalComposeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalComposeInfo())
		{
			if (!_0024POb._0024THE(item.Value.ID))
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
			_0024POb._0024UHE();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalFragId);
			if (configDataConfigableConstInt != 0 && num > 0)
			{
				m_compBagBase._0024OiD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
			}
		}
	}

	protected void _0024uhc(long p1)
	{
		m_compBagBase._0024piD(p1, GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
		int num = _0024Yhc();
		for (int i = 0; i < num; i++)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024POb._0024NHE(i);
			if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Contains(p1))
			{
				_0024POb._0024tHE(i, p1);
				_0024qhc(i);
			}
		}
		m_crystalInstanceDict.Remove(p1);
	}

	protected void _0024Uhc(int p1, int p2, long p3)
	{
		_0024POb._0024RHE(p1, p2, p3);
		_0024qhc(p1);
	}

	protected void _0024vhc(int p1, int p2)
	{
		_0024POb._0024sHE(p1, p2);
		_0024qhc(p1);
	}

	protected void _0024Vhc(int p1, int p2)
	{
		_0024POb._0024PHE(p1, p2);
		_0024Phc(p1);
	}

	protected void _0024whc(List<KeyValuePair<int, int>> p1)
	{
		int savedSeason = _0024POb._0024jhE();
		foreach (KeyValuePair<int, int> item in p1)
		{
			int key = item.Key;
			int value = item.Value;
			if (value == -1)
			{
				SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = _0024POb._0024wHE(key);
				if (sBSectHuanShouSnapshotInfo == null || sBSectHuanShouSnapshotInfo.HuanShouId == 0)
				{
					SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo2 = new SBSectHuanShouSnapshotInfo();
					sBSectHuanShouSnapshotInfo2.SavedSeason = savedSeason;
					_0024POb._0024WHE(sBSectHuanShouSnapshotInfo2, key);
				}
				else
				{
					sBSectHuanShouSnapshotInfo.SavedSeason = savedSeason;
					_0024POb._0024WHE(sBSectHuanShouSnapshotInfo, key);
				}
				continue;
			}
			SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(value);
			if (sBSectHuanShouPrefabInstance != null)
			{
				SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo3 = sBSectHuanShouPrefabInstance._0024nic();
				sBSectHuanShouSnapshotInfo3.SavedSeason = savedSeason;
				_0024POb._0024pHE(value);
				_0024POb._0024WHE(sBSectHuanShouSnapshotInfo3, key);
			}
			else
			{
				_0024OrB("[SBSect] HuanShouSnapshotSaveImpl Invalid Prefab idx:{0}", value);
			}
		}
	}

	protected bool _0024Whc(int p1)
	{
		int num = _0024Xhc();
		if (p1 < 0 || p1 >= num)
		{
			return false;
		}
		return true;
	}

	protected bool _0024xhc(int p1)
	{
		int num = _0024Yhc();
		if (p1 < 0 || p1 > num)
		{
			return false;
		}
		return true;
	}

	protected int _0024Xhc()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouPrefabSlotCount);
	}

	protected int _0024yhc()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouNameMaxLength);
	}

	protected int _0024Yhc()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalPlanIdMax);
	}

	protected void _0024zhc()
	{
		_0024rOb = new OrganSurgeryEffectManager(_0024POb._0024rhE());
		_0024Zhc();
		_0024aHc();
	}

	protected void _0024Zhc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganSurgeryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganSurgeryInfo())
		{
			if (_0024POb._0024RhE(item.Key) == null)
			{
				SBSectOrganSurgeryState state = item.Value.State;
				int p;
				if (state == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock || state == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
				{
					_0024bHc(item.Key, state);
				}
				else if (m_compConditionBase._0024cQD(item.Value.UnlockConditions, out p))
				{
					_0024bHc(item.Key, SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock);
				}
			}
		}
		_0024rOb._0024zHc();
	}

	protected void _0024aHc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo())
		{
			if (_0024POb._0024ThE(item.Key) == null && (item.Value.DefaultUnlock || m_compConditionBase._0024cQD(item.Value.UnlockConditions, out var _)))
			{
				_0024BHc(item.Key, 1);
				_0024CHc(item.Key);
			}
		}
	}

	protected void _0024AHc()
	{
		_0024POb._0024ShE();
		_0024POb._0024UhE();
		_0024OrB("[SBSect][Organ] reset OrganSurgeryInfos and Organs");
	}

	protected void _0024bHc(int p1, SBSectOrganSurgeryState p2)
	{
		_0024POb._0024shE(p1, p2);
		_0024OrB("[SBSect][Organ] UpdateOrganSurgeryState id:{0} state:{1}", p1, p2);
		int p3 = ((p2 == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock) ? 1 : 2);
		int p4 = _0024POb._0024jhE();
		m_operateLog.OutputSBSectOrganOperateLog(p4, 2, p1, p3, string.Empty);
	}

	protected void _0024BHc(int p1, int p2)
	{
		_0024POb._0024uhE(p1, p2);
		_0024OrB("[SBSect][Organ] UpdateOrganLevel id:{0} level:{1}", p1, p2);
		int p3 = ((p2 == 1) ? 1 : 2);
		int p4 = _0024POb._0024jhE();
		m_operateLog.OutputSBSectOrganOperateLog(p4, 1, p1, p3, p2.ToString());
	}

	public SBSectOrganSurgeryState _0024ree(int p1)
	{
		return _0024POb._0024RhE(p1)?.State ?? ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(p1)?.State ?? SBSectOrganSurgeryState.SBSectOrganSurgeryState_None;
	}

	public bool _0024oee(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSectOrgan, out p2))
		{
			return false;
		}
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(p1);
		if (configDataSelfBuildSectOrganSurgeryInfo == null)
		{
			p2 = 13551;
			return false;
		}
		if (_0024ree(p1) != SBSectOrganSurgeryState.SBSectOrganSurgeryState_Unlock)
		{
			p2 = 13552;
			return false;
		}
		if (!m_compBagBase._0024UiD(configDataSelfBuildSectOrganSurgeryInfo.StudyCost))
		{
			p2 = 13553;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024Oee(int p1)
	{
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(p1);
		string p2 = $"OrganSurgeryStudy:{p1}";
		m_compBagBase._0024RiD(configDataSelfBuildSectOrganSurgeryInfo.StudyCost, GameFunctionType.GameFunctionType_SelfBuildSect, p2);
		_0024bHc(p1, SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp);
		_0024cHc(p1);
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.SBSectOrganSurgeryStudy);
		m_compPipeBase._0024StD(p3);
	}

	public bool _0024pee(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSectOrgan, out p2))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(p1) == null)
		{
			p2 = 13556;
			return false;
		}
		SBSectOrganInfo sBSectOrganInfo = _0024POb._0024ThE(p1);
		if (sBSectOrganInfo == null)
		{
			p2 = 13557;
			return false;
		}
		if (sBSectOrganInfo.Level >= _0024qee(p1))
		{
			p2 = 13558;
			return false;
		}
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024dmb(p1, sBSectOrganInfo.Level);
		if (!m_compConditionBase._0024cQD(configDataSelfBuildSectOrganLevelInfo.UpgradationConditions, out p2))
		{
			p2 = 13559;
			return false;
		}
		if (!m_compBagBase._0024UiD(configDataSelfBuildSectOrganLevelInfo.UpgradationCost))
		{
			p2 = 13560;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024Pee(int p1)
	{
		SBSectOrganInfo sBSectOrganInfo = _0024POb._0024ThE(p1);
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024dmb(p1, sBSectOrganInfo.Level);
		JObject jObject = new JObject();
		jObject.Add("OrganUpgrade", p1);
		jObject.Add("level", sBSectOrganInfo.Level);
		m_compBagBase._0024RiD(configDataSelfBuildSectOrganLevelInfo.UpgradationCost, GameFunctionType.GameFunctionType_SelfBuildSect, JsonConvert.SerializeObject(jObject));
		_0024BHc(p1, sBSectOrganInfo.Level + 1);
		_0024dHc(sBSectOrganInfo);
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.SBSectOrganUpgrade);
		m_compPipeBase._0024StD(p2);
	}

	public int _0024qee(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(p1).DefaultMaxLevel + _0024rOb._0024Aic(SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UpgradeOrganLevelMax, p1);
	}

	public int _0024Qee(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(p1).DefaultDefenceCount + _0024rOb._0024Aic(SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UpgradeOrganDefenceCount, p1);
	}

	public SBSectOrganInfo _0024Ree(int p1)
	{
		return _0024POb._0024ThE(p1);
	}

	public IEnumerable<SBSectOrganInfo> _0024WMe()
	{
		return _0024POb._0024thE();
	}

	public int _0024xMe(int p1, Predicate<SBSectDefenceOrganInfo> p2)
	{
		int num = 0;
		SBSectDefenceInfo sBSectDefenceInfo = _0024POb._0024AHE();
		if (sBSectDefenceInfo != null)
		{
			foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in sBSectDefenceInfo.CityDefenceInfos)
			{
				if (p1 != 0 && p1 != cityDefenceInfo.Value.Id)
				{
					continue;
				}
				List<SBSectDefenceOrganInfo> organInfos = cityDefenceInfo.Value.OrganInfos;
				if (p2 == null)
				{
					num += organInfos.Count;
					continue;
				}
				foreach (SBSectDefenceOrganInfo item in organInfos)
				{
					if (p2(item))
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	protected void _0024cHc(int p1)
	{
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(p1);
		switch (configDataSelfBuildSectOrganSurgeryInfo.EffectType)
		{
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UpgradeCityLevel:
			_0024UGc(configDataSelfBuildSectOrganSurgeryInfo.Params.get_Item(0));
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_UnlockOrgan:
			_0024aHc();
			break;
		}
		_0024gHc(p1);
		_0024Zhc();
	}

	protected void _0024CHc(int p1)
	{
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.SBSectGetOrgan);
		m_compPipeBase._0024StD(p2);
	}

	protected void _0024dHc(SBSectOrganInfo p1)
	{
		_0024POb._0024DHE(p1.Id, p1.Level);
	}

	protected IEnumerable<SBSectBattleGrid> _0024DHc(int p1, int p2, Grid2D p3)
	{
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(p2);
		if (configDataSelfBuildSectOrganInfo == null)
		{
			yield break;
		}
		SBSectBattleSceneGridManager sBSectBattleSceneGridManager = _0024EHc(p1);
		SBSectBattleGrid sBSectBattleGrid = sBSectBattleSceneGridManager._0024eaC(p3.X, p3.Y);
		if (sBSectBattleGrid == null)
		{
			yield break;
		}
		if (!configDataSelfBuildSectOrganInfo.IsGiantism)
		{
			yield return sBSectBattleGrid;
			yield break;
		}
		ListUsePool<SBSectBattleGrid> listUsePool = SkillFormHelper._0024Dy(sBSectBattleSceneGridManager, sBSectBattleGrid, SkillFormType.SkillFormType_Square1);
		foreach (SBSectBattleGrid item in listUsePool)
		{
			yield return item;
		}
		listUsePool._0024if();
	}

	protected IEnumerable<SBSectBattleGridRepelInfo> _0024eHc(int p1, int p2, Grid2D p3)
	{
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(p2);
		if (configDataSelfBuildSectOrganInfo == null)
		{
			yield break;
		}
		SBSectBattleSceneGridManager sBSectBattleSceneGridManager = _0024EHc(p1);
		SBSectBattleGrid sBSectBattleGrid = sBSectBattleSceneGridManager._0024eaC(p3.X, p3.Y);
		if (sBSectBattleGrid == null)
		{
			yield break;
		}
		ConfigDataSelfBuildSectOrganRepelInfo configDataSelfBuildSectOrganRepelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganRepelInfo((int)configDataSelfBuildSectOrganInfo.Type);
		Dictionary<SBSectBattleGrid, HashSet<int>> dictionary = new Dictionary<SBSectBattleGrid, HashSet<int>>();
		foreach (SBSectOrganRepelInfo repelInfo in configDataSelfBuildSectOrganRepelInfo.RepelInfos)
		{
			ListUsePool<SBSectBattleGrid> listUsePool = SkillFormHelper._0024Dy(sBSectBattleSceneGridManager, sBSectBattleGrid, (SkillFormType)repelInfo.Form);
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

	private SBSectBattleSceneGridManager _0024EHc(int p1)
	{
		if (_0024qOb == null)
		{
			_0024qOb = new Dictionary<int, SBSectBattleSceneGridManager>();
		}
		if (!_0024qOb.TryGetValue(p1, out var value))
		{
			value = new SBSectBattleSceneGridManager(p1, _0024QOb);
			_0024qOb.set_Item(p1, value);
		}
		return value;
	}

	private void _0024fHc(SBSectCityDefenceInfo p1, ref List<int> p2, ref List<int> p3)
	{
		if (p1 != null)
		{
			p2.AddRange(p1.AttackAssistsByOrganSurgery);
			p3.AddRange(p1.DefenceAssistsByOrganSurgery);
		}
	}

	private void _0024FHc(SBSectCityDefenceInfo p1, ref List<ParticularBufInfo> p2)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (SBSectDefenceOrganInfo organInfo in p1.OrganInfos)
		{
			if (organInfo.Bufs.Count == 0)
			{
				continue;
			}
			ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024dmb(organInfo.Id, organInfo.Level);
			if (configDataSelfBuildSectOrganLevelInfo.CharacterId == 0)
			{
				continue;
			}
			foreach (int buf in organInfo.Bufs)
			{
				p2.Add(new ParticularBufInfo
				{
					BufId = buf,
					BufSrcType = BufSrcType.SBSectOrganSurgery,
					CharId = configDataSelfBuildSectOrganLevelInfo.CharacterId,
					Pos = organInfo.Position
				});
			}
		}
	}

	private void _0024gHc(int p1)
	{
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(p1);
		SBSectDefenceInfo sBSectDefenceInfo = _0024POb._0024AHE();
		if (sBSectDefenceInfo == null || sBSectDefenceInfo.CityDefenceInfos.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in sBSectDefenceInfo.CityDefenceInfos)
		{
			_0024hHc(cityDefenceInfo.Value, configDataSelfBuildSectOrganSurgeryInfo);
		}
	}

	private void _0024GHc(int p1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024POb._0024BHE(p1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		foreach (SBSectOrganSurgeryInfo item in _0024POb._0024rhE())
		{
			if (item.State == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
			{
				ConfigDataSelfBuildSectOrganSurgeryInfo config = item.Config;
				if (config != null)
				{
					_0024hHc(sBSectCityDefenceInfo, config);
				}
			}
		}
	}

	private void _0024hHc(SBSectCityDefenceInfo p1, ConfigDataSelfBuildSectOrganSurgeryInfo p2)
	{
		switch (p2.EffectType)
		{
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_BattleAssist:
			_0024HHc(p1, p2);
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_AssistByOrganCount:
			_0024iHc(p1, p2);
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_BufByOrganRangeContainOtherOrgan:
			_0024IHc(p1, p2);
			break;
		case SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_BufByOrganRangeContainCharacter:
			_0024jHc(p1, p2);
			break;
		}
	}

	private void _0024HHc(SBSectCityDefenceInfo p1, ConfigDataSelfBuildSectOrganSurgeryInfo p2)
	{
		int num = p2.Params.get_Item(0);
		if (num == 0 || num == p1.Id)
		{
			_0024POb._0024kHE(p1.Id, p2.Params.get_Item(1), p2.Params.get_Item(2) == 1);
		}
	}

	private void _0024iHc(SBSectCityDefenceInfo p1, ConfigDataSelfBuildSectOrganSurgeryInfo p2)
	{
		int num = p2.Params.get_Item(0);
		if (num == 0 || num == p1.Id)
		{
			SBSectOrganType type = (SBSectOrganType)p2.Params.get_Item(1);
			int num2 = p2.Params.get_Item(2);
			int p3 = p2.Params.get_Item(3);
			bool p4 = p2.Params.get_Item(4) == 1;
			if (Enumerable.Count(p1.OrganInfos, (SBSectDefenceOrganInfo sBSectDefenceOrganInfo) => sBSectDefenceOrganInfo._0024wLb().Type == type) < num2)
			{
				_0024POb._0024kHE(p1.Id, p3, p4);
			}
		}
	}

	private void _0024IHc(SBSectCityDefenceInfo p1, ConfigDataSelfBuildSectOrganSurgeryInfo p2)
	{
		int num = p2.Params.get_Item(0);
		if (num != 0 && num != p1.Id)
		{
			return;
		}
		SBSectOrganType sBSectOrganType = (SBSectOrganType)p2.Params.get_Item(1);
		int num2 = p2.Params.get_Item(2);
		bool flag = p2.Params.get_Item(3) == 1;
		SBSectOrganType sBSectOrganType2 = (SBSectOrganType)p2.Params.get_Item(4);
		int p3 = p2.Params.get_Item(5);
		bool flag2 = false;
		List<SBSectDefenceOrganInfo> list = null;
		foreach (SBSectDefenceOrganInfo organInfo in p1.OrganInfos)
		{
			if (organInfo._0024wLb().Type != sBSectOrganType)
			{
				continue;
			}
			foreach (SBSectDefenceOrganInfo organInfo2 in p1.OrganInfos)
			{
				if (organInfo._0024wLb().Type == sBSectOrganType2 && organInfo != organInfo2 && organInfo.Position._0024cf(organInfo2.Position) <= num2)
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
			_0024POb._0024KHE(p1.Id, item.Position, p3);
		}
	}

	private void _0024jHc(SBSectCityDefenceInfo p1, ConfigDataSelfBuildSectOrganSurgeryInfo p2)
	{
		int num = p2.Params.get_Item(0);
		if (num != 0 && num != p1.Id)
		{
			return;
		}
		SBSectOrganType sBSectOrganType = (SBSectOrganType)p2.Params.get_Item(1);
		int num2 = p2.Params.get_Item(2);
		int p3 = p2.Params.get_Item(3);
		foreach (SBSectDefenceOrganInfo organInfo in p1.OrganInfos)
		{
			if (organInfo._0024wLb().Type != sBSectOrganType)
			{
				continue;
			}
			foreach (SBSectDefenceCharInfo charInfo in p1.CharInfos)
			{
				if (organInfo.Position._0024cf(charInfo.Position) <= num2)
				{
					_0024POb._0024lHE(p1.Id, charInfo.Position, p3);
				}
			}
		}
	}

	public void _0024XMe(int p1, SBSectOrganSurgeryState p2)
	{
		if (p1 == 0)
		{
			foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganSurgeryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganSurgeryInfo())
			{
				SBSectOrganSurgeryInfo sBSectOrganSurgeryInfo = _0024POb._0024RhE(item.Key);
				if (sBSectOrganSurgeryInfo == null || sBSectOrganSurgeryInfo.State != p2)
				{
					_0024bHc(item.Key, p2);
					if (p2 == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
					{
						_0024cHc(item.Key);
					}
				}
			}
			return;
		}
		_0024bHc(p1, p2);
		if (p2 == SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
		{
			_0024cHc(p1);
		}
	}

	public void _0024yMe(int p1, int p2)
	{
		if (p1 == 0)
		{
			foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo())
			{
				SBSectOrganInfo sBSectOrganInfo = _0024POb._0024ThE(item.Key);
				if (sBSectOrganInfo == null || sBSectOrganInfo.Level != p2)
				{
					_0024BHc(item.Key, p2);
				}
			}
			return;
		}
		_0024BHc(p1, p2);
	}

	public bool _0024Cfe(out int p1)
	{
		if (!_0024IEe(out p1))
		{
			return false;
		}
		int num = _0024dfe();
		if (_0024Dfe() > num)
		{
			p1 = 0;
			return true;
		}
		p1 = 13535;
		return false;
	}

	public int _0024dfe()
	{
		return _0024POb._0024vhE();
	}

	public int _0024Dfe()
	{
		return m_cachedLevel;
	}

	public int _0024efe()
	{
		_0024Efe(out var _, out var p2);
		return p2;
	}

	public void _0024Efe(out int p1, out int p2)
	{
		p1 = 0;
		p2 = 0;
		int num = _0024POb._0024jhE();
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(num);
		if (sBSectReputationSeasonInfo == null)
		{
			return;
		}
		int num2 = _0024JHc();
		for (int i = 0; i < sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level; i++)
		{
			if (!sBSectReputationSeasonInfo.ReputationLevelInfoMap.TryGetValue(i, out var value))
			{
				_0024qrB("GetSelfBuildSectReputationInfo, no reputation info for season:{0}, level:{1}", num, i);
				return;
			}
			if (num2 < value.Exp)
			{
				p1 = i;
				p2 = num2;
				return;
			}
			num2 -= value.Exp;
		}
		int num3 = (int)Math.Floor((double)num2 / (double)sBSectReputationSeasonInfo.MaxLevelReputationInfo.Exp);
		p1 = sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level + num3;
		p2 = num2 % sBSectReputationSeasonInfo.MaxLevelReputationInfo.Exp;
	}

	public int _0024ffe()
	{
		return m_compBasicCtxBase._0024GJD(CurrencyType.CurrencyType_SBSectReputation);
	}

	public int _0024Ffe()
	{
		return (int)m_compBasicCtxBase._0024jKD(CurrencyType.CurrencyType_SBSectReputation);
	}

	protected int _0024JHc()
	{
		return (int)m_compBasicCtxBase._0024ckD(CurrencyType.CurrencyType_SBSectReputation);
	}

	protected void _0024kHc()
	{
		m_compBasicCtxBase._0024qJD(CurrencyType.CurrencyType_SBSectReputation);
		_0024POb._0024VhE(0);
		m_cachedLevel = 0;
	}

	protected void _0024KHc(CurrencyType p1, long p2)
	{
		if (p1 != CurrencyType.CurrencyType_SBSectReputation)
		{
			return;
		}
		int num = _0024mHc();
		if (num == m_cachedLevel)
		{
			return;
		}
		List<SBSReputationUnlockInfo> sBSectReputationUnlockInfos = ConfigDataSBSectReputationInfo.GetSBSectReputationUnlockInfos(_0024POb._0024jhE(), m_cachedLevel, num);
		if (sBSectReputationUnlockInfos != null)
		{
			foreach (SBSReputationUnlockInfo item in sBSectReputationUnlockInfos)
			{
				if (item.UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City)
				{
					_0024TGc(item.Param1);
				}
			}
		}
		List<ConfigDataSBSectHuanShouResourcePointInfo> seasonAllHuanShouResourcePoint = ConfigDataSBSectHuanShouResourcePointInfo.GetSeasonAllHuanShouResourcePoint(_0024POb._0024jhE());
		if (seasonAllHuanShouResourcePoint != null)
		{
			foreach (ConfigDataSBSectHuanShouResourcePointInfo item2 in seasonAllHuanShouResourcePoint)
			{
				if (!(_0024POb._0024XHE(item2.ID) != DateTime.MinValue) && num >= item2.UnlockSectLevel)
				{
					_0024POb._0024xHE(item2.ID, m_compBasicCtxBase._0024PUd());
				}
			}
		}
		m_cachedLevel = num;
		_0024lHc(num);
	}

	protected void _0024lHc(int p1)
	{
		_0024Zhc();
	}

	protected void _0024LHc()
	{
		m_cachedLevel = _0024mHc();
	}

	protected int _0024mHc()
	{
		_0024Efe(out var p, out var _);
		return p;
	}

	public bool _0024vEe()
	{
		return _0024POb._0024GhE() > 0;
	}

	public bool _0024VEe()
	{
		return _0024POb._0024fhE();
	}

	public bool _0024wEe()
	{
		return SelfBuildSectSeasonHelper._0024RLb(_0024POb._0024hhE());
	}

	public bool _0024WEe()
	{
		return SelfBuildSectSeasonHelper._0024sLb(_0024POb._0024hhE());
	}

	public bool _0024xEe()
	{
		return SelfBuildSectSeasonHelper._0024SLb(_0024POb._0024hhE());
	}

	public bool _0024XEe()
	{
		return SelfBuildSectSeasonHelper._0024TLb(_0024POb._0024hhE());
	}

	public int _0024yEe()
	{
		return _0024POb._0024HhE();
	}

	public int _0024YEe()
	{
		return _0024POb._0024LhE();
	}

	public int _0024zEe()
	{
		return _0024POb._0024GhE();
	}

	protected void _0024MHc(int p1, int p2)
	{
		_0024OrB("[SBSect] ResetWhenSeasonSwitch oldSeason:{0} newSeason:{1}", p1, p2);
		_0024nHc();
		_0024AHc();
		_0024kHc();
		_0024Ohc(p1, p2);
		_0024QHc();
	}

	private void _0024nHc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectTuDiInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectTuDiInfo())
		{
			ConfigDataSelfBuildSectTuDiInfo value = item.Value;
			if (value.ReputationLevel > 0)
			{
				int p = _0024POb._0024kGE(value.ID);
				if (_0024POb._0024qGE(p))
				{
					_0024POb._0024LGE(p);
					_0024xgc(p);
				}
			}
		}
	}

	protected void _0024NHc(int p1, int p2)
	{
		_0024OrB("[SBSect] InitWhenSeasonSwitch oldSeason:{0} newSeason:{1}", p1, p2);
		_0024tGc();
		_0024rMe();
		_0024zhc();
	}

	protected void _0024oHc()
	{
		if (_0024POb._0024EhE() && _0024POb._0024fhE() && _0024WEe())
		{
			DateTime p = m_compBasicCtxBase._0024PUd();
			DateTime dateTime = _0024POb._0024nhE(p);
			DateTime dateTime2 = _0024POb._0024MhE();
			int num = 0;
			num = (dateTime - dateTime2).Days;
			if (num < 0)
			{
				num = 0;
			}
			int num2 = _0024POb._0024LhE();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeRestoreEveryDay);
			int num3 = _0024POb._0024LhE() + configDataConfigableConstInt * num;
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeMax);
			if (num3 > configDataConfigableConstInt2)
			{
				num3 = configDataConfigableConstInt2;
			}
			_0024POb._0024NhE(dateTime, num3);
			_0024OrB("[SBSect] ChallengeRestoreBase oldnum:{0} newnum:{1} max:{2}", num2, num3, configDataConfigableConstInt2);
		}
	}

	protected void _0024OHc()
	{
		if (_0024POb._0024EhE() && _0024POb._0024fhE() && _0024WEe() && _0024zGc())
		{
			_0024dGc();
		}
	}

	protected void _0024pHc()
	{
		if (!_0024POb._0024EhE())
		{
			return;
		}
		if (_0024POb._0024FhE())
		{
			int num = _0024POb._0024GhE();
			int num2 = _0024POb._0024jhE();
			if (_0024POb._0024IhE())
			{
				if (num2 != num)
				{
					_0024MHc(num2, num);
					_0024POb._0024KhE();
					_0024POb._0024JhE(num);
					_0024NHc(num2, num);
				}
			}
			else
			{
				_0024POb._0024JhE(num);
				_0024NHc(num2, num);
			}
		}
		else if (_0024POb._0024IhE())
		{
			_0024MHc(_0024POb._0024jhE(), -1);
			_0024POb._0024KhE();
		}
	}

	protected void _0024PHc(int p1, int p2)
	{
		_0024OrB("[SBSect] user:{0} join season:{1} force:{2}.", m_compBasicCtxBase._0024qkD(), p1, p2);
		_0024POb._0024khE(p1, m_compBasicCtxBase._0024PUd());
		_0024qHc(p2);
	}

	protected void _0024qHc(int p1)
	{
		int p2 = _0024POb._0024HhE();
		_0024POb._0024ihE(p1);
		if (_0024POb._0024fhE())
		{
			_0024YMe(p2, p1);
		}
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.SBSectForceHighestScoreUpdate, p1);
		m_compPipeBase._0024StD(p3);
	}

	protected virtual void _0024YMe(int p1, int p2)
	{
	}

	protected void _0024QHc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectRecycleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectRecycleInfo())
		{
			foreach (ItemInfo recycleItem in item.Value.RecycleItems)
			{
				BagItem bagItem = m_compBagBase._0024liD<BagItem>(recycleItem.ItemType, recycleItem.ItemId);
				if (bagItem != null)
				{
					m_compBagBase._0024riD(bagItem, GameFunctionType.GameFunctionType_SelfBuildSect);
				}
			}
		}
	}
}

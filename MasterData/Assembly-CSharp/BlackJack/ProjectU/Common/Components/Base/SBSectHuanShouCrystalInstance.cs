using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouCrystalInstance : ISBSectHuanShouCrystalInstance
{
	protected ISBSectHuanShouCrystalInstanceEnv m_env;

	protected readonly SBSectHuanShouCrystalItemInfo m_itemInfo;

	protected SBSectHuanShouCrystalBasicPropertyProvider m_propertyProvider;

	protected PropertiesCalculater m_propertiesCalculaterBase;

	private Action<SBSectHuanShouCrystalItemInfo> _0024opb;

	protected ConfigDataSBSectHuanShouCrystalInfo m_config;

	protected Dictionary<ActorSign, int> m_elementValueCache = new Dictionary<ActorSign, int>();

	public SBSectHuanShouCrystalInstance(SBSectHuanShouCrystalItemInfo p1, ISBSectHuanShouCrystalInstanceEnv p2)
	{
		m_itemInfo = p1;
		m_env = p2;
		m_config = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalInfo(m_itemInfo.m_itemId);
		m_propertyProvider = new SBSectHuanShouCrystalBasicPropertyProvider(m_itemInfo.m_itemId);
		_0024Gic();
		_0024hic();
		_0024Hic();
		m_propertiesCalculaterBase = m_env._0024wMe();
		m_propertiesCalculaterBase._0024nw(m_propertyProvider);
	}

	public SBSectHuanShouCrystalInfo _0024cic()
	{
		return m_itemInfo.InstanceInfo._0024emb();
	}

	public void _0024Cic(Action<SBSectHuanShouCrystalItemInfo> p1)
	{
		_0024opb = (Action<SBSectHuanShouCrystalItemInfo>)Delegate.Combine(_0024opb, p1);
	}

	public void _0024dic(int p1)
	{
		m_itemInfo.InstanceInfo.TotalExp = p1;
		int levelNeedAccumulateExp = ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelNeedAccumulateExp(ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetMaxLevel());
		if (m_itemInfo.InstanceInfo.TotalExp > levelNeedAccumulateExp)
		{
			m_itemInfo.InstanceInfo.TotalExp = levelNeedAccumulateExp;
		}
		_0024Gic();
		if (_0024opb != null)
		{
			_0024opb(m_itemInfo);
		}
	}

	public void _0024Dic(int p1)
	{
		m_itemInfo.InstanceInfo.EvolveTimes = p1;
		_0024Gic();
		_0024hic();
		_0024Hic();
		if (_0024opb != null)
		{
			_0024opb(m_itemInfo);
		}
	}

	public void _0024eic(int p1, SBSectHuanShouCrystalTermInfo p2)
	{
		if (p1 > 0)
		{
			SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo = m_itemInfo.InstanceInfo.TermList.Find((SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo2) => sBSectHuanShouCrystalTermInfo2 != null && p2.SlotIdx == sBSectHuanShouCrystalTermInfo2.SlotIdx);
			if (sBSectHuanShouCrystalTermInfo == null)
			{
				m_itemInfo.InstanceInfo.TermList.Add(p2);
			}
			else
			{
				sBSectHuanShouCrystalTermInfo.Rarity = p2.Rarity;
				sBSectHuanShouCrystalTermInfo.TermType = p2.TermType;
			}
			_0024Hic();
			if (_0024opb != null)
			{
				_0024opb(m_itemInfo);
			}
		}
	}

	public void _0024Eic(int p1)
	{
		if (!m_itemInfo.InstanceInfo.RemovedTermTypes.Contains(p1))
		{
			m_itemInfo.InstanceInfo.RemovedTermTypes.Add(p1);
			if (_0024opb != null)
			{
				_0024opb(m_itemInfo);
			}
		}
	}

	public void _0024fic(SBSectHuanShouCrystalTermInfo p1)
	{
		m_itemInfo.InstanceInfo.ReforgeTerm = p1;
		if (_0024opb != null)
		{
			_0024opb(m_itemInfo);
		}
	}

	public SBSectHuanShouCrystalTermInfo _0024zne()
	{
		return m_itemInfo.InstanceInfo.ReforgeTerm;
	}

	public Fix64 _0024Fic(PropertiesId p1)
	{
		return m_propertiesCalculaterBase._0024LGC(p1);
	}

	public int _0024une()
	{
		return m_itemInfo.InstanceInfo.CrystalId;
	}

	public ConfigDataSBSectHuanShouCrystalInfo _0024Une()
	{
		return m_config;
	}

	public long _0024vne()
	{
		return m_itemInfo.InstanceId;
	}

	public int _0024Vne()
	{
		int levelByExp = ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelByExp(m_itemInfo.InstanceInfo.TotalExp);
		int maxLevel = m_config.GetMaxLevel(m_itemInfo.InstanceInfo.EvolveTimes);
		int num = levelByExp;
		if (num > maxLevel)
		{
			num = maxLevel;
		}
		return num;
	}

	public static int _0024gic(SBSectHuanShouCrystalItemInfo p1)
	{
		int levelByExp = ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelByExp(p1.InstanceInfo.TotalExp);
		int maxLevel = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalInfo(p1.m_itemId).GetMaxLevel(p1.InstanceInfo.EvolveTimes);
		int num = levelByExp;
		if (num > maxLevel)
		{
			num = maxLevel;
		}
		return num;
	}

	public int _0024wne()
	{
		return m_itemInfo.InstanceInfo.EvolveTimes;
	}

	public int _0024Wne()
	{
		return m_itemInfo.InstanceInfo.TotalExp;
	}

	public int _0024xne()
	{
		int levelNeedAccumulateExp = ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelNeedAccumulateExp(_0024Vne());
		return m_itemInfo.InstanceInfo.TotalExp - levelNeedAccumulateExp;
	}

	public List<int> _0024Xne()
	{
		return m_itemInfo.InstanceInfo.RemovedTermTypes;
	}

	public bool _0024yne()
	{
		return m_itemInfo.InstanceInfo.IsReset;
	}

	public List<SBSectHuanShouCrystalTermInfo> _0024Yne()
	{
		return m_itemInfo.InstanceInfo.TermList;
	}

	public bool _0024Zne(int p1)
	{
		if (p1 == 1)
		{
			return true;
		}
		for (int i = 1; i <= m_itemInfo.InstanceInfo.EvolveTimes; i++)
		{
			if (ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(i).UnLockAbilityIndex == p1)
			{
				return true;
			}
		}
		return false;
	}

	public BagItem _0024aNe()
	{
		return m_itemInfo;
	}

	public Fix64 _0024ANe()
	{
		return m_propertiesCalculaterBase._0024LGC(PropertiesId.PropertiesId_HpBaseMax);
	}

	public Fix64 _0024bNe()
	{
		return m_propertiesCalculaterBase._0024LGC(PropertiesId.PropertiesId_AttackBase);
	}

	public Fix64 _0024BNe()
	{
		return m_propertiesCalculaterBase._0024LGC(PropertiesId.PropertiesId_PhysicDefendBase);
	}

	public Fix64 _0024cNe()
	{
		return m_propertiesCalculaterBase._0024LGC(PropertiesId.PropertiesId_SpiritBase);
	}

	public Fix64 _0024CNe()
	{
		return m_propertiesCalculaterBase._0024LGC(PropertiesId.PropertiesId_MagicDefendBase);
	}

	public Fix64 _0024dNe()
	{
		return m_propertiesCalculaterBase._0024LGC(PropertiesId.PropertiesId_CriticalRateBase_S);
	}

	public int _0024DNe(ActorSign p1)
	{
		if (m_elementValueCache.ContainsKey(p1))
		{
			return m_elementValueCache.get_Item(p1);
		}
		return 0;
	}

	protected void _0024Gic()
	{
		int p = _0024Vne();
		m_propertyProvider._0024Iic(p);
	}

	protected void _0024hic()
	{
		m_propertyProvider._0024jic(m_itemInfo.InstanceInfo.EvolveTimes);
	}

	protected void _0024Hic()
	{
		m_elementValueCache.Clear();
		m_elementValueCache.set_Item(m_itemInfo.InstanceInfo.OriginElement, m_config.InitialElemValue);
		foreach (SBSectHuanShouCrystalTermInfo term in m_itemInfo.InstanceInfo.TermList)
		{
			if (term == null || !_0024Zne(term.SlotIdx))
			{
				continue;
			}
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(term.TermType);
			if (configDataSBSectHuanShouCrystalTermInfo != null && configDataSBSectHuanShouCrystalTermInfo.m_rarity2EffectDict.TryGetValue(term.Rarity, out var value) && value.PropertyValue.Count != 0)
			{
				int num = value.PropertyValue.get_Item(0);
				ActorSign actorSign = ActorSign.ActorSign_None;
				switch (configDataSBSectHuanShouCrystalTermInfo.TermFuncType)
				{
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementFire:
					actorSign = ActorSign.ActorSign_Fire;
					break;
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementIce:
					actorSign = ActorSign.ActorSign_Ice;
					break;
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementElectricity:
					actorSign = ActorSign.ActorSign_Electricity;
					break;
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementLight:
					actorSign = ActorSign.ActorSign_Light;
					break;
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementShadow:
					actorSign = ActorSign.ActorSign_Shadow;
					break;
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_ElemementDusk:
					actorSign = ActorSign.ActorSign_Dusk;
					break;
				default:
					continue;
				}
				if (m_elementValueCache.ContainsKey(actorSign))
				{
					m_elementValueCache.get_Item(actorSign) += num;
				}
				else
				{
					m_elementValueCache.set_Item(actorSign, num);
				}
			}
		}
	}
}

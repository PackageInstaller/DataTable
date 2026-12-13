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

	private Action<SBSectHuanShouCrystalItemInfo> _0024qmb;

	protected ConfigDataSBSectHuanShouCrystalInfo m_config;

	protected Dictionary<ActorSign, int> m_elementValueCache = new Dictionary<ActorSign, int>();

	public SBSectHuanShouCrystalInstance(SBSectHuanShouCrystalItemInfo _1, ISBSectHuanShouCrystalInstanceEnv _1)
	{
		m_itemInfo = _1;
		m_env = _1;
		m_config = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalInfo(m_itemInfo.m_itemId);
		m_propertyProvider = new SBSectHuanShouCrystalBasicPropertyProvider(m_itemInfo.m_itemId);
		_0024tEc();
		_0024TEc();
		_0024uEc();
		m_propertiesCalculaterBase = m_env._0024vfe();
		m_propertiesCalculaterBase._0024mw(m_propertyProvider);
	}

	public SBSectHuanShouCrystalInfo _0024OEc()
	{
		return m_itemInfo.InstanceInfo._0024Ulb();
	}

	public void _0024pEc(Action<SBSectHuanShouCrystalItemInfo> _1)
	{
		_0024qmb = (Action<SBSectHuanShouCrystalItemInfo>)Delegate.Combine(_0024qmb, _1);
	}

	public void _0024PEc(int _1)
	{
		m_itemInfo.InstanceInfo.TotalExp = _1;
		int levelNeedAccumulateExp = ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelNeedAccumulateExp(ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetMaxLevel());
		if (m_itemInfo.InstanceInfo.TotalExp > levelNeedAccumulateExp)
		{
			m_itemInfo.InstanceInfo.TotalExp = levelNeedAccumulateExp;
		}
		_0024tEc();
		if (_0024qmb != null)
		{
			_0024qmb(m_itemInfo);
		}
	}

	public void _0024qEc(int _1)
	{
		m_itemInfo.InstanceInfo.EvolveTimes = _1;
		_0024tEc();
		_0024TEc();
		_0024uEc();
		if (_0024qmb != null)
		{
			_0024qmb(m_itemInfo);
		}
	}

	public void _0024QEc(int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		if (_1 > 0)
		{
			SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo = m_itemInfo.InstanceInfo.TermList.Find((SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo2) => sBSectHuanShouCrystalTermInfo2 != null && _1.SlotIdx == sBSectHuanShouCrystalTermInfo2.SlotIdx);
			if (sBSectHuanShouCrystalTermInfo == null)
			{
				m_itemInfo.InstanceInfo.TermList.Add(_1);
			}
			else
			{
				sBSectHuanShouCrystalTermInfo.Rarity = _1.Rarity;
				sBSectHuanShouCrystalTermInfo.TermType = _1.TermType;
			}
			_0024uEc();
			if (_0024qmb != null)
			{
				_0024qmb(m_itemInfo);
			}
		}
	}

	public void _0024rEc(int _1)
	{
		if (!m_itemInfo.InstanceInfo.RemovedTermTypes.Contains(_1))
		{
			m_itemInfo.InstanceInfo.RemovedTermTypes.Add(_1);
			if (_0024qmb != null)
			{
				_0024qmb(m_itemInfo);
			}
		}
	}

	public void _0024REc(SBSectHuanShouCrystalTermInfo _1)
	{
		m_itemInfo.InstanceInfo.ReforgeTerm = _1;
		if (_0024qmb != null)
		{
			_0024qmb(m_itemInfo);
		}
	}

	public SBSectHuanShouCrystalTermInfo _0024yFe()
	{
		return m_itemInfo.InstanceInfo.ReforgeTerm;
	}

	public Fix64 _0024sEc(PropertiesId _1)
	{
		return m_propertiesCalculaterBase._0024ubC(_1);
	}

	public int _0024tFe()
	{
		return m_itemInfo.InstanceInfo.CrystalId;
	}

	public ConfigDataSBSectHuanShouCrystalInfo _0024TFe()
	{
		return m_config;
	}

	public long _0024uFe()
	{
		return m_itemInfo.InstanceId;
	}

	public int _0024UFe()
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

	public static int _0024SEc(SBSectHuanShouCrystalItemInfo _1)
	{
		int levelByExp = ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelByExp(_1.InstanceInfo.TotalExp);
		int maxLevel = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalInfo(_1.m_itemId).GetMaxLevel(_1.InstanceInfo.EvolveTimes);
		int num = levelByExp;
		if (num > maxLevel)
		{
			num = maxLevel;
		}
		return num;
	}

	public int _0024vFe()
	{
		return m_itemInfo.InstanceInfo.EvolveTimes;
	}

	public int _0024VFe()
	{
		return m_itemInfo.InstanceInfo.TotalExp;
	}

	public int _0024wFe()
	{
		int levelNeedAccumulateExp = ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelNeedAccumulateExp(_0024UFe());
		return m_itemInfo.InstanceInfo.TotalExp - levelNeedAccumulateExp;
	}

	public List<int> _0024WFe()
	{
		return m_itemInfo.InstanceInfo.RemovedTermTypes;
	}

	public bool _0024xFe()
	{
		return m_itemInfo.InstanceInfo.IsReset;
	}

	public List<SBSectHuanShouCrystalTermInfo> _0024XFe()
	{
		return m_itemInfo.InstanceInfo.TermList;
	}

	public bool _0024YFe(int _1)
	{
		if (_1 == 1)
		{
			return true;
		}
		for (int i = 1; i <= m_itemInfo.InstanceInfo.EvolveTimes; i++)
		{
			if (ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(i).UnLockAbilityIndex == _1)
			{
				return true;
			}
		}
		return false;
	}

	public BagItem _0024zFe()
	{
		return m_itemInfo;
	}

	public Fix64 _0024ZFe()
	{
		return m_propertiesCalculaterBase._0024ubC(PropertiesId.PropertiesId_HpBaseMax);
	}

	public Fix64 _0024age()
	{
		return m_propertiesCalculaterBase._0024ubC(PropertiesId.PropertiesId_AttackBase);
	}

	public Fix64 _0024Age()
	{
		return m_propertiesCalculaterBase._0024ubC(PropertiesId.PropertiesId_PhysicDefendBase);
	}

	public Fix64 _0024bge()
	{
		return m_propertiesCalculaterBase._0024ubC(PropertiesId.PropertiesId_SpiritBase);
	}

	public Fix64 _0024Bge()
	{
		return m_propertiesCalculaterBase._0024ubC(PropertiesId.PropertiesId_MagicDefendBase);
	}

	public Fix64 _0024cge()
	{
		return m_propertiesCalculaterBase._0024ubC(PropertiesId.PropertiesId_CriticalRateBase_S);
	}

	public int _0024Cge(ActorSign _1)
	{
		if (m_elementValueCache.ContainsKey(_1))
		{
			return m_elementValueCache.get_Item(_1);
		}
		return 0;
	}

	protected void _0024tEc()
	{
		int num = _0024UFe();
		m_propertyProvider._0024vEc(num);
	}

	protected void _0024TEc()
	{
		m_propertyProvider._0024VEc(m_itemInfo.InstanceInfo.EvolveTimes);
	}

	protected void _0024uEc()
	{
		m_elementValueCache.Clear();
		m_elementValueCache.set_Item(m_itemInfo.InstanceInfo.OriginElement, m_config.InitialElemValue);
		foreach (SBSectHuanShouCrystalTermInfo term in m_itemInfo.InstanceInfo.TermList)
		{
			if (term == null || !_0024YFe(term.SlotIdx))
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

using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouPrefabCommonInfo : ISBSectHuanShouPrefabCommonInfo
{
	protected SBSectHuanShouPrefabBasicPropertyProvider m_basicProvider;

	protected SBSectHuanShouPrefabCrystalPropertyProvider m_crystalProvider;

	protected PropertiesCalculater m_propertiesCalculater;

	protected int m_level;

	protected ISBSectHuanShouCommonInfoProviderEnv m_env;

	public SBSectHuanShouPrefabCommonInfo(ISBSectHuanShouCommonInfoProviderEnv _1)
	{
		m_env = _1;
		m_basicProvider = new SBSectHuanShouPrefabBasicPropertyProvider();
		m_crystalProvider = new SBSectHuanShouPrefabCrystalPropertyProvider();
		m_propertiesCalculater = m_env._0024vfe();
		m_propertiesCalculater._0024mw(m_basicProvider);
		m_propertiesCalculater._0024mw(m_crystalProvider);
	}

	public SBSectHuanShouBattleInstanceInfo _0024efc()
	{
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = new SBSectHuanShouBattleInstanceInfo();
		sBSectHuanShouBattleInstanceInfo.HuanShouId = _0024rge();
		sBSectHuanShouBattleInstanceInfo.Level = _0024sge();
		foreach (PropertiesId item in SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdBase)
		{
			sBSectHuanShouBattleInstanceInfo.PropertyInfo.set_Item(item, _0024ffc(item));
		}
		foreach (PropertiesId item2 in SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdAdd)
		{
			sBSectHuanShouBattleInstanceInfo.PropertyInfo.set_Item(item2, _0024ffc(item2));
		}
		foreach (PropertiesId item3 in SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdMult)
		{
			sBSectHuanShouBattleInstanceInfo.PropertyInfo.set_Item(item3, _0024ffc(item3));
		}
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Fire, _0024Zge(ActorSign.ActorSign_Fire));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Ice, _0024Zge(ActorSign.ActorSign_Ice));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Electricity, _0024Zge(ActorSign.ActorSign_Electricity));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Light, _0024Zge(ActorSign.ActorSign_Light));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Shadow, _0024Zge(ActorSign.ActorSign_Shadow));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Dusk, _0024Zge(ActorSign.ActorSign_Dusk));
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SBSectHuanShouCrystalInstance item4 in m_env._0024Qge())
		{
			if (item4 == null)
			{
				continue;
			}
			foreach (SBSectHuanShouCrystalTermInfo item5 in item4._0024XFe())
			{
				if (item5 == null || !item4._0024YFe(item5.SlotIdx))
				{
					continue;
				}
				ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item5.TermType);
				if (configDataSBSectHuanShouCrystalTermInfo != null && configDataSBSectHuanShouCrystalTermInfo.TermFuncType == SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_AddBuff)
				{
					if (dictionary.ContainsKey(item5.TermType))
					{
						dictionary.set_Item(item5.TermType, Math.Max(dictionary.get_Item(item5.TermType), (int)item5.Rarity));
					}
					else
					{
						dictionary.set_Item(item5.TermType, (int)item5.Rarity);
					}
				}
			}
		}
		foreach (KeyValuePair<int, int> item6 in dictionary)
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo2 = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item6.Key);
			if (configDataSBSectHuanShouCrystalTermInfo2 == null)
			{
				continue;
			}
			ConfigDataSBSectHuanShouCrystalTermEffectInfo effectInfoByRarity = configDataSBSectHuanShouCrystalTermInfo2.GetEffectInfoByRarity((SBSectHuanShouCrystalTermRarity)item6.Value);
			if (effectInfoByRarity == null)
			{
				continue;
			}
			foreach (int buff in effectInfoByRarity.BuffList)
			{
				sBSectHuanShouBattleInstanceInfo.CrystalTermBuffList.Add(buff);
			}
		}
		if (_0024Rge())
		{
			ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(_0024qge());
			if (configDataSBSectHuanShouCrystalPlateInfo != null)
			{
				sBSectHuanShouBattleInstanceInfo.CrystalPlateBuffList.Add(configDataSBSectHuanShouCrystalPlateInfo.FeatureBuff);
			}
		}
		return sBSectHuanShouBattleInstanceInfo;
	}

	public void _0024Efc()
	{
		m_level = 1;
		List<SBSectHuanShouCrystalInstance> list = m_env._0024Qge();
		if (list.Count == 0 || list.get_Item(0) == null)
		{
			m_level = 1;
		}
		else
		{
			m_level = list.get_Item(0)._0024UFe();
		}
		m_basicProvider._0024Afc(_0024rge(), m_level);
		m_crystalProvider._0024Cfc(_0024rge(), list);
	}

	public int _0024rge()
	{
		return m_env._0024Pge();
	}

	public int _0024qge()
	{
		return m_env._0024qge();
	}

	public List<SBSectHuanShouCrystalInstance> _0024Qge()
	{
		return m_env._0024Qge();
	}

	public bool _0024Rge()
	{
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(_0024qge());
		if (configDataSBSectHuanShouCrystalPlateInfo == null)
		{
			return false;
		}
		List<SBSectHuanShouCrystalInstance> list = _0024Qge();
		for (int i = 0; i < configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.Count; i++)
		{
			switch (configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).Type)
			{
			case SBSectHuanShouCrystalPlateActiveConditionType.SBSectHuanShouCrystalPlateActiveConditionType_CrystalTypeAmount:
			{
				int p4 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P1;
				int p5 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P2;
				int p6 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P3;
				int num2 = 0;
				for (int k = 0; k < _0024Qge().Count; k++)
				{
					if (list.get_Item(k) != null && list.get_Item(k)._0024TFe().Type == (SBSectHuanShouCrystalType)p4 && (p6 != 1 || k == 0) && (p6 != 2 || k != 0))
					{
						num2++;
					}
				}
				if (num2 < p5)
				{
					return false;
				}
				break;
			}
			case SBSectHuanShouCrystalPlateActiveConditionType.SBSectHuanShouCrystalPlateActiveConditionType_TotalElementAmount:
			{
				int p = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P1;
				int p2 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P2;
				int p3 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P3;
				int num = 0;
				for (int j = 0; j < list.Count; j++)
				{
					if (list.get_Item(j) != null && (p3 != 1 || j == 0) && (p3 != 2 || j != 0))
					{
						num += list.get_Item(j)._0024Cge((ActorSign)p);
					}
				}
				if (num < p2)
				{
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	public int _0024sge()
	{
		return m_level;
	}

	public Fix64 _0024Sge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_MovePointBaseMax);
	}

	public SkillFormType _0024tge()
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_0024rge());
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			return SkillFormType.SkillFormType_None;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
		if (configDataCharacterInfo == null)
		{
			return SkillFormType.SkillFormType_None;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillInfo(configDataCharacterInfo.InitNormalSkillId)?.GridSelectFormType ?? SkillFormType.SkillFormType_None;
	}

	public Fix64 _0024Tge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_HpMaxWhite_F);
	}

	public Fix64 _0024uge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_HpMax_F);
	}

	public Fix64 _0024Uge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_AttackWhite_F);
	}

	public Fix64 _0024vge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 _0024Vge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_PhysicDefendWhite_F);
	}

	public Fix64 _0024wge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024Wge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_SpiritWhite_F);
	}

	public Fix64 _0024xge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024Xge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_MagicDefendWhite_F);
	}

	public Fix64 _0024yge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024Yge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_CriticalRateWhite_F);
	}

	public Fix64 _0024zge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public int _0024Zge(ActorSign _1)
	{
		int num = 0;
		foreach (SBSectHuanShouCrystalInstance item in m_env._0024Qge())
		{
			if (item != null)
			{
				num += item._0024Cge(_1);
			}
		}
		return num;
	}

	public List<KeyValuePair<int, int>> _0024aGe()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SBSectHuanShouCrystalInstance item in m_env._0024Qge())
		{
			if (item == null)
			{
				continue;
			}
			foreach (SBSectHuanShouCrystalTermInfo item2 in item._0024XFe())
			{
				if (item2 == null || !item._0024YFe(item2.SlotIdx))
				{
					continue;
				}
				ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item2.TermType);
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
					ConfigDataSBSectHuanShouCrystalTermEffectInfo effectInfoByRarity = configDataSBSectHuanShouCrystalTermInfo.GetEffectInfoByRarity(item2.Rarity);
					if (effectInfoByRarity != null && effectInfoByRarity.PropertyValue.Count != 0)
					{
						int num = configDataSBSectHuanShouCrystalTermInfo.GetEffectInfoByRarity(item2.Rarity).PropertyValue.get_Item(0);
						if (dictionary.ContainsKey(item2.TermType))
						{
							dictionary.get_Item(item2.TermType) += num;
						}
						else
						{
							dictionary.set_Item(item2.TermType, num);
						}
					}
					break;
				}
				case SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_AddBuff:
					if (dictionary.ContainsKey(item2.TermType))
					{
						dictionary.set_Item(item2.TermType, Math.Max(dictionary.get_Item(item2.TermType), (int)item2.Rarity));
					}
					else
					{
						dictionary.set_Item(item2.TermType, (int)item2.Rarity);
					}
					break;
				}
			}
		}
		return dictionary.ToList();
	}

	public Fix64 _0024ffc(PropertiesId _1)
	{
		return m_propertiesCalculater._0024ubC(_1);
	}
}

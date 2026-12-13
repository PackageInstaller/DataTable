using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouPrefabInstance : ISBSectHuanShouPrefabInstance
{
	protected ISBSectHuanShouPrefabInstanceEnv m_env;

	protected readonly SBSectHuanShouPrefabInfo m_info;

	protected SBSectHuanShouPrefabBasicPropertyProvider m_basicProvider;

	protected SBSectHuanShouPrefabCrystalPropertyProvider m_crystalProvider;

	protected PropertiesCalculater m_propertiesCalculater;

	protected List<SBSectHuanShouCrystalInstance> m_equipCrystals = new List<SBSectHuanShouCrystalInstance>();

	protected int m_level;

	public SBSectHuanShouPrefabInstance(SBSectHuanShouPrefabInfo _1, ISBSectHuanShouPrefabInstanceEnv _1)
	{
		m_info = _1;
		m_env = _1;
		m_basicProvider = new SBSectHuanShouPrefabBasicPropertyProvider();
		m_crystalProvider = new SBSectHuanShouPrefabCrystalPropertyProvider();
		_0024XEc();
		m_propertiesCalculater = m_env._0024vfe();
		m_propertiesCalculater._0024mw(m_basicProvider);
		m_propertiesCalculater._0024mw(m_crystalProvider);
	}

	public SBSectHuanShouBattleInstanceInfo _0024xEc()
	{
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = new SBSectHuanShouBattleInstanceInfo();
		sBSectHuanShouBattleInstanceInfo.HuanShouId = m_info.HuanShouId;
		sBSectHuanShouBattleInstanceInfo.Level = _0024Gge();
		foreach (PropertiesId item in SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdAdd)
		{
			sBSectHuanShouBattleInstanceInfo.PropertyInfo.set_Item(item, _0024afc(item));
		}
		foreach (PropertiesId item2 in SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdMult)
		{
			sBSectHuanShouBattleInstanceInfo.PropertyInfo.set_Item(item2, _0024afc(item2));
		}
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Fire, _0024Oge(ActorSign.ActorSign_Fire));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Ice, _0024Oge(ActorSign.ActorSign_Ice));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Electricity, _0024Oge(ActorSign.ActorSign_Electricity));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Light, _0024Oge(ActorSign.ActorSign_Light));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Shadow, _0024Oge(ActorSign.ActorSign_Shadow));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Dusk, _0024Oge(ActorSign.ActorSign_Dusk));
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SBSectHuanShouCrystalInstance equipCrystal in m_equipCrystals)
		{
			if (equipCrystal == null)
			{
				continue;
			}
			foreach (SBSectHuanShouCrystalTermInfo item3 in equipCrystal._0024XFe())
			{
				if (item3 == null || !equipCrystal._0024YFe(item3.SlotIdx))
				{
					continue;
				}
				ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item3.TermType);
				if (configDataSBSectHuanShouCrystalTermInfo != null && configDataSBSectHuanShouCrystalTermInfo.TermFuncType == SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_AddBuff)
				{
					if (dictionary.ContainsKey(item3.TermType))
					{
						dictionary.set_Item(item3.TermType, Math.Max(dictionary.get_Item(item3.TermType), (int)item3.Rarity));
					}
					else
					{
						dictionary.set_Item(item3.TermType, (int)item3.Rarity);
					}
				}
			}
		}
		foreach (KeyValuePair<int, int> item4 in dictionary)
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo2 = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item4.Key);
			if (configDataSBSectHuanShouCrystalTermInfo2 == null)
			{
				continue;
			}
			ConfigDataSBSectHuanShouCrystalTermEffectInfo effectInfoByRarity = configDataSBSectHuanShouCrystalTermInfo2.GetEffectInfoByRarity((SBSectHuanShouCrystalTermRarity)item4.Value);
			if (effectInfoByRarity == null)
			{
				continue;
			}
			foreach (int buff in effectInfoByRarity.BuffList)
			{
				sBSectHuanShouBattleInstanceInfo.CrystalTermBuffList.Add(buff);
			}
		}
		if (_0024gge())
		{
			ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(_0024fge());
			if (configDataSBSectHuanShouCrystalPlateInfo != null)
			{
				sBSectHuanShouBattleInstanceInfo.CrystalPlateBuffList.Add(configDataSBSectHuanShouCrystalPlateInfo.FeatureBuff);
			}
		}
		return sBSectHuanShouBattleInstanceInfo;
	}

	public void _0024XEc()
	{
		m_level = 1;
		m_equipCrystals.Clear();
		for (int i = 0; i < SelfBuildHelper4HuanShou.s_HuanShouCrystalSlotCount; i++)
		{
			m_equipCrystals.Add(null);
		}
		int crystalPlanIdx = m_info.CrystalPlanIdx;
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = m_env._0024ufe(crystalPlanIdx);
		if (sBSectHuanShouCrystalPlanInfo != null)
		{
			for (int j = 0; j < sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count; j++)
			{
				m_equipCrystals.set_Item(j, m_env._0024Tfe(sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.get_Item(j)));
			}
			if (m_equipCrystals.Count == 0 || m_equipCrystals.get_Item(0) == null)
			{
				m_level = 1;
			}
			else
			{
				m_level = m_equipCrystals.get_Item(0)._0024UFe();
			}
		}
		m_basicProvider._0024Afc(m_info.HuanShouId, m_level);
		m_crystalProvider._0024Cfc(m_info.HuanShouId, m_equipCrystals);
	}

	public string _0024Dge()
	{
		if (m_info == null)
		{
			return string.Empty;
		}
		return m_info.PrefabName;
	}

	public int _0024ege()
	{
		if (m_info == null)
		{
			return 0;
		}
		return m_info.HuanShouId;
	}

	public int _0024Ege()
	{
		if (m_info == null)
		{
			return 0;
		}
		return m_info.CrystalPlanIdx;
	}

	public int _0024fge()
	{
		int num = _0024Ege();
		return m_env._0024ufe(num)?.PlateId ?? 0;
	}

	public List<long> _0024yEc()
	{
		int num = _0024Ege();
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = m_env._0024ufe(num);
		if (sBSectHuanShouCrystalPlanInfo == null)
		{
			return new List<long>();
		}
		return sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList;
	}

	public List<SBSectHuanShouCrystalInstance> _0024Fge()
	{
		return m_equipCrystals;
	}

	public bool _0024gge()
	{
		int num = _0024Ege();
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = m_env._0024ufe(num);
		if (sBSectHuanShouCrystalPlanInfo == null)
		{
			return false;
		}
		if (sBSectHuanShouCrystalPlanInfo.PlateId == 0)
		{
			return false;
		}
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(sBSectHuanShouCrystalPlanInfo.PlateId);
		if (configDataSBSectHuanShouCrystalPlateInfo == null)
		{
			return false;
		}
		for (int i = 0; i < configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.Count; i++)
		{
			switch (configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).Type)
			{
			case SBSectHuanShouCrystalPlateActiveConditionType.SBSectHuanShouCrystalPlateActiveConditionType_CrystalTypeAmount:
			{
				int p4 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P1;
				int p5 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P2;
				int p6 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P3;
				int num3 = 0;
				for (int k = 0; k < m_equipCrystals.Count; k++)
				{
					if (m_equipCrystals.get_Item(k) != null && m_equipCrystals.get_Item(k)._0024TFe().Type == (SBSectHuanShouCrystalType)p4 && (p6 != 1 || k == 0) && (p6 != 2 || k != 0))
					{
						num3++;
					}
				}
				if (num3 < p5)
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
				int num2 = 0;
				for (int j = 0; j < m_equipCrystals.Count; j++)
				{
					if (m_equipCrystals.get_Item(j) != null && (p3 != 1 || j == 0) && (p3 != 2 || j != 0))
					{
						num2 += m_equipCrystals.get_Item(j)._0024Cge((ActorSign)p);
					}
				}
				if (num2 < p2)
				{
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	public int _0024Gge()
	{
		return m_level;
	}

	public bool _0024hge()
	{
		return m_info.IsSavedAsPrefab;
	}

	public Fix64 _0024Hge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_MovePointBaseMax);
	}

	public SkillFormType _0024ige()
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(m_info.HuanShouId);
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

	public Fix64 _0024Ige()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_HpMaxWhite_F);
	}

	public Fix64 _0024jge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_HpMax_F);
	}

	public Fix64 _0024Jge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_AttackWhite_F);
	}

	public Fix64 _0024kge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 _0024Kge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_PhysicDefendWhite_F);
	}

	public Fix64 _0024lge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024Lge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_SpiritWhite_F);
	}

	public Fix64 _0024mge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024Mge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_MagicDefendWhite_F);
	}

	public Fix64 _0024nge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024Nge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_CriticalRateWhite_F);
	}

	public Fix64 _0024oge()
	{
		return m_propertiesCalculater._0024ubC(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public int _0024Oge(ActorSign _1)
	{
		int num = 0;
		foreach (SBSectHuanShouCrystalInstance equipCrystal in m_equipCrystals)
		{
			if (equipCrystal != null)
			{
				num += equipCrystal._0024Cge(_1);
			}
		}
		return num;
	}

	public int _0024YEc()
	{
		return m_info.PrefabIdx;
	}

	public List<KeyValuePair<int, int>> _0024pge()
	{
		return m_env._0024dge(m_info.CrystalPlanIdx);
	}

	public bool _0024zEc()
	{
		if (m_info.HuanShouId == 0 || m_info.CrystalPlanIdx == -1)
		{
			return false;
		}
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = m_env._0024ufe(m_info.CrystalPlanIdx);
		if (sBSectHuanShouCrystalPlanInfo == null || !sBSectHuanShouCrystalPlanInfo._0024vlb())
		{
			return false;
		}
		return true;
	}

	public SBSectHuanShouSnapshotInfo _0024ZEc()
	{
		SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = new SBSectHuanShouSnapshotInfo();
		sBSectHuanShouSnapshotInfo.CrystalPlateId = _0024fge();
		sBSectHuanShouSnapshotInfo.HuanShouId = m_info.HuanShouId;
		for (int i = 0; i < SelfBuildHelper4HuanShou.s_HuanShouCrystalSlotCount; i++)
		{
			sBSectHuanShouSnapshotInfo.CrystalSlotSnapshots.Add(null);
		}
		for (int j = 0; j < m_equipCrystals.Count; j++)
		{
			if (m_equipCrystals.get_Item(j) != null)
			{
				sBSectHuanShouSnapshotInfo.CrystalSlotSnapshots.set_Item(j, m_equipCrystals.get_Item(j)._0024OEc());
			}
		}
		return sBSectHuanShouSnapshotInfo;
	}

	public Fix64 _0024afc(PropertiesId _1)
	{
		return m_propertiesCalculater._0024ubC(_1);
	}
}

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

	public SBSectHuanShouPrefabInstance(SBSectHuanShouPrefabInfo p1, ISBSectHuanShouPrefabInstanceEnv p2)
	{
		m_info = p1;
		m_env = p2;
		m_basicProvider = new SBSectHuanShouPrefabBasicPropertyProvider();
		m_crystalProvider = new SBSectHuanShouPrefabCrystalPropertyProvider();
		_0024lic();
		m_propertiesCalculater = m_env._0024wMe();
		m_propertiesCalculater._0024nw(m_basicProvider);
		m_propertiesCalculater._0024nw(m_crystalProvider);
	}

	public SBSectHuanShouBattleInstanceInfo _0024Kic()
	{
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = new SBSectHuanShouBattleInstanceInfo();
		sBSectHuanShouBattleInstanceInfo.HuanShouId = m_info.HuanShouId;
		sBSectHuanShouBattleInstanceInfo.Level = _0024HNe();
		foreach (PropertiesId item in SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdAdd)
		{
			sBSectHuanShouBattleInstanceInfo.PropertyInfo.set_Item(item, _0024Nic(item));
		}
		foreach (PropertiesId item2 in SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdMult)
		{
			sBSectHuanShouBattleInstanceInfo.PropertyInfo.set_Item(item2, _0024Nic(item2));
		}
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Fire, _0024PNe(ActorSign.ActorSign_Fire));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Ice, _0024PNe(ActorSign.ActorSign_Ice));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Electricity, _0024PNe(ActorSign.ActorSign_Electricity));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Light, _0024PNe(ActorSign.ActorSign_Light));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Shadow, _0024PNe(ActorSign.ActorSign_Shadow));
		sBSectHuanShouBattleInstanceInfo.ElementInfo.set_Item(ActorSign.ActorSign_Dusk, _0024PNe(ActorSign.ActorSign_Dusk));
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SBSectHuanShouCrystalInstance equipCrystal in m_equipCrystals)
		{
			if (equipCrystal == null)
			{
				continue;
			}
			foreach (SBSectHuanShouCrystalTermInfo item3 in equipCrystal._0024Yne())
			{
				if (item3 == null || !equipCrystal._0024Zne(item3.SlotIdx))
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
		if (_0024hNe())
		{
			ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(_0024gNe());
			if (configDataSBSectHuanShouCrystalPlateInfo != null)
			{
				sBSectHuanShouBattleInstanceInfo.CrystalPlateBuffList.Add(configDataSBSectHuanShouCrystalPlateInfo.FeatureBuff);
			}
		}
		return sBSectHuanShouBattleInstanceInfo;
	}

	public void _0024lic()
	{
		m_level = 1;
		m_equipCrystals.Clear();
		for (int i = 0; i < SelfBuildHelper4HuanShou.s_HuanShouCrystalSlotCount; i++)
		{
			m_equipCrystals.Add(null);
		}
		int crystalPlanIdx = m_info.CrystalPlanIdx;
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = m_env._0024vMe(crystalPlanIdx);
		if (sBSectHuanShouCrystalPlanInfo != null)
		{
			for (int j = 0; j < sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count; j++)
			{
				m_equipCrystals.set_Item(j, m_env._0024UMe(sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.get_Item(j)));
			}
			if (m_equipCrystals.Count == 0 || m_equipCrystals.get_Item(0) == null)
			{
				m_level = 1;
			}
			else
			{
				m_level = m_equipCrystals.get_Item(0)._0024Vne();
			}
		}
		m_basicProvider._0024oic(m_info.HuanShouId, m_level);
		m_crystalProvider._0024qic(m_info.HuanShouId, m_equipCrystals);
	}

	public string _0024ENe()
	{
		if (m_info == null)
		{
			return string.Empty;
		}
		return m_info.PrefabName;
	}

	public int _0024fNe()
	{
		if (m_info == null)
		{
			return 0;
		}
		return m_info.HuanShouId;
	}

	public int _0024FNe()
	{
		if (m_info == null)
		{
			return 0;
		}
		return m_info.CrystalPlanIdx;
	}

	public int _0024gNe()
	{
		int p = _0024FNe();
		return m_env._0024vMe(p)?.PlateId ?? 0;
	}

	public List<long> _0024Lic()
	{
		int p = _0024FNe();
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = m_env._0024vMe(p);
		if (sBSectHuanShouCrystalPlanInfo == null)
		{
			return new List<long>();
		}
		return sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList;
	}

	public List<SBSectHuanShouCrystalInstance> _0024GNe()
	{
		return m_equipCrystals;
	}

	public bool _0024hNe()
	{
		int p = _0024FNe();
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = m_env._0024vMe(p);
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
				int p5 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P1;
				int p6 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P2;
				int p7 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P3;
				int num2 = 0;
				for (int k = 0; k < m_equipCrystals.Count; k++)
				{
					if (m_equipCrystals.get_Item(k) != null && m_equipCrystals.get_Item(k)._0024Une().Type == (SBSectHuanShouCrystalType)p5 && (p7 != 1 || k == 0) && (p7 != 2 || k != 0))
					{
						num2++;
					}
				}
				if (num2 < p6)
				{
					return false;
				}
				break;
			}
			case SBSectHuanShouCrystalPlateActiveConditionType.SBSectHuanShouCrystalPlateActiveConditionType_TotalElementAmount:
			{
				int p2 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P1;
				int p3 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P2;
				int p4 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(i).P3;
				int num = 0;
				for (int j = 0; j < m_equipCrystals.Count; j++)
				{
					if (m_equipCrystals.get_Item(j) != null && (p4 != 1 || j == 0) && (p4 != 2 || j != 0))
					{
						num += m_equipCrystals.get_Item(j)._0024DNe((ActorSign)p2);
					}
				}
				if (num < p3)
				{
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	public int _0024HNe()
	{
		return m_level;
	}

	public bool _0024iNe()
	{
		return m_info.IsSavedAsPrefab;
	}

	public Fix64 _0024INe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_MovePointBaseMax);
	}

	public SkillFormType _0024jNe()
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

	public Fix64 _0024JNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_HpMaxWhite_F);
	}

	public Fix64 _0024kNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_HpMax_F);
	}

	public Fix64 _0024KNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_AttackWhite_F);
	}

	public Fix64 _0024lNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 _0024LNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_PhysicDefendWhite_F);
	}

	public Fix64 _0024mNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024MNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_SpiritWhite_F);
	}

	public Fix64 _0024nNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024NNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_MagicDefendWhite_F);
	}

	public Fix64 _0024oNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024ONe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_CriticalRateWhite_F);
	}

	public Fix64 _0024pNe()
	{
		return m_propertiesCalculater._0024LGC(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public int _0024PNe(ActorSign p1)
	{
		int num = 0;
		foreach (SBSectHuanShouCrystalInstance equipCrystal in m_equipCrystals)
		{
			if (equipCrystal != null)
			{
				num += equipCrystal._0024DNe(p1);
			}
		}
		return num;
	}

	public int _0024mic()
	{
		return m_info.PrefabIdx;
	}

	public List<KeyValuePair<int, int>> _0024qNe()
	{
		return m_env._0024eNe(m_info.CrystalPlanIdx);
	}

	public bool _0024Mic()
	{
		if (m_info.HuanShouId == 0 || m_info.CrystalPlanIdx == -1)
		{
			return false;
		}
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = m_env._0024vMe(m_info.CrystalPlanIdx);
		if (sBSectHuanShouCrystalPlanInfo == null || !sBSectHuanShouCrystalPlanInfo._0024Emb())
		{
			return false;
		}
		return true;
	}

	public SBSectHuanShouSnapshotInfo _0024nic()
	{
		SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = new SBSectHuanShouSnapshotInfo();
		sBSectHuanShouSnapshotInfo.CrystalPlateId = _0024gNe();
		sBSectHuanShouSnapshotInfo.HuanShouId = m_info.HuanShouId;
		for (int i = 0; i < SelfBuildHelper4HuanShou.s_HuanShouCrystalSlotCount; i++)
		{
			sBSectHuanShouSnapshotInfo.CrystalSlotSnapshots.Add(null);
		}
		for (int j = 0; j < m_equipCrystals.Count; j++)
		{
			if (m_equipCrystals.get_Item(j) != null)
			{
				sBSectHuanShouSnapshotInfo.CrystalSlotSnapshots.set_Item(j, m_equipCrystals.get_Item(j)._0024cic());
			}
		}
		return sBSectHuanShouSnapshotInfo;
	}

	public Fix64 _0024Nic(PropertiesId p1)
	{
		return m_propertiesCalculater._0024LGC(p1);
	}
}

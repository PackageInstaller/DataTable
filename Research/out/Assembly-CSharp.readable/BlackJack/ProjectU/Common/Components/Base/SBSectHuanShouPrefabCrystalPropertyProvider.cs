using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouPrefabCrystalPropertyProvider : CommonPropertiesProvider
{
	protected int m_huanshouId;

	protected List<SBSectHuanShouCrystalInstance> m_equipCrystals = new List<SBSectHuanShouCrystalInstance>();

	public void _0024qic(int p1, List<SBSectHuanShouCrystalInstance> p2)
	{
		m_huanshouId = p1;
		m_equipCrystals = p2;
		_0024Qic();
	}

	private void _0024Qic()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024ric();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024ric()
	{
		_0024wBb();
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(m_huanshouId);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			return;
		}
		for (int i = 0; i < m_equipCrystals.Count; i++)
		{
			if (m_equipCrystals.get_Item(i) == null)
			{
				continue;
			}
			SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = m_equipCrystals.get_Item(i);
			for (int j = 0; j < SelfBuildHelper4HuanShou.s_HuanShouBaseStatusCount; j++)
			{
				int num = configDataSBSectHuanShouBaseInfo.InheritRate.get_Item(j);
				Fix64 fix = sBSectHuanShouCrystalInstance._0024Fic(SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdBase.get_Item(j));
				double num2 = 1.0;
				if (i == 0)
				{
					num2 = 1.5;
				}
				int value = (int)((double)((int)(long)fix * num) / 100.0 * num2);
				_0024UBb(new CommonPropertyInfo
				{
					Id = SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdAdd.get_Item(j),
					Value = value
				});
			}
			foreach (SBSectHuanShouCrystalTermInfo item in sBSectHuanShouCrystalInstance._0024Yne())
			{
				if (item == null || !sBSectHuanShouCrystalInstance._0024Zne(item.SlotIdx))
				{
					continue;
				}
				ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item.TermType);
				if (SelfBuildHelper4HuanShou.s_TermFuncType2Property.TryGetValue(configDataSBSectHuanShouCrystalTermInfo.TermFuncType, out var value2))
				{
					ConfigDataSBSectHuanShouCrystalTermEffectInfo effectInfoByRarity = configDataSBSectHuanShouCrystalTermInfo.GetEffectInfoByRarity(item.Rarity);
					if (effectInfoByRarity != null && effectInfoByRarity.PropertyValue.Count != 0)
					{
						_0024UBb(new CommonPropertyInfo
						{
							Id = value2,
							Value = effectInfoByRarity.PropertyValue.get_Item(0)
						});
					}
				}
			}
		}
		_0024uBb();
	}
}

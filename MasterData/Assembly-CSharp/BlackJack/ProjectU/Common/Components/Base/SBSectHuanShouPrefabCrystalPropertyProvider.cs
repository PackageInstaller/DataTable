using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouPrefabCrystalPropertyProvider : CommonPropertiesProvider
{
	protected int m_huanshouId;

	protected List<SBSectHuanShouCrystalInstance> m_equipCrystals = new List<SBSectHuanShouCrystalInstance>();

	public void _0024cHc(int _1, List<SBSectHuanShouCrystalInstance> _1)
	{
		m_huanshouId = _1;
		m_equipCrystals = _1;
		_0024CHc();
	}

	private void _0024CHc()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024dHc();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024dHc()
	{
		_0024rbb();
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
				Fix64 fix = sBSectHuanShouCrystalInstance._0024Rhc(SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdBase.get_Item(j));
				double num2 = 1.0;
				if (i == 0)
				{
					num2 = 1.5;
				}
				int value = (int)((double)((int)(long)fix * num) / 100.0 * num2);
				_0024Pbb(new CommonPropertyInfo
				{
					Id = SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdAdd.get_Item(j),
					Value = value
				});
			}
			foreach (SBSectHuanShouCrystalTermInfo item in sBSectHuanShouCrystalInstance._0024Jme())
			{
				if (item == null || !sBSectHuanShouCrystalInstance._0024Kme(item.SlotIdx))
				{
					continue;
				}
				ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item.TermType);
				if (SelfBuildHelper4HuanShou.s_TermFuncType2Property.TryGetValue(configDataSBSectHuanShouCrystalTermInfo.TermFuncType, out var value2))
				{
					ConfigDataSBSectHuanShouCrystalTermEffectInfo effectInfoByRarity = configDataSBSectHuanShouCrystalTermInfo.GetEffectInfoByRarity(item.Rarity);
					if (effectInfoByRarity != null && effectInfoByRarity.PropertyValue.Count != 0)
					{
						_0024Pbb(new CommonPropertyInfo
						{
							Id = value2,
							Value = effectInfoByRarity.PropertyValue.get_Item(0)
						});
					}
				}
			}
		}
		_0024pbb();
	}
}

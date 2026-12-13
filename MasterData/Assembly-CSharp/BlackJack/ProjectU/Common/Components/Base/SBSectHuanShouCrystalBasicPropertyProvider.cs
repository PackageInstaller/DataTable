using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouCrystalBasicPropertyProvider : CommonPropertiesProvider
{
	protected int m_crystalId;

	protected int m_level;

	protected int m_evolveTimes;

	public SBSectHuanShouCrystalBasicPropertyProvider(int _1)
	{
		m_crystalId = _1;
	}

	public void _0024vEc(int _1)
	{
		if (m_level != _1)
		{
			m_level = _1;
			_0024wEc();
		}
	}

	public void _0024VEc(int _1)
	{
		if (m_evolveTimes != _1)
		{
			m_evolveTimes = _1;
			_0024wEc();
		}
	}

	private void _0024wEc()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024WEc();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024WEc()
	{
		_0024Pbb();
		ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalInfo(m_crystalId);
		if (configDataSBSectHuanShouCrystalInfo == null)
		{
			return;
		}
		int count = SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdBase.Count;
		for (int i = 0; i < configDataSBSectHuanShouCrystalInfo.InitialStatus.Count && i < count; i++)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdBase.get_Item(i),
				Value = configDataSBSectHuanShouCrystalInfo.InitialStatus.get_Item(i)
			});
		}
		for (int j = 0; j < configDataSBSectHuanShouCrystalInfo.StatusGrowthRate.Count && j < count; j++)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdBase.get_Item(j),
				Value = configDataSBSectHuanShouCrystalInfo.StatusGrowthRate.get_Item(j) * m_level / 100
			});
		}
		for (int k = 1; k <= m_evolveTimes; k++)
		{
			ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo commonConfByEvolveTimes = ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(k);
			if (commonConfByEvolveTimes != null)
			{
				RepeatedField<int> addStatus = commonConfByEvolveTimes.AddStatus;
				for (int l = 0; l < addStatus.Count && l < count; l++)
				{
					_0024obb(new CommonPropertyInfo
					{
						Id = SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdBase.get_Item(l),
						Value = addStatus.get_Item(l)
					});
				}
			}
		}
		_0024Nbb();
	}
}

using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouCrystalBasicPropertyProvider : CommonPropertiesProvider
{
	protected int m_crystalId;

	protected int m_level;

	protected int m_evolveTimes;

	public SBSectHuanShouCrystalBasicPropertyProvider(int p1)
	{
		m_crystalId = p1;
	}

	public void _0024Iic(int p1)
	{
		if (m_level != p1)
		{
			m_level = p1;
			_0024Jic();
		}
	}

	public void _0024jic(int p1)
	{
		if (m_evolveTimes != p1)
		{
			m_evolveTimes = p1;
			_0024Jic();
		}
	}

	private void _0024Jic()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024kic();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024kic()
	{
		_0024wBb();
		ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalInfo(m_crystalId);
		if (configDataSBSectHuanShouCrystalInfo == null)
		{
			return;
		}
		int count = SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdBase.Count;
		for (int i = 0; i < configDataSBSectHuanShouCrystalInfo.InitialStatus.Count && i < count; i++)
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdBase.get_Item(i),
				Value = configDataSBSectHuanShouCrystalInfo.InitialStatus.get_Item(i)
			});
		}
		for (int j = 0; j < configDataSBSectHuanShouCrystalInfo.StatusGrowthRate.Count && j < count; j++)
		{
			_0024UBb(new CommonPropertyInfo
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
					_0024UBb(new CommonPropertyInfo
					{
						Id = SelfBuildHelper4HuanShou.s_HuanShouStatus2PropertyIdBase.get_Item(l),
						Value = addStatus.get_Item(l)
					});
				}
			}
		}
		_0024uBb();
	}
}

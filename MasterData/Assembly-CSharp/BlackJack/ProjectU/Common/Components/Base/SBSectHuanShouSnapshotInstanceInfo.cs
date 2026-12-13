using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouSnapshotInstanceInfo : ISBSectHuanShouCommonInfoProviderEnv, ISBSectHuanShouCrystalInstanceEnv, ISBSectHuanShouPrefabCommonInfo
{
	protected List<SBSectHuanShouCrystalInstance> m_equipCrystals = new List<SBSectHuanShouCrystalInstance>();

	protected SBSectHuanShouPrefabCommonInfo m_innerInfo;

	protected SBSectHuanShouSnapshotInfo m_info;

	protected IPropertiesCalculaterPool m_pool;

	public SBSectHuanShouSnapshotInstanceInfo(SBSectHuanShouSnapshotInfo _1)
	{
		m_info = _1;
		m_pool = PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true);
		m_innerInfo = new SBSectHuanShouPrefabCommonInfo(this);
		_0024fHc();
	}

	public void _0024fHc()
	{
		m_equipCrystals.Clear();
		for (int i = 0; i < SelfBuildHelper4HuanShou.s_HuanShouCrystalSlotCount; i++)
		{
			m_equipCrystals.Add(null);
		}
		for (int j = 0; j < m_info.CrystalSlotSnapshots.Count; j++)
		{
			m_equipCrystals.Add(null);
			if (m_info.CrystalSlotSnapshots.get_Item(j) != null)
			{
				SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo = new SBSectHuanShouCrystalItemInfo(ItemType.ItemType_HuanShouCrystal, m_info.CrystalSlotSnapshots.get_Item(j).CrystalId, 0L);
				sBSectHuanShouCrystalItemInfo.InstanceInfo = m_info.CrystalSlotSnapshots.get_Item(j);
				m_equipCrystals.set_Item(j, new SBSectHuanShouCrystalInstance(sBSectHuanShouCrystalItemInfo, this));
			}
		}
		m_innerInfo._0024eHc();
	}

	public int _0024BMe()
	{
		return m_info.HuanShouId;
	}

	public int _0024dMe()
	{
		return m_innerInfo._0024dMe();
	}

	public int _0024cMe()
	{
		return m_info.CrystalPlateId;
	}

	public List<SBSectHuanShouCrystalInstance> _0024CMe()
	{
		return m_equipCrystals;
	}

	public bool _0024DMe()
	{
		return m_innerInfo._0024DMe();
	}

	public int _0024eMe()
	{
		return m_innerInfo._0024eMe();
	}

	public Fix64 _0024EMe()
	{
		return m_innerInfo._0024EMe();
	}

	public SkillFormType _0024fMe()
	{
		return m_innerInfo._0024fMe();
	}

	public Fix64 _0024FMe()
	{
		return m_innerInfo._0024FMe();
	}

	public Fix64 _0024gMe()
	{
		return m_innerInfo._0024gMe();
	}

	public Fix64 _0024GMe()
	{
		return m_innerInfo._0024GMe();
	}

	public Fix64 _0024hMe()
	{
		return m_innerInfo._0024hMe();
	}

	public Fix64 _0024HMe()
	{
		return m_innerInfo._0024HMe();
	}

	public Fix64 _0024iMe()
	{
		return m_innerInfo._0024iMe();
	}

	public Fix64 _0024IMe()
	{
		return m_innerInfo._0024IMe();
	}

	public Fix64 _0024jMe()
	{
		return m_innerInfo._0024jMe();
	}

	public Fix64 _0024JMe()
	{
		return m_innerInfo._0024JMe();
	}

	public Fix64 _0024kMe()
	{
		return m_innerInfo._0024kMe();
	}

	public Fix64 _0024KMe()
	{
		return m_innerInfo._0024KMe();
	}

	public Fix64 _0024lMe()
	{
		return m_innerInfo._0024lMe();
	}

	public int _0024LMe(ActorSign _1)
	{
		return m_innerInfo._0024LMe(_1);
	}

	public List<KeyValuePair<int, int>> _0024mMe()
	{
		return m_innerInfo._0024mMe();
	}

	public PropertiesCalculater _0024hLe()
	{
		return m_pool._0024ppC() as PropertiesCalculater;
	}
}

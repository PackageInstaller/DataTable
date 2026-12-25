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

	public SBSectHuanShouSnapshotInstanceInfo(SBSectHuanShouSnapshotInfo p1)
	{
		m_info = p1;
		m_pool = PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true);
		m_innerInfo = new SBSectHuanShouPrefabCommonInfo(this);
		_0024tic();
	}

	public void _0024tic()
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
		m_innerInfo._0024sic();
	}

	public int _0024QNe()
	{
		return m_info.HuanShouId;
	}

	public int _0024sNe()
	{
		return m_innerInfo._0024sNe();
	}

	public int _0024rNe()
	{
		return m_info.CrystalPlateId;
	}

	public List<SBSectHuanShouCrystalInstance> _0024RNe()
	{
		return m_equipCrystals;
	}

	public bool _0024SNe()
	{
		return m_innerInfo._0024SNe();
	}

	public int _0024tNe()
	{
		return m_innerInfo._0024tNe();
	}

	public Fix64 _0024TNe()
	{
		return m_innerInfo._0024TNe();
	}

	public SkillFormType _0024uNe()
	{
		return m_innerInfo._0024uNe();
	}

	public Fix64 _0024UNe()
	{
		return m_innerInfo._0024UNe();
	}

	public Fix64 _0024vNe()
	{
		return m_innerInfo._0024vNe();
	}

	public Fix64 _0024VNe()
	{
		return m_innerInfo._0024VNe();
	}

	public Fix64 _0024wNe()
	{
		return m_innerInfo._0024wNe();
	}

	public Fix64 _0024WNe()
	{
		return m_innerInfo._0024WNe();
	}

	public Fix64 _0024xNe()
	{
		return m_innerInfo._0024xNe();
	}

	public Fix64 _0024XNe()
	{
		return m_innerInfo._0024XNe();
	}

	public Fix64 _0024yNe()
	{
		return m_innerInfo._0024yNe();
	}

	public Fix64 _0024YNe()
	{
		return m_innerInfo._0024YNe();
	}

	public Fix64 _0024zNe()
	{
		return m_innerInfo._0024zNe();
	}

	public Fix64 _0024ZNe()
	{
		return m_innerInfo._0024ZNe();
	}

	public Fix64 _0024aoe()
	{
		return m_innerInfo._0024aoe();
	}

	public int _0024Aoe(ActorSign p1)
	{
		return m_innerInfo._0024Aoe(p1);
	}

	public List<KeyValuePair<int, int>> _0024boe()
	{
		return m_innerInfo._0024boe();
	}

	public PropertiesCalculater _0024wMe()
	{
		return m_pool._0024NqC() as PropertiesCalculater;
	}
}

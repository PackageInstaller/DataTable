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
		m_pool = PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true);
		m_innerInfo = new SBSectHuanShouPrefabCommonInfo(this);
		_0024Ffc();
	}

	public void _0024Ffc()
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
		m_innerInfo._0024Efc();
	}

	public int _0024Pge()
	{
		return m_info.HuanShouId;
	}

	public int _0024rge()
	{
		return m_innerInfo._0024rge();
	}

	public int _0024qge()
	{
		return m_info.CrystalPlateId;
	}

	public List<SBSectHuanShouCrystalInstance> _0024Qge()
	{
		return m_equipCrystals;
	}

	public bool _0024Rge()
	{
		return m_innerInfo._0024Rge();
	}

	public int _0024sge()
	{
		return m_innerInfo._0024sge();
	}

	public Fix64 _0024Sge()
	{
		return m_innerInfo._0024Sge();
	}

	public SkillFormType _0024tge()
	{
		return m_innerInfo._0024tge();
	}

	public Fix64 _0024Tge()
	{
		return m_innerInfo._0024Tge();
	}

	public Fix64 _0024uge()
	{
		return m_innerInfo._0024uge();
	}

	public Fix64 _0024Uge()
	{
		return m_innerInfo._0024Uge();
	}

	public Fix64 _0024vge()
	{
		return m_innerInfo._0024vge();
	}

	public Fix64 _0024Vge()
	{
		return m_innerInfo._0024Vge();
	}

	public Fix64 _0024wge()
	{
		return m_innerInfo._0024wge();
	}

	public Fix64 _0024Wge()
	{
		return m_innerInfo._0024Wge();
	}

	public Fix64 _0024xge()
	{
		return m_innerInfo._0024xge();
	}

	public Fix64 _0024Xge()
	{
		return m_innerInfo._0024Xge();
	}

	public Fix64 _0024yge()
	{
		return m_innerInfo._0024yge();
	}

	public Fix64 _0024Yge()
	{
		return m_innerInfo._0024Yge();
	}

	public Fix64 _0024zge()
	{
		return m_innerInfo._0024zge();
	}

	public int _0024Zge(ActorSign _1)
	{
		return m_innerInfo._0024Zge(_1);
	}

	public List<KeyValuePair<int, int>> _0024aGe()
	{
		return m_innerInfo._0024aGe();
	}

	public PropertiesCalculater _0024vfe()
	{
		return m_pool._0024SKC() as PropertiesCalculater;
	}
}

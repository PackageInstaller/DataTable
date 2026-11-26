using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public class AOIQualityCenterCtrl
{
	public int curEnemyCount;

	public int curNpcCount;

	public int curBreakItemCount;

	public int curOtherItemCount;

	public AOIQualityConfigData configData = new AOIQualityConfigData();

	public AOICostCtrl costCtrl = new AOICostCtrl();

	private Dictionary<ulong, List<int>> m_EnemyGroupDict = new Dictionary<ulong, List<int>>();

	private Dictionary<int, int> m_SpecialKiboTypeDict = new Dictionary<int, int>();

	private List<int> m_NpcEntityList = new List<int>();

	private List<int> m_BreakItemEntityList = new List<int>();

	private List<int> m_OtherItemEntityList = new List<int>();

	private List<IAOINpcCreateCheck> m_NpcCreateCheckList = new List<IAOINpcCreateCheck>();

	private AOIEnemyCheckShareData m_ShareData = new AOIEnemyCheckShareData();

	public void Init()
	{
		m_NpcCreateCheckList.Clear();
		m_NpcCreateCheckList.Add(new AOINpcCreateCheckDensityLevel());
		costCtrl.Init();
	}

	public void Destroy()
	{
		curEnemyCount = 0;
		curNpcCount = 0;
		curBreakItemCount = 0;
		m_EnemyGroupDict.Clear();
		m_SpecialKiboTypeDict.Clear();
		m_NpcEntityList.Clear();
		m_BreakItemEntityList.Clear();
		m_OtherItemEntityList.Clear();
		m_NpcCreateCheckList.Clear();
		costCtrl.Reset();
	}

	public bool CanCreateNpc(float dist2D)
	{
		for (int i = 0; i < m_NpcCreateCheckList.Count; i++)
		{
			if (m_NpcCreateCheckList.get_Item(i).CanCreate(dist2D))
			{
				return true;
			}
		}
		return false;
	}

	public void ChangeItemCount(EWorldObjectType objType, bool add, int entityId)
	{
		if (objType == EWorldObjectType.BreakableItem)
		{
			ChangeBreakItemCount(add, entityId);
		}
		else
		{
			ChangeCount(add, entityId, m_OtherItemEntityList, ref curOtherItemCount);
		}
	}

	private void ChangeBreakItemCount(bool add, int entityId)
	{
		ChangeCount(add, entityId, m_BreakItemEntityList, ref curBreakItemCount);
	}

	private bool ChangeCount(bool add, int entityId, List<int> entityList, ref int curCount)
	{
		if (add)
		{
			if (!entityList.Contains(entityId))
			{
				entityList.Add(entityId);
				curCount = entityList.Count;
				return true;
			}
		}
		else if (entityList.Remove(entityId))
		{
			curCount = entityList.Count;
			return true;
		}
		return false;
	}
}

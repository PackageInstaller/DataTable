using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_RestBlock : BaseHomeModule
{
	public class BirthArea
	{
		public float XMin;

		public float XMax;

		public float ZMin;

		public float ZMax;

		public int Priority;

		public override string ToString()
		{
			return "{ " + $"XMin:{XMin} XMax:{XMax} ZMin:{ZMin} ZMax:{ZMax}" + " }";
		}
	}

	private HomeRestBlock m_RestBlock;

	private Dictionary<ulong, int> m_petGuid2BirthAreaId = new Dictionary<ulong, int>();

	private Dictionary<ulong, Vector3> m_petGuid2BirthPos = new Dictionary<ulong, Vector3>();

	private Dictionary<int, BirthArea> m_birthAreaId2BirthAreaDic = new Dictionary<int, BirthArea>();

	private List<int> m_birthAreaIdPriorityList = new List<int>();

	private List<int> m_selectedBirthAreaIdList = new List<int>();

	protected override string MODULE_NAME => "RestBlock";

	protected override void OnInitHomeScene()
	{
		RefreshPetBirthAreaModule();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		DisposePetBirthAreaModule();
	}

	protected override void OnRegisterSceneEvents()
	{
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeLevelChange, OnHomeLevelSync);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomePetDispose, OnHomePetDispose);
	}

	protected override void OnUnregisterSceneEvents()
	{
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeLevelChange, OnHomeLevelSync);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomePetDispose, OnHomePetDispose);
	}

	private void OnHomeLevelSync(EHomeEvents id, VarList args)
	{
		RefreshPetBirthAreaModule();
	}

	public void Test()
	{
		RefreshPetBirthAreaModule();
	}

	public void GetBlockPetBirthInfo(out Vector3 birthPos, out Vector3 birthRotEuler, ulong petGuid)
	{
		Vector3 randomBirthPosByAreaPriority = GetRandomBirthPosByAreaPriority(petGuid);
		Vector3 vector = new Vector3(randomBirthPosByAreaPriority.x, m_RestBlock.BuildBlockLayer.BirthPos.y, randomBirthPosByAreaPriority.z);
		if (WorldSceneManager.FindNearestNavGroundPoint(vector, out var nearestPos, 99f))
		{
			birthPos = nearestPos;
		}
		else
		{
			birthPos = vector;
			m_RestBlock.GetBlockPetBirthInfo(out birthPos, out birthRotEuler, petGuid);
		}
		birthRotEuler = new Vector3(0f, UnityEngine.Random.Range(0, 360), 0f);
	}

	private void RefreshPetBirthAreaModule()
	{
		int num = AzurWorld.HomeMgr.SceneModule.OnGetHomeLevel();
		HomeRestBlock restBlockById = AzurWorld.HomeMgr.BlockModule.GetRestBlockById(900 + num);
		if (m_RestBlock != restBlockById)
		{
			m_RestBlock = restBlockById;
			m_birthAreaId2BirthAreaDic.Clear();
			m_birthAreaIdPriorityList.Clear();
			List<List<int>> allChildBlock = GetAllChildBlock();
			for (int i = 0; i < allChildBlock.Count; i++)
			{
				AddBlockArea(allChildBlock.get_Item(i), i);
			}
		}
	}

	private List<List<int>> GetAllChildBlock()
	{
		List<List<int>> list = new List<List<int>>();
		int num = Mathf.Min(m_RestBlock.BuildBlockLayer.StartPos.x, m_RestBlock.BuildBlockLayer.EndPos.x);
		int num2 = Mathf.Max(m_RestBlock.BuildBlockLayer.StartPos.x, m_RestBlock.BuildBlockLayer.EndPos.x);
		int num3 = Mathf.Min(m_RestBlock.BuildBlockLayer.StartPos.y, m_RestBlock.BuildBlockLayer.EndPos.y);
		int num4 = Mathf.Max(m_RestBlock.BuildBlockLayer.StartPos.y, m_RestBlock.BuildBlockLayer.EndPos.y);
		List<HomeBuildBlockConfig.GridInfo> gridInfos = m_RestBlock.BuildBlockLayer.GridInfos;
		if (gridInfos != null && gridInfos.Count > 0)
		{
			int num5 = int.MinValue;
			int num6 = int.MinValue;
			int num7 = int.MinValue;
			int num8 = int.MinValue;
			foreach (HomeBuildBlockConfig.GridInfo gridInfo in m_RestBlock.BuildBlockLayer.GridInfos)
			{
				if (gridInfo.GridX < num5 || num5 == int.MinValue)
				{
					num5 = gridInfo.GridX;
				}
				if (gridInfo.GridX + 1 > num6 || num6 == int.MinValue)
				{
					num6 = gridInfo.GridX + 1;
				}
				if (gridInfo.GridY < num7 || num7 == int.MinValue)
				{
					num7 = gridInfo.GridY;
				}
				if (gridInfo.GridY + 1 > num8 || num8 == int.MinValue)
				{
					num8 = gridInfo.GridY + 1;
				}
			}
			if (num5 > num && num6 < num2)
			{
				list.Add(new List<int> { num, num5, num3, num4 });
				list.Add(new List<int> { num6, num2, num3, num4 });
			}
			else if (num7 > num3 && num8 < num4)
			{
				list.Add(new List<int> { num, num2, num3, num7 });
				list.Add(new List<int> { num, num2, num8, num4 });
			}
			else
			{
				list.Add(new List<int> { num, num2, num3, num4 });
			}
		}
		else
		{
			list.Add(new List<int> { num, num2, num3, num4 });
		}
		return list;
	}

	private void AddBlockArea(List<int> block, int blockIndex)
	{
		int num = block.get_Item(0);
		int num2 = block.get_Item(1);
		int num3 = block.get_Item(2);
		int num4 = block.get_Item(3);
		int num5 = 9;
		float num6 = (num2 - num) / 3;
		float num7 = (num4 - num3) / 3;
		for (int i = 0; i < num5; i++)
		{
			int num8 = i / 3;
			int num9 = i % 3;
			float num10 = (float)num + num6 * (float)num9;
			float xMax = num10 + num6;
			float num11 = (float)num3 + num7 * (float)num8;
			float zMax = num11 + num7;
			BirthArea value = new BirthArea
			{
				XMin = num10,
				XMax = xMax,
				ZMin = num11,
				ZMax = zMax,
				Priority = 0
			};
			m_birthAreaId2BirthAreaDic.Add(i + blockIndex * num5, value);
			m_birthAreaIdPriorityList.Add(i + blockIndex * num5);
		}
		foreach (KeyValuePair<ulong, Vector3> petGuid2BirthPo in m_petGuid2BirthPos)
		{
			if (petGuid2BirthPo.Value.x >= (float)num && petGuid2BirthPo.Value.x <= (float)num2)
			{
				int num12 = (int)Math.Floor((petGuid2BirthPo.Value.x - (float)num) / num6);
				int key = (int)Math.Floor((petGuid2BirthPo.Value.z - (float)num3) / num7) * 3 + num12 + blockIndex * num5;
				if (m_birthAreaId2BirthAreaDic.TryGetValue(key, out var value2))
				{
					value2.Priority++;
				}
			}
		}
	}

	private void DisposePetBirthAreaModule()
	{
		m_petGuid2BirthAreaId?.Clear();
		m_petGuid2BirthAreaId = null;
		m_birthAreaId2BirthAreaDic?.Clear();
		m_birthAreaId2BirthAreaDic = null;
		m_birthAreaIdPriorityList?.Clear();
		m_birthAreaIdPriorityList = null;
		m_selectedBirthAreaIdList?.Clear();
		m_selectedBirthAreaIdList = null;
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomePetDispose, OnHomePetDispose);
	}

	private void RefreshCalcBornPosArea()
	{
	}

	private Vector3 GetRandomBirthPosByAreaPriority(ulong petGuid)
	{
		m_birthAreaIdPriorityList.Sort((int left, int right) => m_birthAreaId2BirthAreaDic.get_Item(left).Priority - m_birthAreaId2BirthAreaDic.get_Item(right).Priority);
		int key = m_birthAreaIdPriorityList.get_Item(0);
		int priority = m_birthAreaId2BirthAreaDic.get_Item(key).Priority;
		for (int num = 0; num < m_birthAreaIdPriorityList.Count; num++)
		{
			int num2 = m_birthAreaIdPriorityList.get_Item(num);
			if (m_birthAreaId2BirthAreaDic.get_Item(num2).Priority > priority + 1)
			{
				break;
			}
			m_selectedBirthAreaIdList.Add(num2);
		}
		int index = UnityEngine.Random.Range(0, m_selectedBirthAreaIdList.Count);
		int num3 = m_selectedBirthAreaIdList.get_Item(index);
		m_selectedBirthAreaIdList.Clear();
		BirthArea birthArea = m_birthAreaId2BirthAreaDic.get_Item(num3);
		Vector3 vector = new Vector3(UnityEngine.Random.Range(birthArea.XMin, birthArea.XMax), 0f, UnityEngine.Random.Range(birthArea.ZMin, birthArea.ZMax));
		m_petGuid2BirthPos.set_Item(petGuid, vector);
		if (m_petGuid2BirthAreaId.ContainsKey(petGuid))
		{
			int key2 = m_petGuid2BirthAreaId.get_Item(petGuid);
			if (m_birthAreaId2BirthAreaDic.TryGetValue(key2, out var value))
			{
				value.Priority--;
			}
		}
		m_petGuid2BirthAreaId.set_Item(petGuid, num3);
		birthArea.Priority++;
		return vector;
	}

	public void OnHomePetDispose(EHomeEvents eHomeEvents, VarList varList)
	{
		ulong key = varList.GetUlong(0);
		if (m_petGuid2BirthAreaId.ContainsKey(key))
		{
			int key2 = m_petGuid2BirthAreaId.get_Item(key);
			m_petGuid2BirthAreaId.Remove(key);
			m_petGuid2BirthPos.TryRemove(key);
			BirthArea birthArea = m_birthAreaId2BirthAreaDic.get_Item(key2);
			birthArea.Priority--;
			birthArea.Priority = ((birthArea.Priority >= 0) ? birthArea.Priority : 0);
		}
	}
}

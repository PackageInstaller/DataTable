using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Home.Crop;

public class HomeDnaTreeComponent : IBaseHomeCropComponent, IClass
{
	private BaseHomeCrop m_baseHomeCrop;

	private List<uint> m_fruitDropIdList;

	private List<GameObject> m_fruitGoList;

	public uint objIndex { get; set; }

	public int version { get; set; }

	private void InitFields(BaseHomeCrop baseHomeCrop)
	{
		m_baseHomeCrop = baseHomeCrop;
		m_fruitDropIdList = new List<uint>();
		m_fruitGoList = new List<GameObject>();
	}

	private void DisposeFields()
	{
		m_baseHomeCrop = null;
		m_fruitDropIdList.Clear();
		m_fruitDropIdList = null;
		foreach (GameObject fruitGo in m_fruitGoList)
		{
			Object.DestroyImmediate(fruitGo);
		}
		m_fruitGoList.Clear();
		m_fruitGoList = null;
	}

	public void Init(BaseHomeCrop baseHomeCrop)
	{
		InitFields(baseHomeCrop);
	}

	public void OnReset()
	{
		DisposeFields();
	}

	public void Refresh()
	{
		if (GetIsNeedRefresh())
		{
			HomeBuildCropData homeBuildCropData = m_baseHomeCrop.GetHomeBuildCropData();
			List<uint> dnaTreeFruitDropIdList = homeBuildCropData.homeBuildCropTreeData.dnaTreeFruitDropIdList;
			if (m_fruitDropIdList.Count > 0)
			{
				ClearFruit();
			}
			if (dnaTreeFruitDropIdList.Count > 0)
			{
				RefreshFruit(homeBuildCropData.homeBuildCropTreeData.dnaTreeFruitDropIdList);
			}
		}
	}

	public void RefreshFruit(List<uint> fruitDropIdList)
	{
		TDHomeDnatree data = TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetData((int)m_baseHomeCrop.GetSeedId());
		List<List<float>> retList = new List<List<float>>();
		data.treeOffset.ToListList(ref retList);
		for (int i = 0; i < fruitDropIdList.Count; i++)
		{
			int index = i;
			int dropId = (int)fruitDropIdList.get_Item(i);
			TDHomeDrop data2 = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(dropId);
			string address = ((data2.dropPath.Length != 0) ? data2.dropPath[0] : string.Empty);
			List<float> fruitOffset = retList.get_Item(i % retList.Count);
			PrefabManager.Instance.InstantiateAsync(address, (uint id, GameObject fruitGo) =>
			{
				m_fruitDropIdList.Add((uint)dropId);
				m_fruitGoList.Add(fruitGo);
				fruitGo.name = $"dnaTreeFruit_{index}_dropId:{dropId}";
				Transform transform = fruitGo.transform;
				transform.SetParent(m_baseHomeCrop.GetCropRoot());
				transform.Reset();
				if (fruitOffset.Count != 3)
				{
					MJLog.LogError($"[因子果树] home_dnatree 果实偏移配置数据错误, seedId:{(int)m_baseHomeCrop.GetSeedId()}", ELogModule.Home);
				}
				else
				{
					transform.localPosition = new Vector3(fruitOffset.get_Item(0), fruitOffset.get_Item(1), fruitOffset.get_Item(2));
				}
			});
		}
	}

	public void ClearFruit()
	{
		m_fruitDropIdList.Clear();
		foreach (GameObject fruitGo in m_fruitGoList)
		{
			Object.DestroyImmediate(fruitGo);
		}
		m_fruitGoList.Clear();
	}

	public bool GetIsNeedRefresh()
	{
		List<uint> dnaTreeFruitDropIdList = m_baseHomeCrop.GetHomeBuildCropData().homeBuildCropTreeData.dnaTreeFruitDropIdList;
		if (m_fruitDropIdList.Count != dnaTreeFruitDropIdList.Count)
		{
			return true;
		}
		for (int i = 0; i < m_fruitDropIdList.Count; i++)
		{
			uint num = m_fruitDropIdList.get_Item(i);
			int num2 = (int)dnaTreeFruitDropIdList.get_Item(i);
			if (num != (uint)num2)
			{
				return true;
			}
		}
		return false;
	}
}

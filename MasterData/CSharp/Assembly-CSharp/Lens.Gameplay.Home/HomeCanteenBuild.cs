using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeCanteenBuild(uint blockGroupType, uint blockId) : BaseHomeBuild(blockGroupType, blockId)
{
	private const string FoodPrefabPath = "FieldItem/Home/pre_home_build_petdiningtable_food.prefab";

	private GameObject m_FoodGo;

	private bool m_HasFood;

	private Dictionary<ulong, uint> petEatingUseGrid = new Dictionary<ulong, uint>();

	public Vector3 GetEatingPos(ulong guid)
	{
		uint num = (petEatingUseGrid.ContainsKey(guid) ? petEatingUseGrid.get_Item(guid) : 0u);
		return AzurWorld.HomeMgr.BuildModule.GetWorldPosByGridId(num, BlockId) + new Vector3(0.5f, 0f, 0.5f);
	}

	public override void Init()
	{
		base.Init();
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, RefreshBuildFromData);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPet, RefreshBuildFromData);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeSatietyRefresh, RefreshFoodData);
		_RefreshEatingPetGrid();
	}

	public override void Dispose()
	{
		if (m_FoodGo != null)
		{
			PrefabManager.Instance.defaultLoader.Recycle(m_FoodGo);
			m_FoodGo = null;
		}
		base.Dispose();
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeBuildSync, RefreshBuildFromData);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPet, RefreshBuildFromData);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeSatietyRefresh, RefreshFoodData);
	}

	private void RefreshBuildFromData(EPetStoreEvent id, VarList args)
	{
		_RefreshEatingPetGrid();
	}

	private void RefreshBuildFromData(EHomeStoreEvent id, VarList args)
	{
		_RefreshEatingPetGrid();
	}

	private void RefreshFoodData(EHomeStoreEvent id, VarList args)
	{
		_RefreshFood();
	}

	private void _RefreshEatingPetGrid()
	{
		if (buildId == 0)
		{
			return;
		}
		PetStore store = StoreManager.GetStore<PetStore>();
		DataConst.tempListULong.Clear();
		foreach (KeyValuePair<ulong, uint> item in petEatingUseGrid)
		{
			ulong key = item.Key;
			Lens.Gameplay.UI.PetData pet = store.GetPet(key);
			if (pet == null || pet.canteenId != guid)
			{
				DataConst.tempListULong.Add(key);
			}
		}
		foreach (ulong item2 in DataConst.tempListULong)
		{
			petEatingUseGrid.Remove(item2);
		}
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item3 in StoreManager.GetStore<PetStore>().GetOwnPetDic())
		{
			Lens.Gameplay.UI.PetData value = item3.Value;
			ulong key2 = item3.Key;
			if (value.canteenId == guid && !petEatingUseGrid.ContainsKey(key2))
			{
				_GenerateEatingPetGrid(key2);
			}
		}
		foreach (KeyValuePair<ulong, uint> item4 in petEatingUseGrid)
		{
			_ = item4;
		}
	}

	private void _GenerateEatingPetGrid(ulong guid)
	{
		HomeUtil.GetBuildGrids(this, HomeConst.homeTempListUInt, 1u);
		for (int num = HomeConst.homeTempListUInt.Count - 1; num >= 0; num--)
		{
			if (!AzurWorld.HomeMgr.BuildModule.OnCheckIsCanEditGrid(HomeConst.homeTempListUInt.get_Item(num)))
			{
				HomeConst.homeTempListUInt.RemoveAt(num);
			}
		}
		if (HomeConst.homeTempListUInt.Count > 0)
		{
			int index = Random.Range(0, HomeConst.homeTempListUInt.Count - 1);
			petEatingUseGrid.Add(guid, HomeConst.homeTempListUInt.get_Item(index));
			return;
		}
		HomeUtil.GetBuildGrids(this, HomeConst.homeTempListUInt, 3u);
		for (int num2 = HomeConst.homeTempListUInt.Count - 1; num2 >= 0; num2--)
		{
			if (!AzurWorld.HomeMgr.BuildModule.OnCheckIsCanEditGrid(HomeConst.homeTempListUInt.get_Item(num2)))
			{
				HomeConst.homeTempListUInt.RemoveAt(num2);
			}
		}
		if (HomeConst.homeTempListUInt.Count > 0)
		{
			int index2 = Random.Range(0, HomeConst.homeTempListUInt.Count - 1);
			petEatingUseGrid.Add(guid, HomeConst.homeTempListUInt.get_Item(index2));
		}
	}

	public Vector3 OnGetRandomPos()
	{
		GetGridInfo(out var vector, out var gridSize);
		MyFloat myFloat = RandomUtility.Range(0, gridSize.x);
		MyFloat myFloat2 = RandomUtility.Range(0, gridSize.y);
		Vector3 vector2 = OnGetBuildPos();
		return new Vector3(vector.x + myFloat, vector2.y, vector.y + myFloat2);
	}

	protected override void _OnEntityCreate(EntityHandle handle)
	{
		base._OnEntityCreate(handle);
		_RefreshFood();
	}

	public override void OnSetHomeEntityVisible(bool visible, EEntityHideSource hideSource, bool immediately)
	{
		base.OnSetHomeEntityVisible(visible, hideSource, immediately);
		if (!(m_FoodGo == null) && m_HasFood && m_FoodGo.activeSelf != visible)
		{
			m_FoodGo.SetActive(visible);
		}
	}

	private void _RefreshFood()
	{
		HomeBuildSatiety homeBuildSatieyData = StoreManager.GetStore<HomeStore>().satietyModule.GetHomeBuildSatieyData((int)guid);
		m_HasFood = homeBuildSatieyData.foodItems.Count > 0;
		if (m_HasFood)
		{
			if (m_FoodGo == null)
			{
				m_FoodGo = PrefabManager.Instance.defaultLoader.Spawn("FieldItem/Home/pre_home_build_petdiningtable_food.prefab", buildNode);
				m_FoodGo.transform.Reset();
			}
			else if (m_FoodGo != null && !m_FoodGo.activeSelf)
			{
				m_FoodGo.SetActive(value: true);
			}
		}
		else if (m_FoodGo != null && m_FoodGo.activeSelf)
		{
			m_FoodGo.SetActive(value: false);
		}
	}
}

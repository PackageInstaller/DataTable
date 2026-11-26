using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMultiUIScene : UISceneModule
{
	private List<MultiTeamData> m_TeamData = new List<MultiTeamData>();

	private string m_ScenePath = string.Empty;

	private int m_CompleteCount;

	private Action m_OnComplete;

	private Dictionary<int, GameObject> m_MultiUIObjects = new Dictionary<int, GameObject>();

	private LuaTable m_table;

	private Dictionary<uint, PetLoadData> m_objInstanceToPetIdMap = new Dictionary<uint, PetLoadData>();

	public override void Created()
	{
		cameraRoot?.ActiveTrans(isActive: true);
	}

	public override void Destroy()
	{
		DestroyHero();
		base.Destroy();
	}

	public void InitAndLoad(string scenePath, List<MultiTeamData> teamData, Action onComplete)
	{
		m_ScenePath = scenePath;
		m_TeamData = teamData;
		m_OnComplete = onComplete;
		LoadAll();
	}

	public bool TryGetHeroData(int heroId, out MultiTeamData data)
	{
		data = default;
		foreach (MultiTeamData teamDatum in m_TeamData)
		{
			if (teamDatum.HeroData.ID == heroId)
			{
				data = teamDatum;
				return true;
			}
		}
		return false;
	}

	public bool TryGetAllHeroData(ref List<MultiTeamData> data)
	{
		if (m_TeamData == null || m_TeamData.Count == 0)
		{
			return false;
		}
		data = m_TeamData;
		return true;
	}

	public bool TryGetHeroGameObject(int heroId, out GameObject obj)
	{
		obj = null;
		if (m_MultiUIObjects.ContainsKey(heroId))
		{
			obj = m_MultiUIObjects.get_Item(heroId);
			return true;
		}
		return false;
	}

	private void LoadAll()
	{
		Generate(m_ScenePath).ToSyncAction(onSceneLoadWaitOver);
	}

	private async UniTask LoadSingleHero(MultiTeamNumberData data, int unitId, int index, bool isPet = false)
	{
		if (TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId) == null)
		{
			MJLog.LogError("[场景UI]ModuleMultiUIScene 没有找到UnitTable表中英雄ID{0}", unitId);
			return;
		}
		bool isSelfRole = GameUtil.IsMainHero(data.ID);
		int clothId = 0;
		AvatarData avData = null;
		string path;
		if (isSelfRole)
		{
			PlayerWardrobeData playerWardrobeData = new PlayerWardrobeData();
			playerWardrobeData.Populate(data.wardrobe);
			playerWardrobeData.PopulateDecorate(data.clothesInfo);
			avData = new AvatarData();
			avData.Refresh(playerWardrobeData);
			foreach (List<int> value in avData.ClothesDict.Values)
			{
				foreach (int item in value)
				{
					TDClothingItem data2 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(item);
					if (data2 != null && data2.id != 0 && data2.typeId == 1)
					{
						clothId = item;
					}
				}
			}
			path = GameUtil.GetMainHeroPath(data.ID, avData, clothId);
		}
		else
		{
			path = TDUnitTable.GetModelPath(unitId);
		}
		Transform transform = null;
		if (!string.IsNullOrEmpty(data.Root))
		{
			transform = sceneRoot?.Find(data.Root);
		}
		if (transform == null)
		{
			transform = modelRoot;
		}
		GameObject gameObject = await loader.LoadAsync(path, transform, defaulActive: true, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
		if ((bool)gameObject)
		{
			m_MultiUIObjects.Add(data.ID, gameObject);
			gameObject.transform.localPosition = data.Position;
			gameObject.transform.localRotation = data.Rotation;
			TDFormation data3 = TDBaseTable<TDFormationTable, TDFormation, int>.GetData(unitId);
			float num = (float)data3.formationScale / 10000f;
			gameObject.transform.localScale = new Vector3(num, num, num);
			List<List<float>> formationPetOffsetsList = data3.GetFormationPetOffsetsList();
			if (formationPetOffsetsList != null && formationPetOffsetsList.Count > index)
			{
				gameObject.transform.localPosition = new Vector3(formationPetOffsetsList.get_Item(index).get_Item(0), formationPetOffsetsList.get_Item(index).get_Item(1), formationPetOffsetsList.get_Item(index).get_Item(2));
			}
			List<List<float>> formationPetRotationList = data3.GetFormationPetRotationList();
			if (formationPetRotationList != null && formationPetRotationList.Count > index)
			{
				gameObject.transform.localRotation = Quaternion.Euler(formationPetRotationList.get_Item(index).get_Item(0), formationPetRotationList.get_Item(index).get_Item(1), formationPetRotationList.get_Item(index).get_Item(2));
			}
			m_table = (isSelfRole ? UIManager.luaMiddleware.CreatePreviewMainHeroEntity(unitId, gameObject, data.ID, avData) : UIManager.luaMiddleware.CreatePreviewNpcEntity(unitId, gameObject));
			m_table.Get<LuaFunction>("play")?.Action(m_table, "FormationIdle");
		}
		m_CompleteCount++;
		OnAllHeroLoaded();
	}

	private int LoadHeroUnit(int heroId, int clothingId)
	{
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
		if (data == null)
		{
			MJLog.LogError("[场景UI]ModuleMultiUIScene 没有找到HeroTable表中英雄ID{0}", heroId);
			return 0;
		}
		return data.unitId;
	}

	private int LoadPetUnit(int heroId)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(heroId);
		if (data == null)
		{
			MJLog.LogError("[场景UI]ModuleMultiUIScene 没有找到PetTable表中英雄ID{0}", heroId);
			return 0;
		}
		return data.unitId;
	}

	private void onSceneLoadWaitOver(bool result = true)
	{
		DestroyHero();
		int num = 0;
		m_objInstanceToPetIdMap.Clear();
		foreach (MultiTeamData teamDatum in m_TeamData)
		{
			if (teamDatum.HeroData.ID != 0)
			{
				int unitId = LoadHeroUnit(teamDatum.HeroData.ID, teamDatum.HeroData.ClothingId);
				LoadSingleHero(teamDatum.HeroData, unitId, num).Forget();
			}
			if (teamDatum.PetData.ID != 0)
			{
				int petUnitId = LoadPetUnit(teamDatum.PetData.ID);
				Transform transform = null;
				if (!string.IsNullOrEmpty(teamDatum.PetData.Root))
				{
					transform = sceneRoot?.Find(teamDatum.PetData.Root);
				}
				if (transform == null)
				{
					transform = modelRoot;
				}
				uint key = AzurWorld.petMgr.LoadPetObj(petUnitId, (uint id, GameObject obj) =>
				{
					if ((bool)obj)
					{
						m_objInstanceToPetIdMap.TryGetValue(id, out var value);
						int index = value.Index;
						int petId = value.PetId;
						if (m_MultiUIObjects.ContainsKey(petId))
						{
							return;
						}
						m_MultiUIObjects.Add(petId, obj);
						TDFormation data = TDBaseTable<TDFormationTable, TDFormation, int>.GetData(petUnitId);
						float num2 = (float)data.formationScale / 10000f;
						obj.transform.localScale = new Vector3(num2, num2, num2);
						List<List<float>> formationPetOffsetsList = data.GetFormationPetOffsetsList();
						if (formationPetOffsetsList != null && formationPetOffsetsList.Count > index)
						{
							obj.transform.localPosition = new Vector3(formationPetOffsetsList.get_Item(index).get_Item(0), formationPetOffsetsList.get_Item(index).get_Item(1), formationPetOffsetsList.get_Item(index).get_Item(2));
						}
						List<List<float>> formationPetRotationList = data.GetFormationPetRotationList();
						if (formationPetRotationList != null && formationPetRotationList.Count > index)
						{
							obj.transform.localRotation = Quaternion.Euler(formationPetRotationList.get_Item(index).get_Item(0), formationPetRotationList.get_Item(index).get_Item(1), formationPetRotationList.get_Item(index).get_Item(2));
						}
						m_table = UIManager.luaMiddleware.CreatePreviewNpcEntity(petUnitId, obj);
						m_table.Get<LuaFunction>("play")?.Action(m_table, "FormationIdle");
					}
					m_CompleteCount++;
					OnAllHeroLoaded();
				}, teamDatum.PetData.Special, teamDatum.PetData.StarColorId, teamDatum.PetData.Flash, transform);
				m_objInstanceToPetIdMap.Add(key, new PetLoadData
				{
					PetId = teamDatum.PetData.ID,
					Index = num
				});
			}
			num++;
		}
	}

	private void LoadedPet(uint id, GameObject obj)
	{
	}

	private void OnAllHeroLoaded()
	{
		if (m_CompleteCount == m_TeamData.Count)
		{
			m_OnComplete?.Invoke();
		}
	}

	private void DestroyHero()
	{
		foreach (KeyValuePair<int, GameObject> multiUIObject in m_MultiUIObjects)
		{
			if (multiUIObject.Value != null)
			{
				UnityEngine.Object.Destroy(multiUIObject.Value);
			}
		}
		m_MultiUIObjects.Clear();
	}
}

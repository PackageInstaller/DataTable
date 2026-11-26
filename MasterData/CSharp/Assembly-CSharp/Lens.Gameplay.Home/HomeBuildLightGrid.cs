using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Home;

public class HomeBuildLightGrid
{
	public GameObject go;

	public BaseHomeBuild build;

	private RectTransform gridRect;

	private RectTransform gridPetRect;

	private LToggle togglePetCan;

	private Transform nodePetRot1;

	private Transform nodePetRot2;

	private HomeGridChoiceEffect effectComp;

	private Dictionary<EHomeBuildLightState, Transform> m_StateDic;

	public HomeBuildLightGrid(GameObject go, BaseHomeBuild build)
	{
		this.go = go;
		this.build = build;
		effectComp = go.GetComponent<HomeGridChoiceEffect>();
		gridRect = go.GetComponent<RectTransform>();
		gridPetRect = go.transform.Find("pet").GetComponent<RectTransform>();
		togglePetCan = gridPetRect.GetComponent<LToggle>();
		nodePetRot1 = gridPetRect.transform.Find("on/rot");
		nodePetRot2 = gridPetRect.transform.Find("off/rot");
		go.SetActive(value: false);
		m_StateDic = new Dictionary<EHomeBuildLightState, Transform>(3);
		Transform value = go.transform.Find("tran_yellow");
		Transform value2 = go.transform.Find("tran_green");
		Transform value3 = go.transform.Find("tran_red");
		m_StateDic.Add(EHomeBuildLightState.YELLOW, value);
		m_StateDic.Add(EHomeBuildLightState.GTEEN, value2);
		m_StateDic.Add(EHomeBuildLightState.RED, value3);
	}

	public void RefreshGridSize()
	{
		if (build is HomeCropBuild)
		{
			RefreshFarmlandGridSize();
		}
		else
		{
			RefreshNormalBuildGridSize();
		}
	}

	public void RefreshFarmlandGridSize()
	{
		List<uint> followedBuildGuidList = build.GetStoreData().crop.homeBuildCropNxNData.followedBuildGuidList;
		Vector2 vector;
		Vector2 sizeDelta;
		if (followedBuildGuidList.Count == 0)
		{
			vector = build.gridPos;
			sizeDelta = new Vector2(2f, 2f);
		}
		else
		{
			List<uint> list = ListPool<uint>.Get();
			list.Clear();
			list.Add(build.guid);
			list.AddRange(followedBuildGuidList);
			float num = float.MinValue;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			float num4 = float.MaxValue;
			foreach (uint item in list)
			{
				Vector3 vector2 = AzurWorld.HomeMgr.GetHomeBuild(item)?.buildNode?.position ?? Vector3.zero;
				float x = vector2.x;
				float z = vector2.z;
				num = Mathf.Max(num, x);
				num2 = Mathf.Min(num2, x);
				num3 = Mathf.Max(num3, z);
				num4 = Mathf.Min(num4, z);
			}
			vector = new Vector2(num2 - 1f, num4 - 1f);
			sizeDelta = new Vector2(num - num2 + 2f, num3 - num4 + 2f);
			ListPool<uint>.Release(list);
		}
		gridRect.position = new Vector3(vector.x, gridRect.position.y, vector.y);
		gridRect.sizeDelta = sizeDelta;
		gridPetRect.gameObject.TrySetActive(isActive: false);
	}

	public void RefreshNormalBuildGridSize()
	{
		build.GetGridFullInfo(out var gridPos, out var gridSize, out var petPos, out var petSize, out var rotY);
		gridPetRect.gameObject.SetActive(petSize.x == 0f);
		gridRect.position = new Vector3(gridPos.x, gridRect.position.y, gridPos.y);
		gridRect.sizeDelta = gridSize;
		gridPetRect.gameObject.SetActive(petSize.x > 0f);
		gridPetRect.anchoredPosition = petPos;
		gridPetRect.sizeDelta = petSize;
		nodePetRot1.localRotation = Quaternion.Euler(new Vector3(0f, 0f, rotY));
		nodePetRot2.localRotation = Quaternion.Euler(new Vector3(0f, 0f, rotY));
		effectComp.RefreshSize();
	}

	public void SetState(EHomeBuildLightState state)
	{
		switch (state)
		{
		case EHomeBuildLightState.NONE:
			go.SetActive(value: false);
			break;
		case EHomeBuildLightState.YELLOW:
			go.SetActive(value: true);
			togglePetCan.isOn = true;
			break;
		case EHomeBuildLightState.RED:
			go.SetActive(value: true);
			togglePetCan.isOn = false;
			break;
		case EHomeBuildLightState.GTEEN:
			go.SetActive(value: true);
			togglePetCan.isOn = true;
			break;
		}
		if (m_StateDic == null)
		{
			return;
		}
		foreach (KeyValuePair<EHomeBuildLightState, Transform> item in m_StateDic)
		{
			item.Value.gameObject.SetActive(item.Key == state);
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantInstanceDraw : MonoBehaviour
{
	[SerializeField]
	private int version;

	[SerializeField]
	private PlantAdditionalSource additionalSource;

	[SerializeField]
	private string plantCellDataPath;

	[SerializeField]
	private string mobileCellDataPath;

	[SerializeField]
	private List<string> plantGroupDataPaths = new List<string>();

	[SerializeField]
	private int registerDelayFrames = 2;

	[SerializeField]
	private bool checkPositionChange;

	[SerializeField]
	private bool forceSyncLoad = true;

	private int uniqueId;

	private PlantPrefabData plantPrefabData = new PlantPrefabData();

	private const string resourcePath = "Assets/ResourcesAssets/";

	private int remainingDelayFrames;

	private bool isRegistered;

	private void Awake()
	{
		uniqueId = Guid.NewGuid().ToString().GetHashCode();
		plantPrefabData.cellDataPath = plantCellDataPath;
		plantPrefabData.mobileDataPath = mobileCellDataPath;
		plantPrefabData.groupDataPaths = plantGroupDataPaths;
		plantPrefabData.version = version;
		plantPrefabData.additionalSource = additionalSource;
	}

	private void OnEnable()
	{
		remainingDelayFrames = ((!forceSyncLoad) ? registerDelayFrames : 0);
		isRegistered = false;
	}

	private void Update()
	{
		if (!isRegistered)
		{
			if (remainingDelayFrames > 0)
			{
				remainingDelayFrames--;
				return;
			}
			plantPrefabData.localToWorldMatrix = transform.localToWorldMatrix;
			if (!string.IsNullOrEmpty(plantCellDataPath))
			{
				WorldSceneManager.RegisterPlantCell(uniqueId, plantPrefabData, forceSyncLoad);
				isRegistered = true;
			}
		}
		else if (checkPositionChange)
		{
			Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
			if (localToWorldMatrix != plantPrefabData.localToWorldMatrix)
			{
				WorldSceneManager.UnRegisterPlantCell(uniqueId);
				plantPrefabData.localToWorldMatrix = localToWorldMatrix;
				WorldSceneManager.RegisterPlantCell(uniqueId, plantPrefabData, forceSyncLoad);
			}
		}
	}

	private void OnDisable()
	{
		if (isRegistered && !string.IsNullOrEmpty(plantCellDataPath))
		{
			WorldSceneManager.UnRegisterPlantCell(uniqueId);
		}
		isRegistered = false;
		remainingDelayFrames = 0;
	}

	private void OnDestroy()
	{
		if (isRegistered)
		{
			WorldSceneManager.UnRegisterPlantCell(uniqueId);
			isRegistered = false;
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Dungeon.Tools;

public class RandomDungeonSceneConfig : ScriptableObject
{
	[Serializable]
	public class RandomDungeonScene
	{
		[NonSerialized]
		public bool inspectorShow0001 = true;

		[NonSerialized]
		public bool inspectorShow0011 = true;

		[NonSerialized]
		public bool inspectorShow0101 = true;

		[NonSerialized]
		public bool inspectorShow0111 = true;

		[NonSerialized]
		public bool inspectorShow1111 = true;

		[NonSerialized]
		public bool inspectorShowBossRoom = true;

		public int configMainId;

		public string name = "";

		public float navMeshLinkWidth = 4f;

		public float navMeshLinkHeightOffset = 0.86f;

		public float navMeshLinkLength = 0.15f;

		public List<ScenePrefab> prefab0001 = new List<ScenePrefab>();

		public List<ScenePrefab> prefab0011 = new List<ScenePrefab>();

		public List<ScenePrefab> prefab0101 = new List<ScenePrefab>();

		public List<ScenePrefab> prefab0111 = new List<ScenePrefab>();

		public List<ScenePrefab> prefab1111 = new List<ScenePrefab>();

		public List<ScenePrefab> prefabBossRoom = new List<ScenePrefab>();

		public RandomDungeonScene(int id)
		{
			configMainId = id;
		}
	}

	[Serializable]
	public class ScenePrefab
	{
		public string name;

		public GameObject prefab;

		public GameObject sound;

		public GameObject artPrefab;
	}

	public List<RandomDungeonScene> randomDungeonSceneList = new List<RandomDungeonScene>();
}

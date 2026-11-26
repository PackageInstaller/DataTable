using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeConfig : ScriptableObject
{
	[Serializable]
	public class ColliderData
	{
		public MeshType type = MeshType.Rectangle;

		public Vector3 size = new Vector3(2f, 2f, 2f);

		public Vector3 offset;
	}

	[Serializable]
	public class HomePrefabEditorListItem
	{
		public int ID;

		public string name;

		public string describe;

		public GameObject objRes;

		public string objIcon;

		public Vector2 size = Vector2.one;

		public Vector2 objOffset = Vector2.zero;

		public Vector2 petAreaSize = Vector2.zero;

		public Vector2 petPos = Vector2.zero;

		public int petRot;

		public Vector3 objNameOffset = new Vector3(0f, 1.65f, 0f);

		public Vector2 skillWorkTarget = Vector2.zero;

		public float skillWorkRot;

		public List<ColliderData> colliderList = new List<ColliderData>();

		public bool inspectorShowCollider = true;

		public bool inspectorShowProperties = true;

		public bool inspectorShowHomeTile;

		public bool IsError => objRes == null;

		public HomePrefabEditorListItem(int id)
		{
			ID = id;
		}
	}

	public List<HomePrefabEditorListItem> homeItemList = new List<HomePrefabEditorListItem>();
}

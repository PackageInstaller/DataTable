using System;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class WorldDataArea : WorldDataObject
{
	[Serializable]
	public class Map
	{
		public Vector2 size = new Vector2(50f, 50f);

		public Vector2 imgSize = new Vector2(512f, 512f);

		public Texture2D t2d;

		public Vector2 offset = new Vector2(0f, 0f);

		public float zRot;
	}

	public static bool showArea;

	public Map map;

	public bool useMap;

	public string cellInfo;

	public EWorldAreaType areaType;

	public string teleportation;

	public string enterFocusPoint;

	public bool hierarchyHeightMapArea;

	public float enterScale;
}

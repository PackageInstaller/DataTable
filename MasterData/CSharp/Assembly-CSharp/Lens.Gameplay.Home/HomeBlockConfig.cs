using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Home;

[Serializable]
public class HomeBlockConfig : ScriptableObject
{
	[Serializable]
	public class Grid
	{
		[FormerlySerializedAs("tileType")]
		public HomeGridType gridType;

		public Grid Copy(Grid grid)
		{
			grid.gridType = gridType;
			return grid;
		}
	}

	[Serializable]
	public class GridInfo
	{
		public uint gridId;

		public HomeGridType gridType;
	}

	[Serializable]
	public class Layer
	{
		public int gridMapId = 1;

		public float gridSize = 1f;

		public int gridWidth = 10;

		public int gridHeight = 10;

		public Vector3 birthPos = new Vector3(0f, 0f, 0f);

		public Color meshColor = new Color(120f / 255f, 1f, 120f / 255f, 150f / 255f);

		public Color brushColor = new Color(226f / 255f, 41f / 255f, 32f / 255f, 150f / 255f);

		public Grid brush;

		public List<GridInfo> gridInfos = new List<GridInfo>();

		public List<Color> colorList = new List<Color>();

		public void SetGridType(uint id, HomeGridType type)
		{
			Debug.Log("绘制" + id + " " + type);
			GridInfo gridInfo = gridInfos.Find((GridInfo x) => x.gridId == id);
			if (type == HomeGridType.None)
			{
				if (gridInfo != null)
				{
					gridInfos.Remove(gridInfo);
				}
				return;
			}
			if (gridInfo == null)
			{
				gridInfo = new GridInfo
				{
					gridId = id
				};
				gridInfos.Add(gridInfo);
			}
			gridInfo.gridType = type;
		}

		public Layer()
		{
			brush = new Grid();
		}

		public static Color GetTypeColor(HomeGridType type)
		{
			return type switch
			{
				HomeGridType.None => new Color(0f, 180f / 255f, 1f, 150f / 255f), 
				HomeGridType.Editor => Color.green, 
				HomeGridType.Crop => Color.yellow, 
				HomeGridType.CropEdge => new Color(104f / 255f, 70f / 255f, 21f / 255f, 1f), 
				HomeGridType.Ban => new Color(0f, 0f, 0f, 0.5f), 
				HomeGridType.Ranch => new Color(0f, 1f, 0.3f, 1f), 
				_ => Color.black, 
			};
		}

		public int GetListIndex(Vector2 pos)
		{
			if (pos.x < 0f || pos.y < 0f)
			{
				return 0;
			}
			return (int)pos.x + (int)pos.y * gridWidth;
		}

		public Vector2 GetLayer2DPos(Vector3 relaPos)
		{
			int num = Mathf.FloorToInt(relaPos.x / gridSize);
			int num2 = Mathf.FloorToInt(relaPos.z / gridSize);
			return new Vector2(num, num2);
		}
	}

	public Layer curLayer;

	public Vector3 rootPos;

	public Vector3 rootRot;

	public HomeBlockConfig()
	{
		rootPos = Vector3.zero;
		rootRot = Vector3.zero;
		curLayer = new Layer();
	}
}

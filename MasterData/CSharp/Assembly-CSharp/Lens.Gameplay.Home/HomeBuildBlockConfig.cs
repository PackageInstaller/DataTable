using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Home;

[Serializable]
[CreateAssetMenu(fileName = "HomeBuildBlockConfig", menuName = "Lens/Home/HomeBuildBlockConfig")]
public class HomeBuildBlockConfig : ScriptableObject
{
	[Serializable]
	public class GridInfo
	{
		public int GridX;

		public int GridY;
	}

	[Serializable]
	public class BlockLayer
	{
		public int BlockId;

		public float GridSize = 1f;

		public Vector3 BirthPos;

		public Vector2Int StartPos;

		public Vector2Int EndPos;

		public bool ShowInEditor = true;

		public List<GridInfo> GridInfos = new List<GridInfo>();

		public List<Color> ColorList = new List<Color>();

		public int OnGridWidth()
		{
			return Mathf.Abs(EndPos.x - StartPos.x);
		}

		public int OnGridHeight()
		{
			return Mathf.Abs(EndPos.y - StartPos.y);
		}

		public void SetBan(int gridX, int gridY, bool banned)
		{
			GridInfo gridInfo = GridInfos.Find((GridInfo x) => x.GridX == gridX && x.GridY == gridY);
			if (banned)
			{
				if (gridInfo == null)
				{
					gridInfo = new GridInfo
					{
						GridX = gridX,
						GridY = gridY
					};
					GridInfos.Add(gridInfo);
				}
			}
			else if (gridInfo != null)
			{
				GridInfos.Remove(gridInfo);
			}
		}

		public bool IsBanned(int gridX, int gridY)
		{
			return GridInfos.Exists((GridInfo x) => x.GridX == (uint)gridX && x.GridY == (uint)gridY);
		}

		public static Color GetTypeColor(HomeGridType type)
		{
			return type switch
			{
				HomeGridType.None => new Color(0f, 180f / 255f, 1f, 150f / 255f), 
				HomeGridType.Editor => Color.green, 
				HomeGridType.Ban => new Color(0f, 0f, 0f, 0.5f), 
				_ => Color.black, 
			};
		}

		public Vector2Int GetLayer2DPos(Vector3 relaPos)
		{
			int x = Mathf.FloorToInt(relaPos.x / GridSize);
			int y = Mathf.FloorToInt(relaPos.z / GridSize);
			return new Vector2Int(x, y);
		}
	}

	public List<BlockLayer> BockLayers = new List<BlockLayer>();

	public int EditingLayerIndex = -1;

	public BlockLayer OnGetBlockLayerByBlockId(int blockId)
	{
		if (BockLayers == null)
		{
			return null;
		}
		for (int i = 0; i < BockLayers.Count; i++)
		{
			BlockLayer blockLayer = BockLayers.get_Item(i);
			if (blockLayer.BlockId == blockId)
			{
				return blockLayer;
			}
		}
		return null;
	}
}

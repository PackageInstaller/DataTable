using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeBuildBlockMaker : MonoBehaviour
{
	public HomeBuildBlockConfig config;

	public Color gridLineColor = new Color(0.6f, 0.6f, 0.6f, 0.25f);

	private void OnDrawGizmos()
	{
		if (config == null)
		{
			return;
		}
		for (int i = 0; i < config.BockLayers.Count; i++)
		{
			HomeBuildBlockConfig.BlockLayer blockLayer = config.BockLayers.get_Item(i);
			if (blockLayer != null)
			{
				bool isEditing = config.EditingLayerIndex == i;
				DrawLayer(blockLayer, isEditing);
			}
		}
	}

	private void DrawLayer(HomeBuildBlockConfig.BlockLayer layer, bool isEditing)
	{
		if (!layer.ShowInEditor)
		{
			return;
		}
		Vector3 vector = new Vector3(0f, layer.BirthPos.y, 0f);
		float gridSize = layer.GridSize;
		int num = Mathf.Min(layer.StartPos.x, layer.EndPos.x);
		int num2 = Mathf.Max(layer.StartPos.x, layer.EndPos.x);
		int num3 = Mathf.Min(layer.StartPos.y, layer.EndPos.y);
		int num4 = Mathf.Max(layer.StartPos.y, layer.EndPos.y);
		Color color = (isEditing ? new Color(gridLineColor.r, gridLineColor.g, gridLineColor.b, Mathf.Clamp01(gridLineColor.a * 2f)) : gridLineColor);
		Color color2 = Gizmos.color;
		for (int i = num; i <= num2; i++)
		{
			Gizmos.color = (((i & 1) == 0) ? color : new Color(color.r, color.g, color.b, color.a * 0.5f));
			Vector3 vector2 = vector + new Vector3((float)i * gridSize, 0f, (float)num3 * gridSize);
			Vector3 to = vector + new Vector3((float)i * gridSize, 0f, (float)num4 * gridSize);
			Gizmos.DrawLine(vector2, to);
		}
		for (int j = num3; j <= num4; j++)
		{
			Gizmos.color = (((j & 1) == 0) ? color : new Color(color.r, color.g, color.b, color.a * 0.5f));
			Vector3 vector3 = vector + new Vector3((float)num * gridSize, 0f, (float)j * gridSize);
			Vector3 to2 = vector + new Vector3((float)num2 * gridSize, 0f, (float)j * gridSize);
			Gizmos.DrawLine(vector3, to2);
		}
		Vector3 size = new Vector3(gridSize - 0.05f, 0.05f, gridSize - 0.05f);
		if (layer.ColorList != null && layer.ColorList.Count > 1)
		{
			Gizmos.color = layer.ColorList.get_Item(1);
			for (int k = num3; k < num4; k++)
			{
				for (int l = num; l < num2; l++)
				{
					Gizmos.DrawCube(vector + new Vector3(((float)l + 0.5f) * gridSize, 0f, ((float)k + 0.5f) * gridSize), size);
				}
			}
		}
		if (layer.GridInfos != null)
		{
			foreach (HomeBuildBlockConfig.GridInfo gridInfo in layer.GridInfos)
			{
				int gridX = gridInfo.GridX;
				int gridY = gridInfo.GridY;
				if (gridX >= num && gridX < num2 && gridY >= num3 && gridY < num4)
				{
					Gizmos.color = ((layer.ColorList != null && layer.ColorList.Count > 4) ? layer.ColorList.get_Item(4) : HomeBuildBlockConfig.BlockLayer.GetTypeColor(HomeGridType.Ban));
					Gizmos.DrawCube(vector + new Vector3(((float)gridX + 0.5f) * gridSize, 0f, ((float)gridY + 0.5f) * gridSize), size);
				}
			}
		}
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(new Vector3((layer.BirthPos.x + 0.5f) * gridSize, layer.BirthPos.y, (layer.BirthPos.z + 0.5f) * gridSize), gridSize * 0.8f);
		Gizmos.color = color2;
	}
}

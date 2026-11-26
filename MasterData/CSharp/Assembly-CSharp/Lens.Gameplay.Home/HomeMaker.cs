using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeMaker : MonoBehaviour
{
	public HomeBlockConfig config;

	public bool isOverLayer;

	public Bounds layerBounds;

	public Vector2 overGrid2DPos;

	public Vector2 drawSize = Vector2.one;

	public int flag;

	public int timeFlag = 4;

	public Vector3 overGrid3DPos
	{
		get
		{
			float gridSize = config.curLayer.gridSize;
			return transform.position + new Vector3((overGrid2DPos.x + 0.5f) * gridSize, 0f, (overGrid2DPos.y + 0.5f) * gridSize);
		}
	}

	private void OnDrawGizmos()
	{
		if (!(config == null) && config.curLayer != null)
		{
			DrawLayer();
			DrawBrush();
			DrawBirthTarget();
		}
	}

	private void DrawBirthTarget()
	{
		HomeBlockConfig.Layer curLayer = config.curLayer;
		HomeBlockConfig.Grid brush = curLayer.brush;
		if ((brush != null && brush.gridType == HomeGridType.Ranch) || curLayer.birthPos != Vector3.zero)
		{
			Color color = Gizmos.color;
			Vector3 birthPos = curLayer.birthPos;
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(birthPos, curLayer.gridSize * 0.8f);
			Gizmos.color = color;
		}
	}

	private void DrawLayer()
	{
		HomeBlockConfig.Layer curLayer = config.curLayer;
		Vector3 position = transform.position;
		for (int i = 0; i <= curLayer.gridWidth; i++)
		{
			Color meshColor = curLayer.meshColor;
			Gizmos.color = (((i & 1) == 0) ? meshColor : new Color(meshColor.r, meshColor.g, meshColor.b, meshColor.a / 2f));
			Gizmos.DrawLine(new Vector3((float)i * curLayer.gridSize, 0f, 0f) + position, new Vector3((float)i * curLayer.gridSize, 0f, (float)curLayer.gridHeight * curLayer.gridSize) + position);
		}
		for (int j = 0; j <= curLayer.gridHeight; j++)
		{
			Color meshColor2 = curLayer.meshColor;
			Gizmos.color = (((j & 1) == 0) ? meshColor2 : new Color(meshColor2.r, meshColor2.g, meshColor2.b, meshColor2.a / 2f));
			Gizmos.DrawLine(new Vector3(0f, 0f, (float)j * curLayer.gridSize) + position, new Vector3((float)curLayer.gridWidth * curLayer.gridSize, 0f, (float)j * curLayer.gridSize) + position);
		}
		Vector3 size = new Vector3(curLayer.gridSize - 0.05f, 0.05f, curLayer.gridSize - 0.05f);
		flag++;
		if (flag > timeFlag)
		{
			flag = 0;
		}
		for (int k = 0; k < curLayer.gridHeight; k++)
		{
			for (int l = 0; l < curLayer.gridWidth; l++)
			{
				Gizmos.color = curLayer.colorList.get_Item(0);
				Gizmos.DrawCube(new Vector3(((float)l + 0.5f) * curLayer.gridSize, 0f, ((float)k + 0.5f) * curLayer.gridSize) + position, size);
			}
		}
		foreach (HomeBlockConfig.GridInfo gridInfo in curLayer.gridInfos)
		{
			Vector2 vector = HomeUtil.GridId2Pos(gridInfo.gridId);
			Gizmos.color = curLayer.colorList.get_Item((int)gridInfo.gridType);
			Gizmos.DrawCube(new Vector3((vector.x + 0.5f) * curLayer.gridSize, 0f, (vector.y + 0.5f) * curLayer.gridSize) + position, size);
		}
	}

	private void DrawBrush()
	{
		if (!isOverLayer)
		{
			return;
		}
		HomeBlockConfig.Layer curLayer = config.curLayer;
		Vector3 vector = overGrid3DPos - transform.position;
		Gizmos.color = curLayer.brushColor;
		for (int i = 0; (float)i < drawSize.x; i++)
		{
			for (int j = 0; (float)j < drawSize.y; j++)
			{
				Vector3 vector2 = new Vector3(vector.x + (float)i * curLayer.gridSize, vector.y, vector.z + (float)j * curLayer.gridSize);
				if (vector2.x <= (float)curLayer.gridWidth * curLayer.gridSize && vector2.z <= (float)curLayer.gridHeight * curLayer.gridSize)
				{
					Gizmos.DrawCube(vector2 + transform.position, new Vector3(curLayer.gridSize, 0f, curLayer.gridSize));
				}
			}
		}
	}
}

using System.Collections.Generic;
using UnityEngine;

public class BattleEditMapPointDecoration
{
	public GameObject gameObject { get; private set; }

	public MapPointDecorationData data { get; private set; }

	public BattleEditGridArtData battleEditGridArtData { get; private set; }

	public BattleEditMapPointDecoration(MapPointDecorationData data)
	{
		this.data = data;
		RefreshDecoration();
	}

	public void RefreshDecoration()
	{
		if (gameObject != null)
		{
			DestroySelf();
		}
	}

	public void RefreshPosition(GridVector gridPos)
	{
		data.pos = gridPos;
		Vector3 vector = MapGridLayout.inst.ToWorldPos(data.pos);
		vector = new Vector3(vector.x + data.offset.x, data.realWorldPosY, vector.z + data.offset.z);
		gameObject.transform.position = vector;
	}

	public void DestroySelf()
	{
		Object.DestroyImmediate(gameObject);
	}

	public void Editor_RefreshDataByCtrl(BattleEditGridArtData artData)
	{
		battleEditGridArtData = artData;
		BoxCollider componentInChildren = gameObject.GetComponentInChildren<BoxCollider>();
		data.height = componentInChildren.size.z * componentInChildren.transform.localScale.z;
		List<GridVector> gridsPosOffset = GridVectorHelper.GetGridsPosOffset(componentInChildren, data.yRotate % 2 == 1);
		data.gridsPos.Clear();
		float num = 2.1474836E+09f;
		for (int i = 0; i < gridsPosOffset.Count; i++)
		{
			GridVector gridVector = data.pos + gridsPosOffset.get_Item(i);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
			if (byPos != null)
			{
				data.gridsPos.Add(gridVector);
				num = Mathf.Min(num, byPos.height);
			}
		}
		data.worldPosY = num;
		Vector3 position = gameObject.transform.position;
		position.y = data.realWorldPosY;
		gameObject.transform.position = position;
	}
}

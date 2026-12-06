using UnityEngine;

public class BattleEditMapPointExtraGD
{
	public GameObject gameObject { get; private set; }

	public MapExtraGridOrDecorationData data { get; private set; }

	public BattleEditMapPointExtraGD(MapExtraGridOrDecorationData data)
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
		gameObject = MapGridLayout.inst.CreateExtraGridsOrDecoration(data);
		if (!(gameObject != null))
		{
			return;
		}
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (BattleEditScene.inst.isClickOnGrid)
			{
				componentsInChildren[i].enabled = false;
			}
			BattleEditMapGridLayoutExt.inst.collider2DecorationMap.Add(componentsInChildren[i], data);
		}
	}

	public void DestroySelf()
	{
		Object.DestroyImmediate(gameObject);
	}
}

using UnityEngine;

public class DengerousGrid : BaseSelectGrid
{
	public static BaseSelectGrid Create(Transform parent)
	{
		GameObject gameObject = Object.Instantiate(WMResources.Load<GameObject>("UIPrefabsInMap/SelectGrid/SelectGrid_dengerous"));
		gameObject.transform.SetParent(parent);
		gameObject.transform.position = Define.HIDE_POS;
		DengerousGrid dengerousGrid = new DengerousGrid();
		dengerousGrid.Init(gameObject);
		return dengerousGrid;
	}

	public override void Recycle()
	{
		transform.position = HIDE_POS;
		transform.localEulerAngles = Vector3.zero;
		transform.localScale = Vector3.one;
	}
}

using UnityEngine;

public class RedPoint
{
	public static GameObject Show(Transform parent, float scale = 1f)
	{
		GameObject gameObject = Common.AddChild(parent, "UIPrefabsScenes/Common/hongdian.prefab").gameObject;
		gameObject.transform.localScale = Vector3.one * scale;
		return gameObject;
	}

	public static GameObject ShowNew(Transform parent, float scale = 1f)
	{
		return Common.AddChild(parent, "UIPrefabsScenes/Common/newHong.prefab").gameObject;
	}
}

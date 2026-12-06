using UnityEngine;

namespace GameLogic.WorldModule;

public class ResponseFuncDisableGameObject : ResponseFunc
{
	public override void Exec(WorldTrigger.Param param)
	{
		GameObject gameObject = param.GetGameObject(0);
		if (gameObject != null)
		{
			Transform transform = gameObject.transform;
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
	}
}

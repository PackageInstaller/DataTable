using UnityEngine;

namespace GameLogic.WorldModule;

public class ResponseFuncInvokeTrigger : ResponseFunc
{
	public override void Exec(WorldTrigger.Param param)
	{
		GameObject gameObject = param.GetGameObject(0);
		if (gameObject != null)
		{
			GameObject gameObject2 = param.GetGameObject(1);
			GameObject gameObject3 = param.GetGameObject(2);
			Character incomer = null;
			Collider other = null;
			if (gameObject2 != null)
			{
				incomer = gameObject2.GetComponent<Character>();
			}
			if (gameObject3 != null)
			{
				other = gameObject3.GetComponent<Collider>();
			}
			gameObject.GetComponent<WorldTrigger>()?.InvokeTrigger(incomer, other);
		}
	}
}

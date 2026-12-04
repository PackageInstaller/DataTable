using UnityEngine;

namespace IQIGame.Onigao.Framework;

public abstract class MonoBehaviourOptimized : MonoBehaviour
{
	private static string[] s_PoorPerformingFuncs = new string[4] { "Update", "FixedUpdate", "LateUpdate", "OnApplicationPause" };

	protected virtual void Awake()
	{
	}

	protected virtual bool ignoreMonoMsgCheck()
	{
		return false;
	}
}

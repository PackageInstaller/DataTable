using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Utility;

public class AwakeDestroyUtility : MonoBehaviour
{
	private void Awake()
	{
		if (SingletonMonoManager<UpdateSource>.isInstanced)
		{
			Object.Destroy(gameObject);
		}
	}
}

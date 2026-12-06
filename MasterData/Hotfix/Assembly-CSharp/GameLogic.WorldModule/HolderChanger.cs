using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.WorldModule;

public class HolderChanger : MonoBehaviour
{
	private VirtualCameraHolder _holder;

	private void OnEnable()
	{
		if (!MonoSingleton<WorldCameraCradle>.Valid())
		{
			return;
		}
		WorldCameraCradle worldCameraCradle = MonoSingleton<WorldCameraCradle>.Get();
		if (worldCameraCradle == null)
		{
			return;
		}
		VirtualCameraHolder virtualCameraHolder = worldCameraCradle.CmBrain?.ActiveVirtualCamera?.GetVCHolder();
		if (virtualCameraHolder == null || virtualCameraHolder.holderAlias.IsNullOrEmpty())
		{
			return;
		}
		VirtualCameraHolder[] componentsInChildren = GetComponentsInChildren<VirtualCameraHolder>(includeInactive: true);
		foreach (VirtualCameraHolder virtualCameraHolder2 in componentsInChildren)
		{
			if (virtualCameraHolder2.holderAlias.LineSpliteContain_and(virtualCameraHolder.holderAlias))
			{
				virtualCameraHolder2.gameObject.SetActive(value: true);
				worldCameraCradle.SwitchOn(virtualCameraHolder2);
				_holder = virtualCameraHolder2;
			}
			else
			{
				virtualCameraHolder2.gameObject.SetActive(value: false);
			}
		}
	}

	private void OnDisable()
	{
		if (MonoSingleton<WorldCameraCradle>.Valid() && !(_holder == null))
		{
			MonoSingleton<WorldCameraCradle>.Get()?.SwitchOff(_holder);
			_holder = null;
		}
	}
}

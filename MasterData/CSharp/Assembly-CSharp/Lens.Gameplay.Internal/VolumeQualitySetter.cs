using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Internal;

[ExecuteInEditMode]
public class VolumeQualitySetter : MonoBehaviour
{
	public Volume volumeAfterOpaque;

	public Volume volumeAfterPostProcessing;

	private T GetVolume<T>(bool isLast) where T : VolumeComponent
	{
		if (isLast)
		{
			List<VolumeComponent> components = volumeAfterPostProcessing.sharedProfile.components;
			if (components != null)
			{
				foreach (VolumeComponent item in components)
				{
					if (item as T != null)
					{
						return item as T;
					}
				}
			}
		}
		else
		{
			List<VolumeComponent> components2 = volumeAfterOpaque.sharedProfile.components;
			if (components2 != null)
			{
				foreach (VolumeComponent item2 in components2)
				{
					if (item2 as T != null)
					{
						return item2 as T;
					}
				}
			}
		}
		return null;
	}
}

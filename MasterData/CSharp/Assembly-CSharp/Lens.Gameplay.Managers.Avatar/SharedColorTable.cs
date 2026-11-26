using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class SharedColorTable : ScriptableObject, ISerializationCallbackReceiver
{
	public int channelCount;

	public string sharedColorName;

	public OverlayColorData[] colors;

	public void OnAfterDeserialize()
	{
	}

	public void OnBeforeSerialize()
	{
		if (colors != null)
		{
			OverlayColorData[] array = colors;
			foreach (OverlayColorData obj in array)
			{
				obj.EnsureChannels(channelCount);
				obj.name = sharedColorName;
			}
		}
	}
}

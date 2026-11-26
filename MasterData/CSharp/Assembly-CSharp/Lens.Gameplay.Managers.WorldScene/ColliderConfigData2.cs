using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class ColliderConfigData2 : ScriptableObject
{
	public int blockSize = 128;

	[NonReorderable]
	public List<ColliderInfo2> colliderInfos = new List<ColliderInfo2>();

	public List<string> meshNameList = new List<string>();

	public List<string> soundNameList = new List<string>();

	public string GetMeshPath(int index)
	{
		if (index < 0 || index >= meshNameList.Count)
		{
			return string.Empty;
		}
		return meshNameList.get_Item(index);
	}

	public string GetSoundName(byte index)
	{
		if (index == byte.MaxValue)
		{
			return string.Empty;
		}
		if (index >= soundNameList.Count)
		{
			return string.Empty;
		}
		return soundNameList.get_Item((int)index);
	}
}

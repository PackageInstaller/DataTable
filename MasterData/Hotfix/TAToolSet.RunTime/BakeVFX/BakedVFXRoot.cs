using System.Collections.Generic;
using UnityEngine;

namespace BakeVFX;

public class BakedVFXRoot : MonoBehaviour
{
	public List<ReplaceByBakedVFX> replaceByBakedVfxes;

	private void OnEnable()
	{
		for (int i = 0; i < replaceByBakedVfxes.Count; i++)
		{
			replaceByBakedVfxes.get_Item(i).enabled = true;
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < replaceByBakedVfxes.Count; i++)
		{
			replaceByBakedVfxes.get_Item(i).enabled = false;
		}
	}
}

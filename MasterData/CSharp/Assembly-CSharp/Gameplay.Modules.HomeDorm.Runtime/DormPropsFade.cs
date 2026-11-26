using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm.Runtime;

public class DormPropsFade : MonoBehaviour
{
	private List<Renderer> rendererList;

	private List<MaterialPropertyBlock> materialPropertyBlockList;

	public void OnEnable()
	{
		rendererList = GetComponentsInChildren<Renderer>().ToList();
		materialPropertyBlockList = new List<MaterialPropertyBlock>();
		foreach (Renderer renderer in rendererList)
		{
			_ = renderer;
			materialPropertyBlockList.Add(new MaterialPropertyBlock());
		}
	}

	public void OnDestroy()
	{
		materialPropertyBlockList.Clear();
		materialPropertyBlockList = null;
		rendererList.Clear();
		rendererList = null;
	}

	public void SetFade(float value)
	{
		for (int i = 0; i < rendererList.Count; i++)
		{
			Renderer r = rendererList.get_Item(i);
			MaterialPropertyBlock materialPropertyBlock = materialPropertyBlockList.get_Item(i);
			r.AZGetPropertyBlock(gameObject.name, materialPropertyBlock);
			materialPropertyBlock.SetFloat("_FadeClip", value);
			r.AZSetPropertyBlock(gameObject.name, materialPropertyBlock);
		}
	}
}

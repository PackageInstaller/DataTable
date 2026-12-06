using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class FxAirDropMaterial : MonoBehaviour
{
	public Material FxSourceMat;

	private Dictionary<Renderer, Material> BMJMEBHNKPA;

	private Dictionary<Renderer, Material[]> JDPJAJNPNJP;

	private bool OKIDPCKKBCA;

	private bool IFPEBBOMBFE
	{
		get
		{
			if (BMJMEBHNKPA != null)
			{
				return BMJMEBHNKPA.Count > 0;
			}
			return false;
		}
	}

	public void OnEnable()
	{
		if (FxSourceMat == null)
		{
			return;
		}
		if (!IFPEBBOMBFE)
		{
			Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				Debug.LogError($"{gameObject} 没有找到材质！不要在此挂这个脚本");
				return;
			}
			BMJMEBHNKPA = new Dictionary<Renderer, Material>(componentsInChildren.Length);
			JDPJAJNPNJP = new Dictionary<Renderer, Material[]>(componentsInChildren.Length);
			Renderer[] array = componentsInChildren;
			foreach (Renderer renderer in array)
			{
				if ((renderer is MeshRenderer || renderer is SkinnedMeshRenderer) && renderer.sharedMaterials.Length != 0)
				{
					if (renderer.sharedMaterials.Length > 1)
					{
						Debug.LogError($"{renderer.gameObject}跳过，不支持多维子材质球，这个模型需要拆子物体！");
						continue;
					}
					BMJMEBHNKPA.Add(renderer, renderer.sharedMaterial);
					JDPJAJNPNJP.Add(renderer, new Material[2] { renderer.sharedMaterial, FxSourceMat });
				}
			}
		}
		NDJGPBEGOEC();
	}

	private void OnDestroy()
	{
		if (BMJMEBHNKPA != null)
		{
			BMJMEBHNKPA.Clear();
			BMJMEBHNKPA = null;
		}
		if (JDPJAJNPNJP != null)
		{
			JDPJAJNPNJP.Clear();
			JDPJAJNPNJP = null;
		}
	}

	public FxAirDropMaterial()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void NDJGPBEGOEC()
	{
		if (OKIDPCKKBCA || JDPJAJNPNJP == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, Material[]> item in JDPJAJNPNJP)
		{
			item.Key.materials = item.Value;
		}
		OKIDPCKKBCA = true;
	}

	public void OnDisable()
	{
		if (!OKIDPCKKBCA || BMJMEBHNKPA == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, Material> item in BMJMEBHNKPA)
		{
			item.Key.material = item.Value;
		}
		OKIDPCKKBCA = false;
	}
}

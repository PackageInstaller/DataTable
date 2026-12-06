using System.Collections.Generic;
using UnityEngine;

public sealed class VisionOccluderProxy : MonoBehaviour
{
	public bool IncludeChildren = true;

	public bool IncludeInactive;

	public float HeightOffsetWS;

	public float FootprintExpandWS;

	public float MinThicknessWS;

	public AEJOJEDDOGL FootprintSource;

	public ELABGMENCKB HeightMode;

	public bool OverrideSurfaceProjectionSettings;

	[Tooltip("Used by SurfaceProjectedMask. Empty mask means using exporter default surface layer.")]
	public LayerMask SurfaceLayerMask = 0;

	[Range(32f, 1024f)]
	public int SurfaceProjectionResolution = 256;

	[Tooltip("Extra height range used by the temporary top-down projection camera.")]
	public float SurfaceProjectionHeightPadding = 10f;

	[Tooltip("Proxy pixels lower than surface height + bias are treated as hidden under the surface.")]
	public float SurfaceDepthBias = 0.02f;

	public void HKFEDBKHOCD(List<MeshFilter> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			return;
		}
		if (IncludeChildren)
		{
			MeshFilter[] componentsInChildren = GetComponentsInChildren<MeshFilter>(IncludeInactive);
			foreach (MeshFilter meshFilter in componentsInChildren)
			{
				if (!(meshFilter == null) && !(meshFilter.sharedMesh == null) && (IncludeInactive || meshFilter.gameObject.activeInHierarchy))
				{
					Renderer component = meshFilter.GetComponent<Renderer>();
					if (!(component == null) && (IncludeInactive || component.enabled))
					{
						JNPKKNPHAOK.Add(meshFilter);
					}
				}
			}
		}
		else
		{
			MeshFilter component2 = GetComponent<MeshFilter>();
			Renderer component3 = GetComponent<Renderer>();
			if (component2 != null && component2.sharedMesh != null && component3 != null && (IncludeInactive || (gameObject.activeInHierarchy && component3.enabled)))
			{
				JNPKKNPHAOK.Add(component2);
			}
		}
	}

	public bool MFGKLCEHKDG(out Bounds DFADCJIPDON)
	{
		DFADCJIPDON = default;
		bool flag = false;
		List<MeshFilter> list = new List<MeshFilter>(16);
		HKFEDBKHOCD(list);
		for (int i = 0; i < list.Count; i++)
		{
			MeshFilter meshFilter = list.get_Item(i);
			if (meshFilter == null)
			{
				continue;
			}
			Renderer component = meshFilter.GetComponent<Renderer>();
			if (!(component == null))
			{
				if (!flag)
				{
					DFADCJIPDON = component.bounds;
					flag = true;
				}
				else
				{
					DFADCJIPDON.Encapsulate(component.bounds);
				}
			}
		}
		return flag;
	}
}

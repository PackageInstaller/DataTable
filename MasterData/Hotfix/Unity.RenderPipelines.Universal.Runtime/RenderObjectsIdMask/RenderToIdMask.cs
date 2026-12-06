using System.Collections.Generic;
using UnityEngine;

namespace RenderObjectsIdMask;

[ExecuteAlways]
public class RenderToIdMask : MonoBehaviour
{
	public IDMaskLayer renderObjectsIdMaskOption;

	public List<MeshRenderer> meshRenderers;

	public List<SkinnedMeshRenderer> skinnedMeshRenderers;

	private void OnValidate()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)(ushort)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void Update()
	{
		if (meshRenderers != null)
		{
			foreach (MeshRenderer meshRenderer in meshRenderers)
			{
				if ((bool)meshRenderer)
				{
					meshRenderer.renderingLayerMask |= (uint)renderObjectsIdMaskOption;
				}
			}
		}
		if (skinnedMeshRenderers == null)
		{
			return;
		}
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in skinnedMeshRenderers)
		{
			if ((bool)skinnedMeshRenderer)
			{
				skinnedMeshRenderer.renderingLayerMask |= (uint)renderObjectsIdMaskOption;
			}
		}
	}

	private void OnDisable()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)(ushort)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void ResetRenderingLayerMask()
	{
		uint renderingLayerMask = 1u;
		if (meshRenderers != null)
		{
			foreach (MeshRenderer meshRenderer in meshRenderers)
			{
				if ((bool)meshRenderer)
				{
					meshRenderer.renderingLayerMask = renderingLayerMask;
				}
			}
		}
		if (skinnedMeshRenderers == null)
		{
			return;
		}
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in skinnedMeshRenderers)
		{
			if ((bool)skinnedMeshRenderer)
			{
				skinnedMeshRenderer.renderingLayerMask = renderingLayerMask;
			}
		}
	}

	private void Reset()
	{
		AddChildRenderers();
	}

	public void AddChildRenderers()
	{
		ResetRenderingLayerMask();
		meshRenderers = new List<MeshRenderer>(GetComponentsInChildren<MeshRenderer>(includeInactive: true));
		skinnedMeshRenderers = new List<SkinnedMeshRenderer>(GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true));
		Update();
	}

	public RenderToIdMask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0002: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}

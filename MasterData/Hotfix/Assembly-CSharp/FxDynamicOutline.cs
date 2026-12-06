using RenderObjectsIdMask;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(ParticleSystem))]
[ExecuteAlways]
public class FxDynamicOutline : MonoBehaviour, ADONOKEGLCA
{
	public enum EDJFDKICDPD
	{
		ID_0,
		ID_1,
		ID_2,
		ID_3,
		ID_4,
		ID_5,
		ID_6,
		ID_7
	}

	private static readonly int FCGEFMMJABH = Shader.PropertyToID("_IDSelect");

	private static readonly int KGNLBMFLCAN = Shader.PropertyToID("_OutlineWidth");

	private Material EJPBDCMICCJ;

	public GameObject targetObject;

	public EDJFDKICDPD MaskChannelID;

	[Range(0f, 5f)]
	public float ExtraOutlineWidth;

	public MeshRenderer[] meshRenderers;

	public SkinnedMeshRenderer[] skinnedMeshRenderers;

	private void KAOLMIEJDEC()
	{
		RenderObjectsIdMaskFeature._materialCache?.Clear();
	}

	private void OnEnable()
	{
		CNPMAMGBIBA();
		ParticleSystem component = GetComponent<ParticleSystem>();
		if (EJPBDCMICCJ == null)
		{
			EJPBDCMICCJ = (component ? component.GetComponent<ParticleSystemRenderer>().sharedMaterial : null);
		}
	}

	private void OnDisable()
	{
		HFMBBPLPABC();
	}

	public void Update()
	{
		DIPOLHGLHCF();
		PNKHBCMAHLG((RenderingLayerIDMask)(1 << (int)(MaskChannelID + 24)), ExtraOutlineWidth);
		EJPBDCMICCJ?.SetInt(FCGEFMMJABH, (int)MaskChannelID);
	}

	public void CNPMAMGBIBA()
	{
		HFMBBPLPABC();
		if (targetObject == null)
		{
			meshRenderers = null;
			skinnedMeshRenderers = null;
		}
		else
		{
			meshRenderers = targetObject.GetComponentsInChildren<MeshRenderer>(includeInactive: false);
			skinnedMeshRenderers = targetObject.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: false);
			DIPOLHGLHCF();
		}
	}

	private void DIPOLHGLHCF()
	{
		if (meshRenderers != null)
		{
			MeshRenderer[] array = meshRenderers;
			foreach (MeshRenderer meshRenderer in array)
			{
				if ((bool)meshRenderer)
				{
					meshRenderer.renderingLayerMask |= (uint)(1 << (int)(MaskChannelID + 24));
				}
			}
		}
		if (skinnedMeshRenderers == null)
		{
			return;
		}
		SkinnedMeshRenderer[] array2 = skinnedMeshRenderers;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array2)
		{
			if ((bool)skinnedMeshRenderer)
			{
				skinnedMeshRenderer.renderingLayerMask |= (uint)(1 << (int)(MaskChannelID + 24));
			}
		}
	}

	public void HFMBBPLPABC()
	{
		uint renderingLayerMask = 1u;
		if (meshRenderers != null)
		{
			MeshRenderer[] array = meshRenderers;
			foreach (MeshRenderer meshRenderer in array)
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
		SkinnedMeshRenderer[] array2 = skinnedMeshRenderers;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array2)
		{
			if ((bool)skinnedMeshRenderer)
			{
				skinnedMeshRenderer.renderingLayerMask = renderingLayerMask;
			}
		}
	}

	public void GDIBHDCKNEP(GameObject FPGEFLMBLHH)
	{
		targetObject = FPGEFLMBLHH;
		CNPMAMGBIBA();
	}

	private void PNKHBCMAHLG(RenderingLayerIDMask JJHIEGJDPCP, float FGCMPAFPBJP)
	{
		Material value = null;
		RenderObjectsIdMaskFeature._materialCache?.TryGetValue(JJHIEGJDPCP, out value);
		if (value != null)
		{
			value.SetFloat(KGNLBMFLCAN, FGCMPAFPBJP * 0.01f);
		}
	}

	public FxDynamicOutline()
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
}

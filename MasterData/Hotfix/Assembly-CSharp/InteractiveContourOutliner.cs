using UnityEngine;
using UnityEngine.Rendering.Universal;

[DisallowMultipleComponent]
[ExecuteAlways]
public class InteractiveContourOutliner : MonoBehaviour
{
	private Renderer[] EKPGHPFMOBK;

	private void OnDisable()
	{
		ADLBJJLLHMA();
	}

	public void ADLBJJLLHMA()
	{
		if (ENIIKFAGBOF())
		{
			return;
		}
		Renderer[] eKPGHPFMOBK = EKPGHPFMOBK;
		foreach (Renderer renderer in eKPGHPFMOBK)
		{
			if (renderer != null && (renderer is MeshRenderer || renderer is SkinnedMeshRenderer))
			{
				renderer.renderingLayerMask ^= 2u;
			}
		}
		ContourLineRenderPass.RendererCounter?.Decrease(this);
	}

	private bool ENIIKFAGBOF()
	{
		if (EKPGHPFMOBK != null)
		{
			return EKPGHPFMOBK.Length == 0;
		}
		return true;
	}

	public void FFIJLJLFNCO()
	{
		if (ENIIKFAGBOF())
		{
			return;
		}
		Renderer[] eKPGHPFMOBK = EKPGHPFMOBK;
		foreach (Renderer renderer in eKPGHPFMOBK)
		{
			if (renderer != null && (renderer is MeshRenderer || renderer is SkinnedMeshRenderer))
			{
				renderer.renderingLayerMask |= 2u;
			}
		}
		ContourLineRenderPass.RendererCounter?.Increase(this);
	}

	public InteractiveContourOutliner()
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

	private void OnEnable()
	{
		if (EKPGHPFMOBK == null || EKPGHPFMOBK.Length == 0)
		{
			EKPGHPFMOBK = GetComponentsInChildren<Renderer>();
		}
		FFIJLJLFNCO();
	}

	private void Awake()
	{
		EKPGHPFMOBK = GetComponentsInChildren<Renderer>();
	}
}

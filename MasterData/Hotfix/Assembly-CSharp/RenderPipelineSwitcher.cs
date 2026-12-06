using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class RenderPipelineSwitcher : MonoBehaviour
{
	public RenderPipelineAsset renderPipelineAsset;

	private void Start()
	{
		if (renderPipelineAsset != null && GraphicsSettings.renderPipelineAsset == null)
		{
			GraphicsSettings.renderPipelineAsset = renderPipelineAsset;
		}
	}

	public RenderPipelineSwitcher()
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

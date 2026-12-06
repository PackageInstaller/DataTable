using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal;

[MovedFrom("UnityEngine.Rendering.LWRP")]
public class UniversalRenderPipelineEditorResources : ScriptableObject
{
	[Serializable]
	[ReloadGroup]
	public sealed class ShaderResources
	{
		[Reload("Shaders/Autodesk Interactive/Autodesk Interactive.shadergraph", ReloadAttribute.Package.Root)]
		public Shader autodeskInteractivePS;

		[Reload("Shaders/Autodesk Interactive/Autodesk Interactive Transparent.shadergraph", ReloadAttribute.Package.Root)]
		public Shader autodeskInteractiveTransparentPS;

		[Reload("Shaders/Autodesk Interactive/Autodesk Interactive Masked.shadergraph", ReloadAttribute.Package.Root)]
		public Shader autodeskInteractiveMaskedPS;

		public ShaderResources()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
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

	[Serializable]
	[ReloadGroup]
	public sealed class MaterialResources
	{
		[Reload("Runtime/Materials/Lit.mat", ReloadAttribute.Package.Root)]
		public Material lit;

		[Reload("Runtime/Materials/ParticlesLit.mat", ReloadAttribute.Package.Root)]
		public Material particleLit;

		[Reload("Runtime/Materials/TerrainLit.mat", ReloadAttribute.Package.Root)]
		public Material terrainLit;

		public MaterialResources()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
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

	public ShaderResources shaders;

	public MaterialResources materials;
}

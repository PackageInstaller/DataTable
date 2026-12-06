using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal;

[MovedFrom("UnityEngine.Rendering.LWRP")]
public static class ShaderUtils
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public string path;

		public _003C_003Ec__DisplayClass2_0()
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

		internal bool _003CGetEnumFromPath_003Eb__0(string m)
		{
			return m == path;
		}
	}

	private static readonly string[] s_ShaderPaths = new string[8] { "gf_shader/scene/pbr_env_standard", "Universal Render Pipeline/Simple Lit", "Universal Render Pipeline/Unlit", "Universal Render Pipeline/Terrain/Lit", "Universal Render Pipeline/Particles/Lit", "Universal Render Pipeline/Particles/Simple Lit", "Universal Render Pipeline/Particles/Unlit", "Universal Render Pipeline/Baked Lit" };

	public static string GetShaderPath(ShaderPathID id)
	{
		if (id < ShaderPathID.Lit && id >= ShaderPathID.Count)
		{
			Debug.LogError("Trying to access universal shader path out of bounds");
			return "";
		}
		return s_ShaderPaths[(int)id];
	}

	public static ShaderPathID GetEnumFromPath(string path)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals2.path = path;
		return (ShaderPathID)Array.FindIndex(s_ShaderPaths, (string m) => m == CS_0024_003C_003E8__locals2.path);
	}

	public static bool IsLWShader(Shader shader)
	{
		return s_ShaderPaths.Contains(shader.name);
	}
}

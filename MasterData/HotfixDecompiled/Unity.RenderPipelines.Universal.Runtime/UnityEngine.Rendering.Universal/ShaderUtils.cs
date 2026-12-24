namespace UnityEngine.Rendering.Universal
{
	public static class ShaderUtils
	{
		private static readonly string[] s_ShaderPaths = new string[11]
		{
			"Universal Render Pipeline/Lit", "Universal Render Pipeline/Simple Lit", "Universal Render Pipeline/Unlit", "Universal Render Pipeline/Terrain/Lit", "Universal Render Pipeline/Particles/Lit", "Universal Render Pipeline/Particles/Simple Lit", "Universal Render Pipeline/Particles/Unlit", "Universal Render Pipeline/Baked Lit", "Universal Render Pipeline/Nature/SpeedTree7", "Universal Render Pipeline/Nature/SpeedTree7 Billboard",
			"Universal Render Pipeline/Nature/SpeedTree8_PBRLit"
		};

		public static string GetShaderPath(ShaderPathID id)
		{
			if (WrappersManagerImpl.IsPatched(1116))
			{
				return WrappersManagerImpl.GetPatch(1116).__Gen_Wrap_407(id);
			}
			int num = (int)id;
			int num2 = s_ShaderPaths.Length;
			if (num2 > 0 && num >= 0 && num < num2)
			{
				return s_ShaderPaths[num];
			}
			Debug.LogError("Trying to access universal shader path out of bounds: (" + id.ToString() + ": " + num + ")");
			return "";
		}

		public static ShaderPathID GetEnumFromPath(string path)
		{
			if (WrappersManagerImpl.IsPatched(2248))
			{
				return WrappersManagerImpl.GetPatch(2248).__Gen_Wrap_728(path);
			}
			string path2 = path;
			return (ShaderPathID)Array.FindIndex(s_ShaderPaths, (string m) => m == path2);
		}

		public static bool IsLWShader(Shader shader)
		{
			if (WrappersManagerImpl.IsPatched(2251))
			{
				return WrappersManagerImpl.GetPatch(2251).__Gen_Wrap_0(shader);
			}
			return s_ShaderPaths.Contains(shader.name);
		}
	}
}

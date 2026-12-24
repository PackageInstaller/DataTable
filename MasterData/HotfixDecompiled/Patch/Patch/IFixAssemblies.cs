namespace Patch
{
	public static class IFixAssemblies
	{
		public static readonly string[] All = new string[11]
		{
			"Patch", "Game.Core", "Game.Index", "Unity.RenderPipelines.Core.Runtime", "Unity.Postprocessing.Runtime", "Unity.RenderPipelines.Universal.Runtime", "Game.ShaderKit2.Runtime", "YIUIFramework", "ProceduralUIImage", "Unity.RenderPipeline.Universal.ShaderLibrary",
			"MagicaClothV2"
		};

		public static readonly string[] CdnDistributed = new string[3] { "Patch", "Game.Index", "Game.ShaderKit2.Runtime" };

		public static readonly string[] HotUpdateDistributed = BuildHotUpdateList();

		private static string[] BuildHotUpdateList()
		{
			if (WrappersManagerImpl.IsPatched(193))
			{
				return WrappersManagerImpl.GetPatch(193).__Gen_Wrap_55();
			}
			HashSet<string> hashSet = new HashSet<string>(CdnDistributed, StringComparer.OrdinalIgnoreCase);
			List<string> list = new List<string>(All.Length);
			for (int i = 0; i < All.Length; i++)
			{
				if (!hashSet.Contains(All[i]))
				{
					list.Add(All[i]);
				}
			}
			return list.ToArray();
		}
	}
}

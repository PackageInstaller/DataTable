namespace StoryFlowSequencer
{
	public static class StoryFlowFaceBlendShapeMaskProfileResolver
	{
		public delegate StoryFlowFaceBlendShapeMaskProfile ResolveDelegate(GameObject actor);

		public static ResolveDelegate ResolveOverwrite;

		public static StoryFlowFaceBlendShapeMaskProfile Resolve(GameObject actor)
		{
			return ((ResolveOverwrite == null) ? 0 : 1) switch
			{
				1 => ResolveOverwrite(actor), 
				_ => StoryFlowCharacterPerformConfigProvider.GetFaceBlendShapeMaskProfile((StoryFlowFaceAssetVersion)(1)), 
			};
		}
	}
}

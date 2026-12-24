namespace StoryFlowSequencer
{
	public static class StoryFlowHandCorrectionDefaultResolver
	{
		public delegate StoryFlowHandCorrectionParams? ResolveDelegate(GameObject actor);

		public static ResolveDelegate ResolveOverwrite;

		public static StoryFlowHandCorrectionParams? Resolve(GameObject actor)
		{
			return ((ResolveOverwrite == null) ? 1 : 0) switch
			{
				0 => ResolveOverwrite(actor), 
				_ => null, 
			};
		}
	}
}

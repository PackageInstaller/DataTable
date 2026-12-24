namespace VGame.ModelView.UniScript.Timeline
{
	public static class IKeyableExtensions
	{
		public static bool TryAddParameter(this IKeyable keyable, System.Type type, string memberPath, string transformPath)
		{
			return ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((VGame.ModelView.UniScript.Timeline.IKeyable)(keyable)).animationData)).TryAddParameter((VGame.ModelView.UniScript.Timeline.IKeyable)(keyable), (System.Type)(type), (string)(memberPath), (string)(transformPath));
		}
	}
}

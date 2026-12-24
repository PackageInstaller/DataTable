namespace VGame.ModelView
{
	public class VideoEventObserver
	{
		public Func<ETTask> OnVideoPrepareComplete;

		public Func<ETTask> OnVideoFinish;

		public Func<ETTask> OnVideoFadeOutStart;

		public float TotalTime;
	}
}

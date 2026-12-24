namespace VGame.Battle.Model
{
	public class NumericWatcherInfo
	{
		public SceneType SceneType { get; }

		public INumericWatcher INumericWatcher { get; }

		public NumericWatcherInfo(SceneType sceneType, INumericWatcher numericWatcher)
		{
			SceneType = sceneType;
			INumericWatcher = numericWatcher;
		}
	}
}

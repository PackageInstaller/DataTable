namespace VGame.Battle.Model
{
	public class NumericWatcherAttribute : BaseAttribute
	{
		public SceneType SceneType { get; }

		public int NumericType { get; }

		public NumericWatcherAttribute(SceneType sceneType, int type)
		{
			SceneType = sceneType;
			NumericType = type;
		}
	}
}

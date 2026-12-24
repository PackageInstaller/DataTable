namespace VGame.ModelView
{
	public class LongPressInfo
	{
		public int key;

		public float totalTime;

		public float time;

		public bool press;

		public Action<int> callback;
	}
}

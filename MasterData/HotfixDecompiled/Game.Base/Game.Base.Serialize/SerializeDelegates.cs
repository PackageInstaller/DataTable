namespace Game.Base.Serialize
{
	public class SerializeDelegates
	{
		internal static Func<string, object> LoadFunc;

		public static T Load<T>(string path)
		{
			if (LoadFunc == null)
			{
				throw new Exception("Serialize Module 未初始化，请查阅README.md");
			}
			return (T)LoadFunc(path);
		}
	}
}

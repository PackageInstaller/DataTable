namespace Game.Base.Serialize
{
	public class SerializeInitialization
	{
		public static void Initialize(Func<string, object> func)
		{
			SerializeDelegates.LoadFunc = func;
		}
	}
}

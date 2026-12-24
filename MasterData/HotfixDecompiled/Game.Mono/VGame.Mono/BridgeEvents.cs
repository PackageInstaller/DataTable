namespace VGame.Mono
{
	public class BridgeEvents
	{
		public static Func<int, Transform, GameObject> LoadItemOn;

		public static Func<int, Transform, GameObject> LoadPrefabOn;

		public static Action<int, GameObject> AnimEvent;
	}
}

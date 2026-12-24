namespace VGame.Mono
{
	public class PrefabSerializerMono : MonoBehaviour
	{
		private void OnApplicationQuit()
		{
			SerializedPrefabMap.CloseSerializePrefabFiles();
		}
	}
}

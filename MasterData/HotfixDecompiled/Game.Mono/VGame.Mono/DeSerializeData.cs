namespace VGame.Mono
{
	public class DeSerializeData
	{
		public GameObject RootObject;

		public Dictionary<int, GameObject> GameObjectMap = new Dictionary<int, GameObject>(3000);

		public List<ETTask> Tasks = new List<ETTask>(1000);

		public int PrefabId;

		public int InstantiateSerializerId = 1;
	}
}

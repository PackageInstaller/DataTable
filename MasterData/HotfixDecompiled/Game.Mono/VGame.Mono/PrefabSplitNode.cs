namespace VGame.Mono
{
	public class PrefabSplitNode : MonoBehaviour
	{
		public List<string> Name = new List<string>();

		public List<string> Address = new List<string>();

		public List<GameObject> Objects = new List<GameObject>();

		public int InstantiateCacheId;
	}
}

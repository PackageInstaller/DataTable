namespace VGame.Mono.Avatar
{
	public class AvatarRebindData : MonoBehaviour
	{
		[Serializable]
		public class ColliderData
		{
			public string name;

			public GameObject colliderGo;
		}

		[Serializable]
		public class MagicaClothData
		{
			public List<string> rootBones = new List<string>();

			public List<ColliderData> colliderList = new List<ColliderData>();
		}

		[SerializeField]
		public List<MagicaClothData> magicClothDatas = new List<MagicaClothData>();
	}
}

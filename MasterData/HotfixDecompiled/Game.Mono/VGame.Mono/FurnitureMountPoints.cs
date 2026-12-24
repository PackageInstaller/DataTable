namespace VGame.Mono
{
	public class FurnitureMountPoints : MonoBehaviour
	{
		[Serializable]
		public struct STransformsWithKey
		{
			public string Key;

			public Transform Value;
		}

		public List<Transform> ViewTransforms;

		public List<STransformsWithKey> ViewTransformsWithKey;
	}
}

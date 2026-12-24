namespace Slate
{
	[ExecuteInEditMode]
	public class SavePrefabHelper : MonoBehaviour
	{
		public string prefabAssetPath;

		private GameObject originPrefab;

		public string originPrefabGUID;
	}
}

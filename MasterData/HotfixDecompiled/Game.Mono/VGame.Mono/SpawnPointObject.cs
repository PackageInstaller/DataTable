namespace VGame.Mono
{
	[ExecuteInEditMode]
	public class SpawnPointObject : MonoBehaviour
	{
		public object spawnPointInfo;

		private void Awake()
		{
			GameObject gameObject = new GameObject();
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform), (((byte)(0))) != 0);
			((GameObject)(gameObject)).AddComponent<MeshRenderer>();
			((GameObject)(gameObject)).AddComponent<MeshFilter>();
		}
	}
}

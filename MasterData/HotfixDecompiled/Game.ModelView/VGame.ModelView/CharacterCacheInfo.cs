namespace VGame.ModelView
{
	public class CharacterCacheInfo
	{
		public GameObject gameObject;

		public int refCount;

		internal CharMaterialController dialogueFaceLodController;

		public CharacterCacheInfo(GameObject gameObject, int refCount = 1)
		{
			this.gameObject = gameObject;
			this.refCount = refCount;
		}
	}
}

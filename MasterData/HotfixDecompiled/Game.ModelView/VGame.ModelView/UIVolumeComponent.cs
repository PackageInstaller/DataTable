namespace VGame.ModelView
{
	public class UIVolumeComponent : Entity, IAwake, IDestroy
	{
		public int volumeID;

		public Dictionary<int, UIVolumeInfo> volumeDic = new Dictionary<int, UIVolumeInfo>();

		public Dictionary<string, HashSet<UIVolumeInfo>> volumeKeyDict = new Dictionary<string, HashSet<UIVolumeInfo>>();

		public Dictionary<int, GameObject> volumePrefabDic = new Dictionary<int, GameObject>();

		public Dictionary<int, int> volumeTimerDic = new Dictionary<int, int>();
	}
}

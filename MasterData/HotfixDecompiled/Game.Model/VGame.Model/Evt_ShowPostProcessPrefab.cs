namespace VGame.Model
{
	public struct Evt_ShowPostProcessPrefab : IEventSystemArg
	{
		public VolumePrefabAssetPathType PathType;

		public string Path;

		public FP Duration;

		public VolumeParams Params;
	}
}

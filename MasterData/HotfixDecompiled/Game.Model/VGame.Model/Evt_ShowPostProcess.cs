namespace VGame.Model
{
	public struct Evt_ShowPostProcess : IEventSystemArg
	{
		public VolumeAssetPathType PathType;

		public string Path;

		public FP Duration;

		public VolumeParams Params;
	}
}

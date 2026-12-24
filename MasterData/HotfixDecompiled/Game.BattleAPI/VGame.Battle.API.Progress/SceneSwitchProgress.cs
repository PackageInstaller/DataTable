namespace VGame.Battle.API.Progress
{
	public static class SceneSwitchProgress
	{
		public static readonly ProgressSegment Prepare = new ProgressSegment("Scene.Prepare");

		public static readonly ProgressSegment ShowLoading = new ProgressSegment("Scene.ShowLoading");

		public static readonly ProgressSegment Swap = new ProgressSegment("Scene.Swap");

		public static readonly ProgressSegment Load = new ProgressSegment("Scene.Load");

		public static readonly ProgressSegment Entry = new ProgressSegment("Scene.Entry");

		public static readonly ProgressSegment Domain = new ProgressSegment("Scene.Domain");

		public static readonly ProgressSegment Finish = new ProgressSegment("Scene.Finish");

		public static ProgressSegmentDef[] Default(float swap = 0.13f, float load = 0.55f, float entry = 0.12f, float domain = 0.12f, float finish = 0.08f)
		{
			ProgressSegmentDef[] array = new ProgressSegmentDef[7];
			array[0] = ProgressSegmentDef.Of((ProgressSegment)(Prepare), (1913848805), (184897054), (ProgressSegment)(null));
			array[1] = ProgressSegmentDef.Of((ProgressSegment)(ShowLoading), (1913848805), (-1964931577), (ProgressSegment)(null));
			array[2] = ProgressSegmentDef.Of((ProgressSegment)(Swap), (swap), (-1964931577), (ProgressSegment)(null));
			array[3] = ProgressSegmentDef.Of((ProgressSegment)(Load), (load), (1913848805), (ProgressSegment)(null));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ProgressSegmentDef.Of((ProgressSegment)(Entry), (entry), (-237151512), (ProgressSegment)(null));
			array[5] = ProgressSegmentDef.Of((ProgressSegment)(Domain), (domain), (184897054), (ProgressSegment)(null));
			array[6] = ProgressSegmentDef.Of((ProgressSegment)(Finish), (finish), (474423589), (ProgressSegment)(null));
			return array;
		}
	}
}

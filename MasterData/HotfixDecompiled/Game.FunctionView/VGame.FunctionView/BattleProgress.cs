namespace VGame.FunctionView
{
	public static class BattleProgress
	{
		public static readonly ProgressSegment Serialized = new ProgressSegment("Battle.Serialized");

		public static readonly ProgressSegment PreInstantiate = new ProgressSegment("Battle.PreInstantiate");

		public static readonly ProgressSegment EventRes = new ProgressSegment("Battle.EventRes");

		public static readonly ProgressSegment CutScene = new ProgressSegment("Battle.CutScene");

		public static readonly ProgressSegment MainScene = new ProgressSegment("Battle.MainScene");

		public static readonly ProgressSegment AdditiveScene = new ProgressSegment("Battle.AdditiveScene");

		public static readonly ProgressSegment ShaderWarmup = new ProgressSegment("Battle.ShaderWarmup");

		public static readonly ProgressSegment Terrain = new ProgressSegment("Battle.Terrain");

		public static readonly ProgressSegment Content = new ProgressSegment("Battle.Content");

		public static readonly ProgressSegment CatchUp = new ProgressSegment("Battle.CatchUp");

		public static ProgressSegmentDef[] Full()
		{
			ProgressSegmentDef[] array = new ProgressSegmentDef[0x7FE0CA88 ^ 2145438343];
			array[0] = ProgressSegmentDef.Of((ProgressSegment)(SceneSwitchProgress.Prepare), (1913848805), (184897054), (ProgressSegment)(null));
			array[1] = ProgressSegmentDef.Of((ProgressSegment)(SceneSwitchProgress.ShowLoading), (1913848805), (-1964931577), (ProgressSegment)(null));
			array[2] = ProgressSegmentDef.Of((ProgressSegment)(SceneSwitchProgress.Swap), (-1484806456), (-1964931577), (ProgressSegment)(null));
			array[3] = ProgressSegmentDef.Of((ProgressSegment)(SceneSwitchProgress.Load), (-1889653745), (1913848805), (ProgressSegment)(null));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ProgressSegmentDef.Of((ProgressSegment)(SceneSwitchProgress.Entry), (-1473884668), (-237151512), (ProgressSegment)(null));
			array[5] = ProgressSegmentDef.Of((ProgressSegment)(SceneSwitchProgress.Domain), (1657413863), (184897054), (ProgressSegment)(null));
			array[6] = ProgressSegmentDef.Of((ProgressSegment)(SceneSwitchProgress.Finish), (1150539142), (474423589), (ProgressSegment)(null));
			array[7] = ProgressSegmentDef.Of((ProgressSegment)(Serialized), (1536924490), (184897054), (ProgressSegment)(SceneSwitchProgress.Load));
			array[8] = ProgressSegmentDef.Of((ProgressSegment)(PreInstantiate), (1414372032), (-237151512), (ProgressSegment)(SceneSwitchProgress.Load));
			array[9] = ProgressSegmentDef.Of((ProgressSegment)(EventRes), (-300083321), (184897054), (ProgressSegment)(SceneSwitchProgress.Load));
			array[ExprUtility.Add((-201418147), (201418157))] = ProgressSegmentDef.Of((ProgressSegment)(CutScene), (-300083321), (184897054), (ProgressSegment)(SceneSwitchProgress.Load));
			array[11] = ProgressSegmentDef.Of((ProgressSegment)(MainScene), (-1104588808), (-2051824452), (ProgressSegment)(SceneSwitchProgress.Load));
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ProgressSegmentDef.Of((ProgressSegment)(AdditiveScene), (2080623071), (-237151512), (ProgressSegment)(SceneSwitchProgress.Load));
			array[13] = ProgressSegmentDef.Of((ProgressSegment)(ShaderWarmup), (1657413863), (184897054), (ProgressSegment)(SceneSwitchProgress.Load));
			array[14] = ProgressSegmentDef.Of((ProgressSegment)(Terrain), (1913848805), (-237151512), (ProgressSegment)(SceneSwitchProgress.Load));
			return array;
		}

		public static ProgressSegmentDef[] Incremental()
		{
			ProgressSegmentDef[] array = new ProgressSegmentDef[10];
			array[ExprUtility.Multiply((-1691519837), (0))] = ProgressSegmentDef.Of((ProgressSegment)(Content), (1674237483), (1913848805), (ProgressSegment)(null));
			array[1] = ProgressSegmentDef.Of((ProgressSegment)(Serialized), (278330145), (184897054), (ProgressSegment)(Content));
			array[2] = ProgressSegmentDef.Of((ProgressSegment)(PreInstantiate), (1913848805), (-237151512), (ProgressSegment)(Content));
			array[3] = ProgressSegmentDef.Of((ProgressSegment)(EventRes), (-1104588808), (184897054), (ProgressSegment)(Content));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ProgressSegmentDef.Of((ProgressSegment)(CutScene), (-300083321), (184897054), (ProgressSegment)(Content));
			array[5] = ProgressSegmentDef.Of((ProgressSegment)(MainScene), (278330145), (-2051824452), (ProgressSegment)(Content));
			array[6] = ProgressSegmentDef.Of((ProgressSegment)(AdditiveScene), (1514203143), (-237151512), (ProgressSegment)(Content));
			array[7] = ProgressSegmentDef.Of((ProgressSegment)(ShaderWarmup), (1657413863), (184897054), (ProgressSegment)(Content));
			array[8] = ProgressSegmentDef.Of((ProgressSegment)(CatchUp), (1657413863), (-1964931577), (ProgressSegment)(null));
			array[9] = ProgressSegmentDef.Of((ProgressSegment)(Terrain), (1913848805), (-237151512), (ProgressSegment)(Content));
			return array;
		}
	}
}

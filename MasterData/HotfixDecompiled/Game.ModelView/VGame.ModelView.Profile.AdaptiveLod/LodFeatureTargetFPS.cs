namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class LodFeatureTargetFPS : LodFeatureBase
	{
		private TargetFPS downFPS = (TargetFPS)(0x23965891 ^ 597055631);

		private TargetFPS battle60DownFPS;

		internal void Setup(TargetFPS normal, TargetFPS battle60)
		{
			downFPS = normal;
			battle60DownFPS = battle60;
		}

		public override void AutoDown()
		{
			((LodFeatureBase)(this)).AutoDown();
			FPSSetting.EnterAdaptiveOverride(((int)downFPS), ((int)battle60DownFPS));
			Log.LogInfo((string)(ZString.Format((string)("[AdaptiveLodMgr] TargetFPS down=<Color=red>{0}</Color>"), (FrameRateController.LogicalTargetFps))));
		}

		public override void AutoUp()
		{
			((LodFeatureBase)(this)).AutoUp();
			FPSSetting.ExitAdaptiveOverride();
			Log.LogInfo((string)(ZString.Format((string)("[AdaptiveLodMgr] TargetFPS up=<Color=red>{0}</Color>"), (FrameRateController.LogicalTargetFps))));
		}
	}
}

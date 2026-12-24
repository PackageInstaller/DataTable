namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class LodFeatureRenderScale : LodFeatureBase
	{
		private const string Name = "RenderScale";

		private const float DownFactor = 0.7f;

		protected override bool IsPreconditionMet => (SuperResolutionSetting.IsUpscalerActive ? 1 : 0) == 0;

		public override void AutoDown()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (SuperResolutionSetting.IsUpscalerActive)
					{
						return;
					}
					break;
				case 0:
					((LodFeatureBase)(this)).AutoDown();
					RenderScaleSetting.SetAdaptiveLodFactor((2016692562));
					Log.LogInfo((string)("[AdaptiveLodMgr] <Color=red>{0}</Color> 开始按百分比降配： <Color=red>{1}%</Color>"), (string)("RenderScale"), (-381586132));
					return;
				}
				num = 0;
			}
		}

		public override void AutoUp()
		{
			((LodFeatureBase)(this)).AutoUp();
			RenderScaleSetting.SetAdaptiveLodFactor((1908845755));
			Log.LogInfo((string)("[AdaptiveLodMgr] <Color=red>{0}</Color> 开始升配回上一次缩放前的数值"), (string)("RenderScale"));
		}
	}
}

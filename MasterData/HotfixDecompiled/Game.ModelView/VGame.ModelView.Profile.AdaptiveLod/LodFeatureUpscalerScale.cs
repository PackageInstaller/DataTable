namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class LodFeatureUpscalerScale : LodFeatureBase
	{
		private const int DownStep = 1;

		protected override bool IsPreconditionMet => SuperResolutionSetting.IsUpscalerActive;

		public override void AutoDown()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((LodFeatureBase)(this)).AutoDown();
					num = (SuperResolutionSetting.IsUpscalerActive ? 2 : 0);
					break;
				case 0:
					Log.LogInfo((string)("[AdaptiveLodMgr] <Color=yellow>UpscalerScale</Color> 超分未生效，跳过"));
					return;
				case 2:
					SuperResolutionSetting.SetAdaptiveDownStep((1));
					Log.LogInfo((string)("[AdaptiveLodMgr] <Color=red>UpscalerScale</Color> 超分输入分辨率降 {0} 档"), (1));
					return;
				}
			}
		}

		public override void AutoUp()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((LodFeatureBase)(this)).AutoUp();
					if (SuperResolutionSetting.AdaptiveDownStep == 0)
					{
						return;
					}
					break;
				case 0:
					SuperResolutionSetting.SetAdaptiveDownStep((0));
					Log.LogInfo((string)("[AdaptiveLodMgr] <Color=red>UpscalerScale</Color> 超分输入分辨率恢复"));
					return;
				}
				num = 0;
			}
		}
	}
}

namespace VGame.UniScript.Impl
{
	public class AT_RadialBlurHandler : ASimpleTaskHandler<AT_RadialBlur>
	{
		protected override void OnExecute(AT_RadialBlur task)
		{
			RadialBlurTask radialBlurTask = new RadialBlurTask
			{
				duration = task.duration,
				radialBlurEnable = task.radialBlurEnable,
				radialBlurIntensityEnable = task.radialBlurIntensityEnable,
				radialBlurCenterEnable = task.radialBlurCenterEnable,
				radialBlurSampleCountEnable = task.radialBlurSampleCountEnable,
				radialBlurCharacterMaskEnable = task.radialBlurCharacterMaskEnable,
				radialBlurIntensity = task.radialBlurIntensity,
				radialBlurCenter = task.radialBlurCenter,
				radialBlurSampleCount = task.radialBlurSampleCount,
				curve = task.curve,
				totalTime = task.duration
			};
			((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StartRadialBlurTask((radialBlurTask));
		}
	}
}

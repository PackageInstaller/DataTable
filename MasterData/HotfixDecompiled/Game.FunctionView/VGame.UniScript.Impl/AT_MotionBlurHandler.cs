namespace VGame.UniScript.Impl
{
	public class AT_MotionBlurHandler : ASimpleTaskHandler<AT_MotionBlur>
	{
		protected unsafe override void OnExecute(AT_MotionBlur task)
		{
			MotionBlurTask motionBlurTask = new MotionBlurTask
			{
				duration = task.duration,
				motionBlurEnable = task.motionBlurEnable,
				motionBlurQualityEnable = task.motionBlurQualityEnable,
				motionBlurQuality = task.motionBlurQuality,
				motionBlurIntensityEnable = task.motionBlurIntensityEnable,
				motionBlurIntensity = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref task.motionBlurIntensity)))->AsFloat(),
				motionBlurClampEnable = task.motionBlurClampEnable,
				motionBlurClamp = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref task.motionBlurClamp)))->AsFloat()
			};
			((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StartMotionBlurTask((motionBlurTask));
		}
	}
}

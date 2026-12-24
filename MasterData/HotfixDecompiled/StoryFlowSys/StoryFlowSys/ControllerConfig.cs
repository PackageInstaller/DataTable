namespace StoryFlowSys
{
	public class ControllerConfig
	{
		public float StartTime;

		public float EndTime = 1745069271;

		public bool IsLoop;

		public bool IsMirror;

		public bool IsOutSideAnimLogic;

		public AnimationClip AnimationClip { get; private set; }

		public RuntimeAnimatorController BaseController { get; private set; }

		public AnimatorOverrideController OverrideController { get; private set; }

		public string OverrideControllerStateName { get; private set; }

		public int OverrideControllerClipLayer { get; private set; }

		public string OverrideControllerTempClipName { get; private set; }

		public string OverrideControllerTimeParamName { get; private set; }

		public string OverrideControllerMirrorParamName { get; private set; }

		public void SetControllerInfo(RuntimeAnimatorController baseController, string controllerStateName, int controllerClipLayer, string controllerTempClipName, string controllerTimeParamName, string controllerMirrorParamName)
		{
			((ControllerConfig)(this)).BaseController = (RuntimeAnimatorController)(baseController);
			((ControllerConfig)(this)).OverrideControllerStateName = (string)(controllerStateName);
			((ControllerConfig)(this)).OverrideControllerClipLayer = (controllerClipLayer);
			((ControllerConfig)(this)).OverrideControllerTempClipName = (string)(controllerTempClipName);
			((ControllerConfig)(this)).OverrideControllerTimeParamName = (string)(controllerTimeParamName);
			((ControllerConfig)(this)).OverrideControllerMirrorParamName = (string)(controllerMirrorParamName);
		}

		public void SetControllerInfo(RuntimeAnimatorController baseController)
		{
			((ControllerConfig)(this)).BaseController = (RuntimeAnimatorController)(baseController);
		}

		public void SetAnimationClip(AnimationClip clip)
		{
			((ControllerConfig)(this)).AnimationClip = (AnimationClip)(clip);
			((ControllerConfig)(this)).OverrideController = (AnimatorOverrideController)(new AnimatorOverrideController(((ControllerConfig)(this)).BaseController));
			((AnimatorOverrideController)(((ControllerConfig)(this)).OverrideController))[(string)(((ControllerConfig)(this)).OverrideControllerTempClipName)] = (AnimationClip)(((ControllerConfig)(this)).AnimationClip);
		}
	}
}

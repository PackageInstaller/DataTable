using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld;

public struct PreloadAnimatorData
{
	public ControllerType controllerType;

	public int controllerHash;

	public AnimatorController controller;

	public string path;

	public PriorityData defaultPriorityData;

	public PriorityData overridePriorityData;

	public string[] otherStateNames;

	public PreloadAnimatorData(AnimatorController controller)
	{
		path = null;
		controllerHash = controller.GetHashCode();
		this.controller = controller;
		controllerType = ControllerType.AvatarController;
		defaultPriorityData = PriorityData.Default;
		overridePriorityData = PriorityData.Default;
		otherStateNames = null;
	}

	public PreloadAnimatorData(AnimatorController controller, PriorityData defaultPriorityData)
	{
		path = null;
		controllerHash = controller.GetHashCode();
		this.controller = controller;
		controllerType = ControllerType.AvatarController;
		this.defaultPriorityData = defaultPriorityData;
		overridePriorityData = PriorityData.Default;
		otherStateNames = null;
	}

	public PreloadAnimatorData(AnimatorController controller, PriorityData defaultPriorityData, PriorityData overridePriorityData)
	{
		path = null;
		controllerHash = controller.GetHashCode();
		this.controller = controller;
		controllerType = ControllerType.AvatarController;
		this.defaultPriorityData = defaultPriorityData;
		this.overridePriorityData = overridePriorityData;
		otherStateNames = null;
	}

	public PreloadAnimatorData(string path)
	{
		this.path = path;
		controllerHash = path.GetHashCode();
		controller = null;
		controllerType = ControllerType.Normal;
		defaultPriorityData = PriorityData.Default;
		overridePriorityData = PriorityData.Default;
		otherStateNames = null;
	}

	public PreloadAnimatorData(string path, PriorityData defaultPriorityData)
	{
		this.path = path;
		controllerHash = path.GetHashCode();
		controller = null;
		controllerType = ControllerType.Normal;
		this.defaultPriorityData = defaultPriorityData;
		overridePriorityData = PriorityData.Default;
		otherStateNames = null;
	}

	public PreloadAnimatorData(string path, PriorityData defaultPriorityData, PriorityData overridePriorityData)
	{
		this.path = path;
		controllerHash = path.GetHashCode();
		controller = null;
		controllerType = ControllerType.Normal;
		this.defaultPriorityData = defaultPriorityData;
		this.overridePriorityData = overridePriorityData;
		otherStateNames = null;
	}

	public PreloadAnimatorData(string path, string[] stateNames)
	{
		this.path = path;
		controllerHash = path.GetHashCode();
		controller = null;
		controllerType = ControllerType.Other;
		defaultPriorityData = PriorityData.Default;
		overridePriorityData = PriorityData.Default;
		otherStateNames = stateNames;
	}

	public PreloadAnimatorData(string path, PriorityData data, string[] stateNames, PriorityData overridePriorityData)
	{
		this.path = path;
		controllerHash = path.GetHashCode();
		controller = null;
		controllerType = ControllerType.Overlay;
		defaultPriorityData = data;
		this.overridePriorityData = overridePriorityData;
		otherStateNames = stateNames;
	}
}

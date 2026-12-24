namespace GCloud.LockStep
{
	[Flags]
	public enum LockStepManualUpdateOption
	{
		NotSet = 0,
		UpdateCallback = 1,
		UpdateLoop = 2,
		UpdateAll = UpdateCallback | UpdateLoop
	}
}

namespace IQIGame.Onigao.GamePlay;

public static class RegisterDynParamProcess
{
	public static DynParamProcessBase[] CreateDynParamProcesses(LevelPlayRegionController regionCtrl)
	{
		DynParamProcessBase[] array = new DynParamProcessBase[EntityDynamicParamTypeUtil.EnumLength];
		array[2] = new DynParamProcessTriggerRect(regionCtrl);
		array[3] = new DynParamProcessLedge(regionCtrl);
		array[4] = new DynParamProcessElevator(regionCtrl);
		array[6] = new DynParamProcessSwitchState(regionCtrl);
		array[7] = new DynParamProcessHouse(regionCtrl);
		array[8] = new DynParamProcessArea(regionCtrl);
		return array;
	}
}

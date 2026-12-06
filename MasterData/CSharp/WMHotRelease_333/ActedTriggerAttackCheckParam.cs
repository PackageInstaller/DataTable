using System.Collections.Generic;

public class ActedTriggerAttackCheckParam : IParam
{
	public PerformProcessType Type;

	public BaseUnitCtrl ProcessAttacker;

	public List<BaseUnitCtrl> Targets = new List<BaseUnitCtrl>();

	public PerformData PerformData;
}

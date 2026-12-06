using System.Collections.Generic;

public class UnitForcesChangedParam : IParam
{
	public UnitForces lastUnitForces;

	public UnitForces curUnitForces;

	public BaseUnitModel triggerUnit;

	public List<BaseUnitCtrl> modifiedUnits;

	public PerformData PerformData;
}

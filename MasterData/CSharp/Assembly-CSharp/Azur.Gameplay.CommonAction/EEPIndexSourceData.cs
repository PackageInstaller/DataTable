using System;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class EEPIndexSourceData
{
	public EEEPIndexSourceType indexConstraintType;

	public bool useSpecifiedEntityGroup;

	public WorldConst.EEEPEntityGroup entityGroup;

	public int count = 2;

	public WorldConst.EEEPNumbering index;

	public EEPIndexSourceData()
	{
		indexConstraintType = EEEPIndexSourceType.NoConstraint;
	}

	public EEPIndexSourceData(EEEPIndexSourceType constraintType)
	{
		indexConstraintType = constraintType;
	}
}

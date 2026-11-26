using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class RequestSearch2Args : BaseTransmitArgs
{
	public GetSkillLockDirection2Args skillLockTargetArgs;

	public ELockType LockType;

	public ECampType targetCamp;

	public MyFloat direction;

	public MyFloat angle;

	public ETargetType targetType;

	public List<ELockConditionType> lockConditionType = new List<ELockConditionType>();

	public MyFloat range;

	public MyFloat lockRangeAngle;

	public MyFloat worldLockRangeAngle;

	public MyFloat alertRange;

	public MyFloat useDirection;

	public bool checkAngle = true;

	public bool canNullResetTarget = true;

	public MyFloat worldRange;

	public MyFloat worldAngle;

	public List<int> lockPriority = new List<int>();

	public List<int> worldLockPriority = new List<int>();

	public List<int> elementIDs = new List<int>();

	public List<ELockTargetSortType> lockTargetSortTypes = new List<ELockTargetSortType>();

	public bool cacheTargetPosition;

	public int skillId = -1;

	public bool onlyCacheTargetPosition;

	public override void OnReset()
	{
		base.OnReset();
		direction = 0;
		angle = 0;
		range = 0;
		lockRangeAngle = 0;
		alertRange = 0;
		useDirection = 0;
		lockConditionType.Clear();
		canNullResetTarget = true;
		checkAngle = true;
		worldRange = 0;
		worldAngle = 0;
		elementIDs.Clear();
		lockTargetSortTypes.Clear();
		cacheTargetPosition = false;
		skillId = -1;
		onlyCacheTargetPosition = false;
	}
}

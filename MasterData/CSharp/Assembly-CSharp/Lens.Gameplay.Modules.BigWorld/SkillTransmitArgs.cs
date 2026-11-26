using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillTransmitArgs : BaseTransmitArgs
{
	public int skillId;

	public int index;

	public int slot;

	public int level;

	public ELockType lockType;

	public MyFloat range;

	public MyFloat rad;

	public Vector2 direction;

	public MyVector3 center;

	public bool ignoreCantSkill;

	public bool ignoreSkillCd;

	public bool setCD = true;

	public bool ignoreCheckSkillCondition;

	public bool isRotateToTarget = true;

	public bool isPetPuzzle;

	public bool costHint = true;

	public SkillSource skillSource;

	public bool isNormalNextAttack;

	public bool castKiboUltraSkill;

	public Vector3 forceTargetPosition;

	public Vector3 forceTargetRotation;

	public bool hasForceTargetPos;

	public bool breakCombine;

	public bool ignoreSpCost;

	public bool needSkillPerformance;

	public override void OnReset()
	{
		ignoreCantSkill = false;
		ignoreSkillCd = false;
		ignoreCheckSkillCondition = false;
		setCD = true;
		index = 0;
		slot = 0;
		skillId = 0;
		direction = MyVector2.zero;
		isRotateToTarget = true;
		costHint = true;
		isPetPuzzle = false;
		skillSource = SkillSource.s_null;
		isNormalNextAttack = false;
		castKiboUltraSkill = false;
		breakCombine = false;
		ignoreSpCost = false;
		needSkillPerformance = false;
		base.OnReset();
	}
}

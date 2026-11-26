using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TSkillsub_logic
{
	public int skillId { get; private set; }

	public string skillName { get; private set; }

	public string skillDescribe { get; private set; }

	public int skillLogicType { get; private set; }

	public int skillColor { get; private set; }

	public List<int> skillTag { get; private set; }

	public int coolDown { get; private set; }

	public int kiBoVersusCoolDown { get; private set; }

	public int rndCoolDownMax { get; private set; }

	public int coolDownHint { get; private set; }

	public int coolDownCount { get; private set; }

	public int coolDownDefault { get; private set; }

	public int rndCoolDownDefaultMax { get; private set; }

	public int coolDownCountDefault { get; private set; }

	public int spCost { get; private set; }

	public int targetType { get; private set; }

	public List<int> battleLockPriority { get; private set; }

	public List<int> worldLockPriority { get; private set; }

	public List<int> lockCondition { get; private set; }

	public MyFloat lockRange { get; private set; }

	public MyFloat lockAlertRange { get; private set; }

	public MyFloat lockAngle { get; private set; }

	public MyFloat worldLockRange { get; private set; }

	public MyFloat worldLockAngle { get; private set; }

	public int allowSprint { get; private set; }

	public MyFloat sprintMin { get; private set; }

	public MyFloat sprintMax { get; private set; }

	public int directionType { get; private set; }

	public int indicator { get; private set; }

	public List<int> indicatorValue { get; private set; }

	public int conditionType { get; private set; }

	public List<int> conditionValue { get; private set; }

	public int priority { get; private set; }

	public int castPriority { get; private set; }

	public int castPriorityWeight { get; private set; }

	public MyFloat attackCheckMinDirection { get; private set; }

	public MyFloat attackCheckMaxDirection { get; private set; }

	public MyFloat attackCheckAngleL { get; private set; }

	public MyFloat attackCheckAngleR { get; private set; }

	public MyFloat useDirection { get; private set; }

	public int selfCDGroup { get; private set; }

	public int selfCD { get; private set; }

	public int publicCDGroup { get; private set; }

	public int publicCD { get; private set; }

	public int GCD { get; private set; }

	public int aiToken { get; private set; }

	public int aiTokenResetCD { get; private set; }

	public int aiTokenType { get; private set; }

	public List<int> petSkillLogicTag { get; private set; }

	public List<int> skillValidityCondition { get; private set; }
}

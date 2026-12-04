using System.Collections.Generic;

namespace Model;

public struct RoleUpgradeData
{
	public int roleId;

	public int grade;

	public long exp;

	public long tarExp;

	public bool isKeyGrade;

	public bool isFinished;

	public bool isMaxLv;

	public ERoleUpgradeStatus status;

	public Dictionary<int, RoleUpgradeItem> conditions;

	public Dictionary<int, RoleUpgradeItem> costItems;
}

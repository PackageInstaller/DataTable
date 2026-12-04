using CSnap.UIFramework;

namespace CSnap.Client;

public class RoleGradeData : IParameterData
{
	public int roleId;

	public int beforeGrade;

	public int afterGrade;

	public int windowType;

	public RoleGradeData()
	{
	}

	public RoleGradeData(int roleId, int beforeGrade, int afterGrade)
	{
		this.roleId = roleId;
		this.beforeGrade = beforeGrade;
		this.afterGrade = afterGrade;
	}

	public void SetWindowType(int windowType)
	{
		this.windowType = windowType;
	}
}

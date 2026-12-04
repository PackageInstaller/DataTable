using CSnap.UIFramework;

namespace CSnap.Client;

public class RoleSelectData : IParameterData
{
	public int roleId;

	public int skinId;

	public int partId;

	public int uiType;

	public int entry;

	public bool isReturn;

	public EUIRoleOpenWindowType openWindowType;

	public EUIRoleCloseWindowType closeWindowType;

	public RoleSortType sortType;

	public RoleSortOrder sortOrder;

	public int filter;

	public ERoleListType roleListType;

	public ERoleSelectLockType roleLockType;

	public RoleSelectData(int roleId = 0, RoleSortType sortType = RoleSortType.Level, RoleSortOrder sortOrder = RoleSortOrder.Descending, int filter = 0, EUIRoleOpenWindowType windowType = EUIRoleOpenWindowType.RoleList, EUIRoleCloseWindowType closeWindowType = EUIRoleCloseWindowType.BackToRoleListWindow, int infoTag = 0)
	{
		this.roleId = roleId;
		openWindowType = windowType;
		this.closeWindowType = closeWindowType;
		this.sortType = sortType;
		this.sortOrder = sortOrder;
		this.filter = ((filter == 0) ? int.MaxValue : filter);
		roleListType = GetFoldType();
		roleLockType = ERoleSelectLockType.All;
	}

	public void Clear()
	{
		ClearRoleData();
		ClearFilterData();
	}

	public void ClearRoleData()
	{
		roleId = 0;
		skinId = 0;
		partId = 0;
	}

	public void ClearFilterData()
	{
		ClearFilterSortData();
		roleListType = GetFoldType();
	}

	public void ClearFilterSortData()
	{
		sortOrder = RoleSortOrder.Descending;
		sortType = RoleSortType.Level;
		filter = int.MaxValue;
		roleLockType = ERoleSelectLockType.All;
	}

	public bool IsOnFilter()
	{
		if (sortOrder != RoleSortOrder.Descending)
		{
			return true;
		}
		if (sortType != RoleSortType.Level)
		{
			return true;
		}
		if (filter != int.MaxValue)
		{
			return true;
		}
		if (roleLockType != ERoleSelectLockType.All)
		{
			return true;
		}
		return false;
	}

	public void SetFold(ERoleListType type)
	{
		roleListType = type;
		PlayerPrefsManager.SetInt("RoleDetailsFoldType", (int)type);
	}

	public ERoleListType GetFoldType()
	{
		return (ERoleListType)PlayerPrefsManager.GetInt("RoleDetailsFoldType", 0);
	}
}

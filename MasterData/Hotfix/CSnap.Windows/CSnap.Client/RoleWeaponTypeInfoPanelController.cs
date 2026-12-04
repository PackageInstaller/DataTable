using System.Collections.Generic;
using CSnap.UIFramework;
using cfg.common;

namespace CSnap.Client;

public class RoleWeaponTypeInfoPanelController : APanelController
{
	private MonoRoleWeaponTypeInfoPanelController monoData;

	private int roleId;

	protected override void OnOpen()
	{
		if (Data != null)
		{
			RoleSelectData roleSelectData = Data as RoleSelectData;
			roleId = roleSelectData.roleId;
		}
		RefreshWeaponTypeList();
	}

	protected override void OnClose()
	{
		roleId = 0;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshWeaponTypeList()
	{
		List<RoleType> dataList = PbConfigManager.GetTables().TbRoleType.DataList;
		int num = 0;
		if (roleId != 0)
		{
			RoleBaseConfig roleCfg = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
			if (roleCfg != null && roleCfg.CareerName != 0)
			{
				num = dataList.FindIndex((RoleType type) => type.Id == roleCfg.CareerName);
			}
		}
		num = ((num >= 0) ? num : 0);
		monoData.scrollLeft.UpdateScrollView(dataList, num);
		monoData.scrollLeft.SetSelectChangeCallback(OnSelectChange);
		RefreshSelectInfo(dataList.get_Item(num));
	}

	private void OnSelectChange(int oldIndex, int newIndex)
	{
		List<RoleType> dataList = PbConfigManager.GetTables().TbRoleType.DataList;
		if (newIndex >= 0 && newIndex <= dataList.Count - 1 && oldIndex != newIndex)
		{
			RoleType typeCfg = dataList.get_Item(newIndex);
			RefreshSelectInfo(typeCfg);
		}
	}

	private void RefreshSelectInfo(RoleType typeCfg)
	{
		monoData.txtWeaponName.SetText((uint)typeCfg.Type);
		monoData.txtWeaponInfo.SetText((uint)typeCfg.TypeDescription);
		monoData.txtWeaponType.SetText((uint)typeCfg.Tag);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleWeaponTypeInfoPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

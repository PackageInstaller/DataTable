using System.Collections;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class FiringRoleListLayoutLoopCell : AUISelectLoopCell
{
	private MonoFiringSwitchRoleDetailsListItem monoData;

	private Animation _animator;

	private FiringRangeSwitchRoleData mRoleData;

	public int index;

	public bool isSelect;

	public bool canSelect = true;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoFiringSwitchRoleDetailsListItem>();
		}
		_animator = gameObject.transform.GetChild(0).GetComponent<Animation>();
	}

	public void ClearData()
	{
		Button component = GetComponent<Button>();
		if (null != component)
		{
			component.onClick.RemoveAllListeners();
		}
		mRoleData = null;
		isSelect = false;
		canSelect = true;
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList != null && dataList.Count > index)
		{
			mRoleData = (FiringRangeSwitchRoleData)dataList.get_Item(index);
			this.index = index;
			RoleInfo cachedRoleInfo = mRoleData.CachedRoleInfo;
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get((int)cachedRoleInfo.RoleId);
			if (roleBaseConfig != null)
			{
				RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
				RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
				UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, monoData.rawImgRole);
				UIUtils.SetImageAsync(roleType.TypeIcon, monoData.imgIcon);
				monoData.txtLv.SetText(IntToStringCache.ToStringCached(cachedRoleInfo.Level));
			}
		}
	}

	public override void OnSelected(bool isSelect)
	{
		if (canSelect)
		{
			base.OnSelected(isSelect);
			this.isSelect = isSelect;
			SetSelect(isSelect);
		}
	}

	public void SetSelect(bool isSelect)
	{
		Animation component = _animator.transform.GetChild(0).GetComponent<Animation>();
		if (isSelect)
		{
			component.Play("Ani_RoleDetailsItem_Sel");
		}
		else
		{
			component.Play("Ani_RoleDetailsItem_NoSel");
		}
	}
}

#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleBDDataItem : AUIItemView
{
	private const string Ani_RoleBDDataItem_0 = "Ani_RoleBDDataItem_0";

	private const string Ani_RoleBDDataItem_1 = "Ani_RoleBDDataItem_1";

	private const string Ani_RoleBDDataItem_2 = "Ani_RoleBDDataItem_2";

	private const string Ani_RoleBDDataItem_3 = "Ani_RoleBDDataItem_3";

	private const string Ani_RoleBDDataItem_4 = "Ani_RoleBDDataItem_4";

	private MonoRoleBDDataItem monoData;

	private Animation ani_roleQuality;

	private NewBDCardIconItem skillIconItem;

	private UIButton btn_skillIcon;

	public Action OnClickCallback;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleBDDataItem>();
			ani_roleQuality = monoData.Root.GetComponent<Animation>();
			skillIconItem = monoData.goRoleSkillItem.GetComponent<NewBDCardIconItem>();
			btn_skillIcon = skillIconItem.GetComponent<UIButton>();
			btn_skillIcon.onClick.AddListener(OnClick);
		}
	}

	public void SetRoleId(int index, int roleBaseId)
	{
		monoData.txtIndex.SetText($"D{index}");
		UIUtils.SetActive(monoData.goRoleEmpty, flag: true);
		UIUtils.SetActive(monoData.goRoleNormal, flag: false);
		if (roleBaseId == 0)
		{
			return;
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleBaseId);
		if (roleBaseConfig == null)
		{
			Log.Error($"TbRoleBase Null {roleBaseId}");
			return;
		}
		RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
		if (roleAvatarConfig == null)
		{
			Log.Error($"TbRoleAvatar Null {roleBaseConfig.AvatarId}");
			return;
		}
		UIUtils.SetActive(monoData.goRoleEmpty, flag: false);
		UIUtils.SetActive(monoData.goRoleNormal, flag: true);
		UIUtils.SetImageAsync(roleAvatarConfig.SIcon, monoData.rawimgRole);
		ani_roleQuality.Play("Ani_RoleBDDataItem_0");
	}

	public void ShowItem(int bdId)
	{
		PassiveSkillGroup passiveSkillGroup = null;
		if (bdId != 0)
		{
			passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		}
		bool flag = passiveSkillGroup != null;
		UIUtils.SetActive(monoData.imgBgQuality.gameObject, flag);
		UIUtils.SetActive(monoData.goSkillEmpty, !flag);
		UIUtils.SetActive(monoData.goSkill, flag);
		if (flag)
		{
			switch ((EItemQuality)passiveSkillGroup.GradeLevel)
			{
			case EItemQuality.Golden:
				ani_roleQuality.Play("Ani_RoleBDDataItem_4");
				break;
			case EItemQuality.Purple:
				ani_roleQuality.Play("Ani_RoleBDDataItem_3");
				break;
			case EItemQuality.Blue:
				ani_roleQuality.Play("Ani_RoleBDDataItem_2");
				break;
			default:
				ani_roleQuality.Play("Ani_RoleBDDataItem_1");
				break;
			}
			skillIconItem.ShowItemView(bdId);
		}
	}

	public void SetSelect(bool isSelect)
	{
		UIUtils.SetActive(monoData.goHighlight, isSelect);
	}

	private void OnClick()
	{
		OnClickCallback?.Invoke();
	}
}

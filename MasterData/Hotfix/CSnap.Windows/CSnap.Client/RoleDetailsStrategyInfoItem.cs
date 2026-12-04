using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsStrategyInfoItem : AUIItemView
{
	private MonoRoleDetailsStrategyInfoItem monoData;

	private ModelRole _modelRole;

	private RoleGradeData _roleGradeData;

	private EUIRoleLvPanelType _windowType;

	private uint _attrTimer;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsStrategyInfoItem>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
	}

	protected override void OnClear()
	{
		base.OnClear();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
		RemoveTimer();
	}

	public void Refresh(RoleGradeData data)
	{
		_roleGradeData = data;
		_windowType = (EUIRoleLvPanelType)_roleGradeData.windowType;
		RefreshTitle(_roleGradeData);
		RefreshAttr(_roleGradeData);
		RefreshSkill(_roleGradeData);
		RefreshUnlockBD(_roleGradeData);
		RefreshReward(_roleGradeData);
		monoData.scrollInfo.ScrollToBegin();
	}

	private void RefreshTitle(RoleGradeData data)
	{
		bool flag = _windowType == EUIRoleLvPanelType.Entrance;
		UIUtils.SetActive(monoData.goLv, flag);
		if (flag)
		{
			bool flag2 = _modelRole.IsMaxGrade(data.roleId);
			UIUtils.SetActive(monoData.goMaxLv, flag2);
			UIUtils.SetActive(monoData.goNormalLv, !flag2);
			monoData.txtLv.SetText(IntToStringCache.ToStringCached(data.afterGrade));
		}
	}

	private void RefreshAttr(RoleGradeData data)
	{
		int roleId = data.roleId;
		int grade = data.beforeGrade;
		int afterGrade = data.afterGrade;
		_modelRole.TryGetRole(data.roleId, out var _);
		bool flag = _windowType != EUIRoleLvPanelType.Entrance && _windowType != EUIRoleLvPanelType.Preview;
		if (_windowType == EUIRoleLvPanelType.Preview)
		{
			grade = data.afterGrade - 1;
		}
		if (!flag && data.afterGrade == 0)
		{
			grade = 1;
		}
		Dictionary<int, int> dic = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		Dictionary<int, int> dic2 = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		UIUtils.GetRoleGradeAttributeDic(roleId, grade, ref dic);
		UIUtils.GetWeaponAttrWithGrad(roleId, grade, ref dic2);
		Dictionary<int, int> dic3 = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		Dictionary<int, int> dic4 = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		UIUtils.GetRoleGradeAttributeDic(roleId, afterGrade, ref dic3);
		UIUtils.GetWeaponAttrWithGrad(roleId, afterGrade, ref dic4);
		monoData.listAttr.Clear();
		foreach (KeyValuePair<int, int> item in dic3)
		{
			if (dic3.get_Item(item.Key) == dic.get_Item(item.Key) || item.Key == 12)
			{
				continue;
			}
			MonoRoleDetailsAttrCompareItem component = monoData.listAttr.AddListItem().GetComponent<MonoRoleDetailsAttrCompareItem>();
			if (component != null)
			{
				PbConfigManager.GetTables().TbRoleBase.Get(roleId);
				int key = item.Key;
				Attribute attribute = PbConfigManager.GetTables().TbAttribute.Get(key);
				UIUtils.SetImageAsync(attribute.Icon, component.imgAttriIcon, small: true);
				component.txtAttributeName.SetText((ulong)attribute.Alias);
				UIUtils.SetActive(component.txtSkillLvBefore.gameObject, flag);
				UIUtils.SetActive(component.goImgArrow, flag);
				if (flag)
				{
					component.txtSkillLvBefore.SetText(attribute.GetTbAttrUIText(dic.get_Item(key)));
					component.txtSkillLvAfter.SetText(attribute.GetTbAttrUIText(dic3.get_Item(key)));
				}
				else if (afterGrade == 0)
				{
					component.txtSkillLvAfter.SetText("+0");
				}
				else
				{
					int num = dic3.get_Item(key) - dic.get_Item(key);
					string tbAttrUIText = attribute.GetTbAttrUIText(num);
					component.txtSkillLvAfter.SetText((num > 0) ? ("+" + tbAttrUIText) : tbAttrUIText);
				}
			}
		}
		foreach (KeyValuePair<int, int> item2 in dic4)
		{
			if (dic4.get_Item(item2.Key) == dic2.get_Item(item2.Key) || item2.Key == 12 || (roleId == 2001004001 && (item2.Key == 1005 || item2.Key == 1009)))
			{
				continue;
			}
			MonoRoleDetailsAttrCompareItem component2 = monoData.listAttr.AddListItem().GetComponent<MonoRoleDetailsAttrCompareItem>();
			if (component2 != null)
			{
				PbConfigManager.GetTables().TbRoleBase.Get(roleId);
				int key2 = item2.Key;
				Attribute attribute2 = PbConfigManager.GetTables().TbAttribute.Get(key2);
				UIUtils.SetImageAsync(attribute2.Icon, component2.imgAttriIcon, small: true);
				component2.txtAttributeName.SetText((ulong)attribute2.Alias);
				UIUtils.SetActive(component2.txtSkillLvBefore.gameObject, flag);
				UIUtils.SetActive(component2.goImgArrow, flag);
				if (flag)
				{
					component2.txtSkillLvBefore.SetText(attribute2.GetTbAttrUIText(dic2.get_Item(key2)));
					component2.txtSkillLvAfter.SetText(attribute2.GetTbAttrUIText(dic4.get_Item(key2)));
				}
				else if (afterGrade == 0)
				{
					component2.txtSkillLvAfter.SetText("+0");
				}
				else
				{
					int num2 = dic4.get_Item(key2) - dic2.get_Item(key2);
					string tbAttrUIText2 = attribute2.GetTbAttrUIText(num2);
					component2.txtSkillLvAfter.SetText((num2 > 0) ? ("+" + tbAttrUIText2) : tbAttrUIText2);
				}
			}
		}
		monoData.goAttrTitle.SetActive(monoData.listAttr.GetItemCount() > 0);
	}

	private void RefreshSkill(RoleGradeData data)
	{
		int roleId = data.roleId;
		int beforeGrade = data.beforeGrade;
		int afterGrade = data.afterGrade;
		bool flag = _windowType != EUIRoleLvPanelType.Entrance && _windowType != EUIRoleLvPanelType.Preview;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, afterGrade);
		if (roleGrade == null)
		{
			return;
		}
		RoleGrade roleGrade2 = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, beforeGrade);
		bool flag2 = !flag || roleGrade.SkillLevel > roleGrade2.SkillLevel;
		UIUtils.SetActive(monoData.goSkillTitle, flag2);
		UIUtils.SetActive(monoData.goSkill, flag2);
		if (!flag2)
		{
			return;
		}
		AbilityInformation abilityInformation = PbConfigManager.GetTables().TbAbilityInformation.Get(roleBaseConfig.DefaultAbility.get_Item(0), roleGrade.SkillLevel);
		if (abilityInformation != null)
		{
			monoData.txtSkillName.SetText((ulong)abilityInformation.Name);
			LocalizationManager.Instance.TryGetLanguage((ulong)abilityInformation.Explain.Value, out var value);
			string format = string.Join(" ", value);
			List<string> list = abilityInformation.Param.ConvertAll((float x) => x.ToString());
			object[] args = list.ToArray();
			string text = string.Format(format, args);
			monoData.txtSkillDesc.SetText(text);
			monoData.txtSkillTag.SetTBText(837);
			monoData.txtSkillLvNew.SetText($"Lv.{IntToStringCache.ToStringCached(roleGrade.SkillLevel)}");
			UIUtils.SetActive(monoData.goSkillLvOld, flag);
			UIUtils.SetActive(monoData.goArrow, flag);
			if (flag)
			{
				monoData.txtSkillLvOld.SetText($"Lv.{IntToStringCache.ToStringCached(roleGrade2.SkillLevel)}");
			}
			UIUtils.SetImageAsync(abilityInformation.Icon, monoData.imgSkillIcon);
		}
	}

	private void RefreshUnlockBD(RoleGradeData data)
	{
		int roleId = data.roleId;
		int beforeGrade = data.beforeGrade;
		int afterGrade = data.afterGrade;
		for (int i = beforeGrade + 1; i <= afterGrade; i++)
		{
			_ = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, i)?.BdCard;
		}
	}

	private void RefreshReward(RoleGradeData data)
	{
		bool flag = _modelRole.IsMaxGrade(data.roleId);
		if (_windowType == EUIRoleLvPanelType.Entrance || ((_windowType != EUIRoleLvPanelType.LvUpSuccess) & flag))
		{
			UIUtils.SetActive(monoData.goRewardTitle, flag: false);
			UIUtils.SetActive(monoData.goRewardInfo, flag: false);
			return;
		}
		List<RewardData> rewardList = CollectionPool<List<RewardData>, RewardData>.Get();
		if (_windowType == EUIRoleLvPanelType.Preview)
		{
			_modelRole.GetUpgradeRewardList(data.roleId, data.afterGrade - 1, data.afterGrade, showOwned: true, ref rewardList);
		}
		else
		{
			_modelRole.GetUpgradeRewardList(data.roleId, data.beforeGrade, data.afterGrade, _windowType != EUIRoleLvPanelType.LvUpSuccess, ref rewardList);
		}
		bool flag2 = rewardList.Count > 0;
		UIUtils.SetActive(monoData.goRewardTitle, flag2);
		UIUtils.SetActive(monoData.goRewardInfo, flag2);
		if (flag2)
		{
			monoData.scrollRewardList.UpdateScrollView(rewardList);
		}
	}

	public void HideAttr()
	{
		for (int i = 0; i < monoData.listAttr.GetItemCount(); i++)
		{
			monoData.listAttr.GetItemByIndex(i).gameObject.SetActive(value: false);
		}
	}

	public void HideReward()
	{
		for (int i = 0; i < monoData.scrollRewardList.DataCount; i++)
		{
			monoData.scrollRewardList.GetItem(i).gameObject.SetActive(value: false);
		}
	}

	public void PlayeAttrAnim()
	{
		int count = 0;
		_attrTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			if (count <= monoData.listAttr.GetItemCount())
			{
				GameObject itemByIndex = monoData.listAttr.GetItemByIndex(count);
				if (itemByIndex != null)
				{
					itemByIndex.gameObject.SetActive(value: true);
					Animation component = itemByIndex.GetComponent<Animation>();
					if (component != null)
					{
						component.Play("Ani_RoleDetailsAttrCompareItem_Up");
					}
				}
				count++;
			}
			else
			{
				RemoveTimer();
			}
		}, 0f, -1, 0.1f);
	}

	public void RemoveTimer()
	{
		if (_attrTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_attrTimer);
			_attrTimer = 0u;
		}
	}

	public void PlayRewardAnim()
	{
		for (int i = 0; i < monoData.scrollRewardList.DataCount; i++)
		{
			AUILoopCell item = monoData.scrollRewardList.GetItem(i);
			if (item != null)
			{
				item.gameObject.SetActive(value: true);
				Animation component = item.GetComponent<Animation>();
				if (component != null)
				{
					component.Play("Ani_RoleDetailsStrategyUpgradeSuccessWindowController_Cell_In");
				}
			}
		}
	}
}

using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class SkinAttrItemView : AUIItemView
{
	private MonoSkinAttrItemView monoData;

	private ModelSkin _modelSkin;

	private UISkinPerformanceData _data;

	private bool _isAnimPlaying;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSkinAttrItemView>();
		}
		if (_modelSkin == null)
		{
			_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		_isAnimPlaying = false;
		Signals.Get<SetRoleSkinUIShow>().AddListener(AnimStop);
		Signals.Get<RoleSkinBreakingChanged>().AddListener(BreakingStatusChanged);
		monoData.toggleShow.onValueChanged.AddListener(OnToggleChanged);
	}

	public void OnRefreshSkinAttr(UISkinPerformanceData data)
	{
		_data = data;
		monoData.listAttr.Clear();
		bool flag = false;
		bool flag2 = _data.uiType == 0 && _modelSkin.HasRoleSkinBroken(_data.skinId) && _modelSkin.HasRoleSkin(_data.skinId, _data.roleId);
		if (_data.uiType == 0)
		{
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_data.skinId);
			if (roleSkin == null)
			{
				return;
			}
			if (roleSkin.Property.Contains(30000))
			{
				flag = true;
			}
			else
			{
				CreatePropertyList(roleSkin.Property);
				if (flag2)
				{
					RoleSkinData roleSkinData = _modelSkin.GetRoleSkinData(_data.skinId);
					monoData.toggleShow.SetIsOnWithoutNotify(roleSkinData.isBreaking);
				}
			}
		}
		else
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_data.skinId);
			if (weaponSkin == null)
			{
				return;
			}
			if (weaponSkin.Property.Contains(30000))
			{
				flag = true;
			}
			else
			{
				CreatePropertyList(weaponSkin.Property);
			}
		}
		UIUtils.SetActive(monoData.goShowTog, flag2 && !flag && _data.entry == 0);
		UIUtils.SetActive(monoData.goComingSoon, flag);
	}

	private void CreatePropertyList(List<int> propertyList)
	{
		List<int> list = propertyList.ToList();
		list.Sort(PropertySort);
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = monoData.listAttr.AddListItem();
			UIButton component = gameObject.GetComponent<UIButton>();
			if (component != null)
			{
				component.onClick.RemoveAllListeners();
				int propertyId = list.get_Item(i);
				component.onClick.AddListener(() =>
				{
					OnPropertyClick(propertyId);
				});
				Image component2 = gameObject.transform.GetChild(0).transform.GetChild(1).GetComponent<Image>();
				if (component2 != null)
				{
					UIUtils.SetImageAsync(GetAttrImage(propertyId), component2);
				}
			}
		}
	}

	private int PropertySort(int a, int b)
	{
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(a);
		GameConst gameConst2 = PbConfigManager.GetTables().TbGameConst.Get(a);
		if (gameConst == null || gameConst.IntArray.Count == 0)
		{
			return 1;
		}
		if (gameConst2 == null || gameConst2.IntArray.Count == 0)
		{
			return -1;
		}
		return gameConst.IntArray.get_Item(0) - gameConst2.IntArray.get_Item(0);
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<SetRoleSkinUIShow>().RemoveListener(AnimStop);
		Signals.Get<RoleSkinBreakingChanged>().RemoveListener(BreakingStatusChanged);
		monoData.toggleShow.onValueChanged.RemoveListener(OnToggleChanged);
		_isAnimPlaying = false;
	}

	private void OnPropertyClick(int propertyId)
	{
		switch ((UISkinPerformanceState)propertyId)
		{
		case UISkinPerformanceState.RoleSpecialForm:
			if (RoleDetailsGoController.Instance.GObjInfo.role.roleSkinId != RoleDetailsGoController.Instance.GObjInfo.role.roleSkinIdLoaded)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(919uL);
				break;
			}
			_data.performanceId = propertyId;
			OnBtnAtrFunctionClick();
			break;
		case UISkinPerformanceState.RoleTimeline:
			if (RoleDetailsGoController.Instance.GObjInfo.role.roleSkinId != RoleDetailsGoController.Instance.GObjInfo.role.roleSkinIdLoaded)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(919uL);
				break;
			}
			if (_isAnimPlaying || MonoSingleton<LobbyFactory>.Instance.IsRemovingTimelineScene())
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2241uL);
				break;
			}
			RoleDetailsGoController.Instance.PlayRoleTimeline("", hideUI: false);
			_isAnimPlaying = true;
			break;
		case UISkinPerformanceState.RoleVoice:
			if (RoleDetailsGoController.Instance.GObjInfo.role.roleSkinId != RoleDetailsGoController.Instance.GObjInfo.role.roleSkinIdLoaded)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(919uL);
				break;
			}
			_data.performanceId = propertyId;
			OnBtnAtrFunctionClick();
			break;
		case UISkinPerformanceState.WeaponAct:
			if (RoleDetailsGoController.Instance.WeaponGObjInfo != null && RoleDetailsGoController.Instance.WeaponGObjInfo.weaponSkinId != RoleDetailsGoController.Instance.WeaponGObjInfo.weaponSkinLoadedId)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(919uL);
				break;
			}
			_data.performanceId = propertyId;
			OnBtnAtrFunctionClick();
			break;
		case UISkinPerformanceState.WeaponEffect:
			if (RoleDetailsGoController.Instance.WeaponGObjInfo != null && RoleDetailsGoController.Instance.WeaponGObjInfo.weaponSkinId != RoleDetailsGoController.Instance.WeaponGObjInfo.weaponSkinLoadedId)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(919uL);
				break;
			}
			if (_isAnimPlaying)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2241uL);
				break;
			}
			RoleDetailsGoController.Instance.ShowWeaponEffect(hideUI: false);
			_isAnimPlaying = true;
			break;
		}
	}

	private int GetAttrImage(int attrId)
	{
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(attrId);
		if (gameConst == null || gameConst.IntArray.Count <= 1)
		{
			return 0;
		}
		return gameConst.IntArray.get_Item(1);
	}

	private void OnBtnAtrFunctionClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsPerformanceWindowController", _data);
	}

	private void AnimStop()
	{
		_isAnimPlaying = false;
	}

	private void OnToggleChanged(bool isOn)
	{
		_modelSkin.On_CS_RoleSkinSetBreaking(_data.skinId, isOn);
	}

	private void BreakingStatusChanged(int skinId, bool isBreaking)
	{
		if (_data.skinId == skinId)
		{
			RoleDetailsGoController.Instance.SetBrokenState(isBreaking, useCurve: true);
		}
		if (isBreaking)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2260uL);
		}
	}
}

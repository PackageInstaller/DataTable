#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ActivityW2000SignPreviewItem : AUIItemView
{
	private MonoActivityW2000SignPreviewItem _monoData;

	private ModelActivitySign _modelActivitySign;

	private int _signId;

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityW2000SignPreviewItem>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_monoData.btnItemClick.onClick.AddListener(OnClickSignDayItemBtn);
		Signals.Get<ActivitySignDataRefreshSignal>().AddListener(OnActivitySignDataRefreshSignal);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnItemClick.onClick.RemoveListener(OnClickSignDayItemBtn);
		Signals.Get<ActivitySignDataRefreshSignal>().RemoveListener(OnActivitySignDataRefreshSignal);
	}

	private void OnActivitySignDataRefreshSignal()
	{
		RefreshItemState();
	}

	public void SetData(int signId)
	{
		_signId = signId;
		RefreshUI();
		RefreshItemState();
	}

	private void RefreshUI()
	{
		SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(_signId);
		if (signIn == null)
		{
			CSnapLogInstance.Error("配置错误");
			return;
		}
		foreach (KeyValuePair<int, int> reward in signIn.Rewards)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(reward.Key);
			if (itemsBase == null)
			{
				CSnapLogInstance.Error("配置错误");
				break;
			}
			if (ModelItem.IsRoleSkin(itemsBase.Id))
			{
				_ = 1;
			}
			else
				ModelItem.IsWeaponSkin(itemsBase.Id);
			BindUI();
			UIUtils.SetActive(_monoData.goGrpNum, reward.Value > 0);
			_monoData.txtItemNum.SetText("×" + IntToStringCache.ToStringCached(reward.Value));
			UITextMeshPro txtDay = _monoData.txtDay;
			int days = signIn.Days;
			txtDay.SetText(days.ToString("D2"));
			UIUtils.SetImage(itemsBase.Icon, _monoData.imgItemIcon);
		}
	}

	private void RefreshItemState()
	{
		SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(_signId);
		if (signIn != null && _modelActivitySign.TryGetSignInfo(signIn.Activity, out var info))
		{
			_ = ModelFacade4All.GetModel<ModelLogin>().CumulativeLoginDays;
			bool flag = signIn.Days <= info.DayCount;
			bool flag2 = info.RewardSignDays.Contains(signIn.Days);
			UIUtils.SetActive(_monoData.goRecived, flag2);
			UIUtils.SetActive(_monoData.goCanRecive, flag && !flag2);
		}
	}

	private void OnClickSignDayItemBtn()
	{
		SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(_signId);
		if (signIn == null || !_modelActivitySign.TryGetSignInfo(signIn.Activity, out var info))
		{
			return;
		}
		_ = ModelFacade4All.GetModel<ModelLogin>().CumulativeLoginDays;
		bool flag = signIn.Days <= info.DayCount;
		bool flag2 = info.RewardSignDays.Contains(signIn.Days);
		if (flag && !flag2)
		{
			_modelActivitySign.Rep_CS_GetSignInfo(_signId);
			return;
		}
		foreach (KeyValuePair<int, int> reward in signIn.Rewards)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(reward.Key);
			if (itemsBase == null)
			{
				break;
			}
			if (itemsBase.Type == 105 || itemsBase.Type == 106)
			{
				UISkinData uISkinData = new UISkinData();
				if (itemsBase.Type == 105)
				{
					RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Id);
					if (roleSkin != null)
					{
						uISkinData.roleId = roleSkin.RoleId;
					}
					uISkinData.uiType = 0;
				}
				else
				{
					uISkinData.roleId = ModelFacade4All.GetModel<ModelSkin>().GetRoleIDByWeaponSkin(itemsBase.Id);
					uISkinData.uiType = 1;
				}
				uISkinData.skinId = itemsBase.Id;
				uISkinData.entry = 1;
				MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinOtherJumpWindowController", uISkinData, null, isImmediate: true);
				break;
			}
			ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(reward.Key, reward.Value, transform);
		}
	}
}

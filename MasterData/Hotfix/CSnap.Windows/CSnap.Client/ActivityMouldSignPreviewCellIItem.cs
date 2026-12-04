#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldSignPreviewCellIItem : AUIItemView
{
	private MonoActivityMouldSignPreviewCellIItem _monoData;

	private ModelActivitySign _modelActivitySign;

	private ModelActivity _modelActivity;

	private int _signId;

	private int _actId;

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		GetComponent<UIButton>().onClick.AddListener(OnClickSignDayItemBtn);
		Signals.Get<ActivitySignDataRefreshSignal>().AddListener(OnActivitySignDataRefreshSignal);
	}

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldSignPreviewCellIItem>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		GetComponent<UIButton>().onClick.RemoveListener(OnClickSignDayItemBtn);
		Signals.Get<ActivitySignDataRefreshSignal>().RemoveListener(OnActivitySignDataRefreshSignal);
	}

	private void OnActivitySignDataRefreshSignal()
	{
		RefreshItemState();
	}

	public void SetData(int signId, int actId, int funcIndex)
	{
		_signId = signId;
		if (_actId != actId)
		{
			if (_modelActivity.GetMouldImagePath(actId, funcIndex, 1, out var path))
			{
				UIUtils.SetImageAsync(path, _monoData.rawimgSpBg);
			}
			_actId = actId;
		}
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
				return;
			}
			BindUI();
			bool flag = ModelItem.IsRole(itemsBase.Id);
			bool flag2 = ModelItem.IsRoleSkin(itemsBase.Id);
			_monoData.imgItemBg.gameObject.SetActive(flag | flag2);
			_monoData.imgSkinIcon.gameObject.SetActive(flag2);
			UIUtils.SetActive(_monoData.goGrpNum, reward.Value > 0);
			_monoData.txtItemNum.SetText("×" + IntToStringCache.ToStringCached(reward.Value));
			UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgItemIcon);
		}
		string text = IntToStringCache.ToD2StringCached(signIn.Days);
		_monoData.txtDay.SetText(text);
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

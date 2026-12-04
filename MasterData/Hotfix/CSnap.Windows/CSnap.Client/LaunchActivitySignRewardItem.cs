#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivitySignRewardItem : AUILoopCell
{
	private MonoLaunchActivitySignRewardItem _monoData;

	private ModelActivitySign _modelActivitySign;

	private UIButton _uiButton;

	private int _signId;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLaunchActivitySignRewardItem>();
		}
		if (_uiButton == null)
		{
			_uiButton = GetComponent<UIButton>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		_uiButton.onClick.AddListener(OnClickSignDayItemBtn);
		Signals.Get<ActivitySignDataRefreshSignal>().AddListener(OnActivitySignDataRefreshSignal);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_uiButton.onClick.RemoveListener(OnClickSignDayItemBtn);
		Signals.Get<ActivitySignDataRefreshSignal>().RemoveListener(OnActivitySignDataRefreshSignal);
	}

	private void OnActivitySignDataRefreshSignal()
	{
		RefreshItemState();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		_signId = (int)dataList.get_Item(index);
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
		int key = 0;
		int value = 0;
		using (Dictionary<int, int>.Enumerator enumerator = signIn.Rewards.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				key = current.Key;
				value = current.Value;
			}
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(key);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("配置错误");
			return;
		}
		UIUtils.SetActive(_monoData.goNomal, signIn.Type == 1);
		UIUtils.SetActive(_monoData.goSpecial, signIn.Type != 1);
		UITextMeshPro txtDay = _monoData.txtDay;
		int days = signIn.Days;
		txtDay.SetText(days.ToString("D2"));
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgItemIcon);
		_monoData.txtItemNum.SetText("×" + IntToStringCache.ToStringCached(value));
	}

	private void RefreshItemState()
	{
		SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(_signId);
		if (signIn != null && _modelActivitySign.TryGetSignInfo(signIn.Activity, out var info))
		{
			_ = ModelFacade4All.GetModel<ModelLogin>().CumulativeLoginDays;
			int dayCount = info.DayCount;
			bool flag = signIn.Days <= dayCount;
			bool flag2 = info.RewardSignDays.Contains(signIn.Days);
			UIUtils.SetActive(_monoData.goRecived, flag2);
			UIUtils.SetActive(_monoData.goCanRecive, flag && !flag2);
			UIUtils.SetActive(_monoData.goCanRecive2, flag && !flag2);
			UIUtils.SetActive(_monoData.goNext, dayCount + 1 == signIn.Days);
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

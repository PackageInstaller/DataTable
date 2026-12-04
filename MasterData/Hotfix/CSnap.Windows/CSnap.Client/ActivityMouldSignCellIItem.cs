#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldSignCellIItem : AUILoopCell
{
	private MonoActivityMouldSignCellIItem _monoData;

	private ModelActivitySign _modelActivitySign;

	private ModelActivity _modelActivity;

	private int _signId;

	private int _actId;

	private UIButton _btn;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldSignCellIItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		_btn.onClick.AddListener(OnClickSignDayItemBtn);
		Signals.Get<ActivitySignDataRefreshSignal>().AddListener(OnActivitySignDataRefreshSignal);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_btn.onClick.RemoveListener(OnClickSignDayItemBtn);
		Signals.Get<ActivitySignDataRefreshSignal>().RemoveListener(OnActivitySignDataRefreshSignal);
	}

	private void OnActivitySignDataRefreshSignal()
	{
		RefreshItemState();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		ActivityMouldSignInData activityMouldSignInData = (ActivityMouldSignInData)dataList.get_Item(index);
		_signId = activityMouldSignInData.signinId;
		if (_actId != activityMouldSignInData.actId)
		{
			if (_modelActivity.GetMouldImagePath(activityMouldSignInData.actId, activityMouldSignInData.FuncIndex, 0, out var path))
			{
				UIUtils.SetImageAsync(path, _monoData.rawimgSpBg);
			}
			_actId = activityMouldSignInData.actId;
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
		bool flag = ModelItem.IsRole(itemsBase.Id);
		bool flag2 = ModelItem.IsRoleSkin(itemsBase.Id);
		_monoData.imgItemBg.gameObject.SetActive(flag | flag2);
		_monoData.imgSkinIcon.gameObject.SetActive(flag2);
		UIUtils.SetActive(_monoData.rawimgNormalBg.gameObject, signIn.Type <= 1);
		UIUtils.SetActive(_monoData.rawimgSpBg.gameObject, signIn.Type > 1);
		string text = IntToStringCache.ToD2StringCached(signIn.Days);
		_monoData.txtDay.SetText(text);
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

	public void SetData(int signId)
	{
		_signId = signId;
		RefreshUI();
		RefreshItemState();
	}
}

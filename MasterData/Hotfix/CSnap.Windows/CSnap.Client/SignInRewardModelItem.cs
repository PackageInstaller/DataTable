#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class SignInRewardModelItem : AUILoopCell
{
	private MonoSignInRewardModelItem _monoData;

	private ModelActivitySign _modelActivitySign;

	private int _signId;

	private int _actId;

	public override void OnInitCell()
	{
		base.OnInitCell();
		GetComponent<Button>().interactable = true;
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoSignInRewardModelItem>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		GetComponent<UIButton>().onClick.AddListener(OnClickSignDayItemBtn);
		Signals.Get<ActivitySignDataRefreshSignal>().AddListener(OnActivitySignDataRefreshSignal);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		GetComponent<UIButton>().onClick.RemoveListener(OnClickSignDayItemBtn);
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
		_actId = activityMouldSignInData.actId;
		RefreshUI();
		RefreshItemState();
		RefreshModel(_actId);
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
		if (signIn.Type == 1)
		{
			UIUtils.SetActive(_monoData.goNomal, flag: true);
			UIUtils.SetActive(_monoData.goSP, flag: false);
			UITextMeshPro txtDay = _monoData.txtDay;
			int days = signIn.Days;
			txtDay.SetText(days.ToString("D2"));
			UIUtils.SetImage(itemsBase.Icon, _monoData.imgItemIcon);
			_monoData.txtItemNum.SetText("×" + IntToStringCache.ToStringCached(value));
		}
		else
		{
			UIUtils.SetActive(_monoData.goNomal, flag: false);
			UIUtils.SetActive(_monoData.goSP, flag: true);
			UITextMeshPro txtSPDay = _monoData.txtSPDay;
			int days = signIn.Days;
			txtSPDay.SetText(days.ToString("D2"));
			UIUtils.SetImage(itemsBase.Icon, _monoData.imgSPitemIcon);
			_monoData.txtSPitemNum.SetText("×" + IntToStringCache.ToStringCached(value));
		}
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgItemIcon);
		_monoData.txtItemNum.SetText("×" + IntToStringCache.ToStringCached(value));
	}

	private void RefreshModel(int actId)
	{
		ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(actId);
		if (activityMould == null)
		{
			return;
		}
		if (activityMould.FuncStringParams.Count >= 2)
		{
			string path = activityMould.FuncStringParams.get_Item(0);
			string path2 = activityMould.FuncStringParams.get_Item(1);
			UIUtils.SetImageAsync(path, _monoData.rawimageNormalBg.GetComponent<RawImage>());
			UIUtils.SetImageAsync(path2, _monoData.rawimgSPBg.GetComponent<RawImage>());
		}
		if (activityMould.FuncStringParams2.Count >= 2)
		{
			string htmlString = activityMould.FuncStringParams2.get_Item(0);
			string htmlString2 = activityMould.FuncStringParams2.get_Item(0);
			if (ColorUtility.TryParseHtmlString(htmlString, out var color))
			{
				_monoData.txtDay.SetUnderLayerColor(color);
			}
			if (ColorUtility.TryParseHtmlString(htmlString2, out var color2))
			{
				_monoData.goNext.GetComponent<UITextMeshPro>().SetUnderLayerColor(color2);
			}
		}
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

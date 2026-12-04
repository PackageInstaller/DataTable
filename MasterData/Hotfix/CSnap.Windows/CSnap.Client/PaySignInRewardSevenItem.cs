using System.Collections.Generic;
using CSnap.Core;
using Model;
using cfg.common;

namespace CSnap.Client;

public class PaySignInRewardSevenItem : AUISelectLoopCell
{
	private MonoPaySignInRewardSevenItem monodata;

	private SignIn curSignData;

	private int rewardid;

	private int rewardcount;

	protected override void OnInit()
	{
		base.OnInit();
		if (monodata == null)
		{
			monodata = GetComponent<MonoPaySignInRewardSevenItem>();
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
		transform.GetChild(0).GetComponent<UIButton>().onClick.AddListener(OnClickBtn);
	}

	protected override void OnClose()
	{
		base.OnClose();
		transform.GetChild(0).GetComponent<UIButton>().onClick.RemoveListener(OnClickBtn);
	}

	public void SetData(SignIn _data)
	{
		curSignData = _data;
		foreach (KeyValuePair<int, int> reward in _data.Rewards)
		{
			rewardid = reward.Key;
			rewardcount = reward.Value;
		}
		UITextMeshPro txtDaySeven = monodata.txtDaySeven01;
		int days = _data.Days;
		txtDaySeven.text = days.ToString("00");
		UITextMeshPro txtDaySeven2 = monodata.txtDaySeven02;
		days = _data.Days;
		txtDaySeven2.text = days.ToString("00");
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(rewardid);
		if (itemsBase != null)
		{
			UIUtils.SetImageAsync(itemsBase.Icon, monodata.imgIcon);
			monodata.txtItemName.text = UIUtils.GetLanguageText(itemsBase.Name);
		}
		RefreshItemState();
	}

	private void RefreshItemState()
	{
		SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(curSignData.Id);
		if (signIn != null && ModelFacade4Lobby.GetModel<ModelActivitySign>().TryGetSignInfo(signIn.Activity, out var info))
		{
			_ = ModelFacade4All.GetModel<ModelLogin>().CumulativeLoginDays;
			int dayCount = info.DayCount;
			bool flag = signIn.Days <= dayCount;
			bool flag2 = info.RewardSignDays.Contains(signIn.Days);
			if (!ModelFacade4Lobby.GetModel<ModelActivitySign>().GetSignIsRecharge(signIn.Activity))
			{
				UIUtils.SetActive(monodata.goLock, flag: true);
			}
			else
			{
				UIUtils.SetActive(monodata.goLock, !flag);
				UIUtils.SetActive(monodata.goCanGet, flag && !flag2);
			}
			UIUtils.SetActive(monodata.goGetDone, flag2);
			UIUtils.SetActive(monodata.goTomorrowGet, dayCount + 1 == signIn.Days);
		}
	}

	private void OnClickBtn()
	{
		if (curSignData == null)
		{
			return;
		}
		_ = ModelFacade4All.GetModel<ModelLogin>().CumulativeLoginDays;
		if (!ModelFacade4Lobby.GetModel<ModelActivitySign>().TryGetSignInfo(curSignData.Activity, out var info))
		{
			return;
		}
		bool flag = curSignData.Days <= info.DayCount;
		bool flag2 = info.RewardSignDays.Contains(curSignData.Days);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(rewardid);
		if (flag && !flag2)
		{
			ModelFacade4Lobby.GetModel<ModelActivitySign>().Rep_CS_GetSignInfo(curSignData.Id);
			return;
		}
		UISkinData uISkinData = new UISkinData();
		if (itemsBase.Type == 105 || itemsBase.Type == 106)
		{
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
			uISkinData.skinId = rewardid;
			uISkinData.entry = 1;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinOtherJumpWindowController", uISkinData, null, isImmediate: true);
		}
		else
		{
			ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(rewardid, rewardcount, transform);
		}
	}
}

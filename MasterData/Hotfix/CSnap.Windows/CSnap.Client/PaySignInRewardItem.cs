using System.Collections.Generic;
using Model;
using cfg.common;

namespace CSnap.Client;

public class PaySignInRewardItem : AUISelectLoopCell
{
	private MonoPaySignInRewardItem monodata;

	private SignIn curSignData;

	private int rewardid;

	private int rewardcount;

	protected override void OnInit()
	{
		base.OnInit();
		if (monodata == null)
		{
			monodata = GetComponent<MonoPaySignInRewardItem>();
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
		UITextMeshPro txtDay = monodata.txtDay;
		int days = _data.Days;
		txtDay.text = days.ToString("00");
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(rewardid);
		if (itemsBase != null)
		{
			UIUtils.SetImageAsync(itemsBase.Icon, monodata.imgIcon);
			monodata.txtItemName.text = UIUtils.GetLanguageText(itemsBase.Name);
			monodata.txtItemNum.gameObject.SetActive(rewardcount > 1);
			monodata.txtItemNum.text = rewardcount.ToString();
		}
		if (_data.Type != 1)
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
			bool signIsRecharge = ModelFacade4Lobby.GetModel<ModelActivitySign>().GetSignIsRecharge(signIn.Activity);
			bool flag = signIn.Days <= dayCount;
			bool flag2 = info.RewardSignDays.Contains(signIn.Days);
			if (!signIsRecharge)
			{
				UIUtils.SetActive(monodata.goLock, flag: true);
				UIUtils.SetActive(monodata.goTomorrowGet, flag: false);
				UIUtils.SetActive(monodata.goGetHint, flag && !flag2);
			}
			else
			{
				UIUtils.SetActive(monodata.goLock, !flag);
				UIUtils.SetActive(monodata.goCanGet, flag && !flag2);
				UIUtils.SetActive(monodata.goTomorrowGet, dayCount + 1 == signIn.Days);
			}
			UIUtils.SetActive(monodata.goGetDone, flag2);
		}
	}

	private void OnClickBtn()
	{
		if (curSignData == null)
		{
			return;
		}
		_ = ModelFacade4All.GetModel<ModelLogin>().CumulativeLoginDays;
		if (ModelFacade4Lobby.GetModel<ModelActivitySign>().TryGetSignInfo(curSignData.Activity, out var info))
		{
			bool flag = curSignData.Days <= info.DayCount;
			bool flag2 = info.RewardSignDays.Contains(curSignData.Days);
			PbConfigManager.GetTables().TbItemsBase.Get(rewardid);
			if (flag && !flag2)
			{
				ModelFacade4Lobby.GetModel<ModelActivitySign>().Rep_CS_GetSignInfo(curSignData.Id);
			}
			else
			{
				ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(rewardid, rewardcount, transform);
			}
		}
	}
}

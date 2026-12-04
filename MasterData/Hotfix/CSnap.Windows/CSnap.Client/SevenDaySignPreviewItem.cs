#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using Model;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class SevenDaySignPreviewItem : AUIItemView
{
	private MonoSevenDaySignPreviewItem _monoData;

	private ModelActivitySign _modelActivitySign;

	private const string ImgDayNumPath = "Assets/GameRes/UI/Lobby/Atlas/ActSign/Img_ActSign_Num_{0}.png";

	private int _signId;

	private UIButton _btn;

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_btn.onClick.AddListener(OnClickSignDayItemBtn);
		Signals.Get<ActivitySignDataRefreshSignal>().AddListener(OnActivitySignDataRefreshSignal);
	}

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoSevenDaySignPreviewItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		_btn.onClick.RemoveListener(OnClickSignDayItemBtn);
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
			bool active = ModelItem.IsRoleSkin(itemsBase.Id) || ModelItem.IsWeaponSkin(itemsBase.Id);
			BindUI();
			_monoData.imgSkinTag.gameObject.SetActive(active);
			UIUtils.SetActive(_monoData.goGrpNum, reward.Value > 0);
			_monoData.txtItemNum.SetText("×" + IntToStringCache.ToStringCached(reward.Value));
			_monoData.listDayNum.IdleAll();
			List<int> list = NumberToList(signIn.Days);
			for (int i = 0; i < list.Count; i++)
			{
				Image component = _monoData.listDayNum.AddListItem().GetComponent<Image>();
				UIUtils.SetImageAsync($"Assets/GameRes/UI/Lobby/Atlas/ActSign/Img_ActSign_Num_{list.get_Item(i)}.png", component);
			}
			UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgItemIcon);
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

	public static List<int> NumberToList(int number)
	{
		List<int> list = new List<int>();
		int num = math.abs(number);
		if (num == 0)
		{
			return new List<int> { 0 };
		}
		while (num > 0)
		{
			list.Add(num % 10);
			num /= 10;
		}
		list.Reverse();
		return list;
	}
}

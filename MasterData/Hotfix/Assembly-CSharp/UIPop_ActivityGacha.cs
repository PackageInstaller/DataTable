using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_ActivityGacha : UIBase
{
	private static readonly string START_GACHA_ANIM = "Pop_ActivityExploreGacha_Interact";

	public UICtrl_ActivityGachaList[] arrCtrl_gachaList = new UICtrl_ActivityGachaList[3];

	public UI2DSprite uiSprite_gacha1;

	public UI2DSprite uiSprite_gacha10;

	public UILabel uiLabel_gacha1;

	public UILabel uiLabel_gacha10;

	public Component_Coin component_Coin;

	public GameObject uiObj_mask;

	private Ctrl_ActivityGacha _ctrl;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityGacha_RefreshPool>(CallBack_RefreshPool);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityGacha_RefreshCoin>(CallBack_RefreshCoin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityGacha_RefreshMask>(CallBack_RefreshMask);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityGacha>();
		CallBack_RefreshMask(enabled: false);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityGacha_RefreshPool>(CallBack_RefreshPool);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityGacha_RefreshCoin>(CallBack_RefreshCoin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityGacha_RefreshMask>(CallBack_RefreshMask);
	}

	public void CB_Gacha1()
	{
		_ctrl.RP_Gacha(1, () =>
		{
			PlayGachaAnim();
		});
	}

	public void CB_Gacha10()
	{
		_ctrl.RP_Gacha(10, () =>
		{
			PlayGachaAnim();
		});
	}

	public void Anim_StartGacha()
	{
		if (arrCtrl_gachaList != null)
		{
			for (int i = 0; i < arrCtrl_gachaList.Length; i++)
			{
				arrCtrl_gachaList[i]?.PlayGachaAnim();
			}
		}
	}

	private void CallBack_RefreshPool(int index, List<(GameData_ActivityGachaItem, int)> listItem)
	{
		if (index >= 0 && index < arrCtrl_gachaList.Length)
		{
			arrCtrl_gachaList[index].RefreshData(listItem);
		}
	}

	private void CallBack_RefreshCoin(GameData_Item item, int count)
	{
		if (item != null)
		{
			uiSprite_gacha1.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(item.icon);
			uiSprite_gacha10.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(item.icon);
			uiLabel_gacha1.text = count.ToString();
			uiLabel_gacha10.text = (count * 10).ToString();
			if (component_Coin != null)
			{
				component_Coin.SetItemId(item.ID);
			}
		}
	}

	private void CallBack_RefreshMask(bool enabled)
	{
		GLMisc.SetActive(uiObj_mask, enabled);
	}

	private void PlayGachaAnim()
	{
		PlayAnim(START_GACHA_ANIM, 1);
	}
}

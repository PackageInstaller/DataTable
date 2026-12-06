using System;
using System.Collections.Generic;
using App.GameLogic.Controller;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_GachaResult : UIBase
{
	[Header("抽卡结果展示")]
	public UICtrl_gachaList UICtrlGachaList;

	public UI2DSprite uiSprite_gachaCostIcon;

	public UILabel uiLabel_gachaCostNum;

	public GameObject uiObj_btnAgain;

	public GameObject uiObj_btnSure;

	public GameObject uiObj_btnSureMiddle;

	public GameObject uiObj_btnShare;

	private static readonly string SHARE_DAY_KEY = "ShareBtnDay_UI_GachaResult";

	private static readonly string SHARE_SORT = "1";

	private Ctrl_Gacha _ctrlGacha;

	private int _gachaCoinId;

	private int _gachaCount = 1;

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
		RefreshShareBtnVisible();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_ShowGot>(CallBack_ShowGachaResult);
		_ctrlGacha = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Gacha>();
		PlayAnim("Cloud", 2);
		PlayAnim("BackDrop", 3);
		DelayInvoke(0.5f, () =>
		{
			PlayAnim("ButtonEnter", 4);
		});
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_ShowGot>(CallBack_ShowGachaResult);
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (GLMisc.GetActive(uiObj_btnShare))
		{
			float num = 1f + Mathf.Sin(Time.time * 3f) * 0.05f;
			uiObj_btnShare.transform.localScale = new Vector3(num, num, 1f);
		}
	}

	private void CallBack_ShowGachaResult(List<GachaCardInfo> gachaCardInfos, int poolId, int coinId, int count)
	{
		UICtrlGachaList.RefreshData(gachaCardInfos);
		_gachaCoinId = coinId;
		_gachaCount = count;
		RefreshBottomBtn(poolId);
		int num = ((count == 10) ? _ctrlGacha.GetGachaPoolTenCost(poolId) : count);
		GLMisc.SetText(uiLabel_gachaCostNum, num.ToString());
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(_gachaCoinId);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(uiSprite_gachaCostIcon, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(data.icon));
		}
		if (gachaCardInfos.Count == 10)
		{
			DelayInvoke(0.2f, () =>
			{
				PlayAnim("Gacha_Ten", 1);
			});
		}
		else
		{
			DelayInvoke(0.3f, () =>
			{
				UICtrlGachaList.PlayAnim();
			});
		}
		ShowPiece(gachaCardInfos);
		if (CheckIsExistSSR(gachaCardInfos))
		{
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().PlayVoice("Sound_UI/UI_Card_02_G_Get");
			}
		}
		else if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().PlayVoice("Sound_UI/UI_Card_02_Get");
		}
	}

	public void ShowPiece(List<GachaCardInfo> gachaCardInfos)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < gachaCardInfos.Count; i++)
		{
			if (gachaCardInfos.get_Item(i).coinNum > 0)
			{
				num2 += gachaCardInfos.get_Item(i).coinNum;
			}
			if (gachaCardInfos.get_Item(i).protoData != null && gachaCardInfos.get_Item(i).protoData.subItem != null)
			{
				ProtoData_Item subItem = gachaCardInfos.get_Item(i).protoData.subItem;
				if (subItem.cItemId != 0)
				{
					_ = subItem.cItemId;
				}
				num += subItem.itemNum;
			}
		}
		if (num2 > 0)
		{
			DelayInvoke(1.5f, () =>
			{
				UICtrlGachaList.PlayPieceAnim();
			});
		}
	}

	private void RefreshBottomBtn(int poolId)
	{
		if (_ctrlGacha.CheckGachaPoolIsJudgeCount(poolId))
		{
			GLMisc.SetActive(uiObj_btnAgain, in_enable: true);
			GLMisc.SetActive(uiObj_btnSure, in_enable: true);
			GLMisc.SetActive(uiObj_btnSureMiddle, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_btnAgain, in_enable: false);
			GLMisc.SetActive(uiObj_btnSure, in_enable: false);
			GLMisc.SetActive(uiObj_btnSureMiddle, in_enable: true);
		}
	}

	public void CallBack_GachaTenAnimEnd()
	{
		UICtrlGachaList.PlayAnim();
	}

	public void CB_EndGacha()
	{
		CB_BottomBack();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_UpdateData>()?.Invoke();
	}

	public void CB_GachaAgain()
	{
		MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Gacha>().GachaCard(_gachaCount, CB_BottomBack);
	}

	private void RefreshShareBtnVisible()
	{
		int num = DateTime.Now.Year * 1000 + DateTime.Now.DayOfYear;
		bool in_enable = PlayerPrefs.GetInt(SHARE_DAY_KEY, 0) != num;
		GLMisc.SetActive(uiObj_btnShare, in_enable);
	}

	public void CB_share()
	{
		string text = GLMisc.CaptureScreen(SHARE_SORT);
		int value = DateTime.Now.Year * 1000 + DateTime.Now.DayOfYear;
		PlayerPrefs.SetInt(SHARE_DAY_KEY, value);
		PlayerPrefs.Save();
		GLMisc.SetActive(uiObj_btnShare, in_enable: false);
		if (!string.IsNullOrEmpty(text))
		{
			MonoSingleton<ChannelSDKBridge>.Get()?.screenToShare(SHARE_SORT, text, isAutoScreenListener: false);
			string url = Proto_shareReward.GetUrl(SHARE_SORT);
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_shareReward proto, string errorOrText) =>
			{
			});
		}
	}

	private bool CheckIsExistSSR(List<GachaCardInfo> gachaCardInfos)
	{
		if (gachaCardInfos != null)
		{
			for (int i = 0; i < gachaCardInfos.Count; i++)
			{
				if (gachaCardInfos.get_Item(i).rarity == CardRarity.SSR)
				{
					return true;
				}
			}
		}
		return false;
	}
}

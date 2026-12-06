using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_PassportAdvance : UIBase
{
	private static readonly string PASSPORT_TEXTURE_PATH = "Passport";

	public UIGrid grid_middle;

	[Header("普通进阶")]
	public GameObject uiObj_normalAdvance;

	public UITexture texture_normalBanner;

	public UITexture texture_normalBg;

	public UI2DSprite sprite_normalIcon;

	public UILabel label_normalDesc;

	public UILabel label_normalTitle;

	public UIGrid grid_normal;

	public GameObject uiObj_buyBtn;

	public UILabel label_normalPrice;

	[Header("高级进阶")]
	public GameObject uiObj_highAdvance;

	public UITexture texture_highBanner;

	public UITexture texture_highBg;

	public UI2DSprite sprite_highIcon;

	public UILabel label_highDesc;

	public UILabel label_highTitle;

	public UIGrid grid_high;

	public Transform trans_highRewardItem;

	public UILabel label_highPrice;

	private Ctrl_Passport ctrl_Passport;

	private float _normalPrice;

	public override void Init()
	{
		base.Init();
		ctrl_Passport = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Passport>();
	}

	public override void Term()
	{
		base.Term();
	}

	public override void RequestData()
	{
		base.RequestData();
		RefreshNormal();
		RefreshHigh();
		grid_middle.Reposition();
	}

	public void RefreshNormal()
	{
		GameData_PassportAdvance passportAdvance = DataMisc.GetPassportAdvance(ctrl_Passport.GetPassportSeason(), 1);
		if (passportAdvance == null)
		{
			GLMisc.SetActive(uiObj_normalAdvance, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_normalAdvance, in_enable: true);
		GLMisc.SetUITexture(texture_normalBanner, GLMisc.LoadUITexture(passportAdvance.PicBanner, PASSPORT_TEXTURE_PATH));
		GLMisc.SetUITexture(texture_normalBg, GLMisc.LoadUITexture(passportAdvance.PicBackground, PASSPORT_TEXTURE_PATH));
		GLMisc.SetUI2DSprite(sprite_normalIcon, MonoSingleton<UIAtlasMgr>.Get().Passport.GetSprite(passportAdvance.PicDecorate));
		GLMisc.SetText(label_normalTitle, passportAdvance.Title);
		GLMisc.SetText(label_normalDesc, passportAdvance.Desc);
		GLMisc.ReleaseChildItems(grid_normal.transform);
		foreach (KeyValuePair<int, int> totalAdvanceReward in GetTotalAdvanceRewards())
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(totalAdvanceReward.Key);
			if (data != null)
			{
				GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_normal.transform).RefreshData(data, totalAdvanceReward.Value, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
			}
		}
		grid_normal.Reposition();
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPay(passportAdvance.ShopPayId);
		ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay);
		if (productModel != null)
		{
			GLMisc.SetText(label_normalPrice, productModel.formatterPrice);
		}
		else if (cSV_shopPay != null)
		{
			GLMisc.SetText(label_normalPrice, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay.amount_cny / 100f).ToString("F2"));
		}
		else
		{
			GLMisc.SetText(label_normalPrice, "");
		}
		GLMisc.SetActive(uiObj_buyBtn, ctrl_Passport.GetAdvance() < 1);
	}

	public void RefreshHigh()
	{
		GameData_PassportAdvance passportAdvance = DataMisc.GetPassportAdvance(ctrl_Passport.GetPassportSeason(), 2);
		if (passportAdvance == null)
		{
			GLMisc.SetActive(uiObj_highAdvance, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_highAdvance, in_enable: true);
		GLMisc.SetUITexture(texture_highBanner, GLMisc.LoadUITexture(passportAdvance.PicBanner, PASSPORT_TEXTURE_PATH));
		GLMisc.SetUITexture(texture_highBg, GLMisc.LoadUITexture(passportAdvance.PicBackground, PASSPORT_TEXTURE_PATH));
		GLMisc.SetUI2DSprite(sprite_highIcon, MonoSingleton<UIAtlasMgr>.Get().Passport.GetSprite(passportAdvance.PicDecorate));
		GLMisc.SetText(label_highTitle, passportAdvance.Title);
		GLMisc.SetText(label_highDesc, passportAdvance.Desc);
		GLMisc.HideAllChild(grid_high.transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(passportAdvance.RewardShow);
		for (int i = 0; i < list.Count; i++)
		{
			GLMisc.GetChildWithClone(grid_high.transform, i.ToString(), trans_highRewardItem).GetComponent<Compenent_AdvanceRewardItem>()?.RefreshData(list.get_Item(i));
		}
		grid_high.Reposition();
		if (ctrl_Passport.GetAdvance() == 1)
		{
			GameData_PassportAdvance passportDiffAdvance = DataMisc.GetPassportDiffAdvance(ctrl_Passport.GetPassportSeason(), 2);
			if (passportDiffAdvance != null)
			{
				CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPay(passportDiffAdvance.ShopPayId);
				ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay);
				if (productModel != null)
				{
					GLMisc.SetText(label_highPrice, productModel.formatterPrice);
				}
				else if (cSV_shopPay != null)
				{
					GLMisc.SetText(label_highPrice, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay.amount_cny / 100f).ToString("F2"));
				}
				else
				{
					GLMisc.SetText(label_highPrice, "");
				}
			}
		}
		else
		{
			CSV_shopPay cSV_shopPay2 = ClientCsvCacheSystem.Get_shopPay(passportAdvance.ShopPayId);
			ProductModel productModel2 = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay2);
			if (productModel2 != null)
			{
				GLMisc.SetText(label_highPrice, productModel2.formatterPrice);
			}
			else if (cSV_shopPay2 != null)
			{
				GLMisc.SetText(label_highPrice, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay2.amount_cny / 100f).ToString("F2"));
			}
			else
			{
				GLMisc.SetText(label_highPrice, "");
			}
		}
	}

	private Dictionary<int, int> GetTotalAdvanceRewards()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int maxLevel = ctrl_Passport.GetMaxLevel();
		List<GameData_PassportReward> passportRewardData = ctrl_Passport.GetPassportRewardData();
		for (int i = 0; i < passportRewardData.Count; i++)
		{
			if (passportRewardData.get_Item(i).Level <= maxLevel)
			{
				AddShowRewards(dictionary, GLMisc.ParseMultiVec2FromStr_noCache(passportRewardData.get_Item(i).RewardsPay));
			}
		}
		return dictionary;
	}

	private void AddShowRewards(Dictionary<int, int> dictRewards, List<VecInt2> rewards)
	{
		for (int i = 0; i < rewards.Count; i++)
		{
			if (!dictRewards.ContainsKey(rewards.get_Item(i).x))
			{
				dictRewards.Add(rewards.get_Item(i).x, 0);
			}
			dictRewards.get_Item(rewards.get_Item(i).x) += rewards.get_Item(i).y;
		}
	}

	public void CB_ClickNormalAdvance()
	{
		ctrl_Passport.RP_BuyAdvance(1);
		closeMe();
	}

	public void CB_ClickHighAdvance()
	{
		ctrl_Passport.RP_BuyAdvance(2);
		closeMe();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public sealed class XiYouRogueBuyOrRemoveCardUITask(string p1) : UITask(typeof(XiYouRogueBuyOrRemoveCardUITask).Name)
{
	public Action<int[]> ActionOnConfirmChoose;

	private List<int> m_cardIds = new List<int>(0);

	private XiyouGameInfo m_gameInfo;

	private int m_shopItemId;

	private int m_maxSelectCount;

	private bool m_showOwnedCount;

	private bool m_removeCardModel;

	private int m_price;

	private int m_maxUseTimes;

	private ConfigDataXiyouShopItemInfo m_shopItemConf;

	private XiYouRogueBRCardMainController m_mainCtrl;

	private XiYouRogueBuyCardUIController m_buyCardCtrl;

	private XiYouRogueRemoveCardUIController m_removeCardCtrl;

	private XiYouRogueRemoveCardMessageBox m_removeConfirmMsgBox;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "XiYouRogueBuyOrRemoveCardLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRemoveCardPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "XiYouRogueRemoveConfirmMessageBox",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRemoveCardPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueBuyOrRemoveCardLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueBRCardMainController"),
			m_ctrlName = "XiYouRogueBRCardMainController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueBuyOrRemoveCardLayer",
			m_attachPath = "./Root/Detail1",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueBuyCardUIController"),
			m_ctrlName = "XiYouRogueBuyCardUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueBuyOrRemoveCardLayer",
			m_attachPath = "./Root/Detail",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueRemoveCardUIController"),
			m_ctrlName = "XiYouRogueRemoveCardUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueRemoveConfirmMessageBox",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueRemoveCardMessageBox"),
			m_ctrlName = "XiYouRogueRemoveCardMessageBox"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("xiyoubuyorremove", "西游定制移除卡牌", new string[] { })]
	public static XiYouRogueBuyOrRemoveCardUITask StartUITask(UIIntent p1, int p2, int p3 = 0)
	{
		ConfigDataXiyouShopItemInfo configDataXiyouShopItemInfo = ConfigDataLoader.Instance.GetConfigDataXiyouShopItemInfo(p2);
		RepeatedField<int> p4 = configDataXiyouShopItemInfo.P3;
		int p5 = configDataXiyouShopItemInfo.P2;
		int p6 = configDataXiyouShopItemInfo.P1;
		bool p7 = configDataXiyouShopItemInfo.Type == XiyouShopItemType.XiyouShopItemType_RemoveCard;
		return StartUITask(p1, p4, p7, p5, p5: true, p3, p6);
	}

	public static XiYouRogueBuyOrRemoveCardUITask StartUITask_RemoveModel(UIIntent p1, int p2 = 1, bool p3 = false, int p4 = 0, int p5 = 1)
	{
		return StartUITask(p1, null, p3: true, p2, p3, p4, p5);
	}

	public static XiYouRogueBuyOrRemoveCardUITask StartUITask_BuyModel(UIIntent p1, List<int> p2, int p3 = 1, bool p4 = false, int p5 = 0, int p6 = 1)
	{
		return StartUITask(p1, p2, p3: false, p3, p4, p5, p6);
	}

	private static XiYouRogueBuyOrRemoveCardUITask StartUITask(UIIntent p1, List<int> p2 = null, bool p3 = false, int p4 = 1, bool p5 = false, int p6 = 0, int p7 = 1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(XiYouRogueBuyOrRemoveCardUITask).Name);
		uIIntentReturnable.SetParam("removeCardMold", p3);
		uIIntentReturnable.SetParam("maxSelectCount", p4);
		uIIntentReturnable.SetParam("cardIds4Choose", p2);
		uIIntentReturnable.SetParam("showOwnedCount", p5);
		uIIntentReturnable.SetParam("price", p6);
		uIIntentReturnable.SetParam("maxUseTimes", p7);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is XiYouRogueBuyOrRemoveCardUITask result))
		{
			Debug.LogError("start XiYouRogueBuyOrRemoveCardUITask error! ");
			return null;
		}
		return result;
	}

	protected void ExtractParam(UIIntent p1)
	{
		m_cardIds.Clear();
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_cardIds = uIIntentCustom.GetClassParam<List<int>>("cardIds4Choose");
			m_removeCardModel = uIIntentCustom.GetStructParam<bool>("removeCardMold");
			m_maxSelectCount = uIIntentCustom.GetStructParam<int>("maxSelectCount");
			m_showOwnedCount = uIIntentCustom.GetStructParam<bool>("showOwnedCount");
			m_price = uIIntentCustom.GetStructParam<int>("price");
			m_maxUseTimes = uIIntentCustom.GetStructParam<int>("maxUseTimes");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_gameInfo = GameStaticVar.gamePlayer._0024nbe();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as XiYouRogueBRCardMainController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
		}
		m_buyCardCtrl = m_uiCtrlArray[1] as XiYouRogueBuyCardUIController;
		if (m_buyCardCtrl != null)
		{
			m_buyCardCtrl.ActionOnChooseCardConfirm = OnChooseCardConfirm;
			m_buyCardCtrl.ActionOnCardDetailBtnClick = OnCardDetailBtnClick;
		}
		m_removeCardCtrl = m_uiCtrlArray[2] as XiYouRogueRemoveCardUIController;
		if (m_removeCardCtrl != null)
		{
			m_removeCardCtrl.ActionOnChooseCardConfirm = OnChooseCardConfirm;
			m_removeCardCtrl.ActionOnCardDetailBtnClick = OnCardDetailBtnClick;
		}
		m_removeConfirmMsgBox = m_uiCtrlArray[3] as XiYouRogueRemoveCardMessageBox;
		_ = m_removeConfirmMsgBox != null;
	}

	protected override void UpdateView()
	{
		bool num = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (m_removeCardModel)
		{
			m_removeCardCtrl.ShowRemoveCardUI(m_gameInfo.CardGroupInfo, m_price, m_maxSelectCount, m_showOwnedCount, m_maxUseTimes);
		}
		else
		{
			m_buyCardCtrl.ShowBuyCardUI(m_cardIds, m_gameInfo.CardGroupInfo, m_price, m_maxSelectCount, m_showOwnedCount, m_maxUseTimes);
		}
		if (num)
		{
			m_mainCtrl.ShowMainUI(m_removeCardModel);
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseBtnClick()
	{
		m_mainCtrl.CloseUI(m_removeCardModel, () =>
		{
			Action<int[]> actionOnConfirmChoose = ActionOnConfirmChoose;
			ActionOnConfirmChoose = null;
			actionOnConfirmChoose?.Invoke(new int[0]);
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnChooseCardConfirm(int[] p1)
	{
		if (p1.Length == 0)
		{
			if (m_price > 0)
			{
				TipWindowUITask.ShowTipWindow(m_removeCardModel ? StringTableId.StringTableId_XiYouNoCardSelectToRemove : StringTableId.StringTableId_XiYouNoCardSelectToBuy);
			}
			else if (m_price == 0)
			{
				TipWindowUITask.ShowTipWindow(m_removeCardModel ? StringTableId.StringTableId_XiYouNoCardSelectToRemove : StringTableId.StringTableId_XiYouNoCardSelectToCopy);
			}
		}
		else if (m_price > 0)
		{
			ShowConfirmMessageBox(p1, (bool flag) =>
			{
				if (flag)
				{
					if (ActionOnConfirmChoose != null)
					{
						ActionOnConfirmChoose(p1);
					}
					Stop();
					ReturnPrevUITask();
				}
			});
		}
		else
		{
			if (ActionOnConfirmChoose != null)
			{
				ActionOnConfirmChoose(p1);
			}
			Stop();
			ReturnPrevUITask();
		}
	}

	private void ShowConfirmMessageBox(int[] p1, Action<bool> p2)
	{
		ConfigDataXiyouConstInfo value = ConfigDataLoader.Instance.GetAllConfigDataXiyouConstInfo().LastOrDefault().Value;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(value.GoldItemId);
		string arg = string.Format("{0}{1}", m_price, (configDataItemInfo != null) ? configDataItemInfo.ItemName : "");
		string arg2 = string.Join("*1，", p1.Select((int p4) => ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p4).Name).ToArray()) + "*1";
		string p3 = (m_removeCardModel ? string.Format(StringTableId.StringTableId_XiyouRemoveCardConfirmTip.GetString(), arg, arg2) : string.Format(StringTableId.StringTableId_XiyouBuyCardConfirmTip.GetString(), arg, arg2));
		SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
		m_removeConfirmMsgBox.ShowUI(p3, m_removeCardModel, (bool obj) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1] as UISceneLayer);
			if (p2 != null)
			{
				p2(obj);
			}
		});
	}

	private void OnCardDetailBtnClick(int p1)
	{
		if (p1 > 0)
		{
			List<int> p2 = (m_gameInfo.CardGroupInfo.CharacterCards.ContainsKey(p1) ? m_gameInfo.CardGroupInfo.CharacterCards.get_Item(p1).ActiveSkillIds : null);
			List<int> p3 = (m_gameInfo.CardGroupInfo.CharacterCards.ContainsKey(p1) ? m_gameInfo.CardGroupInfo.CharacterCards.get_Item(p1).PassiveSkillIds : null);
			SouShenCardDetailUITask.StartUITask(null, p1, p2, p3);
		}
	}
}

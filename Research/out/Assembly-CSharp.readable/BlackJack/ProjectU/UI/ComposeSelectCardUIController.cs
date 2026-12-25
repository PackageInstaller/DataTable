using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeSelectCardUIController : UIControllerBase
{
	public int m_preRecipeDropType = -1;

	public int m_selectRecipeTimes = 1;

	public SelectCardClientCostType m_selectRecipeType;

	private ConfigDataCardPoolInfo m_cardPoolInfo;

	[AutoBind("./PlayerCurrencyPanel/Waken/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_wakenNum;

	[AutoBind("./PlayerCurrencyPanel/Waken/MaxNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_wakenMaxNum;

	[AutoBind("./PlayerCurrencyPanel/Waken/TipsBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_tipsBtn;

	[AutoBind("./CenterGroup/CenterButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectCardCenterButton;

	[AutoBind("./CenterGroup/CenterButton/EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCardCenterEffectStateCtrl;

	[AutoBind("./CenterGroup/CenterButton/LevelStateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCardTypeStateCtrl;

	[AutoBind("./CenterGroup/TimeWordGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectCardCenterGroup;

	[AutoBind("./CenterGroup/CountGroup/DenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectCardCountDenominatorText;

	[AutoBind("./UnderGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_selectCardSlider;

	[AutoBind("./UnderGroup/ShangJiPoint", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCardHighRewardStateCtrl;

	[AutoBind("./UnderGroup/ShangJiPoint", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectCardHighRewardButton;

	[AutoBind("./EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCardEffect;

	[AutoBind("./SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectSkipButton;

	[AutoBind("./CenterGroup/CountGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_selecTipBtn;

	[AutoBind("./PoolGroup/LiHuoButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_liHuoButton;

	[AutoBind("./PoolGroup/KunTuButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_kunTuButton;

	[AutoBind("./HuaXiangToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_huaXiangToggleGroup;

	[AutoBind("./HuaXiangToggleGroup/SimgleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_simgleButton;

	[AutoBind("./HuaXiangToggleGroup/TenButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_tenButton;

	[AutoBind("./PoolGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_poolGroup;

	[AutoBind("./CenterGroup/PayGroup/ItemImg", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_payItemImg;

	[AutoBind("./CenterGroup/PayGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_payValueText;

	[AutoBind("./CenterGroup/PayGroup/DenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_payDenominatorText;

	[AutoBind("./UnderInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_underInfoGroup;

	[AutoBind("./UnderInfoGroup/DescGroup/Up_1_Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_paySoulIcon1;

	[AutoBind("./UnderInfoGroup/DescGroup/Up_1_SoulNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_paySoulIcon1Name;

	[AutoBind("./UnderInfoGroup/DescGroup/Up_2_Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_paySoulIcon2;

	[AutoBind("./UnderInfoGroup/DescGroup/Up_2_SoulNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_paySoulIcon2Name;

	[AutoBind("./UnderInfoGroup/TimeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./UnderInfoGroup/TimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnSelectSkip;

	public event Action<bool> EventOnOnSelectTipCb;

	public event Action<int> EventOnSelectRecipe;

	public event Action<SelectRecipeType> EventOnSelectCardReward;

	public void ShowSelectReceiptViewWithCheckout()
	{
		int wakanCount = m_playerContext.GamePlayer.GetWakanCount();
		m_selectRecipeTimes = ((wakanCount < 100) ? 1 : 10);
		ShowSelectRecipeView();
	}

	public void ShowSelectRecipeView()
	{
		string[] array = new string[12]
		{
			"Zi", "Chou", "Yin", "Mao", "Chen", "Si", "Wu", "Wei", "Shen", "You",
			"Xu", "Hai"
		};
		int wakanCount = m_playerContext.GamePlayer.GetWakanCount();
		int selectedTimes = m_playerContext.GamePlayer.GetSelectedTimes();
		for (int i = 0; i < array.Length; i++)
		{
			m_selectCardCenterGroup.transform.Find(array[i]).GetComponent<CommonUIStateController>().SetToUIStateExtra("Glow");
		}
		m_selectCardEffect.SetActiveSafely(p2: false);
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SelectRecipeBestSelectTimes);
		m_selectCardHighRewardStateCtrl.SetToUIStateExtra((selectedTimes >= num) ? "Glow" : "Dark");
		CommonUIStateController component = m_selectCardCenterButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			if (m_selectRecipeType == SelectCardClientCostType.Free)
			{
				component.SetToUIStateExtra((wakanCount >= 10 * m_selectRecipeTimes) ? "Normal" : "Grey");
				m_huaXiangToggleGroup.SetToUIStateExtra((m_selectRecipeTimes == 1) ? "Single" : "Ten");
			}
			else
			{
				bool p = m_selectRecipeTimes == 1;
				DateTime p2 = m_playerContext.GamePlayer._0024PUd();
				m_playerContext.GamePlayer._0024XXD(m_cardPoolInfo.ID, p, p2, out var _, out var _);
			}
		}
		m_selectCardSlider.value = (float)selectedTimes / (float)num;
		if (wakanCount == 0)
		{
			m_selectCardCenterEffectStateCtrl.SetToUIStateExtra("None");
		}
		else if (wakanCount >= 10)
		{
			m_selectCardCenterEffectStateCtrl.SetToUIStateExtra("Light");
		}
		else
		{
			m_selectCardCenterEffectStateCtrl.SetToUIStateExtra("Fire");
		}
		m_selectCardCountDenominatorText.text = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SelectRecipeCostWakan) + ConfigDataUtils._0024thb(StringTableId.StringTableId_StriangeMazeTip2);
		m_selectCardTypeStateCtrl.SetActiveSafely(p2: false);
		if (m_preRecipeDropType == 0)
		{
			m_selectCardTypeStateCtrl.SetToUIStateExtra("Low");
		}
		else if (m_preRecipeDropType == 1)
		{
			m_selectCardTypeStateCtrl.SetToUIStateExtra("Middle");
		}
		else if (m_preRecipeDropType == 2)
		{
			m_selectCardTypeStateCtrl.SetToUIStateExtra("Top");
		}
		m_selectSkipButton.SetActiveSafely(p2: false);
		UpdateCostBtn();
		UpdateCurWaken();
	}

	public void ShowCardEffetUIState(bool p1, Action p2)
	{
		if (p1)
		{
			m_selectCardEffect.StopStateChanging(p1: true);
		}
		m_selectCardEffect.SetToUIStateExtra("Show", p1, p3: true, (bool flag) =>
		{
			if (flag && p2 != null)
			{
				p2();
			}
		});
	}

	public void CleanOnUIModeChg()
	{
		m_selectRecipeType = SelectCardClientCostType.Free;
		m_selectRecipeTimes = 1;
	}

	public void CleanCache()
	{
		m_preRecipeDropType = -1;
		m_selectRecipeType = SelectCardClientCostType.Free;
		m_selectRecipeTimes = 1;
	}

	protected override void OnBindFiledsCompleted()
	{
		m_liHuoButton.onClick.AddListener(OnLiHuoBtnCb);
		m_kunTuButton.onClick.AddListener(OnKunTuBtnCb);
		m_simgleButton.onClick.AddListener(OnSimleBtnCb);
		m_tenButton.onClick.AddListener(OnTenBtnCb);
		m_selectCardHighRewardButton.onClick.AddListener(() =>
		{
			OnSelectCardRewardbtnCb(SelectRecipeType.High);
		});
		m_selectCardCenterButton.onClick.AddListener(OnSelectCardCb);
		m_selectSkipButton.onClick.AddListener(OnSelectSkipCb);
		m_tipsBtn.onClick.AddListener(() =>
		{
			OnSelectTipCb(p1: true);
		});
		m_selecTipBtn.onClick.AddListener(() =>
		{
			OnSelectTipCb(p1: true);
		});
		foreach (KeyValuePair<int, ConfigDataCardPoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCardPoolInfo())
		{
			_ = item;
		}
	}

	private void UpdateCostBtn()
	{
		CommonUIStateController component = m_liHuoButton.GetComponent<CommonUIStateController>();
		CommonUIStateController component2 = m_kunTuButton.GetComponent<CommonUIStateController>();
		component.SetToUIStateExtra((m_selectRecipeType == SelectCardClientCostType.Free) ? "Selected" : "Normal");
		component2.SetToUIStateExtra((m_selectRecipeType == SelectCardClientCostType.Free) ? "Normal" : "Selected");
		m_poolGroup.SetToUIStateExtra((m_selectRecipeType == SelectCardClientCostType.Free) ? "NormalPool" : "PayPool", p2: false, p3: false);
		if (m_selectRecipeType == SelectCardClientCostType.Money && m_cardPoolInfo != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_cardPoolInfo.Ticket);
			m_payItemImg.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			int num = m_playerContext.GamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType);
			m_payValueText.text = num.ToString();
			m_payDenominatorText.text = m_selectRecipeTimes.ToString();
			RepeatedField<ItemInfo> selectCardPreview = m_cardPoolInfo.SelectCardPreview;
			TimeSpan p = m_cardPoolInfo.EndTime - m_playerContext.GetCurrServerTime();
			m_timeText.text = UIUtility.TimeSpanToString(p);
			SetTemSelecIcon(m_paySoulIcon1, m_paySoulIcon1Name, (selectCardPreview.Count > 0) ? selectCardPreview.get_Item(0) : null);
			SetTemSelecIcon(m_paySoulIcon2, m_paySoulIcon2Name, (selectCardPreview.Count > 1) ? selectCardPreview.get_Item(1) : null);
		}
	}

	private void SetTemSelecIcon(Image p1, Text p2, ItemInfo p3)
	{
		if (p3 != null)
		{
			UIUtility.SetItemIcon(p1, p3.ItemId, p3.ItemType);
			p1.SetActiveSafely(p2: true);
			p2.text = UIUtility.GetItemName(p3.ItemId, p3.ItemType);
		}
		else
		{
			p1.SetActiveSafely(p2: false);
			p2.text = "";
		}
	}

	private void UpdateCurWaken()
	{
		m_wakenNum.text = m_playerContext.GamePlayer.GetWakanCount().ToString();
		m_wakenMaxNum.text = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MaxWakanNum).ToString();
	}

	private void OnSelectCardCb()
	{
		if (EventOnSelectRecipe != null)
		{
			EventOnSelectRecipe(1);
		}
	}

	private void OnSelectSkipCb()
	{
		if (EventOnSelectSkip != null)
		{
			EventOnSelectSkip();
		}
	}

	private void OnSelectTipCb(bool p1)
	{
		if (EventOnOnSelectTipCb != null)
		{
			EventOnOnSelectTipCb(p1);
		}
	}

	private void OnSelectCardRewardbtnCb(SelectRecipeType p1)
	{
		if (EventOnSelectCardReward != null)
		{
			EventOnSelectCardReward(p1);
		}
	}

	private void OnLiHuoBtnCb()
	{
		if (m_selectRecipeType != SelectCardClientCostType.Free)
		{
			m_selectRecipeType = SelectCardClientCostType.Free;
			ShowSelectRecipeView();
		}
	}

	private void OnKunTuBtnCb()
	{
		if (m_selectRecipeType != SelectCardClientCostType.Money)
		{
			m_selectRecipeType = SelectCardClientCostType.Money;
			ShowSelectRecipeView();
		}
	}

	private void OnSimleBtnCb()
	{
		if (m_selectRecipeTimes != 1)
		{
			m_selectRecipeTimes = 1;
			ShowSelectRecipeView();
		}
	}

	private void OnTenBtnCb()
	{
		if (m_selectRecipeTimes != 10)
		{
			m_selectRecipeTimes = 10;
			ShowSelectRecipeView();
		}
	}
}

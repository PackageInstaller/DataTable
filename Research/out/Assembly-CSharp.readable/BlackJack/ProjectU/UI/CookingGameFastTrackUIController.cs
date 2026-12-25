using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingGameFastTrackUIController : UIControllerBase
{
	public enum FastTrackState
	{
		Normal,
		Speical
	}

	private int m_maxCookableNum;

	private ConfigDataFoodInfo m_foodCfg;

	private ConfigDataFoodInfo m_speicalFoodCfg;

	private FastTrackState m_fastTrackState;

	private CookingHomeBuilding m_cookingInterface;

	private StateToggleGroup m_toggleGroup = new StateToggleGroup();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./Detail/ItemGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./Detail/PlusButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_plusButton;

	[AutoBind("./Detail/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_minusButton;

	[AutoBind("./Detail/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_maxButton;

	[AutoBind("./Detail/ComFirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_comfirmButton;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./Detail/PlusButton", AutoBindAttribute.InitState.NotInit, false)]
	private LongPressComponent m_plusLongPress;

	[AutoBind("./Detail/ValueInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_valueInputField;

	[AutoBind("./Detail/ItemGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_iconTitleText;

	[AutoBind("./Detail/ToggleBack/TradImage", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_tradImage;

	[AutoBind("./Detail/ToggleBack/SceImage", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_sceImage;

	[AutoBind("./Detail/ToggleState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_toggleState;

	private ConfigDataFoodInfo CurFoodInfo
	{
		get
		{
			if (m_fastTrackState != FastTrackState.Normal)
			{
				return m_speicalFoodCfg;
			}
			return m_foodCfg;
		}
	}

	public event Action<int, int> EventOnConfirmAutoCookFood;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_plusButton.onClick.AddListener(() =>
		{
			int val = Math.Min(int.Parse(m_valueInputField.text) + 1, m_maxCookableNum);
			val = Math.Max(val, 1);
			m_valueInputField.text = val.ToString();
		});
		m_minusButton.onClick.AddListener(() =>
		{
			int num = Math.Max(int.Parse(m_valueInputField.text) - 1, 1);
			m_valueInputField.text = num.ToString();
		});
		m_maxButton.onClick.AddListener(() =>
		{
			m_maxCookableNum = Math.Max(m_maxCookableNum, 1);
			m_valueInputField.text = m_maxCookableNum.ToString();
		});
		m_comfirmButton.onClick.AddListener(() =>
		{
			int num = int.Parse(m_valueInputField.text);
			if (!string.IsNullOrEmpty(m_valueInputField.text) && num >= 1 && EventOnConfirmAutoCookFood != null)
			{
				EventOnConfirmAutoCookFood(CurFoodInfo.ID, num);
			}
		});
		m_closeButton.onClick.AddListener(() =>
		{
			m_fastTrackState = FastTrackState.Normal;
			m_state.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				m_valueInputField.text = "1";
			});
		});
		m_plusLongPress.SetBasicParam(1f, 0.3f, () =>
		{
			int num = Math.Min(int.Parse(m_valueInputField.text) + 1, m_maxCookableNum);
			m_valueInputField.text = num.ToString();
		});
		m_valueInputField.onEndEdit.AddListener((string p1) =>
		{
			if (int.TryParse(p1, out var result))
			{
				m_valueInputField.text = Math.Min(result, m_maxCookableNum).ToString();
			}
		});
		m_tradImage.onClick.AddListener(() =>
		{
			ActionOnModeChanged(FastTrackState.Normal);
		});
		m_sceImage.onClick.AddListener(() =>
		{
			ActionOnModeChanged(FastTrackState.Speical);
		});
	}

	public void UpdateView(ConfigDataFoodInfo p1, CookingHomeBuilding p2)
	{
		m_foodCfg = p1;
		m_cookingInterface = p2;
		m_speicalFoodCfg = ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1.DeliciousFoodId);
		ShowInternal();
	}

	private void ChgUIState(FastTrackState p1)
	{
		if (p1 == FastTrackState.Speical && !m_cookingInterface.IsPreciousUnlockedDelicious(m_foodCfg.ID))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeCookSpeicalTip1);
			return;
		}
		m_fastTrackState = p1;
		ShowInternal();
	}

	private void ShowInternal()
	{
		ConfigDataFoodInfo curFoodInfo = CurFoodInfo;
		m_maxCookableNum = MiniGameUtility.CalcMaxAutoCookableDish(CurFoodInfo, m_cookingInterface);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(curFoodInfo.ID);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_valueInputField.text = "1";
		m_iconTitleText.text = ConfigDataUtils._0024Shb(curFoodInfo.DishNameStrKey);
		if (m_cookingInterface.IsPreciousUnlockedDelicious(m_foodCfg.ID))
		{
			m_toggleState.SetToUIStateExtra((m_fastTrackState == FastTrackState.Normal) ? "Tra" : "Sce");
		}
		else
		{
			m_toggleState.SetToUIStateExtra("SceLock");
		}
	}

	private void ActionOnModeChanged(FastTrackState p1)
	{
		if (p1 != m_fastTrackState)
		{
			ChgUIState(p1);
		}
	}
}

using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingResultUIController : UIControllerBase
{
	private Sprite m_normalDishIcon;

	private Sprite m_specialDishIcon;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./Detail/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_centerState;

	[AutoBind("./Detail/CenterGroup/ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_progessBar;

	[AutoBind("./Detail/CenterGroup/ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./Detail/CenterGroup/CookingNumGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_knackCountText;

	[AutoBind("./Detail/CenterGroup/CookingNumGroup/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_dishImage;

	[AutoBind("./Detail/CenterGroup/UnLockFastCookGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_centerUnlockIcon;

	[AutoBind("./Detail/CenterGroup/AddFoodGroup/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_energyImage;

	[AutoBind("./Detail/CenterGroup/AddFoodGroup/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_energyText;

	[AutoBind("./Detail/CenterGroup/SpecialGroup/SpecialItemText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_specialItemText;

	[AutoBind("./Detail/CenterGroup/SpecialGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_specialGroupImage;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickToContinueButton;

	public UIProcess CreatePararellUIProcess(string _1, string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, _1);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_centerState, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	public UIProcess CreateUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private UIProcess CreateCenterStateUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_centerState, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(CookingHomeBuilding _1, ConfigDataFoodInfo _1, int _1, int _1, bool _1, E_CookingResultPageStatus _1 = E_CookingResultPageStatus.Normal)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ID);
		m_levelText.text = $"{_1.GetFoodKnackCount(_1.ID)}/{_1.MaxKnack}";
		float fillAmount = (float)_1.GetFoodKnackCount(_1.ID) / (float)_1.MaxKnack;
		m_progessBar.fillAmount = fillAmount;
		m_knackCountText.text = _1.ToString();
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.SolidFoodId);
		m_energyImage.sprite = AssetUtility.GetSprite(configDataItemInfo2.ItemIcon);
		int num = GameStaticVar.gamePlayer._0024Qtd(configDataItemInfo2.ID, configDataItemInfo2.ItemType) - _1;
		m_energyText.text = $"{_1} + {num}";
		Sprite sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		ConfigDataItemInfo configDataItemInfo3 = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.DeliciousFoodId);
		Sprite sprite2 = AssetUtility.GetSprite(configDataItemInfo3.ItemIcon);
		m_normalDishIcon = sprite;
		m_specialDishIcon = sprite2;
		ChangeUnlockImageByStatus(_1);
		m_dishImage.sprite = sprite;
		if (_1)
		{
			m_specialItemText.text = ConfigDataUtils._0024MGb(configDataItemInfo3.ItemNameStrKey);
			m_specialGroupImage.sprite = sprite2;
		}
		else
		{
			m_specialItemText.text = ConfigDataUtils._0024MGb(_1.DishNameStrKey);
			m_specialGroupImage.sprite = sprite;
		}
	}

	public UIProcess ChangeCenterGroupState(E_CookingResultPageStatus _1)
	{
		return _1 switch
		{
			E_CookingResultPageStatus.Normal => CreateCenterStateUIProcess("Normal"), 
			E_CookingResultPageStatus.UnlockAutoCook => CreateCenterStateUIProcess("UnLockFastCook"), 
			E_CookingResultPageStatus.UnlockSpecialFood => CreateCenterStateUIProcess("UnLockSpecial"), 
			_ => null, 
		};
	}

	public void DirectPlayCenterGroupState(E_CookingResultPageStatus _1, Action<bool> _1)
	{
		switch (_1)
		{
		case E_CookingResultPageStatus.Normal:
			m_centerState.SetToUIStateExtra("Normal");
			break;
		case E_CookingResultPageStatus.UnlockAutoCook:
			m_centerState.SetToUIStateExtra("UnLockFastCook");
			break;
		case E_CookingResultPageStatus.UnlockSpecialFood:
			m_centerState.SetToUIStateExtra("UnLockSpecial");
			break;
		}
	}

	public string GetCenterStateName(E_CookingResultPageStatus _1)
	{
		string result = string.Empty;
		switch (_1)
		{
		case E_CookingResultPageStatus.Normal:
			result = "Normal";
			break;
		case E_CookingResultPageStatus.UnlockAutoCook:
			result = "UnLockFastCook";
			break;
		case E_CookingResultPageStatus.UnlockSpecialFood:
			result = "UnLockSpecial";
			break;
		}
		return result;
	}

	public void ChangeUnlockImageByStatus(E_CookingResultPageStatus _1)
	{
		switch (_1)
		{
		case E_CookingResultPageStatus.Normal:
			m_centerUnlockIcon.sprite = m_normalDishIcon;
			break;
		case E_CookingResultPageStatus.UnlockAutoCook:
			m_centerUnlockIcon.sprite = m_normalDishIcon;
			break;
		case E_CookingResultPageStatus.UnlockSpecialFood:
			m_centerUnlockIcon.sprite = m_specialDishIcon;
			break;
		}
	}
}

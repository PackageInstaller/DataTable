using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterAssistTipUIController : UIControllerBase
{
	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Tip1/BG/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headImage;

	[AutoBind("./Tip1/PropertyImage/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./Tip1/PropertyImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Tip1/Text/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Tip1", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_descTip1;

	[AutoBind("./Tip2/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImage2;

	[AutoBind("./Tip2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text2;

	[AutoBind("./Tip2", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_descTip2;

	public event Action EventOnBackButtonClick;

	public UIProcess CreateTip1State(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_descTip1.GetComponent<CommonUIStateController>(), p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateTip2State(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_descTip2.GetComponent<CommonUIStateController>(), p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowInfo(GameObject p1, int p2, ConfigDataBattleAssistActiveCondInfo p3)
	{
		m_descTip1.SetActiveSafely(p2: false);
		m_descTip2.SetActiveSafely(p2: false);
		if (p2 != 0 && p3 == null)
		{
			ShowHeroTip(p2, p1);
		}
		else if (p2 != 0 || p3.ActiveCondType == BattleAssistActiveCondType.BattleAssistActiveCondType_SpecifiedCharacter)
		{
			p2 = ((p2 != 0) ? p2 : p3.CondParam1);
			ShowHeroTip(p2, p1);
		}
		else
		{
			ShowLitTip(p3, p1);
		}
	}

	public void ShowHeroTip(int p1, GameObject p2)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		m_descText.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.CharacterDescStrKey);
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		m_nameText.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
		m_headImage.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.Head);
		UpdatePanelPos(p2, m_descTip1);
	}

	public void ShowLitTip(ConfigDataBattleAssistActiveCondInfo p1, GameObject p2)
	{
		m_text2.text = ConfigDataUtils._0024Shb(p1.ConditionDescStrKey);
		switch (p1.ActiveCondType)
		{
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Career:
		{
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo(p1.CondParam1);
			m_propertyImage2.sprite = AssetUtility.GetSprite(configDataCareerInfo.NormalIconPath);
			break;
		}
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Gender:
		{
			ConfigDataActorGenderInfo configDataActorGenderInfo = ConfigDataLoader.Instance.GetConfigDataActorGenderInfo(p1.CondParam1);
			m_propertyImage2.sprite = AssetUtility.GetSprite(configDataActorGenderInfo.IconPath);
			break;
		}
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Sign:
		{
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo(p1.CondParam1);
			m_propertyImage2.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
			break;
		}
		case BattleAssistActiveCondType.BattleAssistActiveCondType_EyeCharacter:
			m_propertyImage2.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Property_ABS/EyeCharacter.png@EyeCharacter");
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_CombineOr:
			m_propertyImage2.sprite = AssetUtility.GetSprite(p1.Icon);
			break;
		}
		UpdatePanelPos(p2, m_descTip2);
	}

	private void UpdatePanelPos(GameObject p1, RectTransform p2)
	{
		Vector3 position = p1.transform.position;
		p2.transform.position = position;
		RectTransform rectTransform = p2.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
		float num = p1.GetComponent<RectTransform>().rect.height * 0.5f;
		float x = 0f;
		float num2 = 0f;
		RectTransform rectTransform2 = p2.transform.parent.transform as RectTransform;
		int num3 = 960;
		if (rectTransform2 != null)
		{
			num3 = (int)rectTransform2.rect.width / 2;
		}
		if (rectTransform.anchoredPosition.x < 0f && rectTransform.anchoredPosition.x - p2.rect.width * 0.5f < (float)(-num3))
		{
			x = (float)(-num3) - (rectTransform.anchoredPosition.x - p2.rect.width * 0.5f);
		}
		else if (rectTransform.anchoredPosition.x > 0f && rectTransform.anchoredPosition.x + p2.rect.width * 0.5f > (float)num3)
		{
			x = (float)num3 - (rectTransform.anchoredPosition.x + p2.rect.width * 0.5f);
		}
		num2 = ((!(position.y > 0f)) ? (p2.rect.height * 0.4f + num) : (0f - num - p2.rect.height * 0.4f));
		rectTransform.anchoredPosition += new Vector2(x, num2);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blackBGButton.onClick.AddListener(OnBackCb);
	}

	private void OnBackCb()
	{
		if (EventOnBackButtonClick != null)
		{
			EventOnBackButtonClick();
		}
	}
}

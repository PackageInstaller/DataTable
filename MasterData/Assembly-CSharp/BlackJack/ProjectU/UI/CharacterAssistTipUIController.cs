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

	public UIProcess CreateTip1State(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_descTip1.GetComponent<CommonUIStateController>(), _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateTip2State(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_descTip2.GetComponent<CommonUIStateController>(), _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowInfo(GameObject _1, int _1, ConfigDataBattleAssistActiveCondInfo _1)
	{
		m_descTip1.SetActiveSafely(_1: false);
		m_descTip2.SetActiveSafely(_1: false);
		if (_1 != 0 && _1 == null)
		{
			ShowHeroTip(_1, _1);
		}
		else if (_1 != 0 || _1.ActiveCondType == BattleAssistActiveCondType.BattleAssistActiveCondType_SpecifiedCharacter)
		{
			_1 = ((_1 != 0) ? _1 : _1.CondParam1);
			ShowHeroTip(_1, _1);
		}
		else
		{
			ShowLitTip(_1, _1);
		}
	}

	public void ShowHeroTip(int _1, GameObject _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		m_descText.text = ConfigDataUtils._0024MGb(configDataCharacterInfo.CharacterDescStrKey);
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
		m_nameText.text = ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey);
		m_headImage.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.Head);
		UpdatePanelPos(_1, m_descTip1);
	}

	public void ShowLitTip(ConfigDataBattleAssistActiveCondInfo _1, GameObject _1)
	{
		m_text2.text = ConfigDataUtils._0024MGb(_1.ConditionDescStrKey);
		switch (_1.ActiveCondType)
		{
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Career:
		{
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo(_1.CondParam1);
			m_propertyImage2.sprite = AssetUtility.GetSprite(configDataCareerInfo.NormalIconPath);
			break;
		}
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Gender:
		{
			ConfigDataActorGenderInfo configDataActorGenderInfo = ConfigDataLoader.Instance.GetConfigDataActorGenderInfo(_1.CondParam1);
			m_propertyImage2.sprite = AssetUtility.GetSprite(configDataActorGenderInfo.IconPath);
			break;
		}
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Sign:
		{
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo(_1.CondParam1);
			m_propertyImage2.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
			break;
		}
		case BattleAssistActiveCondType.BattleAssistActiveCondType_EyeCharacter:
			m_propertyImage2.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Property_ABS/EyeCharacter.png@EyeCharacter");
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_CombineOr:
			m_propertyImage2.sprite = AssetUtility.GetSprite(_1.Icon);
			break;
		}
		UpdatePanelPos(_1, m_descTip2);
	}

	private void UpdatePanelPos(GameObject _1, RectTransform _1)
	{
		Vector3 position = _1.transform.position;
		_1.transform.position = position;
		RectTransform rectTransform = _1.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
		float num = _1.GetComponent<RectTransform>().rect.height * 0.5f;
		float x = 0f;
		float num2 = 0f;
		RectTransform rectTransform2 = _1.transform.parent.transform as RectTransform;
		int num3 = 960;
		if (rectTransform2 != null)
		{
			num3 = (int)rectTransform2.rect.width / 2;
		}
		if (rectTransform.anchoredPosition.x < 0f && rectTransform.anchoredPosition.x - _1.rect.width * 0.5f < (float)(-num3))
		{
			x = (float)(-num3) - (rectTransform.anchoredPosition.x - _1.rect.width * 0.5f);
		}
		else if (rectTransform.anchoredPosition.x > 0f && rectTransform.anchoredPosition.x + _1.rect.width * 0.5f > (float)num3)
		{
			x = (float)num3 - (rectTransform.anchoredPosition.x + _1.rect.width * 0.5f);
		}
		num2 = ((!(position.y > 0f)) ? (_1.rect.height * 0.4f + num) : (0f - num - _1.rect.height * 0.4f));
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

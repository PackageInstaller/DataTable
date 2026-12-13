using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRelicDetailBuffItemUIController : UIControllerBase
{
	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./EffectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_descRoot;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	public void Init()
	{
		if (m_descText is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_descText).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public void UpdateBufItem(int _1)
	{
		ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		ConfigDataRelicBattleBufIconInfo configDataRelicBattleBufIconInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleBufIconInfo(_1);
		m_image.sprite = AssetUtility.GetSprite((configDataRelicBattleBufIconInfo != null) ? configDataRelicBattleBufIconInfo.Path : string.Empty);
		m_nameText.SetTextSafely((configDataRelicBattleBufIconInfo != null) ? configDataRelicBattleBufIconInfo.Name : string.Empty);
		SetDescText((configDataRelicBattleBufIconInfo != null) ? configDataRelicBattleBufIconInfo.Desc : string.Empty);
	}

	public void UpdateBattleAssistItem(int _1)
	{
		ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		ConfigDataRelicBattleBufIconInfo configDataRelicBattleBufIconInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleBufIconInfo(_1);
		m_image.sprite = AssetUtility.GetSprite((configDataRelicBattleBufIconInfo != null) ? configDataRelicBattleBufIconInfo.Path : string.Empty);
		m_nameText.SetTextSafely((configDataRelicBattleBufIconInfo != null) ? configDataRelicBattleBufIconInfo.Name : string.Empty);
		SetDescText((configDataRelicBattleBufIconInfo != null) ? configDataRelicBattleBufIconInfo.Desc : string.Empty);
		m_descRoot.transform.localPosition = Vector2.zero;
	}

	public void ResetScorllViewPos()
	{
		RectTransform component = m_descRoot.GetComponent<RectTransform>();
		RectTransform component2 = m_scrollView.GetComponent<RectTransform>();
		if (component != null)
		{
			m_descRoot.transform.localPosition = Vector2.zero;
			m_scrollView.enabled = component.rect.height > component2.rect.height;
		}
		else
		{
			m_scrollView.enabled = true;
		}
	}

	private void SetDescText(string _1)
	{
		if (m_descText is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_descText).SetContentText(_1);
		}
		else
		{
			m_descText.text = UnderscoreLinkText.ReplaceLink(_1);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		UIUtility.OnContentLinkTextClick(_1, _1, m_descText.gameObject);
	}
}

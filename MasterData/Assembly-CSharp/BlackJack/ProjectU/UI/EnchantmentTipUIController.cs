using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class EnchantmentTipUIController : UIControllerBase
{
	private CharacterEquipInfo m_equipInfo;

	private StaticActor m_actor;

	private CommonItemIconUIController m_itemCtrl;

	private EnchantmentTipSuitUIController m_tipCtrl;

	public static Vector3 m_detailOriginPos = Vector3.zero;

	public static Vector2 m_detailOriginPivot = Vector3.zero;

	public static float m_detailOriginWidth;

	private Camera m_canvasCamera;

	private RectTransform m_parentTransform;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_bGBlackImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/Left/Detail/TextGroup/TextScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	[AutoBind("./Detail/Left/Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/Left/Detail/UnloadButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_unloadButton;

	[AutoBind("./Detail/Left/Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Detail/Left/Detail/EquipGroup/AllText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_allText;

	[AutoBind("./Detail/Left/Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./Detail/Left", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailLeft;

	[AutoBind("./Detail/Left/Detail/EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_equipGroup;

	[AutoBind("./Detail/Left/Detail/EquipGroup/LimitGroup/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_iconGroup;

	[AutoBind("./Detail/Left/Detail/EquipGroup/RecommendButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_recommendButton;

	[AutoBind("./Detail/Left/Detail/SuitInfo/SetText", AutoBindAttribute.InitState.NotInit, false)]
	public TextExpand m_setText;

	[AutoBind("./Detail/Left/Detail/SuitInfo/Btn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./Detail/Left/Detail/SuitInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitGroup;

	[AutoBind("./Detail/Right", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_right;

	[AutoBind("./LinkGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_linkGroup;

	public event Action EventOnClose;

	public event Action EventOnConfrim;

	public event Action EventOnUnLoad;

	public event Action EventOnRecommend;

	public UIProcess CreateShowPanelState(bool _1, CharacterEquipInfo _1, bool _1)
	{
		string text = (_1 ? "ShowLeft" : "ShowRight");
		if (_1 && ((ConfigDataLoader.Instance.JewelrySuitInfoGet(_1.ScrollId) != null) & _1) && GameStaticVar.gamePlayer._0024lcD<BagItem>(_1.ScrollInstanceId) != null)
		{
			text = "ShowAll";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, text, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess CreateClosePanelState()
	{
		string text = "CloseLeft";
		if (m_detailLeft.activeSelf && m_right.activeSelf)
		{
			text = "CloseAll";
		}
		else if (!m_detailLeft.activeSelf && m_right.activeSelf)
		{
			text = "CloseRight";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, text, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void ShowView(CharacterEquipInfo _1, EnchantmentTipMode _1, StaticActor _1)
	{
		m_equipInfo = _1;
		m_actor = _1;
		UpdateBtn(_1, _1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ScrollId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.ScrollId);
		if (configDataItemInfo != null && configDataEnchantmentScrollInfo != null)
		{
			m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, "", _1: false);
			m_text.text = ConfigDataUtils._0024kGb(configDataEnchantmentScrollInfo.DescStrKey);
			m_nameText.text = ConfigDataUtils._0024kGb(configDataEnchantmentScrollInfo.NameStrKey);
			UpdateEquipJob(configDataEnchantmentScrollInfo);
			m_suitGroup.SetActiveSafely(_1: false);
			ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(m_equipInfo.ScrollId);
			if (configDataJewelrySuitInfo != null && _1 != null)
			{
				string format = "『<link type=item>{0}</link>』";
				m_setText.text = string.Format(format, ConfigDataUtils._0024kGb(configDataJewelrySuitInfo.NameStrKey));
				m_suitGroup.SetActiveSafely(_1: true);
			}
			if (_1 != null)
			{
				BagItem bagItem = GameStaticVar.gamePlayer._0024lcD<BagItem>(m_equipInfo.ScrollInstanceId);
				ShowSuitView(bagItem, m_actor);
			}
		}
	}

	public void ShowSuitView(BagItem _1, StaticActor _1)
	{
		if (_1 != null)
		{
			ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(_1.m_itemId);
			if (configDataJewelrySuitInfo != null)
			{
				m_tipCtrl.ShowView(configDataJewelrySuitInfo, _1.m_itemId, _1);
			}
		}
		else
		{
			m_tipCtrl.SetActiveSafely(_1: false);
		}
	}

	public void ShowSuitPreviewView(int _1, List<int> _1)
	{
		m_tipCtrl.ShowPreviewView(_1, _1);
	}

	public void UpdatePos(GameObject _1)
	{
		ResetDetailTransform();
		if (!(_1 == null))
		{
			Vector3 position = _1.transform.position;
			RectTransform rectTransform = m_detail.transform as RectTransform;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(screenPoint: m_canvasCamera.WorldToScreenPoint(_1.transform.position), rect: m_parentTransform, cam: m_canvasCamera, localPoint: out var localPoint))
			{
				rectTransform.anchoredPosition = new Vector2(localPoint.x, rectTransform.anchoredPosition.y);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_detail.transform as RectTransform);
			float num = 0f;
			float num2 = 0f;
			float num3 = _1.GetComponent<RectTransform>().rect.width * 0.5f;
			num = rectTransform.rect.width / 2f + num3;
			if (position.x > 0f)
			{
				num = 0f - num;
			}
			_ = _1.GetComponent<RectTransform>().anchoredPosition;
			float x = Mathf.Min(Mathf.Max(0f, rectTransform.anchoredPosition.x + num), m_parentTransform.rect.width - rectTransform.rect.width);
			float y = rectTransform.anchoredPosition.y + num2;
			rectTransform.anchoredPosition = new Vector2(x, y);
		}
	}

	public void UpdateLocationByType(GameObject _1, int _1)
	{
		ResetDetailTransform();
		if (!(_1 == null))
		{
			float num = (m_detailLeft.activeSelf ? (m_detailLeft.transform as RectTransform).rect.width : 0f) + (m_right.activeSelf ? (m_right.transform as RectTransform).rect.width : 0f);
			RectTransform rectTransform = m_detail.transform as RectTransform;
			rectTransform.SetWidth(num);
			if (_1 == 1)
			{
				UIUtility.RefreshTipPos(rectTransform, _1.transform as RectTransform, 0f, false, true, true);
			}
		}
	}

	private void UpdateEquipJob(ConfigDataEnchantmentScrollInfo _1)
	{
		if (_1.Careers.Count > m_iconGroup.childCount)
		{
			m_equipGroup.SetToUIStateExtra("All");
			return;
		}
		m_equipGroup.SetToUIStateExtra("Limit");
		for (int i = 0; i < m_iconGroup.childCount; i++)
		{
			Transform child = m_iconGroup.GetChild(i);
			if (i >= _1.Careers.Count)
			{
				child.SetActiveSafely(_1: false);
				continue;
			}
			child.SetActiveSafely(_1: true);
			Transform child2 = child.GetChild(0);
			if (!(child2 != null))
			{
				continue;
			}
			Image component = child2.GetComponent<Image>();
			if (component != null)
			{
				ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(_1.Careers.get_Item(i));
				if (careerShowInfo != null && !string.IsNullOrEmpty(careerShowInfo.CareerImg))
				{
					component.SetSpriteSafely(AssetUtility.GetSprite(careerShowInfo.CareerImg));
				}
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
		m_bGBlackImage.onClick.AddListener(Close);
		m_confirmButton.onClick.AddListener(OnConfirmCb);
		m_unloadButton.onClick.AddListener(OnLoadCb);
		m_recommendButton.onClick.AddListener(OnRecommendCb);
		m_detailOriginPos = m_detail.transform.localPosition;
		RectTransform obj = m_detail.transform as RectTransform;
		m_detailOriginPivot = obj.pivot;
		m_detailOriginWidth = obj.rect.width;
		m_canvasCamera = gameObject.GetComponentInParent<Camera>();
		m_parentTransform = transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		m_tipCtrl = GameObjectUtility.AddControllerToGameObject<EnchantmentTipSuitUIController>(m_right);
		m_right.SetActiveSafely(_1: false);
		m_linkGroup.SetActiveSafely(_1: false);
		m_btn.onClick.AddListener(OnShowSuitCb);
	}

	private void ResetDetailTransform()
	{
		RectTransform obj = m_detail.transform as RectTransform;
		m_detail.transform.localPosition = m_detailOriginPos;
		obj.pivot = m_detailOriginPivot;
		obj.SetWidth(m_detailOriginWidth);
	}

	private void UpdateBtn(CharacterEquipInfo _1, EnchantmentTipMode _1)
	{
		switch (_1)
		{
		case EnchantmentTipMode.TipMode:
			m_confirmButton.SetActiveSafely(_1: false);
			m_unloadButton.SetActiveSafely(_1: false);
			m_recommendButton.SetActiveSafely(_1: true);
			break;
		case EnchantmentTipMode.InBattleTipMode:
			m_confirmButton.SetActiveSafely(_1: false);
			m_unloadButton.SetActiveSafely(_1: false);
			m_recommendButton.SetActiveSafely(_1: false);
			break;
		default:
		{
			m_confirmButton.SetActiveSafely(_1: true);
			InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lcD<InstanceBagItem>(_1.ScrollInstanceId);
			m_unloadButton.SetActiveSafely(instanceBagItem != null);
			m_recommendButton.SetActiveSafely(_1: true);
			break;
		}
		}
	}

	private void OnConfirmCb()
	{
		if (EventOnConfrim != null)
		{
			EventOnConfrim();
		}
	}

	private void OnLoadCb()
	{
		if (EventOnUnLoad != null)
		{
			EventOnUnLoad();
		}
	}

	private void OnRecommendCb()
	{
		if (EventOnRecommend != null)
		{
			EventOnRecommend();
		}
	}

	private void Close()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnShowSuitCb()
	{
		if (!m_tipCtrl.gameObject.activeSelf)
		{
			ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(m_equipInfo.ScrollId);
			if (configDataJewelrySuitInfo != null && m_actor != null && m_equipInfo.ScrollId != 0)
			{
				m_panelState.SetToUIStateExtra("ShowAll");
				m_tipCtrl.ShowView(configDataJewelrySuitInfo, m_equipInfo.ScrollId, m_actor);
			}
		}
	}
}

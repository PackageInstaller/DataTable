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

	public UIProcess CreateShowPanelState(bool p1, CharacterEquipInfo p2, bool p3)
	{
		string p4 = (p1 ? "ShowLeft" : "ShowRight");
		if (p1 && ((ConfigDataLoader.Instance.JewelrySuitInfoGet(p2.ScrollId) != null) & p3) && GameStaticVar.gamePlayer._0024LiD<BagItem>(p2.ScrollInstanceId) != null)
		{
			p4 = "ShowAll";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p4, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess CreateClosePanelState()
	{
		string p = "CloseLeft";
		if (m_detailLeft.activeSelf && m_right.activeSelf)
		{
			p = "CloseAll";
		}
		else if (!m_detailLeft.activeSelf && m_right.activeSelf)
		{
			p = "CloseRight";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void ShowView(CharacterEquipInfo p1, EnchantmentTipMode p2, StaticActor p3)
	{
		m_equipInfo = p1;
		m_actor = p3;
		UpdateBtn(p1, p2);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ScrollId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1.ScrollId);
		if (configDataItemInfo != null && configDataEnchantmentScrollInfo != null)
		{
			m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, "", p4: false);
			m_text.text = ConfigDataUtils._0024Shb(configDataEnchantmentScrollInfo.DescStrKey);
			m_nameText.text = ConfigDataUtils._0024Shb(configDataEnchantmentScrollInfo.NameStrKey);
			UpdateEquipJob(configDataEnchantmentScrollInfo);
			m_suitGroup.SetActiveSafely(p2: false);
			ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(m_equipInfo.ScrollId);
			if (configDataJewelrySuitInfo != null && p3 != null)
			{
				string format = "『<link type=item>{0}</link>』";
				m_setText.text = string.Format(format, ConfigDataUtils._0024Shb(configDataJewelrySuitInfo.NameStrKey));
				m_suitGroup.SetActiveSafely(p2: true);
			}
			if (p3 != null)
			{
				BagItem p4 = GameStaticVar.gamePlayer._0024LiD<BagItem>(m_equipInfo.ScrollInstanceId);
				ShowSuitView(p4, m_actor);
			}
		}
	}

	public void ShowSuitView(BagItem p1, StaticActor p2)
	{
		if (p1 != null)
		{
			ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(p1.m_itemId);
			if (configDataJewelrySuitInfo != null)
			{
				m_tipCtrl.ShowView(configDataJewelrySuitInfo, p1.m_itemId, p2);
			}
		}
		else
		{
			m_tipCtrl.SetActiveSafely(p2: false);
		}
	}

	public void ShowSuitPreviewView(int p1, List<int> p2)
	{
		m_tipCtrl.ShowPreviewView(p1, p2);
	}

	public void UpdatePos(GameObject p1)
	{
		ResetDetailTransform();
		if (!(p1 == null))
		{
			Vector3 position = p1.transform.position;
			RectTransform rectTransform = m_detail.transform as RectTransform;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(screenPoint: m_canvasCamera.WorldToScreenPoint(p1.transform.position), rect: m_parentTransform, cam: m_canvasCamera, localPoint: out var localPoint))
			{
				rectTransform.anchoredPosition = new Vector2(localPoint.x, rectTransform.anchoredPosition.y);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_detail.transform as RectTransform);
			float num = 0f;
			float num2 = 0f;
			float num3 = p1.GetComponent<RectTransform>().rect.width * 0.5f;
			num = rectTransform.rect.width / 2f + num3;
			if (position.x > 0f)
			{
				num = 0f - num;
			}
			_ = p1.GetComponent<RectTransform>().anchoredPosition;
			float x = Mathf.Min(Mathf.Max(0f, rectTransform.anchoredPosition.x + num), m_parentTransform.rect.width - rectTransform.rect.width);
			float y = rectTransform.anchoredPosition.y + num2;
			rectTransform.anchoredPosition = new Vector2(x, y);
		}
	}

	public void UpdateLocationByType(GameObject p1, int p2)
	{
		ResetDetailTransform();
		if (!(p1 == null))
		{
			float p3 = (m_detailLeft.activeSelf ? (m_detailLeft.transform as RectTransform).rect.width : 0f) + (m_right.activeSelf ? (m_right.transform as RectTransform).rect.width : 0f);
			RectTransform p4 = m_detail.transform as RectTransform;
			p4.SetWidth(p3);
			if (p2 == 1)
			{
				UIUtility.RefreshTipPos(p4, p1.transform as RectTransform, 0f, p4: false, p5: true, p6: true);
			}
		}
	}

	private void UpdateEquipJob(ConfigDataEnchantmentScrollInfo p1)
	{
		if (p1.Careers.Count > m_iconGroup.childCount)
		{
			m_equipGroup.SetToUIStateExtra("All");
			return;
		}
		m_equipGroup.SetToUIStateExtra("Limit");
		for (int i = 0; i < m_iconGroup.childCount; i++)
		{
			Transform child = m_iconGroup.GetChild(i);
			if (i >= p1.Careers.Count)
			{
				child.SetActiveSafely(p2: false);
				continue;
			}
			child.SetActiveSafely(p2: true);
			Transform child2 = child.GetChild(0);
			if (!(child2 != null))
			{
				continue;
			}
			Image component = child2.GetComponent<Image>();
			if (component != null)
			{
				ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(p1.Careers.get_Item(i));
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
		m_right.SetActiveSafely(p2: false);
		m_linkGroup.SetActiveSafely(p2: false);
		m_btn.onClick.AddListener(OnShowSuitCb);
	}

	private void ResetDetailTransform()
	{
		RectTransform obj = m_detail.transform as RectTransform;
		m_detail.transform.localPosition = m_detailOriginPos;
		obj.pivot = m_detailOriginPivot;
		obj.SetWidth(m_detailOriginWidth);
	}

	private void UpdateBtn(CharacterEquipInfo p1, EnchantmentTipMode p2)
	{
		switch (p2)
		{
		case EnchantmentTipMode.TipMode:
			m_confirmButton.SetActiveSafely(p2: false);
			m_unloadButton.SetActiveSafely(p2: false);
			m_recommendButton.SetActiveSafely(p2: true);
			break;
		case EnchantmentTipMode.InBattleTipMode:
			m_confirmButton.SetActiveSafely(p2: false);
			m_unloadButton.SetActiveSafely(p2: false);
			m_recommendButton.SetActiveSafely(p2: false);
			break;
		default:
		{
			m_confirmButton.SetActiveSafely(p2: true);
			InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LiD<InstanceBagItem>(p1.ScrollInstanceId);
			m_unloadButton.SetActiveSafely(instanceBagItem != null);
			m_recommendButton.SetActiveSafely(p2: true);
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

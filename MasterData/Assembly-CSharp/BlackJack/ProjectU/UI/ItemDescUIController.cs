using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ItemDescUIController : UIControllerBase
{
	public enum EUseBtnState
	{
		Use,
		UnLoad
	}

	private float x_offset = 0.4f;

	private CommonItemIconUIController m_itemCtrl;

	public Action<int, string, string> EventOnLinkCb;

	private PointDescComponent m_descComponent;

	private GameObject m_specialItemGo;

	[AutoBind("./InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameplateDummy;

	[AutoBind("./InfoGroup/CountGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./InfoGroup/CountGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countGroup;

	[AutoBind("./InfoGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./InfoGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_timeLimitText;

	[AutoBind("./DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_descText;

	[AutoBind("./SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bGButton;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buttonGroup;

	[AutoBind("./ButtonGroup/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_useBtn;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buttonGroupStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentState;

	[AutoBind("./InfoGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_soulPropGroup;

	private ItemType m_showItemType;

	private int m_showItemId;

	private List<int> m_tmpPropIds;

	private Action m_actionOnUseBtnClicked;

	public void ShowDescInfo(ItemType _1, int _1, GameObject _1, int _1 = 0)
	{
		ShowInternalInfo(_1, _1, _1, _1);
		UpdatePanelPos(_1, _1);
	}

	public void ShowNextDesc(ItemType _1, int _1, GameObject _1)
	{
		ShowInternalInfo(_1, _1, _1);
		UpdateNextPos(_1);
	}

	public void ShowSpecialDescInfo(string _1, string _1, string _1, int _1, GameObject _1, int _1, string _1, string _1)
	{
		gameObject.SetActiveSafely(_1: true);
		if (m_specialItemGo != null)
		{
			UnityEngine.Object.Destroy(m_specialItemGo);
		}
		m_panelState.SetToUIStateExtra("Show");
		m_contentState.SetToUIStateExtra("Normal");
		if (!string.IsNullOrEmpty(_1))
		{
			m_itemCtrl.SetActiveSafely(_1: true);
			m_itemCtrl.SetItemInfo(_1, Rarity.Rarity_SSR, _1, _1: false);
		}
		else if (!string.IsNullOrEmpty(_1))
		{
			m_itemCtrl.SetActiveSafely(_1: false);
			GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
			if (asset != null)
			{
				m_specialItemGo = GameObjectInstanteUtil.Instantiate(asset, m_itemDummy.transform);
			}
		}
		else if (!string.IsNullOrEmpty(_1))
		{
			m_itemCtrl.SetActiveSafely(_1: false);
			GameObject asset2 = AssetUtility.GetAsset<GameObject>(_1);
			if (asset2 != null)
			{
				m_specialItemGo = GameObjectInstanteUtil.Instantiate(asset2, m_nameplateDummy.transform);
			}
		}
		m_nameText.text = _1;
		if (m_descText != null)
		{
			if ((object)m_descText != null)
			{
				m_descText.SetContentText(_1);
			}
			else
			{
				m_descText.text = UnderscoreLinkText.ReplaceLink(_1);
			}
		}
		m_countGroup.SetActive(_1 >= 0);
		m_countText.text = _1.ToString();
		m_buttonGroup.SetActiveSafely(_1: false);
		UpdatePanelPos(_1, _1);
	}

	public void HideDesc()
	{
		gameObject.SetActiveSafely(_1: false);
		if (m_specialItemGo != null)
		{
			UnityEngine.Object.Destroy(m_specialItemGo);
		}
		m_actionOnUseBtnClicked = null;
	}

	public void SetUseBtn(bool _1, EUseBtnState _1, Action _1)
	{
		m_buttonGroup.SetActiveSafely(_1: true);
		m_useBtn.SetActiveSafely(_1);
		SetBtnGroupState(_1);
		m_actionOnUseBtnClicked = _1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_itemDummy.transform, worldPositionStays: false);
		m_itemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
		m_bGButton.onClick.AddListener(ClosePanel);
		m_bGButton.PressedAudioName = "UI_General_EmptyClick_0";
		m_useBtn.onClick.AddListener(OnUseBtnClicked);
		m_descText.SetContentAutoData(new LinkClickAutoShowData(false));
		m_descText.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void AddPointDescComponent()
	{
		if (!(null == gameObject) && !(gameObject.GetComponent<PointDescComponent>() != null))
		{
			m_descComponent = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
			m_descComponent.SetGameObject(m_bGImage.gameObject, _1: true, null, m_bGImage.gameObject);
			m_descComponent.EventOnClose += () =>
			{
				ClosePanel();
			};
			m_descComponent.ShowReturnBgImage(_1: false);
		}
	}

	public void ShowReturnBgImage(bool _1)
	{
		if (m_descComponent != null)
		{
			m_descComponent.ShowReturnBgImage(_1);
			m_descComponent.enabled = _1;
		}
	}

	private void ShowInternalInfo(ItemType _1, int _1, GameObject _1, int _1 = 0)
	{
		m_showItemType = _1;
		m_showItemId = _1;
		gameObject.SetActiveSafely(_1: true);
		m_panelState.SetToUIStateExtra("Show");
		bool flag = SoulUIUtil.IsFixSoul(_1);
		m_contentState.SetToUIStateExtra(flag ? "Soul" : "Normal");
		if (flag)
		{
			SoulUIUtil.GetSoulAllPossiblePropIds(_1, ref m_tmpPropIds);
			for (int i = 0; i < m_tmpPropIds.Count && i < m_soulPropGroup.childCount; i++)
			{
				CharacterUIUtility.SetPropItem((PropertiesId)m_tmpPropIds.get_Item(i), 0, m_soulPropGroup.GetChild(i).gameObject);
			}
		}
		m_itemCtrl.SetItemInfo(_1, _1, "", _1: false);
		m_itemCtrl.ShowDetailBtn(_1: true);
		m_nameText.text = UIUtility.GetItemName(_1, _1);
		if (m_descText != null)
		{
			string itemDesc = UIUtility.GetItemDesc(_1, _1);
			if ((object)m_descText != null)
			{
				m_descText.SetContentText(itemDesc);
			}
			else
			{
				m_descText.text = UnderscoreLinkText.ReplaceLink(itemDesc);
			}
		}
		bool num = (_1 != ItemType.ItemType_Character && _1 != ItemType.ItemType_Currency && _1 != ItemType.ItemType_CharacterSkin && _1 != ItemType.ItemType_SpecialItem && _1 != ItemType.ItemType_FabaoLinbao && _1 != ItemType.ItemType_SouShenOriginalCard && _1 != ItemType.ItemType_ShowItem) & !flag;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (num && !configDataItemInfo.DirectUse)
		{
			m_countGroup.SetActive(value: true);
			m_countText.text = projectUPlayerContext.GamePlayer._0024MOd(_1, _1).ToString();
		}
		else
		{
			m_countGroup.SetActive(value: false);
		}
		m_buttonGroup.SetActiveSafely(_1: false);
		bool flag2 = SpecificMaterialUtility.IsTimeLimitItem(_1, out var _2);
		m_timeLimitText.SetTextSafely(_2);
		m_timeLimitText.SetActiveSafely(flag2);
	}

	private void SetBtnGroupState(EUseBtnState _1)
	{
		switch (_1)
		{
		case EUseBtnState.Use:
			m_buttonGroupStateCtrl.SetToUIStateExtra("Use");
			break;
		case EUseBtnState.UnLoad:
			m_buttonGroupStateCtrl.SetToUIStateExtra("UnLoad");
			break;
		}
	}

	private void OnUseBtnClicked()
	{
		if (m_actionOnUseBtnClicked != null)
		{
			Action actionOnUseBtnClicked = m_actionOnUseBtnClicked;
			m_actionOnUseBtnClicked = null;
			actionOnUseBtnClicked();
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		ItemUseNetTask task = new ItemUseNetTask(m_showItemId, m_showItemType, 1);
		task.EventOnStop += delegate
		{
			if (task.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(task.Result);
			}
			else
			{
				Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemUseSuccess, m_showItemId, m_showItemType);
				gameObject.SetActiveSafely(_1: false);
			}
		};
		task.Start();
	}

	private void OnContentLinkTextClick()
	{
	}

	private void UpdatePanelPos(GameObject _1, int _1)
	{
		Vector3 position = _1.transform.position;
		gameObject.transform.position = position;
		RectTransform rectTransform = gameObject.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
		if (rectTransform == null)
		{
			return;
		}
		if (_1 == 0)
		{
			float num = _1.GetComponent<RectTransform>().rect.height * 0.5f;
			float x = 0f;
			float num2 = 0f;
			RectTransform rectTransform2 = gameObject.transform.parent.transform as RectTransform;
			float num3 = 960f;
			float num4 = 1080f;
			if (rectTransform2 != null)
			{
				num3 = rectTransform2.rect.width / 2f;
				num4 = rectTransform2.rect.height;
			}
			if (rectTransform.anchoredPosition.x < 0f && rectTransform.anchoredPosition.x - GetBgTramsform().rect.width * 0.5f < 0f - num3)
			{
				x = 0f - num3 - (rectTransform.anchoredPosition.x - GetBgTramsform().rect.width * 0.5f);
			}
			else if (rectTransform.anchoredPosition.x > 0f && rectTransform.anchoredPosition.x + GetBgTramsform().rect.width * 0.5f > num3)
			{
				x = num3 - (rectTransform.anchoredPosition.x + GetBgTramsform().rect.width * 0.5f);
			}
			float num5 = num4 / 2f;
			if (position.y > 0f)
			{
				num2 = 0f - num - GetBgTramsform().rect.height * x_offset;
				if ((double)(0f - rectTransform.anchoredPosition.y - num2) + (double)GetBgTramsform().rect.height * 0.5 > (double)num5)
				{
					num2 = GetBgTramsform().rect.height / 2f - num5 - rectTransform.anchoredPosition.y;
				}
			}
			else
			{
				num2 = GetBgTramsform().rect.height * x_offset + num;
				if ((double)(rectTransform.anchoredPosition.y + num2) + (double)GetBgTramsform().rect.height * 0.5 > (double)num5)
				{
					num2 = num5 - rectTransform.anchoredPosition.y - GetBgTramsform().rect.height / 2f;
				}
			}
			rectTransform.anchoredPosition += new Vector2(x, num2);
		}
		else
		{
			float num6 = _1.GetComponent<RectTransform>().rect.height * 0.5f;
			float num7 = 290f + num6;
			if (position.x > 0.5f)
			{
				num7 = 0f - num7;
			}
			float y = 0f;
			if (rectTransform.anchoredPosition.y < 0f && rectTransform.anchoredPosition.y - GetBgTramsform().rect.height * 0.5f < -500f)
			{
				y = -500f - (rectTransform.anchoredPosition.y - GetBgTramsform().rect.height * 0.5f);
			}
			else if (rectTransform.anchoredPosition.y > 0f && rectTransform.anchoredPosition.y + GetBgTramsform().rect.height * 0.5f > 500f)
			{
				y = 500f - (rectTransform.anchoredPosition.y + GetBgTramsform().rect.height * 0.5f);
			}
			rectTransform.anchoredPosition = rectTransform.anchoredPosition + new Vector2(num7, 0f) + new Vector2(0f, y);
		}
	}

	public void UpdateNextPos(GameObject _1)
	{
		Vector3 position = _1.transform.position;
		gameObject.transform.position = position;
		RectTransform rectTransform = gameObject.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
		float num = _1.GetComponent<RectTransform>().rect.height * 0.5f;
		float num2 = 180f + num;
		if (position.x > 0.5f)
		{
			num2 = 0f - num2;
		}
		float y = 0f;
		if (rectTransform.anchoredPosition.y < 0f && rectTransform.anchoredPosition.y - GetBgTramsform().rect.height * 0.5f < -500f)
		{
			y = -500f - (rectTransform.anchoredPosition.y - GetBgTramsform().rect.height * 0.5f);
		}
		else if (rectTransform.anchoredPosition.y > 0f && rectTransform.anchoredPosition.y + GetBgTramsform().rect.height * 0.5f > 500f)
		{
			y = 500f - (rectTransform.anchoredPosition.y + GetBgTramsform().rect.height * 0.5f);
		}
		rectTransform.anchoredPosition = rectTransform.anchoredPosition + new Vector2(num2, 0f) + new Vector2(0f, y);
	}

	public RectTransform GetBgTramsform()
	{
		return m_bGImage.transform as RectTransform;
	}

	private void ClosePanel()
	{
		m_panelState.SetToUIStateExtra("Close", _1: false, _1: false, delegate
		{
			gameObject.SetActiveSafely(_1: false);
			if (m_specialItemGo != null)
			{
				UnityEngine.Object.Destroy(m_specialItemGo);
			}
		});
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (EventOnLinkCb != null)
		{
			EventOnLinkCb(m_showItemId, _1, _1);
		}
	}
}

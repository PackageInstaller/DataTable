using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelDispatchDetailUIController : UIControllerBase
{
	public enum DetailLocation
	{
		Auto,
		ShowLeft,
		ShowRight
	}

	public enum DetailPageState
	{
		None,
		ShowFirst,
		ShowSecond,
		CloseSecond,
		CloseBoth
	}

	public enum DetailFirstPageState
	{
		None,
		Goto,
		Traveling,
		Lock,
		Choose
	}

	[AutoBind("./BlackCover", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_blackCover;

	[AutoBind("./BlackCover", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./WayPointInfo", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_detailPanel;

	[AutoBind("./WayPointInfo", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailPanelStateCtrl;

	[AutoBind("./WayPointInfo/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailPanelPageStateCtrl;

	[AutoBind("./WayPointInfo/State/FirstPage", AutoBindAttribute.InitState.Active, false)]
	public RectTransform m_detailPanelFirstPage;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailPanelFirstPageStateCtrl;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_sliderExp;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/ProgressGroup/ExpText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExp;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/SpecialtyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCitySpecialtySpeed;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/SpecialtyGroup/ValueText/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCitySpecialtyIcon;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/TodayEventGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cityEventStateCtrl;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/TodayEventGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCityEvent;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/OutPut/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyPreviewRoot1;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/OutPut/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyPreviewRoot2;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/OutPut/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyPreviewRoot3;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/UnderGroup/GotoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnOpenSecondPage;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/UnderGroup/TravelingGroup/HeroItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dummyCurrentTravelingHeroIcon;

	[AutoBind("./WayPointInfo/State/FirstPage/Detail/UnderGroup/LockGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLockDesc;

	[AutoBind("./WayPointInfo/State/FirstPage/BannerImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCityBanner;

	[AutoBind("./WayPointInfo/State/FirstPage/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCityName;

	[AutoBind("./WayPointInfo/State/SecondPage", AutoBindAttribute.InitState.Inactive, false)]
	public RectTransform m_detailPanelSecondPage;

	[AutoBind("./WayPointInfo/State/SecondPage/HeroGroup/HeroItmDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_heroItemDummy1;

	[AutoBind("./WayPointInfo/State/SecondPage/HeroGroup/HeroItmDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_heroItemDummy2;

	[AutoBind("./WayPointInfo/State/SecondPage/HeroGroup/HeroItmDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_heroItemDummy3;

	[AutoBind("./WayPointInfo/State/SecondPage/HeroSpecialty/Fun", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_heroTagsRoot;

	[AutoBind("./WayPointInfo/State/SecondPage/HeroSpecialty/Fun/Specialty1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroTag1;

	[AutoBind("./WayPointInfo/State/SecondPage/HeroSpecialty/Fun/Specialty1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtHeroTag1;

	[AutoBind("./WayPointInfo/State/SecondPage/HeroSpecialty/Fun/Specialty2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroTag2;

	[AutoBind("./WayPointInfo/State/SecondPage/HeroSpecialty/Fun/Specialty2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtHeroTag2;

	[AutoBind("./WayPointInfo/State/SecondPage/HeroSpecialty/Dish", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_foodLayout;

	[AutoBind("./WayPointInfo/State/SecondPage/HeroSpecialty/Dish/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_foodPrefab;

	[AutoBind("./WayPointInfo/State/SecondPage/InfoGroup/SpeedValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSpecialtySpeed;

	[AutoBind("./WayPointInfo/State/SecondPage/InfoGroup/SpeedValueText/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgSpecialtySpeed;

	[AutoBind("./WayPointInfo/State/SecondPage/InfoGroup/TravelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTravelTime;

	[AutoBind("./WayPointInfo/State/SecondPage/InfoGroup/ConsumeValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtConsume;

	[AutoBind("./WayPointInfo/State/SecondPage/InfoGroup/ConsumeValueText/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgConsume;

	[AutoBind("./WayPointInfo/State/SecondPage/GotoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGo;

	public float m_detailPanelPaddingTop = 105f;

	public float m_detailPanelPaddingBottom = 100f;

	public float m_detailPanelPaddingLeft = 10f;

	public float m_detailPanelPaddingRight = 10f;

	public float m_detailPanelOpenPageIIPaddingBottom = 315f;

	public const string m_txtConsumeEnoughColor = "#78624DFF";

	public const string m_txtConsumeNotEnoughColor = "#FF1919FF";

	private DetailPageState m_detailPageState;

	public List<TravelDispatchDetailHeroSlotItem> m_detailHeroSlotItems = new List<TravelDispatchDetailHeroSlotItem>();

	public List<TravelDispatchFoodTinyCard> m_detailFoodSlotItems = new List<TravelDispatchFoodTinyCard>();

	public List<CommonItemIconUIController> m_previewItems = new List<CommonItemIconUIController>();

	private GameObject m_currentTravelingHeroIcon;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<int> EventOnHeroSlotItemClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_detailPageState = DetailPageState.None;
	}

	public void Init(TravelDispatchUIController _1)
	{
		InitSelectedHeroItems(_1.m_prefabHeroItem);
		InitCurrentTravelingHeroIcon(_1.m_prefabHeroItem);
		InitDetailPageII();
	}

	public void ShowDetailPageI(ConfigDataHomeTravelCityInfo _1, TravelHomeBuilding _1, RectTransform _1, Camera _1, TravelWayPointViewBillboardSetting _1)
	{
		SetBlackCoverPos(_1.position);
		SetBlackCoverAndroidBackClickPos(_1);
		if (_1 != null)
		{
			Vector3 vector = _1.WorldToViewportPoint(_1.position);
			float num = 0.5f;
			float num2 = 0.5f;
			DetailLocation detailLocation = _1.m_loc;
			switch (detailLocation)
			{
			case DetailLocation.Auto:
				if (vector.x <= num && vector.y <= num2)
				{
					detailLocation = DetailLocation.ShowRight;
				}
				else if (vector.x <= num && vector.y > num2)
				{
					detailLocation = DetailLocation.ShowRight;
				}
				else if (vector.x > num && vector.y <= num2)
				{
					detailLocation = DetailLocation.ShowLeft;
				}
				else if (vector.x > num && vector.y > num2)
				{
					detailLocation = DetailLocation.ShowLeft;
				}
				break;
			case DetailLocation.ShowLeft:
				detailLocation = DetailLocation.ShowLeft;
				break;
			case DetailLocation.ShowRight:
				detailLocation = DetailLocation.ShowRight;
				break;
			}
			m_detailPanelStateCtrl.SetToUIStateExtra(detailLocation.ToString());
			SetDetailPageState(DetailPageState.ShowFirst);
			SetDetailPos(_1.position, new Vector2(_1.m_anchoredOffsetX, 0f));
		}
		m_txtCityName.text = _1.GetLocName();
		m_imgCityBanner.sprite = AssetUtility.GetSprite(_1.BannerImg);
		m_txtLockDesc.text = _1.GetLocUnlockDesc();
	}

	public void HideDetail(Action _1)
	{
		StartCoroutine(DelayHideDetail(_1));
	}

	public IEnumerator DelayHideDetail(Action _1)
	{
		if (m_detailPageState == DetailPageState.ShowFirst)
		{
			_1?.Invoke();
		}
		else if (m_detailPageState == DetailPageState.ShowSecond)
		{
			SetDetailPageState(DetailPageState.CloseBoth);
			yield return new WaitForSeconds(0.1f);
			_1?.Invoke();
		}
	}

	public void SetDetailPageState(DetailPageState _1, Action _1 = null)
	{
		if (m_detailPageState == _1)
		{
			return;
		}
		m_detailPageState = _1;
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_detailPanelPageStateCtrl, _1.ToString(), false, true);
		UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo).Start(delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void SetDetailFirstPageState(DetailFirstPageState _1)
	{
		m_detailPanelFirstPageStateCtrl.SetToUIStateExtra(_1.ToString());
	}

	public void AdjustDetailPanelPosForHeroSelection(TravelWayPointViewBillboardSetting _1)
	{
		float height = (transform.parent as RectTransform).rect.height;
		float height2 = m_detailPanel.rect.height;
		float num = 0f - height * 0.5f + height2 * 0.5f + m_detailPanelOpenPageIIPaddingBottom;
		if (m_detailPanel.anchoredPosition.y < num)
		{
			m_detailPanel.DOLocalMoveY(num, 0.485f);
		}
		if (Mathf.Abs(_1.m_openDetailPageIIMovingX) > float.Epsilon)
		{
			m_detailPanel.DOLocalMoveX(m_detailPanel.anchoredPosition.x + _1.m_openDetailPageIIMovingX, 0.3f);
		}
	}

	public void SetDetailPos(Vector3 _1, Vector2 _1)
	{
		m_detailPanel.position = _1;
		SetDetailAnchoredPos(m_detailPanel.anchoredPosition + _1);
		CheckDetailAnchoredPos();
	}

	public void SetDetailAnchoredPos(Vector2 _1)
	{
		m_detailPanel.anchoredPosition = _1;
		CheckDetailAnchoredPos();
	}

	public void CheckDetailAnchoredPos()
	{
		Vector2 anchoredPosition = m_detailPanel.anchoredPosition;
		float height = (transform.parent as RectTransform).rect.height;
		float height2 = m_detailPanel.rect.height;
		float num = height * 0.5f - height2 * 0.5f - m_detailPanelPaddingTop;
		float num2 = 0f - height * 0.5f + height2 * 0.5f + m_detailPanelPaddingBottom;
		if (anchoredPosition.y < num2 || anchoredPosition.y > num)
		{
			anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, num2, num);
			m_detailPanel.anchoredPosition = anchoredPosition;
		}
		float width = (transform.parent as RectTransform).rect.width;
		float num3 = 0f;
		if (m_detailPanel.pivot.x == 0f)
		{
			float num4 = 0f - width * 0.5f + m_detailPanelPaddingLeft;
			float num5 = width * 0.5f - num3 - m_detailPanelPaddingRight;
			if (anchoredPosition.x < num4 || anchoredPosition.x > num5)
			{
				anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, num4, num5);
				m_detailPanel.anchoredPosition = anchoredPosition;
			}
		}
		else if (m_detailPanel.pivot.x == 1f)
		{
			float num6 = 0f - width * 0.5f + num3 + m_detailPanelPaddingLeft;
			float num7 = width * 0.5f - m_detailPanelPaddingRight;
			if (anchoredPosition.x < num6 || anchoredPosition.x > num7)
			{
				anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, num6, num7);
				m_detailPanel.anchoredPosition = anchoredPosition;
			}
		}
	}

	public void SetBlackCoverPos(Vector3 _1)
	{
		m_blackCover.position = _1;
	}

	public void SetBlackCoverAndroidBackClickPos(TravelWayPointViewBillboardSetting _1)
	{
		AndroidBackEventListener component = m_blackCover.GetComponent<AndroidBackEventListener>();
		if (component != null && _1 != null)
		{
			component.m_suitableClickPosition = _1.m_suitableClickPosition;
		}
	}

	public void SetCityLevelView(int _1)
	{
		m_txtLevel.text = _1.ToString();
	}

	public void SetCityExpText(string _1)
	{
		m_txtExp.SetTextSafely(_1);
	}

	public void SetCityExpView(int _1, int _1)
	{
		SetCityExpText(_1 + "/" + _1);
		m_sliderExp.value = (((float)_1 > 0f) ? (1f * (float)_1 / (float)_1) : 1f);
	}

	public void SetCityExpViewAsMaxLevel()
	{
		SetCityExpText(ConfigDataUtils._0024KGb(StringTableId.StringTableId_HomeTravelLoc11));
		m_sliderExp.value = 1f;
	}

	public void SetCityEventView(ConfigDataHomeTravelCityDailyEventInfo _1)
	{
		m_cityEventStateCtrl.SetToUIStateExtra((_1 == null) ? "None" : "Event");
		m_txtCityEvent.text = ((_1 == null) ? string.Empty : _1.GetLocName());
	}

	public void InitDetailPageII()
	{
		HideSelectedHeroItems();
		HideSelectedHeroTags();
		TravelUIUtility.SetSpecialtyHourRateTextAndIcon(m_txtSpecialtySpeed, 0, m_imgSpecialtySpeed, string.Empty);
		SetTravelTimeText(0.0);
		SetConsumeText(string.Empty);
		SetConsumeIcon(null);
		InitFoodSlots();
	}

	public void SetTravelTimeText(double _1)
	{
		m_txtTravelTime.SetTextSafely(TravelUIUtility.GetFormatTravelTime(_1));
	}

	public void SetConsumeText(string _1)
	{
		m_txtConsume.SetTextSafely(_1);
		Color color = m_txtConsume.color;
		ColorUtility.TryParseHtmlString("#78624DFF", out color);
		m_txtConsume.SetColorSafely(color);
	}

	public void SetConsumeText(int _1, int _1)
	{
		SetConsumeText(_1.ToString());
		Color color = m_txtConsume.color;
		ColorUtility.TryParseHtmlString((_1 >= _1) ? "#78624DFF" : "#FF1919FF", out color);
		m_txtConsume.SetColorSafely(color);
	}

	public void SetConsumeIcon(ItemInfo _1)
	{
		if (_1 == null)
		{
			m_imgConsume.SetActiveSafely(_1: false);
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		m_imgConsume.SetSpriteSafely((configDataItemInfo == null) ? null : AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		m_imgConsume.SetActiveSafely(_1: true);
	}

	private void InitSelectedHeroItems(GameObject _1)
	{
		for (int i = 0; i < 3; i++)
		{
			int num = i;
			if (num < m_detailHeroSlotItems.Count)
			{
				continue;
			}
			RectTransform rectTransform = null;
			if (num == 0)
			{
				rectTransform = m_heroItemDummy1;
			}
			else if (num == 1)
			{
				rectTransform = m_heroItemDummy2;
			}
			else
			{
				if (num != 2)
				{
					continue;
				}
				rectTransform = m_heroItemDummy3;
			}
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(_1, rectTransform);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = Vector3.zero;
			TravelDispatchDetailHeroSlotItem travelDispatchDetailHeroSlotItem = GameObjectUtility.AddControllerToGameObject<TravelDispatchDetailHeroSlotItem>(gameObject);
			travelDispatchDetailHeroSlotItem.Initlize("TravelDispatchDetailHeroSlotItem", _1: true);
			travelDispatchDetailHeroSlotItem.Init(num);
			m_detailHeroSlotItems.Add(travelDispatchDetailHeroSlotItem);
		}
		HideSelectedHeroItems();
	}

	public void HideSelectedHeroItems()
	{
		foreach (TravelDispatchDetailHeroSlotItem detailHeroSlotItem in m_detailHeroSlotItems)
		{
			detailHeroSlotItem.SetActive(_1: false);
		}
	}

	public void HideSelectedHeroItem(int _1)
	{
		if (m_detailHeroSlotItems.IsIndexValid(_1))
		{
			m_detailHeroSlotItems.get_Item(_1).SetActive(_1: false);
		}
	}

	public void ShowSelectedHeroItems(Dictionary<int, int> _1)
	{
		for (int i = 0; i < 3; i++)
		{
			int slot = i;
			TravelDispatchDetailHeroSlotItem travelDispatchDetailHeroSlotItem = m_detailHeroSlotItems.get_Item(slot);
			if (_1.ContainsKey(slot))
			{
				int num = _1.get_Item(slot);
				UIUtility.SetSmallHeadIcon(travelDispatchDetailHeroSlotItem.m_imgIcon, travelDispatchDetailHeroSlotItem.m_imgQualityBg, num);
				travelDispatchDetailHeroSlotItem.SetButtonClickListener("m_btnSlotItem", delegate
				{
					if (EventOnHeroSlotItemClicked != null)
					{
						EventOnHeroSlotItemClicked(slot);
					}
				});
				travelDispatchDetailHeroSlotItem.SetActive(_1: true);
			}
			else
			{
				travelDispatchDetailHeroSlotItem.SetActive(_1: false);
			}
		}
	}

	public void RefreshSelectedHeroLeaderTags(Dictionary<int, int> _1)
	{
		int key = 0;
		if (_1.ContainsKey(key))
		{
			int num = _1.get_Item(key);
			ConfigDataHomeTravelCharacterInfo configDataHomeTravelCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataHomeTravelCharacterInfo(num);
			TravelUIUtility.SetHeroTags(m_heroTagsRoot, configDataHomeTravelCharacterInfo?.Tags);
		}
		else
		{
			HideSelectedHeroTags();
		}
	}

	public void HideSelectedHeroTags()
	{
		TravelUIUtility.SetHeroTags(m_heroTagsRoot, (List<HomeTravelCharacterTagType>)null);
	}

	private void InitCurrentTravelingHeroIcon(GameObject _1)
	{
		if (m_currentTravelingHeroIcon == null)
		{
			m_currentTravelingHeroIcon = GameObjectInstanteUtil.Instantiate(_1, m_dummyCurrentTravelingHeroIcon);
			m_currentTravelingHeroIcon.transform.localScale = Vector3.one;
			m_currentTravelingHeroIcon.transform.localPosition = Vector3.zero;
			Button component = m_currentTravelingHeroIcon.GetComponent<Button>();
			if (component != null)
			{
				component.interactable = false;
				component.transition = Selectable.Transition.None;
			}
			Image component2 = m_currentTravelingHeroIcon.transform.Find("IconImage").GetComponent<Image>();
			if (component2 != null)
			{
				component2.sprite = null;
			}
			Image component3 = m_currentTravelingHeroIcon.transform.Find("QualityImage").GetComponent<Image>();
			if (component3 != null)
			{
				component3.sprite = null;
			}
		}
	}

	public void ShowCurrentTravelingHeroIcon(int _1)
	{
		if (m_currentTravelingHeroIcon != null)
		{
			m_currentTravelingHeroIcon.SetActiveSafely(_1: true);
			Image component = m_currentTravelingHeroIcon.transform.Find("IconImage").GetComponent<Image>();
			Image component2 = m_currentTravelingHeroIcon.transform.Find("QualityImage").GetComponent<Image>();
			UIUtility.SetSmallHeadIcon(component, component2, _1);
		}
	}

	private void InitFoodSlots()
	{
		if (m_detailFoodSlotItems.Count != 0)
		{
			return;
		}
		TravelDispatchFoodTinyCard item = GameObjectUtility.AddControllerToGameObject<TravelDispatchFoodTinyCard>(m_foodPrefab);
		m_detailFoodSlotItems.Add(item);
		int foodSlotMaxCount = TravelUIUtility.GetFoodSlotMaxCount();
		for (int i = 0; i < foodSlotMaxCount; i++)
		{
			TravelDispatchFoodTinyCard travelDispatchFoodTinyCard = null;
			if (!m_detailFoodSlotItems.IsIndexValid(i))
			{
				travelDispatchFoodTinyCard = GameObjectUtility.AddControllerToGameObject<TravelDispatchFoodTinyCard>(GameObjectInstanteUtil.Instantiate(m_foodPrefab, m_foodLayout.transform));
				travelDispatchFoodTinyCard.Initlize("TravelDispatchFoodTinyCard", _1: true);
				m_detailFoodSlotItems.Add(travelDispatchFoodTinyCard);
			}
			else
			{
				travelDispatchFoodTinyCard = m_detailFoodSlotItems.get_Item(i);
			}
			travelDispatchFoodTinyCard.SetActive(_1: true);
			travelDispatchFoodTinyCard.SetState(TravelDispatchFoodTinyCard.State.Lock);
			travelDispatchFoodTinyCard.SetCardClickListener(null);
		}
	}

	public void ShowPreviewItems(List<BagItem> _1)
	{
		HidePreviewItems();
		int num = _1?.Count ?? 0;
		int num2 = 3;
		if (num > num2)
		{
			TravelUITask.Log($"“概率产出”预览目前最多显示{num2}个！省略{num - num2}个", _1: true);
		}
		for (int i = 0; i < num && i < num2; i++)
		{
			BagItem bagItem = _1.get_Item(i);
			CommonItemIconUIController commonItemIconUIController;
			if (m_previewItems.IsIndexValid(i))
			{
				commonItemIconUIController = m_previewItems.get_Item(i);
			}
			else
			{
				RectTransform rectTransform;
				if (i == 0)
				{
					rectTransform = m_dummyPreviewRoot1;
				}
				else if (i == 1)
				{
					rectTransform = m_dummyPreviewRoot2;
				}
				else
				{
					if (i != 2)
					{
						continue;
					}
					rectTransform = m_dummyPreviewRoot3;
				}
				commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(rectTransform, null, false, true);
				m_previewItems.Add(commonItemIconUIController);
			}
			commonItemIconUIController.SetItemInfo(bagItem, _1: false, CharacterDetailDataType.Normal);
			commonItemIconUIController.SetActiveSafely(_1: true);
		}
	}

	public void HidePreviewItems()
	{
		foreach (CommonItemIconUIController previewItem in m_previewItems)
		{
			previewItem.SetActiveSafely(_1: false);
		}
	}
}

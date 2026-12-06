using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class CardDevelopSceneCtrl : WMBaseScene
{
	public enum RoleImgType
	{
		None,
		Common,
		Armoured
	}

	public enum BgType
	{
		Common,
		Poten,
		Kit
	}

	public RawImage BG;

	public GameObject btnSkinPosModify;

	public RawImage Country;

	public RawImage RoleImage;

	public ScrollRect RoleScrollRect;

	public RectTransform RoleDragRectTrans;

	public ToggleGroup GroupParent;

	public Toggle AttributeTg;

	public Toggle SkillTg;

	public Toggle PotenTg;

	public Toggle KitTg;

	public Toggle FileTg;

	public GameObject AttributeTab;

	public GameObject SkillTab;

	public GameObject PotenTab;

	public GameObject KitTab;

	public GameObject FileTab;

	public GameObject TabsGo;

	public GameObject KitLockBtn;

	public Image ArmySoldierIcon;

	public RawImage StarsBgImg;

	public Text TypeNameText;

	public Text CodeNameText;

	public Text NameText;

	public Transform PanelsAnchor;

	public GameObject[] HideGosWhenView;

	public GameObject[] HideGosWhenShowLeftPanel;

	public List<GameObject> SpecifyPointList;

	public List<GameObject> StarsList;

	public GameObject AttriRedPoint;

	public GameObject SkillRedPoint;

	public GameObject PotenRedPoint;

	public Toggle[] ToggleList;

	private int _curSelectIndex;

	private CardBaseModel _curCard;

	private FeatureType _curFeature = FeatureType.CardAttribute;

	private List<int> _cardIdList;

	private CardAttributePanelCtrl _cardAttributePanel;

	private CardSkillPanelCtrl _cardSkillPanel;

	private CardPotenPanelCtrl _cardPotenPanel;

	private CardFileDialogCtrl _cardFilePanel;

	private CardKitPanel _cardKitPanel;

	private Vector2 _originRolePos;

	private Vector2 _originRoleScale;

	private float _curScale;

	private float _minScale;

	private float _maxScale;

	private float _dragRangeTimes = 1.5f;

	private float _scrollScaleSpeed = 1f;

	private float _touchScaleSpeed = 1f;

	private bool _isGroupJump;

	private MapData _curMapData;

	private MapRecord _mapRecordInfo;

	private RoleImgType _roleImgType;

	private bool _isViewing;

	private bool _canManualScale;

	private float _preDis;

	private bool _needEnableScrollRectLater;

	private bool _isReturn;

	private float _dragStartX;

	private void Start()
	{
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey("painting_drag_range_times_sj", LogicCache.DicCommonConfig);
		if (!string.IsNullOrEmpty(dicByKey.get_Item("value")))
		{
			_dragRangeTimes = float.Parse(dicByKey.get_Item("value"));
		}
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		Dictionary<string, object> dictionary = sceneData.objParam as Dictionary<string, object>;
		List<int> cardIdList = dictionary.get_Item("cardIdList") as List<int>;
		int selectIndex = (int)dictionary.get_Item("selectIndex");
		FeatureType initType = ((!dictionary.ContainsKey("initType")) ? FeatureType.CardAttribute : ((FeatureType)(int)dictionary.get_Item("initType")));
		_isGroupJump = dictionary.ContainsKey("GroupJumpMapData");
		if (dictionary.ContainsKey("GroupJumpMapData"))
		{
			_curMapData = dictionary.get_Item("GroupJumpMapData") as MapData;
			_mapRecordInfo = dictionary.get_Item("GroupJumpMapRecord") as MapRecord;
		}
		Init(cardIdList, selectIndex, initType);
	}

	private void Init(List<int> cardIdList, int selectIndex, FeatureType initType)
	{
		_curCard = CardManager.Inst.DicCardIdCards.get_Item(cardIdList.get_Item(selectIndex));
		_cardIdList = cardIdList;
		_curSelectIndex = selectIndex;
		InitTabs(initType);
		InitRedPoint();
		RefreshUI();
		if (TestSettingBase.isOpen)
		{
			btnSkinPosModify.SetActive(value: true);
		}
	}

	private void InitRedPoint()
	{
		if (AttributeTg != null)
		{
			Text component = AttributeTg.transform.GetChild(0).GetChild(0).GetComponent<Text>();
			Vector2 vector = new Vector2(component.preferredWidth - 28f, 21f);
			RedPoint.Show(AttriRedPoint.transform);
			AttriRedPoint.transform.localPosition = vector;
			AttriRedPoint.SetActive(value: false);
		}
		if (PotenTg != null)
		{
			Text component2 = PotenTg.transform.GetChild(0).GetChild(0).GetComponent<Text>();
			Vector2 vector2 = new Vector2(component2.preferredWidth - 28f, 21f);
			RedPoint.Show(PotenRedPoint.transform);
			PotenRedPoint.transform.localPosition = vector2;
			PotenRedPoint.SetActive(value: false);
		}
		if (SkillTg != null)
		{
			Text component3 = SkillTg.transform.GetChild(0).GetChild(0).GetComponent<Text>();
			Vector2 vector3 = new Vector2(component3.preferredWidth - 28f, 21f);
			RedPoint.Show(SkillRedPoint.transform);
			SkillRedPoint.transform.localPosition = vector3;
			SkillRedPoint.SetActive(value: false);
		}
		RefreshRedPoint(isFirst: true);
	}

	private void RefreshUI()
	{
		WMResourcesHelper.LoadTextureToRawImage(Country, "Textures/NationLogo/CardAttriMain/ui-rwsx-" + _curCard.Country + ".png", (Texture tex) =>
		{
			Country.SetNativeSize();
		});
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", "soldier_type_v5_" + (int)_curCard.ArmySoldier);
		ArmySoldierIcon.SetNativeSize();
		int armySpecify = (int)_curCard.ArmySpecify;
		for (int num = 0; num < SpecifyPointList.Count; num++)
		{
			SpecifyPointList.get_Item(num).SetActive(num <= armySpecify);
		}
		TypeNameText.text = LogicCache.GetDicByKey((int)_curCard.ArmySoldier + "_" + (int)_curCard.ArmySpecify, LogicCache.DicArmyTypeConfig).get_Item("name");
		CodeNameText.text = _curCard.EliteStaticInfo.NumberBasic;
		NameText.text = _curCard.NumberNormal;
		WMResourcesHelper.LoadTextureToRawImage(StarsBgImg, "Textures/CardAttribute/ui-rwzl-mzd" + _curCard.Stars + ".png");
		for (int num2 = 0; num2 < StarsList.Count; num2++)
		{
			if (num2 < _curCard.Stars)
			{
				StarsList.get_Item(num2).SetActive(value: true);
			}
			else
			{
				StarsList.get_Item(num2).SetActive(value: false);
			}
		}
		RoleScrollRect.enabled = false;
	}

	private void InitTabs(FeatureType initType)
	{
		AttributeTg.onValueChanged.AddListener(OnAttributeTgValueChange);
		InitTab(FeatureType.CardSkill, SkillTg, SkillTab, OnSkillTgValueChanged);
		InitTab(FeatureType.CardPoten, PotenTg, PotenTab, OnPotenTgValueChanged);
		if (WMUtilPlatform.IsEditor)
		{
			InitTab(FeatureType.CardKit, KitTg, KitTab, OnKitTgValueChanged);
		}
		else
		{
			KitTg.gameObject.SetActive(value: false);
		}
		InitTab(FeatureType.CardFile, FileTg, FileTab, OnFileTgValueChanged);
		if (initType == FeatureType.CardFile)
		{
			FileTg.isOn = true;
		}
		else
		{
			AttributeTg.isOn = true;
		}
	}

	private void InitTab(FeatureType type, Toggle toggle, GameObject btnGo, UnityAction<bool> onToggleValueChanged)
	{
		if (FeatureUnlockManager.FeatureLocked(type))
		{
			HotBehaviour.DestroyImmediate(toggle);
			Button button = btnGo.AcquireComponent<Button>();
			button.transition = Selectable.Transition.None;
			button.onClick.AddListener(() =>
			{
				OnLockedTip(type);
			});
			btnGo.transform.Find("Lock").gameObject.SetActive(value: true);
		}
		else if (type == FeatureType.CardKit)
		{
			bool active = _curCard.Elite < 1;
			KitLockBtn.SetActive(active);
			btnGo.transform.Find("Lock").gameObject.SetActive(active);
			toggle.onValueChanged.AddListener(onToggleValueChanged);
		}
		else
		{
			toggle.onValueChanged.AddListener(onToggleValueChanged);
		}
	}

	private void OnLockedTip(FeatureType type)
	{
		FeatureUnlockManager.FeatureLocked(type, showTips: true);
	}

	private void CheckFirstOpenFeature()
	{
	}

	private void OnAttributeTgValueChange(bool isOn)
	{
		SwitchToggleUI(AttributeTab, isOn);
		if (isOn)
		{
			if (_cardAttributePanel != null && _cardAttributePanel.gameObject.activeSelf)
			{
				return;
			}
			_curFeature = FeatureType.CardAttribute;
			if (_cardAttributePanel == null)
			{
				_cardAttributePanel = CardAttributePanelCtrl.GetPanel(PanelsAnchor);
				_cardAttributePanel.Show(_curCard, OnStartView, OnShowLeftPanel, () =>
				{
					RefreshRoleImg(RoleImgType.Armoured, changeCardOrSkin: true);
				});
				CheckFirstOpenFeature();
			}
			else
			{
				_cardAttributePanel.gameObject.SetActive(value: true);
			}
			OnChangeBG();
			RefreshRoleImg(RoleImgType.Armoured);
		}
		else if (!isOn && _cardAttributePanel != null && _cardAttributePanel.gameObject.activeSelf)
		{
			_cardAttributePanel.gameObject.SetActive(value: false);
		}
	}

	private void OnSkillTgValueChanged(bool isOn)
	{
		SwitchToggleUI(SkillTab, isOn);
		if (isOn)
		{
			if (_cardSkillPanel != null && _cardSkillPanel.gameObject.activeSelf)
			{
				return;
			}
			_curFeature = FeatureType.CardSkill;
			if (_cardSkillPanel == null)
			{
				_cardSkillPanel = CardSkillPanelCtrl.GetPanel(PanelsAnchor);
				_cardSkillPanel.Show(_curCard, OnShowLeftPanel);
				if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.CardSkill) && FeatureUnlockManager.FinishFeatureGuide(FeatureType.CardSkill))
				{
					FeatureUnlockManager.ShowGuideDictionary(FeatureType.CardSkill);
				}
			}
			else
			{
				_cardSkillPanel.gameObject.SetActive(value: true);
			}
			OnChangeBG();
			RefreshRoleImg(RoleImgType.Armoured);
		}
		else if (!isOn && _cardSkillPanel != null && _cardSkillPanel.gameObject.activeSelf)
		{
			_cardSkillPanel.gameObject.SetActive(value: false);
		}
	}

	private void OnPotenTgValueChanged(bool isOn)
	{
		SwitchToggleUI(PotenTab, isOn);
		if (isOn)
		{
			_curFeature = FeatureType.CardPoten;
			CheckFirstOpenFeature();
		}
		if (isOn)
		{
			if (!(_cardPotenPanel != null) || !_cardPotenPanel.gameObject.activeSelf)
			{
				_curFeature = FeatureType.CardPoten;
				if (_cardPotenPanel == null)
				{
					_cardPotenPanel = CardPotenPanelCtrl.GetPanel(PanelsAnchor);
					_cardPotenPanel.Show(_curCard, OnShowLeftPanel);
				}
				else
				{
					_cardPotenPanel.gameObject.SetActive(value: true);
				}
				OnChangeBG(BgType.Poten);
				RefreshRoleImg(RoleImgType.None);
			}
		}
		else if (!isOn && _cardPotenPanel != null && _cardPotenPanel.gameObject.activeSelf)
		{
			_cardPotenPanel.gameObject.SetActive(value: false);
		}
	}

	private void OnKitTgValueChanged(bool isOn)
	{
		SwitchToggleUI(KitTab, isOn);
		if (isOn)
		{
			if (!(_cardKitPanel != null) || !_cardKitPanel.gameObject.activeSelf)
			{
				_isViewing = true;
				_curFeature = FeatureType.CardAttribute;
				if (_cardKitPanel == null)
				{
					_cardKitPanel = CardKitPanel.GetPanel(PanelsAnchor);
					_cardKitPanel.Show(_curCard, OnShowLeftPanel, OnChangeReturnAndDrag);
				}
				else
				{
					_cardKitPanel.gameObject.SetActive(value: true);
				}
				OnChangeBG(BgType.Kit);
				RefreshRoleImg(RoleImgType.None);
			}
		}
		else if (!isOn && _cardKitPanel != null && _cardKitPanel.gameObject.activeSelf)
		{
			_cardKitPanel.gameObject.SetActive(value: false);
			_isViewing = false;
		}
	}

	private void OnFileTgValueChanged(bool isOn)
	{
		SwitchToggleUI(FileTab, isOn);
		if (isOn)
		{
			if (_cardFilePanel != null && _cardFilePanel.gameObject.activeSelf)
			{
				return;
			}
			_curFeature = FeatureType.CardAttribute;
			if (_cardFilePanel == null)
			{
				_cardFilePanel = CardFileDialogCtrl.GetDialog(PanelsAnchor, _curCard.CardId, _cardIdList, _curSelectIndex, (int backId) =>
				{
					CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(backId);
					_curSelectIndex = _cardIdList.IndexOf(backId);
				});
			}
			else
			{
				_cardFilePanel.gameObject.SetActive(value: true);
			}
			OnChangeBG();
			RefreshRoleImg(RoleImgType.Common);
		}
		else if (!isOn && _cardFilePanel != null && _cardFilePanel.gameObject.activeSelf)
		{
			_cardFilePanel.gameObject.SetActive(value: false);
		}
	}

	private void OnChangeBG(BgType bgType = BgType.Common)
	{
		string empty = string.Empty;
		WMResourcesHelper.LoadTextureToRawImage(BG, bgType switch
		{
			BgType.Poten => "Textures/CardPoten/ui-rwzl-qn-bg.png", 
			BgType.Kit => "Textures/CardKit/ui-rwsx-tj-bj.png", 
			_ => "Textures/CardAttribute/ui-rwzl-bj.png", 
		});
	}

	private void SwitchToggleUI(GameObject toggle, bool isOn)
	{
		toggle.transform.GetChild(1).gameObject.SetActive(isOn);
	}

	private void OnEnable()
	{
		ClientCache.GetCardDataContainer().OnOneCardRefreshed += OnCardRefreshed;
		WMSceneManager.onEventSceneCreated += JumpToGroup;
	}

	private void OnDisable()
	{
		ClientCache.GetCardDataContainer().OnOneCardRefreshed -= OnCardRefreshed;
		WMSceneManager.onEventSceneCreated -= JumpToGroup;
	}

	private void OnCardRefreshed(int id, object obj)
	{
		if (_curCard != null && _curCard.CardId == id)
		{
			_curCard = obj as CardBaseModel;
			RefreshUIAndPanels();
			RefreshRedPoint();
		}
	}

	private void OnCardChanged(int cardId)
	{
		Dictionary<string, object> dictionary = sceneData.objParam as Dictionary<string, object>;
		dictionary.set_Item("selectIndex", (object)_curSelectIndex);
		_curCard = CardManager.Inst.GetCardByCardId(cardId);
		RefreshUIAndPanels();
		RefreshRedPoint();
	}

	private void RefreshUIAndPanels()
	{
		RefreshUI();
		RefreshRoleImg(_roleImgType, changeCardOrSkin: true);
		if ((object)_cardAttributePanel != null)
		{
			_cardAttributePanel.RefreshModel(_curCard);
		}
		if ((object)_cardPotenPanel != null)
		{
			_cardPotenPanel.RefreshModel(_curCard);
		}
		if ((object)_cardSkillPanel != null)
		{
			_cardSkillPanel.RefreshModel(_curCard);
		}
		if ((object)_cardFilePanel != null)
		{
			_cardFilePanel.RefreshModel(_curCard);
		}
		if ((object)_cardKitPanel != null)
		{
			_cardKitPanel.RefreshModel(_curCard);
		}
		bool active = _curCard.Elite < 1;
		KitLockBtn.SetActive(active);
		KitTab.transform.Find("Lock").gameObject.SetActive(active);
	}

	public void RefreshRedPoint(bool isFirst = false)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("cardId", (object)_curCard.CardId);
		RpcClient.inst.RpcWait("main.logic_card.on_getCardRedPoint", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			bool flag = bool.Parse(dictionary2.get_Item("potenUp").ToString());
			bool flag2 = bool.Parse(dictionary2.get_Item("eliteUp").ToString());
			bool flag3 = bool.Parse(dictionary2.get_Item("skillUp").ToString());
			PotenRedPoint.SetActive(flag && !FeatureUnlockManager.FeatureLocked(FeatureType.CardPoten));
			AttriRedPoint.SetActive(flag2 && !FeatureUnlockManager.FeatureLocked(FeatureType.CardElite));
			SkillRedPoint.SetActive(flag3 && !FeatureUnlockManager.FeatureLocked(FeatureType.CardSkill));
			if ((object)_cardAttributePanel != null)
			{
				_cardAttributePanel.RefreshRedPoint(flag2 && !FeatureUnlockManager.FeatureLocked(FeatureType.CardElite));
			}
			if (isFirst)
			{
				int num = 0;
				if (flag)
				{
					num++;
				}
				if (flag2)
				{
					num++;
				}
				if (flag3)
				{
					num++;
				}
				Cookie.SetPrivate("cardRedPoint_" + _curCard.CardId, num.ToString());
			}
		}, (string ex) =>
		{
			Debug.LogError(ex.ToString());
			AlertManager.Show(ex.ToString());
		});
	}

	private void RefreshRoleImg(RoleImgType roleImgType, bool changeCardOrSkin = false)
	{
		if (_roleImgType == roleImgType && !changeCardOrSkin)
		{
			return;
		}
		_roleImgType = roleImgType;
		RoleImage.DOFade(0f, 0f);
		if (roleImgType == RoleImgType.None)
		{
			return;
		}
		SwitchToggle(isOpen: false);
		_canManualScale = false;
		if (roleImgType == RoleImgType.Armoured)
		{
			_originRolePos = new Vector2(_curCard.SkinInfo.PaintingPosSJ.x, _curCard.SkinInfo.PaintingPosSJ.y);
			_originRoleScale = _curCard.SkinInfo.PaintingScaleSJ;
			_minScale = _curCard.SkinInfo.PaintingScaleMinSJ;
			_maxScale = _curCard.SkinInfo.PaintingScaleMaxSJ;
			_curScale = _originRoleScale.x;
		}
		string path = ((roleImgType != RoleImgType.Armoured) ? (RawImageLoader.CardPaint + "/" + _curCard.CardId + "/" + _curCard.SkinInfo.PaintingNormal) : (RawImageLoader.Card + "/" + _curCard.CardId + "/" + _curCard.SkinInfo.PaintingBasic)) + ".png";
		WMResourcesHelper.LoadTextureToRawImage(RoleImage, path, (Texture tex) =>
		{
			RoleImage.SetNativeSize();
			RoleImage.transform.localScale = ((roleImgType != RoleImgType.Armoured) ? _curCard.SkinInfo.PaintingScaleDa : _originRoleScale);
			RoleDragRectTrans.localPosition = ((roleImgType != RoleImgType.Armoured) ? _curCard.SkinInfo.PaintingPosDa : _originRolePos);
			RoleImage.DOFade(1f, 0.2f).OnComplete(() =>
			{
				SwitchToggle(isOpen: true);
			}).SetEase(Ease.InOutQuad)
				.SetDelay(0.2f);
			if (roleImgType == RoleImgType.Armoured)
			{
				JudgeDragRoleRange();
				_canManualScale = true;
			}
		});
	}

	private void JudgeDragRoleRange()
	{
		float num = RoleImage.rectTransform.sizeDelta.x * _curScale;
		float num2 = RoleImage.rectTransform.sizeDelta.y * _curScale;
		float num3 = (_dragRangeTimes + 1f) * (float)Screen.width - num;
		num3 = ((!(num3 >= num)) ? num : num3);
		float num4 = (_dragRangeTimes + 1f) * (float)Screen.height - num2;
		num4 = ((!(num4 >= num2)) ? num2 : num4);
		RoleDragRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num3);
		RoleDragRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num4);
	}

	public override void Update()
	{
		if (_isViewing && _canManualScale && ((Input.GetAxis("Mouse ScrollWheel") > 0f && _curScale < _maxScale) || (Input.GetAxis("Mouse ScrollWheel") < 0f && _curScale > _minScale)))
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			float value = _curScale + axis * _scrollScaleSpeed;
			value = Mathf.Clamp(value, _minScale, _maxScale);
			RoleImage.transform.localScale = new Vector2(value, value);
			_curScale = value;
			JudgeDragRoleRange();
		}
		if (_isViewing && _canManualScale && Input.touchCount > 1)
		{
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			Vector2 position = touch.position;
			Vector2 position2 = touch2.position;
			float num = Vector2.Distance(position, position2);
			if (touch2.phase == TouchPhase.Began)
			{
				_preDis = num;
				RoleScrollRect.enabled = false;
				return;
			}
			if (touch.phase == TouchPhase.Moved || touch2.phase == TouchPhase.Moved)
			{
				float num2 = num - _preDis;
				if ((num2 > 0f && _curScale < _maxScale) || (num2 < 0f && _curScale > _minScale))
				{
					float value2 = _curScale + num2 / (float)Screen.height * _touchScaleSpeed;
					value2 = Mathf.Clamp(value2, _minScale, _maxScale);
					RoleImage.transform.localScale = new Vector2(value2, value2);
					_curScale = value2;
					JudgeDragRoleRange();
				}
				_preDis = num;
			}
			if (touch.phase == TouchPhase.Ended || touch2.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled || touch2.phase == TouchPhase.Canceled)
			{
				_needEnableScrollRectLater = true;
			}
		}
		if (_needEnableScrollRectLater && Input.touchCount < 1)
		{
			RoleScrollRect.enabled = true;
			_needEnableScrollRectLater = false;
		}
	}

	private void OnStartView(bool isViewing)
	{
		_isViewing = isViewing;
		RoleImage.raycastTarget = _isViewing;
		RoleScrollRect.enabled = _isViewing;
		for (int i = 0; i < HideGosWhenView.Length; i++)
		{
			HideGosWhenView[i]?.SetActive(!_isViewing);
		}
		if (!_isViewing)
		{
			RoleDragRectTrans.localPosition = _originRolePos;
			RoleImage.transform.localScale = _originRoleScale;
			_curScale = _originRoleScale.x;
			JudgeDragRoleRange();
		}
	}

	private void OnShowLeftPanel(bool isShow)
	{
		for (int i = 0; i < HideGosWhenShowLeftPanel.Length; i++)
		{
			HideGosWhenShowLeftPanel[i]?.SetActive(!isShow);
		}
	}

	private void OnChangeReturnAndDrag(bool isChange)
	{
		_isReturn = isChange;
	}

	private void OnBeginDrag(PointerEventData eventData)
	{
		if (!_isViewing)
		{
			_dragStartX = eventData.position.x;
		}
	}

	private void OnEndDrag(PointerEventData eventData)
	{
		if (_isViewing || !(Mathf.Abs(eventData.delta.x) >= Mathf.Abs(eventData.delta.y)))
		{
			return;
		}
		if (eventData.position.x > _dragStartX)
		{
			if (_curSelectIndex == 0)
			{
				_curSelectIndex = _cardIdList.Count;
			}
			_curSelectIndex = (_curSelectIndex - 1) % _cardIdList.Count;
			int cardId = _cardIdList.get_Item(_curSelectIndex);
			OnCardChanged(cardId);
		}
		else
		{
			_curSelectIndex = (_curSelectIndex + 1) % _cardIdList.Count;
			int cardId2 = _cardIdList.get_Item(_curSelectIndex);
			OnCardChanged(cardId2);
		}
	}

	public void OnClickReturn()
	{
		if (_isReturn)
		{
			_cardKitPanel.ReturnMosaic();
			OnChangeReturnAndDrag(isChange: false);
		}
		else
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.ReturnScene();
		}
	}

	private void JumpToGroup(WMBaseScene lastScene, WMBaseScene currentScene)
	{
		if (_isGroupJump)
		{
			CardGroupV3Ctrl.Show(_curMapData, _mapRecordInfo, null, isFromMapEditor: false);
		}
	}

	public void OnClickReturnMainscene()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.MainScene);
	}

	public void OnClickGuideBtn()
	{
		FeatureUnlockManager.ShowGuideDictionary(_curFeature);
	}

	public void SwitchToggle(bool isOpen)
	{
		Toggle[] toggleList = ToggleList;
		foreach (Toggle toggle in toggleList)
		{
			if (toggle != null)
			{
				toggle.interactable = isOpen;
			}
		}
	}

	public void OnClickModifyPos()
	{
		string key = TestSettingBase.GetKey(_curCard.CardId, _curCard.SkinId);
		string posKeyStr = ((_roleImgType != RoleImgType.Armoured) ? "painting_pos_da" : "painting_pos_sj");
		string scaleKeyStr = ((_roleImgType != RoleImgType.Armoured) ? "painting_scale_da" : "painting_scale_sj");
		if (GameCtrl.IsTestModel())
		{
			TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
			testSettingBase.Show(transform, RoleDragRectTrans, RoleImage.GetComponent<RectTransform>(), key, posKeyStr, scaleKeyStr);
		}
	}

	public void OnClickKitLock()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("2010"));
	}
}

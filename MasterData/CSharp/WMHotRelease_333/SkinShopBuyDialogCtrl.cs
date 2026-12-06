using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkinShopBuyDialogCtrl : WMBaseDialog
{
	public GameObject btnSkinPosModify;

	public RawImage MechaPainting;

	public ScrollRect RoleScrollRect;

	public RectTransform RoleDragRectTrans;

	public GameObject Spine;

	public Text SkinName;

	public TextMeshProUGUI SkinDesc;

	public GameObject SkinGroup;

	public Text BuyTips;

	public GameObject[] CanHideGos;

	public GameObject BuyBtn;

	public GameObject HadBuyBtn;

	public WMScrollViewExtras ScrollViewExtras;

	public CanvasGroup ScrollHide;

	public CanvasGroup Left;

	public GameObject SkinMessgae;

	public Text CardName;

	public Text RemainingDays;

	public GameObject ArmouredSwitch;

	public GameObject ActiveSwitch;

	public GameObject NoLv2d;

	public GameObject[] CanTwoBuyShowObj;

	public GameObject[] CanOneBuyShowObj;

	public GameObject[] HaveBuyShowObj;

	public Text OneWayPrice;

	public Image OneWayTokenImg;

	public Text RMBPrize;

	public Image RMBPrizeBase;

	public TextMeshProUGUI RMBOriginPrize;

	public Text TokenPrize;

	public Image TokenPrizeBase;

	public Image TokenImg;

	public Text GlbCountTxt;

	public Text XydCountTxt;

	public Text FwzCountTxt;

	private SkinShopDialogCtrl _skinShopDialogCtrl;

	private Transform _spineHero;

	private CardBaseModel _cardModel;

	private ShopSkinInfo _shopSkininfo;

	private SkinInfo _skinInfo;

	private List<ShopSkinInfo> _skinList;

	private List<SkinBuyItemCtrl> _skinBuyItemList = new List<SkinBuyItemCtrl>();

	private int _chooseIndex;

	private Vector2 _originRolePos;

	private Vector2 _originRoleScale;

	private float _scrollScaleSpeed = 1f;

	private float _touchScaleSpeed = 1f;

	private float _dragRangeTimes = 1.5f;

	private float _minScale;

	private float _maxScale;

	private bool _canManualScale;

	private float _curScale;

	private float _preDis;

	private bool _needEnableScrollRectLater;

	private bool _isSelcetArmoured = true;

	private bool _isActive;

	private GameObject[] _switchChildGOsArmoured = new GameObject[4];

	private GameObject[] _switchChildGOsActive = new GameObject[4];

	private ShopGoodBuyType _nowChooseBuyType;

	private bool _isViewing;

	private Color _baseShowColor = new Color(211f / 255f, 96f / 255f, 26f / 255f, 1f);

	private Color _baseHideColor = new Color(211f / 255f, 96f / 255f, 26f / 255f, 0f);

	private Color _textShowColor = new Color(232f / 255f, 228f / 255f, 13f / 15f);

	private Color _textHideColor = new Color(31f / 255f, 30f / 255f, 28f / 255f);

	private Color _originShowColor = new Color(138f / 255f, 63f / 255f, 1f / 15f);

	private Color _originHideColor = new Color(173f / 255f, 173f / 255f, 173f / 255f);

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged += ChangeRes;
		}
		PlayerDataContainer playerDataContainer = ClientCache.GetPlayerDataContainer();
		if (playerDataContainer != null)
		{
			playerDataContainer.OnFWZNumGhanged += OnFWZNumGhanged;
		}
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= ChangeRes;
		}
		PlayerDataContainer playerDataContainer = ClientCache.GetPlayerDataContainer();
		if (playerDataContainer != null)
		{
			playerDataContainer.OnFWZNumGhanged -= OnFWZNumGhanged;
		}
	}

	private void ChangeRes(ResourceModel resModel)
	{
		if (resModel.r_id == 4001)
		{
			GlbCountTxt.text = LogicUtils.ConvertResNumToString(resModel.r_num);
		}
		else if (resModel.r_id == 4002)
		{
			XydCountTxt.text = LogicUtils.ConvertResNumToString(resModel.r_num);
		}
	}

	private void OnFWZNumGhanged()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(4003);
		FwzCountTxt.text = LogicUtils.ConvertResNumToString(resById.r_num);
	}

	public void RefreshCoins()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(4001);
		ResourceModel resById2 = resourceContainer.GetResById(4002);
		ResourceModel resById3 = resourceContainer.GetResById(4003);
		GlbCountTxt.text = LogicUtils.ConvertResNumToString(resById.r_num);
		XydCountTxt.text = LogicUtils.ConvertResNumToString(resById2.r_num);
		FwzCountTxt.text = LogicUtils.ConvertResNumToString(resById3.r_num);
	}

	private void Start()
	{
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			SkinDesc.characterSpacing = 0f;
			SkinDesc.lineSpacing = 0f;
		}
		if (TestSettingBase.isOpen)
		{
			btnSkinPosModify.SetActive(value: true);
		}
	}

	public override void Update()
	{
		if (_isViewing && _canManualScale && ((Input.GetAxis("Mouse ScrollWheel") > 0f && _curScale < _maxScale) || (Input.GetAxis("Mouse ScrollWheel") < 0f && _curScale > _minScale)))
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			float value = _curScale + axis * _scrollScaleSpeed;
			value = Mathf.Clamp(value, _minScale, _maxScale);
			MechaPainting.transform.localScale = new Vector2(value, value);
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
					MechaPainting.transform.localScale = new Vector2(value2, value2);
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

	public static SkinShopBuyDialogCtrl GetDialog()
	{
		SkinShopBuyDialogCtrl skinShopBuyDialogCtrl = LogicUtils.AddChild<SkinShopBuyDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Shop/SkinShop/SkinShopBuyDialog.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(skinShopBuyDialogCtrl.transform);
		return skinShopBuyDialogCtrl;
	}

	public void Show(SkinShopDialogCtrl ctrl, List<ShopSkinInfo> skinList, int chooseIndex)
	{
		_skinShopDialogCtrl = ctrl;
		_skinBuyItemList.Clear();
		_skinList = skinList;
		_chooseIndex = chooseIndex;
		RMBPrizeBase.GetComponent<Toggle>().onValueChanged.AddListener(OnClickRMBPrize);
		TokenPrizeBase.GetComponent<Toggle>().onValueChanged.AddListener(OnClickTokenPrize);
		GetActiveSwichChilds();
		skinList.Sort(ShopSkinInfoSort);
		int num = 0;
		foreach (ShopSkinInfo skin in skinList)
		{
			SkinBuyItemCtrl item = SkinBuyItemCtrl.GetItem(SkinGroup);
			item.Show(skin, num, (int index) =>
			{
				ScrollViewExtras.AutoScrollToIndex(index);
			});
			item.GetComponent<Toggle>().group = SkinGroup.GetComponent<ToggleGroup>();
			_skinBuyItemList.Add(item);
			num++;
		}
		ScrollViewExtras.Init(OnDragStart, OnDragEnd, ChangeRole, (float alpha, Transform Namebase, int index, float distance) =>
		{
			if ((index != 0 || !(distance > 0f)) && (index != _skinBuyItemList.Count - 1 || !(distance < 0f)))
			{
				Left.alpha = alpha;
				ScrollHide.alpha = alpha;
				MechaPainting.transform.GetComponent<CanvasGroup>().alpha = alpha;
			}
		}, ChangeItemScale, chooseIndex);
		SkinInfo skinInfo = CardBaseModel.ChangeSkinInfo(_skinList.get_Item(_chooseIndex).CardId.ToString(), _skinList.get_Item(_chooseIndex).SkinId.ToString());
		if (skinInfo.IsUseLv2D)
		{
			_isSelcetArmoured = false;
			_isActive = true;
			SetActiveSwitchChildsState(_switchChildGOsActive, first: true, second: false, third: false, fourth: true);
			SetActiveSwitchChildsState(_switchChildGOsArmoured, first: false, second: true, third: true, fourth: false);
		}
		else
		{
			_isSelcetArmoured = true;
			_isActive = false;
			SetActiveSwitchChildsState(_switchChildGOsArmoured, first: true, second: false, third: false, fourth: true);
			SetActiveSwitchChildsState(_switchChildGOsActive, first: false, second: true, third: true, fourth: false);
		}
		RefreshUI(_chooseIndex);
		RefreshCoins();
	}

	private int ShopSkinInfoSort(ShopSkinInfo a, ShopSkinInfo b)
	{
		if (a.IsHave && !b.IsHave)
		{
			return 1;
		}
		if (!a.IsHave && b.IsHave)
		{
			return -1;
		}
		return 0;
	}

	private void OnDragStart()
	{
	}

	private void OnDragEnd(int index)
	{
	}

	private void ChangeRole(int index)
	{
		RefreshUI(index);
	}

	private void ChangeItemScale(float alpha, Transform item)
	{
		if ((double)alpha < 0.9)
		{
			item.gameObject.transform.Find("Choose").GetComponent<CanvasGroup>().alpha = 0f;
		}
		else
		{
			item.gameObject.transform.Find("Choose").GetComponent<CanvasGroup>().alpha = alpha;
		}
	}

	public void RefreshUI(int index)
	{
		_chooseIndex = index;
		_shopSkininfo = _skinBuyItemList.get_Item(index).GetShopSkinInfo();
		string[] array = _shopSkininfo.goodsId.Split('.');
		try
		{
			LogPlayerActionType type = (LogPlayerActionType)Enum.Parse(typeof(LogPlayerActionType), "click_skin_" + array[1]);
			NeteaseLog.SendPlayerActionLog(type);
		}
		catch (Exception)
		{
		}
		RefreshPriceShow();
		_cardModel = CardManager.Inst.GetCardByCardId(_skinList.get_Item(_chooseIndex).CardId);
		_skinInfo = CardBaseModel.ChangeSkinInfo(_cardModel.CardId.ToString(), _skinList.get_Item(_chooseIndex).SkinId.ToString());
		ActiveSwitch.SetActive(_skinInfo.IsUseLv2D);
		NoLv2d.SetActive(!_skinInfo.IsUseLv2D);
		RefreshRolePainting();
		SkinName.text = _skinInfo.AidePictureName;
		SkinDesc.text = _skinInfo.AidePictureExplain;
		RemainingDays.text = string.Format(HotBehaviour.LANG("1215"), (int)_skinList.get_Item(_chooseIndex).LastTime / 86400);
		CardName.text = _cardModel.EliteStaticInfo.NumberBasic;
		BuyBtn.SetActive(!_shopSkininfo.IsHave);
		HadBuyBtn.SetActive(_shopSkininfo.IsHave);
		Common.ClearChilds(Spine.transform);
		UnitSpineOnUICtrl.Show(Spine.transform, _skinInfo.BattleModelPath);
	}

	public void RefreshRolePainting()
	{
		int skinId = _skinList.get_Item(_chooseIndex).SkinId;
		DestorySpineGO();
		if (!_isSelcetArmoured)
		{
			if (_isActive && _skinInfo.IsUseLv2D)
			{
				RefreshSpineHero();
				_originRolePos = _skinInfo.SpinePosSY;
				_originRoleScale = _skinInfo.SpineScaleSY;
				_minScale = _skinInfo.PaintingScaleMinSJ;
				_maxScale = _skinInfo.PaintingScaleMaxSJ;
				_curScale = _originRoleScale.x;
				_spineHero.localPosition = _skinInfo.SpinePosSY;
				_spineHero.localScale = _skinInfo.SpineScaleSY;
				CheckContentPos();
				return;
			}
			_originRolePos = _skinInfo.PaintingPosKPF;
			_originRoleScale = _skinInfo.PaintingScaleKPF;
			_minScale = _skinInfo.PaintingScaleMinPf;
			_maxScale = _skinInfo.PaintingScaleMaxPf;
			_curScale = _originRoleScale.x;
			WMResourcesHelper.LoadTextureToRawImage(MechaPainting, RawImageLoader.CardPaint + "/" + _cardModel.CardId + "/" + _skinInfo.PaintingNormal + ".png", (Texture tex) =>
			{
				MechaPainting.SetNativeSize();
				MechaPainting.GetComponent<RectTransform>().anchoredPosition = _originRolePos;
				MechaPainting.transform.localScale = _originRoleScale;
				CheckContentPos();
			});
		}
		else if (_isActive && _skinInfo.IsUseArmouredLv2D)
		{
			RefreshArmouredSpineHero();
			_originRolePos = _skinInfo.PaintingPosSJ;
			_originRoleScale = _skinInfo.PaintingScaleSJ;
			_minScale = _skinInfo.PaintingScaleMinSJ;
			_maxScale = _skinInfo.PaintingScaleMaxSJ;
			_curScale = _originRoleScale.x;
			_spineHero.localPosition = _skinInfo.ArmouredSpinePosSy;
			_spineHero.localScale = _skinInfo.ArmouredSpineScaleSy;
			CheckContentPos();
		}
		else
		{
			_originRolePos = _skinInfo.PaintingPosSJ;
			_originRoleScale = _skinInfo.PaintingScaleSJ;
			_minScale = _skinInfo.PaintingScaleMinSJ;
			_maxScale = _skinInfo.PaintingScaleMaxSJ;
			_curScale = _originRoleScale.x;
			WMResourcesHelper.LoadTextureToRawImage(MechaPainting, RawImageLoader.Card + "/" + _cardModel.CardId + "/" + _skinInfo.PaintingBasic + ".png", (Texture tex) =>
			{
				MechaPainting.SetNativeSize();
				MechaPainting.GetComponent<RectTransform>().anchoredPosition = _originRolePos;
				MechaPainting.transform.localScale = _originRoleScale;
				CheckContentPos();
			});
		}
	}

	public void DestorySpineGO()
	{
		if (_spineHero != null)
		{
			HotBehaviour.Destroy(_spineHero.gameObject);
		}
	}

	public void RefreshSpineHero()
	{
		DestorySpineGO();
		MechaPainting.gameObject.SetActive(value: false);
		_spineHero = LogicUtils.AddGameObjectChild(RoleDragRectTrans, "UISpine/" + _cardModel.CardId + "/" + _skinInfo.SpineNormal, -1, string.Empty).transform;
	}

	public void RefreshArmouredSpineHero()
	{
		DestorySpineGO();
		MechaPainting.gameObject.SetActive(value: false);
		_spineHero = LogicUtils.AddGameObjectChild(RoleDragRectTrans, "UISpine/" + _cardModel.CardId + "/" + _skinInfo.ArmouredSpineNormal, -1, string.Empty).transform;
	}

	public void OnClickBuySkin()
	{
		if (_nowChooseBuyType == ShopGoodBuyType.UseToken)
		{
			if (_shopSkininfo.TokenType == "4003")
			{
				AlertManager.ShowModal(string.Format(HotBehaviour.LANG("1217"), _shopSkininfo.TokenPrice), () =>
				{
					NetBuySkin();
				}, null, string.Empty, string.Empty);
			}
			else if (_shopSkininfo.TokenType == "4002")
			{
				AlertManager.ShowModal(string.Format(HotBehaviour.LANG("1989"), _shopSkininfo.TokenPrice), () =>
				{
					NetBuySkin();
				}, null, string.Empty, string.Empty);
			}
		}
		else if (_nowChooseBuyType == ShopGoodBuyType.UseOrder)
		{
			NetBuySkin();
		}
	}

	private void NetBuySkin()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("goodsId", (object)_shopSkininfo.goodsId);
		dictionary.set_Item("number", (object)1);
		dictionary.set_Item("goodstype", (object)6);
		if (_nowChooseBuyType == ShopGoodBuyType.UseToken)
		{
			ResFinalData data = new ResFinalData();
			RpcClient.inst.RpcWait("main.logic_shop.on_buyGoods", dictionary, (object rst2) =>
			{
				_skinBuyItemList.get_Item(_chooseIndex).ChangeShopSkinInfo();
				_skinBuyItemList.get_Item(_chooseIndex).ShowBuyMask();
				RefreshUI(_chooseIndex);
				Dictionary<string, object> dictionary2 = rst2 as Dictionary<string, object>;
				data.ResList = dictionary2.get_Item("resList") as List<object>;
				CommonResSceneCtrl.inst.ShowAll(data, null, isDrawCard: false);
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
			});
		}
		else
		{
			if (_nowChooseBuyType != ShopGoodBuyType.UseOrder)
			{
				return;
			}
			RpcClient.inst.RpcWait("main.logic_shop.on_buyBefore", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				if (dictionary2.ContainsKey("orderId"))
				{
					IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(_shopSkininfo.goodsId);
					OrderData order = new OrderData
					{
						serverId = LoginBase.inst.lastLoginRst.areaId.ToString(),
						userId = LoginBase.inst.lastLoginRst.uid,
						gameOrderId = dictionary2.get_Item("orderId").ToString(),
						purchaseId = readOnlyDictionary.get_Item("goods_id"),
						title = readOnlyDictionary.get_Item("name"),
						price = readOnlyDictionary.get_Item("real_money_discount_price")
					};
					LoginBase.inst.OrderGoods(order);
				}
			}, (string err) =>
			{
				Debug.LogError("NetBuySkin.OnClick error: " + err.ToString());
				if (err.StartsWith("ANTIADDICTION"))
				{
					AlertManager.ShowAntiAddiction(err.Substring("ANTIADDICTION".Length));
				}
				else
				{
					AlertManager.ShowMini(err);
				}
			});
		}
	}

	public void OnClikShowBtn()
	{
		_curScale = _originRoleScale.x;
		_isViewing = !_isViewing;
		_canManualScale = _isViewing;
		MechaPainting.raycastTarget = _isViewing;
		RoleScrollRect.enabled = _isViewing;
		for (int i = 0; i < CanHideGos.Length; i++)
		{
			CanHideGos[i]?.SetActive(!_isViewing);
		}
		CheckContentPos();
		SkinMessgae.SetActive(_isViewing);
	}

	private void CheckContentPos()
	{
		if (!_isViewing)
		{
			MechaPainting.transform.localScale = _originRoleScale;
			MechaPainting.GetComponent<RectTransform>().anchoredPosition = _originRolePos;
			RoleDragRectTrans.anchoredPosition = new Vector2(0f, 0f);
			_curScale = _originRoleScale.x;
			if (TestSettingBase.isOpen)
			{
				btnSkinPosModify.SetActive(value: true);
			}
		}
		else
		{
			RoleDragRectTrans.localPosition = _originRolePos;
			MechaPainting.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
			if (TestSettingBase.isOpen)
			{
				btnSkinPosModify.SetActive(value: false);
			}
		}
		JudgeDragRoleRange();
	}

	private void JudgeDragRoleRange()
	{
		float num = MechaPainting.rectTransform.sizeDelta.x * _curScale;
		float num2 = MechaPainting.rectTransform.sizeDelta.y * _curScale;
		float size = _dragRangeTimes * (float)Screen.width + num * 0.8f;
		float size2 = _dragRangeTimes * (float)Screen.height + num2 * 0.8f;
		RoleDragRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		RoleDragRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2);
	}

	public void MoveToRightItem()
	{
		if (_chooseIndex + 1 < _skinBuyItemList.Count)
		{
			_chooseIndex++;
			_skinBuyItemList.get_Item(_chooseIndex).GetComponent<Toggle>().isOn = true;
		}
	}

	public void MoveToLeftItem()
	{
		if (_chooseIndex - 1 > -1)
		{
			_chooseIndex--;
			_skinBuyItemList.get_Item(_chooseIndex).GetComponent<Toggle>().isOn = true;
		}
	}

	public void OnClickReturn()
	{
		HideDialog();
		_skinShopDialogCtrl.ReqAndRefreshData();
		_skinShopDialogCtrl.InitUI();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public void OnClickModifyPos()
	{
		string key = TestSettingBase.GetKey(_cardModel.CardId, _skinList.get_Item(_chooseIndex).SkinId);
		if (_isSelcetArmoured)
		{
			bool flag = _spineHero != null;
			string posKeyStr = ((!flag) ? "painting_pos_sj" : "armouredSpine_pos_sy");
			string scaleKeyStr = ((!flag) ? "painting_scale_sj" : "armouredSpine_scale_sy");
			RectTransform rectTransform = ((!flag) ? MechaPainting.rectTransform : _spineHero.GetComponent<RectTransform>());
			if (GameCtrl.IsTestModel())
			{
				TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
				testSettingBase.Show(transform, rectTransform, rectTransform, key, posKeyStr, scaleKeyStr);
			}
		}
		else
		{
			bool flag2 = _spineHero != null;
			string posKeyStr2 = ((!flag2) ? "painting_pos_kpf" : "spine_pos_kpf");
			string scaleKeyStr2 = ((!flag2) ? "painting_scale_kpf" : "spine_scale_kpf");
			RectTransform rectTransform2 = ((!flag2) ? MechaPainting.GetComponent<RectTransform>() : _spineHero.GetComponent<RectTransform>());
			if (GameCtrl.IsTestModel())
			{
				TestSettingBase testSettingBase2 = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
				testSettingBase2.Show(transform, rectTransform2, rectTransform2, key, posKeyStr2, scaleKeyStr2);
			}
		}
	}

	private void GetActiveSwichChilds()
	{
		_switchChildGOsArmoured[0] = ArmouredSwitch.transform.GetChild(0).gameObject;
		_switchChildGOsArmoured[1] = ArmouredSwitch.transform.GetChild(1).gameObject;
		_switchChildGOsArmoured[2] = ArmouredSwitch.transform.GetChild(2).gameObject;
		_switchChildGOsArmoured[3] = ArmouredSwitch.transform.GetChild(3).gameObject;
		_switchChildGOsActive[0] = ActiveSwitch.transform.GetChild(0).gameObject;
		_switchChildGOsActive[1] = ActiveSwitch.transform.GetChild(1).gameObject;
		_switchChildGOsActive[2] = ActiveSwitch.transform.GetChild(2).gameObject;
		_switchChildGOsActive[3] = ActiveSwitch.transform.GetChild(3).gameObject;
	}

	private void SetActiveSwitchChildsState(GameObject[] _activeSwitchChild, bool first, bool second, bool third, bool fourth)
	{
		_activeSwitchChild[0].SetActive(first);
		_activeSwitchChild[1].SetActive(second);
		_activeSwitchChild[2].SetActive(third);
		_activeSwitchChild[3].SetActive(fourth);
	}

	public void SetSkinArmoured()
	{
		_isSelcetArmoured = true;
		RefreshRolePainting();
		SetActiveSwitchChildsState(_switchChildGOsArmoured, first: true, second: false, third: false, fourth: true);
	}

	public void SetSkinArmouredOff()
	{
		_isSelcetArmoured = false;
		RefreshRolePainting();
		SetActiveSwitchChildsState(_switchChildGOsArmoured, first: false, second: true, third: true, fourth: false);
	}

	public void SetSkinActiveOn()
	{
		_isActive = true;
		RefreshRolePainting();
		SetActiveSwitchChildsState(_switchChildGOsActive, first: true, second: false, third: false, fourth: true);
	}

	public void SetSkinActiveOff()
	{
		_isActive = false;
		RefreshRolePainting();
		SetActiveSwitchChildsState(_switchChildGOsActive, first: false, second: true, third: true, fourth: false);
	}

	private void OnClickRMBPrize(bool isOn)
	{
		if (isOn)
		{
			RMBPrizeBase.color = _baseShowColor;
			RMBPrize.color = _textShowColor;
			RMBOriginPrize.color = _originShowColor;
			_nowChooseBuyType = ShopGoodBuyType.UseOrder;
		}
		else
		{
			RMBPrizeBase.color = _baseHideColor;
			RMBPrize.color = _textHideColor;
			RMBOriginPrize.color = _originHideColor;
		}
	}

	private void OnClickTokenPrize(bool isOn)
	{
		if (isOn)
		{
			TokenPrizeBase.color = _baseShowColor;
			TokenPrize.color = _textShowColor;
			_nowChooseBuyType = ShopGoodBuyType.UseToken;
		}
		else
		{
			TokenPrizeBase.color = _baseHideColor;
			TokenPrize.color = _textHideColor;
		}
	}

	private void RefreshPriceShow()
	{
		if (_shopSkininfo.IsHave)
		{
			RefreshPriceBtnShow(isTwo: false, isOne: false, haveBuy: true);
		}
		else if (!string.IsNullOrEmpty(_shopSkininfo.RealMoneyPrice) && !string.IsNullOrEmpty(_shopSkininfo.TokenPrice))
		{
			RefreshPriceBtnShow(isTwo: true, isOne: false, haveBuy: false);
			RMBPrize.text = $"{_shopSkininfo.RealMoneySymbol} {_shopSkininfo.RealMoneyPrice}";
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(_shopSkininfo.goodsId);
			float num = float.Parse(_shopSkininfo.RealMoneyPrice);
			RMBOriginPrize.text = ((int)(num / float.Parse(readOnlyDictionary.get_Item("real_money_discount_price")) * float.Parse(readOnlyDictionary.get_Item("real_money_original_price")))/*cast due to constrained. prefix*/).ToString();
			string text = ShopMainSceneCtrl.CheckNeedTokenImagePath(_shopSkininfo.TokenType);
			if (!string.IsNullOrEmpty(text))
			{
				WMResourcesHelper.LoadSpriteToImage(TokenImg, "ShopScene", text);
				TokenImg.SetNativeSize();
				TokenPrize.text = _shopSkininfo.TokenPrice;
				TokenPrize.rectTransform.sizeDelta = new Vector2(TokenPrize.preferredWidth, TokenPrize.rectTransform.sizeDelta.y);
			}
			RMBPrizeBase.GetComponent<Toggle>().isOn = true;
			_nowChooseBuyType = ShopGoodBuyType.UseOrder;
		}
		else if (!string.IsNullOrEmpty(_shopSkininfo.RealMoneyPrice))
		{
			OneWayTokenImg.gameObject.SetActive(value: false);
			OneWayPrice.text = $"{_shopSkininfo.RealMoneySymbol} {_shopSkininfo.RealMoneyPrice}";
			RefreshPriceBtnShow(isTwo: false, isOne: true, haveBuy: false);
			_nowChooseBuyType = ShopGoodBuyType.UseOrder;
		}
		else if (!string.IsNullOrEmpty(_shopSkininfo.TokenPrice))
		{
			string text2 = ShopMainSceneCtrl.CheckNeedTokenImagePath(_shopSkininfo.TokenType);
			if (!string.IsNullOrEmpty(text2))
			{
				WMResourcesHelper.LoadSpriteToImage(OneWayTokenImg, "ShopScene", text2);
				OneWayTokenImg.SetNativeSize();
				OneWayPrice.text = _shopSkininfo.TokenPrice;
				OneWayPrice.rectTransform.sizeDelta = new Vector2(OneWayPrice.preferredWidth, OneWayPrice.rectTransform.sizeDelta.y);
			}
			RefreshPriceBtnShow(isTwo: false, isOne: true, haveBuy: false);
			_nowChooseBuyType = ShopGoodBuyType.UseToken;
		}
		else
		{
			RefreshPriceBtnShow(isTwo: false, isOne: false, haveBuy: false);
			Debug.LogError("检查皮肤价格显示错误：" + _shopSkininfo.SkinId);
		}
	}

	private void RefreshPriceBtnShow(bool isTwo, bool isOne, bool haveBuy)
	{
		GameObject[] canTwoBuyShowObj = CanTwoBuyShowObj;
		foreach (GameObject gameObject in canTwoBuyShowObj)
		{
			gameObject.SetActive(isTwo);
		}
		GameObject[] canOneBuyShowObj = CanOneBuyShowObj;
		foreach (GameObject gameObject2 in canOneBuyShowObj)
		{
			gameObject2.SetActive(isOne);
		}
		GameObject[] haveBuyShowObj = HaveBuyShowObj;
		foreach (GameObject gameObject3 in haveBuyShowObj)
		{
			gameObject3.SetActive(haveBuy);
		}
	}

	public void OnClickFWZFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4003, FwzCountTxt.transform.parent.position);
	}

	public void OnClickGLBFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4001, GlbCountTxt.transform.parent.position);
	}

	public void OnClickXYDFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4002, XydCountTxt.transform.parent.position);
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardKitPanel : HotBehaviour
{
	public GameObject BoardPanel;

	public Transform BoardHideParent;

	public RawImage MoveUI;

	public RawImage CanAddUI;

	public RawImage NotAddUI;

	public GameObject Lock1;

	public GameObject Lock2;

	public GameObject AttributeMini;

	public Text HpText;

	public Text ArmorText;

	public Text WeaponForceText;

	public Text DefenseText;

	public Text MotorText;

	public GameObject KitStore;

	public Toggle ToggleStar;

	public Toggle ToggleSoldier;

	public Text StarText;

	public Text SoldierText;

	public WMScrollGridGroup ScrollGridGroup;

	public GameObject ContentGrid;

	public GameObject ItemHideParent;

	public ScrollRect ScrollCtrl;

	public GameObject RKitInfoParent;

	public GameObject LKitInfoParent;

	public GameObject EnterMask;

	public GameObject DetailsPanel;

	public GameObject PanelCloseMask;

	public GameObject Content;

	public Text DetailHpText;

	public Text DetailHpFitText;

	public Text DetailArmorText;

	public Text DetailArmorFitText;

	public Text DetailWeaponForceText;

	public Text DetailWeaponForceFitText;

	public Text DetailDefenseText;

	public Text DetailDefenseFitText;

	public Text DetailMotorText;

	public Text DetailMotorFitText;

	public Text DetailDestroyText;

	public Text DetailDestroyFitText;

	public Text DetailFireCtrlText;

	public Text DetailFireCtrlFitText;

	public Text DetailCausalText;

	public Text DetailCausalFitText;

	public Text DetailMoveText;

	public Text DetailFieldOfViewText;

	public Text DetailFieldOfViewFitText;

	public Text ShootWayText;

	public Transform AttackRangeAnchor;

	public GameObject LeftKitInfoPanel;

	public RawImage Icon;

	public Image RarityLine;

	public GameObject LimiteParent;

	public Text LimiteText;

	public Text TypeText;

	public Text KitName;

	public Text KitSkillDesc;

	public Text LimiteCount;

	public KitRangeCtrl RangeCtrl;

	public VerticalLayoutGroup ResFromItemParent;

	public RectTransform ResFromItemParentRect;

	public Text CellsUseCount;

	public Text CellsMaxCount;

	private Queue<KitResItemCtrl> _itemQueue = new Queue<KitResItemCtrl>();

	private CardBaseModel _model;

	private CallBackBool _onShowDetailsPanelCb;

	private CallBackBool _onEnterMosaic;

	private CardWeaponAttackRangeCtrl _attackRangeCtrl;

	private List<KitInfoItem> _kitInfoDic = new List<KitInfoItem>();

	private Dictionary<int, int> _kitCountDic = new Dictionary<int, int>();

	private Dictionary<int, ResourceModel> _allKitDic = new Dictionary<int, ResourceModel>();

	private Dictionary<int, KitData> _kitDatas = new Dictionary<int, KitData>();

	private List<int> _allKitList = new List<int>();

	private List<int> _selectKitList = new List<int>();

	private Dictionary<int, Dictionary<int, int>> _kitCardUse = new Dictionary<int, Dictionary<int, int>>();

	private Dictionary<int, int> _kitUseCount = new Dictionary<int, int>();

	private List<string> _showKitList = new List<string>();

	private Dictionary<string, KitResItemCtrl> _kitResItemDic = new Dictionary<string, KitResItemCtrl>();

	private Color _hideColor;

	private Color _lightColor;

	private Canvas _canvas;

	private int _boardWidth = 5;

	private int _boardHeight = 5;

	private float _cellSize = 111f;

	private Dictionary<Vector2Int, KitCellItem> CellItems = new Dictionary<Vector2Int, KitCellItem>();

	private UIItemPoolComponent<KitBoardItemCtrl> _kitBoardItemPool;

	private UIItemPoolComponent<KitJumpItemCtrl> _kitJumptemPool;

	private Dictionary<string, KitBoardItemCtrl> _cardKitBoardDic = new Dictionary<string, KitBoardItemCtrl>();

	private Dictionary<string, int> _cardKitPos = new Dictionary<string, int>();

	private List<int> _nowSelectIndexs = new List<int>();

	private bool _isChoseUsed = true;

	private string _lastKitString = string.Empty;

	private string _lastBoardPos = string.Empty;

	private KitData _moveData;

	private Vector2Int _beforePos = new Vector2Int(-1, -1);

	private List<KitJumpItemCtrl> _jumpItem = new List<KitJumpItemCtrl>();

	private void Awake()
	{
		_canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
		_kitBoardItemPool = new UIItemPoolComponent<KitBoardItemCtrl>();
		_kitBoardItemPool.Init(CreateBoardItem, HideBoardItem);
		_kitJumptemPool = new UIItemPoolComponent<KitJumpItemCtrl>();
		_kitJumptemPool.Init(CreateJumpItem, HideJumpItem);
		BoardManager.Inst.Clear();
		BoardManager.Inst.CreatBoard(_boardWidth, _boardHeight);
		CreatCells();
	}

	private void OnDestroy()
	{
		_kitBoardItemPool.Clear();
		_kitJumptemPool.Clear();
	}

	private void Start()
	{
		ColorUtility.TryParseHtmlString("#504e4a", out _hideColor);
		ColorUtility.TryParseHtmlString("#faf7ef", out _lightColor);
	}

	private void CreatCells()
	{
		for (int i = 0; i < _boardHeight; i++)
		{
			for (int j = 0; j < _boardWidth; j++)
			{
				Vector2Int vector2Int = new Vector2Int(j, i);
				KitCellItem kitCellItem = KitCellItem.Show(BoardPanel, vector2Int);
				RectTransform component = kitCellItem.GetComponent<RectTransform>();
				float x = (float)j * _cellSize - (float)(_boardWidth - 1) * _cellSize * 0.5f;
				float y = (float)i * _cellSize - (float)(_boardHeight - 1) * _cellSize * 0.5f;
				component.anchoredPosition = new Vector2(x, y);
				CellItems.Add(vector2Int, kitCellItem);
				BoardManager.Inst.AddCell(kitCellItem.GetData(), vector2Int);
			}
		}
	}

	public static CardKitPanel GetPanel(Transform parent)
	{
		return LogicUtils.AddChild<CardKitPanel>(parent, "ScenePrefabs/CardKit/CardKitPanel", -1, string.Empty);
	}

	public void Show(CardBaseModel model, CallBackBool onShowDetailsPanelCb, CallBackBool onEnterMosaic)
	{
		_model = model;
		_onShowDetailsPanelCb = onShowDetailsPanelCb;
		_onEnterMosaic = onEnterMosaic;
		if (_allKitDic.Count == 0)
		{
			Dictionary<int, ResourceModel> allResDic = ClientCache.GetResourceContainer().GetAllResDic();
			_allKitDic.Clear();
			_allKitList.Clear();
			_selectKitList.Clear();
			_kitDatas.Clear();
			foreach (KeyValuePair<int, ResourceModel> item in allResDic)
			{
				if (item.Value.r_type == 13 && !_allKitDic.ContainsKey(item.Value.r_id))
				{
					_allKitDic.set_Item(item.Value.r_id, item.Value);
					_selectKitList.Add(item.Value.r_id);
					_allKitList.Add(item.Value.r_id);
					_kitDatas.Add(item.Value.r_id, new KitData().InitRoleModel(item.Value.r_id));
				}
			}
		}
		_isChoseUsed = true;
		BoardManager.Inst.RefreshBoard(model);
		foreach (KeyValuePair<Vector2Int, KitCellItem> cellItem in CellItems)
		{
			cellItem.Value.ChangeTarget(BoardManager.Inst.CheckCellIsTarget(cellItem.Key));
		}
		_allKitList.Sort(CheckKitStartSort);
		_allKitList.Sort((int kitId1, int kitId2) => CheckKitSort(kitId1, kitId2));
		RefreshUI();
		ScrollGridGroup.Init(ShowItem, HideItem, RefreshItemIndex, RefreshItemPos);
		ToggleStar.onValueChanged.AddListener(ToggleStarChanged);
		ToggleSoldier.onValueChanged.AddListener(ToggleSoldierChanged);
	}

	private void RefreshUI()
	{
		HpText.text = _model.Hp.ToString();
		ArmorText.text = _model.Armor.ToString();
		WeaponForceText.text = _model.WeaponForce.ToString();
		DefenseText.text = _model.Defense.ToString();
		MotorText.text = _model.MotorValue.ToString();
		Lock1.SetActive(_model.Elite < 2);
		Lock2.SetActive(_model.Elite < 3);
		RefreshKitCard();
		_cardKitPos.Clear();
		foreach (KeyValuePair<string, int> kitPo in _model.KitPos)
		{
			_cardKitPos.Add(kitPo.Key, kitPo.Value);
		}
		RefreshCardKit();
		RefreshDetailsPanel();
		RefreshKitInfos();
		if (KitStore.activeSelf)
		{
			RefreshFilter();
		}
		CellsUseCount.text = BoardManager.Inst.GetUsedCellsCount().ToString();
		CellsMaxCount.text = "/" + BoardManager.Inst.GetEmptyCellsCount();
	}

	private void RefreshCardKit()
	{
		foreach (KeyValuePair<string, KitBoardItemCtrl> item in _cardKitBoardDic)
		{
			_kitBoardItemPool.HideObject(item.Value);
		}
		_cardKitBoardDic.Clear();
		foreach (KeyValuePair<string, int> cardKitPo in _cardKitPos)
		{
			string key = cardKitPo.Key;
			int value = cardKitPo.Value;
			KitData kitData = _kitDatas.get_Item(value);
			KitBoardItemCtrl kitBoardItemCtrl = _kitBoardItemPool.GetObject();
			kitBoardItemCtrl.Init(kitData, key, OnClickBoardKitReturn, OnDragCheckShowFromPanel, OnEndDragKitFromPanel);
			kitBoardItemCtrl.transform.SetParent(BoardPanel.transform);
			Vector2Int vector2Int = StringToVectorVector(key);
			Vector2 vector = CellItems.get_Item(vector2Int).transform.localPosition;
			kitBoardItemCtrl.transform.localPosition = vector - kitData.CenterMove;
			kitBoardItemCtrl.gameObject.SetActive(value: true);
			BoardManager.Inst.AddKit(vector2Int, kitData);
			_cardKitBoardDic.Add(key, kitBoardItemCtrl);
		}
	}

	private void ToggleStarChanged(bool isChange)
	{
		StarText.color = ((!isChange) ? _hideColor : _lightColor);
		if (isChange)
		{
			_selectKitList.Sort(CheckKitStartSort);
			RefreshFilter();
		}
	}

	private void ToggleSoldierChanged(bool isChange)
	{
		SoldierText.color = ((!isChange) ? _hideColor : _lightColor);
		if (isChange)
		{
			_selectKitList.Sort(CheckKitSoldierSort);
			RefreshFilter();
		}
	}

	private void RefreshDetailsPanel()
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(_model.CardId);
		CardBonusManager inst = CardBonusManager.Inst;
		CardEliteStaticInfo eliteStaticInfo = _model.EliteStaticInfo;
		int level = _model.Level;
		int cardId = _model.CardId;
		int num = CardFormulaManager.Calc_Hp(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Hp), 0);
		int num2 = CardFormulaManager.Calc_Hp(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Hp), inst.GetFitBonusPrecentage(cardId, AttributeType.Hp));
		DetailHpText.text = num.ToString();
		DetailHpFitText.text = "+" + (_model.Hp - num2);
		int num3 = CardFormulaManager.Calc_Armor(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Armor), 0);
		int num4 = CardFormulaManager.Calc_Armor(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Armor), inst.GetFitBonusPrecentage(cardId, AttributeType.Armor));
		DetailArmorText.text = num3.ToString();
		DetailArmorFitText.text = "+" + (_model.Armor - num4);
		int num5 = CardFormulaManager.Calc_MainWeaponForce(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.WeaponForce), 0);
		int num6 = CardFormulaManager.Calc_MainWeaponForce(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.WeaponForce), inst.GetFitBonusPrecentage(cardId, AttributeType.WeaponForce));
		DetailWeaponForceText.text = num5.ToString();
		DetailWeaponForceFitText.text = "+" + (_model.WeaponForce - num6);
		int num7 = CardFormulaManager.Calc_Defense(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Defense), 0);
		int num8 = CardFormulaManager.Calc_Defense(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Defense), inst.GetFitBonusPrecentage(cardId, AttributeType.Defense));
		DetailDefenseText.text = num7.ToString();
		DetailDefenseFitText.text = "+" + (_model.Defense - num8);
		int num9 = CardFormulaManager.Calc_MotorValue(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.MotorValue), 0);
		int num10 = CardFormulaManager.Calc_MotorValue(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.MotorValue), inst.GetFitBonusPrecentage(cardId, AttributeType.MotorValue));
		DetailMotorText.text = num9.ToString();
		DetailMotorFitText.text = "+" + (_model.MotorValue - num10);
		int num11 = CardFormulaManager.Calc_Destroy(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Destroy));
		DetailDestroyText.text = num11.ToString();
		DetailDestroyFitText.text = "+" + (_model.Destroy - num11);
		int num12 = CardFormulaManager.Calc_FireCtrl(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.FireCtrl), 0);
		int num13 = CardFormulaManager.Calc_FireCtrl(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.FireCtrl), inst.GetFitBonusPrecentage(cardId, AttributeType.FireCtrl));
		DetailFireCtrlText.text = num12.ToString();
		DetailFireCtrlFitText.text = "+" + (_model.FireCtrl - num13);
		int num14 = CardFormulaManager.Calc_Causal(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Causal), 0);
		int num15 = CardFormulaManager.Calc_Causal(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Causal), inst.GetFitBonusPrecentage(cardId, AttributeType.Causal));
		DetailCausalText.text = num14.ToString();
		DetailCausalFitText.text = "+" + (_model.CausalAmend - num15);
		DetailMoveText.text = eliteStaticInfo.MoveValue.ToString();
		DetailFieldOfViewText.text = readOnlyDictionary.get_Item("field_of_view");
		DetailFieldOfViewFitText.text = "+" + (_model.FieldOfView - int.Parse(readOnlyDictionary.get_Item("field_of_view")));
		ShootWayText.text = ((eliteStaticInfo.MainWeapon.WeaponShootWay != WeaponShootWay.Line) ? HotBehaviour.LANG("349") : HotBehaviour.LANG("348"));
		if (_attackRangeCtrl == null)
		{
			_attackRangeCtrl = CardWeaponAttackRangeCtrl.Get(AttackRangeAnchor);
		}
		_attackRangeCtrl.Show(_model);
	}

	public void OnClickOpenFilter()
	{
		CardKitFilter cardKitFilter = CardKitFilter.Show();
		cardKitFilter.InitFilterNode(_allKitList, _kitDatas, _nowSelectIndexs, OnFilterFinish);
	}

	private void OnFilterFinish(object rst)
	{
		Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
		List<int> list = dictionary.get_Item("kitList") as List<int>;
		_nowSelectIndexs = dictionary.get_Item("sortIndexList") as List<int>;
		bool flag = bool.Parse(dictionary.get_Item("isChoseType").ToString());
		_isChoseUsed = bool.Parse(dictionary.get_Item("_isChoseUsed").ToString());
		_selectKitList.Clear();
		if (list.Count == 0 && !flag)
		{
			_selectKitList.AddRange(_allKitList);
		}
		else
		{
			_selectKitList.AddRange(list);
		}
		RefreshFilter();
	}

	private void RefreshKitInfos()
	{
		Common.ClearChilds(RKitInfoParent.transform);
		_kitInfoDic.Clear();
		_kitCountDic.Clear();
		foreach (KeyValuePair<string, int> kitPo in _model.KitPos)
		{
			KitInfoItem kitInfoItem = KitInfoItem.Show(RKitInfoParent);
			kitInfoItem.Init(kitPo.Value);
			_kitInfoDic.Add(kitInfoItem);
			if (!_kitCountDic.ContainsKey(kitPo.Value))
			{
				_kitCountDic.Add(kitPo.Value, 0);
			}
			_kitCountDic.get_Item(kitPo.Value)++;
		}
	}

	public void OnClickBoardKitReturn(string pos, int kitId)
	{
		string text = kitId + "-" + _model.CardId;
		if (text == _lastKitString && !string.IsNullOrEmpty(_lastBoardPos) && _lastBoardPos != pos)
		{
			_cardKitBoardDic.get_Item(_lastBoardPos).HideSelectLight();
			_lastBoardPos = pos;
			_cardKitBoardDic.get_Item(pos).HideSelectLight(isShow: true);
			return;
		}
		_lastBoardPos = pos;
		if (_kitResItemDic.ContainsKey(text))
		{
			_kitResItemDic.get_Item(text).HideSelectLight(isShow: true);
		}
		ShowKitInfo(text);
	}

	public void OnClickResKitReturn(string kitStringId)
	{
		string[] array = kitStringId.Split('-');
		if (array.Length <= 1)
		{
			ShowKitInfo(kitStringId);
			return;
		}
		int num = int.Parse(array[0]);
		int num2 = int.Parse(array[1]);
		if (num2 != _model.CardId)
		{
			ShowKitInfo(kitStringId);
			return;
		}
		foreach (KeyValuePair<string, int> cardKitPo in _cardKitPos)
		{
			if (num == cardKitPo.Value)
			{
				_cardKitBoardDic.get_Item(cardKitPo.Key).HideSelectLight(isShow: true);
			}
		}
		ShowKitInfo(kitStringId);
	}

	public void ShowKitInfo(string kitStringId)
	{
		if (_kitResItemDic.ContainsKey(_lastKitString))
		{
			_kitResItemDic.get_Item(_lastKitString).HideSelectLight();
		}
		if (_lastKitString != string.Empty)
		{
			string[] array = _lastKitString.Split('-');
			if (array.Length == 2)
			{
				int num = int.Parse(array[0]);
				int num2 = int.Parse(array[1]);
				if (num2 == _model.CardId)
				{
					foreach (KeyValuePair<string, int> cardKitPo in _cardKitPos)
					{
						if (num == cardKitPo.Value)
						{
							_cardKitBoardDic.get_Item(cardKitPo.Key).HideSelectLight();
						}
					}
				}
			}
		}
		if (_lastKitString == kitStringId)
		{
			Content.SetActive(value: true);
			LeftKitInfoPanel.SetActive(value: false);
			_lastKitString = string.Empty;
			_lastBoardPos = string.Empty;
			return;
		}
		string[] array2 = kitStringId.Split('-');
		_lastKitString = kitStringId;
		int key = int.Parse(array2[0]);
		KitData kitData = _kitDatas.get_Item(key);
		Content.SetActive(value: false);
		LeftKitInfoPanel.SetActive(value: true);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicKitConfig.get_Item(key);
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicResInfo.get_Item(key);
		WMResourcesHelper.LoadTextureToRawImage(Icon, "Textures/ResTexture/Res188/" + readOnlyDictionary2.get_Item("img") + ".png", (Texture tex) =>
		{
			Icon.SetNativeSize();
		});
		LimiteParent.SetActive(value: true);
		LimiteText.text = string.Empty;
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("fit_army_type")))
		{
			LimiteText.text = Define.GetArmyTypeName((ArmyType)int.Parse(readOnlyDictionary.get_Item("fit_army_type")));
		}
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("fit_army_specify")))
		{
			LimiteText.text = Define.GetSpecifyName((ArmySpecify)int.Parse(readOnlyDictionary.get_Item("fit_army_specify")));
		}
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("fit_army_soldier")))
		{
			LimiteText.text += Define.GetArmySoldierName((ArmySoldier)int.Parse(readOnlyDictionary.get_Item("fit_army_soldier")));
		}
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("fit_card")))
		{
			LimiteText.text = LogicCache.DicCardEliteConfig.get_Item(int.Parse(readOnlyDictionary.get_Item("fit_card"))).get_Item(0).get_Item("number_basic");
		}
		if (string.IsNullOrEmpty(LimiteText.text))
		{
			LimiteParent.SetActive(value: false);
		}
		KitName.text = readOnlyDictionary.get_Item("name");
		TypeText.text = Define.GetKitTypeNameLong(kitData.Type);
		KitSkillDesc.text = readOnlyDictionary.get_Item("desc");
		LimiteCount.text = "<color=#a9dc21>" + ((!_kitCountDic.ContainsKey(key)) ? "0" : _kitCountDic.get_Item(key).ToString()) + "</color>/" + readOnlyDictionary.get_Item("limit_count");
		RangeCtrl.Show(kitData);
		LogicUtils.RefreshRarityLineColor(RarityLine, LogicCache.DicResInfo.get_Item(key).get_Item("rarity"));
		ShowResFrom(kitData.KitId);
	}

	public void OnClickDetailsBtn()
	{
		DetailsPanel.SetActive(!DetailsPanel.activeSelf);
		if (_onShowDetailsPanelCb != null)
		{
			_onShowDetailsPanelCb(DetailsPanel.activeSelf);
		}
		PanelCloseMask.SetActive(DetailsPanel.activeSelf);
	}

	public void OnClickMosaic()
	{
		DetailsPanel.SetActive(value: true);
		EnterMask.SetActive(value: false);
		if (_onShowDetailsPanelCb != null)
		{
			_onShowDetailsPanelCb(value: true);
		}
		AttributeMini.SetActive(value: false);
		KitStore.SetActive(value: true);
		ToggleStar.isOn = true;
		RefreshFilter();
		foreach (KeyValuePair<string, KitBoardItemCtrl> item in _cardKitBoardDic)
		{
			item.Value.ChangeMove(_isChange: true);
		}
		if (_onEnterMosaic != null)
		{
			_onEnterMosaic(value: true);
		}
	}

	public void ReturnMosaic()
	{
		if (_kitResItemDic.ContainsKey(_lastKitString))
		{
			_kitResItemDic.get_Item(_lastKitString).HideSelectLight();
		}
		_lastKitString = string.Empty;
		_lastBoardPos = string.Empty;
		Content.SetActive(value: true);
		LeftKitInfoPanel.SetActive(value: false);
		DetailsPanel.SetActive(value: false);
		EnterMask.SetActive(value: true);
		if (_onShowDetailsPanelCb != null)
		{
			_onShowDetailsPanelCb(value: false);
		}
		AttributeMini.SetActive(value: true);
		KitStore.SetActive(value: false);
		foreach (KeyValuePair<string, KitBoardItemCtrl> item in _cardKitBoardDic)
		{
			item.Value.ChangeMove(_isChange: false);
			item.Value.HideSelectLight();
		}
	}

	public Transform ShowMoveUI(int kitId)
	{
		_moveData = _kitDatas.get_Item(kitId);
		LogicUtils.LoadTextureToRawImageSync(MoveUI, _moveData.IconPath);
		MoveUI.SetNativeSize();
		LogicUtils.LoadTextureToRawImageSync(CanAddUI, _moveData.IconPath);
		CanAddUI.SetNativeSize();
		LogicUtils.LoadTextureToRawImageSync(NotAddUI, _moveData.IconPath);
		NotAddUI.SetNativeSize();
		MoveUI.transform.SetParent(BoardPanel.transform);
		ChangeAllBoardKitRaycast(isChange: false, string.Empty);
		return MoveUI.transform;
	}

	private void OnDragCheckShow(int x, int y)
	{
		Vector2Int vector2Int = new Vector2Int(x, y);
		if (!(vector2Int == _beforePos))
		{
			_beforePos = vector2Int;
			int num = 0;
			if (_kitCardUse.ContainsKey(_moveData.KitId) && _kitCardUse.get_Item(_moveData.KitId).ContainsKey(_model.CardId))
			{
				num = _kitCardUse.get_Item(_moveData.KitId).get_Item(_model.CardId);
			}
			if (BoardManager.Inst.CanAddKit(_beforePos, _moveData) && num < _moveData.LimitCount)
			{
				NotAddUI.transform.SetParent(BoardHideParent);
				CanAddUI.transform.SetParent(BoardPanel.transform);
				Vector2 vector = CellItems.get_Item(_beforePos).transform.localPosition;
				CanAddUI.transform.localPosition = vector - _moveData.CenterMove;
			}
			else
			{
				CanAddUI.transform.SetParent(BoardHideParent);
				NotAddUI.transform.SetParent(BoardPanel.transform);
				Vector2 vector2 = CellItems.get_Item(_beforePos).transform.localPosition;
				NotAddUI.transform.localPosition = vector2 - _moveData.CenterMove;
			}
		}
	}

	private void OnEndDragKit(string kitStringIdPos)
	{
		MoveUI.transform.SetParent(BoardHideParent);
		_beforePos = new Vector2Int(-1, -1);
		CanAddUI.transform.SetParent(BoardHideParent);
		NotAddUI.transform.SetParent(BoardHideParent);
		ChangeAllBoardKitRaycast(isChange: true, string.Empty);
		if (string.IsNullOrEmpty(kitStringIdPos))
		{
			return;
		}
		string[] array = kitStringIdPos.Split(';');
		string text = array[0];
		string pos = array[1];
		if (_cardKitPos.ContainsKey(pos))
		{
			return;
		}
		int num = 0;
		if (_kitCardUse.ContainsKey(_moveData.KitId) && _kitCardUse.get_Item(_moveData.KitId).ContainsKey(_model.CardId))
		{
			num = _kitCardUse.get_Item(_moveData.KitId).get_Item(_model.CardId);
		}
		if (num >= _moveData.LimitCount)
		{
			return;
		}
		PlayLoadSound(load: true);
		BoardManager.Inst.AddKit(StringToVectorVector(pos), _moveData);
		_cardKitPos.Add(pos, _moveData.KitId);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("cardId", (object)_model.CardId);
		dictionary.set_Item("posDic", (object)_cardKitPos);
		RpcClient.inst.RpcWait("main.logic_card.on_refreshCardKit", dictionary, (object rst) =>
		{
			RefreshUI();
			foreach (KeyValuePair<string, KitBoardItemCtrl> item in _cardKitBoardDic)
			{
				item.Value.ChangeMove(_isChange: true);
				if (pos == item.Key)
				{
					item.Value.ChangeAnimator(isChange: true);
				}
			}
			if (_kitResItemDic.ContainsKey(_lastKitString))
			{
				_kitResItemDic.get_Item(_lastKitString).HideSelectLight();
			}
			Content.SetActive(value: true);
			LeftKitInfoPanel.SetActive(value: false);
			_lastKitString = string.Empty;
			_lastBoardPos = string.Empty;
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public Transform NotShowMoveUI(string pos, int kitId)
	{
		_moveData = _kitDatas.get_Item(kitId);
		LogicUtils.LoadTextureToRawImageSync(CanAddUI, _moveData.IconPath);
		CanAddUI.SetNativeSize();
		LogicUtils.LoadTextureToRawImageSync(NotAddUI, _moveData.IconPath);
		NotAddUI.SetNativeSize();
		ChangeAllBoardKitRaycast(isChange: false, pos);
		return MoveUI.transform;
	}

	private void OnDragCheckShowFromPanel(int x, int y)
	{
		Vector2Int vector2Int = new Vector2Int(x, y);
		if (!(vector2Int == _beforePos))
		{
			_beforePos = vector2Int;
			if (BoardManager.Inst.CanAddKit(_beforePos, _moveData))
			{
				NotAddUI.transform.SetParent(BoardHideParent);
				CanAddUI.transform.SetParent(BoardPanel.transform);
				Vector2 vector = CellItems.get_Item(_beforePos).transform.localPosition;
				CanAddUI.transform.localPosition = vector - _moveData.CenterMove;
			}
			else
			{
				CanAddUI.transform.SetParent(BoardHideParent);
				NotAddUI.transform.SetParent(BoardPanel.transform);
				Vector2 vector2 = CellItems.get_Item(_beforePos).transform.localPosition;
				NotAddUI.transform.localPosition = vector2 - _moveData.CenterMove;
			}
		}
	}

	private void OnEndDragKitFromPanel(string kitStringIdPos)
	{
		_beforePos = new Vector2Int(-1, -1);
		CanAddUI.transform.SetParent(BoardHideParent);
		NotAddUI.transform.SetParent(BoardHideParent);
		ChangeAllBoardKitRaycast(isChange: true, string.Empty);
		if (string.IsNullOrEmpty(kitStringIdPos))
		{
			return;
		}
		string[] array = kitStringIdPos.Split(';');
		string key = array[0];
		if (!_cardKitPos.ContainsKey(key))
		{
			return;
		}
		_cardKitPos.Remove(key);
		string newPos = string.Empty;
		if (array.Length <= 1)
		{
			PlayLoadSound(load: false);
		}
		else
		{
			PlayLoadSound(load: true);
			newPos = array[1];
			_cardKitPos.Add(newPos, _moveData.KitId);
			if (_cardKitBoardDic.ContainsKey(key))
			{
				Vector2Int key2 = StringToVectorVector(newPos);
				Vector2 vector = CellItems.get_Item(key2).transform.localPosition;
				_cardKitBoardDic.get_Item(key).transform.localPosition = vector - _moveData.CenterMove;
			}
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("cardId", (object)_model.CardId);
		dictionary.set_Item("posDic", (object)_cardKitPos);
		RpcClient.inst.RpcWait("main.logic_card.on_refreshCardKit", dictionary, (object rst) =>
		{
			RefreshUI();
			foreach (KeyValuePair<string, KitBoardItemCtrl> item in _cardKitBoardDic)
			{
				item.Value.ChangeMove(_isChange: true);
				if (newPos == item.Key)
				{
					item.Value.ChangeAnimator(isChange: true);
				}
			}
			if (_kitResItemDic.ContainsKey(_lastKitString))
			{
				_kitResItemDic.get_Item(_lastKitString).HideSelectLight();
			}
			Content.SetActive(value: true);
			LeftKitInfoPanel.SetActive(value: false);
			_lastKitString = string.Empty;
			_lastBoardPos = string.Empty;
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void RefreshKitCard()
	{
		IReadOnlyDictionary<int, CardBaseModel> dicCardIdCards = CardManager.Inst.DicCardIdCards;
		_kitCardUse.Clear();
		_kitUseCount.Clear();
		foreach (KeyValuePair<int, CardBaseModel> item in dicCardIdCards)
		{
			CardBaseModel value = item.Value;
			if (value.KitPos.Count == 0)
			{
				continue;
			}
			foreach (KeyValuePair<string, int> kitPo in value.KitPos)
			{
				int value2 = kitPo.Value;
				if (!_kitCardUse.ContainsKey(value2))
				{
					_kitCardUse.Add(value2, new Dictionary<int, int>());
					_kitUseCount.Add(value2, 0);
				}
				_kitUseCount.get_Item(value2)++;
				if (!_kitCardUse.get_Item(value2).ContainsKey(value.CardId))
				{
					_kitCardUse.get_Item(value2).Add(value.CardId, 1);
				}
				else
				{
					_kitCardUse.get_Item(value2).get_Item(value.CardId)++;
				}
			}
		}
	}

	private void RefreshFilter()
	{
		_selectKitList.Sort((int kitId1, int kitId2) => CheckKitSort(kitId1, kitId2));
		_showKitList.Clear();
		foreach (KeyValuePair<int, int> item3 in _kitCountDic)
		{
			string item = item3.Key + "-" + _model.CardId;
			_showKitList.Add(item);
		}
		foreach (int selectKit in _selectKitList)
		{
			int num = (_kitUseCount.ContainsKey(selectKit) ? _kitUseCount.get_Item(selectKit) : 0);
			int num2 = (int)_allKitDic.get_Item(selectKit).r_num;
			if (num2 > num)
			{
				_showKitList.Add(selectKit.ToString());
			}
		}
		foreach (int selectKit2 in _selectKitList)
		{
			if (!_kitCardUse.ContainsKey(selectKit2) || !_isChoseUsed)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item4 in _kitCardUse.get_Item(selectKit2))
			{
				if (item4.Key != _model.CardId)
				{
					string item2 = selectKit2 + "-" + item4.Key;
					if (!_showKitList.Contains(item2))
					{
						_showKitList.Add(item2);
					}
				}
			}
		}
		ShowKits();
	}

	private void ShowKits()
	{
		if (_kitResItemDic.Count > 0)
		{
			foreach (KeyValuePair<string, KitResItemCtrl> item in _kitResItemDic)
			{
				KitResItemCtrl value = item.Value;
				value.transform.SetParent(ItemHideParent.transform);
				_itemQueue.Enqueue(value);
			}
			_kitResItemDic.Clear();
		}
		ScrollGridGroup.RefreshShow(_showKitList.Count);
	}

	private KitResItemCtrl GetItem(GameObject parent)
	{
		if (_itemQueue.Count == 0)
		{
			return KitResItemCtrl.GetItemParent(parent, this, _canvas);
		}
		return _itemQueue.Dequeue();
	}

	private void ShowItem(int index, Vector2 pos, ScrollRect scroll)
	{
		string text = _showKitList.get_Item(index);
		string[] array = text.Split('-');
		int num = int.Parse(array[0]);
		int allUseCount = (_kitUseCount.ContainsKey(num) ? _kitUseCount.get_Item(num) : 0);
		KitResItemCtrl item = GetItem(ContentGrid);
		item.transform.SetParent(ScrollGridGroup.transform);
		item.transform.localPosition = pos;
		item.Init(num, text, allUseCount, ScrollCtrl, OnClickResKitReturn, OnDragCheckShow, OnEndDragKit);
		KitData kitData = _kitDatas.get_Item(num);
		item.ChangeLock(!kitData.CheckCardCanUse(_model));
		if (array.Length > 1)
		{
			int num2 = int.Parse(array[1]);
			int useCount = _kitCardUse.get_Item(num).get_Item(num2);
			item.ShowUseInfo(useCount, num2);
		}
		else
		{
			item.ShowUseInfo();
			int num3 = 0;
			if (_kitCardUse.ContainsKey(kitData.KitId) && _kitCardUse.get_Item(kitData.KitId).ContainsKey(_model.CardId))
			{
				num3 = _kitCardUse.get_Item(kitData.KitId).get_Item(_model.CardId);
			}
			if (num3 >= kitData.LimitCount)
			{
				item.ChangeLock(isLock: true);
			}
		}
		_kitResItemDic.Add(text, item);
		if (_lastKitString == text)
		{
			item.HideSelectLight(isShow: true);
		}
	}

	private void HideItem(int index)
	{
		string key = _showKitList.get_Item(index);
		KitResItemCtrl kitResItemCtrl = _kitResItemDic.get_Item(key);
		kitResItemCtrl.transform.SetParent(ItemHideParent.transform);
		_kitResItemDic.Remove(key);
		_itemQueue.Enqueue(kitResItemCtrl);
	}

	private void RefreshItemIndex(int index, int newIndex, Vector2 pos)
	{
		string key = _showKitList.get_Item(index);
		KitResItemCtrl kitResItemCtrl = _kitResItemDic.get_Item(key);
		string text = _showKitList.get_Item(newIndex);
		kitResItemCtrl.transform.localPosition = pos;
		string[] array = text.Split('-');
		int num = int.Parse(array[0]);
		int allUseCount = (_kitUseCount.ContainsKey(num) ? _kitUseCount.get_Item(num) : 0);
		kitResItemCtrl.Init(num, text, allUseCount, ScrollCtrl, OnClickResKitReturn, OnDragCheckShow, OnEndDragKit);
		KitData kitData = _kitDatas.get_Item(num);
		kitResItemCtrl.ChangeLock(!kitData.CheckCardCanUse(_model));
		if (array.Length > 1)
		{
			int num2 = int.Parse(array[1]);
			int useCount = _kitCardUse.get_Item(num).get_Item(num2);
			kitResItemCtrl.ShowUseInfo(useCount, num2);
		}
		else
		{
			kitResItemCtrl.ShowUseInfo();
			int num3 = 0;
			if (_kitCardUse.ContainsKey(kitData.KitId) && _kitCardUse.get_Item(kitData.KitId).ContainsKey(_model.CardId))
			{
				num3 = _kitCardUse.get_Item(kitData.KitId).get_Item(_model.CardId);
			}
			if (num3 >= kitData.LimitCount)
			{
				kitResItemCtrl.ChangeLock(isLock: true);
			}
		}
		_kitResItemDic.Remove(key);
		_kitResItemDic.Add(text, kitResItemCtrl);
		if (_lastKitString == text)
		{
			kitResItemCtrl.HideSelectLight(isShow: true);
		}
	}

	private void RefreshItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		string text = _showKitList.get_Item(index);
		KitResItemCtrl kitResItemCtrl = _kitResItemDic.get_Item(text);
		kitResItemCtrl.transform.localPosition = pos;
		if (_lastKitString == text)
		{
			kitResItemCtrl.HideSelectLight(isShow: true);
		}
	}

	private int CheckKitSort(int kitId1, int KitId2)
	{
		KitData kitData = _kitDatas.get_Item(kitId1);
		KitData kitData2 = _kitDatas.get_Item(KitId2);
		int num = (_kitCountDic.ContainsKey(kitId1) ? _kitCountDic.get_Item(kitId1) : 0);
		bool flag = num >= kitData.LimitCount;
		int num2 = (_kitCountDic.ContainsKey(KitId2) ? _kitCountDic.get_Item(KitId2) : 0);
		bool flag2 = num2 >= kitData2.LimitCount;
		if (flag && !flag2)
		{
			return 1;
		}
		if (!flag && flag2)
		{
			return -1;
		}
		if (kitData.CheckCardCanUse(_model) && !kitData2.CheckCardCanUse(_model))
		{
			return -1;
		}
		if (!kitData.CheckCardCanUse(_model) && kitData2.CheckCardCanUse(_model))
		{
			return 1;
		}
		if (!kitData.CheckCardCanUse(_model) && !kitData2.CheckCardCanUse(_model))
		{
			return 0;
		}
		if (kitData.FitCardId == _model.CardId)
		{
			return -1;
		}
		if (kitData2.FitCardId == _model.CardId)
		{
			return 1;
		}
		if (kitId1 > KitId2)
		{
			return -1;
		}
		if (kitId1 < KitId2)
		{
			return 1;
		}
		return 0;
	}

	private int CheckKitStartSort(int kitId1, int KitId2)
	{
		KitData kitData = _kitDatas.get_Item(kitId1);
		KitData kitData2 = _kitDatas.get_Item(KitId2);
		if (kitData.KitStars > kitData2.KitStars)
		{
			return -1;
		}
		if (kitData.KitStars < kitData2.KitStars)
		{
			return 1;
		}
		return 0;
	}

	private int CheckKitSoldierSort(int kitId1, int KitId2)
	{
		KitData kitData = _kitDatas.get_Item(kitId1);
		KitData kitData2 = _kitDatas.get_Item(KitId2);
		if (kitData.FitArmySoldier > kitData2.FitArmySoldier)
		{
			return -1;
		}
		if (kitData.FitArmySoldier < kitData2.FitArmySoldier)
		{
			return 1;
		}
		return 0;
	}

	public void RefreshModel(CardBaseModel model)
	{
		_model = model;
		BoardManager.Inst.RefreshBoard(model);
		foreach (KeyValuePair<Vector2Int, KitCellItem> cellItem in CellItems)
		{
			cellItem.Value.ChangeTarget(BoardManager.Inst.CheckCellIsTarget(cellItem.Key));
		}
		_allKitList.Sort(CheckKitStartSort);
		_allKitList.Sort((int kitId1, int kitId2) => CheckKitSort(kitId1, kitId2));
		RefreshUI();
	}

	public void OnClickAuto()
	{
		int count = _cardKitPos.Count;
		for (int i = 0; i < _allKitList.Count; i++)
		{
			int num = _allKitList.get_Item(i);
			KitData kitData = _kitDatas.get_Item(num);
			if (!kitData.CheckCardCanUse(_model))
			{
				continue;
			}
			foreach (KeyValuePair<Vector2Int, KitCellItem> cellItem in CellItems)
			{
				if ((_kitCountDic.ContainsKey(num) && _kitCountDic.get_Item(num) >= kitData.LimitCount) || (_kitUseCount.ContainsKey(num) && _allKitDic.get_Item(num).r_num <= _kitUseCount.get_Item(num)))
				{
					break;
				}
				CellData data = cellItem.Value.GetData();
				if (BoardManager.Inst.CanAddKit(data.Position, kitData))
				{
					BoardManager.Inst.AddKit(data.Position, kitData);
					string key = data.Position.x + "," + data.Position.y;
					_cardKitPos.Add(key, num);
					if (!_kitCountDic.ContainsKey(num))
					{
						_kitCountDic.Add(num, 0);
					}
					_kitCountDic.get_Item(num)++;
					if (!_kitUseCount.ContainsKey(num))
					{
						_kitUseCount.Add(num, 0);
					}
					_kitUseCount.get_Item(num)++;
				}
			}
		}
		if (count == _cardKitPos.Count)
		{
			return;
		}
		PlayLoadSound(load: true);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("cardId", (object)_model.CardId);
		dictionary.set_Item("posDic", (object)_cardKitPos);
		RpcClient.inst.RpcWait("main.logic_card.on_refreshCardKit", dictionary, (object rst) =>
		{
			RefreshUI();
			foreach (KeyValuePair<string, KitBoardItemCtrl> item in _cardKitBoardDic)
			{
				item.Value.ChangeMove(_isChange: true);
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void OnClickAutoUnload()
	{
		if (_cardKitPos.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, int> cardKitPo in _cardKitPos)
		{
			string key = cardKitPo.Key;
			int value = cardKitPo.Value;
			KitData blockData = _kitDatas.get_Item(value);
			BoardManager.Inst.RemoveKit(StringToVectorVector(key), blockData);
		}
		_cardKitPos.Clear();
		PlayLoadSound(load: false);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("cardId", (object)_model.CardId);
		dictionary.set_Item("posDic", (object)_cardKitPos);
		RpcClient.inst.RpcWait("main.logic_card.on_refreshCardKit", dictionary, (object rst) =>
		{
			RefreshUI();
			foreach (KeyValuePair<string, KitBoardItemCtrl> item in _cardKitBoardDic)
			{
				item.Value.ChangeMove(_isChange: true);
			}
			if (_kitResItemDic.ContainsKey(_lastKitString))
			{
				_kitResItemDic.get_Item(_lastKitString).HideSelectLight();
			}
			Content.SetActive(value: true);
			LeftKitInfoPanel.SetActive(value: false);
			_lastKitString = string.Empty;
			_lastBoardPos = string.Empty;
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private KitBoardItemCtrl CreateBoardItem()
	{
		return KitBoardItemCtrl.GetItemParent(BoardPanel, _canvas, this);
	}

	private void HideBoardItem(KitBoardItemCtrl item)
	{
		item.transform.SetParent(BoardHideParent);
	}

	private KitJumpItemCtrl CreateJumpItem()
	{
		return KitJumpItemCtrl.GetItem(ResFromItemParent.transform);
	}

	private void HideJumpItem(KitJumpItemCtrl item)
	{
		item.transform.SetParent(BoardHideParent);
	}

	public static Vector2Int StringToVectorVector(string positionString)
	{
		string[] array = positionString.Split(',');
		int x = int.Parse(array[0]);
		int y = int.Parse(array[1]);
		return new Vector2Int(x, y);
	}

	public void OnClickLock1()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1853"));
	}

	public void OnClickLock2()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1854"));
	}

	private void ChangeAllBoardKitRaycast(bool isChange, string moveId = "")
	{
		foreach (KeyValuePair<string, KitBoardItemCtrl> item in _cardKitBoardDic)
		{
			if (!(moveId == item.Key))
			{
				item.Value.ChangeRaycast(isChange);
			}
		}
	}

	private void ShowResFrom(int kitId)
	{
		string text = LogicCache.DicResInfo.get_Item(kitId).get_Item("way");
		string text2 = LogicCache.DicResInfo.get_Item(kitId).get_Item("param");
		string text3 = LogicCache.DicResInfo.get_Item(kitId).get_Item("get_desc");
		Dictionary<GotoType, List<string>> dictionary = new Dictionary<GotoType, List<string>>();
		Dictionary<GotoType, List<string>> dictionary2 = new Dictionary<GotoType, List<string>>();
		string[] array = Array.Empty<string>();
		string[] array2 = ((!string.IsNullOrEmpty(text)) ? text.Split(';') : array);
		string[] array3 = ((!string.IsNullOrEmpty(text2)) ? text2.Split(';') : array);
		string[] array4 = ((!string.IsNullOrEmpty(text3)) ? text3.Split(';') : array);
		if (array2.Length != array4.Length || array2.Length != array3.Length)
		{
			Debug.LogError("资源获得途径配置错误，id：" + kitId);
		}
		for (int i = 0; i < array2.Length; i++)
		{
			GotoType key = (GotoType)int.Parse(array2[i]);
			if (!dictionary.ContainsKey(key))
			{
				dictionary.set_Item(key, new List<string>());
			}
			dictionary.get_Item(key).Add(array3[i]);
			if (!dictionary2.ContainsKey(key))
			{
				dictionary2.set_Item(key, new List<string>());
			}
			dictionary2.get_Item(key).Add(array4[i]);
		}
		foreach (KitJumpItemCtrl item in _jumpItem)
		{
			_kitJumptemPool.HideObject(item);
		}
		_jumpItem.Clear();
		foreach (KeyValuePair<GotoType, List<string>> item2 in dictionary)
		{
			GotoType key2 = item2.Key;
			List<string> list = dictionary.get_Item(key2);
			List<string> list2 = dictionary2.get_Item(key2);
			for (int j = 0; j < list.Count; j++)
			{
				string text4 = list.get_Item(j);
				if (key2 == GotoType.OpenOptionalPack)
				{
					int id = int.Parse(text4);
					long r_num = ClientCache.GetResourceContainer().GetResById(id).r_num;
					if (r_num <= 0)
					{
						continue;
					}
				}
				KitJumpItemCtrl kitJumpItemCtrl = _kitJumptemPool.GetObject();
				kitJumpItemCtrl.Init(key2, text4, list2.get_Item(j), isJump: true, kitId);
				kitJumpItemCtrl.transform.SetParent(ResFromItemParent.transform);
				kitJumpItemCtrl.transform.SetAsLastSibling();
				kitJumpItemCtrl.gameObject.SetActive(value: true);
				_jumpItem.Add(kitJumpItemCtrl);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(ResFromItemParentRect);
		Vector2 sizeDelta = ResFromItemParentRect.sizeDelta;
		sizeDelta.y = ResFromItemParent.preferredHeight + 1f;
		ResFromItemParentRect.sizeDelta = sizeDelta;
	}

	private void PlayLoadSound(bool load)
	{
		if (load)
		{
			GameAudioManger.Inst.PlayAudioByName("g_ui_Kit_Load_Play");
		}
		else
		{
			GameAudioManger.Inst.PlayAudioByName("g_ui_Kit_Unload_Play");
		}
	}
}

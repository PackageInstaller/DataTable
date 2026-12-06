using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PlatformInfoPlanelCtrl : HotBehaviour
{
	public CanvasGroup PanelCanvas;

	public RectTransform PanelRec;

	public Text Lv;

	public GameObject MaxLv;

	public Text Name;

	public Image TypeImage;

	public Text Desc;

	public GameObject BaseInfoObj;

	public GameObject DetailBtn;

	public Text Effect1;

	public Text EffectValue1;

	public Text Effect2;

	public Text EffectValue2;

	public GameObject LevelUpInfoObj;

	public Transform LevelInfo;

	public Transform LVEffect1;

	public Transform LVEffect2;

	public Text NeedGLBNum;

	public GameObject NeedOtherResGroup;

	public GameObject ConfirmBtn;

	public GameObject CanNotLvUpBtn;

	public Text CanNotLvUpBtnText;

	public GameObject NeedDutyInfoObj;

	public GameObject WorkerPanel;

	public List<Image> Postions;

	public Text NowWorkCount;

	public Text MaxWorkCount;

	public Text NowWorkCount2;

	public Text MaxWorkCount2;

	public Text CnWorkText;

	public Text EgWorkText;

	public GameObject DutyPlanBtn;

	public GameObject DutyCancelBtn;

	public GameObject NoNeedDutyInfoObj;

	public RawImage NoWorkerLogo;

	private Vector2 _panelPos;

	private float _hideSelfX = 700f;

	private PlatformBaseData _platformDataDic;

	private PlatformType _type;

	private IReadOnlyDictionary<string, string> _platformDicConfig;

	private UIItemPoolComponentV2 _commonResPool;

	private Dictionary<GameObject, WorkCardItemCtrl> _workCardItemCache = new Dictionary<GameObject, WorkCardItemCtrl>();

	private void Awake()
	{
		_commonResPool = new UIItemPoolComponentV2(CreateResItem);
	}

	private void OnDestroy()
	{
		_commonResPool.Clear();
	}

	private void OnEnable()
	{
		ClientCache.GetInfrasContainer().OnPlatfromDutyPosChanged += RefreshDutyInfo;
		ClientCache.GetInfrasContainer().OnPlatfromUpgraded += RefreshLevelUpInfo;
	}

	private void OnDisable()
	{
		ClientCache.GetInfrasContainer().OnPlatfromDutyPosChanged -= RefreshDutyInfo;
		ClientCache.GetInfrasContainer().OnPlatfromUpgraded -= RefreshLevelUpInfo;
	}

	public void Show(PlatformType typeId, bool isShowLevelUpInfo = false)
	{
		_type = typeId;
		_platformDataDic = InfrastructController.Inst.GetPlatformData(_type);
		_platformDicConfig = _platformDataDic.PlatformConfig;
		RefreshUI(isShowLevelUpInfo);
	}

	private void RefreshUI(bool isShowLevelUpInfo)
	{
		Name.text = _platformDataDic.PlatformConfig.get_Item("name");
		Desc.text = _platformDataDic.PlatformConfig.get_Item("desc");
		WMResourcesHelper.LoadSpriteToImage(TypeImage, "InfrastructureMainScene", "ui-jj-logo-x" + (int)_type);
		TypeImage.SetNativeSize();
		if (isShowLevelUpInfo)
		{
			ShowLevelUpInfo();
		}
		else
		{
			ShowBaseInfo();
			if (_platformDataDic.DutyPosInfo.Count == 0)
			{
				ShowNoNeedDutyUI();
			}
			else
			{
				ShowNeedDutyUI();
			}
		}
		MoveIn();
	}

	private void SetLvText()
	{
		if (_platformDataDic.Lv >= 5)
		{
			MaxLv.SetActive(value: true);
			Lv.gameObject.SetActive(value: false);
		}
		else
		{
			MaxLv.SetActive(value: false);
			Lv.gameObject.SetActive(value: true);
			Lv.text = "/" + _platformDataDic.Lv.ToString("00");
		}
	}

	private void SetEffectText()
	{
		if (_type == PlatformType.Control)
		{
			EffectValue1.text = string.Empty;
			EffectValue2.text = string.Empty;
			CnWorkText.text = HotBehaviour.LANG("1424");
			EgWorkText.text = "OPERATOR ON DUTY.";
		}
		else if (_type == PlatformType.Mining)
		{
			EffectValue1.text = string.Format(HotBehaviour.LANG("1090"), _platformDicConfig.get_Item("production"), _platformDicConfig.get_Item("product_time"));
			EffectValue2.text = string.Format(HotBehaviour.LANG("1091"), _platformDicConfig.get_Item("cost_power"));
			CnWorkText.text = HotBehaviour.LANG("1424");
			EgWorkText.text = "OPERATOR ON DUTY.";
		}
		else if (_type == PlatformType.Power)
		{
			EffectValue1.text = _platformDicConfig.get_Item("max_power");
			EffectValue2.text = string.Format(HotBehaviour.LANG("1086"), _platformDicConfig.get_Item("add_power"), 1);
			CnWorkText.text = HotBehaviour.LANG("1424");
			EgWorkText.text = "OPERATOR ON DUTY.";
		}
		else if (_type == PlatformType.Dormitory)
		{
			EffectValue1.text = string.Format(HotBehaviour.LANG("1098"), _platformDicConfig.get_Item("recover_time"));
			EffectValue2.text = string.Format(HotBehaviour.LANG("1099"), _platformDicConfig.get_Item("card_postion"));
			CnWorkText.text = HotBehaviour.LANG("1097");
			EgWorkText.text = "CHECK-IN PERSONNEL.";
		}
		else if (_type == PlatformType.Refinery)
		{
			EffectValue1.text = string.Format(HotBehaviour.LANG("1103"), _platformDicConfig.get_Item("max_refinery_count"));
			EffectValue2.text = string.Empty;
		}
		else if (_type == PlatformType.Transport)
		{
			EffectValue1.text = string.Format(HotBehaviour.LANG("1103"), _platformDicConfig.get_Item("max_oil_count"));
			EffectValue2.text = string.Format(HotBehaviour.LANG("1103"), _platformDicConfig.get_Item("max_route"));
		}
		Effect1.text = InfrastructController.Inst.platformEffect1.get_Item(_type);
		Effect2.text = InfrastructController.Inst.platformEffect2.get_Item(_type);
	}

	private void RefreshDutyInfo()
	{
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, PlatformDutyPosInfo> item2 in _platformDataDic.DutyPosInfo)
		{
			if (item2.Value.IsUnlock)
			{
				num++;
			}
			if (item2.Value.CardId != 0)
			{
				num2++;
			}
		}
		MaxWorkCount.text = num.ToString();
		NowWorkCount.text = num2.ToString();
		MaxWorkCount2.text = num.ToString();
		NowWorkCount2.text = num2.ToString();
		HideAllItem();
		Dictionary<int, PlatformDutyPosInfo> dutyPosInfo = _platformDataDic.DutyPosInfo;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item3 in LogicCache.GetPlatformDicsByType(_platformDataDic.TypeId))
		{
			dictionary.Add(int.Parse(item3.Value.get_Item("lv")), int.Parse(item3.Value.get_Item("card_postion")));
		}
		int num3 = 0;
		foreach (KeyValuePair<int, PlatformDutyPosInfo> item4 in dutyPosInfo)
		{
			if (!item4.Value.IsUnlock)
			{
				Postions.get_Item(item4.Key - 1).transform.Find("Lock").gameObject.SetActive(value: true);
				int num4 = 0;
				foreach (KeyValuePair<int, int> item5 in dictionary)
				{
					if (item5.Value >= item4.Value.PosId)
					{
						num4 = item5.Key;
						break;
					}
				}
				string text = _platformDataDic.PlatformConfig.get_Item("name");
				Postions.get_Item(item4.Key - 1).transform.Find("Lock").GetChild(0).GetChild(0)
					.GetComponent<Text>()
					.text = text + " " + string.Format(HotBehaviour.LANG("1112"), num4.ToString("00"));
			}
			else
			{
				Postions.get_Item(item4.Key - 1).transform.Find("Lock").gameObject.SetActive(value: false);
				WorkCardItemCtrl item = GetItem(Postions.get_Item(item4.Key - 1).gameObject);
				item.Show(item4.Value.CardId, (int id) =>
				{
					ShowDutyPanel();
				});
				if (item4.Value.CardId == 0)
				{
					num3++;
				}
			}
		}
		if (num3 == 0)
		{
			DutyPlanBtn.SetActive(value: false);
			DutyCancelBtn.SetActive(value: true);
		}
		else
		{
			DutyPlanBtn.SetActive(value: true);
			DutyCancelBtn.SetActive(value: false);
		}
	}

	private WorkCardItemCtrl GetItem(GameObject parent)
	{
		if (_workCardItemCache.ContainsKey(parent))
		{
			WorkCardItemCtrl workCardItemCtrl = _workCardItemCache.get_Item(parent);
			workCardItemCtrl.transform.localScale = Vector3.one;
			return workCardItemCtrl;
		}
		WorkCardItemCtrl item = WorkCardItemCtrl.GetItem(parent);
		_workCardItemCache.set_Item(parent, item);
		return item;
	}

	private void HideAllItem()
	{
		foreach (KeyValuePair<GameObject, WorkCardItemCtrl> item in _workCardItemCache)
		{
			item.Value.transform.localScale = Vector3.zero;
		}
	}

	private void ShowNeedDutyUI()
	{
		NeedDutyInfoObj.SetActive(value: true);
		NoNeedDutyInfoObj.SetActive(value: false);
		RefreshDutyInfo();
	}

	private void ShowNoNeedDutyUI()
	{
		NeedDutyInfoObj.SetActive(value: false);
		NoNeedDutyInfoObj.SetActive(value: true);
		WMResourcesHelper.LoadTextureToRawImage(NoWorkerLogo, "Textures/Infrastructure/" + InfrastructController.Inst.platformLogoName.get_Item(_type) + ".png", (Texture tex) =>
		{
			NoWorkerLogo.SetNativeSize();
		});
	}

	private void ShowBaseInfo()
	{
		LevelUpInfoObj.SetActive(value: false);
		BaseInfoObj.SetActive(value: true);
		SetLvText();
		SetEffectText();
		DetailBtn.SetActive(_type != PlatformType.Control);
	}

	public void RefreshLevelUpInfo()
	{
		_platformDataDic = InfrastructController.Inst.GetPlatformData(_type);
		_platformDicConfig = _platformDataDic.PlatformConfig;
		ShowLevelUpInfo();
	}

	private void ShowLevelUpInfo()
	{
		LevelUpInfoObj.SetActive(value: true);
		BaseInfoObj.SetActive(value: false);
		NeedDutyInfoObj.SetActive(value: false);
		NoNeedDutyInfoObj.SetActive(value: false);
		LVEffect1.parent.gameObject.SetActive(_type != PlatformType.Control);
		LevelInfo.transform.localPosition = ((_platformDataDic.TypeId != PlatformType.Control) ? new Vector3(0f, 280f, 0f) : new Vector3(0f, 240f, 0f));
		LevelInfo.GetChild(0).GetComponent<Text>().text = "LV." + _platformDataDic.Lv.ToString("00");
		if (_platformDataDic.Lv + 1 <= _platformDataDic.MaxLv)
		{
			LevelInfo.GetChild(1).gameObject.SetActive(value: true);
			LevelInfo.GetChild(2).gameObject.SetActive(value: true);
			LevelInfo.GetChild(2).GetComponent<Text>().text = "LV." + (_platformDataDic.Lv + 1).ToString("00");
		}
		else
		{
			LevelInfo.GetChild(1).gameObject.SetActive(value: false);
			LevelInfo.GetChild(2).gameObject.SetActive(value: false);
		}
		SetLevelUpEffectText(_platformDataDic.Lv + 1);
		bool resIsEnough = LoadNeedRes();
		ShowConfirmBtn(resIsEnough, _platformDataDic.Lv + 1);
	}

	private bool LoadNeedRes()
	{
		_commonResPool.RecycleAll();
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		string[] array = _platformDicConfig.get_Item("sub_res").Split(';');
		int num = 0;
		bool result = true;
		NeedGLBNum.text = "<color=#10d23e>" + 0 + "</color>/" + 0;
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			if (array2.Length != 3)
			{
				continue;
			}
			int num2 = int.Parse(array2[1]);
			int num3 = int.Parse(array2[2]);
			long r_num = resourceContainer.GetResById(num2).r_num;
			bool flag = r_num >= num3;
			if (!flag)
			{
				result = false;
			}
			if (num2 == 4001)
			{
				if (flag)
				{
					NeedGLBNum.text = "<color=#10d23e>" + num3 + "</color>/" + LogicUtils.ConvertResNumToString(r_num);
				}
				else
				{
					NeedGLBNum.text = "<color=#cb150f>" + num3 + "</color>/" + LogicUtils.ConvertResNumToString(r_num);
				}
			}
			else
			{
				CommonResItemCtrl commonResItemCtrl = _commonResPool.GetObject() as CommonResItemCtrl;
				commonResItemCtrl.ShowNeedCountHaveCount(num2, num3, r_num);
				num++;
			}
		}
		for (int j = num; j < 4; j++)
		{
			CommonResItemCtrl commonResItemCtrl2 = _commonResPool.GetObject() as CommonResItemCtrl;
			commonResItemCtrl2.ShowNoRes();
		}
		return result;
	}

	private CommonResItemCtrl CreateResItem()
	{
		return CommonResItemCtrl.GetItem(NeedOtherResGroup.gameObject, null);
	}

	private void ShowConfirmBtn(bool resIsEnough, int nextLv)
	{
		ConfirmBtn.SetActive(value: false);
		CanNotLvUpBtn.SetActive(value: false);
		if (nextLv > _platformDataDic.MaxLv)
		{
			CanNotLvUpBtn.SetActive(value: true);
			CanNotLvUpBtnText.text = HotBehaviour.LANG("624");
			return;
		}
		if (_type != PlatformType.Control)
		{
			int lv = InfrastructController.Inst.GetPlatformData(PlatformType.Control).Lv;
			int num = int.Parse(LogicCache.DicPlatformUnlockConfig.get_Item(lv).get_Item(InfrastructController._unlockIndexDic.get_Item(_type)));
			if (nextLv > num)
			{
				CanNotLvUpBtn.SetActive(value: true);
				int num2 = 0;
				foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in LogicCache.DicPlatformUnlockConfig)
				{
					if (int.Parse(item.Value.get_Item(InfrastructController._unlockIndexDic.get_Item(_type))) >= nextLv)
					{
						num2 = item.Key;
						break;
					}
				}
				CanNotLvUpBtnText.text = string.Format(HotBehaviour.LANG("2179"), num2);
				return;
			}
		}
		if (!resIsEnough)
		{
			CanNotLvUpBtn.SetActive(value: true);
			CanNotLvUpBtnText.text = HotBehaviour.LANG("2180");
		}
		else
		{
			ConfirmBtn.SetActive(value: true);
		}
	}

	public void ConfirmLevelUp()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("platformId", (object)(int)_platformDataDic.TypeId);
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_upgrade_platform", dictionary, (object rst) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("98"));
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	private void SetLevelUpEffectText(int nextLv)
	{
		LVEffect1.GetChild(0).GetComponent<Text>().text = InfrastructController.Inst.platformEffect1.get_Item(_type);
		LVEffect2.GetChild(0).GetComponent<Text>().text = InfrastructController.Inst.platformEffect2.get_Item(_type);
		IReadOnlyDictionary<string, string> readOnlyDictionary = null;
		if (nextLv <= _platformDataDic.MaxLv)
		{
			string key = (int)_platformDataDic.TypeId + "_" + nextLv;
			readOnlyDictionary = LogicCache.GetPlatformDicByTypeKey(_platformDataDic.TypeId, key);
		}
		Text component = LVEffect1.GetChild(1).GetChild(0).GetComponent<Text>();
		Text component2 = LVEffect1.GetChild(1).GetChild(2).GetComponent<Text>();
		Text component3 = LVEffect2.GetChild(1).GetChild(0).GetComponent<Text>();
		Text component4 = LVEffect2.GetChild(1).GetChild(2).GetComponent<Text>();
		GameObject gameObject = LVEffect1.GetChild(1).GetChild(1).gameObject;
		GameObject gameObject2 = LVEffect2.GetChild(1).GetChild(1).gameObject;
		if (_type == PlatformType.Control)
		{
			gameObject.SetActive(value: false);
			gameObject2.SetActive(value: false);
			component.gameObject.SetActive(value: false);
			component2.gameObject.SetActive(value: false);
			component3.gameObject.SetActive(value: false);
			component4.gameObject.SetActive(value: false);
		}
		else
		{
			component.gameObject.SetActive(value: true);
			component3.gameObject.SetActive(value: true);
		}
		if (_type == PlatformType.Mining)
		{
			component.text = string.Format(HotBehaviour.LANG("1090"), _platformDicConfig.get_Item("production"), _platformDicConfig.get_Item("product_time"));
			component3.text = string.Format(HotBehaviour.LANG("1091"), _platformDicConfig.get_Item("cost_power"));
			if (readOnlyDictionary != null)
			{
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: true);
				component2.gameObject.SetActive(value: true);
				component4.gameObject.SetActive(value: true);
				component2.text = string.Format(HotBehaviour.LANG("1090"), readOnlyDictionary.get_Item("production"), readOnlyDictionary.get_Item("product_time"));
				component4.text = string.Format(HotBehaviour.LANG("1091"), readOnlyDictionary.get_Item("cost_power"));
			}
			else
			{
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: false);
				component2.gameObject.SetActive(value: false);
				component4.gameObject.SetActive(value: false);
			}
		}
		else if (_type == PlatformType.Power)
		{
			component.text = _platformDicConfig.get_Item("max_power");
			component3.text = string.Format(HotBehaviour.LANG("1086"), _platformDicConfig.get_Item("add_power"), 1);
			if (readOnlyDictionary != null)
			{
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: true);
				component2.gameObject.SetActive(value: true);
				component4.gameObject.SetActive(value: true);
				component2.text = readOnlyDictionary.get_Item("max_power");
				component4.text = string.Format(HotBehaviour.LANG("1086"), readOnlyDictionary.get_Item("add_power"), 1);
			}
			else
			{
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: false);
				component2.gameObject.SetActive(value: false);
				component4.gameObject.SetActive(value: false);
			}
		}
		else if (_type == PlatformType.Dormitory)
		{
			component.text = string.Format(HotBehaviour.LANG("1098"), _platformDicConfig.get_Item("recover_time"));
			component3.text = string.Format(HotBehaviour.LANG("1099"), _platformDicConfig.get_Item("card_postion"));
			if (readOnlyDictionary != null)
			{
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: true);
				component2.gameObject.SetActive(value: true);
				component4.gameObject.SetActive(value: true);
				component2.text = string.Format(HotBehaviour.LANG("1098"), readOnlyDictionary.get_Item("recover_time"));
				component4.text = string.Format(HotBehaviour.LANG("1099"), readOnlyDictionary.get_Item("card_postion"));
			}
			else
			{
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: false);
				component2.gameObject.SetActive(value: false);
				component4.gameObject.SetActive(value: false);
			}
		}
		else if (_type == PlatformType.Refinery)
		{
			component.text = string.Format(HotBehaviour.LANG("1103"), _platformDicConfig.get_Item("max_refinery_count"));
			component3.text = string.Empty;
			if (readOnlyDictionary != null)
			{
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: false);
				component2.gameObject.SetActive(value: true);
				component2.text = string.Format(HotBehaviour.LANG("1103"), readOnlyDictionary.get_Item("max_refinery_count"));
				component4.gameObject.SetActive(value: false);
			}
			else
			{
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: false);
				component2.gameObject.SetActive(value: false);
				component4.gameObject.SetActive(value: false);
			}
		}
		else if (_type == PlatformType.Transport)
		{
			component.text = string.Format(HotBehaviour.LANG("1103"), _platformDicConfig.get_Item("max_oil_count"));
			component3.text = string.Format(HotBehaviour.LANG("1103"), _platformDicConfig.get_Item("max_route"));
			if (readOnlyDictionary != null)
			{
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: true);
				component2.gameObject.SetActive(value: true);
				component4.gameObject.SetActive(value: true);
				component2.text = string.Format(HotBehaviour.LANG("1103"), readOnlyDictionary.get_Item("max_oil_count"));
				component4.text = string.Format(HotBehaviour.LANG("1103"), readOnlyDictionary.get_Item("max_route"));
			}
			else
			{
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: false);
				component2.gameObject.SetActive(value: false);
				component4.gameObject.SetActive(value: false);
			}
		}
		component2.rectTransform.sizeDelta = new Vector2(component2.preferredWidth + 1f, component.rectTransform.sizeDelta.y);
		component4.rectTransform.sizeDelta = new Vector2(component4.preferredWidth + 1f, component3.rectTransform.sizeDelta.y);
		LayoutRebuilder.ForceRebuildLayoutImmediate(LVEffect1.GetChild(1).transform as RectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(LVEffect2.GetChild(1).transform as RectTransform);
	}

	private void MoveIn()
	{
		_panelPos = PanelRec.localPosition;
		PanelCanvas.DOFade(1f, 0.15f);
		PanelRec.DOLocalMoveX(0f, 0.15f);
		gameObject.SetActive(value: true);
	}

	public void HideSelf()
	{
		if (_panelPos == Vector2.zero)
		{
			_panelPos = PanelRec.localPosition;
		}
		PanelCanvas.DOFade(0f, 0.15f).OnComplete(() =>
		{
			gameObject.SetActive(value: false);
		});
		PanelRec.DOLocalMoveX(_hideSelfX, 0.15f);
	}

	public void ShowDutyPanel()
	{
		DutySelectPanelCtrl.Show().Init(_platformDataDic.TypeId);
	}

	public void OnClickPlatformInfo()
	{
		if (_type != PlatformType.Control)
		{
			FacilityLVInfoPanelCtrl.GetDialog().Init(_type);
		}
	}

	public void OnClickPlanBtn()
	{
		Dictionary<int, PlatformDutyPosInfo> dutyPosInfo = _platformDataDic.DutyPosInfo;
		int num = 0;
		foreach (KeyValuePair<int, PlatformDutyPosInfo> item in dutyPosInfo)
		{
			if (item.Value.IsUnlock && item.Value.CardId == 0)
			{
				num++;
			}
		}
		if (num == 0)
		{
			return;
		}
		List<int> recommendCard = DutySelectPanelCtrl.GetRecommendCard(num);
		if (recommendCard.Count == 0)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, PlatformDutyPosInfo> item2 in dutyPosInfo)
		{
			if (item2.Value.IsUnlock)
			{
				if (item2.Value.CardId != 0)
				{
					dictionary.Add(item2.Key, item2.Value.CardId);
				}
				else if (recommendCard.Count > 0)
				{
					dictionary.Add(item2.Key, recommendCard.get_Item(0));
					recommendCard.RemoveAt(0);
				}
			}
		}
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		dictionary2.set_Item("platformId", (object)(int)_type);
		dictionary2.set_Item("dutyCard", (object)dictionary);
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_change_dutyCard", dictionary2, (object rst) =>
		{
			Dictionary<string, object> dictionary3 = rst as Dictionary<string, object>;
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void OnClickCancelBtn()
	{
		Dictionary<int, PlatformDutyPosInfo> dutyPosInfo = _platformDataDic.DutyPosInfo;
		int num = 0;
		foreach (KeyValuePair<int, PlatformDutyPosInfo> item in dutyPosInfo)
		{
			if (item.Value.IsUnlock && item.Value.CardId != 0)
			{
				num++;
			}
		}
		if (num != 0)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("platformId", (object)(int)_type);
			dictionary.set_Item("dutyCard", (object)new Dictionary<int, int>());
			RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_change_dutyCard", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
			});
		}
	}
}

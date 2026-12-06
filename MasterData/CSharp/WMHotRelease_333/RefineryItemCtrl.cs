using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RefineryItemCtrl : HotBehaviour
{
	public CanvasGroup BG;

	public Text GetCount;

	public GameObject Btns;

	public Transform ResParent;

	public Button SubBtn;

	public Button AddBtn;

	public Text RestDesc;

	public Text RestTime;

	public Text CostPower;

	public Button CardWorkPos;

	public Transform ResCostParent;

	public GameObject Lock;

	public Text LockText;

	public Button RefineryBtn;

	private PlatformChildData _childData;

	private IReadOnlyDictionary<string, string> _childConfig;

	private CommonResItemCtrl _getResItem;

	private Dictionary<int, int> _costResCountDic = new Dictionary<int, int>();

	private Dictionary<int, CommonResItemCtrl> _costRestItemDic = new Dictionary<int, CommonResItemCtrl>();

	private int _refineryCount;

	private int _maxRefineryCount;

	private Coroutine _coroutine;

	private WorkCardItemCtrl _itemCtrl;

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged += ChangeRes;
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged -= ChangeRes;
	}

	private void ChangeRes(ResourceModel resModel)
	{
		if (_costRestItemDic.ContainsKey(resModel.r_id))
		{
			int num = _costResCountDic.get_Item(resModel.r_id);
			_costRestItemDic.get_Item(resModel.r_id).ShowCount(num * _refineryCount);
			RefreshMaxCount();
		}
	}

	public static RefineryItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Infrastructure/RefineryItem", -1, string.Empty).GetHotComponent<RefineryItemCtrl>();
	}

	private void Awake()
	{
		SubBtn.onClick.AddListener(OnClickSub);
		AddBtn.onClick.AddListener(OnClickAdd);
		CardWorkPos.onClick.AddListener(OnClickCard);
		RefineryBtn.onClick.AddListener(OnClickGetBtn);
	}

	private void OnDestroy()
	{
		SubBtn.onClick.RemoveListener(OnClickSub);
		AddBtn.onClick.RemoveListener(OnClickAdd);
		CardWorkPos.onClick.RemoveListener(OnClickCard);
		RefineryBtn.onClick.RemoveListener(OnClickGetBtn);
	}

	public void Init(PlatformChildData childData)
	{
		_childData = childData;
		_childConfig = LogicCache.DicRefineryCrewConfig.get_Item(_childData.Id);
		LoadResItem();
		RefreshUI();
	}

	public void RefreshUI()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		_refineryCount = 1;
		if (!_childData.IsUnlock)
		{
			RestTime.text = LogicUtils.TimeTo_HHMMSS_Str(0);
			Lock.SetActive(value: true);
			string arg = _childConfig.get_Item("unlock_lv");
			LockText.text = string.Format(HotBehaviour.LANG("1078") + HotBehaviour.LANG("1112"), arg);
			RefreshBtnUI("ysc-jlan");
			BG.alpha = 0.5f;
			Btns.SetActive(value: false);
			return;
		}
		Lock.SetActive(value: false);
		BG.alpha = 1f;
		if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Stop)
		{
			RefreshBtnUI("ysc-jlan");
			RestDesc.text = HotBehaviour.LANG("1124");
			Btns.SetActive(value: true);
		}
		else if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Finish)
		{
			_refineryCount = _childData.WorkState.WorkCount;
			RefreshBtnUI("ysc-sqan");
			RestDesc.text = HotBehaviour.LANG("1124");
			Btns.SetActive(value: false);
		}
		else if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Work)
		{
			Btns.SetActive(value: false);
			_refineryCount = _childData.WorkState.WorkCount;
			RefreshBtnUI("ysc-zzan");
			RestDesc.text = HotBehaviour.LANG("1109");
			if (_coroutine != null)
			{
				StopCoroutine(_coroutine);
			}
			_coroutine = StartCoroutine(ShowWorkCD());
		}
		RefreshShowInfo();
		LoadDutyCard(_childData.DutyPosInfos.get_Item(1).CardId);
	}

	public void LoadResItem()
	{
		string[] array = _childConfig.get_Item("cost_res").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			_costResCountDic.Add(int.Parse(array2[1]), int.Parse(array2[2]));
			CommonResItemCtrl item = CommonResItemCtrl.GetItem(ResCostParent.gameObject, null);
			item.ShowResUIWithoutCount(array2[1], isJump: false);
			_costRestItemDic.Add(int.Parse(array2[1]), item);
		}
		for (int j = array.Length; j < 3; j++)
		{
			CommonResItemCtrl item2 = CommonResItemCtrl.GetItem(ResCostParent.gameObject, null);
			item2.ShowNoRes();
			item2.ShowCount(0, isNores: true);
		}
		string[] array3 = _childConfig.get_Item("refinery_production").Split('-');
		_getResItem = CommonResItemCtrl.GetItem(ResParent.gameObject, null);
		_getResItem.ShowResUIWithoutCount(array3[1], isJump: false);
		_costResCountDic.Add(int.Parse(array3[1]), int.Parse(array3[2]));
	}

	private IEnumerator ShowWorkCD()
	{
		for (long restTime = _childData.WorkState.WorkStartTime + _childData.WorkState.WorkNeedTime - RpcClient.inst.ServerTime; restTime >= 0; restTime = _childData.WorkState.WorkStartTime + _childData.WorkState.WorkNeedTime - RpcClient.inst.ServerTime)
		{
			RestTime.text = LogicUtils.TimeTo_HHMMSS_Str((int)restTime);
			yield return new WaitForSeconds(1f);
		}
		RefreshBtnUI("ysc-sqan");
	}

	private void RefreshBtnUI(string bgstr)
	{
		WMClientLanguage.SetLanguageTexture(RefineryBtn.GetComponent<RawImage>(), "RefineryChange/" + bgstr + ".png");
	}

	private void RefreshShowInfo()
	{
		RefreshMaxCount();
		CostPower.text = (int.Parse(_childConfig.get_Item("cost_power")) * _refineryCount).ToString();
		if (_childData.WorkState.GetChildWorkState() != PlatformWorkState.Work)
		{
			RestTime.text = LogicUtils.TimeTo_HHMMSS_Str(int.Parse(_childConfig.get_Item("product_time")) * 60);
		}
		foreach (KeyValuePair<int, CommonResItemCtrl> item in _costRestItemDic)
		{
			int num = _costResCountDic.get_Item(item.Key);
			item.Value.ShowCount(num * _refineryCount);
		}
		_getResItem.ChangeCount(_costResCountDic.get_Item(_getResItem.GetResId()) * _refineryCount);
		GetCount.text = _refineryCount.ToString();
	}

	private void RefreshMaxCount()
	{
		_maxRefineryCount = 10;
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		foreach (KeyValuePair<int, CommonResItemCtrl> item in _costRestItemDic)
		{
			int key = item.Key;
			int num = _costResCountDic.get_Item(key);
			long r_num = resourceContainer.GetResById(key).r_num;
			int num2 = (int)(r_num / num);
			if (num2 < _maxRefineryCount)
			{
				_maxRefineryCount = num2;
			}
		}
		int num3 = int.Parse(_childConfig.get_Item("cost_power"));
		long r_num2 = resourceContainer.GetResById(5003).r_num;
		int num4 = (int)(r_num2 / num3);
		if (num4 < _maxRefineryCount)
		{
			_maxRefineryCount = num4;
		}
	}

	public void LoadDutyCard(int cardId)
	{
		if (cardId == 0)
		{
			if (_itemCtrl != null)
			{
				_itemCtrl.transform.localScale = Vector3.zero;
			}
			return;
		}
		if (_itemCtrl != null)
		{
			_itemCtrl.transform.localScale = Vector3.one;
		}
		if (_itemCtrl == null)
		{
			_itemCtrl = WorkCardItemCtrl.GetItem(CardWorkPos.gameObject);
			_itemCtrl.Show(cardId, (int id) =>
			{
				OnClickCard();
			});
		}
		else
		{
			_itemCtrl.Refresh(cardId);
		}
	}

	public void OnClickAdd()
	{
		if (_refineryCount < _maxRefineryCount)
		{
			_refineryCount++;
			RefreshShowInfo();
		}
	}

	public void OnClickSub()
	{
		if (_refineryCount > 1)
		{
			_refineryCount--;
			RefreshShowInfo();
		}
	}

	public void OnClickCard()
	{
		if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Work)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1130"));
		}
		else
		{
			DutySelectPanelCtrl.Show().Init(PlatformType.Refinery, _childData.Id);
		}
	}

	public void OnClickGetBtn()
	{
		if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Stop)
		{
			StartRefinery();
		}
		else if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Finish)
		{
			GetRefineryRes();
		}
		else if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Work)
		{
			StopRefinery();
		}
		else
		{
			Debug.LogError("当前精炼设施处于未知状态");
		}
	}

	private void StartRefinery()
	{
		if (!_childData.HaveCardDuty())
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1144"));
			return;
		}
		if (_refineryCount > _maxRefineryCount)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("161"));
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("platformId", (object)5);
		dictionary.set_Item("childId", (object)_childData.Id);
		dictionary.set_Item("workCount", (object)_refineryCount);
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_start_child_work", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	private void StopRefinery()
	{
		AlertManager.ShowModal(HotBehaviour.LANG("2181"), () =>
		{
			Dictionary<string, object> data = new Dictionary<string, object>
			{
				["platformId"] = 5,
				["childId"] = _childData.Id
			};
			RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_stop_child_work", data, (object rst) =>
			{
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
			});
		}, null, string.Empty, string.Empty);
	}

	private void GetRefineryRes()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("platformId", (object)5);
		dictionary.set_Item("childId", (object)_childData.Id);
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_finish_child_work", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.get_Item("rst") != null)
			{
				string text = dictionary2.get_Item("rst").ToString();
				if (string.IsNullOrEmpty(text))
				{
					Debug.LogError("领取资源错误");
				}
				else
				{
					CommonResSceneCtrl.inst.ShowItems(text, null, isDrawCard: false);
				}
			}
		}, (string err) =>
		{
			Debug.LogWarning(string.Empty);
		});
	}
}

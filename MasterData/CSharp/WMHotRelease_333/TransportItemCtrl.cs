using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TransportItemCtrl : HotBehaviour
{
	public CanvasGroup BG;

	public Button TransportBtn;

	public Image IndexImage;

	public Text TransportName;

	public Text TransportEngName;

	public Button CardWorkPos1;

	public Button CardWorkPos2;

	public Text CostOilNum;

	public Text RestTime;

	public Text RestDesc;

	public GameObject RewardResParent;

	public GameObject Lock;

	public Text LockText;

	private Dictionary<int, string> _engNameDic = new Dictionary<int, string>
	{
		{ 1, "RYAN" },
		{ 2, "SIBERIA" },
		{ 3, "BRITANNIA" },
		{ 4, "NORTH\nAMERICAN\nUNION" }
	};

	private PlatformChildData _childData;

	private IReadOnlyDictionary<string, string> _childConfig;

	private Coroutine _coroutine;

	private WorkCardItemCtrl _itemCtrl1;

	private WorkCardItemCtrl _itemCtrl2;

	private void Awake()
	{
		CardWorkPos1.onClick.AddListener(OnClickCard);
		CardWorkPos2.onClick.AddListener(OnClickCard);
		TransportBtn.onClick.AddListener(OnClickGetBtn);
	}

	private void OnDestroy()
	{
		CardWorkPos1.onClick.RemoveListener(OnClickCard);
		CardWorkPos2.onClick.RemoveListener(OnClickCard);
		TransportBtn.onClick.RemoveListener(OnClickGetBtn);
	}

	public static TransportItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Infrastructure/TransportItem", -1, string.Empty).GetHotComponent<TransportItemCtrl>();
	}

	public void Init(PlatformChildData childData)
	{
		_childData = childData;
		_childConfig = LogicCache.DicTransportRouteConfig.get_Item(_childData.Id);
		WMResourcesHelper.LoadSpriteToImage(IndexImage, "InfrastructureMainScene", "ysc-sz" + _childData.Id);
		IndexImage.SetNativeSize();
		TransportName.text = _childConfig.get_Item("route_name");
		TransportEngName.text = _engNameDic.get_Item(_childData.Id);
		CostOilNum.text = _childConfig.get_Item("cost_oil");
		LoadResItem();
		RefreshUI();
	}

	private void LoadResItem()
	{
		string[] array = _childConfig.get_Item("transport_production").Split('-');
		CommonResItemCtrl item = CommonResItemCtrl.GetItem(RewardResParent, null);
		item.ShowResUIWithoutCount(array[1], isJump: false);
		item.ShowTransportCanGetNum(int.Parse(array[2]));
	}

	public void LoadDutyCard()
	{
		int cardId = _childData.DutyPosInfos.get_Item(1).CardId;
		if (cardId == 0)
		{
			if (_itemCtrl1 != null)
			{
				_itemCtrl1.transform.localScale = Vector3.zero;
			}
		}
		else if (_itemCtrl1 != null)
		{
			_itemCtrl1.transform.localScale = Vector3.one;
		}
		if (_itemCtrl1 == null)
		{
			_itemCtrl1 = WorkCardItemCtrl.GetItem(CardWorkPos1.gameObject);
			_itemCtrl1.Show(cardId, (int id) =>
			{
				OnClickCard();
			});
		}
		else
		{
			_itemCtrl1.Refresh(cardId);
		}
		int cardId2 = _childData.DutyPosInfos.get_Item(2).CardId;
		if (cardId2 == 0)
		{
			if (_itemCtrl2 != null)
			{
				_itemCtrl2.transform.localScale = Vector3.zero;
			}
			return;
		}
		if (_itemCtrl2 != null)
		{
			_itemCtrl2.transform.localScale = Vector3.one;
		}
		if (_itemCtrl2 == null)
		{
			_itemCtrl2 = WorkCardItemCtrl.GetItem(CardWorkPos2.gameObject);
			_itemCtrl2.Show(cardId2, (int id) =>
			{
				OnClickCard();
			});
		}
		else
		{
			_itemCtrl2.Refresh(cardId2);
		}
	}

	public void RefreshUI()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = null;
		}
		RestDesc.text = HotBehaviour.LANG("1124");
		if (!_childData.IsUnlock)
		{
			RestTime.text = LogicUtils.TimeTo_HHMMSS_Str(int.Parse(_childConfig.get_Item("product_time")) * 60);
			Lock.SetActive(value: true);
			string arg = _childConfig.get_Item("unlock_lv");
			LockText.text = string.Format(HotBehaviour.LANG("1161"), arg);
			RefreshBtnUI("ysc-cfan");
			BG.alpha = 0.5f;
			return;
		}
		Lock.SetActive(value: false);
		BG.alpha = 1f;
		if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Stop)
		{
			RestTime.text = LogicUtils.TimeTo_HHMMSS_Str(int.Parse(_childConfig.get_Item("product_time")) * 60);
			RefreshBtnUI("ysc-cfan");
		}
		else if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Finish)
		{
			RestTime.text = LogicUtils.TimeTo_HHMMSS_Str(0);
			RefreshBtnUI("ysc-sqan");
			RestDesc.text = HotBehaviour.LANG("1109");
		}
		else if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Work)
		{
			RefreshBtnUI("ysc-zzan");
			RestDesc.text = HotBehaviour.LANG("1109");
			if (_coroutine != null)
			{
				StopCoroutine(_coroutine);
			}
			_coroutine = StartCoroutine(ShowWorkCD());
		}
		LoadDutyCard();
	}

	private void RefreshBtnUI(string bgstr)
	{
		WMClientLanguage.SetLanguageTexture(TransportBtn.GetComponent<RawImage>(), "RefineryChange/" + bgstr + ".png", (Texture tex) =>
		{
			TransportBtn.GetComponent<RawImage>().SetNativeSize();
		});
	}

	public void OnClickCard()
	{
		if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Work)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1162"));
		}
		else
		{
			DutySelectPanelCtrl.Show().Init(PlatformType.Transport, _childData.Id);
		}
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

	public void OnClickGetBtn()
	{
		if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Stop)
		{
			StartTrans();
		}
		else if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Finish)
		{
			GetTransRes();
		}
		else if (_childData.WorkState.GetChildWorkState() == PlatformWorkState.Work)
		{
			StopTrans();
		}
		else
		{
			Debug.LogError("当前航线处于未知状态");
		}
	}

	private void StartTrans()
	{
		if (!_childData.HaveCardDuty())
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1144"));
			return;
		}
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		int num = int.Parse(_childConfig.get_Item("cost_oil"));
		if (resourceContainer.GetResById(5004).r_num < num)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("161"));
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("platformId", (object)6);
		dictionary.set_Item("childId", (object)_childData.Id);
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_start_child_work", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	private void StopTrans()
	{
		AlertManager.ShowModal(HotBehaviour.LANG("1194"), () =>
		{
			Dictionary<string, object> data = new Dictionary<string, object>
			{
				["platformId"] = 6,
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

	private void GetTransRes()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("platformId", (object)6);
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

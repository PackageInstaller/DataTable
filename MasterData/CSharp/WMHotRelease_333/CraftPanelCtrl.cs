using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CraftPanelCtrl : WMBaseDialog
{
	public WMScrollGridGroup ScrollGridGroup;

	public List<GameObject> TypeToggleList;

	public RectTransform ResItemParent;

	public GameObject ResItemHideParent;

	public Transform SelectedFrame;

	public RawImage RarityFrameRawImg;

	public RawImage ResIcon;

	public Text CountTitleText;

	public Text CountNumText;

	public Text NameText;

	public RawImage[] NoResFrameRawImgs;

	public GameObject NeedResAnchor;

	public InputField CraftNumInputField;

	public GameObject CannotCraftMask;

	public Transform EffectAnchor;

	private List<int>[] _typeResArr = new List<int>[4];

	private List<CardSubResItemCtrl> _needResItemList = new List<CardSubResItemCtrl>();

	private Dictionary<int, StorageResItemCtrl> _curShowResItemDic = new Dictionary<int, StorageResItemCtrl>();

	private Queue<StorageResItemCtrl> _resItemQueue = new Queue<StorageResItemCtrl>();

	private int _curResId;

	private int _firstSelectResId = -1;

	private ResourceModel _resModel;

	private List<ResourceModel> _perNeedResList;

	private List<int> _craftNeedResIdList;

	private int _curCraftCount = 1;

	private int _curCanCraftMaxCount;

	private Toggle[] _typeToggleArr;

	private List<GameObject> _typeSelectedUI = new List<GameObject>();

	private List<GameObject> _typeDeselectedUI = new List<GameObject>();

	private StorageScene.ResGroupType _curSelectGroup = StorageScene.ResGroupType.None;

	private CallBackString _onSelectRes;

	private GameObject _effect;

	private void Start()
	{
		CraftNumInputField.onValueChanged.AddListener(OnInputCraftNum);
		CountTitleText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, CountTitleText.preferredWidth);
	}

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged += OnResChanged;
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= OnResChanged;
		}
	}

	public static CraftPanelCtrl GetPanel(Transform parent)
	{
		return LogicUtils.AddChild<CraftPanelCtrl>(parent, "ScenePrefabs/Storage/CraftPanel", -1, string.Empty);
	}

	public void Show(Dictionary<int, ResourceModel> allResDic, int firstSelectResId, CallBackString onSelectRes)
	{
		_dialogLogName = "合成界面";
		_firstSelectResId = firstSelectResId;
		_onSelectRes = onSelectRes;
		_typeResArr[0] = CheckCanCraftRes(allResDic, StorageScene.ResGroupType.All);
		_typeResArr[1] = CheckCanCraftRes(allResDic, StorageScene.ResGroupType.Cost);
		_typeResArr[2] = CheckCanCraftRes(allResDic, StorageScene.ResGroupType.Grow);
		_typeResArr[3] = CheckCanCraftRes(allResDic, StorageScene.ResGroupType.Build);
		_typeResArr[0].Sort((int a, int b) => StorageScene.CheckType2(a, b));
		_typeResArr[1].Sort((int a, int b) => StorageScene.CheckType2(a, b));
		_typeResArr[2].Sort((int a, int b) => StorageScene.CheckType2(a, b));
		_typeResArr[3].Sort((int a, int b) => StorageScene.CheckType2(a, b));
		InitUI();
		_typeToggleArr[0].isOn = true;
	}

	private void InitUI()
	{
		_typeToggleArr = new Toggle[TypeToggleList.Count];
		for (int i = 0; i < TypeToggleList.Count; i++)
		{
			_typeToggleArr[i] = TypeToggleList.get_Item(i).GetComponent<Toggle>();
			_typeSelectedUI.Add(_typeToggleArr[i].transform.GetChild(0).gameObject);
			_typeDeselectedUI.Add(_typeToggleArr[i].transform.GetChild(1).gameObject);
		}
		ScrollGridGroup.Init(ShowResItem, HideResItem, RefreshResItemIndex, RefreshResItemPos, RefreshResItemCount);
		_typeToggleArr[0].onValueChanged.AddListener(OnTypeAllChanged);
		SetTypeToggleListener(StorageScene.ResGroupType.Cost, OnTypeCostChanged);
		SetTypeToggleListener(StorageScene.ResGroupType.Grow, OnTypeGrowChanged);
		SetTypeToggleListener(StorageScene.ResGroupType.Build, OnTypeBuildChanged);
	}

	private void SetTypeToggleListener(StorageScene.ResGroupType groupType, UnityAction<bool> callBackBool)
	{
		if (_typeResArr[(int)groupType].Count > 0)
		{
			_typeToggleArr[(int)groupType].onValueChanged.AddListener(callBackBool);
			return;
		}
		_typeToggleArr[(int)groupType].enabled = false;
		_typeToggleArr[(int)groupType].GetComponent<HotBehaviourTrigger>().enabled = true;
	}

	private void ShowNoCraftResTips()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("2147"));
	}

	public static List<int> CheckCanCraftRes(Dictionary<int, ResourceModel> allResDic, StorageScene.ResGroupType group)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ResourceModel> item in allResDic)
		{
			int key = item.Key;
			if (LogicCache.DicResInfo.get_Item(key).get_Item("can_be_crafted") == "1" && (group == StorageScene.ResGroupType.All || int.Parse(LogicCache.DicResInfo.get_Item(key).get_Item("group")) == (int)group))
			{
				list.Add(key);
			}
		}
		return list;
	}

	private void OnTypeAllChanged(bool isActive)
	{
		OnChangedShow(StorageScene.ResGroupType.All, isActive);
	}

	private void OnTypeCostChanged(bool isActive)
	{
		OnChangedShow(StorageScene.ResGroupType.Cost, isActive);
	}

	private void OnTypeGrowChanged(bool isActive)
	{
		OnChangedShow(StorageScene.ResGroupType.Grow, isActive);
	}

	private void OnTypeBuildChanged(bool isActive)
	{
		OnChangedShow(StorageScene.ResGroupType.Build, isActive);
	}

	private void OnChangedShow(StorageScene.ResGroupType groupType, bool isActive)
	{
		if (_curSelectGroup == groupType && isActive)
		{
			return;
		}
		_curSelectGroup = groupType;
		ShowRes(_typeResArr[(int)_curSelectGroup].Count);
		if (isActive)
		{
			_typeSelectedUI.get_Item((int)groupType).SetActive(value: true);
			_typeDeselectedUI.get_Item((int)groupType).SetActive(value: false);
		}
		else
		{
			_typeSelectedUI.get_Item((int)groupType).SetActive(value: false);
			_typeDeselectedUI.get_Item((int)groupType).SetActive(value: true);
		}
		if (_typeResArr[(int)_curSelectGroup].Count == 0)
		{
			SelectedFrame.gameObject.SetActive(value: false);
			return;
		}
		SelectedFrame.gameObject.SetActive(value: true);
		int num = -1;
		int index = 0;
		if (groupType == StorageScene.ResGroupType.All && _firstSelectResId != -1 && _typeResArr[(int)groupType].Contains(_firstSelectResId))
		{
			num = _firstSelectResId;
			index = _typeResArr[(int)groupType].IndexOf(_firstSelectResId);
			_firstSelectResId = -1;
		}
		else
		{
			num = _typeResArr[(int)groupType].get_Item(0);
		}
		if (_curShowResItemDic.ContainsKey(num))
		{
			_curShowResItemDic.get_Item(num).OnClickResItem();
			return;
		}
		SelectedFrame.localPosition = ScrollGridGroup.GetIndexPos(index);
		ShowResCraftInfo(num);
		if (_onSelectRes != null)
		{
			_onSelectRes(num.ToString());
		}
	}

	public void ForceSelectRes(int resId)
	{
		if (_curSelectGroup != StorageScene.ResGroupType.All)
		{
			_firstSelectResId = resId;
			_typeToggleArr[0].isOn = true;
		}
		else
		{
			if (_curResId == resId)
			{
				return;
			}
			if (_curShowResItemDic.ContainsKey(resId))
			{
				_curShowResItemDic.get_Item(resId).OnClickResItem();
				return;
			}
			SelectedFrame.localPosition = ScrollGridGroup.GetIndexPos(_typeResArr[0].IndexOf(resId));
			ShowResCraftInfo(resId);
			if (_onSelectRes != null)
			{
				_onSelectRes(resId.ToString());
			}
		}
	}

	private void ShowRes(int resCount)
	{
		if (_curShowResItemDic.Count > 0)
		{
			foreach (KeyValuePair<int, StorageResItemCtrl> item in _curShowResItemDic)
			{
				StorageResItemCtrl value = item.Value;
				value.SetParent(ResItemHideParent.transform);
				_resItemQueue.Enqueue(value);
			}
			_curShowResItemDic.Clear();
		}
		ScrollGridGroup.RefreshShow(resCount);
	}

	private void ShowResItem(int index, Vector2 pos, ScrollRect scroll)
	{
		int resId = _typeResArr[(int)_curSelectGroup].get_Item(index);
		StorageResItemCtrl storageResItemCtrl;
		if (_curShowResItemDic.ContainsKey(index))
		{
			storageResItemCtrl = _curShowResItemDic.get_Item(index);
		}
		else
		{
			storageResItemCtrl = GetResItem();
			storageResItemCtrl.SetParent(ResItemParent);
			_curShowResItemDic.Add(index, storageResItemCtrl);
		}
		storageResItemCtrl.SetLocalPosition(pos);
		storageResItemCtrl.Init(resId, (int id) =>
		{
			if (id != _curResId)
			{
				SelectedFrame.localPosition = pos;
				ShowResCraftInfo(id);
				if (_onSelectRes != null)
				{
					_onSelectRes(id.ToString());
				}
			}
		});
	}

	private void HideResItem(int index)
	{
		if (_curShowResItemDic.ContainsKey(index))
		{
			StorageResItemCtrl storageResItemCtrl = _curShowResItemDic.get_Item(index);
			storageResItemCtrl.SetParent(ResItemHideParent.transform);
			_resItemQueue.Enqueue(storageResItemCtrl);
			_curShowResItemDic.Remove(index);
		}
	}

	private void RefreshResItemIndex(int index, int newIndex, Vector2 pos)
	{
		if (_curShowResItemDic.ContainsKey(index))
		{
			StorageResItemCtrl storageResItemCtrl = _curShowResItemDic.get_Item(index);
			storageResItemCtrl.Refresh(pos);
			_curShowResItemDic.Remove(index);
			_curShowResItemDic.Add(newIndex, storageResItemCtrl);
		}
	}

	private void RefreshResItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		StorageResItemCtrl storageResItemCtrl = _curShowResItemDic.get_Item(index);
		storageResItemCtrl.Refresh(pos);
	}

	private void RefreshResItemCount(int index)
	{
		StorageResItemCtrl storageResItemCtrl = _curShowResItemDic.get_Item(index);
		storageResItemCtrl.RefreshCount();
	}

	private StorageResItemCtrl GetResItem()
	{
		if (_resItemQueue.Count == 0)
		{
			return StorageResItemCtrl.GetItemCraft(ResItemHideParent);
		}
		return _resItemQueue.Dequeue();
	}

	private void OnResChanged(ResourceModel resModel)
	{
		int r_id = resModel.r_id;
		if (int.Parse(LogicCache.DicResInfo.get_Item(r_id).get_Item("group")) == 0 || resModel.r_type == 1 || resModel.r_type == 6)
		{
			return;
		}
		if (r_id == _curResId || _craftNeedResIdList.Contains(r_id))
		{
			ShowResCraftInfo(_curResId, (r_id == _curResId) ? 1 : _curCraftCount);
		}
		if (!_typeResArr[(int)_curSelectGroup].Contains(r_id))
		{
			return;
		}
		for (int i = 0; i < _typeResArr[(int)_curSelectGroup].Count; i++)
		{
			if (_typeResArr[(int)_curSelectGroup].get_Item(i) == r_id)
			{
				ScrollGridGroup.TryRefreshOneItem(i);
				break;
			}
		}
	}

	private void ShowResCraftInfo(int resId, int craftCount = 1)
	{
		if (_curResId != resId)
		{
			_curResId = resId;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(resId);
			NameText.text = readOnlyDictionary.get_Item("name");
			LogicUtils.LoadTextureToRawImageSync(RarityFrameRawImg, "Textures/Storage/ui-hc-dk" + readOnlyDictionary.get_Item("rarity") + ".png");
			RarityFrameRawImg.enabled = true;
			LogicUtils.LoadTextureToRawImageSync(ResIcon, "Textures/ResTexture/Res168/" + readOnlyDictionary.get_Item("img") + ".png");
			ResIcon.SetNativeSize();
			ResIcon.enabled = true;
			GetCraft1NeedResList(readOnlyDictionary.get_Item("craft_need_resources"));
		}
		_resModel = ClientCache.GetResourceContainer().GetResById(resId);
		CountNumText.text = _resModel.r_num.ToString();
		CountNumText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, CountNumText.preferredWidth);
		_curCraftCount = craftCount;
		CraftNumInputField.text = craftCount.ToString();
		RefreshCraftNeedResUI();
		_curCanCraftMaxCount = CaculateCurCanCraftMaxCount();
		CannotCraftMask.SetActive(_curCanCraftMaxCount <= 0);
	}

	private int CaculateCurCanCraftMaxCount()
	{
		int num = 0;
		foreach (ResourceModel perNeedRes in _perNeedResList)
		{
			long r_num = ClientCache.GetResourceContainer().GetResById(perNeedRes.r_id).r_num;
			long r_num2 = perNeedRes.r_num;
			int num2 = Mathf.FloorToInt(r_num / r_num2);
			if (num2 == 0)
			{
				num = 0;
				break;
			}
			if (num == 0)
			{
				num = num2;
			}
			else if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	private void GetCraft1NeedResList(string craftNeedResStr)
	{
		_perNeedResList = new List<ResourceModel>();
		_craftNeedResIdList = new List<int>();
		string[] array = craftNeedResStr.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text))
			{
				ResourceModel resourceModel = new ResourceModel();
				string[] array3 = text.Split('-');
				resourceModel.r_type = int.Parse(array3[0]);
				resourceModel.r_id = int.Parse(array3[1]);
				resourceModel.r_num = long.Parse(array3[2]);
				_perNeedResList.Add(resourceModel);
				_craftNeedResIdList.Add(resourceModel.r_id);
			}
		}
	}

	private void RefreshCraftNeedResUI()
	{
		for (int i = 0; i < 3; i++)
		{
			if (i < _perNeedResList.Count)
			{
				string resStr = _perNeedResList.get_Item(i).r_type + "-" + _perNeedResList.get_Item(i).r_id + "-" + _perNeedResList.get_Item(i).r_num * _curCraftCount;
				if (i < _needResItemList.Count)
				{
					_needResItemList.get_Item(i).Init(resStr, useNormalBg: false);
					_needResItemList.get_Item(i).gameObject.SetActive(value: true);
				}
				else
				{
					_needResItemList.Add(CardSubResItemCtrl.Show(NeedResAnchor, resStr, useNormalBg: false));
				}
				if (i > 0)
				{
					NoResFrameRawImgs[i - 1].enabled = false;
				}
			}
			else
			{
				if (i < _needResItemList.Count)
				{
					_needResItemList.get_Item(i).gameObject.SetActive(value: false);
				}
				NoResFrameRawImgs[i - 1].enabled = true;
			}
		}
	}

	private void CheckCraftCountChangeThenRefreshUI(int count)
	{
		int curCraftCount = _curCraftCount;
		int num = Mathf.Clamp(count, 1, (_curCanCraftMaxCount == 0) ? 1 : _curCanCraftMaxCount);
		if (CraftNumInputField.text != num.ToString())
		{
			CraftNumInputField.text = num.ToString();
		}
		if (curCraftCount != num)
		{
			_curCraftCount = num;
			RefreshCraftNeedResUI();
		}
	}

	private void OnClickSub()
	{
		CheckCraftCountChangeThenRefreshUI(_curCraftCount - 1);
	}

	private void OnClickAdd()
	{
		CheckCraftCountChangeThenRefreshUI(_curCraftCount + 1);
	}

	private void OnClickSetMaxNum()
	{
		CheckCraftCountChangeThenRefreshUI(_curCanCraftMaxCount);
	}

	private void OnInputCraftNum(string inputStr)
	{
		int count = ((string.IsNullOrEmpty(inputStr) || inputStr.StartsWith("-") || int.Parse(inputStr) <= 0) ? 1 : int.Parse(inputStr));
		CheckCraftCountChangeThenRefreshUI(count);
	}

	private void OnClickCraft()
	{
		if (_curCanCraftMaxCount == 0)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("resType", (object)_resModel.r_type);
		dictionary.set_Item("resId", (object)_curResId);
		dictionary.set_Item("craftNumber", (object)_curCraftCount);
		RpcClient.inst.RpcWait("main.logic_res.on_craftResource", dictionary, (object rst) =>
		{
			if ((bool)_effect)
			{
				_effect.SetActive(value: false);
				_effect.SetActive(value: true);
				GameAudioManger.Inst.PlayAudioByName("g_ui_synthesis_Play");
			}
			else
			{
				_effect = Common.AddChild(EffectAnchor, "Effect/UIEffect/Craft/ui_effect_CraftPanel").gameObject;
				GameAudioManger.Inst.PlayAudioByName("g_ui_synthesis_Play");
			}
			WMTimer.Delay(1.2f, () =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				ResFinalData data = new ResFinalData
				{
					ResList = (dictionary2.get_Item("resList") as List<object>)
				};
				CommonResSceneCtrl.inst.ShowAll(data, null, isDrawCard: false, HotBehaviour.LANG("2150"));
			});
		}, (string err) =>
		{
			Debug.LogError("CraftPanelCtrl.OnClickCraft error: " + err);
			AlertManager.ShowMini(err);
		});
	}

	private void OnClickExplan()
	{
	}
}

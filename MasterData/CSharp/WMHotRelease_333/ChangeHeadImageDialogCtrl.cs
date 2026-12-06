using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeHeadImageDialogCtrl : HotBehaviour
{
	public Text GetMethod;

	public Text GetTime;

	public Transform HeadImageAll;

	public LayoutElement ItemLayoutElement;

	public Transform RoleHeadImage;

	public Transform BadgeHeadImage;

	public Transform HeadImageGroup;

	public Transform RoleHeadImageGroup;

	public Transform BadgeHeadImageGroup;

	public Transform HeadImage;

	public GameObject IsUse;

	public GameObject IsChoose;

	public Text GetDate;

	public ChangeOrderingMethodBtnCtrl getTime;

	public ChangeOrderingMethodBtnCtrl role;

	public ChangeOrderingMethodBtnCtrl badge;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _config;

	private HeadImageItemCtrl _hIICtrl;

	private int _lastSelectId;

	private int _orderId;

	private int _selectHeadId;

	private int _chooseId;

	private bool _canChange;

	private Dictionary<string, object> _headDic = new Dictionary<string, object>();

	private List<int> _headList = new List<int>();

	private List<HeadImageItemCtrl> _headImageItemList = new List<HeadImageItemCtrl>();

	private CallBackInt _onClick;

	private List<string> _headId = new List<string>();

	private int _sortOne;

	private int _sortTwo;

	public static ChangeHeadImageDialogCtrl GetDialog(Transform parent)
	{
		return LogicUtils.AddChild<ChangeHeadImageDialogCtrl>(parent, "ScenePrefabs/PersonalInfo/ChangeHeadImageDialog.prefab", -1, string.Empty);
	}

	public void Init(Dictionary<string, object> headDic, int selectHeadId, CallBackInt onClick)
	{
		_onClick = onClick;
		_selectHeadId = selectHeadId;
		_headDic = headDic;
		_config = LogicCache.DicHeadImageInfos;
		object value = 0;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in _config)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = _config.get_Item(item.Key);
			if (readOnlyDictionary.get_Item("initial_acquisition") == "1" && !_headDic.ContainsKey(readOnlyDictionary.get_Item("id")))
			{
				_headDic.Add(readOnlyDictionary.get_Item("id"), value);
			}
		}
		ItemLayoutElement.minHeight = HeadImageAll.GetComponent<RectTransform>().rect.size.y;
		_hIICtrl = HeadImageItemCtrl.GetItem(HeadImage);
		getTime.Init(OnGetTimeBtnChangeDSC, OnGetTimeBtnChangeASC);
		role.Init(OnRoleBtnChangeDSC, OnRoleBtnChangeASC);
		badge.Init(OnBadgeBtnChangeDSC, OnBadgeBtnChangeASC);
		getTime.BtnToggle.isOn = true;
		GetDate.text = _headDic.get_Item(selectHeadId.ToString()) as string;
	}

	public void GetHeadImage(Transform Head)
	{
		_headId.Sort(Sort);
		foreach (string item2 in _headId)
		{
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardCommanderConfig = LogicCache.DicCardCommanderConfig;
			if (dicCardCommanderConfig.ContainsKey(int.Parse(_config.get_Item(int.Parse(item2)).get_Item("param"))))
			{
				PlayerModel model = LocalPlayer.inst.model;
				if (_config.get_Item(int.Parse(item2)).get_Item("param") != model.commander_clothes)
				{
					continue;
				}
			}
			int num = int.Parse(item2);
			_headList.Add(num);
			HeadImageItemCtrl item = HeadImageItemCtrl.GetItem(Head);
			IReadOnlyDictionary<string, string> headImageInfo = _config.get_Item(num);
			if (num == _selectHeadId)
			{
				IsUse.SetActive(value: true);
				IsUse.transform.SetParent(item.transform);
				IsUse.transform.localPosition = new Vector3(0f, 0f, 0f);
			}
			item.Show(headImageInfo, _orderId, (int tempId, int orderId) =>
			{
				if (tempId == _selectHeadId)
				{
					IsChoose.SetActive(value: false);
				}
				else
				{
					IsChoose.SetActive(value: true);
					IsChoose.transform.SetParent(_headImageItemList.get_Item(orderId).transform);
					IsChoose.transform.localPosition = new Vector3(0f, 0f, 0f);
				}
				RefreshHeadImage(tempId);
				_lastSelectId = orderId;
			});
			_headImageItemList.Add(item);
			_orderId++;
		}
		RefreshHeadImage(_selectHeadId);
	}

	private void RefreshHeadImage(int tempId)
	{
		_canChange = false;
		_hIICtrl.Show(_config.get_Item(tempId), 0, null);
		GetMethod.text = _config.get_Item(tempId).get_Item("get_method").ToString();
		_hIICtrl.gameObject.DestroyComponent<HotBehaviourTrigger>();
		if (!_headList.Contains(tempId))
		{
			GetDate.text = null;
		}
		else if (tempId == _selectHeadId)
		{
			GetDate.text = _headDic.get_Item(tempId.ToString()) as string;
			IsUse.gameObject.SetActive(value: true);
		}
		else if (_headList.Contains(tempId))
		{
			IsUse.gameObject.SetActive(value: false);
			GetDate.text = _headDic.get_Item(tempId.ToString()) as string;
			_canChange = true;
			_chooseId = tempId;
		}
	}

	public void OnClickChangeHead()
	{
		if (!_canChange)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("headId", (object)_chooseId);
		RpcClient.inst.RpcWait("main.logic_player_information.on_change_head", dictionary, (object rst) =>
		{
			_canChange = false;
			_selectHeadId = _chooseId;
			IsChoose.SetActive(value: false);
			IsUse.transform.SetParent(_headImageItemList.get_Item(_lastSelectId).transform);
			IsUse.transform.localPosition = new Vector3(0f, 0f, 0f);
			if (_onClick != null)
			{
				_onClick(_selectHeadId);
			}
			OnClickMask();
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void OnGetTimeBtnChangeASC()
	{
		_sortOne = -1;
		_sortTwo = 1;
		OnGetTimeBtnChange(isOn: true);
	}

	private void OnGetTimeBtnChangeDSC(bool isOn)
	{
		_sortOne = 1;
		_sortTwo = -1;
		OnGetTimeBtnChange(isOn);
	}

	private void OnRoleBtnChangeASC()
	{
		_sortOne = -1;
		_sortTwo = 1;
		OnRoleBtnChange(isOn: true);
	}

	private void OnRoleBtnChangeDSC(bool isOn)
	{
		_sortOne = 1;
		_sortTwo = -1;
		OnRoleBtnChange(isOn);
	}

	private void OnBadgeBtnChangeASC()
	{
		_sortOne = -1;
		_sortTwo = 1;
		OnBadgeBtnChange(isOn: true);
	}

	private void OnBadgeBtnChangeDSC(bool isOn)
	{
		_sortOne = 1;
		_sortTwo = -1;
		OnBadgeBtnChange(isOn);
	}

	private void OnGetTimeBtnChange(bool isOn)
	{
		if (isOn)
		{
			IsChoose.transform.SetParent(GetDate.transform);
			IsUse.transform.SetParent(GetDate.transform);
			IsUse.gameObject.SetActive(value: true);
			_headId.Clear();
			Common.ClearChilds(HeadImageGroup);
			HeadImageAll.gameObject.SetActive(value: true);
			foreach (KeyValuePair<string, object> item in _headDic)
			{
				_headId.Add(item.Key);
			}
			GetHeadImage(HeadImageGroup);
		}
		else
		{
			HeadImageAll.gameObject.SetActive(value: false);
			IsUse.gameObject.SetActive(value: true);
			IsChoose.gameObject.SetActive(value: false);
		}
	}

	private void OnRoleBtnChange(bool isOn)
	{
		if (isOn)
		{
			IsChoose.transform.SetParent(GetDate.transform);
			IsUse.transform.SetParent(GetDate.transform);
			IsUse.gameObject.SetActive(value: true);
			_headId.Clear();
			foreach (KeyValuePair<string, object> item in _headDic)
			{
				if (int.Parse(_config.get_Item(int.Parse(item.Key)).get_Item("sort").ToString()) == 0)
				{
					_headId.Add(item.Key);
				}
			}
			Common.ClearChilds(RoleHeadImageGroup);
			RoleHeadImage.gameObject.SetActive(value: true);
			GetHeadImage(RoleHeadImageGroup);
		}
		else
		{
			RoleHeadImage.gameObject.SetActive(value: false);
			IsUse.gameObject.SetActive(value: true);
			IsChoose.gameObject.SetActive(value: false);
		}
	}

	private void OnBadgeBtnChange(bool isOn)
	{
		if (isOn)
		{
			IsChoose.transform.SetParent(GetDate.transform);
			IsUse.transform.SetParent(GetDate.transform);
			IsUse.gameObject.SetActive(value: true);
			_headId.Clear();
			foreach (KeyValuePair<string, object> item in _headDic)
			{
				if (int.Parse(_config.get_Item(int.Parse(item.Key)).get_Item("sort").ToString()) == 1)
				{
					_headId.Add(item.Key);
				}
			}
			Common.ClearChilds(BadgeHeadImageGroup);
			BadgeHeadImage.gameObject.SetActive(value: true);
			GetHeadImage(BadgeHeadImageGroup);
		}
		else
		{
			BadgeHeadImage.gameObject.SetActive(value: false);
			IsUse.gameObject.SetActive(value: true);
			IsChoose.gameObject.SetActive(value: false);
		}
	}

	private int Sort(string a, string b)
	{
		if (_headDic.get_Item(b).ToString() == "0")
		{
			return _sortOne;
		}
		if (_headDic.get_Item(a).ToString() == "0")
		{
			return _sortTwo;
		}
		string[] array = _headDic.get_Item(a).ToString().Split('-');
		int num = int.Parse(array[0] + array[1] + array[2]);
		string[] array2 = _headDic.get_Item(b).ToString().Split('-');
		int num2 = int.Parse(array2[0] + array2[1] + array2[2]);
		if (int.Parse(_config.get_Item(int.Parse(a)).get_Item("sort")) < int.Parse(_config.get_Item(int.Parse(b)).get_Item("sort")))
		{
			return _sortTwo;
		}
		if (int.Parse(_config.get_Item(int.Parse(a)).get_Item("sort")) < int.Parse(_config.get_Item(int.Parse(b)).get_Item("sort")))
		{
			return _sortOne;
		}
		if (num < num2)
		{
			return _sortOne;
		}
		if (num > num2)
		{
			return _sortTwo;
		}
		if (int.Parse(_config.get_Item(int.Parse(a)).get_Item("param")) < int.Parse(_config.get_Item(int.Parse(b)).get_Item("param")))
		{
			return _sortTwo;
		}
		if (int.Parse(_config.get_Item(int.Parse(a)).get_Item("param")) > int.Parse(_config.get_Item(int.Parse(b)).get_Item("param")))
		{
			return _sortOne;
		}
		return 0;
	}

	public void OnClickMask()
	{
		HotBehaviour.DestroyImmediate(gameObject);
	}
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeClothesCtrl : WMBaseDialog
{
	public GameObject parent;

	private int _selectHeadId;

	private List<int> _headList = new List<int>();

	private int _orderId;

	public GameObject IsUse;

	public Text Title;

	public Text Describe;

	private bool _canChange;

	public GameObject IsChoose;

	private int _lastSelectId;

	private int _chooseId;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _commonderHeadDic;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _configParam;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _configId;

	private Dictionary<int, bool> _headDic = new Dictionary<int, bool>();

	private string _commanderHeadId;

	private CallBackInt _onClick;

	private List<HeadImageItemCtrl> _headImageItemList = new List<HeadImageItemCtrl>();

	private CallBackInt _commanderClotherId;

	private Dictionary<string, object> _headDicAll;

	private CallBackString _back;

	public const string CookieKey_CommanderIdList = "HasSelectSkinCmdIdList";

	public static ChangeClothesCtrl GetDialog(Transform parent)
	{
		ChangeClothesCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/PersonalInfo/ChangeClothes", -1, string.Empty).GetHotComponent<ChangeClothesCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(Dictionary<string, object> headDic, string commanderId, CallBackInt onClick, CallBackInt commanderClotherId, CallBackString back)
	{
		_headDicAll = headDic;
		_onClick = onClick;
		_back = back;
		_commanderClotherId = commanderClotherId;
		_commanderHeadId = commanderId;
		_commonderHeadDic = LogicCache.DicCardCommanderConfig;
		_configParam = LogicCache.DicHeadImageParam;
		_configId = LogicCache.DicHeadImageInfos;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in _commonderHeadDic)
		{
			if (!(_commonderHeadDic.get_Item(item.Key).get_Item("is_open_skin") == "0"))
			{
				if (_configParam.ContainsKey(item.Key) && _headDicAll.ContainsKey(_configParam.get_Item(item.Key).get_Item("id")))
				{
					list.Add(_configParam.get_Item(item.Key).get_Item("id").ToString());
				}
				else
				{
					list2.Add(_configParam.get_Item(item.Key).get_Item("id").ToString());
				}
			}
		}
		list.Sort(Sort);
		foreach (string item2 in list)
		{
			_headDic.Add(int.Parse(_configId.get_Item(int.Parse(item2)).get_Item("param")), value: true);
		}
		foreach (string item3 in list2)
		{
			_headDic.Add(int.Parse(_configId.get_Item(int.Parse(item3)).get_Item("param")), value: false);
		}
		ShowCommonderHead();
	}

	private void ShowCommonderHead()
	{
		IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> headName = LogicCache.DicCardPictureConfig;
		List<object> list = WMJson.Deserialize(Cookie.GetPrivate("HasSelectSkinCmdIdList")) as List<object>;
		List<int> selectedIdList = new List<int>();
		if (list != null)
		{
			foreach (object item in list)
			{
				selectedIdList.Add(int.Parse(item.ToString()));
			}
		}
		foreach (KeyValuePair<int, bool> item2 in _headDic)
		{
			int cardId = item2.Key;
			HeadImageItemCtrl hiiCtrl = HeadImageItemCtrl.GetItem(parent.transform);
			if (!item2.Value)
			{
				string text = "no";
				PlayerModel model = LocalPlayer.inst.model;
				if (model.sex == 1)
				{
					text += "_f";
				}
				WMResourcesHelper.LoadTextureToRawImage(hiiCtrl.HeadImage, "Textures/CardFace/zqbd-tx-fg/zqbd-tx-fg_" + text + ".png", (Texture texture) =>
				{
					hiiCtrl.HeadImage.SetNativeSize();
				});
				hiiCtrl.Name.gameObject.SetActive(value: true);
				hiiCtrl.NameText.text = "-";
				hiiCtrl.Lock.SetActive(value: true);
				hiiCtrl.GetCardId(cardId);
				continue;
			}
			IReadOnlyDictionary<string, string> readOnlyDictionary = _configParam.get_Item(cardId);
			_headList.Add(int.Parse(readOnlyDictionary.get_Item("id")));
			if (cardId == int.Parse(_commanderHeadId))
			{
				IsUse.SetActive(value: true);
				IsUse.transform.transform.SetParent(hiiCtrl.transform);
				IsUse.transform.localPosition = new Vector3(0f, 0f, 0f);
			}
			hiiCtrl.Name.gameObject.SetActive(value: true);
			hiiCtrl.NameText.text = headName.get_Item(cardId.ToString()).get_Item(0).get_Item("aide_picture_name");
			bool showRp = _commonderHeadDic.get_Item(cardId).get_Item("is_open_skin") != "0" && _commonderHeadDic.get_Item(cardId).get_Item("create_add") != "1" && !selectedIdList.Contains(cardId);
			hiiCtrl.Show(readOnlyDictionary, _orderId, (int tempId, int orderId) =>
			{
				hiiCtrl.HideRedPoint();
				if (showRp)
				{
					selectedIdList.Add(cardId);
					Cookie.SetPrivate("HasSelectSkinCmdIdList", WMJson.Serialize(selectedIdList));
				}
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
				RefreshHeadImage(tempId, cardId);
				Title.text = headName.get_Item(cardId.ToString()).get_Item(0).get_Item("aide_picture_name");
				Describe.text = headName.get_Item(cardId.ToString()).get_Item(0).get_Item("aide_picture_explain");
				_lastSelectId = orderId;
			}, cardId, showRp);
			_headImageItemList.Add(hiiCtrl);
			_orderId++;
		}
		Title.text = headName.get_Item(_commanderHeadId).get_Item(0).get_Item("aide_picture_name");
		Describe.text = headName.get_Item(_commanderHeadId).get_Item(0).get_Item("aide_picture_explain");
	}

	private void RefreshHeadImage(int tempId, int id)
	{
		_canChange = false;
		_canChange = true;
		_chooseId = tempId;
		if (_headList.Contains(tempId) && tempId != _selectHeadId && _headList.Contains(tempId))
		{
			_canChange = true;
			IsUse.gameObject.SetActive(value: false);
			_chooseId = tempId;
			if (_onClick != null)
			{
				_onClick(id);
			}
		}
	}

	public void OnClickChangeHead()
	{
		if (!_canChange)
		{
			ClickReturn();
			return;
		}
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> head = LogicCache.DicHeadImageInfos;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("skinId", (object)head.get_Item(_chooseId).get_Item("param"));
		RpcClient.inst.RpcWait("main.logic_player_information.on_change_commander", dictionary, (object rst) =>
		{
			_canChange = false;
			IsChoose.gameObject.SetActive(value: false);
			_selectHeadId = int.Parse(head.get_Item(_chooseId).get_Item("param").ToString());
			IsUse.gameObject.SetActive(value: true);
			IsUse.transform.transform.SetParent(_headImageItemList.get_Item(_lastSelectId).transform);
			IsUse.transform.localPosition = new Vector3(0f, 0f, 0f);
			if (_commanderClotherId != null)
			{
				_commanderClotherId(_selectHeadId);
			}
			ClickReturn();
			PlayerModel model = LocalPlayer.inst.model;
			model.commander_clothes = head.get_Item(_chooseId).get_Item("param");
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private int Sort(string a, string b)
	{
		string[] array = _headDicAll.get_Item(a).ToString().Split('-');
		int num = int.Parse(array[0] + array[1] + array[2]);
		string[] array2 = _headDicAll.get_Item(b).ToString().Split('-');
		int num2 = int.Parse(array2[0] + array2[1] + array2[2]);
		if (num < num2)
		{
			return 1;
		}
		if (num > num2)
		{
			return -1;
		}
		return 0;
	}

	public void ClickReturn()
	{
		IsUse.gameObject.SetActive(value: true);
		IsChoose.gameObject.SetActive(value: false);
		if (_back != null)
		{
			_back("Info");
		}
	}

	public void OnClickReturnMainscene()
	{
		if (WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene)
		{
			ClickReturn();
			return;
		}
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.MainScene);
	}
}

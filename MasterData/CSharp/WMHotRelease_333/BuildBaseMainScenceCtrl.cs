using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BuildBaseMainScenceCtrl : WMBaseScene
{
	public Text LMB;

	public Text DL;

	public Text GT;

	public GameObject Group;

	public ScrollRect Scroll;

	public Transform Optation;

	public Toggle CheckToggle;

	public Toggle ExchangeToggle;

	public Toggle ProductToggle;

	public BuildBaseOptationPanelCtrl OptationPanelCtrl;

	public BuildMenuCtrl BuildMenu;

	public Slider SliderScar;

	public float Min = 0.4f;

	public float MaxAddScale = 1.5f;

	private List<string> _postion = new List<string>();

	private Dictionary<string, BuildEmptyPlatformItemCtrl> _platformPostions = new Dictionary<string, BuildEmptyPlatformItemCtrl>();

	private Dictionary<string, BuildPlatformItemCtrl> _platformItems = new Dictionary<string, BuildPlatformItemCtrl>();

	private List<object> _platformUUID;

	private Dictionary<string, object> _platformDic;

	private Vector2 _optationPostion;

	private Vector2 _buildMenuePostion;

	private int _maxPower;

	private int _platformCount;

	private bool beforeCheck;

	private bool beforeExchange;

	private bool beforeProduct;

	private bool isShowMenu;

	private string _nowChoseId = string.Empty;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_getPlayerInfrastructureInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("infrastructureInfo") as Dictionary<string, object>;
			_maxPower = int.Parse(dictionary.get_Item("maxPower").ToString());
			RefreshResInfo();
			_platformUUID = dictionary2.get_Item("platformUUID") as List<object>;
			_platformDic = dictionary2.get_Item("platformDic") as Dictionary<string, object>;
			_platformCount = int.Parse(dictionary2.get_Item("platform_count").ToString());
			InitScene();
		}, (string err) =>
		{
			Debug.LogWarning(string.Empty);
		});
	}

	private void RefreshResInfo()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(4001);
		LMB.text = LogicUtils.ConvertResNumToString(resById.r_num);
		ResourceModel resById2 = resourceContainer.GetResById(5003);
		DL.text = LogicUtils.ConvertResNumToString(resById2.r_num) + "/" + _maxPower;
		ResourceModel resById3 = resourceContainer.GetResById(5004);
		GT.text = LogicUtils.ConvertResNumToString(resById3.r_num);
	}

	private void InitScene()
	{
		Group.GetComponent<GridLayoutGroup>().constraintCount = _platformCount;
		for (int i = 0; i < _platformCount; i++)
		{
			for (int j = 0; j < _platformCount; j++)
			{
				string text = i + "," + j;
				BuildEmptyPlatformItemCtrl item = BuildEmptyPlatformItemCtrl.GetItem(Group, text);
				item.Init(CloseAllEmpty, BuildNewPlatform, ChangeAllPlatformMove);
				_platformPostions.Add(text, item);
			}
		}
		for (int k = 0; k < _platformUUID.Count; k++)
		{
			string key = _platformUUID.get_Item(k).ToString();
			Dictionary<string, object> dictionary = _platformDic.get_Item(key) as Dictionary<string, object>;
			string key2 = dictionary.get_Item("postion").ToString();
			if (_platformPostions.ContainsKey(key2))
			{
				BuildPlatformItemCtrl item2 = BuildPlatformItemCtrl.GetItem(_platformPostions.get_Item(key2).gameObject);
				item2.Show(dictionary, Scroll, ShowInfoPanel, RefreshProduction, ChangeAllPlatformMove);
				_platformItems.Add(key, item2);
			}
		}
		_optationPostion = Optation.localPosition;
		BuildMenu.Show(OpenAllEmpty);
		_buildMenuePostion = BuildMenu.transform.localPosition;
		CheckToggle.onValueChanged.AddListener(ToggleCheckChanged);
		ExchangeToggle.onValueChanged.AddListener(ToggleExchangeChanged);
		ProductToggle.onValueChanged.AddListener(ToggleProductChanged);
		if (HotApp.inst.IsEditor)
		{
			SliderScar.gameObject.SetActive(value: true);
		}
		SliderScar.onValueChanged.AddListener(OnChange);
	}

	private void OnChange(float arg0)
	{
		float num = Min + arg0 * MaxAddScale;
		Group.transform.localScale = Vector2.one * num;
	}

	private void ToggleCheckChanged(bool isOn)
	{
		CheckToggle.transform.GetChild(0).gameObject.SetActive(isOn);
		if (isOn && (!isOn || !beforeCheck))
		{
			OptationPanelCtrl.ShowCheckPanel();
		}
	}

	private void ToggleExchangeChanged(bool isOn)
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1136"));
	}

	private void ToggleProductChanged(bool isOn)
	{
		ProductToggle.transform.GetChild(0).gameObject.SetActive(isOn);
		if (isOn && (!isOn || !beforeProduct))
		{
			OptationPanelCtrl.ShowProductPanel();
		}
	}

	public void OnClickBuildMenu()
	{
		BuildMenu.HideAll();
		if (!isShowMenu)
		{
			BuildMenu.transform.DOLocalMoveX(716f, 0.3f);
			isShowMenu = true;
		}
		else
		{
			BuildMenu.transform.DOLocalMoveX(_buildMenuePostion.x, 0.3f);
			isShowMenu = false;
		}
	}

	public void OpenAllEmpty(int id)
	{
		foreach (KeyValuePair<string, BuildEmptyPlatformItemCtrl> platformPostion in _platformPostions)
		{
			platformPostion.Value.GetPlatformId(id);
			platformPostion.Value.ChangeBuildToggle(canBuild: true);
		}
	}

	public void CloseAllEmpty()
	{
		foreach (KeyValuePair<string, BuildEmptyPlatformItemCtrl> platformPostion in _platformPostions)
		{
			platformPostion.Value.ChangeBuildToggle(canBuild: false);
		}
	}

	private void ShowInfoPanel(string uuid)
	{
		if (!(_nowChoseId == uuid))
		{
			_nowChoseId = uuid;
			Optation.DOLocalMoveX(_optationPostion.x, 0.3f).OnComplete(() =>
			{
				Optation.DOLocalMoveX(0f, 0.5f);
				ToggleCheckChanged(isOn: false);
				ToggleProductChanged(isOn: false);
			});
			Dictionary<string, object> dictionary = _platformDic.get_Item(uuid) as Dictionary<string, object>;
			int id = int.Parse(dictionary.get_Item("id").ToString());
			ChangeTogglesById(id);
			OptationPanelCtrl.Init(dictionary, HideInfoPanel, RefreshOil, RefreshPlatformInfo, RemovePlatform);
		}
	}

	private void ChangeTogglesById(int id)
	{
		switch (id)
		{
		case 1:
			ProductToggle.gameObject.SetActive(value: false);
			break;
		case 2:
			ProductToggle.gameObject.SetActive(value: true);
			break;
		case 3:
			ProductToggle.gameObject.SetActive(value: false);
			break;
		case 4:
			ProductToggle.gameObject.SetActive(value: false);
			break;
		}
	}

	public void HideInfoPanel()
	{
		_nowChoseId = string.Empty;
		Optation.DOLocalMoveX(_optationPostion.x, 0.3f);
		ToggleCheckChanged(isOn: false);
		ToggleProductChanged(isOn: false);
	}

	private void RefreshProduction()
	{
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_getPlayerInfrastructureInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("infrastructureInfo") as Dictionary<string, object>;
			_maxPower = int.Parse(dictionary.get_Item("maxPower").ToString());
			RefreshResInfo();
			_platformDic = dictionary2.get_Item("platformDic") as Dictionary<string, object>;
		}, (string err) =>
		{
			Debug.LogWarning(string.Empty);
		});
	}

	private void RefreshOil()
	{
		RpcClient.inst.RpcWait("main.logic_infrastructure.on_getOil", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("infrastructureInfo") as Dictionary<string, object>;
			RefreshResInfo();
			_platformDic = dictionary2.get_Item("platformDic") as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = _platformDic.get_Item(_nowChoseId) as Dictionary<string, object>;
			OptationPanelCtrl.RefreshInfo(dictionary3.get_Item("productionTime") as List<object>);
			if (dictionary.ContainsKey("cardsDataDic"))
			{
				CardManager.Inst.UpdateCardListModel(dictionary.get_Item("cardsDataDic"));
			}
		}, (string err) =>
		{
			Debug.LogWarning(string.Empty);
		});
	}

	private void RefreshPlatformInfo(Dictionary<string, object> info)
	{
		string key = info.get_Item("uuid").ToString();
		_platformDic.set_Item(key, (object)info);
		BuildPlatformItemCtrl buildPlatformItemCtrl = _platformItems.get_Item(key);
		buildPlatformItemCtrl.RefreshInfo(info);
		RefreshProduction();
	}

	private void BuildNewPlatform(Dictionary<string, object> info)
	{
		string text = info.get_Item("uuid").ToString();
		string key = info.get_Item("postion").ToString();
		BuildPlatformItemCtrl item = BuildPlatformItemCtrl.GetItem(_platformPostions.get_Item(key).gameObject);
		item.Show(info, Scroll, ShowInfoPanel, RefreshProduction, ChangeAllPlatformMove);
		_platformDic.Add(text, info);
		_platformUUID.Add(text);
		_platformItems.Add(text, item);
		RefreshProduction();
	}

	private void RemovePlatform(string uuid)
	{
		HotBehaviour.Destroy(_platformItems.get_Item(uuid).gameObject);
		_platformItems.Remove(uuid);
		_platformDic.Remove(uuid);
		_platformUUID.Remove(uuid);
	}

	private void ChangeAllPlatformMove(bool isMove)
	{
		foreach (KeyValuePair<string, BuildPlatformItemCtrl> platformItem in _platformItems)
		{
			platformItem.Value.OtherisMoving = isMove;
		}
	}

	public void OnClickClose()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.BuildBaseScence);
		}
	}
}

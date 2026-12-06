using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuildBaseOptationPanelCtrl : HotBehaviour
{
	public GameObject PanelBg;

	public GameObject CheckPanel;

	public GameObject ProductPanel;

	public GameObject UpdateBtn;

	public GameObject Dismantle;

	public GameObject MaxLevel;

	public GameObject PlatformParent;

	public Text Count;

	public Text Talent;

	public Text MaxPower;

	public Text UpdateConditions;

	public Text UpdateTime;

	public GameObject ResGroup;

	public Text Name;

	public Text Level;

	public GameObject ProductionGroup;

	public Text Name2;

	public Text ProductionCount;

	public Text ProductionTime;

	public Text PowerCost;

	public Image Platform;

	public Text PlatformLv;

	public Text PlatformName;

	private IReadOnlyDictionary<string, string> _config;

	private Dictionary<string, object> _info;

	private int _id;

	private int _lv;

	private string _uuid;

	private CallBackVoid _callback;

	private CallBackVoid _callbackRefresh;

	private List<object> _productionTime;

	private List<ProductOilItemCtrl> _oilItem = new List<ProductOilItemCtrl>();

	private CallBackDic _platformBack;

	private CallbackString _removeBack;

	private bool _canRemove = true;

	public void Init(Dictionary<string, object> info, CallBackVoid callback, CallBackVoid callbackRefresh, CallBackDic platformBack, CallbackString removeBack)
	{
		_info = info;
		_id = int.Parse(info.get_Item("id").ToString());
		_uuid = info.get_Item("uuid").ToString();
		_lv = int.Parse(info.get_Item("level").ToString());
		_productionTime = info.get_Item("productionTime") as List<object>;
		_callback = callback;
		_callbackRefresh = callbackRefresh;
		_platformBack = platformBack;
		_removeBack = removeBack;
		GetConfigById(_id, _lv);
	}

	public void ShowCheckPanel()
	{
		gameObject.SetActive(value: true);
		ProductPanel.SetActive(value: false);
		CheckPanel.SetActive(value: true);
	}

	public void ShowProductPanel()
	{
		if (_id == 2)
		{
			gameObject.SetActive(value: true);
			ProductPanel.SetActive(value: true);
			CheckPanel.SetActive(value: false);
			for (int i = 0; i < _oilItem.Count; i++)
			{
				_oilItem.get_Item(i).StratShowTime();
			}
		}
	}

	public void OnClickClose()
	{
		gameObject.SetActive(value: false);
		ProductPanel.SetActive(value: false);
		CheckPanel.SetActive(value: false);
		if (_callback != null)
		{
			_callback();
		}
	}

	private void GetConfigById(int id, int lv)
	{
		string key = id + "_" + lv;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicPlatformConfig.get_Item(_id);
		switch (id)
		{
		case 1:
			_config = LogicCache.DicControlLevelConfig.get_Item(key);
			ControlPanelInfo();
			break;
		case 2:
			_config = LogicCache.DicMiningLevelConfig.get_Item(key);
			MiningPanelInfo();
			break;
		case 3:
			_config = LogicCache.DicPowerLevelConfig.get_Item(key);
			PowerPanelInfo();
			break;
		case 4:
			_config = LogicCache.DicDormitoryLevelConfig.get_Item(key);
			DormitoryPanelInfo();
			break;
		}
		Name.text = _config.get_Item("name");
		Level.text = _lv.ToString();
		PlatformName.text = _config.get_Item("name");
		PlatformLv.text = _lv.ToString("00");
		Talent.text = HotBehaviour.LANG("646") + _config.get_Item("addition_desc");
		UpdateConditions.text = HotBehaviour.LANG("649") + _config.get_Item("update_desc");
		UpdateTime.text = HotBehaviour.LANG("651") + _config.get_Item("time") + HotBehaviour.LANG("1137");
		string[] array = _config.get_Item("sub_res").Split(';');
		ResGroup.transform.DestroyAllChildren();
		for (int i = 0; i < array.Length; i++)
		{
			CommonResItemCtrl item = CommonResItemCtrl.GetItem(ResGroup, (int resId) =>
			{
			});
			item.ShowResUI(array[i]);
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicPlatformConfig.get_Item(id);
		if (readOnlyDictionary2.get_Item("remove") == "0")
		{
			_canRemove = false;
		}
		else
		{
			_canRemove = true;
		}
		Dismantle.SetActive(_canRemove);
	}

	private void ControlPanelInfo()
	{
		MaxPower.text = HotBehaviour.LANG("648") + "+" + _config.get_Item("cost_desc");
	}

	private void DormitoryPanelInfo()
	{
		MaxPower.text = HotBehaviour.LANG("648") + "+" + _config.get_Item("cost_desc");
	}

	private void PowerPanelInfo()
	{
		MaxPower.text = HotBehaviour.LANG("647") + "+" + _config.get_Item("max_power");
	}

	private void MiningPanelInfo()
	{
		MaxPower.text = HotBehaviour.LANG("648") + "+" + _config.get_Item("cost_desc");
		ProductionCount.text = _config.get_Item("production");
		ProductionTime.text = _config.get_Item("product_time");
		PowerCost.text = HotBehaviour.LANG("648") + _config.get_Item("cost_power");
		int num = int.Parse(_config.get_Item("product_postion"));
		int num2 = int.Parse(_config.get_Item("max_postion"));
		ProductionGroup.transform.DestroyAllChildren();
		_oilItem.Clear();
		for (int i = 0; i < num2; i++)
		{
			bool isLock = true;
			int productTime = 0;
			if (i < num)
			{
				isLock = false;
			}
			if (i < _productionTime.Count)
			{
				productTime = int.Parse(_productionTime.get_Item(i).ToString());
			}
			int costTime = int.Parse(_info.get_Item("spendTime").ToString());
			ProductOilItemCtrl item = ProductOilItemCtrl.GetItem(ProductionGroup);
			item.Show(i, isLock, _config, productTime, costTime, _uuid, () =>
			{
				RefreshRes();
			}, RefreshPlatformInfo);
			_oilItem.Add(item);
		}
	}

	public void RefreshInfo(List<object> times)
	{
		for (int i = 0; i < times.Count; i++)
		{
			int productTime = int.Parse(times.get_Item(i).ToString());
			_oilItem.get_Item(i).RefreshInfo(productTime);
			_oilItem.get_Item(i).StratShowTime();
		}
	}

	private void RefreshRes()
	{
		if (_callbackRefresh != null)
		{
			_callbackRefresh();
		}
	}

	private void RefreshPlatformInfo(Dictionary<string, object> info)
	{
		if (_platformBack != null)
		{
			_platformBack(info);
		}
	}

	public void OnClickUpdate()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uuid", (object)_uuid);
		RpcClient.inst.RpcWait("main.logic_infrastructure.on_updatePlatform", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> info = dictionary2.get_Item("platformItem") as Dictionary<string, object>;
			Init(info, _callback, _callbackRefresh, _platformBack, _removeBack);
			RefreshPlatformInfo(info);
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void OnClickRemove()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uuid", (object)_uuid);
		RpcClient.inst.RpcWithoutBack("main.logic_infrastructure.on_subPlatform", dictionary);
		if (_removeBack != null)
		{
			_removeBack(_uuid);
		}
		OnClickClose();
	}
}

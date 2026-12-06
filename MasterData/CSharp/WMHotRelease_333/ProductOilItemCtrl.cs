using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProductOilItemCtrl : HotBehaviour
{
	public GameObject OilImage;

	public GameObject ProductMask;

	public Text ProductTime;

	public Image ProductSlider;

	public Image State;

	public Text ProductCount;

	public GameObject LockMask;

	public GameObject StartProduct;

	private CallBackVoid _callback;

	private IReadOnlyDictionary<string, string> _config;

	private bool _isLock;

	private int _productTime;

	private int _costTime;

	private bool _isProducting;

	private Coroutine _coroutine;

	private int _index;

	private string _uuid;

	private CallBackDic _callBackInfo;

	public static ProductOilItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/BuildBase/ProductOilItem", -1, string.Empty).GetHotComponent<ProductOilItemCtrl>();
	}

	public void Show(int index, bool isLock, IReadOnlyDictionary<string, string> config, int productTime, int costTime, string uuid, CallBackVoid callback, CallBackDic callBackInfo)
	{
		_isLock = isLock;
		_index = index;
		_uuid = uuid;
		_callBackInfo = callBackInfo;
		if (isLock)
		{
			LockMask.SetActive(value: true);
			ProductCount.text = "--";
			OilImage.SetActive(value: false);
			StartProduct.SetActive(value: false);
			return;
		}
		_callback = callback;
		_config = config;
		_productTime = productTime;
		_costTime = costTime;
		ProductCount.text = config.get_Item("production");
		if (_productTime == 0)
		{
			StartProduct.SetActive(value: true);
			return;
		}
		StartProduct.SetActive(value: false);
		if (RpcClient.inst.ServerTime - _productTime > _costTime)
		{
			ShowGetOilRes();
			return;
		}
		ProductMask.SetActive(value: true);
		_isProducting = true;
	}

	public void RefreshInfo(int productTime)
	{
		Show(_index, _isLock, _config, productTime, _costTime, _uuid, _callback, _callBackInfo);
	}

	public void StratShowTime()
	{
		if (_isProducting)
		{
			if (_coroutine != null)
			{
				StopCoroutine(_coroutine);
			}
			_coroutine = StartCoroutine(ShowDailyCD(_costTime));
		}
	}

	private IEnumerator ShowDailyCD(int costTime)
	{
		long serveTime = RpcClient.inst.ServerTime;
		int dis = (int)(serveTime - _productTime);
		while (costTime - dis >= 0)
		{
			ProductSlider.fillAmount = (float)dis / (float)costTime;
			ProductTime.text = LogicUtils.TimeTo_HHMMSS_Str(costTime - dis);
			yield return new WaitForSeconds(1f);
			dis = (int)(RpcClient.inst.ServerTime - _productTime);
			if (costTime - dis < 0)
			{
				ShowGetOilRes();
			}
		}
	}

	private void ShowGetOilRes()
	{
		ProductMask.SetActive(value: false);
		State.raycastTarget = true;
	}

	public void GetRes()
	{
		if (_callback != null)
		{
			_callback();
		}
	}

	public void StartOil()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uuid", (object)_uuid);
		dictionary.set_Item("index", (object)_index);
		RpcClient.inst.RpcWait("main.logic_infrastructure.on_startOil", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("platformItem") as Dictionary<string, object>;
			List<object> list = dictionary3.get_Item("productionTime") as List<object>;
			Show(_index, _isLock, _config, int.Parse(list.get_Item(_index).ToString()), int.Parse(dictionary3.get_Item("spendTime").ToString()), _uuid, _callback, _callBackInfo);
			StratShowTime();
			if (_callBackInfo != null)
			{
				_callBackInfo(dictionary3);
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}
}

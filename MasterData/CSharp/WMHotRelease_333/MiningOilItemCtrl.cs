using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiningOilItemCtrl : HotBehaviour
{
	public GameObject UnLock;

	public GameObject Lock;

	public GameObject Start;

	public GameObject Product;

	public GameObject Pause;

	public Text Time;

	public RectTransform SliderRect;

	public GameObject GetOil;

	public Text GetCount;

	public Text Name;

	public PlatformChildData ChildData;

	private int _index;

	private IReadOnlyDictionary<string, string> _config;

	private Coroutine _coroutine;

	private MiningPlatformData _miningData;

	private string _lockStrTip;

	public static MiningOilItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Infrastructure/MiningItem", -1, string.Empty).GetHotComponent<MiningOilItemCtrl>();
	}

	public void Show(PlatformChildData childData)
	{
		ChildData = childData;
		_miningData = InfrastructController.Inst.GetPlatformData(PlatformType.Mining) as MiningPlatformData;
		_config = _miningData.PlatformConfig;
		Name.text = string.Format(HotBehaviour.LANG("1880"), ChildData.Id);
		Refresh();
	}

	public void Refresh()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = null;
		}
		Lock.SetActive(!ChildData.IsUnlock);
		UnLock.SetActive(ChildData.IsUnlock);
		if (!ChildData.IsUnlock)
		{
			Button component = Lock.GetComponent<Button>();
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(OnClickUnlock);
			int num = 0;
			foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item in LogicCache.DicMiningLevelConfig)
			{
				if (int.Parse(item.Value.get_Item("product_postion")) >= ChildData.Id)
				{
					num = int.Parse(item.Value.get_Item("lv"));
					break;
				}
			}
			_lockStrTip = HotBehaviour.LANG("908") + "LV" + num + HotBehaviour.LANG("410");
		}
		else if (ChildData.WorkState.GetChildWorkState() == PlatformWorkState.Stop)
		{
			Time.gameObject.SetActive(value: false);
			Start.SetActive(value: true);
			Product.SetActive(value: false);
			GetOil.SetActive(value: false);
			Pause.SetActive(value: false);
		}
		else if (ChildData.WorkState.GetChildWorkState() == PlatformWorkState.Work)
		{
			Time.gameObject.SetActive(value: true);
			Start.SetActive(value: false);
			Product.SetActive(value: true);
			GetOil.SetActive(value: false);
			Pause.SetActive(value: false);
			StratShowTime();
		}
		else if (ChildData.WorkState.GetChildWorkState() == PlatformWorkState.Pause)
		{
			PauseOil();
		}
		else if (ChildData.WorkState.GetChildWorkState() == PlatformWorkState.Finish)
		{
			ShowGetOilRes();
		}
		else
		{
			Debug.LogError("未知的生产状态");
		}
	}

	public void OnClickUnlock()
	{
		AlertManager.ShowMini(_lockStrTip);
	}

	public void StratShowTime()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		_coroutine = StartCoroutine(ShowWorkCD());
	}

	private IEnumerator ShowWorkCD()
	{
		int leftWorkTime = (int)(ChildData.WorkState.WorkStartTime + ChildData.WorkState.WorkNeedTime - RpcClient.inst.ServerTime);
		Time.text = LogicUtils.TimeTo_HHMMSS_Str(leftWorkTime);
		int costTime = Mathf.FloorToInt((InfrastructController.Inst.GetPlatformData(PlatformType.Mining) as MiningPlatformData).ProductionTime * 60);
		float leftImgPercent = (float)leftWorkTime / (float)costTime;
		SliderRect.sizeDelta = new Vector2(542f * leftImgPercent, SliderRect.sizeDelta.y);
		while (leftWorkTime >= 0)
		{
			yield return new WaitForSeconds(1f);
			if (_miningData.GetState() != PlatformWorkState.Work && _coroutine != null)
			{
				StopCoroutine(_coroutine);
				yield return 0;
			}
			leftWorkTime = (int)(ChildData.WorkState.WorkStartTime + ChildData.WorkState.WorkNeedTime - RpcClient.inst.ServerTime);
			if (leftImgPercent - (float)leftWorkTime / (float)costTime > 0.01f)
			{
				leftImgPercent = leftWorkTime / costTime;
				SliderRect.sizeDelta = new Vector2(542f * leftImgPercent, SliderRect.sizeDelta.y);
			}
			Time.text = LogicUtils.TimeTo_HHMMSS_Str(leftWorkTime);
		}
		SliderRect.sizeDelta = new Vector2(0f, SliderRect.sizeDelta.y);
		ShowGetOilRes();
	}

	public void ShowGetOilRes()
	{
		GetOil.SetActive(value: true);
		UnLock.SetActive(value: false);
		Time.gameObject.SetActive(value: false);
		GetCount.text = Mathf.FloorToInt(_miningData.ProductionNum).ToString();
	}

	private void PauseOil()
	{
		Time.gameObject.SetActive(value: true);
		Start.SetActive(value: false);
		Product.SetActive(value: false);
		GetOil.SetActive(value: false);
		Pause.SetActive(value: true);
		int num = (int)ChildData.WorkState.WorkNeedTime;
		Time.text = LogicUtils.TimeTo_HHMMSS_Str(num);
		int num2 = Mathf.FloorToInt((InfrastructController.Inst.GetPlatformData(PlatformType.Mining) as MiningPlatformData).ProductionTime * 60);
		float num3 = (float)num / (float)num2;
		SliderRect.sizeDelta = new Vector2(542f * num3, SliderRect.sizeDelta.y);
	}

	public void StartOil()
	{
		if (InfrastructController.Inst.GetPlatformData(PlatformType.Control).GetState() != PlatformWorkState.Work)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1122"));
			return;
		}
		if (_miningData.CostPower > InfrastructController.Inst.infrastructDataModel.asynPower)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1120"));
			return;
		}
		if (InfrastructController.Inst.GetPlatformData(PlatformType.Mining).GetState() != PlatformWorkState.Work)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1121"));
			return;
		}
		AlertManager.ShowModal(string.Format(HotBehaviour.LANG("1123"), _config.get_Item("cost_power")), () =>
		{
			Dictionary<string, object> data = new Dictionary<string, object>
			{
				["platformId"] = 2,
				["childId"] = ChildData.Id
			};
			RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_start_child_work", data, (object rst) =>
			{
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
			});
		}, null, string.Empty, string.Empty);
	}

	public void GetRes()
	{
		if (ChildData.WorkState.GetChildWorkState() != PlatformWorkState.Finish)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("platformId", (object)2);
		dictionary.set_Item("childId", (object)ChildData.Id);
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
			AlertManager.ShowMini(err);
		});
	}
}

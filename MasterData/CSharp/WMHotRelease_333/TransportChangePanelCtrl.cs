using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TransportChangePanelCtrl : WMBaseDialog
{
	public Text Power;

	public Text Oil;

	public Text GLB;

	public Text TransportCount;

	public GameObject Group;

	public GameObject DutyPlanBtn;

	public GameObject DutyCancelBtn;

	private PlatformType _platformType = PlatformType.Transport;

	private TransportPlatformData _platformData;

	private int _maxPower;

	private Dictionary<int, TransportItemCtrl> _trItems = new Dictionary<int, TransportItemCtrl>();

	public static void Show()
	{
		TransportChangePanelCtrl transportChangePanelCtrl = LogicUtils.AddChild<TransportChangePanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Infrastructure/TransportChangePanel.prefab", -1, string.Empty);
		transportChangePanelCtrl.Init();
	}

	private void OnEnable()
	{
		ClientCache.GetInfrasContainer().OnRefreshPower += RefreshSelfRes;
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged += ChangeRes;
		ClientCache.GetInfrasContainer().OnPlatfromChildCardChanged += RefreshItemInfo;
		ClientCache.GetInfrasContainer().OnPlatfromChildWorkStateChanged += RefreshItemInfo;
	}

	private void OnDisable()
	{
		ClientCache.GetInfrasContainer().OnRefreshPower -= RefreshSelfRes;
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged -= ChangeRes;
		ClientCache.GetInfrasContainer().OnPlatfromChildCardChanged -= RefreshItemInfo;
		ClientCache.GetInfrasContainer().OnPlatfromChildWorkStateChanged -= RefreshItemInfo;
	}

	private void RefreshItemInfo(int platformId, int childId)
	{
		if (platformId != (int)_platformType)
		{
			return;
		}
		foreach (KeyValuePair<int, TransportItemCtrl> trItem in _trItems)
		{
			if (trItem.Key == childId)
			{
				trItem.Value.RefreshUI();
			}
		}
		CheckDutyBtn();
	}

	private void ChangeRes(ResourceModel resModel)
	{
		if (!(Oil == null) && !(GLB == null) && !(Power == null))
		{
			if (resModel.r_id == 4001)
			{
				GLB.text = LogicUtils.ConvertResNumToString(resModel.r_num);
			}
			else if (resModel.r_id == 5004)
			{
				Oil.text = LogicUtils.ConvertResNumToString(resModel.r_num);
			}
			else if (resModel.r_id == 5003)
			{
				Power.text = LogicUtils.ConvertResNumToString(resModel.r_num) + " / " + _maxPower;
			}
		}
	}

	private void RefreshSelfRes(int power)
	{
		Power.text = power + " / " + _maxPower;
	}

	private void InitResShow()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(4001);
		ResourceModel resById2 = resourceContainer.GetResById(5004);
		int asynPower = InfrastructController.Inst.infrastructDataModel.asynPower;
		GLB.text = LogicUtils.ConvertResNumToString(resById.r_num);
		Oil.text = LogicUtils.ConvertResNumToString(resById2.r_num);
		Power.text = LogicUtils.ConvertResNumToString(asynPower) + " / " + _maxPower;
	}

	public void Init()
	{
		_maxPower = (InfrastructController.Inst.GetPlatformData(PlatformType.Power) as PowerPlatformData).MaxPowerNum;
		_platformData = InfrastructController.Inst.GetPlatformData(_platformType) as TransportPlatformData;
		InitResShow();
		int num = 0;
		foreach (PlatformChildData value in _platformData.ChildDataDic.Values)
		{
			if (value.IsUnlock)
			{
				num++;
			}
			TransportItemCtrl item = TransportItemCtrl.GetItem(Group);
			item.Init(value);
			_trItems.Add(value.Id, item);
		}
		TransportCount.text = num + "/" + _platformData.ChildDataDic.Count;
		CheckDutyBtn();
	}

	public void OnClickReturn()
	{
		HideDialog();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			StartCoroutine(BeginUnloadBattle(() =>
			{
				GameAudioManger.Inst.StopVoice(isCallBack: false);
				WMSceneManager.inst.Forward(Scenes.MainScene);
			}));
		}
	}

	public IEnumerator BeginUnloadBattle(CallbackVoid callback = null)
	{
		AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName("construct"));
		while (!asyncUnload.isDone)
		{
			yield return 0;
		}
		callback?.Invoke();
	}

	public void CheckDutyBtn()
	{
		int num = 0;
		foreach (KeyValuePair<int, PlatformChildData> item in _platformData.ChildDataDic)
		{
			if (!item.Value.IsUnlock || item.Value.WorkState.GetChildWorkState() != PlatformWorkState.Stop)
			{
				continue;
			}
			Dictionary<int, PlatformDutyPosInfo> dutyPosInfos = item.Value.DutyPosInfos;
			foreach (PlatformDutyPosInfo value in dutyPosInfos.Values)
			{
				if (value.IsUnlock && value.CardId == 0)
				{
					num++;
				}
			}
		}
		if (num == 0)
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

	public void OnClickDutyPlanBtn()
	{
		foreach (KeyValuePair<int, PlatformChildData> item in _platformData.ChildDataDic)
		{
			if (!item.Value.IsUnlock || item.Value.WorkState.GetChildWorkState() == PlatformWorkState.Work)
			{
				continue;
			}
			int num = 0;
			Dictionary<int, PlatformDutyPosInfo> dutyPosInfos = item.Value.DutyPosInfos;
			foreach (PlatformDutyPosInfo value in dutyPosInfos.Values)
			{
				if (value.IsUnlock && value.CardId == 0)
				{
					num++;
				}
			}
			if (num == 0)
			{
				continue;
			}
			List<int> recommendCard = DutySelectPanelCtrl.GetRecommendCard(num);
			if (recommendCard.Count == 0)
			{
				break;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (KeyValuePair<int, PlatformDutyPosInfo> item2 in dutyPosInfos)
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
						InfrastructController.Inst.infrastructDataModel.cardDutyDic.Add(recommendCard.get_Item(0), _platformType);
						recommendCard.RemoveAt(0);
					}
				}
			}
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2.set_Item("platformId", (object)(int)_platformType);
			dictionary2.set_Item("dutyCard", (object)dictionary);
			dictionary2.set_Item("childId", (object)item.Key);
			RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_change_dutyCard", dictionary2, (object rst) =>
			{
				Dictionary<string, object> dictionary3 = rst as Dictionary<string, object>;
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
			});
		}
	}

	public void OnClickDutyCancelBtn()
	{
		foreach (KeyValuePair<int, PlatformChildData> item in _platformData.ChildDataDic)
		{
			if (!item.Value.IsUnlock || item.Value.WorkState.GetChildWorkState() == PlatformWorkState.Work)
			{
				continue;
			}
			int num = 0;
			Dictionary<int, PlatformDutyPosInfo> dutyPosInfos = item.Value.DutyPosInfos;
			foreach (PlatformDutyPosInfo value in dutyPosInfos.Values)
			{
				if (value.IsUnlock && value.CardId != 0)
				{
					num++;
				}
			}
			if (num != 0)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.set_Item("platformId", (object)(int)_platformType);
				dictionary.set_Item("childId", (object)item.Key);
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
}

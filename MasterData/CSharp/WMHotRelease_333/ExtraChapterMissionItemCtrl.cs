using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExtraChapterMissionItemCtrl : BaseMissionItemCtrl
{
	public Text Desc;

	public Text ProgressText;

	public GameObject Jump;

	public GameObject ComPlete;

	public GameObject Finish;

	public Image FillImg;

	public Transform ResParent;

	public Button GetAwardBtn;

	public Button GoToBtn;

	private List<CommonResItemCtrl> _resList = new List<CommonResItemCtrl>();

	private ExtraChapterMissionData _extraChapterMissionData;

	private CallBackBool _onGetAward;

	private CallBackLst _onGetProgress;

	private bool _onGetAwardTag;

	private bool _canJump = true;

	public static ExtraChapterMissionItemCtrl Show(Transform parent)
	{
		return LogicUtils.AddChild<ExtraChapterMissionItemCtrl>(parent, "ScenePrefabs/Mission/ExtraChapterMission/ExtraChapterMissionItem.prefab", -1, string.Empty, isSetSizeZero: false);
	}

	public void Init(ExtraChapterMissionData data, CallBackBool onGetAward, CallBackLst onGetProgress)
	{
		if (WMClientLanguage.CurrentLanguage == Language.jp || WMClientLanguage.CurrentLanguage == Language.en)
		{
			Desc.resizeTextForBestFit = true;
		}
		_data = data;
		_extraChapterMissionData = data;
		_onGetAward = onGetAward;
		_onGetProgress = onGetProgress;
		Desc.text = LogicUtils.RepalceBreakingSpace(data.Desc);
		ShowProgress();
		ShowBG();
		ShowAward();
		GetAwardBtn.onClick.AddListener(OnClickAwardBtn);
		GoToBtn.onClick.AddListener(OnClickAwardBtn);
	}

	private void ShowProgress()
	{
		string[] array = GetProgressStr().Split('/');
		ProgressText.text = $"<color=#ff9c00><size=35>{array[0]}</size></color>/{array[1]}";
		float num = float.Parse(array[0]) / float.Parse(array[1]);
		FillImg.rectTransform.sizeDelta = new Vector2(num * 351f, FillImg.rectTransform.sizeDelta.y);
	}

	private void ShowBG()
	{
		if (_extraChapterMissionData.HasGotAward)
		{
			Jump.SetActive(value: false);
			ComPlete.SetActive(value: false);
			Finish.SetActive(value: true);
		}
		else if (_extraChapterMissionData.Complete)
		{
			Jump.SetActive(value: false);
			ComPlete.SetActive(value: true);
			Finish.SetActive(value: false);
		}
		else
		{
			Jump.SetActive(value: true);
			ComPlete.SetActive(value: false);
			Finish.SetActive(value: false);
		}
	}

	private void ShowAward()
	{
		List<CommonResItemCtrl> list = new List<CommonResItemCtrl>();
		foreach (CommonResItemCtrl res in _resList)
		{
			res.gameObject.SetActive(value: false);
		}
		string[] array = _extraChapterMissionData.Award.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			CommonResItemCtrl commonResItemCtrl = CreateItem();
			commonResItemCtrl.CommonShowRes(array2[1], array2[2], showResNum: true, isJump: false);
			list.Add(commonResItemCtrl);
		}
		foreach (CommonResItemCtrl item in list)
		{
			_resList.Add(item);
		}
	}

	private CommonResItemCtrl CreateItem()
	{
		if (_resList.Count == 0)
		{
			return CommonResItemCtrl.GetItem(ResParent.gameObject, null);
		}
		CommonResItemCtrl commonResItemCtrl = _resList.get_Item(0);
		commonResItemCtrl.gameObject.SetActive(value: true);
		_resList.RemoveAt(0);
		return commonResItemCtrl;
	}

	private void OnClickAwardBtn()
	{
		if (_extraChapterMissionData.HasGotAward)
		{
			return;
		}
		if (_extraChapterMissionData.Complete)
		{
			if (_onGetAwardTag)
			{
				return;
			}
			_onGetAwardTag = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("missionId", (object)_extraChapterMissionData.Id);
			dictionary.set_Item("missionType", (object)(int)_extraChapterMissionData.Type);
			RpcClient.inst.RpcWait("main.logic_mission.on_getAward", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				string value = dictionary2.get_Item("missionIdArr").ToString();
				if (!string.IsNullOrEmpty(value))
				{
					CommonResSceneCtrl.inst.ShowItems(_extraChapterMissionData.Award, null, isDrawCard: false);
					_extraChapterMissionData.HasGotAward = true;
					if (dictionary2.ContainsKey("lastMissionComplete") && !string.IsNullOrEmpty(dictionary2.get_Item("lastMissionComplete").ToString()))
					{
						if (_onGetAward != null)
						{
							_onGetAward(bool.Parse(dictionary2.get_Item("lastMissionComplete").ToString()));
						}
					}
					else if (_onGetAward != null)
					{
						_onGetAward(value: false);
					}
					if (dictionary2.ContainsKey("lastMissionProgress") && _onGetProgress != null)
					{
						_onGetProgress(dictionary2.get_Item("lastMissionProgress") as List<object>);
					}
				}
				else
				{
					AlertManager.ShowMini(HotBehaviour.LANG("431"));
				}
				_onGetAwardTag = false;
			}, (string err) =>
			{
				AlertManager.ShowMini("ERROR: " + err);
				Debug.LogError("ExtraChapterMissionItemCtrl.OnClickAwardBtn error: " + err);
				_onGetAwardTag = false;
			});
		}
		else if (_canJump)
		{
			_canJump = false;
			GotoManager.CheckGotoCondition(_data.GotoType, _data.GotoParam, (bool back) =>
			{
				_canJump = back;
				if (_data.GotoType == GotoType.Chapter)
				{
					AlertManager.ShowMini(HotBehaviour.LANG("763"));
				}
				else
				{
					AlertManager.ShowMini(HotBehaviour.LANG("432"));
				}
			});
		}
		else if (_data.GotoType == GotoType.Chapter)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("763"));
		}
		else
		{
			AlertManager.ShowMini(HotBehaviour.LANG("432"));
		}
	}
}

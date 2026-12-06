using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExtraChapterMissionScene : WMBaseScene
{
	public RawImage TitleLogo;

	public Text Stage1TagsTxt;

	public Text Stage2TagsTxt;

	public Toggle Stage1Tag;

	public GameObject Stage1SelectGo;

	public GameObject Stage1UnselectGo;

	public Toggle Stage2Tag;

	public GameObject Stage2SelectGo;

	public GameObject Stage2UnselectGo;

	public GameObject Stage1MissionGo;

	public GameObject Stage2MissionGo;

	public Transform Stage1MissionAnchor;

	public Transform Stage2MissionAnchor;

	public ScrollRect Stage1Scroll;

	public ScrollRect Stage2Scroll;

	public GameObject Stage2LockedBtn;

	public Text CurCountText;

	public Text TotalCountText;

	public Image FillImg;

	public Transform StageLastMissionResParent;

	public RawImage StageAwardBg;

	public GameObject StageAwardCanGet;

	public GameObject StageAwardHaveGet;

	public GameObject StageAwardNotFinish;

	public GameObject GotAllBtn;

	public GameObject MissionRed1;

	public GameObject MissionRed2;

	private Color _hideColor;

	private Color _showColor;

	private bool _hasUnlockStage2;

	private int _curSelectStage = 1;

	private List<ExtraChapterMissionItemCtrl> _stage1ItemList = new List<ExtraChapterMissionItemCtrl>();

	private List<ExtraChapterMissionItemCtrl> _stage2ItemList = new List<ExtraChapterMissionItemCtrl>();

	private List<ExtraChapterMissionData> _stage1NormalMissionList = new List<ExtraChapterMissionData>();

	private List<ExtraChapterMissionData> _stage2NormalMissionList = new List<ExtraChapterMissionData>();

	private List<ExtraChapterMissionData> _curNormalMissionList;

	private ExtraChapterMissionData _stage1LastMissionData;

	private ExtraChapterMissionData _stage2LastMissionData;

	private ExtraChapterMissionData _curLastMissionData;

	private UIItemPoolComponent<ExtraChapterMissionItemCtrl> _missionPool1;

	private UIItemPoolComponent<ExtraChapterMissionItemCtrl> _missionPool2;

	private int _activityId = -1;

	private void Awake()
	{
		Stage1TagsTxt.text = HotBehaviour.LANG("1053").Replace("#", "1");
		Stage1TagsTxt.rectTransform.sizeDelta = new Vector2(Stage1TagsTxt.preferredWidth, Stage1TagsTxt.rectTransform.sizeDelta.y);
		Stage2TagsTxt.text = HotBehaviour.LANG("1053").Replace("#", "2");
		Stage2TagsTxt.rectTransform.sizeDelta = new Vector2(Stage2TagsTxt.preferredWidth, Stage2TagsTxt.rectTransform.sizeDelta.y);
		Stage1Tag.onValueChanged.AddListener(OnSelectStage1);
		Stage2Tag.onValueChanged.AddListener(OnSelectStage2);
		_missionPool1 = new UIItemPoolComponent<ExtraChapterMissionItemCtrl>();
		_missionPool1.Init(CreateMission1, HideMission);
		_missionPool2 = new UIItemPoolComponent<ExtraChapterMissionItemCtrl>();
		_missionPool2.Init(CreateMission2, HideMission);
		ColorUtility.TryParseHtmlString("#998b6e", out _hideColor);
		ColorUtility.TryParseHtmlString("#ece5d5", out _showColor);
		WMClientLanguage.SetLanguageTexture(TitleLogo, "Textures/ExtraChapterMission/ui-zzjb-title.png");
	}

	private void OnDestroy()
	{
		_missionPool1.Clear();
		_missionPool2.Clear();
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		if (sceneData.objParam != null)
		{
			string[] array = sceneData.objParam.ToString().Split('_');
			_activityId = int.Parse(array[1]);
		}
		GotAllBtn.SetActive(value: false);
		Cookie.SetPrivate("ReShaActivityRedPoint", "false");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_mission.on_getExtraChapterMissionInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			_hasUnlockStage2 = bool.Parse(dictionary2.get_Item("hasUnlockSecondHalf").ToString());
			Stage2Tag.interactable = _hasUnlockStage2;
			Stage2LockedBtn.SetActive(!_hasUnlockStage2);
			InitMission(dictionary2.get_Item("progressInfo") as Dictionary<string, object>);
		}, (string err) =>
		{
			Debug.LogError("ExtraChapterMissionScene.OnSceneForwarded error: " + err.ToString());
		});
	}

	private void InitMission(Dictionary<string, object> progressDic)
	{
		Dictionary<string, ExtraChapterMissionData> dictionary = new Dictionary<string, ExtraChapterMissionData>();
		RedPoint.Show(MissionRed1.transform);
		MissionRed1.SetActive(value: false);
		RedPoint.Show(MissionRed2.transform);
		MissionRed2.SetActive(value: false);
		foreach (KeyValuePair<string, object> item in progressDic)
		{
			Dictionary<string, object> dictionary2 = item.Value as Dictionary<string, object>;
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(item.Key, LogicCache.DicExtraChapterMissionConfig);
			ExtraChapterMissionData extraChapterMissionData = new ExtraChapterMissionData();
			extraChapterMissionData.Id = item.Key;
			extraChapterMissionData.Name = dicByKey.get_Item("name");
			extraChapterMissionData.Type = MissionType.Extra;
			extraChapterMissionData.ConditionType = (MissionConditionType)int.Parse(dicByKey.get_Item("condition_type"));
			extraChapterMissionData.Desc = dicByKey.get_Item("desc");
			extraChapterMissionData.Award = dicByKey.get_Item("award");
			extraChapterMissionData.Complete = bool.Parse(dictionary2.get_Item("complete").ToString());
			extraChapterMissionData.Param = dicByKey.get_Item("param");
			extraChapterMissionData.Progress = new List<int>();
			List<object> list = dictionary2.get_Item("progress") as List<object>;
			foreach (object item2 in list)
			{
				extraChapterMissionData.Progress.Add(int.Parse(item2.ToString()));
			}
			extraChapterMissionData.GetTime = long.Parse(dictionary2.get_Item("getTime").ToString());
			extraChapterMissionData.ActiveMissionOnGetAward = dicByKey.get_Item("active_mission").ToString().Split(';');
			extraChapterMissionData.GotoType = (GotoType)int.Parse(dicByKey.get_Item("goto_type"));
			extraChapterMissionData.GotoParam = dicByKey.get_Item("goto_param");
			extraChapterMissionData.HasGotAward = false;
			dictionary.Add(item.Key, extraChapterMissionData);
		}
		foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item3 in LogicCache.DicExtraChapterMissionConfig)
		{
			if (!dictionary.ContainsKey(item3.Key))
			{
				ExtraChapterMissionData extraChapterMissionData2 = new ExtraChapterMissionData();
				extraChapterMissionData2.Id = item3.Key;
				extraChapterMissionData2.Name = item3.Value.get_Item("name");
				extraChapterMissionData2.Type = MissionType.Extra;
				extraChapterMissionData2.ConditionType = (MissionConditionType)int.Parse(item3.Value.get_Item("condition_type"));
				extraChapterMissionData2.Desc = item3.Value.get_Item("desc");
				extraChapterMissionData2.Award = item3.Value.get_Item("award");
				extraChapterMissionData2.Complete = true;
				extraChapterMissionData2.Param = item3.Value.get_Item("param");
				extraChapterMissionData2.Progress = new List<int>();
				extraChapterMissionData2.ActiveMissionOnGetAward = item3.Value.get_Item("active_mission").Split(';');
				extraChapterMissionData2.GotoType = (GotoType)int.Parse(item3.Value.get_Item("goto_type"));
				extraChapterMissionData2.GotoParam = item3.Value.get_Item("goto_param");
				extraChapterMissionData2.HasGotAward = true;
				dictionary.Add(item3.Key, extraChapterMissionData2);
			}
		}
		IReadOnlyDictionary<string, string> dicByKey2 = LogicCache.GetDicByKey(0, LogicCache.DicMissionConfig);
		string[] array = dicByKey2.get_Item("extra_chapter_stage_one_mission").ToString().Split(';');
		string[] array2 = dicByKey2.get_Item("extra_chapter_stage_two_mission").ToString().Split(';');
		_stage1NormalMissionList.Clear();
		_stage2NormalMissionList.Clear();
		for (int i = 0; i < array.Length; i++)
		{
			ExtraChapterMissionData extraChapterMissionData3 = dictionary.get_Item(array[i]);
			if (i < array.Length - 1)
			{
				_stage1NormalMissionList.Add(extraChapterMissionData3);
			}
			else
			{
				_stage1LastMissionData = extraChapterMissionData3;
			}
		}
		for (int j = 0; j < array2.Length; j++)
		{
			ExtraChapterMissionData extraChapterMissionData4 = dictionary.get_Item(array2[j]);
			if (j < array2.Length - 1)
			{
				_stage2NormalMissionList.Add(extraChapterMissionData4);
			}
			else
			{
				_stage2LastMissionData = extraChapterMissionData4;
			}
		}
		RefreshStage1NormalMissionItems();
		RefreshStage2NormalMissionItems();
		switch (_curSelectStage)
		{
		case 1:
			Stage1Tag.isOn = true;
			break;
		case 2:
			Stage2Tag.isOn = true;
			break;
		default:
			Debug.LogError("当前选中的阶段标签页有误");
			break;
		}
	}

	private void RefreshCurStageNormalMissionItems()
	{
		if (_curSelectStage == 1)
		{
			RefreshStage1NormalMissionItems();
		}
		else
		{
			RefreshStage2NormalMissionItems();
		}
	}

	private void RefreshStage1NormalMissionItems()
	{
		_stage1NormalMissionList.Sort(Sort);
		for (int i = 0; i < _stage1ItemList.Count; i++)
		{
			_missionPool1.HideObject(_stage1ItemList.get_Item(i));
		}
		_stage1ItemList.Clear();
		MissionRed1.SetActive(value: false);
		foreach (ExtraChapterMissionData stage1NormalMission in _stage1NormalMissionList)
		{
			if (stage1NormalMission.Complete && !stage1NormalMission.HasGotAward && !MissionRed1.activeSelf)
			{
				MissionRed1.SetActive(value: true);
			}
			ExtraChapterMissionItemCtrl extraChapterMissionItemCtrl = _missionPool1.GetObject();
			extraChapterMissionItemCtrl.gameObject.SetActive(value: true);
			extraChapterMissionItemCtrl.transform.SetAsLastSibling();
			extraChapterMissionItemCtrl.Init(stage1NormalMission, RefreshCurStageMissions, RefreshCurStageMissionsProgress);
			_stage1ItemList.Add(extraChapterMissionItemCtrl);
		}
	}

	private void RefreshStage2NormalMissionItems()
	{
		_stage2NormalMissionList.Sort(Sort);
		for (int i = 0; i < _stage2ItemList.Count; i++)
		{
			_missionPool2.HideObject(_stage2ItemList.get_Item(i));
		}
		_stage2ItemList.Clear();
		MissionRed2.SetActive(value: false);
		foreach (ExtraChapterMissionData stage2NormalMission in _stage2NormalMissionList)
		{
			if (stage2NormalMission.Complete && !stage2NormalMission.HasGotAward && !MissionRed2.activeSelf)
			{
				MissionRed2.SetActive(value: true);
			}
			ExtraChapterMissionItemCtrl extraChapterMissionItemCtrl = _missionPool2.GetObject();
			extraChapterMissionItemCtrl.gameObject.SetActive(value: true);
			extraChapterMissionItemCtrl.transform.SetAsLastSibling();
			extraChapterMissionItemCtrl.Init(stage2NormalMission, RefreshCurStageMissions, RefreshCurStageMissionsProgress);
			_stage2ItemList.Add(extraChapterMissionItemCtrl);
		}
	}

	private void RefreshCurStageMissions(bool lastMissionComplete)
	{
		ShowGetAllBtn();
		RefreshCurStageNormalMissionItems();
		if (lastMissionComplete)
		{
			_curLastMissionData.Complete = true;
			ShowLastMission();
		}
	}

	private void RefreshCurStageMissionsProgress(List<object> progressObject)
	{
		_curLastMissionData.Progress.Clear();
		foreach (object item in progressObject)
		{
			_curLastMissionData.Progress.Add(int.Parse(item.ToString()));
		}
		ShowLastMission();
	}

	private int Sort(ExtraChapterMissionData a, ExtraChapterMissionData b)
	{
		if (!a.HasGotAward && b.HasGotAward)
		{
			return -1;
		}
		if (a.HasGotAward && !b.HasGotAward)
		{
			return 1;
		}
		if (a.HasGotAward && b.HasGotAward)
		{
			if (int.Parse(a.Id) == int.Parse(b.Id))
			{
				return 0;
			}
			return (int.Parse(a.Id) > int.Parse(b.Id)) ? 1 : (-1);
		}
		if (a.Complete && !b.Complete)
		{
			return -1;
		}
		if (!a.Complete && b.Complete)
		{
			return 1;
		}
		if (int.Parse(a.Id) == int.Parse(b.Id))
		{
			return 0;
		}
		return (int.Parse(a.Id) > int.Parse(b.Id)) ? 1 : (-1);
	}

	private void OnSelectStage1(bool isActive)
	{
		if (isActive)
		{
			Stage1TagsTxt.color = _showColor;
			Stage2TagsTxt.color = _hideColor;
			_curSelectStage = 1;
			_curNormalMissionList = _stage1NormalMissionList;
			_curLastMissionData = _stage1LastMissionData;
			ShowLastMission();
			ShowGetAllBtn();
		}
		Stage1SelectGo.SetActive(isActive);
		Stage1UnselectGo.SetActive(!isActive);
		Stage1MissionGo.SetActive(isActive);
	}

	private void OnSelectStage2(bool isActive)
	{
		if (isActive)
		{
			Stage2TagsTxt.color = _showColor;
			Stage1TagsTxt.color = _hideColor;
			_curSelectStage = 2;
			_curNormalMissionList = _stage2NormalMissionList;
			_curLastMissionData = _stage2LastMissionData;
			ShowLastMission();
			ShowGetAllBtn();
		}
		Stage2SelectGo.SetActive(isActive);
		Stage2UnselectGo.SetActive(!isActive);
		Stage2MissionGo.SetActive(isActive);
	}

	private void ShowLastMission()
	{
		if (_curLastMissionData.ConditionType != MissionConditionType.GetAwardMissionList)
		{
			Debug.LogError("第一阶段总任务完成条件类型不是35!目前是: " + (int)_curLastMissionData.ConditionType);
			return;
		}
		if (_curLastMissionData.HasGotAward)
		{
			CurCountText.text = _curLastMissionData.Param.Split(';').Length.ToString();
		}
		else
		{
			CurCountText.text = _curLastMissionData.Progress.Count.ToString();
		}
		TotalCountText.text = _curLastMissionData.Param.Split(';').Length.ToString();
		float num = float.Parse(CurCountText.text) / float.Parse(TotalCountText.text);
		FillImg.rectTransform.sizeDelta = new Vector2(num * 351f, FillImg.rectTransform.sizeDelta.y);
		ShowStageLastMissionAwards(_curLastMissionData.Award);
		if (_curLastMissionData.Complete && !_curLastMissionData.HasGotAward)
		{
			SetStageAwardBtnActive(notFinish: false, canGet: true, haveGet: false);
			WMResourcesHelper.LoadTextureToRawImage(StageAwardBg, "Textures/ExtraChapterMission/ui-zzjb-bg6.png");
			if (_curSelectStage == 1)
			{
				MissionRed1.SetActive(value: true);
			}
			else
			{
				MissionRed2.SetActive(value: true);
			}
		}
		else
		{
			WMResourcesHelper.LoadTextureToRawImage(StageAwardBg, "Textures/ExtraChapterMission/ui-zzjb-bg4.png");
			if (_curLastMissionData.Complete)
			{
				SetStageAwardBtnActive(notFinish: false, canGet: false, haveGet: true);
			}
			else
			{
				SetStageAwardBtnActive(notFinish: true, canGet: false, haveGet: false);
			}
		}
	}

	private void SetStageAwardBtnActive(bool notFinish, bool canGet, bool haveGet)
	{
		StageAwardNotFinish.SetActive(notFinish);
		StageAwardCanGet.SetActive(canGet);
		StageAwardHaveGet.SetActive(haveGet);
	}

	private void ShowStageLastMissionAwards(string awards)
	{
		Common.ClearChilds(StageLastMissionResParent);
		string[] array = awards.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			CommonResItemCtrl itemParent = CommonResItemCtrl.GetItemParent(StageLastMissionResParent.gameObject);
			itemParent.CommonShowRes(array2[1], array2[2], showResNum: true, isJump: false);
		}
	}

	private void ShowGetAllBtn()
	{
		bool active = CurStageCanGetNormalMissionAwards();
		GotAllBtn.SetActive(active);
	}

	private bool CurStageCanGetNormalMissionAwards()
	{
		bool result = false;
		foreach (ExtraChapterMissionData curNormalMission in _curNormalMissionList)
		{
			if (curNormalMission.Complete && !curNormalMission.HasGotAward)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void OnClickStageLastMission()
	{
		if (_curLastMissionData == null || _curLastMissionData.HasGotAward || !_curLastMissionData.Complete)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("missionId", (object)_curLastMissionData.Id);
		dictionary.set_Item("missionType", (object)(int)_curLastMissionData.Type);
		RpcClient.inst.RpcWait("main.logic_mission.on_getAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			string value = dictionary2.get_Item("missionIdArr").ToString();
			if (!string.IsNullOrEmpty(value))
			{
				CommonResSceneCtrl.inst.ShowItems(_curLastMissionData.Award, null, isDrawCard: false);
				_curLastMissionData.HasGotAward = true;
				if (_curSelectStage == 1)
				{
					MissionRed1.SetActive(value: false);
				}
				else
				{
					MissionRed2.SetActive(value: false);
				}
				ShowLastMission();
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("431"));
			}
		}, (string err) =>
		{
			AlertManager.ShowMini("ERROR: " + err);
			Debug.LogError("ExtraChapterMissionScene.OnClickStageLastMission error: " + err);
		});
	}

	public void OnClickGetAllAwards()
	{
		if (!CurStageCanGetNormalMissionAwards())
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("stage", (object)_curSelectStage);
		RpcClient.inst.RpcWait("main.logic_mission.on_getExtraChapterAllAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (!string.IsNullOrEmpty(dictionary2.get_Item("missionAwards").ToString()))
			{
				CommonResSceneCtrl.inst.ShowItems(dictionary2.get_Item("missionAwards").ToString(), null, isDrawCard: false);
				List<string> list = new List<string>(dictionary2.get_Item("missionIdArr").ToString().Split(','));
				foreach (ExtraChapterMissionData curNormalMission in _curNormalMissionList)
				{
					if (list.Contains(curNormalMission.Id))
					{
						curNormalMission.HasGotAward = true;
					}
				}
				RefreshCurStageNormalMissionItems();
				if (dictionary2.ContainsKey("lastMissionComplete") && !string.IsNullOrEmpty(dictionary2.get_Item("lastMissionComplete").ToString()) && bool.Parse(dictionary2.get_Item("lastMissionComplete").ToString()))
				{
					_curLastMissionData.Complete = true;
					ShowLastMission();
				}
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("431"));
			}
			if (dictionary2.ContainsKey("lastMissionProgress"))
			{
				RefreshCurStageMissionsProgress(dictionary2.get_Item("lastMissionProgress") as List<object>);
			}
			ShowGetAllBtn();
		}, (string err) =>
		{
			AlertManager.ShowMini("ERROR: " + err);
			Debug.LogError("ExtraChapterMissionScene.OnClickGetAllAwards error: " + err);
		});
	}

	public void OnStage2Locked()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1055"));
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	private ExtraChapterMissionItemCtrl CreateMission1()
	{
		return ExtraChapterMissionItemCtrl.Show(Stage1MissionAnchor);
	}

	private ExtraChapterMissionItemCtrl CreateMission2()
	{
		return ExtraChapterMissionItemCtrl.Show(Stage2MissionAnchor);
	}

	private void HideMission(ExtraChapterMissionItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}
}

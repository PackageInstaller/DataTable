using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RhineTigerDeclassificationInformationCtrl : WMBaseScene
{
	public RawImage TitleImg;

	public Text FinishCount;

	public Text Time;

	public Transform ItemLoadContent;

	public ScrollRect ScrollRect;

	public RawImage Role;

	public RawImage English;

	public RhineTigerToggleCtrl Toggle;

	public RhineTigerToggleCtrl Toggle2;

	public Text MoneyText;

	public GameObject Lock;

	protected long _endTime;

	private Dictionary<string, RhineTigerDeclassificationInfoMissionData> _allMissionDataDic = new Dictionary<string, RhineTigerDeclassificationInfoMissionData>();

	private Dictionary<string, RhineTigerDeclassificationInfoMissionData> _rhineTigerMissionDataDic = new Dictionary<string, RhineTigerDeclassificationInfoMissionData>();

	private Dictionary<string, RhineTigerDeclassificationInfoMissionData> _huntMissionDataDic = new Dictionary<string, RhineTigerDeclassificationInfoMissionData>();

	private int _haveGetAwardCount;

	private Coroutine _resetCoroutine;

	private int _resId = 4010;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		string value = sceneData.objParam.ToString();
		Lock.SetActive(!bool.Parse(value));
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/RhineTigerDeclassificationInformation/ui-lyzh-qbjm-bt.png");
		_endTime = LogicUtils.DateTimeToUnixTimeStamp(LogicCache.DicActivityOpenTimeConfig.get_Item(12).get_Item("close_time"));
		StartCoroutine(ShowCD());
		GetDeclassificationInfo();
	}

	public void GetDeclassificationInfo()
	{
		RpcClient.inst.RpcWait("main.logic_mission.on_getRhineTigerDeclassificationInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			GetMission(dictionary.get_Item("progressInfo") as Dictionary<string, object>);
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void GetMission(Dictionary<string, object> progressDic)
	{
		foreach (KeyValuePair<string, object> item in progressDic)
		{
			Dictionary<string, object> dictionary = item.Value as Dictionary<string, object>;
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(item.Key, LogicCache.DicRhineTigerDeclassificationInfoConfig);
			RhineTigerDeclassificationInfoMissionData rhineTigerDeclassificationInfoMissionData = new RhineTigerDeclassificationInfoMissionData();
			rhineTigerDeclassificationInfoMissionData.Id = item.Key;
			rhineTigerDeclassificationInfoMissionData.FinishName = dicByKey.get_Item("finish_name");
			rhineTigerDeclassificationInfoMissionData.Type = MissionType.DeclassificationInfo;
			rhineTigerDeclassificationInfoMissionData.ConditionType = (MissionConditionType)int.Parse(dicByKey.get_Item("condition_type"));
			rhineTigerDeclassificationInfoMissionData.Desc = dicByKey.get_Item("desc");
			rhineTigerDeclassificationInfoMissionData.FinishDesc = dicByKey.get_Item("finish_desc");
			rhineTigerDeclassificationInfoMissionData.Award = dicByKey.get_Item("award");
			rhineTigerDeclassificationInfoMissionData.Complete = bool.Parse(dictionary.get_Item("complete").ToString());
			rhineTigerDeclassificationInfoMissionData.Param = dicByKey.get_Item("param");
			rhineTigerDeclassificationInfoMissionData.Progress = new List<int>();
			List<object> list = dictionary.get_Item("progress") as List<object>;
			foreach (object item2 in list)
			{
				rhineTigerDeclassificationInfoMissionData.Progress.Add(int.Parse(item2.ToString()));
			}
			if (list.Count != 0)
			{
				rhineTigerDeclassificationInfoMissionData.RhineMoney = int.Parse(list.get_Item(0).ToString());
				rhineTigerDeclassificationInfoMissionData.IsCompleteChapter = int.Parse(list.get_Item(1).ToString()) != 0;
			}
			else
			{
				rhineTigerDeclassificationInfoMissionData.RhineMoney = 0;
				rhineTigerDeclassificationInfoMissionData.IsCompleteChapter = false;
			}
			string[] array = dicByKey.get_Item("param").Split(';');
			rhineTigerDeclassificationInfoMissionData.MaxRhineMoney = int.Parse(array[4].ToString());
			rhineTigerDeclassificationInfoMissionData.GotoType = (GotoType)int.Parse(dicByKey.get_Item("goto_type"));
			rhineTigerDeclassificationInfoMissionData.GotoParam = dicByKey.get_Item("goto_param");
			rhineTigerDeclassificationInfoMissionData.HasGotAward = bool.Parse(dictionary.get_Item("haveGet").ToString());
			rhineTigerDeclassificationInfoMissionData.Chapter = int.Parse(dicByKey.get_Item("chapter"));
			MoneyText.text = rhineTigerDeclassificationInfoMissionData.RhineMoney.ToString();
			if (rhineTigerDeclassificationInfoMissionData.Chapter == 1)
			{
				_rhineTigerMissionDataDic.Add(item.Key, rhineTigerDeclassificationInfoMissionData);
			}
			else if (rhineTigerDeclassificationInfoMissionData.Chapter == 2)
			{
				_huntMissionDataDic.Add(item.Key, rhineTigerDeclassificationInfoMissionData);
			}
		}
		foreach (KeyValuePair<string, RhineTigerDeclassificationInfoMissionData> item3 in _rhineTigerMissionDataDic)
		{
			_allMissionDataDic.Add(item3.Key, item3.Value);
		}
		Toggle.Init(() =>
		{
			WMClientLanguage.SetLanguageTexture(Role, "Textures/RhineTigerDeclassificationInformation/ui-lyzh-qbjm-rw.png");
			WMClientLanguage.SetLanguageTexture(English, "Textures/RhineTigerDeclassificationInformation/ui-lyzh-qbjm-bt-h.png");
			_allMissionDataDic.Clear();
			foreach (KeyValuePair<string, RhineTigerDeclassificationInfoMissionData> item4 in _rhineTigerMissionDataDic)
			{
				_allMissionDataDic.Add(item4.Key, item4.Value);
			}
			SortMission();
		});
		Toggle2.Init(() =>
		{
			WMClientLanguage.SetLanguageTexture(Role, "Textures/RhineTigerDeclassificationInformation/ui-lyzh-qbjm-rw1.png");
			WMClientLanguage.SetLanguageTexture(English, "Textures/RhineTigerDeclassificationInformation/ui-lyzh-qbjm-bt-p.png");
			_allMissionDataDic.Clear();
			foreach (KeyValuePair<string, RhineTigerDeclassificationInfoMissionData> item5 in _huntMissionDataDic)
			{
				_allMissionDataDic.Add(item5.Key, item5.Value);
			}
			SortMission();
		});
	}

	private void SortMission()
	{
		_haveGetAwardCount = 0;
		List<int> list = new List<int>();
		foreach (KeyValuePair<string, RhineTigerDeclassificationInfoMissionData> item in _allMissionDataDic)
		{
			RhineTigerDeclassificationInfoMissionData value = item.Value;
			list.Add(int.Parse(value.Id));
			if (value.HasGotAward)
			{
				_haveGetAwardCount++;
			}
		}
		Common.ClearChilds(ItemLoadContent);
		LoadItem(list);
		RefreshFinishCount();
		float num = 276f * (float)_allMissionDataDic.Count - (float)(13 * (_allMissionDataDic.Count - 1));
		RectTransform component = ItemLoadContent.GetComponent<RectTransform>();
		if (num > 822f)
		{
			component.sizeDelta = new Vector2(component.sizeDelta.x, num);
		}
		else
		{
			component.sizeDelta = new Vector2(component.sizeDelta.x, 822f);
		}
		if (_resetCoroutine != null)
		{
			StopCoroutine(_resetCoroutine);
		}
		_resetCoroutine = StartCoroutine(ResetContenPos());
	}

	private IEnumerator ResetContenPos()
	{
		ScrollRect.inertia = false;
		Vector3 anPos = (ItemLoadContent as RectTransform).anchoredPosition;
		(ItemLoadContent as RectTransform).anchoredPosition = new Vector3(anPos.x, 0f, anPos.z);
		yield return 0;
		ScrollRect.inertia = true;
	}

	private void LoadItem(List<int> missionIdList)
	{
		missionIdList.Sort();
		foreach (int missionId in missionIdList)
		{
			RhineTigerDeclassificationInformationItemCtrl rhineTigerDeclassificationInformationItemCtrl = RhineTigerDeclassificationInformationItemCtrl.Show(ItemLoadContent);
			rhineTigerDeclassificationInformationItemCtrl.Init(_allMissionDataDic.get_Item(missionId.ToString()), () =>
			{
				_haveGetAwardCount++;
				RefreshFinishCount();
			});
		}
	}

	private void RefreshFinishCount()
	{
		FinishCount.text = "<Color=#FFA820>" + _haveGetAwardCount + "</Color>/" + _allMissionDataDic.Count;
	}

	protected IEnumerator ShowCD()
	{
		while (true)
		{
			int deltaS = (int)(_endTime - RpcClient.inst.ServerTime);
			Time.text = string.Format(HotBehaviour.LANG("1527"), (deltaS / 86400).ToString(), (deltaS % 86400 / 3600).ToString("00"), (deltaS % 3600 / 60).ToString("00"));
			yield return new WaitForSeconds(1f);
		}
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

	public void OnClickCoin()
	{
		StorageResInfoDialogCtrl.GetDialog().Show(_resId, isJump: true);
	}
}

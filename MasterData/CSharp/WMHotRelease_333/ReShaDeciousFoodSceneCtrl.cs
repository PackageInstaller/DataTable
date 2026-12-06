using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReShaDeciousFoodSceneCtrl : WMBaseScene
{
	public RawImage TitleImg;

	public Text FinishCount;

	public Transform ItemLoadContent;

	private Dictionary<string, ReShaFoodMissionData> _allMissionDataDic = new Dictionary<string, ReShaFoodMissionData>();

	private int _haveGetAwardCount;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/ExtraChapterScene/ui-msj-title.png");
		ReqFoodMissionInfo();
		Cookie.SetPrivate("ReShaFoodAwardRedPoint", "false");
	}

	private void ReqFoodMissionInfo()
	{
		RpcClient.inst.RpcWait("main.logic_mission.on_getReshaDeciousFoodMissionInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			InitMission(dictionary.get_Item("progressInfo") as Dictionary<string, object>);
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void InitMission(Dictionary<string, object> progressDic)
	{
		foreach (KeyValuePair<string, object> item in progressDic)
		{
			Dictionary<string, object> dictionary = item.Value as Dictionary<string, object>;
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(item.Key, LogicCache.DicReShaDiciousFoodConfig);
			ReShaFoodMissionData reShaFoodMissionData = new ReShaFoodMissionData();
			reShaFoodMissionData.Id = item.Key;
			reShaFoodMissionData.FinishName = dicByKey.get_Item("finish_name");
			reShaFoodMissionData.Type = MissionType.ReShaDeciousFood;
			reShaFoodMissionData.ConditionType = (MissionConditionType)int.Parse(dicByKey.get_Item("condition_type"));
			reShaFoodMissionData.Desc = dicByKey.get_Item("desc");
			reShaFoodMissionData.FinishDesc = dicByKey.get_Item("finish_desc");
			reShaFoodMissionData.Award = dicByKey.get_Item("award");
			reShaFoodMissionData.Complete = bool.Parse(dictionary.get_Item("complete").ToString());
			reShaFoodMissionData.Param = dicByKey.get_Item("param");
			reShaFoodMissionData.Progress = new List<int>();
			List<object> list = dictionary.get_Item("progress") as List<object>;
			foreach (object item2 in list)
			{
				reShaFoodMissionData.Progress.Add(int.Parse(item2.ToString()));
			}
			reShaFoodMissionData.GotoType = (GotoType)int.Parse(dicByKey.get_Item("goto_type"));
			reShaFoodMissionData.GotoParam = dicByKey.get_Item("goto_param");
			reShaFoodMissionData.HasGotAward = bool.Parse(dictionary.get_Item("haveGet").ToString());
			_allMissionDataDic.Add(item.Key, reShaFoodMissionData);
		}
		SortMission();
	}

	private void SortMission()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		foreach (KeyValuePair<string, ReShaFoodMissionData> item in _allMissionDataDic)
		{
			ReShaFoodMissionData value = item.Value;
			if (value.HasGotAward)
			{
				list3.Add(int.Parse(value.Id));
				_haveGetAwardCount++;
			}
			else if (value.Complete)
			{
				list.Add(int.Parse(value.Id));
			}
			else
			{
				list2.Add(int.Parse(value.Id));
			}
		}
		LoadItem(list);
		LoadItem(list2);
		LoadItem(list3);
		RefreshFinishCount();
		float num = 239f * (float)_allMissionDataDic.Count - (float)(13 * (_allMissionDataDic.Count - 1));
		RectTransform component = ItemLoadContent.GetComponent<RectTransform>();
		if (num > component.sizeDelta.y)
		{
			component.sizeDelta = new Vector2(component.sizeDelta.x, num);
		}
	}

	private void LoadItem(List<int> missionIdList)
	{
		missionIdList.Sort();
		foreach (int missionId in missionIdList)
		{
			ReshaDeciousFoodItemCtrl missionItem = ReshaDeciousFoodItemCtrl.Show(ItemLoadContent);
			missionItem.Init(_allMissionDataDic.get_Item(missionId.ToString()), () =>
			{
				missionItem.transform.SetAsLastSibling();
				_haveGetAwardCount++;
				RefreshFinishCount();
			});
		}
	}

	private void RefreshFinishCount()
	{
		FinishCount.text = $"<color=#ff9c00><size=50>{_haveGetAwardCount}</size></color>/{_allMissionDataDic.Count}";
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
}

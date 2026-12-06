using System.Collections.Generic;
using UnityEngine;

public class ActivityNoticeUICtrl : HotBehaviour
{
	public Transform NoticeImagesGroup;

	private Dictionary<int, ActivityNoticeItemCtrl> _noticeItemDic = new Dictionary<int, ActivityNoticeItemCtrl>();

	private bool _needCreat;

	private Dictionary<int, string> _activityChooseScneDic = new Dictionary<int, string>
	{
		{
			5,
			Scenes.ReShaActivityScene
		},
		{
			16,
			Scenes.RainyTrainingCamp
		},
		{
			19,
			Scenes.SkyRiderActivityScene
		},
		{
			26,
			Scenes.LastStarPeopleActivityScene
		},
		{
			31,
			Scenes.FirstStarFireNewYearActivity
		},
		{
			42,
			Scenes.FirstStarFireActivityScene
		}
	};

	private Dictionary<string, object> _redPointDic;

	private CallBackInt _showSpecialActivityBtn;

	public void Init(CallBackInt ShowSpecialActivityBtn)
	{
		int num = -1;
		_showSpecialActivityBtn = ShowSpecialActivityBtn;
		if (_needCreat)
		{
			_needCreat = false;
			foreach (KeyValuePair<int, ActivityNoticeItemCtrl> item3 in _noticeItemDic)
			{
				HotBehaviour.Destroy(item3.Value.gameObject);
			}
			_noticeItemDic.Clear();
		}
		if (_noticeItemDic.Count == 0 && !FeatureUnlockManager.FeatureLocked(FeatureType.ActivityChapter))
		{
			int num2 = 0;
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicActivityOpenTimeConfig = LogicCache.DicActivityOpenTimeConfig;
			Dictionary<int, long> activation_activity_ids = LocalPlayer.inst.model.activation_activity_ids;
			foreach (KeyValuePair<int, long> item4 in activation_activity_ids)
			{
				if (ActivitySceneCtrl.CheckActivityNoticeIsOpen(item4.Key))
				{
					int num3 = int.Parse(dicActivityOpenTimeConfig.get_Item(item4.Key).get_Item("reload_mainscene_trunk"));
					if (num3 > num2)
					{
						num2 = num3;
						num = item4.Key;
					}
				}
			}
			if (num != -1)
			{
				ActivityNoticeItemCtrl item = ActivityNoticeItemCtrl.GetItem(NoticeImagesGroup, dicActivityOpenTimeConfig.get_Item(num).get_Item("mainscene_prefab_name"), num);
				item.Show(num);
				_noticeItemDic.Add(num, item);
			}
		}
		if (_noticeItemDic.Count == 0)
		{
			ActivityNoticeItemCtrl item2 = ActivityNoticeItemCtrl.GetItem(NoticeImagesGroup, "QuickTrunkItem", num);
			item2.Show(num);
			_noticeItemDic.Add(num, item2);
		}
		if (_showSpecialActivityBtn != null)
		{
			_showSpecialActivityBtn(num);
		}
	}

	public void ShowNoRpc()
	{
		if (!_noticeItemDic.ContainsKey(-1))
		{
			ActivityNoticeItemCtrl item = ActivityNoticeItemCtrl.GetItem(NoticeImagesGroup, "QuickTrunkItem", -1);
			item.Show(-1);
			_noticeItemDic.Add(-1, item);
		}
		_needCreat = true;
	}

	public void Refresh(Dictionary<string, object> redPointDic)
	{
		_redPointDic = redPointDic;
		if (NoticeImagesGroup.childCount != 0)
		{
			ActivityNoticeItemCtrl hotComponent = NoticeImagesGroup.GetChild(0).gameObject.GetHotComponent<ActivityNoticeItemCtrl>();
			string key = hotComponent.GetActivityId().ToString();
			if (redPointDic.ContainsKey(key))
			{
				hotComponent.RefreshRedPoint(bool.Parse(redPointDic.get_Item(key).ToString()));
			}
		}
	}

	public void OnClickActivity()
	{
		if (NoticeImagesGroup.childCount == 0)
		{
			return;
		}
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		int activityId = NoticeImagesGroup.GetChild(0).gameObject.GetHotComponent<ActivityNoticeItemCtrl>().GetActivityId();
		if (activityId == -1)
		{
			string text = QuickTrunkItemCtrl.NeedGotoMapId();
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMapInfos.get_Item(text);
			GotoManager.CheckGotoCondition(GotoType.Chapter, string.Format("{0}_{1}_{2}_{3}_{4}", 1, readOnlyDictionary.get_Item("chapterId"), readOnlyDictionary.get_Item("storyLineID"), readOnlyDictionary.get_Item("nodeid"), text), (bool back) =>
			{
				AlertManager.ShowMini(HotBehaviour.LANG("432"));
			});
		}
		else if (!ActivitySceneCtrl.CheckActivityIsOpen(activityId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1685"));
			_needCreat = true;
			Init(_showSpecialActivityBtn);
		}
		else if (_activityChooseScneDic.ContainsKey(activityId))
		{
			WMSceneManager.inst.Forward(_activityChooseScneDic.get_Item(activityId), _redPointDic);
		}
		else if (activityId == 12)
		{
			WMSceneManager.inst.Forward(Scenes.RhineTigerActivityScene, "true");
		}
		else
		{
			Debug.LogError("当前活动没有跳转界面，活动id：" + activityId);
		}
	}
}

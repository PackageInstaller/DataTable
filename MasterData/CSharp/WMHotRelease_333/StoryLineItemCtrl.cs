using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StoryLineItemCtrl : HotBehaviour
{
	public Toggle ToggleItem;

	public Image Hide;

	public Image Light;

	public Text Name;

	public GameObject Lock;

	public GameObject EliteIcon;

	private int _storyId;

	private int _typeId;

	private int _chapterId;

	private CallBackInt _callBackInt;

	private long _startTime;

	private string _startStr;

	public static StoryLineItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterStoryLine/StoryLineItem.prefab", -1, string.Empty).GetHotComponent<StoryLineItemCtrl>();
	}

	public void Show(int typeId, int chapterId, int storyId, bool isLock, ToggleGroup group, CallBackInt callBackInt)
	{
		EliteIcon.SetActive(typeId == 14 && (storyId == 3 || storyId == 4));
		_storyId = storyId;
		_typeId = typeId;
		_chapterId = chapterId;
		_callBackInt = callBackInt;
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(typeId, chapterId, storyId);
		Name.text = storyLineConfigByKey.get_Item("name");
		Light.gameObject.SetActive(value: false);
		if (isLock)
		{
			Lock.SetActive(value: true);
			Hide.gameObject.SetActive(value: true);
			Light.gameObject.SetActive(value: false);
			return;
		}
		if (_typeId == 4)
		{
			_startStr = LogicCache.DicExtendChapterStoryLineConfig.get_Item(chapterId + "_" + storyId).get_Item("unlock_time");
			if (_startStr != "-1")
			{
				_startTime = LogicUtils.DateTimeToUnixTimeStamp(_startStr);
				if (RpcClient.inst.ServerTime - _startTime < 0)
				{
					Lock.SetActive(value: true);
					Hide.gameObject.SetActive(value: true);
					Light.gameObject.SetActive(value: false);
					return;
				}
			}
		}
		if (_typeId == 7)
		{
			_startStr = LogicCache.DicActivityStoryLine.get_Item(storyId).get_Item("unlock_time");
			if (_startStr != "-1")
			{
				_startTime = LogicUtils.DateTimeToUnixTimeStamp(_startStr);
				if (RpcClient.inst.ServerTime - _startTime < 0)
				{
					Lock.SetActive(value: true);
					Hide.gameObject.SetActive(value: true);
					Light.gameObject.SetActive(value: false);
					return;
				}
			}
		}
		ToggleItem.onValueChanged.AddListener(ToggleChange);
		ToggleItem.group = group;
	}

	public void ToggleChange(bool isChange)
	{
		Hide.gameObject.SetActive(!isChange);
		Light.gameObject.SetActive(isChange);
		Name.color = ((!isChange) ? new Color(0.6196f, 0.6156f, 151f / 255f) : new Color(0.1215f, 0.1176f, 0.1098f));
		if (isChange && _callBackInt != null)
		{
			_callBackInt(_storyId);
		}
	}

	public void OnClickUnLockStory()
	{
		if (_startTime == 0)
		{
			if (_typeId == 1 || _typeId == 6)
			{
				if (_chapterId == 2 && _storyId == 3)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.AirForceLine, showTips: true))
					{
					}
				}
				else if (_chapterId == 2 && _storyId == 4 && !FeatureUnlockManager.FeatureLocked(FeatureType.UnionLine, showTips: true))
				{
				}
			}
			else if (_typeId == 4 || _typeId == 9)
			{
				if (_chapterId == 1 && _storyId == 2)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.ExtraOneSecond, showTips: true))
					{
					}
				}
				else if (_chapterId == 3 && _storyId == 5)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.ExtraOneOther2, showTips: true))
					{
					}
				}
				else if (_chapterId == 3 && _storyId == 6)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.ExtraOneOther3, showTips: true))
					{
					}
				}
				else if (_chapterId == 2 && _storyId == 7)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.SkyKnightStory2, showTips: true))
					{
					}
				}
				else if (_chapterId == 4 && _storyId == 8)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.SkyBingQiStroy1, showTips: true))
					{
					}
				}
				else if (_chapterId == 4 && _storyId == 9)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.SkyBingQiStroy2, showTips: true))
					{
					}
				}
				else if (_chapterId == 6 && _storyId == 12)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.RhineTigerStory2, showTips: true))
					{
					}
				}
				else if (_chapterId == 7 && _storyId == 13)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.SecretChapter1, showTips: true))
					{
					}
				}
				else if (_chapterId == 7 && _storyId == 14)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.SecretChapter2, showTips: true))
					{
					}
				}
				else if (_chapterId == 5 && _storyId == 16)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.FengShou, showTips: true))
					{
					}
				}
				else if (_chapterId == 8 && _storyId == 18)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.ReinforcementSquaStoryLineTwo, showTips: true))
					{
					}
				}
				else if (_chapterId == 9 && _storyId == 20)
				{
					if (!FeatureUnlockManager.FeatureLocked(FeatureType.ArmoredTroopsStoryLineTwo, showTips: true))
					{
					}
				}
				else if (_chapterId == 10 && _storyId == 22)
				{
					if (!FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.XingHuoShanYao, showMini: true, "2278"))
					{
					}
				}
				else if (_chapterId == 11 && _storyId == 24 && !FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.XingHuoQiBing, showMini: true, "2283"))
				{
				}
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("1072"));
			}
		}
		else if (RpcClient.inst.ServerTime - _startTime < 0)
		{
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), _startStr));
		}
	}
}

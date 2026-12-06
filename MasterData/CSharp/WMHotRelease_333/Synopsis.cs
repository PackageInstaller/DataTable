using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Synopsis : WMBaseDialog
{
	public RawImage BG;

	public Text storyLine;

	public Text storyName;

	public Text storyType;

	public Text storyTitle;

	public Text StoryOnlyName;

	public TextMeshProUGUI content_label;

	public Text Tip;

	private WMCallBackVoid callBackVoid;

	private WMCallBackVoid _callBackClose;

	public static Synopsis GetDialog(Transform parent, string path)
	{
		Synopsis synopsis = LogicUtils.AddChild<Synopsis>(parent, "ScenePrefabs/Synopsis/" + path + ".prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(synopsis.transform);
		return synopsis;
	}

	public void Show(int _storyLineID, int _storyType, string _mapName, string _script_id, string _storyTableName, WMCallBackVoid _callBackVoid, string mapId = "")
	{
		if (_script_id == "10066")
		{
			_script_id = "10005";
		}
		_dialogLogName = "剧情简述界面";
		EffectUtils.ShowBlurEffect(gameObject, BG);
		callBackVoid = _callBackVoid;
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(_script_id, LogicCache.DicSynopsisConfig);
		IReadOnlyDictionary<string, string> readOnlyDictionary;
		if (string.IsNullOrEmpty(mapId))
		{
			readOnlyDictionary = LogicCache.GetDicByKey(_storyLineID, LogicCache.DicChapterStoryLineConfig);
		}
		else
		{
			IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(mapId);
			readOnlyDictionary = LogicCache.GetStoryLineConfigByKey(int.Parse(mapsDicByKey.get_Item("type")), int.Parse(mapsDicByKey.get_Item("chapterId")), _storyLineID);
		}
		if (dicByKey.Count == 0)
		{
			content_label.text = string.Empty;
		}
		else
		{
			content_label.text = dicByKey.get_Item("synopsis");
		}
		if (content_label.preferredWidth > content_label.rectTransform.rect.size.x)
		{
			content_label.alignment = TextAlignmentOptions.MidlineLeft;
		}
		else
		{
			content_label.alignment = TextAlignmentOptions.Midline;
		}
		try
		{
			if (string.IsNullOrWhiteSpace(_mapName) || _mapName == string.Empty)
			{
				_mapName = dicByKey.get_Item("file_name");
			}
			if (string.IsNullOrEmpty(readOnlyDictionary.get_Item("name")))
			{
				StoryOnlyName.text = "「" + _mapName + "」";
			}
			else
			{
				switch (_storyTableName)
				{
				case "t_story_content_A1":
					StoryOnlyName.text = "「" + HotBehaviour.LANG("1062") + "·" + _mapName + "」";
					break;
				case "t_story_content_A2":
					StoryOnlyName.text = "「" + HotBehaviour.LANG("2138") + "·" + _mapName + "」";
					break;
				case "t_story_content_B1":
					if (readOnlyDictionary.ContainsKey("chapter_id"))
					{
						if (readOnlyDictionary.get_Item("chapter_id") == "1")
						{
							StoryOnlyName.text = "「" + HotBehaviour.LANG("2064") + "·" + _mapName + "」";
						}
						else if (readOnlyDictionary.get_Item("chapter_id") == "2")
						{
							StoryOnlyName.text = "「" + HotBehaviour.LANG("2067") + "·" + _mapName + "」";
						}
						else
						{
							StoryOnlyName.text = "「" + readOnlyDictionary.get_Item("name") + "·" + _mapName + "」";
						}
						break;
					}
					goto default;
				default:
					StoryOnlyName.text = "「" + readOnlyDictionary.get_Item("name") + "·" + _mapName + "」";
					break;
				}
			}
			storyType.text = GetStoryType(_storyType) + "  -";
			storyTitle.text = "【" + dicByKey.get_Item("storyTitle") + "】";
		}
		catch (KeyNotFoundException)
		{
			if (HotApp.inst.IsEditor)
			{
				content_label.text = "故事线和剧情简述表中没有配置，请检查t_maps、t_chapter_story_line的storyLineID，t_synopsis的storyTitle";
			}
			throw new Exception("没有在表中配相应的剧情简述");
		}
	}

	public void Show_OnlyStory(WMCallBackVoid _callBackVoid)
	{
		_dialogLogName = "纯剧情简述界面";
		EffectUtils.ShowBlurEffect(gameObject, BG);
		callBackVoid = _callBackVoid;
	}

	public void Show_OnlySkipMV(WMCallBackVoid callBackOK, WMCallBackVoid callBackClose)
	{
		_dialogLogName = "视频跳过界面";
		Tip.text = HotBehaviour.LANG("832");
		EffectUtils.ShowBlurEffect(gameObject, BG);
		callBackVoid = callBackOK;
		_callBackClose = callBackClose;
	}

	public void OnClickOk()
	{
		HideDialog();
		if (callBackVoid != null)
		{
			callBackVoid();
		}
	}

	public void OnClickClose()
	{
		if (_callBackClose != null)
		{
			_callBackClose();
		}
		HideDialog();
	}

	private string GetStoryType(int _storyType)
	{
		string result = string.Empty;
		switch (_storyType)
		{
		case 1:
			result = HotBehaviour.LANG("833");
			break;
		case 2:
			result = HotBehaviour.LANG("834");
			break;
		case 3:
			result = HotBehaviour.LANG("835");
			break;
		}
		return result;
	}
}

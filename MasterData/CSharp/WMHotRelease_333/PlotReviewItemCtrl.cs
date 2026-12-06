using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlotReviewItemCtrl : HotBehaviour
{
	public RawImage PlotImage;

	public Text Name;

	public Image BG;

	public Image NameBG;

	public WmCommonButton WmBtn;

	public GameObject UnLock;

	public GameObject Lock;

	private string _storyId;

	private CallBackString _onClick;

	private bool _isLock;

	private string needContinueID = "10068";

	private int storyLineID;

	private int storyType;

	private string mapName = string.Empty;

	private string map_id = string.Empty;

	private string storyName = string.Empty;

	private void Start()
	{
		WmBtn.onClick.AddListener(OnPointerUp);
	}

	private void Destory()
	{
		WmBtn.onClick.RemoveAllListeners();
	}

	public static PlotReviewItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/FileScene/PlotReviewItem.prefab", -1, string.Empty).GetHotComponent<PlotReviewItemCtrl>();
	}

	public void Show(string storyId, bool isLock, CallBackString onClick)
	{
		_onClick = onClick;
		_storyId = storyId;
		_isLock = isLock;
		Lock.SetActive(_isLock);
		UnLock.SetActive(!_isLock);
		string spriteName = ((!_isLock) ? "ui-jqhg-2j-bfd1" : "ui-jqhg-2j-bfd2");
		string spriteName2 = ((!_isLock) ? "ui-jqhg-2j-mc1" : "ui-jqhg-2j-mc2");
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			Name.resizeTextForBestFit = true;
		}
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(_storyId, LogicCache.DicSynopsisConfig);
		Name.text = ((!string.IsNullOrEmpty(dicByKey.get_Item("file_name"))) ? dicByKey.get_Item("file_name") : _storyId);
		WMResourcesHelper.LoadSpriteToImage(BG, "FileScene", spriteName);
		WMResourcesHelper.LoadSpriteToImage(NameBG, "FileScene", spriteName2);
		string text = ((!string.IsNullOrEmpty(dicByKey.get_Item("image_name"))) ? dicByKey.get_Item("image_name") : "unlock-common");
		string text2 = ((!_isLock) ? text : "lock-common");
		WMResourcesHelper.LoadTextureToRawImage(PlotImage, "Textures/FileScene/" + text2 + ".png", (Texture tex) =>
		{
			PlotImage.SetNativeSize();
		});
		if (_isLock)
		{
			return;
		}
		storyLineID = 1;
		storyType = 1;
		mapName = string.Empty;
		map_id = string.Empty;
		string storyId2 = _storyId;
		storyName = storyId2.Remove(storyId2.Length - 4, 4);
		if (IsBeginner_guide_story(_storyId, out map_id))
		{
			if (!string.IsNullOrEmpty(map_id))
			{
				IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(map_id);
				storyLineID = int.Parse(mapsDicByKey.get_Item("storyLineID"));
				mapName = mapsDicByKey.get_Item("mapName");
			}
			storyType = 3;
			return;
		}
		IReadOnlyDictionary<string, string> mapConfigByStoryId = LogicCache.GetMapConfigByStoryId(_storyId);
		if (mapConfigByStoryId.Count < 1)
		{
			return;
		}
		if (mapConfigByStoryId.get_Item("before_battle_story") == _storyId)
		{
			map_id = mapConfigByStoryId.get_Item("id");
			if (int.Parse(mapConfigByStoryId.get_Item("mode")) == 9999)
			{
				storyLineID = int.Parse(mapConfigByStoryId.get_Item("storyLineID"));
				storyType = 3;
				mapName = mapConfigByStoryId.get_Item("mapName");
			}
			else
			{
				storyLineID = int.Parse(mapConfigByStoryId.get_Item("storyLineID"));
				storyType = 1;
				mapName = mapConfigByStoryId.get_Item("mapName");
			}
		}
		else if (mapConfigByStoryId.get_Item("win_story") == _storyId)
		{
			map_id = mapConfigByStoryId.get_Item("id");
			storyLineID = int.Parse(mapConfigByStoryId.get_Item("storyLineID"));
			storyType = 2;
			mapName = mapConfigByStoryId.get_Item("mapName");
		}
	}

	public void OnPointerUp()
	{
		if (_isLock)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1565"));
			return;
		}
		string scriptId = _storyId;
		if (needContinueID == _storyId)
		{
			scriptId = "10067";
		}
		StoryManager.Inst.ShowStoryDialog(storyName.ToString(), scriptId, storyLineID, storyType, mapName, map_id, () =>
		{
			if (needContinueID == _storyId && !StoryDialogCtrl.GetLastIsSkip())
			{
				Object.Destroy(StoryManager.Inst._dialog.gameObject);
				StoryManager.Inst._dialog = null;
				StoryManager.Inst.ShowStoryDialog(storyName.ToString(), needContinueID, storyLineID, storyType, mapName, map_id, null);
			}
		});
		if (_onClick != null)
		{
			_onClick(_storyId);
		}
	}

	public bool IsBeginner_guide_story(string _storyScriptId, out string map_id)
	{
		map_id = string.Empty;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicBeginnerGuideStoryConfig = LogicCache.DicBeginnerGuideStoryConfig;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicBeginnerGuideStoryConfig)
		{
			if (_storyScriptId == item.Value.get_Item("script_id"))
			{
				map_id = item.Value.get_Item("map_id");
				return true;
			}
		}
		return false;
	}
}

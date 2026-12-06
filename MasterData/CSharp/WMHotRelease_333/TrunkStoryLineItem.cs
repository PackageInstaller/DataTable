using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TrunkStoryLineItem : HotBehaviour
{
	public Text ChapterName;

	public Text StoryLineName;

	public Text NormalCount;

	public bool ShowEliteCount;

	public Text EliteCount;

	public bool ShowDesec;

	public Text Desc;

	public RawImage BG;

	public Button EnterBtn;

	public GameObject LockText;

	public GameObject NewParent;

	private CallBackInt _callback;

	private int _storyId;

	private bool _isLock;

	public float _lockColor = 0.2f;

	private int _chapterId;

	private bool _needShowNew;

	private void Awake()
	{
		EnterBtn.onClick.AddListener(OnClickEnter);
	}

	private void OnDestroy()
	{
		EnterBtn.onClick.RemoveAllListeners();
	}

	public void Init(int chapterId, int storyId, string chapterName, int normalCount, int eliteCount, bool isLock, CallBackInt callback)
	{
		_chapterId = chapterId;
		_storyId = storyId;
		_isLock = isLock;
		_callback = callback;
		ChapterName.text = chapterName;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicChapterStoryLineConfig.get_Item(_storyId);
		StoryLineName.text = readOnlyDictionary.get_Item("name");
		LockText.SetActive(value: false);
		if (_isLock)
		{
			ShowLock();
			return;
		}
		_needShowNew = bool.Parse(Cookie.GetPrivate("TrunkStoryNew" + _chapterId + "_" + _storyId, "true"));
		NewParent.SetActive(_needShowNew);
		if (_needShowNew)
		{
			RedPoint.ShowNew(NewParent.transform);
		}
		float num = float.Parse(readOnlyDictionary.get_Item("max_count"));
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			NormalCount.text = "\u00a0\u00a0" + Mathf.Round((float)(normalCount * 100) / num) + "%";
		}
		else
		{
			NormalCount.text = Mathf.Round((float)(normalCount * 100) / num) + "%";
		}
		if (ShowEliteCount)
		{
			float num2 = float.Parse(readOnlyDictionary.get_Item("max_elite_count"));
			if (WMClientLanguage.CurrentLanguage == Language.en)
			{
				EliteCount.text = "\u00a0\u00a0" + Mathf.Round((float)(eliteCount * 100) / num2) + "%";
			}
			else
			{
				EliteCount.text = Mathf.Round((float)(eliteCount * 100) / num2) + "%";
			}
		}
		if (ShowDesec && readOnlyDictionary.ContainsKey("desc"))
		{
			Desc.text = readOnlyDictionary.get_Item("desc");
		}
	}

	public void ShowLock()
	{
		_isLock = true;
		_needShowNew = false;
		NewParent.SetActive(value: false);
		LockText.SetActive(_isLock);
		NormalCount.gameObject.SetActive(value: false);
		if (ShowEliteCount)
		{
			EliteCount.gameObject.SetActive(value: false);
		}
		ChapterName.color = new Color(ChapterName.color.r * _lockColor, ChapterName.color.g * _lockColor, ChapterName.color.b * _lockColor, ChapterName.color.a);
		StoryLineName.color = new Color(StoryLineName.color.r * _lockColor, StoryLineName.color.g * _lockColor, StoryLineName.color.b * _lockColor, StoryLineName.color.a);
		BG.color = new Color(BG.color.r * _lockColor, BG.color.g * _lockColor, BG.color.b * _lockColor, BG.color.a);
	}

	public void OnClickEnter()
	{
		if (_isLock)
		{
			ChapterSceneCtrl.CheakLock(1, _chapterId, _storyId, showTip: true);
			return;
		}
		if (_needShowNew)
		{
			Cookie.SetPrivate("TrunkStoryNew" + _chapterId + "_" + _storyId, "false");
			_needShowNew = false;
			NewParent.SetActive(_needShowNew);
		}
		if (_callback != null)
		{
			_callback(_storyId);
		}
	}
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlotFileStoryLineItemCtrl : HotBehaviour
{
	public Toggle ToggleItem;

	public Image Hide;

	public Image Light;

	public Text LightName;

	public Text HideName;

	public GameObject Lock;

	private int _storyId;

	private CallBackInt _callBackInt;

	public static PlotFileStoryLineItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/FileScene/PlotFileStoryLineItem.prefab", -1, string.Empty).GetHotComponent<PlotFileStoryLineItemCtrl>();
	}

	public void Show(int storyId, int typeId, int chapterId, bool isLock, ToggleGroup group, CallBackInt callBackInt)
	{
		gameObject.SetActive(value: true);
		_storyId = storyId;
		_callBackInt = callBackInt;
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(typeId, chapterId, storyId);
		LightName.text = storyLineConfigByKey.get_Item("name");
		HideName.text = storyLineConfigByKey.get_Item("name");
		ToggleItem.gameObject.SetActive(!isLock);
		Lock.SetActive(isLock);
		Hide.gameObject.SetActive(value: true);
		Light.gameObject.SetActive(value: false);
		if (!isLock)
		{
			ToggleItem.onValueChanged.AddListener(ToggleChange);
			ToggleItem.group = group;
		}
	}

	public void ChangeName(string name)
	{
		LightName.text = name;
		HideName.text = name;
	}

	private void OnEnable()
	{
		ToggleItem.onValueChanged.RemoveAllListeners();
		ToggleItem.isOn = false;
	}

	public void ToggleChange(bool isChange)
	{
		Hide.gameObject.SetActive(!isChange);
		Light.gameObject.SetActive(isChange);
		if (isChange && _callBackInt != null)
		{
			_callBackInt(_storyId);
		}
	}

	public void OnClickUnLockStory()
	{
		AlertManager.ShowMini("故事线未解锁");
	}

	public int GetStoryId()
	{
		return _storyId;
	}
}

using UnityEngine;
using UnityEngine.UI;

public class ActivityItemBtnCtrl : HotBehaviour
{
	public GameObject SelectUI;

	public RawImage ChapterImage;

	public CanvasGroup ChapterCanvas;

	public Toggle ToggleItem;

	public Transform RedParent;

	public Transform RedNewParent;

	public Text ActivityNameText;

	private int _activityId;

	private bool _onShowSelectUI;

	private CallBackInt _onSelectCallBack;

	public static ActivityItemBtnCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ActivityScene/ActivityItemBtn", -1, string.Empty).GetHotComponent<ActivityItemBtnCtrl>();
	}

	public void Init(int activityId, ToggleGroup group, CallBackInt onSelectCallBack)
	{
		_activityId = activityId;
		_onSelectCallBack = onSelectCallBack;
		_onShowSelectUI = false;
		ToggleItem.onValueChanged.AddListener(ToggleChange);
		ToggleItem.group = group;
		ChangeChapterImage(_activityId.ToString());
		ActivityNameText.text = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("activity_name");
		ChapterCanvas.alpha = 0.7f;
		RedPoint.Show(RedParent);
		RedParent.gameObject.SetActive(value: false);
		RedPoint.ShowNew(RedNewParent);
		RedNewParent.gameObject.SetActive(value: false);
	}

	public void ChangeLight(bool isNew)
	{
		RedParent.gameObject.SetActive(isNew);
	}

	public void ChangeNew(bool isNew)
	{
		RedNewParent.gameObject.SetActive(isNew);
	}

	public void ToggleChange(bool isChange)
	{
		if (!_onShowSelectUI && isChange)
		{
			ShowSelectUI();
			if (_onSelectCallBack != null)
			{
				_onSelectCallBack(_activityId);
			}
		}
		else if (_onShowSelectUI && !isChange)
		{
			ShowDeselectUI();
		}
	}

	public void ShowSelectUI()
	{
		_onShowSelectUI = true;
		SelectUI.SetActive(value: true);
		ChapterCanvas.alpha = 1f;
	}

	public void ShowDeselectUI()
	{
		_onShowSelectUI = false;
		SelectUI.SetActive(value: false);
		ChapterCanvas.alpha = 0.7f;
	}

	public void ChangeChapterImage(string activityStr)
	{
		if (activityStr == "3")
		{
			activityStr = SevenDaysSignPanelCtrl.CanSignRoundStr;
		}
		if (activityStr == "10")
		{
			activityStr = "10-" + TrialChapterPanelCtrl.MinChapterId;
		}
		WMResourcesHelper.LoadTextureToRawImage(ChapterImage, "ActivityScene/ui-hd-" + activityStr + ".png");
	}
}

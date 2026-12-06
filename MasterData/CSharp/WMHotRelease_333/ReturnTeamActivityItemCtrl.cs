using UnityEngine;
using UnityEngine.UI;

public class ReturnTeamActivityItemCtrl : HotBehaviour
{
	public GameObject SelectUI;

	public CanvasGroup ChapterCanvas;

	public Toggle ToggleItem;

	public Transform RedParent;

	public Transform RedNewParent;

	public Text ActivityNameText;

	private int _activityId;

	private bool _onShowSelectUI;

	private CallBackInt _onSelectCallBack;

	public static ReturnTeamActivityItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ActivityScene/ReturnTeam/ReturnTeamActivityItem", -1, string.Empty).GetHotComponent<ReturnTeamActivityItemCtrl>();
	}

	public void Init(int activityId, ToggleGroup group, CallBackInt onSelectCallBack)
	{
		_activityId = activityId;
		_onSelectCallBack = onSelectCallBack;
		_onShowSelectUI = false;
		ToggleItem.onValueChanged.AddListener(ToggleChange);
		ToggleItem.group = group;
		ActivityNameText.text = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("activity_name");
		ChapterCanvas.alpha = 0.5f;
		RedPoint.Show(RedParent);
		RedParent.gameObject.SetActive(value: false);
		RedPoint.ShowNew(RedNewParent);
		RedNewParent.gameObject.SetActive(value: false);
	}

	public void ChangeLight(bool isNew)
	{
	}

	public void ChangeNew(bool isNew)
	{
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
		ChapterCanvas.alpha = 0.5f;
	}
}

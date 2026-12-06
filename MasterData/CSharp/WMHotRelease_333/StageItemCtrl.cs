using UnityEngine;
using UnityEngine.UI;

public class StageItemCtrl : HotBehaviour
{
	public GameObject Hide;

	public GameObject Select;

	public GameObject LockSelect;

	public Text Num;

	public Text Num2;

	public Text Num3;

	public Text Num4;

	public GameObject LockBase;

	public Toggle ToggleStage;

	private int _stage;

	private bool _isLock;

	private CallBackBoolobject _callback;

	public static StageItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Activity/StageItem.prefab", -1, string.Empty).GetHotComponent<StageItemCtrl>();
	}

	public void Init(int stage, bool isLock, ToggleGroup group, CallBackBoolobject callback)
	{
		_stage = stage;
		_isLock = isLock;
		_callback = callback;
		string text = _stage.ToString("00");
		Num.text = text;
		Num2.text = text;
		Num3.text = text;
		Num4.text = text;
		if (isLock)
		{
			LockBase.gameObject.SetActive(value: true);
			Select.SetActive(value: false);
			ToggleStage.group = group;
			ToggleStage.onValueChanged.AddListener(LockToggleChange);
		}
		else
		{
			LockSelect.SetActive(value: false);
			ToggleStage.group = group;
			ToggleStage.onValueChanged.AddListener(ToggleChange);
		}
	}

	public void ToggleChange(bool isChange)
	{
		Select.SetActive(isChange);
		Hide.SetActive(!isChange);
		if (isChange && _callback != null)
		{
			_callback(_isLock, _stage);
		}
	}

	public void LockToggleChange(bool isChange)
	{
		LockSelect.SetActive(isChange);
		Hide.SetActive(!isChange);
		if (isChange && _callback != null)
		{
			_callback(_isLock, _stage);
		}
	}
}

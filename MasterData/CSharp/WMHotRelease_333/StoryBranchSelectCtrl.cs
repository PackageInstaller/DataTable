using TMPro;
using UnityEngine;

public class StoryBranchSelectCtrl : HotBehaviour
{
	public TextMeshProUGUI Tip;

	private string _selectTipStr;

	private int _selectIndex = -1;

	private CallBackInt _clickCallBack;

	public static StoryBranchSelectCtrl GetBranchSelect(Transform parent)
	{
		return LogicUtils.AddChild<StoryBranchSelectCtrl>(parent, "ScenePrefabs/Story/StoryBranchSelect", -1, string.Empty, isSetSizeZero: false);
	}

	public void Init(int selectIndex, string selectTipStr, CallBackInt clickCallBack)
	{
		_selectIndex = selectIndex;
		_selectTipStr = selectTipStr;
		_clickCallBack = clickCallBack;
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			GetComponent<RectTransform>().sizeDelta = new Vector2(956f, 80f);
			_selectTipStr = _selectTipStr.Replace("<b>", string.Empty);
			_selectTipStr = _selectTipStr.Replace("</b>", string.Empty);
		}
		Tip.text = _selectTipStr;
		OnClickUp();
	}

	public void OnClickDown()
	{
		Tip.text = "<color=#ffffff>" + _selectTipStr + "</color>";
	}

	public void OnClickUp()
	{
		Tip.text = "<color=#373632>" + _selectTipStr + "</color>";
	}

	public void OnClick()
	{
		if (_clickCallBack != null)
		{
			_clickCallBack(_selectIndex);
		}
		_clickCallBack = null;
	}
}

using System.Collections.Generic;
using UnityEngine;

public class WMBaseDialog : HotBehaviour
{
	private static Dictionary<int, WMBaseDialog> _allDialogs = new Dictionary<int, WMBaseDialog>();

	private static int _globalDialogId = 0;

	public bool AutoDestoryWhenChange = true;

	protected string _dialogLogName = string.Empty;

	private int _dialogId = -1;

	public static Dictionary<int, WMBaseDialog> GetAllDialogs()
	{
		return _allDialogs;
	}

	protected void Awake()
	{
		_dialogId = _globalDialogId++;
		_allDialogs.set_Item(_dialogId, this);
	}

	protected void OnDestroy()
	{
		if (_allDialogs.ContainsKey(_dialogId))
		{
			_allDialogs.Remove(_dialogId);
			return;
		}
		Debug.LogError("ERROR! 没有找到此弹窗ID：" + _dialogId + "，弹窗名称：" + gameObject.name);
	}

	public static string GetCurrentDialgLogName()
	{
		if (_allDialogs.ContainsKey(_globalDialogId))
		{
			return _allDialogs.get_Item(_globalDialogId)._dialogLogName;
		}
		return string.Empty;
	}

	public void ShowDialog()
	{
		AutoDestoryWhenChange = false;
		WMUIAnimationUtil.GetInstance().PlayDialogShowAnimation(gameObject, AfterShow);
	}

	public void HideDialog()
	{
		WMUIAnimationUtil.GetInstance().PlayDialogHideAnimation(gameObject, AfterHide);
	}

	public virtual void AfterShow()
	{
		AutoDestoryWhenChange = true;
	}

	public virtual void AfterHide()
	{
		HotBehaviour.Destroy(gameObject);
	}
}

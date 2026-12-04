using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class ComUserTitleItemView : AUIItemView
{
	[SerializeField]
	public UIButton btnChangeTitle;

	[SerializeField]
	public GameObject goEmpty;

	[SerializeField]
	public Transform transTitle;

	private int _titleId;

	private LobbyUserDecorationInfo _titleInfo;

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
		RecycleDecoration();
		_titleId = 0;
	}

	private void RecycleDecoration()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_titleInfo);
		_titleInfo = default;
	}

	private void Refresh()
	{
		RecycleDecoration();
		if (_titleId != 0)
		{
			goEmpty.SetActive(value: false);
			transTitle.gameObject.SetActive(value: true);
			_titleInfo = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(_titleId, transTitle, Vector3.zero, Vector3.zero, Vector3.one);
		}
		else
		{
			goEmpty.SetActive(value: true);
			transTitle.gameObject.SetActive(value: false);
		}
	}

	public void Refresh(int titleId)
	{
		if (titleId != _titleId)
		{
			_titleId = titleId;
			Refresh();
		}
	}

	public void ResetRectTransMidCenter()
	{
		UIUtils.ResetRectTransMidCenter(_titleInfo.RectTrans);
	}

	public void ResetRectTransLeftMid()
	{
		UIUtils.ResetRectTransLeftMid(_titleInfo.RectTrans);
	}
}

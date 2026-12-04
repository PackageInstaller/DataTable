using CSnap.Client;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.UIFramework;
using Main.Client;
using UnityEngine;
using cfg.common;

public class ComUserEntryItemView : AUIItemView
{
	[SerializeField]
	public Transform transTitle;

	private int _entryId;

	private LobbyUserDecorationInfo _entryInfo;

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
		RecycleDecoration();
		_entryId = 0;
	}

	private void RecycleDecoration()
	{
		ChangeHeadState(showHide: true);
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_entryInfo, Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3);
		}
		else
		{
			PoolService poolService = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPoolService();
			if (poolService != null && _entryInfo.gObj != null)
			{
				poolService.GetDefault().Release(_entryInfo.gObj);
			}
		}
		_entryInfo = default;
	}

	private void Refresh()
	{
		RecycleDecoration();
		if (_entryId == 0)
		{
			return;
		}
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			_entryInfo = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(_entryId, transTitle, Vector3.zero, Vector3.zero, Vector3.one);
			return;
		}
		_entryInfo = default;
		_entryInfo.id = _entryId;
		PoolService poolService = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPoolService();
		if (poolService != null)
		{
			DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(_entryId);
			if (decorationConfig != null)
			{
				_entryInfo.gObj = poolService.GetDefault().Spawn(decorationConfig.Prefab, transTitle).GetGameObject();
				if (_entryInfo.gObj != null)
				{
					_entryInfo.gObj.transform.localPosition = Vector3.zero;
					_entryInfo.gObj.transform.localEulerAngles = Vector3.zero;
					_entryInfo.gObj.transform.localScale = Vector3.one;
				}
			}
		}
		_entryInfo.RefreshData();
	}

	public void Refresh(int titleId)
	{
		if (titleId != _entryId)
		{
			_entryId = titleId;
			Refresh();
			ResetRectRransWidthMidStretch();
		}
	}

	public void InGameRefresh(int titleId)
	{
		Refresh(titleId);
		_entryInfo.Play();
	}

	public void SetWidth(float size)
	{
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		}
	}

	public void ResetRectTransMidCenter()
	{
		UIUtils.ResetRectTransMidCenter(_entryInfo.RectTrans);
	}

	public void ResetRectTransLeftMid()
	{
		UIUtils.ResetRectTransLeftMid(_entryInfo.RectTrans);
	}

	public void ResetRectRransWidthMidStretch()
	{
		UIUtils.SetAnchorWidthMidStretch(_entryInfo.RectTrans);
	}

	public void ChangeHeadState(bool showHide)
	{
		if (!(_entryInfo.gObj == null))
		{
			Transform transform = _entryInfo.gObj.transform.Find("Icon");
			if (transform != null)
			{
				UIUtils.SetActive(transform.gameObject, showHide);
			}
		}
	}
}

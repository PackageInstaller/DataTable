using System;
using System.Collections.Generic;
using Entitas;

namespace CSnap.Client;

public class UTCAReloadHideUIProcess : IUTCAModelProcess<UTCAReloadHideUIParam>, IUTCAModelProcessBase, IResetable
{
	public UTCAReloadDataCollection ReloadDataCollection;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAReloadHideUIParam>> monoOperators { get; set; }

	public UTCAReloadHideUIParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		ReloadDataCollection = controller.RequestProgressDataCollection<UTCAReloadDataCollection>(UpdateUIShowAndHide);
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
		controller?.SendProcessCallBack(UpdateUIShowAndHide);
	}

	public void OnUTCAPause()
	{
		ShowCompleteCrosshair();
	}

	public void DisposeProgress()
	{
		ReloadDataCollection = null;
	}

	public void Reset()
	{
		DisposeProgress();
	}

	protected void UpdateUIShowAndHide()
	{
		if (ReloadDataCollection.bIsReloading)
		{
			ShowReloadUIOnly();
		}
		else
		{
			ShowCompleteCrosshair();
		}
	}

	protected void ShowCompleteCrosshair()
	{
		if (Param == null)
		{
			return;
		}
		Param.isShow = true;
		if (monoOperators == null)
		{
			return;
		}
		foreach (IUTCAMonoOperator<UTCAReloadHideUIParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	protected virtual void ShowReloadUIOnly()
	{
		Param.isShow = false;
		foreach (IUTCAMonoOperator<UTCAReloadHideUIParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}
}

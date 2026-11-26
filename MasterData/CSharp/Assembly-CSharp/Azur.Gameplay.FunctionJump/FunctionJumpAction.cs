using System;
using Lens.Framework;

namespace Azur.Gameplay.FunctionJump;

public class FunctionJumpAction : IClass
{
	public Action OnOpen;

	public Action OnBlocked;

	public Action OnInterrupted;

	public Action OnResume;

	public Action OnClose;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int FunctionId { get; set; }

	public int sId { get; set; }

	public virtual bool IsResumable => false;

	public FunctionJumpAction()
	{
		FunctionId = 0;
	}

	public void OnReset()
	{
		OnOpen = null;
		OnBlocked = null;
		OnInterrupted = null;
		OnResume = null;
		OnClose = null;
	}

	public FunctionJumpAction(int functionId)
	{
		FunctionId = functionId;
	}

	public void InitSID(int sid)
	{
		sId = sid;
	}

	public virtual bool CheckSpecialInterrupt()
	{
		return false;
	}

	public virtual void InvokeOpen()
	{
		OnOpen?.Invoke();
	}

	public virtual void InvokeBlocked()
	{
		OnBlocked?.Invoke();
	}

	public virtual void OnBlockedHandle(BlockedReason reason)
	{
	}

	public virtual void InvokeInterrupted()
	{
		OnInterrupted?.Invoke();
	}

	public virtual void InvokeResume()
	{
		OnResume?.Invoke();
	}

	public virtual void InvokeClose()
	{
		OnClose?.Invoke();
	}
}

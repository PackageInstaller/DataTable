namespace Lens.Gameplay.UI.BlackMask.Slot;

public abstract class BaseBlackMaskSlot
{
	protected readonly struct SlotPlayToken
	{
		internal readonly BlackMaskHandle m_Handle;

		internal readonly long m_Version;

		internal SlotPlayToken(BlackMaskHandle handle, long version)
		{
			m_Handle = handle;
			m_Version = version;
		}
	}

	internal BlackMaskManager Manager;

	internal EBlackMaskSlotType SlotType;

	protected BlackMaskSpec m_Spec;

	protected BlackMaskHandle m_Handle;

	private long m_PlayVersion;

	public virtual bool SupportsHandoff => false;

	public virtual bool SupportsVisualPreempt => false;

	protected virtual bool NotifyFadeInImmediatelyWhenSkipped => true;

	public virtual void OnCreate()
	{
	}

	public virtual bool CanPlay(BlackMaskSpec spec)
	{
		return true;
	}

	public virtual bool CanHandoffCovered(BlackMaskSpec nextSpec)
	{
		return SupportsHandoff;
	}

	public void Play(BlackMaskSpec spec, BlackMaskHandle handle)
	{
		AdoptOwner(spec, handle);
		OnPlay(spec, handle);
		if ((spec.IsSkipFadeIn || spec.Timing.FadeInSeconds <= 0f) && NotifyFadeInImmediatelyWhenSkipped)
		{
			SafeInvokeFadeIn(success: true);
		}
	}

	public bool HandoffCovered(BlackMaskSpec spec, BlackMaskHandle oldHandle, BlackMaskHandle newHandle)
	{
		if (!SupportsHandoff || m_Handle != oldHandle)
		{
			return false;
		}
		BlackMaskSpec spec2 = m_Spec;
		AdoptOwner(spec, newHandle);
		bool flag = false;
		try
		{
			flag = OnHandoffCovered(spec, oldHandle, newHandle);
			return flag;
		}
		finally
		{
			if (!flag)
			{
				RestoreOwner(spec2, oldHandle);
			}
		}
	}

	public bool PreemptFromCurrentVisual(BlackMaskSpec spec, BlackMaskHandle oldHandle, BlackMaskHandle newHandle)
	{
		if (!SupportsVisualPreempt || m_Handle != oldHandle)
		{
			return false;
		}
		BlackMaskSpec spec2 = m_Spec;
		AdoptOwner(spec, newHandle);
		bool flag = false;
		try
		{
			flag = OnPreemptFromCurrentVisual(spec, oldHandle, newHandle);
			return flag;
		}
		finally
		{
			if (!flag)
			{
				RestoreOwner(spec2, oldHandle);
			}
		}
	}

	public void Close(BlackMaskTiming timing, string reason = null)
	{
		OnClose(timing, reason);
	}

	public void ForceClose(string reason = "ForceClose")
	{
		SlotPlayToken playToken = CapturePlayToken();
		try
		{
			OnForceClose(reason);
		}
		finally
		{
			NotifyClosed(playToken, success: false, reason);
		}
	}

	public void Suspend(string reason)
	{
		OnSuspend(reason);
	}

	public void Resume()
	{
		OnResume();
	}

	protected abstract void OnPlay(BlackMaskSpec spec, BlackMaskHandle handle);

	protected abstract void OnClose(BlackMaskTiming timing, string reason);

	protected abstract void OnForceClose(string reason);

	protected virtual bool OnHandoffCovered(BlackMaskSpec spec, BlackMaskHandle oldHandle, BlackMaskHandle newHandle)
	{
		return false;
	}

	protected virtual bool OnPreemptFromCurrentVisual(BlackMaskSpec spec, BlackMaskHandle oldHandle, BlackMaskHandle newHandle)
	{
		return false;
	}

	protected virtual void OnSuspend(string reason)
	{
	}

	protected virtual void OnResume()
	{
	}

	protected void SafeInvokeFadeIn(bool success)
	{
		Manager.OnSlotFadeIn(m_Handle, success);
	}

	protected void SafeInvokeLoadComplete(bool success)
	{
		Manager.OnSlotLoadComplete(m_Handle, success);
	}

	protected void NotifyStayComplete(SlotPlayToken playToken)
	{
		if (IsCurrent(playToken))
		{
			Manager.OnSlotStayComplete(playToken.m_Handle);
		}
	}

	protected SlotPlayToken CapturePlayToken()
	{
		return new SlotPlayToken(m_Handle, m_PlayVersion);
	}

	protected bool IsCurrent(SlotPlayToken playToken)
	{
		if (m_Handle == playToken.m_Handle)
		{
			return m_PlayVersion == playToken.m_Version;
		}
		return false;
	}

	protected void NotifyClosed(SlotPlayToken playToken, bool success, string reason = null)
	{
		if (IsCurrent(playToken))
		{
			Manager.OnSlotClosed(playToken.m_Handle, success, reason);
		}
	}

	protected void NotifyTimeout(SlotPlayToken playToken)
	{
		if (IsCurrent(playToken))
		{
			Manager.OnSlotTimeout(playToken.m_Handle);
		}
	}

	private void AdoptOwner(BlackMaskSpec spec, BlackMaskHandle handle)
	{
		m_PlayVersion++;
		m_Spec = spec;
		m_Handle = handle;
	}

	private void RestoreOwner(BlackMaskSpec spec, BlackMaskHandle handle)
	{
		m_PlayVersion++;
		m_Spec = spec;
		m_Handle = handle;
	}
}

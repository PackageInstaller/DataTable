using System;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class VisibleHandler
{
	protected Action<bool> m_VisibleSetter;

	protected bool m_DefaultValue;

	public void Init(Action<bool> visibleSetter, bool _default = true)
	{
		m_VisibleSetter = visibleSetter;
		m_DefaultValue = _default;
	}

	public bool SetVisible(bool visible, VisibleConst.ECustomVisibleReason reason)
	{
		bool flag = IsShow();
		Merge(visible, reason);
		bool flag2 = IsShow();
		if (flag != flag2)
		{
			m_VisibleSetter?.Invoke(flag2);
		}
		return flag2;
	}

	public bool ReleaseOneReason(VisibleConst.ECustomVisibleReason reason)
	{
		bool flag = IsShow();
		InternalRelease(reason);
		bool flag2 = IsShow();
		if (flag != flag2)
		{
			m_VisibleSetter?.Invoke(flag2);
		}
		return flag2;
	}

	public abstract bool IsShow();

	public abstract void Clear();

	protected abstract void Merge(bool visible, VisibleConst.ECustomVisibleReason reason);

	protected abstract void InternalRelease(VisibleConst.ECustomVisibleReason reason);
}

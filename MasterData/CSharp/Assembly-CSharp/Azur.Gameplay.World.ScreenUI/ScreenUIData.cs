using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.ScreenUI;

public class ScreenUIData : IClass
{
	public int entityId;

	public EntityHandle handle;

	public ScreenUIDefine.EScreenUIType type;

	public ScreenUIDefine.EHideType hideType;

	public ScreenUIDefine.ERefreshType refreshType;

	public bool show;

	public int cfgId;

	public float duration;

	public Action<ScreenUIData> OnShowCb;

	public Action<ScreenUIData> OnHideCb;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void RefreshDuration(float newDuration)
	{
		switch (refreshType)
		{
		case ScreenUIDefine.ERefreshType.Add:
			duration += newDuration;
			break;
		case ScreenUIDefine.ERefreshType.Override:
			duration = newDuration;
			break;
		case ScreenUIDefine.ERefreshType.Longer:
			if (newDuration > duration)
			{
				duration = newDuration;
			}
			break;
		case ScreenUIDefine.ERefreshType.Shorter:
			if (newDuration < duration)
			{
				duration = newDuration;
			}
			break;
		}
	}

	public void Show()
	{
		OnShowCb?.Invoke(this);
	}

	public void Hide()
	{
		OnHideCb?.Invoke(this);
	}

	public virtual void OnReset()
	{
		entityId = 0;
		handle = null;
		refreshType = ScreenUIDefine.ERefreshType.Add;
		type = ScreenUIDefine.EScreenUIType.PositionTip;
		hideType = ScreenUIDefine.EHideType.Common;
		show = false;
		cfgId = 0;
		duration = 0f;
	}
}

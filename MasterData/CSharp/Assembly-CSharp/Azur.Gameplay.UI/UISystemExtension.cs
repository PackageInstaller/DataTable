using System;
using Lens.Framework;

namespace Azur.Gameplay.UI;

public static class UISystemExtension
{
	public static bool SystemBev(this IUISystem system, EUIStatus status)
	{
		if (system is IBevSystem bevSystem)
		{
			bevSystem.status = status;
			switch (status)
			{
			case EUIStatus.PreOpen:
				bevSystem.OnPreOpen();
				break;
			case EUIStatus.Opened:
				if (!bevSystem.bOpen)
				{
					bevSystem.OnOpen();
					bevSystem.bOpen = true;
				}
				break;
			case EUIStatus.Showed:
				bevSystem.OnShow();
				bevSystem.bShow = true;
				break;
			case EUIStatus.Hide:
				bevSystem.OnHide();
				bevSystem.bShow = false;
				break;
			case EUIStatus.Closed:
				if (bevSystem.bOpen)
				{
					bevSystem.OnClose();
					bevSystem.bOpen = false;
				}
				break;
			}
		}
		return true;
	}

	public static bool SystemInitialize(this IUISystem system)
	{
		if (system is IInitSystem initSystem)
		{
			initSystem.Initialize();
			return true;
		}
		return false;
	}

	public static bool SystemInitialize<P1>(this IUISystem system, P1 p1)
	{
		if (system is IInitSystem<P1> initSystem)
		{
			initSystem.Initialize(p1);
			return true;
		}
		return false;
	}

	public static bool SystemInitialize<P1, P2>(this IUISystem system, P1 p1, P2 p2)
	{
		if (system is IInitSystem<P1, P2> initSystem)
		{
			initSystem.Initialize(p1, p2);
			return true;
		}
		return false;
	}

	public static bool SystemUpdate(this IUISystem system, float time)
	{
		if (system is IUpdateSystem updateSystem)
		{
			updateSystem.OnUpdate(time);
			return true;
		}
		return false;
	}

	public static bool SystemModuleEvent<T>(this IUISystem system, UIEntity sender, T eve, BaseModuleEventArgs args) where T : Enum
	{
		if (system is IModuleEventSystem<T> moduleEventSystem)
		{
			moduleEventSystem.OnModuleEvent(sender, eve, args);
			ClassManager.Free(args);
			return true;
		}
		ClassManager.Free(args);
		return false;
	}

	public static bool SystemModuleEvent<T, T1>(this IUISystem system, UIEntity sender, T eve, T1 args) where T : Enum where T1 : unmanaged
	{
		if (system is IModuleEventSystem<T, T1> moduleEventSystem)
		{
			moduleEventSystem.OnModuleEvent(sender, eve, args);
			return true;
		}
		return false;
	}

	public static bool SystemEsc(this IUISystem system)
	{
		if (system is IEscSystem escSystem)
		{
			escSystem.OnEsc();
			return true;
		}
		return false;
	}

	public static bool SystemReact(this IUISystem system)
	{
		if (system is IReactSystem reactSystem)
		{
			reactSystem.OnInputReact();
			return true;
		}
		return false;
	}
}

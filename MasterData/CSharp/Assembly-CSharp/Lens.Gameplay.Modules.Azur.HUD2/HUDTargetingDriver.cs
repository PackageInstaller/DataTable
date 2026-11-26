using System;
using System.Collections.Generic;
using Lens.Framework;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public sealed class HUDTargetingDriver : HUDDriver<IHUDTargetingMixin>, IDriverGlobalHook
{
	private RectTransform m_ScreenRect;

	private static readonly ProfilerMarker kDispatcherTickMarker = new ProfilerMarker("IHUDTargetingMixin.OnDispatcherTick");

	private static readonly ProfilerMarker kContainerTickMarker = new ProfilerMarker("IHUDTargetingMixin.Tick");

	public Transform ScreenRoot { get; private set; }

	public override string Badge => "[T]";

	public override string GetBadge(IHUDTargetingMixin _mixin)
	{
		List<HUDTargetingElement> targets = _mixin.m_Targets;
		if (targets == null || targets.Count <= 0)
		{
			return "[T]";
		}
		return $"[T-{_mixin.m_Targets.Count}]";
	}

	public void OnDispatcherCreated(HUDDispatchContext _context)
	{
		GameObject gameObject = new GameObject("Targeting");
		gameObject.transform.SetParent(_context.Root, worldPositionStays: false);
		gameObject.layer = 5;
		gameObject.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(Screen.width, Screen.height);
		ScreenRoot = gameObject.transform;
		m_ScreenRect = component;
	}

	public void OnDispatcherDisposing(HUDDispatchContext _context)
	{
		if (!(ScreenRoot == null))
		{
			UnityEngine.Object.Destroy(ScreenRoot.gameObject);
			ScreenRoot = null;
			m_ScreenRect = null;
		}
	}

	public void OnDispatcherTick(HUDDispatchContext _context)
	{
		using (kDispatcherTickMarker.Auto())
		{
			if (!(m_ScreenRect == null))
			{
				Vector2 sizeDelta = m_ScreenRect.sizeDelta;
				if (!Mathf.Approximately(sizeDelta.x, Screen.width) || !Mathf.Approximately(sizeDelta.y, Screen.height))
				{
					m_ScreenRect.sizeDelta = new Vector2(Screen.width, Screen.height);
				}
			}
		}
	}

	public override void Initialize(HUDDispatchContext _context, IHUDTargetingMixin _mixin)
	{
		if (_mixin.m_Targets == null)
		{
			List<HUDTargetingElement> list = (_mixin.m_Targets = new List<HUDTargetingElement>());
		}
		_mixin.m_TargetRoot = ScreenRoot;
	}

	public override void Tick(HUDDispatchContext _context, IHUDTargetingMixin _mixin, float _deltaTime)
	{
		using (kContainerTickMarker.Auto())
		{
			for (int num = _mixin.m_Targets.Count - 1; num >= 0; num--)
			{
				HUDTargetingElement hUDTargetingElement = _mixin.m_Targets.get_Item(num);
				bool flag = false;
				try
				{
					hUDTargetingElement?.Tick(_mixin, _context.Camera, _deltaTime);
				}
				catch (Exception exception)
				{
					flag = true;
					Debug.LogError(string.Format("[{0}] Target tick failed. Element:{1}", "IHUDTargetingMixin", hUDTargetingElement));
					Debug.LogException(exception);
				}
				if (flag || hUDTargetingElement == null || hUDTargetingElement.IsLoadFailed)
				{
					_mixin.m_Targets.RemoveAt(num);
					if (hUDTargetingElement != null)
					{
						try
						{
							hUDTargetingElement.Recycle();
						}
						finally
						{
							ClassManager.Free(hUDTargetingElement);
						}
					}
				}
			}
		}
	}

	public override void Dispose(HUDDispatchContext _context, IHUDTargetingMixin _mixin)
	{
		_mixin.ClearTargets();
		_mixin.m_TargetRoot = null;
	}
}

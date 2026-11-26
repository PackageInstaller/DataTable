using System.Collections.Generic;
using System.Linq.Extensions;
using Lens.Framework;
using Runtime;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public interface IHUDTargetingMixin : IHUDMixin, IHUDContainer
{
	static readonly string kDefault;

	List<HUDTargetingElement> m_Targets { get; set; }

	Transform m_TargetRoot { get; set; }

	HUDTargetingElement AddTarget(string _path, HUDAnchorInfo _anchorInfo, Damper _damper = default(Damper))
	{
		if (m_Targets == null)
		{
			List<HUDTargetingElement> list = (m_Targets = new List<HUDTargetingElement>());
		}
		HUDDispatchContext hUDContext = m_HUDContext;
		if (hUDContext == null || !hUDContext.Valid)
		{
			Debug.LogError("[IHUDTargetingMixin] AddTarget failed: HUD context not initialized. Path:" + _path);
			return null;
		}
		Transform targetRoot = m_TargetRoot;
		if (targetRoot == null)
		{
			Debug.LogError("[IHUDTargetingMixin] AddTarget failed: HUD screen root not initialized. Path:" + _path);
			return null;
		}
		HUDResourceHandle hUDResourceHandle = hUDContext.Resources.Instantiate(_path, targetRoot);
		if (hUDResourceHandle == null)
		{
			Debug.LogError("[IHUDTargetingMixin] AddTarget instantiate failed. Path:" + _path);
			return null;
		}
		HUDTargetingElement hUDTargetingElement = ClassManager.Get<HUDTargetingElement>();
		hUDTargetingElement.Initialize(hUDResourceHandle, _anchorInfo, _damper);
		m_Targets.Add(hUDTargetingElement);
		return hUDTargetingElement;
	}

	bool RemoveTarget(HUDTargetingElement _targeting)
	{
		if (!m_Targets.TryRemove(_targeting))
		{
			Debug.LogError(string.Format("[{0}] Invalid target {1} on {2}", "IHUDTargetingMixin", _targeting, this));
			return false;
		}
		try
		{
			_targeting.Recycle();
		}
		finally
		{
			ClassManager.Free(_targeting);
		}
		return true;
	}

	[InspectorButton(false, "")]
	HUDTargetingElement AddTarget(string _path, HUDAnchorInfo _anchorInfo, EHUDDamperType _damperType = EHUDDamperType.Instant)
	{
		return AddTarget(_path, _anchorInfo, _damperType.Get());
	}

	[InspectorButton(false, "")]
	void ClearTargets()
	{
		if (m_Targets == null)
		{
			return;
		}
		for (int num = m_Targets.Count - 1; num >= 0; num--)
		{
			HUDTargetingElement hUDTargetingElement = m_Targets.get_Item(num);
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
		m_Targets.Clear();
	}

	static IHUDTargetingMixin()
	{
		kDefault = "Program/HUD2/hud_targeting_default.prefab";
	}
}

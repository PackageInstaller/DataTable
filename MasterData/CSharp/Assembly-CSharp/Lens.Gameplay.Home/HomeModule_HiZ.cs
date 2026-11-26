using System.Collections.Generic;
using Azur.Gameplay.Units;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_HiZ : BaseHomeModule
{
	private struct HomeHiZEntry
	{
		public IHiZVisibility Visibility;

		public bool WasHiZActive;
	}

	private bool m_UpdateHiZVisibility = true;

	private OcclusionCullingManager<int> m_OcclusionManager;

	private readonly Dictionary<int, HomeHiZEntry> m_Targets = new Dictionary<int, HomeHiZEntry>(256);

	private static readonly Dictionary<int, Bounds> s_BoundsHelper = new Dictionary<int, Bounds>(256);

	private static readonly Dictionary<int, bool> s_VisibilityHelper = new Dictionary<int, bool>(256);

	private bool m_HasBrgVisibilityChange;

	protected override string MODULE_NAME => "HiZ";

	public bool IsHiZEnabled => m_UpdateHiZVisibility;

	internal void NotifyBrgVisibilityChanged()
	{
		m_HasBrgVisibilityChange = true;
	}

	public void SetHiZEnabled(bool enabled)
	{
		if (m_UpdateHiZVisibility == enabled)
		{
			return;
		}
		m_UpdateHiZVisibility = enabled;
		if (enabled)
		{
			return;
		}
		foreach (HomeHiZEntry value in m_Targets.Values)
		{
			value.Visibility.UpdateHiZVisibility(_visible: true, _force: true);
		}
	}

	public void Register(int id, IHiZVisibility visibility)
	{
		if (visibility != null && id >= 0)
		{
			m_Targets.set_Item(id, new HomeHiZEntry
			{
				Visibility = visibility
			});
		}
	}

	public void Unregister(int id)
	{
		if (m_Targets.TryGetValue(id, out var value))
		{
			value.Visibility.UpdateHiZVisibility(_visible: true, _force: true);
			m_Targets.Remove(id);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (InHomeScene && m_UpdateHiZVisibility)
		{
			UpdateHiZVisibility();
		}
	}

	protected override void OnExitHomeScene()
	{
		foreach (HomeHiZEntry value in m_Targets.Values)
		{
			value.Visibility.UpdateHiZVisibility(_visible: true, _force: true);
		}
		m_Targets.Clear();
		m_OcclusionManager?.Dispose();
		m_OcclusionManager = null;
	}

	protected override void OnDispose()
	{
		foreach (HomeHiZEntry value in m_Targets.Values)
		{
			value.Visibility.UpdateHiZVisibility(_visible: true, _force: true);
		}
		m_Targets.Clear();
		m_OcclusionManager?.Dispose();
		m_OcclusionManager = null;
	}

	private void UpdateHiZVisibility()
	{
		if (m_OcclusionManager == null)
		{
			m_OcclusionManager = new OcclusionCullingManager<int>();
			m_OcclusionManager.Initialize(256);
		}
		m_HasBrgVisibilityChange = false;
		s_BoundsHelper.Clear();
		s_VisibilityHelper.Clear();
		foreach (KeyValuePair<int, HomeHiZEntry> target in m_Targets)
		{
			int key = target.Key;
			HomeHiZEntry value = target.Value;
			IHiZVisibility visibility = value.Visibility;
			if (!visibility.HiZEnable)
			{
				if (value.WasHiZActive)
				{
					value.WasHiZActive = false;
					visibility.UpdateHiZVisibility(_visible: true);
				}
			}
			else
			{
				value.WasHiZActive = true;
				s_BoundsHelper.Add(key, visibility.GetBoundsWS());
				s_VisibilityHelper.Add(key, value: true);
			}
		}
		if (s_BoundsHelper.Count <= 0)
		{
			return;
		}
		m_OcclusionManager.Update(s_BoundsHelper);
		if (m_OcclusionManager.GetCullResults(out var entityIDs, out var cullResults, out var count))
		{
			for (int i = 0; i < count; i++)
			{
				int key2 = entityIDs.get_Item(i);
				if (s_VisibilityHelper.TryGetValue(key2, out var _))
				{
					s_VisibilityHelper.get_Item(key2) &= cullResults.get_Item(i);
				}
			}
		}
		foreach (KeyValuePair<int, bool> item in s_VisibilityHelper)
		{
			if (m_Targets.TryGetValue(item.Key, out var value3) && value3.Visibility.HiZEnable)
			{
				value3.Visibility.UpdateHiZVisibility(item.Value);
			}
		}
		if (m_HasBrgVisibilityChange)
		{
			AzurWorld.HomeMgr.BRGModule.OnExportBatchVisible();
		}
	}
}

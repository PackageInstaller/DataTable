#define LOG_WARNING
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.Rendering;

namespace CSnap.Client;

[RequireComponent(typeof(SortingGroup))]
public class UIEffectComponent : UIComponentBase
{
	[Serializable]
	public class ParticleSystemInfo
	{
		public ParticleSystem system;

		public int orderOffset;
	}

	[SerializeField]
	public int sortingOrderOffset;

	[SerializeField]
	public bool autoActive;

	[SerializeField]
	private SortingGroup _sortingGroup;

	[SerializeField]
	public List<ParticleSystemInfo> particleSystems = new List<ParticleSystemInfo>();

	public override void OnOpen()
	{
		if (_sortingGroup == null || _window == null)
		{
			Log.Warning($"Exception _sortingGroup or _window is null?  {transform.name}--{_window == null}");
		}
		else
		{
			_sortingGroup.sortingOrder = _window.SortingOrder + sortingOrderOffset;
		}
		if (autoActive)
		{
			gameObject.SetActive(value: true);
		}
	}

	public override void OnClose()
	{
		if (autoActive)
		{
			gameObject.SetActive(value: false);
		}
	}

	public override void Refresh()
	{
		base.Refresh();
		if (_sortingGroup != null)
		{
			if (_window == null)
			{
				_window = transform.GetComponentInParent<IUIScreenController>();
			}
			if (_window != null)
			{
				_sortingGroup.sortingOrder = _window.SortingOrder + sortingOrderOffset;
			}
		}
	}

	private void ResetParent()
	{
		if (_window != null)
		{
			_window.EventOnOpen -= Open;
			_window.EventOnClose -= Close;
			_window.EventDoClose -= DoClose;
			_window = null;
		}
		_window = transform.GetComponentInParent<IUIScreenController>();
		if (_window != null)
		{
			_window.EventOnOpen += Open;
			_window.EventOnClose += Close;
			_window.EventDoClose += DoClose;
		}
	}

	public void Reset()
	{
		ResetParent();
		Init();
	}

	public override void Init()
	{
		if (_window == null)
		{
			return;
		}
		_sortingGroup = GetComponent<SortingGroup>();
		if (_sortingGroup == null)
		{
			return;
		}
		_sortingGroup.sortingLayerName = "UI";
		_sortingGroup.sortingOrder = _window.SortingOrder + sortingOrderOffset;
		foreach (ParticleSystemInfo particleSystem in particleSystems)
		{
			if (particleSystem.system != null)
			{
				Renderer component = particleSystem.system.GetComponent<Renderer>();
				if (component != null)
				{
					component.sortingOrder = _sortingGroup.sortingOrder + particleSystem.orderOffset;
				}
			}
		}
	}

	public bool AddParticleSystem(ParticleSystem system, int orderOffset)
	{
		if (system == null || particleSystems.Exists((ParticleSystemInfo info) => info.system == system))
		{
			return false;
		}
		particleSystems.Add(new ParticleSystemInfo
		{
			system = system,
			orderOffset = orderOffset
		});
		return true;
	}

	public bool RemoveParticleSystem(ParticleSystem system)
	{
		return particleSystems.RemoveAll((ParticleSystemInfo info) => info.system == system) > 0;
	}
}

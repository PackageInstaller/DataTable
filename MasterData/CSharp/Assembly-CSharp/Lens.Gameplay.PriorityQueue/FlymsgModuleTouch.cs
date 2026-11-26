using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.PriorityQueue;

public class FlymsgModuleTouch
{
	public const string TYPE = "touch_flyMsg";

	private const string PATH = "UI/UIEffect/TouchEffect/pre_touchEffect.prefab";

	private Queue<RectTransform> touchQueue;

	private Dictionary<RectTransform, ParticleSystem[]> allParticleSystems;

	private RectTransform effect;

	public RectTransform root;

	private bool _touchEffectEnabled = true;

	public bool touchEffectEnabled
	{
		get
		{
			return _touchEffectEnabled;
		}
		set
		{
			_touchEffectEnabled = value;
			if (root != null)
			{
				root.gameObject.SetActive(value);
			}
			if (!value || allParticleSystems == null)
			{
				return;
			}
			foreach (KeyValuePair<RectTransform, ParticleSystem[]> allParticleSystem in allParticleSystems)
			{
				if (allParticleSystem.Value != null)
				{
					for (int i = 0; i < allParticleSystem.Value.Length; i++)
					{
						allParticleSystem.Value[i].Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
					}
				}
			}
		}
	}

	public FlymsgModuleTouch(RectTransform root)
	{
		this.root = root;
		touchQueue = new Queue<RectTransform>();
		for (int i = 0; i < 3; i++)
		{
			GameObject gameObject = PrefabManager.Instance.Instantiate("UI/UIEffect/TouchEffect/pre_touchEffect.prefab");
			effect = gameObject.GetComponent<RectTransform>();
			effect.Reset(root, isResetScale: true);
			touchQueue.Enqueue(effect);
		}
		ScreenTouch.On_Touch += OnSceenTouch_click;
		ScreenTouch.OnUI_Touch += OnSceenTouch_click;
	}

	public void Destroy()
	{
		ScreenTouch.On_Touch -= OnSceenTouch_click;
		ScreenTouch.OnUI_Touch -= OnSceenTouch_click;
		while (touchQueue.Count > 0)
		{
			Object.Destroy(touchQueue.Dequeue().gameObject);
		}
		touchQueue.Clear();
		if (allParticleSystems != null)
		{
			allParticleSystems.Clear();
		}
	}

	private void OnSceenTouch_click(Gesture gesture)
	{
		if (!_touchEffectEnabled || (AppConfigManager.IsPcPlatformForUI && !CameraManager.showCursor))
		{
			return;
		}
		int count = touchQueue.Count;
		effect = null;
		if (count > 1)
		{
			effect = touchQueue.Dequeue();
		}
		else
		{
			effect = PrefabManager.Instance.Instantiate("UI/UIEffect/TouchEffect/pre_touchEffect.prefab").GetComponent<RectTransform>();
			effect.Reset(root, isResetScale: true);
		}
		if (allParticleSystems == null)
		{
			allParticleSystems = new Dictionary<RectTransform, ParticleSystem[]>();
		}
		if (!allParticleSystems.ContainsKey(effect))
		{
			allParticleSystems.Add(effect, effect.GetComponentsInChildren<ParticleSystem>());
		}
		ParticleSystem[] array = allParticleSystems.get_Item(effect);
		if (array != null)
		{
			for (int i = 0; array.Length > i; i++)
			{
				array[i].Play(withChildren: true);
			}
		}
		touchQueue.Enqueue(effect);
		CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(root, gesture.position.x, gesture.position.y, out var x, out var y);
		effect.SetAnchoredPosition(x, y);
	}
}

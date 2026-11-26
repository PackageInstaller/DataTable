using System;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleChargingSkill101006 : ModuleChargingSkillBase
{
	private const string ROOTAnim = "Root";

	private Animator m_anim;

	private static readonly int HASH_INIT = Animator.StringToHash("Init");

	private static readonly int HASH_SHAKE = Animator.StringToHash("Shake");

	private static readonly int HASH_SHOW = Animator.StringToHash("Show");

	private static readonly int HASH_FILLED = Animator.StringToHash("Filled");

	private static readonly int HASH_PROGRESS = Animator.StringToHash("Progress");

	private const int _heroEntityHandleId = 101006;

	private const int _accElementId = 101006401;

	private const float _fullLayerCount = 20f;

	private const float PROGRESS_TWEEN_DURATION = 0.1f;

	private const float CLOSE_DELAY = 0.2f;

	private Tweener m_progressTween;

	private float m_currentProgress;

	private TimerComponent m_timer;

	private int m_monitorId;

	private int m_entityId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animator>("Root");
	}

	public override void Created()
	{
		if (m_timer == null)
		{
			m_timer = AddComponent<TimerComponent>();
		}
	}

	public override void OnOpen()
	{
		if (SetHero(101006) != null)
		{
			RegisterListener();
			RefreshProgressImmediate();
		}
	}

	public override void OnShow()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
		{
			UnregisterListener();
			_heroEntityHandle = EntityManager.GetHeroByConfigId(101006);
			if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
			{
				return;
			}
			RegisterListener();
		}
		if (m_anim != null && m_anim.isActiveAndEnabled)
		{
			m_anim.SetBool(HASH_SHOW, value: true);
		}
	}

	public override void OnHide()
	{
		if (m_anim != null && m_anim.isActiveAndEnabled)
		{
			m_anim.SetBool(HASH_SHOW, value: false);
		}
	}

	public override void PreClose(Action<bool> callback)
	{
		if (m_anim != null && m_anim.isActiveAndEnabled)
		{
			m_anim.SetBool(HASH_SHOW, value: false);
			m_timer.AddTimerOnce("pre_close_delay", (float _) =>
			{
				callback?.Invoke(obj: true);
			}, 0.2f);
		}
		else
		{
			callback?.Invoke(obj: true);
		}
	}

	public override void OnClose()
	{
		UnregisterListener();
		KillProgressTween();
		m_timer?.ClearTimer();
	}

	public override void RefreshUI(bool changeHero, int newEntityId = 0)
	{
		if (changeHero)
		{
			UnregisterListener();
		}
		base.RefreshUI(changeHero, newEntityId);
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			if (changeHero)
			{
				RegisterListener();
			}
			OnShow();
		}
	}

	protected override void RegisterListener()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			m_entityId = _heroEntityHandle.entity.data.entityId;
			m_monitorId = ElementMonitorManager.RegisterCheck(m_entityId, OnElementCheck, OnElementAdd, OnElementRemove);
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.elementEventHandler.RegisterElementEventHandler(OnElementChange);
		}
	}

	protected override void UnregisterListener()
	{
		if (m_monitorId != 0)
		{
			ElementMonitorManager.UnRegisterCheck(m_entityId, m_monitorId);
		}
		m_monitorId = 0;
		m_entityId = 0;
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.elementEventHandler.UnRegisterElementEventHandle(OnElementChange);
		}
	}

	private void OnElementChange(ElementEventInfo obj)
	{
		if (obj.configId == 101006401)
		{
			ApplyElementState(obj.numberLayers);
		}
	}

	private bool OnElementCheck(ElementSnapshot ele)
	{
		return ele.elementId == 101006401;
	}

	private void OnElementAdd(ElementSnapshot ele)
	{
		if (m_anim != null && m_anim.isActiveAndEnabled)
		{
			m_anim.SetBool(HASH_SHOW, value: true);
		}
		ApplyElementState(ele.layers);
	}

	private void OnElementRemove(ElementSnapshot ele)
	{
		TweenProgressTo(0f);
	}

	private void RefreshProgressImmediate()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
		{
			return;
		}
		BaseElement existElement = _heroEntityHandle.GetEntity<HeroEntity>().data.elementProperty.GetExistElement(101006401);
		if (existElement == null)
		{
			m_currentProgress = 0f;
			SetProgressDirect(0f);
			return;
		}
		bool flag = (float)existElement.numberLayers >= 20f;
		SetProgressDirect(m_currentProgress = (flag ? 1f : Mathf.Clamp01((float)existElement.numberLayers / 20f)));
		if (m_anim != null && m_anim.isActiveAndEnabled)
		{
			m_anim.SetBool(HASH_FILLED, flag);
		}
		SetShowImmediate(show: true);
	}

	private void SetShowImmediate(bool show)
	{
		if (!(m_anim == null) && m_anim.isActiveAndEnabled)
		{
			m_anim.SetBool(HASH_SHOW, show);
			m_anim.SetTrigger(HASH_INIT);
		}
	}

	private void ApplyElementState(float numberLayers)
	{
		bool flag = numberLayers >= 20f;
		float num = (flag ? 1f : Mathf.Clamp01(numberLayers / 20f));
		bool flag2 = num > m_currentProgress;
		if (m_anim != null && m_anim.isActiveAndEnabled)
		{
			m_anim.SetBool(HASH_FILLED, flag);
		}
		TweenProgressTo(num);
		if (flag2 && m_anim != null && m_anim.isActiveAndEnabled)
		{
			m_anim.SetTrigger(HASH_SHAKE);
		}
	}

	private void TweenProgressTo(float target)
	{
		KillProgressTween();
		m_progressTween = DOTween.To(() => m_currentProgress, (float v) =>
		{
			m_currentProgress = v;
			SetProgressDirect(v);
		}, target, 0.1f).SetEase(Ease.Linear).SetUpdate(isIndependentUpdate: true);
	}

	private void SetProgressDirect(float value)
	{
		if (m_anim != null && m_anim.isActiveAndEnabled)
		{
			m_anim.SetFloat(HASH_PROGRESS, value);
		}
	}

	private void KillProgressTween()
	{
		if (m_progressTween != null && m_progressTween.IsActive())
		{
			m_progressTween.Kill();
		}
		m_progressTween = null;
	}
}

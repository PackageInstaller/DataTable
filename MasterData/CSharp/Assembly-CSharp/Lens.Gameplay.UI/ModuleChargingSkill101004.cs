using System;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("ModuleChargingSkill101004")]
public class ModuleChargingSkill101004 : ModuleChargingSkillBase
{
	private const string ANIM = "anim";

	private const string ROOT = "root";

	private Animator m_anim;

	private RectTransform m_root;

	private static readonly int m_out = Animator.StringToHash("Out");

	private static readonly int m_shake = Animator.StringToHash("Shake");

	private static readonly int m_warning = Animator.StringToHash("Warning");

	private static readonly int m_progress = Animator.StringToHash("Progress");

	private static readonly int m_progressSpeed = Animator.StringToHash("ProgressSpeed");

	private const int _heroId = 101004;

	private const int _accElementId = 101004057;

	private int m_savedStateHash0;

	private float m_savedNormalizedTime0;

	private int m_savedStateHash1;

	private float m_savedNormalizedTime1;

	private int m_savedStateHash2;

	private float m_savedNormalizedTime2;

	private bool m_isSaved;

	private float m_startTime;

	private float m_endTime;

	private float _animPlaySpeed = 1f;

	private float _easingVal = 0.2f;

	private TimerComponent m_Timer;

	private int m_monitorId;

	private int m_entityId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animator>("anim");
		m_root = bind.GetComponent<RectTransform>("root");
	}

	public override void OnOpen()
	{
		if (SetHero(101004) != null)
		{
			RegisterListener();
			m_root.gameObject.SetActive(value: false);
		}
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		UnregisterListener();
		ClearAnim();
		m_isSaved = false;
	}

	public override void PreClose(Action<bool> callback)
	{
		callback(obj: true);
	}

	public override void OnShow()
	{
		if (m_isSaved)
		{
			m_anim.Play(m_savedStateHash0, 0, m_savedNormalizedTime0);
			m_anim.Play(m_savedStateHash1, 1, m_savedNormalizedTime1);
			m_anim.Play(m_savedStateHash2, 2, m_savedNormalizedTime2);
			m_isSaved = false;
		}
	}

	public override void OnHide()
	{
		if (m_root.gameObject.activeSelf)
		{
			AnimatorStateInfo currentAnimatorStateInfo = m_anim.GetCurrentAnimatorStateInfo(0);
			m_savedStateHash0 = currentAnimatorStateInfo.fullPathHash;
			m_savedNormalizedTime0 = currentAnimatorStateInfo.normalizedTime;
			AnimatorStateInfo currentAnimatorStateInfo2 = m_anim.GetCurrentAnimatorStateInfo(1);
			m_savedStateHash1 = currentAnimatorStateInfo2.fullPathHash;
			m_savedNormalizedTime1 = currentAnimatorStateInfo2.normalizedTime;
			AnimatorStateInfo currentAnimatorStateInfo3 = m_anim.GetCurrentAnimatorStateInfo(2);
			m_savedStateHash2 = currentAnimatorStateInfo3.fullPathHash;
			m_savedNormalizedTime2 = currentAnimatorStateInfo3.normalizedTime;
			m_isSaved = true;
		}
	}

	protected override void RegisterListener()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			m_entityId = _heroEntityHandle.entity.data.entityId;
			m_monitorId = ElementMonitorManager.RegisterCheck(m_entityId, OnElementCheck, OnElementAdd, OnElementRemove);
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.onDealDamageHandler.Add(OnDealDamage);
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
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.onDealDamageHandler.Remove(OnDealDamage);
		}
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

	private bool OnElementCheck(ElementSnapshot ele)
	{
		return ele.elementId == 101004057;
	}

	private void OnElementAdd(ElementSnapshot ele)
	{
		float num = ele.endTime - ele.startTime;
		_animPlaySpeed = 1f / num;
		m_root.gameObject.SetActive(value: true);
		m_anim.SetFloat(m_progressSpeed, _animPlaySpeed);
		m_anim.SetBool(m_warning, value: false);
		m_anim.Play(m_progress, 2, 0f);
		m_Timer.AddTimerOnce("charge_101004_timer", (float d) =>
		{
			m_anim.SetBool(m_warning, value: true);
		}, num - 5f);
	}

	private void OnElementRemove(ElementSnapshot ele)
	{
		if (m_anim.isActiveAndEnabled)
		{
			m_anim.SetTrigger(m_out);
		}
		m_Timer.ClearTimer();
		m_Timer.AddTimerOnce("charge_101004_timer", (float d) =>
		{
			m_root.gameObject.SetActive(value: false);
		}, 0.7f);
	}

	private void OnDealDamage(EntityHandle attacker, EntityHandle executor)
	{
		if (m_anim.isActiveAndEnabled)
		{
			m_anim.SetTrigger(m_shake);
		}
	}

	private void ClearAnim()
	{
		_animPlaySpeed = 1f;
		if (m_anim.isActiveAndEnabled)
		{
			m_anim.SetFloat(m_progressSpeed, _animPlaySpeed);
		}
		m_Timer.ClearTimer();
	}

	public void OnUpdate(float time)
	{
		HeroEntity heroEntity = _heroEntityHandle?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			Camera mainCamera = CameraManager.mainCamera;
			if ((bool)mainCamera)
			{
				Vector3 vector = mainCamera.WorldToViewportPoint(heroEntity.characterMovement.collider.bounds.center);
				vector.z = 0f;
				vector.x = Mathf.Clamp(vector.x, 0.2f, 0.8f);
				vector.y = Mathf.Clamp(vector.y, 0.2f, 0.8f);
				Vector3 anchoredPosition3D = m_root.anchoredPosition3D;
				anchoredPosition3D.x = Mathf.Lerp(anchoredPosition3D.x, (vector.x - 0.5f) * 1500f, _easingVal);
				anchoredPosition3D.y = Mathf.Lerp(anchoredPosition3D.y, (vector.y - 0.5f) * 844f, _easingVal);
				m_root.anchoredPosition3D = anchoredPosition3D;
			}
		}
	}
}

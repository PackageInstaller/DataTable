using System;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("ModuleChargingSkill108002")]
public class ModuleChargingSkill108002 : ModuleChargingSkillBase
{
	private static readonly int m_finish = Animator.StringToHash("Finish");

	private static readonly int m_break = Animator.StringToHash("Break");

	private const string ANIM = "anim";

	private const string ROOT = "root";

	private Animator m_anim;

	private RectTransform m_root;

	private const string ANIM_IN = "In";

	private const string ANIM_LOOP = "Loop";

	private const int m_heroId = 108002;

	private int m_skillId;

	private int m_maxChargingCount;

	private float m_lastFillAmount;

	private TimerComponent m_Timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animator>("anim");
		m_root = bind.GetComponent<RectTransform>("root");
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
		m_anim.updateMode = AnimatorUpdateMode.AnimatePhysics;
	}

	public override void OnOpen()
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = SetHero(108002);
		if (heroData != null)
		{
			InitConfig(heroData);
			RegisterListener();
		}
	}

	public override void OnClose()
	{
		UnregisterListener();
		m_anim.speed = 1f;
		m_Timer.ClearTimer();
	}

	public override void OnShow()
	{
		m_root.gameObject.SetActive(value: false);
	}

	public override void PreClose(Action<bool> callback)
	{
		callback(obj: true);
	}

	private void InitConfig(Lens.Gameplay.Modules.BigWorld.HeroData data)
	{
		m_maxChargingCount = data.heroConfig.uiChargingParam;
	}

	protected override void RegisterListener()
	{
		ExternalManager.AddEvent(EExternalEventType.UIChargingSkill, OnRefreshUIChargingSkill);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
	}

	protected override void UnregisterListener()
	{
		ExternalManager.RemoveEvent(EExternalEventType.UIChargingSkill, OnRefreshUIChargingSkill);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
	}

	private void OnRefreshUIChargingSkill(BaseEventArgs args)
	{
		if (!(args is UIChargingSkillEventArgs e) || args.entityType != EEntityType.Hero || e.configId != 108002 || e.entityId != _entityId)
		{
			return;
		}
		m_skillId = e.skillId;
		if (e.status != EChargingSkillStatus.Update)
		{
			if (e.status == EChargingSkillStatus.Stop)
			{
				ResetChargingFill();
			}
			else if (e.status == EChargingSkillStatus.End && e.curIndex >= e.count)
			{
				ResetChargingFill(full: true);
			}
			return;
		}
		if (!m_root.gameObject.activeSelf)
		{
			m_root.gameObject.SetActive(value: true);
			StartLoop();
		}
		float num = 0f;
		for (int i = 1; i <= m_maxChargingCount; i++)
		{
			num += ((i < e.curIndex) ? 1f : ((i == e.curIndex) ? e.chargeProcess : 0f));
		}
		m_anim.speed = 1f;
		m_anim.Update(num - m_lastFillAmount);
		m_anim.speed = 0f;
		m_lastFillAmount = num;
	}

	private void OnSetMainControl(EPlayerEvent _event, VarList _arg)
	{
	}

	private void ResetChargingFill(bool full = false)
	{
		m_Timer.ClearTimer();
		m_anim.speed = 1f;
		if (full)
		{
			m_anim.SetTrigger(m_finish);
			m_Timer.AddTimerOnce("charge_108002_timer", (float d) =>
			{
				m_root.gameObject.SetActive(value: false);
			}, 1.15f);
		}
		else
		{
			m_anim.SetTrigger(m_break);
			m_Timer.AddTimerOnce("charge_108002_timer", (float d) =>
			{
				m_root.gameObject.SetActive(value: false);
			}, 0.167f);
		}
	}

	private void StartLoop()
	{
		if (m_anim.isActiveAndEnabled)
		{
			m_anim.Play("In", 0, 0f);
			m_anim.Play("Loop", 1, 0f);
		}
		m_lastFillAmount = 0f;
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
				vector.x = Mathf.Clamp(vector.x, 0.4f, 0.6f);
				vector.y = Mathf.Clamp(vector.y, 0.4f, 0.6f);
				Vector3 anchoredPosition3D = m_root.anchoredPosition3D;
				anchoredPosition3D.x = Mathf.Lerp(anchoredPosition3D.x, (vector.x - 0.5f) * (float)Screen.width, 0.3f);
				anchoredPosition3D.y = Mathf.Lerp(anchoredPosition3D.y, (vector.y - 0.5f) * (float)Screen.height, 0.3f);
				m_root.anchoredPosition3D = anchoredPosition3D;
			}
		}
	}
}

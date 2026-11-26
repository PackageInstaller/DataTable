using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleChargingSkill104001 : ModuleChargingSkillBase, IUpdateSystem
{
	private const string ANIM = "anim";

	private const string CELL1 = "cell1";

	private const string CELL2 = "cell2";

	private const string CELL3 = "cell3";

	private const string CELL4 = "cell4";

	private const string CELL5 = "cell5";

	private const string CELL6 = "cell6";

	private const string ROOT = "root";

	private string[] CELLS = new string[6] { "cell1", "cell2", "cell3", "cell4", "cell5", "cell6" };

	private Animator m_anim;

	private List<Animator> m_cellAim = new List<Animator>();

	private RectTransform m_root;

	private static readonly int HASH_HIDE = Animator.StringToHash("Hide");

	private const int _heroEntityHandleId = 104001;

	private const int _accElementId = 104001132;

	private TimerComponent _timer;

	private BaseElement m_burstElement;

	private bool m_isPlayIn;

	private bool m_notInBattle = true;

	private bool m_isShown;

	private bool m_isBurst;

	private int m_lastLayerNum;

	private int m_elementMonitorId = -1;

	private float _easingVal = 0.2f;

	private const float HideDelay = 3f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animator>("anim");
		m_root = bind.GetComponent<RectTransform>("root");
		m_cellAim.Clear();
		for (int i = 0; i < CELLS.Length; i++)
		{
			m_cellAim.Add(bind.GetComponent<Animator>(CELLS[i]));
		}
	}

	public override void OnOpen()
	{
		if (SetHero(104001) != null)
		{
			RegisterListener();
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
			if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
			{
				m_notInBattle = !BattleManager.IsInBattle(_heroEntityHandle);
				m_anim?.SetBool(HASH_HIDE, m_notInBattle);
				ResetAnim();
			}
		}
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		UnregisterListener();
		ClearAnim();
		m_burstElement = null;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args = null)
	{
		int num = args.GetInt(0);
		OnRemoveExitFightTimer();
		if (num == 2)
		{
			m_notInBattle = false;
			ResetAnim();
			ShowUI();
		}
		else
		{
			m_notInBattle = true;
			OnExitFightTime();
		}
	}

	private void OnExitFightTime()
	{
		m_notInBattle = !BattleManager.IsInBattle(_heroEntityHandle);
		if (m_notInBattle)
		{
			_timer?.AddTimerOnce("ExitFight", OnHideTimer, 3f);
		}
	}

	private void CancelHideTimer()
	{
		if (_timer != null && _timer.FindTimer("ExitFight"))
		{
			_timer.RemoveTimer("ExitFight");
		}
	}

	private void OnRemoveExitFightTimer()
	{
		if (_timer.FindTimer("ExitFight"))
		{
			_timer.RemoveTimer("ExitFight");
		}
	}

	private void ShowUI()
	{
		if (!(m_anim == null))
		{
			m_anim.SetBool(HASH_HIDE, value: false);
			if (!m_isShown && m_anim.isActiveAndEnabled)
			{
				m_anim.Play("Show");
				m_isShown = true;
				RefreshAccElement();
			}
		}
	}

	public override void PreClose(Action<bool> callback)
	{
		callback(obj: true);
	}

	public override void OnShow()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
		{
			UnregisterListener();
			_heroEntityHandle = EntityManager.GetHeroByConfigId(104001);
			if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
			{
				return;
			}
			RegisterListener();
		}
		m_notInBattle = !BattleManager.IsInBattle(_heroEntityHandle);
		ResetAnim();
		if (m_notInBattle)
		{
			ScheduleHide();
		}
		else
		{
			CancelHideTimer();
		}
	}

	private void ScheduleHide()
	{
		CancelHideTimer();
		_timer?.AddTimerOnce("ExitFight", OnHideTimer, 3f);
	}

	public override void OnHide()
	{
		ClearAnim();
	}

	protected override void RegisterListener()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			int num = _heroEntityHandle.GetEntity<HeroEntity>().data.entityId;
			m_elementMonitorId = ElementMonitorManager.RegisterCheck(num, (ElementSnapshot snap) => snap.elementId == 104001132, (ElementSnapshot snap) =>
			{
				RefreshAccElement();
			}, (ElementSnapshot snap) =>
			{
				RefreshAccElement();
			});
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.elementEventHandler.RegisterElementEventHandler(OnElementChange);
		}
	}

	protected override void UnregisterListener()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			int num = _heroEntityHandle.GetEntity<HeroEntity>().data.entityId;
			if (m_elementMonitorId >= 0)
			{
				ElementMonitorManager.UnRegisterCheck(num, m_elementMonitorId);
				m_elementMonitorId = -1;
			}
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.elementEventHandler.UnRegisterElementEventHandle(OnElementChange);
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

	private void OnElementChange(ElementEventInfo ele)
	{
		if (ele.configId == 104001132)
		{
			RefreshAccElement();
		}
	}

	private void RefreshAccElement()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			RefreshLayerNumber((_heroEntityHandle?.GetEntity<HeroEntity>().data.elementProperty.GetExistElement(104001132))?.numberLayers ?? 0);
		}
	}

	private void OnHideTimer(float time = 0f)
	{
		m_notInBattle = !BattleManager.IsInBattle(_heroEntityHandle);
		if (m_notInBattle)
		{
			HideUI();
		}
	}

	private void HideUI()
	{
		if (!(m_anim == null))
		{
			m_anim.SetBool(HASH_HIDE, value: true);
			m_isShown = false;
		}
	}

	private void RefreshLayerNumber(int layerNum)
	{
		if (m_burstElement != null)
		{
			return;
		}
		_ = (float)layerNum / 100f;
		for (int i = 0; i < m_cellAim.Count; i++)
		{
			m_cellAim.get_Item(i).SetBool("Off", layerNum <= i);
		}
		if (m_lastLayerNum != layerNum)
		{
			OnRemoveExitFightTimer();
			ShowUI();
			if (m_notInBattle)
			{
				OnExitFightTime();
			}
		}
	}

	private void ResetAnim()
	{
		if (m_isBurst)
		{
			m_isBurst = false;
			m_anim.speed = 1f;
			return;
		}
		m_isPlayIn = false;
		m_burstElement = null;
		if (!m_notInBattle)
		{
			PlayAnim_In((float t) =>
			{
				RefreshAccElement();
			});
		}
		else if (m_anim.isActiveAndEnabled)
		{
			m_anim.SetBool(HASH_HIDE, value: true);
			m_anim.Play("anim_101004_hide", 0, 1f);
			m_anim.speed = 1f;
		}
	}

	private void ClearAnim()
	{
		m_isPlayIn = false;
	}

	private void PlayAnim_In(OnTimer callback)
	{
		if (!m_isPlayIn)
		{
			if (m_anim.isActiveAndEnabled)
			{
				m_anim.Play("anim_101004_hide", 0, 1f);
				m_anim.speed = 1f;
			}
			m_isPlayIn = true;
			if (callback != null)
			{
				m_isPlayIn = false;
				_timer.AddTimerOnce("PlayAnim_In", callback, 0.667f);
			}
		}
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

using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("ModuleChargingSkill103002")]
public class ModuleChargingSkill103002 : ModuleChargingSkillBase, IUpdateSystem
{
	private const string TXT_LAYER_NUMBER = "txt_layerNumber";

	private const string ROOT = "root";

	private const string ANIM = "anim";

	private Animator m_anim;

	private LTextMeshProUGUIBinderWrap<string> m_txtLyaerNumber;

	private RectTransform m_root;

	private const string ANIM_RESET = "anim_ruby_reset";

	private const string ANIM_UP1 = "anim_ruby_levelup_1";

	private const string ANIM_UP2 = "anim_ruby_levelup_2";

	private const string ANIM_UP3 = "anim_ruby_levelup_3";

	private const string ANIM_DOWN = "anim_ruby_leveldown";

	private const string ANIM_IN = "anim_ruby_in";

	private const string ANIM_OUT = "anim_ruby_out";

	private const int _heroEntityHandleId = 103002;

	private const int _burstElementId = 103002047;

	private int lastLayerNumber;

	private TimerComponent m_Timer;

	private bool m_inShow = true;

	private float _easingVal = 0.2f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animator>("anim");
		m_txtLyaerNumber = new LTextMeshProUGUIBinderWrap<string>("txt_layerNumber", bind);
		m_root = bind.GetComponent<RectTransform>("root");
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
		m_txtLyaerNumber.Value = "0";
		lastLayerNumber = 0;
	}

	public override void OnOpen()
	{
		if (SetHero(103002) != null)
		{
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
			InitUI();
			RegisterListener();
			if (m_inShow && _heroEntityHandle?.GetEntity<HeroEntity>() != null)
			{
				bool flag = BattleManager.IsInBattle(_heroEntityHandle);
				m_inShow = !flag;
			}
		}
	}

	public override void OnClose()
	{
		MJLog.LogImportant("[UI][ChargingSkill103002] OnClose开始 timerNull:{0} rootNull:{1} rootManagedNull:{2} heroHandleNull:{3}", m_Timer == null, m_root == null, (object)m_root == null, _heroEntityHandle == null, ELogModule.UIMgr);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		MJLog.LogImportant("[UI][ChargingSkill103002] OnClose已注销玩家事件", ELogModule.UIMgr);
		UnregisterListener();
		MJLog.LogImportant("[UI][ChargingSkill103002] OnClose已注销角色事件 timerNull:{0}", m_Timer == null, ELogModule.UIMgr);
		m_Timer.ClearTimer();
	}

	public override void PreClose(Action<bool> callback)
	{
		if (m_anim.isActiveAndEnabled)
		{
			m_anim.Play("anim_ruby_out");
		}
		m_Timer.AddTimerOnce("Close", (float d) =>
		{
			callback(obj: true);
			if (m_anim.isActiveAndEnabled)
			{
				m_anim.Play("anim_ruby_reset");
			}
		}, 0.4f);
	}

	public override void OnShow()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
		{
			UnregisterListener();
			_heroEntityHandle = EntityManager.GetHeroByConfigId(103002);
			if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
			{
				return;
			}
			RegisterListener();
		}
		lastLayerNumber = GetElementLayer(103002047);
		RefreshTxtLayerNumber();
		base.OnShow();
		if (!m_inShow)
		{
			m_root.localScale = Vector3.one;
		}
		if (m_anim.isActiveAndEnabled)
		{
			m_anim.Play("anim_ruby_in");
		}
	}

	private int GetElementLayer(int elementId)
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
		{
			return 0;
		}
		List<BaseElement> existElements = _heroEntityHandle.GetEntity<HeroEntity>().data.elementProperty.existElements;
		for (int i = 0; i < existElements.Count; i++)
		{
			if (existElements.get_Item(i).elementId == elementId)
			{
				return existElements.get_Item(i).numberLayers;
			}
		}
		return 0;
	}

	public override void OnHide()
	{
		base.OnHide();
		m_root.localScale = Vector3.zero;
	}

	public void InitUI()
	{
		m_Timer.ClearTimer();
		m_root.localScale = Vector3.zero;
	}

	protected override void RegisterListener()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.elementEventHandler.RegisterElementEventHandler(OnElementChange);
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.AddOnHeroGradeHandler(OnHeroGradeChangeHandler);
		}
	}

	protected override void UnregisterListener()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.elementEventHandler.UnRegisterElementEventHandle(OnElementChange);
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.RemoveOnHeroGradeHandler(OnHeroGradeChangeHandler);
		}
	}

	private void OnElementChange(ElementEventInfo obj)
	{
		if (obj.configId == 103002047)
		{
			PlayElementChangeAnim(obj.numberLayers);
		}
	}

	private void OnHeroGradeChangeHandler(EntityHandle handle)
	{
		PlayElementChangeAnim(0);
	}

	private void PlayElementChangeAnim(int curLayerNumber)
	{
		if (m_inShow && curLayerNumber != lastLayerNumber)
		{
			OnRemoveExitFightTimer();
			OnExitFightTime();
		}
		int num = curLayerNumber - lastLayerNumber;
		if (num != 0)
		{
			string text = "anim_ruby_reset";
			if (num > 5)
			{
				text = "anim_ruby_levelup_3";
			}
			else if (num > 1)
			{
				text = "anim_ruby_levelup_2";
			}
			else
			{
				text = ((num <= 0) ? "anim_ruby_leveldown" : "anim_ruby_levelup_1");
			}
			if (m_anim.isActiveAndEnabled)
			{
				m_anim.Play(text, -1, 0f);
			}
			m_Timer.AddTimerOnce("PlayElementChangeAnim", (float d) =>
			{
				RefreshTxtLayerNumber();
			}, 0.1f);
			lastLayerNumber = curLayerNumber;
		}
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args = null)
	{
		int num = args.GetInt(0);
		OnRemoveExitFightTimer();
		if (num == 2)
		{
			m_inShow = false;
			return;
		}
		m_inShow = true;
		OnExitFightTime();
	}

	private void OnExitFightTime()
	{
		m_Timer.AddTimerOnce("ExitFight", (float _) =>
		{
			m_root.localScale = Vector3.zero;
		}, 3f);
	}

	private void OnRemoveExitFightTimer()
	{
		m_root.localScale = Vector3.one;
		if (m_Timer.FindTimer("ExitFight"))
		{
			m_Timer.RemoveTimer("ExitFight");
		}
	}

	private void RefreshTxtLayerNumber()
	{
		m_txtLyaerNumber.Value = lastLayerNumber.ToString();
	}

	public override void RefreshUI(bool changeHero, int newEntityId = 0)
	{
		if (changeHero)
		{
			UnregisterListener();
			lastLayerNumber = 0;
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

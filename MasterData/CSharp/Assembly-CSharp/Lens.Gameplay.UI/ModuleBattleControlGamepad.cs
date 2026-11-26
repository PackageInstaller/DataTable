using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

public class ModuleBattleControlGamepad : ModuleBattleControlPC
{
	private int m_BoundHeroEntityId = -1;

	private int m_BoundPetEntityId = -1;

	private AliveHandler m_HeroSkillHandler;

	private AliveHandler m_PetSkillHandler;

	private Dictionary<EInputKeyType, MonoBehaviourLifecycleWatcher> m_LifeWatcher = new Dictionary<EInputKeyType, MonoBehaviourLifecycleWatcher>();

	private Dictionary<EInputKeyType, Transform> m_SkillRootMap = new Dictionary<EInputKeyType, Transform>();

	private Dictionary<EInputKeyType, ParticleSystem> m_ParticleMap = new Dictionary<EInputKeyType, ParticleSystem>();

	private Dictionary<string, Transform> m_SlotMap = new Dictionary<string, Transform>();

	private Dictionary<string, Transform> m_SlotShortKeyMap = new Dictionary<string, Transform>();

	private const string WEST_KEY = "<gamepad>/buttonwest";

	private const string SOUTH_KEY = "<gamepad>/buttonsouth";

	private const string NORTH_KEY = "<gamepad>/buttonnorth";

	private const string EAST_KEY = "<gamepad>/buttoneast";

	private const string LEFT_KEY = "<gamepad>/dpad/left";

	private const string L1_KEY = "<gamepad>/leftshoulder";

	private const string R2_KEY = "<gamepad>/righttrigger";

	private const string BTN_JUMP = "btnJump";

	private LButton m_btnJump;

	public override void Created()
	{
		RectTransform component = bind.GetComponent<RectTransform>("left_slot");
		RectTransform component2 = bind.GetComponent<RectTransform>("l1_slot");
		RectTransform component3 = bind.GetComponent<RectTransform>("r2_slot");
		RectTransform component4 = bind.GetComponent<RectTransform>("west_slot");
		RectTransform component5 = bind.GetComponent<RectTransform>("north_slot");
		RectTransform component6 = bind.GetComponent<RectTransform>("east_slot");
		RectTransform component7 = bind.GetComponent<RectTransform>("south_slot");
		m_SlotMap.Clear();
		m_SlotMap.Add("<gamepad>/dpad/left", component);
		m_SlotMap.Add("<gamepad>/leftshoulder", component2);
		m_SlotMap.Add("<gamepad>/righttrigger", component3);
		m_SlotMap.Add("<gamepad>/buttonwest", component4);
		m_SlotMap.Add("<gamepad>/buttonnorth", component5);
		m_SlotMap.Add("<gamepad>/buttoneast", component6);
		m_SlotMap.Add("<gamepad>/buttonsouth", component7);
		m_SlotShortKeyMap.Clear();
		m_SlotShortKeyMap.Add("<gamepad>/dpad/left", component.Find("shortKey"));
		m_SlotShortKeyMap.Add("<gamepad>/leftshoulder", component2.Find("shortKey"));
		m_SlotShortKeyMap.Add("<gamepad>/righttrigger", component3.Find("shortKey"));
		m_SlotShortKeyMap.Add("<gamepad>/buttonwest", component4.Find("shortKey"));
		m_SlotShortKeyMap.Add("<gamepad>/buttonnorth", component5.Find("shortKey"));
		m_SlotShortKeyMap.Add("<gamepad>/buttoneast", component6.Find("shortKey"));
		m_SlotShortKeyMap.Add("<gamepad>/buttonsouth", component7.Find("shortKey"));
		m_SkillRootMap.Clear();
		m_SkillRootMap.Add(EInputKeyType.EMainAttack, component4.Find("skillRoot"));
		m_SkillRootMap.Add(EInputKeyType.EMainJump, component7.Find("skillRoot"));
		m_SkillRootMap.Add(EInputKeyType.EMainSkill, component5.Find("skillRoot"));
		m_SkillRootMap.Add(EInputKeyType.EMainEvade, component6.Find("skillRoot"));
		m_SkillRootMap.Add(EInputKeyType.EMainPetSkill, component.Find("skillRoot"));
		m_SkillRootMap.Add(EInputKeyType.EMainCountermeasures, component2.Find("skillRoot"));
		m_SkillRootMap.Add(EInputKeyType.EMainUltimateSkill, component3.Find("skillRoot"));
		m_btnJump = bind.GetComponent<LButton>("btnJump");
		m_ParticleMap.Clear();
		m_ParticleMap.Add(EInputKeyType.EMainAttack, m_SkillRootMap.get_Item(EInputKeyType.EMainAttack).Find("clickVX/pre_gamepad_btn_fx").GetComponent<ParticleSystem>());
		m_ParticleMap.Add(EInputKeyType.EMainJump, m_SkillRootMap.get_Item(EInputKeyType.EMainJump).Find("clickVX/pre_gamepad_btn_fx").GetComponent<ParticleSystem>());
		m_ParticleMap.Add(EInputKeyType.EMainSkill, m_SkillRootMap.get_Item(EInputKeyType.EMainSkill).Find("clickVX/pre_gamepad_btn_fx").GetComponent<ParticleSystem>());
		m_ParticleMap.Add(EInputKeyType.EMainPetSkill, m_SkillRootMap.get_Item(EInputKeyType.EMainPetSkill).Find("clickVX/pre_gamepad_btn_fx").GetComponent<ParticleSystem>());
		m_ParticleMap.Add(EInputKeyType.EMainCountermeasures, m_SkillRootMap.get_Item(EInputKeyType.EMainCountermeasures).Find("clickVX/pre_gamepad_btn_fx").GetComponent<ParticleSystem>());
		m_ParticleMap.Add(EInputKeyType.EMainUltimateSkill, m_SkillRootMap.get_Item(EInputKeyType.EMainUltimateSkill).Find("clickVX/pre_gamepad_btn_fx").GetComponent<ParticleSystem>());
		GameObject p = bind.GetComponent<RectTransform>("transAttackSkill").gameObject;
		GameObject p2 = bind.GetComponent<RectTransform>("transHeroUltimateSkill").gameObject;
		GameObject p3 = bind.GetComponent<RectTransform>("transHeroESkill").gameObject;
		GameObject p4 = bind.GetComponent<RectTransform>("transPetSkill").gameObject;
		GameObject gameObject = bind.GetComponent<RectTransform>("transDodge").gameObject;
		GameObject gameObject2 = bind.GetComponent<RectTransform>("transCounter").gameObject;
		AddModule<ModuleBattleAttackBtn, GameObject>(this, p).EnableShortcutHint = false;
		AddModule<ModuleBattleHeroUltimateSkillBtn, GameObject>(this, p2);
		AddModule<ModuleBattleHeroSkillBtn, GameObject>(this, p3);
		AddModule<ModuleBattlePetSkill, GameObject>(this, p4);
		m_LifeWatcher.Clear();
		m_LifeWatcher.Add(EInputKeyType.EMainAttack, p2.GetOrAddComponent<MonoBehaviourLifecycleWatcher>());
		m_LifeWatcher.Add(EInputKeyType.EMainUltimateSkill, p2.GetOrAddComponent<MonoBehaviourLifecycleWatcher>());
		m_LifeWatcher.Add(EInputKeyType.EMainSkill, p2.GetOrAddComponent<MonoBehaviourLifecycleWatcher>());
		m_LifeWatcher.Add(EInputKeyType.EMainPetSkill, p4.GetOrAddComponent<MonoBehaviourLifecycleWatcher>());
		m_LifeWatcher.Add(EInputKeyType.EMainJump, m_btnJump.transform.GetOrAddComponent<MonoBehaviourLifecycleWatcher>());
		m_LifeWatcher.Add(EInputKeyType.EMainEvade, gameObject.GetOrAddComponent<MonoBehaviourLifecycleWatcher>());
		m_LifeWatcher.Add(EInputKeyType.EMainCountermeasures, gameObject2.GetOrAddComponent<MonoBehaviourLifecycleWatcher>());
		ProcessLifeWatcher(flag: true);
		base.Created();
	}

	public override void Destroy()
	{
		ProcessLifeWatcher(flag: false);
		base.Destroy();
	}

	private void ProcessLifeWatcher(bool flag)
	{
		if (flag)
		{
			m_LifeWatcher.get_Item(EInputKeyType.EMainAttack).LifecycleChanged += OnAttackSkillLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainUltimateSkill).LifecycleChanged += OnUltimateSkillLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainSkill).LifecycleChanged += OnHeroSkillLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainPetSkill).LifecycleChanged += OnPetSkillLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainJump).LifecycleChanged += OnJumpLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainEvade).LifecycleChanged += OnEvadeSkillLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainCountermeasures).LifecycleChanged += OnCounterSkillLifeChanged;
		}
		else
		{
			m_LifeWatcher.get_Item(EInputKeyType.EMainAttack).LifecycleChanged -= OnAttackSkillLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainUltimateSkill).LifecycleChanged -= OnUltimateSkillLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainSkill).LifecycleChanged -= OnHeroSkillLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainPetSkill).LifecycleChanged -= OnPetSkillLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainJump).LifecycleChanged -= OnJumpLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainEvade).LifecycleChanged -= OnEvadeSkillLifeChanged;
			m_LifeWatcher.get_Item(EInputKeyType.EMainCountermeasures).LifecycleChanged -= OnCounterSkillLifeChanged;
		}
	}

	private void OnEventShortKeyChanged(MonoBehaviourLifecycleEventArgs args, EInputKeyType keyType)
	{
		if (TryGetGamepadPath(keyType, out var gamepadPath))
		{
			switch (args.eventType)
			{
			case EMonoBehaviourLifecycleEvent.OnEnable:
				m_SlotShortKeyMap.get_Item(gamepadPath).gameObject.SetActive(value: true);
				break;
			case EMonoBehaviourLifecycleEvent.OnDisable:
				m_SlotShortKeyMap.get_Item(gamepadPath).gameObject.SetActive(value: false);
				break;
			}
		}
	}

	private void OnCounterSkillLifeChanged(MonoBehaviourLifecycleEventArgs args)
	{
		OnEventShortKeyChanged(args, EInputKeyType.EMainCountermeasures);
	}

	private void OnEvadeSkillLifeChanged(MonoBehaviourLifecycleEventArgs args)
	{
		OnEventShortKeyChanged(args, EInputKeyType.EMainEvade);
	}

	private void OnPetSkillLifeChanged(MonoBehaviourLifecycleEventArgs args)
	{
		OnEventShortKeyChanged(args, EInputKeyType.EMainPetSkill);
	}

	private void OnJumpLifeChanged(MonoBehaviourLifecycleEventArgs args)
	{
		OnEventShortKeyChanged(args, EInputKeyType.EMainJump);
	}

	private void OnHeroSkillLifeChanged(MonoBehaviourLifecycleEventArgs args)
	{
		OnEventShortKeyChanged(args, EInputKeyType.EMainSkill);
	}

	private void OnUltimateSkillLifeChanged(MonoBehaviourLifecycleEventArgs args)
	{
		OnEventShortKeyChanged(args, EInputKeyType.EMainUltimateSkill);
	}

	private void OnAttackSkillLifeChanged(MonoBehaviourLifecycleEventArgs args)
	{
		OnEventShortKeyChanged(args, EInputKeyType.EMainAttack);
	}

	public override void OnShow()
	{
		base.OnShow();
		ProcessKey();
	}

	protected override void RefreshSystem()
	{
		base.RefreshSystem();
		ProcessKey();
	}

	protected override void RefreshSystem(int systemId, bool isUnlock)
	{
		base.RefreshSystem(systemId, isUnlock);
		ProcessKey();
	}

	public override void RegisterListeners()
	{
		base.RegisterListeners();
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.PetEntityChange, OnCurrentPetEntityChange);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		m_btnJump?.BindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		InputManager.AddKeyListener(EInputKeyType.EMainJump, OnEMainJump);
		InputManager.AddKeyListener(EInputKeyType.EMainAttack, OnEMainAttack);
		InputManager.AddKeyListener(EInputKeyType.EMainCountermeasures, OnEMainCountermeasures);
		BindSkillStartHandlers();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnGamepadMainControlSet);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("petEntityLoadFinish", OnPetEntityLoadFinish);
	}

	public override void RemoveListeners()
	{
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.PetEntityChange, OnCurrentPetEntityChange);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		m_btnJump?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		InputManager.RemoveKeyListener(EInputKeyType.EMainJump, OnEMainJump);
		InputManager.RemoveKeyListener(EInputKeyType.EMainAttack, OnEMainAttack);
		InputManager.RemoveKeyListener(EInputKeyType.EMainCountermeasures, OnEMainCountermeasures);
		UnbindSkillStartHandlers();
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("petEntityLoadFinish", OnPetEntityLoadFinish);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnGamepadMainControlSet);
		base.RemoveListeners();
	}

	protected override void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		base.OnControllingEntitySwitch(lastHandle, nextHandle);
		BindSkillStartHandlers();
	}

	protected override void OnMainControlSnapshot(EModuleBattleEvents id, VarList args)
	{
		base.OnMainControlSnapshot(id, args);
		BindSkillStartHandlers();
	}

	private void OnGamepadMainControlSet(EPlayerEvent id, VarList args)
	{
		BindSkillStartHandlers();
	}

	private void OnPetEntityLoadFinish()
	{
		BindSkillStartHandlers();
	}

	private void OnCurrentPetEntityChange(EModuleBattleEvents id, VarList args)
	{
		BindSkillStartHandlers();
	}

	private void BindSkillStartHandlers()
	{
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		PetEntity petEntity = EntityManager.ControllingPetEntity?.GetEntity<PetEntity>();
		HeroHandler heroSkillHandler = heroEntity?.handler;
		PetHandler petSkillHandler = petEntity?.handler;
		int num = heroEntity?.data?.entityId ?? (-1);
		int num2 = petEntity?.data?.entityId ?? (-1);
		if (m_BoundHeroEntityId != num || m_BoundPetEntityId != num2)
		{
			UnbindSkillStartHandlers();
			m_HeroSkillHandler = heroSkillHandler;
			m_PetSkillHandler = petSkillHandler;
			m_BoundHeroEntityId = num;
			m_BoundPetEntityId = num2;
			m_HeroSkillHandler?.skillEventHandler.RegisterSkillStartHandler(OnHeroSkillStart);
			m_PetSkillHandler?.skillEventHandler.RegisterSkillStartHandler(OnPetSkillStart);
		}
	}

	private void UnbindSkillStartHandlers()
	{
		m_BoundHeroEntityId = -1;
		m_BoundPetEntityId = -1;
		if (m_HeroSkillHandler != null)
		{
			m_HeroSkillHandler.skillEventHandler.RemoveSkillStartHandle(OnHeroSkillStart);
			m_HeroSkillHandler = null;
		}
		if (m_PetSkillHandler != null)
		{
			m_PetSkillHandler.skillEventHandler.RemoveSkillStartHandle(OnPetSkillStart);
			m_PetSkillHandler = null;
		}
	}

	private void OnPetSkillStart(SkillStartInfo info)
	{
		Lens.Gameplay.Modules.BigWorld.PetData petData = EntityManager.ControllingPetEntity?.GetEntity<PetEntity>()?.data;
		if (petData != null && info.skillId == petData.skillProperty.GetSkillBySlot(205)?.id)
		{
			PlayEffect(EInputKeyType.EMainPetSkill);
		}
	}

	private void OnHeroSkillStart(SkillStartInfo info)
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = (EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>())?.data;
		if (heroData != null)
		{
			if (info.skillId == heroData.skillProperty.GetSkillBySlot(4)?.id)
			{
				PlayEffect(EInputKeyType.EMainUltimateSkill);
			}
			else if (info.skillId == heroData.skillProperty.GetSkillBySlot(3)?.id)
			{
				PlayEffect(EInputKeyType.EMainSkill);
			}
		}
	}

	private void OnEMainCountermeasures(bool isPress)
	{
		if (isPress)
		{
			PlayEffect(EInputKeyType.EMainCountermeasures);
		}
	}

	private void OnEMainJump(bool isPress)
	{
		if (isPress)
		{
			PlayEffect(EInputKeyType.EMainJump);
		}
	}

	private void OnEMainAttack(bool isPress)
	{
		if (isPress)
		{
			PlayEffect(EInputKeyType.EMainAttack);
		}
	}

	private void PlayEffect(EInputKeyType type)
	{
		ParticleSystem particleSystem = m_ParticleMap.get_Item(type);
		if (!particleSystem.isPlaying)
		{
			particleSystem.Play();
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		ProcessKey();
	}

	private void ProcessKey()
	{
		if (!InputManager.IsEnableGamePad)
		{
			return;
		}
		foreach (KeyValuePair<string, Transform> item in m_SlotShortKeyMap)
		{
			item.Value.gameObject.SetActive(value: false);
		}
		foreach (KeyValuePair<EInputKeyType, Transform> item2 in m_SkillRootMap)
		{
			if (TryGetGamepadPath(item2.Key, out var gamepadPath))
			{
				Transform child = item2.Value.GetChild(0);
				if (m_SlotMap.ContainsKey(gamepadPath))
				{
					Transform transform = m_SlotMap.get_Item(gamepadPath).transform;
					item2.Value.parent = transform;
					item2.Value.localScale = Vector3.one * item2.Value.localScale.y;
					item2.Value.localPosition = Vector3.zero;
					item2.Value.SetAsFirstSibling();
					m_SlotShortKeyMap.get_Item(gamepadPath).SetActive(child.gameObject.activeInHierarchy);
				}
			}
		}
	}

	private static bool TryGetGamepadPath(EInputKeyType keyType, out string gamepadPath)
	{
		gamepadPath = null;
		if (!InputManager.TryGetActionName(keyType, out var actionName))
		{
			return false;
		}
		InputAction action = InputManager.GetAction(actionName);
		if (action == null)
		{
			return false;
		}
		foreach (InputBinding binding in action.bindings)
		{
			string text = binding.effectivePath.Replace("\\", "/").ToLowerInvariant();
			if (!string.IsNullOrEmpty(text) && text.Contains("Gamepad", StringComparison.OrdinalIgnoreCase))
			{
				gamepadPath = text;
				return true;
			}
		}
		return false;
	}
}

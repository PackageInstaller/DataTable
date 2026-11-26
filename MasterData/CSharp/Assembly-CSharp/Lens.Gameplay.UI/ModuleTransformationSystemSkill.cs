using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleTransformationSystemSkill : UIModule
{
	private const string on_leftMouseBtn_down = "on_leftMouseBtn_down";

	private const string on_leftMouseBtn_up = "on_leftMouseBtn_up";

	private const string on_eBtn_down = "on_eBtn_down";

	private const string on_eBtn_up = "on_eBtn_up";

	private const string on_rBtn_down = "on_rBtn_down";

	private const string on_rBtn_up = "on_rBtn_up";

	private const string go_bg = "go_bg";

	private const string transAtkSkill = "transAtkSkill";

	private const string transESkill = "transESkill";

	private const string transUltimateSkill = "transUltimateSkill";

	private ModuleTransformationSystemSkillAttackBtn _moduleAtkSkillBtn;

	private ModuleTransformationSystemSkillESkillBtn _moduleESkillBtn;

	private ModuleTransformationSystemSkillUltimateSkillBtn _moduleUltimateSkillBtn;

	private bool _bShowTransformationSkillBtns;

	public override void Created()
	{
		_moduleAtkSkillBtn = AddModule<ModuleTransformationSystemSkillAttackBtn, GameObject>(this, bind.GetComponent<RectTransform>("transAtkSkill").gameObject);
		_moduleESkillBtn = AddModule<ModuleTransformationSystemSkillESkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transESkill").gameObject);
		_moduleUltimateSkillBtn = AddModule<ModuleTransformationSystemSkillUltimateSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transUltimateSkill").gameObject);
		bind.SetAction("on_leftMouseBtn_down", On_LeftMouseBtnDown);
		bind.SetAction("on_leftMouseBtn_up", On_LeftMouseBtnUp);
		bind.SetAction("on_eBtn_down", On_EBtnDown);
		bind.SetAction("on_eBtn_up", On_EBtnUp);
		bind.SetAction("on_rBtn_down", On_RBtnDown);
		bind.SetAction("on_rBtn_up", On_RBtnUp);
		bool flag = ((uint)MultiPlatformMgr.platform & MultiPlatformMgr.pc) != 0;
		bind.SetBool("go_bg", !flag);
	}

	public override void OnOpen()
	{
		_bShowTransformationSkillBtns = false;
		RegisterListeners();
		RefreshStatus();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnModuleTransformationSystemSkillOpen);
	}

	private void RefreshStatus()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.entity.data.entityType != EEntityType.ControllableEntity)
		{
			ShowOrHideSelf(isShow: false);
			if (_bShowTransformationSkillBtns)
			{
				ShowOrHideModuleInHideList(isShow: true);
			}
		}
		else
		{
			_bShowTransformationSkillBtns = true;
			ShowOrHideModuleInHideList(isShow: false);
			ShowOrHideSelf(isShow: true);
			RefreshSkillBtn();
		}
	}

	private void ShowOrHideSelf(bool isShow)
	{
		gameObject.ActiveTrans(isShow);
		_moduleAtkSkillBtn.SetShow(isShow);
		_moduleESkillBtn.SetShow(isShow);
		_moduleUltimateSkillBtn.SetShow(isShow);
	}

	private void ShowOrHideModuleInHideList(bool isShow)
	{
		if (!(UIManager.GetPage("pageMainCity") is PageMainCity pageMainCity))
		{
			return;
		}
		string[] s_hideList = PageMainCity.s_hideList;
		foreach (string name in s_hideList)
		{
			RectTransform bindComponent = pageMainCity.GetBindComponent(name);
			if (bindComponent != null && bindComponent.gameObject != null)
			{
				bindComponent.gameObject.ActiveTrans(isShow);
			}
		}
	}

	private void RefreshSkillBtn()
	{
		_moduleAtkSkillBtn.InitSkillType(1);
		_moduleESkillBtn.InitSkillType(3);
		_moduleUltimateSkillBtn.InitSkillType(4);
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshStatus();
	}

	private void RegisterListeners()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnOperationBtnShow, OnOperationBtnShow);
	}

	private void RemoveListeners()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnOperationBtnShow, OnOperationBtnShow);
	}

	public override void OnClose()
	{
		RemoveListeners();
	}

	private void On_LeftMouseBtnDown()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainAttack, isPress: true);
	}

	private void On_LeftMouseBtnUp()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainAttack, isPress: false);
	}

	private void On_EBtnDown()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainSkill, isPress: true);
	}

	private void On_EBtnUp()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainSkill, isPress: false);
	}

	private void On_RBtnDown()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainUltimateSkill, isPress: true);
	}

	private void On_RBtnUp()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainUltimateSkill, isPress: false);
	}

	private void OnOperationBtnShow(EWorldEvent id, VarList args)
	{
		bool isActive = args.GetBool(0);
		bool flag = args.GetBool(1);
		bool flag2 = args.GetBool(2);
		if (!flag)
		{
			_moduleAtkSkillBtn.SetActive(isActive);
			_moduleESkillBtn.SetActive(isActive);
			if (flag2)
			{
				_moduleUltimateSkillBtn.SetActive(isActive);
			}
			_ = _moduleUltimateSkillBtn?.gameObject;
		}
	}
}

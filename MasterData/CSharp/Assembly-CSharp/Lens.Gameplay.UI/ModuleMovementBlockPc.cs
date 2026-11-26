using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMovementBlockPc : ModuleMovementBlockBase
{
	private class Const
	{
		public static string go_pc_mountJump_spacePic = "go_pc_mountJump_spacePic";

		public static string go_pc_mountJump_flyPic = "go_pc_mountJump_flyPic";

		public static string pconClick_mountJump = "pconClick_mountJump";

		public static string pconClick_mountDodge = "pconClick_mountDodge";

		public static string pconDown_mountattack = "pconDown_mountattack";

		public static string pconUp_mountattack = "pconUp_mountattack";

		public static string pconClick_mountSkill = "pconClick_mountSkill";

		public static string pconClick_mountSkillDown = "pconDown_mountattackDown";

		public static string pconClick_mountSkillUp = "pconDown_mountattackUp";

		public static string pconDown_flyUp = "pconDown_flyUp";

		public static string pconUp_flyUp = "pconUp_flyUp";

		public static string pconDown_flyDown = "pconDown_flyDown";

		public static string pconUp_flyDown = "pconUp_flyDown";

		public static string go_skill_forbid = "skill_forbid";

		public static string go_atk_forbid = "atk_forbid";

		public static string go_jump_forbid = "disableJump";

		public static string go_dash_forbid = "disableDoge";

		public static string onPetCatch = "onPetCatch";

		public static string onDownPetCatch = "onDown_petCatch";

		public static string onUpPetCatch = "onUp_petCatch";
	}

	private ModuleMountSkillBtn _moduleMountSkill;

	private GameObject _MountSkillBtnGo;

	private GameObject _moduleForbidFly;

	private GameObject _moduleForbidUpFly;

	private GameObject _moduleForbidMountSkill;

	private GameObject _moduleForbidMountAtk;

	private GameObject _moduleForbidMountJump;

	private GameObject _moduleForbidMountDash;

	private RectTransform _flyUpObj;

	private RectTransform _jumpUpObj;

	private RectTransform _petCatchObj;

	private bool _isRealTimeCatch;

	private bool isShortGuidePc;

	public override void Created()
	{
		base.Created();
		_MountSkillBtnGo = bind.GetComponent<RectTransform>("transMountSkill")?.gameObject;
		_moduleMountSkill = AddModule<ModuleMountSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transMountSkill").gameObject);
		AddModule<ModuleMountDodgeBtn, GameObject>(this, bind.GetComponent<RectTransform>("transMountDodge").gameObject);
		AddModule<ModuleBattlePetSkill, GameObject>(this, bind.GetComponent<RectTransform>("transBtnPetSkill").gameObject).SetIsSwitchToggleDirectly(value: true);
		_moduleForbidFly = bind.GetComponent<RectTransform>("Handle_forbidfly")?.gameObject;
		_moduleForbidUpFly = bind.GetComponent<RectTransform>("Handle_up_forbidfly")?.gameObject;
		_moduleForbidMountSkill = bind.GetComponent<RectTransform>("skill_forbid")?.gameObject;
		_moduleForbidMountAtk = bind.GetComponent<RectTransform>("atk_forbid")?.gameObject;
		_moduleForbidMountJump = bind.GetComponent<RectTransform>(Const.go_jump_forbid)?.gameObject;
		_moduleForbidMountDash = bind.GetComponent<RectTransform>(Const.go_dash_forbid)?.gameObject;
		_flyUpObj = bind.GetComponent<RectTransform>("transMountFlyUp");
		_jumpUpObj = bind.GetComponent<RectTransform>("transMountJump");
		_petCatchObj = bind.GetComponent<RectTransform>("transPetCatch");
		bind.SetAction(Const.pconClick_mountJump, DoJump);
		bind.SetAction(Const.pconClick_mountDodge, DoDodge);
		bind.SetAction(Const.pconDown_mountattack, DoFireAttackClick);
		bind.SetAction(Const.pconClick_mountSkill, DoFireSkill);
		bind.SetAction(Const.pconClick_mountSkillDown, DoFireSkillDown);
		bind.SetAction(Const.pconClick_mountSkillUp, DoFireSkillUp);
		bind.SetAction(Const.pconDown_flyUp, DoFireFlyUpDown);
		bind.SetAction(Const.pconUp_flyUp, DoFireFlyUpUp);
		bind.SetAction(Const.pconDown_flyDown, DoFireFlyFallDown);
		bind.SetAction(Const.pconUp_flyDown, DoFireFlyFallUp);
		bind.SetAction(Const.onPetCatch, OnPetCatchClick);
		bind.SetAction(Const.onDownPetCatch, OnDownPetCatch);
		bind.SetAction(Const.onUpPetCatch, OnUpPetCatch);
		CreateShortCut();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AzurWorld.PetCatchManagerMgr?.RegisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnRealTimeCatchStateChanged);
		AzurWorld.PetCatchManagerMgr?.RegisterEvent(EPetCatchEvent.ExitRealTimeCatch, OnRealTimeCatchStateChanged);
		_isRealTimeCatch = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.IsActive == true;
		RefreshRealTimeCatchState();
	}

	protected override void InitBtnMap()
	{
		_blockBtnMap.Clear();
		Dictionary<EMovementBtnType, bool> dictionary = new Dictionary<EMovementBtnType, bool>();
		dictionary.Add(EMovementBtnType.MountSkill, value: false);
		dictionary.Add(EMovementBtnType.MountAtk, value: false);
		dictionary.Add(EMovementBtnType.MountDodge, value: false);
		dictionary.Add(EMovementBtnType.MountJump, value: false);
		dictionary.Add(EMovementBtnType.MountFlyDown, value: false);
		dictionary.Add(EMovementBtnType.MountFlyUp, value: false);
		dictionary.Add(EMovementBtnType.PetSkill, value: false);
		_blockBtnMap.Add(EMovementBlockType.Default, dictionary);
		Dictionary<EMovementBtnType, bool> dictionary2 = new Dictionary<EMovementBtnType, bool>();
		dictionary2.Add(EMovementBtnType.MountSkill, value: true);
		dictionary2.Add(EMovementBtnType.MountAtk, value: false);
		dictionary2.Add(EMovementBtnType.MountDodge, value: true);
		dictionary2.Add(EMovementBtnType.MountJump, value: true);
		dictionary2.Add(EMovementBtnType.MountFlyDown, value: false);
		dictionary2.Add(EMovementBtnType.MountFlyUp, value: false);
		dictionary2.Add(EMovementBtnType.PetSkill, value: true);
		_blockBtnMap.Add(EMovementBlockType.Mount, dictionary2);
		Dictionary<EMovementBtnType, bool> dictionary3 = new Dictionary<EMovementBtnType, bool>();
		dictionary3.Add(EMovementBtnType.MountSkill, value: true);
		dictionary3.Add(EMovementBtnType.MountAtk, value: false);
		dictionary3.Add(EMovementBtnType.MountDodge, value: true);
		dictionary3.Add(EMovementBtnType.MountJump, value: true);
		dictionary3.Add(EMovementBtnType.PetSkill, value: true);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			dictionary3.Add(EMovementBtnType.MountFlyDown, value: false);
			dictionary3.Add(EMovementBtnType.MountFlyUp, value: false);
		}
		else
		{
			dictionary3.Add(EMovementBtnType.MountFlyDown, value: true);
			dictionary3.Add(EMovementBtnType.MountFlyUp, value: true);
		}
		_blockBtnMap.Add(EMovementBlockType.Fly, dictionary3);
	}

	protected override void RefreshCtrlBtnState()
	{
		if (_jumpUpObj == null)
		{
			RefreshRealTimeCatchState();
			return;
		}
		_moduleMountSkill.InitSkillType(3);
		ClearTimer();
		if (_ctrlType == EMovementBlockType.Default && _defaultHide)
		{
			foreach (Transform value in _btnRects.Values)
			{
				value.gameObject.ActiveTrans(isActive: false);
			}
			RefreshRealTimeCatchState();
			return;
		}
		foreach (KeyValuePair<EMovementBtnType, Transform> btnRect in _btnRects)
		{
			bool flag = _blockBtnMap.get_Item(_ctrlType).get_Item(btnRect.Key);
			EMovementBtnType key = btnRect.Key;
			bool flag2 = true;
			if (btnRect.Value != null)
			{
				flag2 = flag && GetBtnTypeLock(_ctrlType, btnRect.Key);
				btnRect.Value.gameObject.ActiveTrans(flag2);
			}
			if (key == EMovementBtnType.MountSkill && flag2)
			{
				bool isActive = MountUtil.IsMountHasSkill(3);
				_MountSkillBtnGo?.ActiveTrans(isActive);
			}
		}
		if (_ctrlType == EMovementBlockType.Mount || _ctrlType == EMovementBlockType.Fly)
		{
			isShortGuidePc = false;
			_timer.AddTimer("CheckCanMountJumpToFly", SetTime, 0.1f);
			CheckCanMountJumpToFly();
		}
		else
		{
			ShortcutGuidePcManager.ShowSingleShortcut(13, isAdd: false, isGray: false);
		}
		bool flag3 = CheckSatietyForbid(EMountSatietyType.Jump);
		_moduleForbidMountJump?.SetActive(value: true);
		flag3 = CheckSatietyForbid(EMountSatietyType.Dash);
		_moduleForbidMountDash?.SetActive(!flag3);
		ShortcutGuidePcManager.ShowSingleShortcut(14, _ctrlType == EMovementBlockType.Fly, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(15, _ctrlType == EMovementBlockType.Fly, isGray: false);
		RefreshRealTimeCatchState();
	}

	private void OnRealTimeCatchStateChanged(EPetCatchEvent id, VarList args)
	{
		_isRealTimeCatch = id == EPetCatchEvent.EnterRealTimeCatch;
		if (!_isRealTimeCatch)
		{
			AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.SetFireButtonHeld(held: false);
		}
		RefreshRealTimeCatchState();
	}

	private void RefreshRealTimeCatchState()
	{
		RefreshPetPuzzleBtnState(_isRealTimeCatch);
		bool isActive = (_ctrlType == EMovementBlockType.Mount || _ctrlType == EMovementBlockType.Fly) && _isRealTimeCatch;
		_petCatchObj?.gameObject.ActiveTrans(isActive);
		RefreshMountSkillState();
	}

	private void RefreshMountSkillState()
	{
		bool value2 = default;
		bool isActive = ((((_ctrlType != EMovementBlockType.Mount && _ctrlType != EMovementBlockType.Fly) || !_isRealTimeCatch) && _blockBtnMap.TryGetValue(_ctrlType, out var value) && value.TryGetValue(EMovementBtnType.MountSkill, out value2)) & value2) && GetBtnTypeLock(_ctrlType, EMovementBtnType.MountSkill) && MountUtil.IsMountHasSkill(3);
		_MountSkillBtnGo?.ActiveTrans(isActive);
	}

	private void OnPetCatchClick()
	{
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.Shoot();
	}

	private void OnDownPetCatch()
	{
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.SetFireButtonHeld(held: true);
	}

	private void OnUpPetCatch()
	{
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.SetFireButtonHeld(held: false);
	}

	public override void OnShow()
	{
		base.OnShow();
		ShortcutGuidePcManager.SetShortcutActive(13, isActive: true);
		ShortcutGuidePcManager.SetShortcutActive(14, isActive: true);
		ShortcutGuidePcManager.SetShortcutActive(15, isActive: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		ShortcutGuidePcManager.SetShortcutActive(13, isActive: false);
		ShortcutGuidePcManager.SetShortcutActive(14, isActive: false);
		ShortcutGuidePcManager.SetShortcutActive(15, isActive: false);
	}

	private void SetTime(float deltaTime)
	{
		CheckCanMountJumpToFly();
	}

	private void CheckCanMountJumpToFly()
	{
		if (_ctrlType != EMovementBlockType.Mount && _ctrlType != EMovementBlockType.Fly)
		{
			ClearTimer();
			ShortcutGuidePcManager.ShowSingleShortcut(13, isAdd: false, isGray: false);
			return;
		}
		bool flag = WorldHelper.IsInFlyForbidArea();
		CheckFlyForbid();
		IsMountBanSkill();
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity?.GetEntity<MountEntity>() == null)
		{
			bind.SetBool(Const.go_pc_mountJump_flyPic, val: false);
			bind.SetBool(Const.go_pc_mountJump_spacePic, val: true);
			return;
		}
		bool canOperateJumpToFly = GetCanOperateJumpToFly(controllingEntity);
		ControlProperty controlProperty = controllingEntity.GetEntity<MountEntity>().data.controlProperty;
		bool canAir = controlProperty.CanAir;
		bool flag2 = (controlProperty.CanFly && !controlProperty.CanGlide) & flag;
		bool flag3 = canOperateJumpToFly | flag2;
		if (canAir && _ctrlType == EMovementBlockType.Mount)
		{
			if (!isShortGuidePc)
			{
				ShortcutGuidePcManager.ShowSingleShortcut(13, isAdd: true, flag);
				isShortGuidePc = true;
			}
		}
		else if (!isShortGuidePc)
		{
			ShortcutGuidePcManager.ShowSingleShortcut(13, isAdd: false, flag);
			isShortGuidePc = true;
		}
		bind.SetBool(Const.go_pc_mountJump_flyPic, flag3);
		bool canOperateJump = MountUtil.GetCanOperateJump(controllingEntity);
		_jumpUpObj.SetActive(_active: true);
		if (flag3)
		{
			bind.SetBool(Const.go_pc_mountJump_spacePic, val: false);
		}
		else if (canOperateJump)
		{
			bind.SetBool(Const.go_pc_mountJump_spacePic, val: true);
		}
		else
		{
			_jumpUpObj.SetActive(_active: false);
		}
	}

	private void CheckFlyForbid()
	{
		bool valueOrDefault = EntityManager.ControllingEntity?.GetEntity<MountEntity>()?.data?.controlProperty?.CanGlide == true;
		_moduleForbidFly?.SetActive(!valueOrDefault && WorldHelper.IsInFlyForbidArea());
		_moduleForbidUpFly?.SetActive(!valueOrDefault && WorldHelper.IsInFlyForbidArea());
	}

	private bool CheckSatietyForbid(EMountSatietyType type)
	{
		ulong rideMountId = AzurWorld.mountMgr.GetRideMountId();
		if (rideMountId == 0L || Macro.IgnoreMountSatiety)
		{
			return true;
		}
		float mountSatietyCostByType = AzurWorld.mountMgr.GetMountSatietyCostByType(rideMountId, type);
		int num = 0;
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(rideMountId);
		if (pet != null)
		{
			num = (int)pet.satietyVal;
		}
		return (float)num >= mountSatietyCostByType;
	}

	private new void ClearTimer()
	{
		if (_timer.FindTimer("CheckCanMountJumpToFly"))
		{
			_timer.RemoveTimer("CheckCanMountJumpToFly");
		}
	}

	public override void OnClose()
	{
		AzurWorld.PetCatchManagerMgr?.UnregisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnRealTimeCatchStateChanged);
		AzurWorld.PetCatchManagerMgr?.UnregisterEvent(EPetCatchEvent.ExitRealTimeCatch, OnRealTimeCatchStateChanged);
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.SetFireButtonHeld(held: false);
		ShortcutGuidePcManager.ShowSingleShortcut(13, isAdd: false, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(14, isAdd: false, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(15, isAdd: false, isGray: false);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.OnClose();
		ClearTimer();
	}

	private void OnSyncMountStatusServerData(EMountEvent id, VarList args)
	{
		bool flag = args.GetBool(0);
		bool flag2 = args.GetBool(2);
		_ = flag | flag2;
	}

	private void IsMountBanSkill()
	{
		bool flag = AzurWorld.mountMgr.CheckMountCanSkill();
		bool flag2 = CheckSatietyForbid(EMountSatietyType.Skill);
		_moduleForbidMountSkill?.SetActive(!flag && !flag2);
		_moduleForbidMountAtk?.SetActive(!flag);
	}

	private void CreateShortCut()
	{
		RectTransform jumpUpObj = _jumpUpObj;
		if (jumpUpObj != null)
		{
			RectTransform component = bind.GetComponent<RectTransform>("transMountJump_BgKey");
			if (component != null)
			{
				component.gameObject.SetActive(value: false);
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainJump", 5, jumpUpObj, new Vector3(-22f, -75.25f, 0f), 1.2f, LuaCallMode.Self);
			}
		}
		RectTransform component2 = bind.GetComponent<RectTransform>("transMountDodge");
		if (component2 != null)
		{
			RectTransform component3 = bind.GetComponent<RectTransform>("transMountDodge_BgKey");
			if (component3 != null)
			{
				component3.gameObject.SetActive(value: false);
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainFlySprint", 5, component2, new Vector3(-22f, -75.25f, 0f), 1.2f, LuaCallMode.Self);
			}
		}
		RectTransform component4 = bind.GetComponent<RectTransform>("transMountSkill");
		if (component4 != null)
		{
			RectTransform component5 = bind.GetComponent<RectTransform>("transMountSkill_BgKey");
			if (component5 != null)
			{
				component5.gameObject.SetActive(value: false);
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainSkill", 5, component4, component5.transform.localPosition, 1.2f, LuaCallMode.Self);
			}
		}
		RectTransform component6 = bind.GetComponent<RectTransform>("transMountAtk");
		if (component6 != null)
		{
			RectTransform component7 = bind.GetComponent<RectTransform>("transMountAtk_BgKey");
			if (component7 != null)
			{
				component7.gameObject.SetActive(value: false);
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainAttack", 5, component6, component7.transform.localPosition, 1.2f, LuaCallMode.Self);
			}
		}
		if (_flyUpObj != null)
		{
			RectTransform component8 = bind.GetComponent<RectTransform>("transMountFlyUp_BgKey");
			if (component8 != null)
			{
				component8.gameObject.SetActive(value: false);
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainFlyUp", 5, _flyUpObj, component8.transform.localPosition, 1.2f, LuaCallMode.Self);
			}
		}
		RectTransform component9 = bind.GetComponent<RectTransform>("transMountFlyDown");
		if (component9 != null)
		{
			RectTransform component10 = bind.GetComponent<RectTransform>("transMountFlyDown_BgKey");
			if (component10 != null)
			{
				component10.gameObject.SetActive(value: false);
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainFlyFall", 5, component9, component10.transform.localPosition, 1.2f, LuaCallMode.Self);
			}
		}
		RectTransform component11 = bind.GetComponent<RectTransform>("transPetCatch");
		if (component11 != null)
		{
			RectTransform component12 = bind.GetComponent<RectTransform>("transPetCatch_BgKey");
			if (component12 != null)
			{
				component12.gameObject.SetActive(value: false);
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainKiboCatchShoot", 5, component11, component12.transform.localPosition, 1.2f, LuaCallMode.Self);
			}
		}
	}
}

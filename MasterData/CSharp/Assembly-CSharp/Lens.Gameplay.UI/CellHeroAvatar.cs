using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Service;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellHeroAvatar : UIModule
{
	protected class Const
	{
		public static string imgPlayer = "imgPlayer";

		public static string color_hero = "color_hero";

		public static string dead = "dead";

		public static string fill_hp = "fill_hp";

		public static string fill_sp = "fill_sp";

		public static string imgPet = "imgPet";

		public static string color_petIcon = "color_petIcon";

		public static string fill_petHp = "fill_petHp";

		public static string color_petHp = "color_petHp";

		public static string active_pet = "active_pet";

		public static string active_img_bg = "active_img_bg";

		public static string goPerReborn = "goPerReborn";

		public static string active_img_hp_red = "active_img_hp_red";

		public static string active_petCharge = "active_petCharge";

		public static string active_petCharge_left = "active_petCharge_left";

		public static string active_petCharge_left_full = "active_petCharge_left_full";

		public static string fillAmount_petCharge_left = "fillAmount_petCharge_left";

		public static string fillAmount_petCharge_left_1 = "fillAmount_petCharge_left_1";

		public static string imgAlpha_petCharge_left_1 = "imgAlpha_petCharge_left_1";

		public static string active_petCharge_right = "active_petCharge_right";

		public static string active_petCharge_right_full = "active_petCharge_right_full";

		public static string fillAmount_petCharge_right = "fillAmount_petCharge_right";

		public static string fillAmount_petCharge_right_1 = "fillAmount_petCharge_right_1";

		public static string imgAlpha_petCharge_right_1 = "imgAlpha_petCharge_right_1";

		public static string indexAlpha = "indexAlpha";

		public static string joinSkillCD = "joinSkillCD";

		public static string active_sp = "active_sp";

		public static string ani_spMax = "ani_spMax";

		public static string active_spMax = "active_spMax";

		public static string activt_recover = "activt_recover";

		public static string list_worldBuff = "list_worldBuff";

		public static string go_trialHero = "go_trialHero";

		public static string go_trialPet = "go_trialPet";

		public static string go_heroLevelUp = "go_heroLevelUp";

		public static string txt_heroLevel = "txt_heroLevel";

		public static string go_heroFavorLevelUp = "go_heroFavorLevelUp";

		public static string txt_heroFavorLevel = "txt_heroFavorLevel";

		public static string go_petLevelUp = "go_petLevelUp";

		public static string txt_petLevel = "txt_petLevel";

		public static string go_petFavorLevelUp = "go_petFavorLevelUp";

		public static string txt_petFavorLevel = "txt_petFavorLevel";

		public static string alpha_bgHp = "alpha_bgHp";

		public static string pos_bgHp = "pos_bgHp";

		public static string alpha_bgSp = "alpha_bgSp";

		public static string pos_bgSp = "pos_bgSp";

		public static string alpha_nodeBuff = "alpha_nodeBuff";

		public static string pos_nodeBuff = "pos_nodeBuff";

		public static string alpha_imgHpRed = "alpha_imgHpRed";

		public static string alpha_imgPetDead = "alpha_imgPetDead";

		public static string alpha_petChargeRoot = "alpha_petChargeRoot";

		public static string active_hpShield = "active_hpShield";

		public static string active_FXhpShield = "active_FXhpShield";

		public static string img_hpShield = "img_hpShield";

		public static string onClick_head = "onClick_head";

		public static string pre_SwitchHero_CD_down = "pre_SwitchHero_CD_down";

		public static string pre_SwitchHero_CD_loop = "pre_SwitchHero_CD_loop";

		public static string pre_SwitchHero_CD_up = "pre_SwitchHero_CD_up";

		public static string txt_partShortKey = "txt_partShortKey";

		public static string img_partShortKey = "img_partShortKey";
	}

	private const string PetAnnoyAnimationNode = "annoyAnimation";

	private const string PetAnnoyInitClip = "anim_pet_annoy_init";

	private const string PetAnnoyReleaseClip = "anim_pet_annoy_release";

	private GameObject _goHpShield;

	private GameObject _goFXhpShield;

	private Animation _animPetAnnoy;

	private static Color PetRedColor = new Color(0.94f, 0.37f, 0.3f);

	private static Color PetGreenColor = new Color(0.16f, 0.94f, 0.71f);

	private static Color DeadHeroColor = new Color(0.5f, 0.5f, 0.5f);

	private LuaTable m_starHealingStore = LuaShitManager.GetTable("L_StarHealingStore");

	private LuaTable m_buffStore = LuaShitManager.GetTable("L_BuffStore");

	private LuaTable m_petStore = LuaShitManager.GetTable("L_PetStore");

	private TimerComponent _timer;

	private Animator _animJoinSkillCD;

	private RectTransform _rectHpShield;

	private ModuleCellHeroHeadEffect _moduleHeroHeadEffect;

	private ModuleBattleBuff _moduleBattleBuff;

	private ulong _heroId;

	private ulong _oldMainId;

	private ulong _petGuid;

	private int _petEntityId;

	private int _index;

	private bool _hasRefreshPetChargeSkillInfo;

	private int _petChargeRightSkillId;

	private int _petChargeLeftSkillId;

	private float _lastLeftProgress;

	private float _lastRightProgress;

	private bool _bDead;

	private float _fillHp;

	private float _fillSp;

	private bool _shieldDirty;

	private bool _heroHpDirty;

	private bool _heroSpDirty;

	private bool _petHpDirty;

	private float _fillPetHp;

	private bool _petAlive;

	private float _petRebornDisplayProgress;

	private bool _petRebornDisplayActive;

	private bool _petRebornDisplayCompleted;

	private bool _bShowPetCharge;

	private bool _bShowLeftPetCharge;

	private bool _bShowRightPetCharge;

	private int _petChargeLeftSkillSpMax;

	private int _petChargeRightSkillSpMax;

	private bool _bPlayPetChargeAni;

	private bool _isPetAnnoy;

	private bool _hasInitPetAnnoyState;

	private ulong _petAnnoyStateGuid;

	private bool _firstSpEffect;

	private bool _lastMax;

	private bool _bInBattleState;

	private SkillProperty.Skill _joinOrExitSkill;

	private Tween _cdTween;

	private float _joinSkillCD;

	private bool _bShowingJoinSkillCD;

	private TableComponent<CellWorldBuff> _worldBuffList;

	private LList _lListWorldBuff;

	private List<int> _worldBuffDataList = new List<int>();

	private bool _bInited;

	private Vector2 m_ahchor = new Vector2(0.5f, 0.5f);

	private int _delayTimerId;

	private GameObject _goCdEffect;

	private PlayerUnit _playerUnit;

	private EntityHandle _heroEntityHandle;

	private EntityHandle _petCsEntityHandle;

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		_rectHpShield = bind.GetComponent<RectTransform>("rect_hpShield");
		_animJoinSkillCD = bind.GetComponent<Animator>("anim_joinSkillCD");
		_animPetAnnoy = bind.GetComponent<Animation>("annoyAnimation");
		_goCdEffect = bind.GetComponent<RectTransform>("cdEffect").gameObject;
		_moduleHeroHeadEffect = AddModule<ModuleCellHeroHeadEffect, GameObject>(this, bind.GetComponent<RectTransform>("moduleCellEffect").gameObject);
		_moduleBattleBuff = AddModule<ModuleBattleBuff, GameObject>(this, bind.GetComponent<RectTransform>("moduleBattleBuff").gameObject);
		_worldBuffList = AddComponent<TableComponent<CellWorldBuff>>();
		_lListWorldBuff = bind.Get<LList>(Const.list_worldBuff);
		LList lListWorldBuff = _lListWorldBuff;
		lListWorldBuff.onAddHandler = (Action<GameObject, int, bool>)System.Delegate.Combine(lListWorldBuff.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCellWorldBuff));
		LList lListWorldBuff2 = _lListWorldBuff;
		lListWorldBuff2.onDeleteHandler = (Action<GameObject, int, bool>)System.Delegate.Combine(lListWorldBuff2.onDeleteHandler, new Action<GameObject, int, bool>(OnList_DeleteCellWorldBuff));
		bind.SetAction(Const.onClick_head, OnClickHead);
		bind.SetString(Const.imgPlayer, null);
		bind.SetColor(Const.color_hero, Color.white);
		bind.SetBool(Const.dead, val: false);
		_bDead = false;
		bind.SetFloat(Const.fill_hp, 0f);
		bind.SetFloat(Const.fill_sp, 0f);
		bind.SetString(Const.imgPet, null);
		bind.SetColor(Const.color_petIcon, Color.white);
		bind.SetFloat(Const.fill_petHp, 0f);
		bind.SetColor(Const.color_petHp, PetRedColor);
		bind.SetBool(Const.active_pet, val: false);
		bind.SetBool(Const.active_img_bg, val: true);
		bind.SetBool(Const.goPerReborn, val: false);
		bind.SetBool(Const.active_img_hp_red, val: true);
		bind.SetBool(Const.active_petCharge, val: false);
		_bShowPetCharge = false;
		bind.SetBool(Const.active_petCharge_left, val: false);
		_bShowLeftPetCharge = false;
		bind.SetFloat(Const.fillAmount_petCharge_left, 0f);
		bind.SetFloat(Const.fillAmount_petCharge_left_1, 0f);
		bind.SetColor(Const.imgAlpha_petCharge_left_1, new Color(1f, 1f, 1f, 1f));
		bind.SetBool(Const.active_petCharge_right, val: false);
		_bShowRightPetCharge = false;
		bind.SetFloat(Const.fillAmount_petCharge_right, 0f);
		bind.SetFloat(Const.fillAmount_petCharge_right_1, 0f);
		bind.SetColor(Const.imgAlpha_petCharge_right_1, new Color(1f, 1f, 1f, 1f));
		bind.SetFloat(Const.indexAlpha, 1f);
		bind.SetFloat(Const.joinSkillCD, 1f);
		bind.SetString(Const.ani_spMax, "");
		bind.SetBool(Const.active_spMax, val: false);
		bind.SetBool(Const.active_sp, val: false);
		bind.SetBool(Const.activt_recover, val: false);
		bind.SetString(Const.list_worldBuff, "pages/worldBuff/cellWorldBuffIcon");
		bind.SetBool(Const.go_trialHero, val: false);
		bind.SetBool(Const.go_trialPet, val: false);
		bind.SetBool(Const.go_heroLevelUp, val: false);
		bind.SetString(Const.txt_heroLevel, null);
		bind.SetBool(Const.go_heroFavorLevelUp, val: false);
		bind.SetString(Const.txt_heroFavorLevel, null);
		bind.SetBool(Const.go_petLevelUp, val: false);
		bind.SetString(Const.txt_petLevel, null);
		bind.SetBool(Const.go_petFavorLevelUp, val: false);
		bind.SetString(Const.txt_petFavorLevel, null);
		bind.SetFloat(Const.alpha_bgHp, 1f);
		bind.SetVector3(Const.pos_bgHp, new Vector3(-80.557f, -32f, 0f));
		bind.SetFloat(Const.alpha_bgSp, 1f);
		bind.SetVector3(Const.pos_bgSp, new Vector3(-57.057f, -41f, 0f));
		bind.SetFloat(Const.alpha_nodeBuff, 1f);
		bind.SetVector3(Const.pos_nodeBuff, new Vector3(-51.5f, -8.3f, 0f));
		bind.SetFloat(Const.alpha_imgHpRed, 1f);
		bind.SetFloat(Const.alpha_imgPetDead, 1f);
		bind.SetFloat(Const.alpha_petChargeRoot, 1f);
		bind.SetFloat(Const.img_hpShield, 0f);
		_goHpShield = bind.Get<GameObject>(Const.active_hpShield);
		_goFXhpShield = bind.Get<GameObject>(Const.active_FXhpShield);
		_goHpShield.ActiveTrans(isActive: false);
		bind.SetBool(Const.pre_SwitchHero_CD_down, val: false);
		bind.SetBool(Const.pre_SwitchHero_CD_up, val: true);
		bind.SetBool(Const.pre_SwitchHero_CD_loop, val: true);
		_animJoinSkillCD.Play("anim_SwitchHero_btn", 0);
	}

	public override void Destroy()
	{
		LList lListWorldBuff = _lListWorldBuff;
		lListWorldBuff.onAddHandler = (Action<GameObject, int, bool>)System.Delegate.Remove(lListWorldBuff.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCellWorldBuff));
		LList lListWorldBuff2 = _lListWorldBuff;
		lListWorldBuff2.onDeleteHandler = (Action<GameObject, int, bool>)System.Delegate.Remove(lListWorldBuff2.onDeleteHandler, new Action<GameObject, int, bool>(OnList_DeleteCellWorldBuff));
		base.Destroy();
	}

	private void OnClickHead()
	{
		CellHeroAvatarEventArgs e = ClassManager.Get<CellHeroAvatarEventArgs>();
		e.heroId = _heroId;
		Emit(ECellHeroAvatar.OnClick, (BaseModuleEventArgs)e);
	}

	public void SetHeroInfo(ModuleHeroInfoCell info)
	{
		RemoveActorEntityEvent();
		if (_petGuid == 0 || _petGuid != info.petId)
		{
			ResetPetRebornDisplay();
		}
		_heroId = info.heroId;
		_petGuid = info.petId;
		_index = info.index;
		_heroEntityHandle = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(_index);
		if (_heroEntityHandle == null || !_heroEntityHandle.IsValid())
		{
			MJLog.LogError("myPlayerData.GetHeroEntity(_index) Failed");
			return;
		}
		HeroEntity entity = _heroEntityHandle.GetEntity<HeroEntity>();
		if (entity == null)
		{
			if (BattleManager.IsInBattle(EntityManager.MainPlayer))
			{
				DoDead();
			}
		}
		else
		{
			entity.data.aliveProperty.RegisterSpHpChangeEvent(OnHeroSpHpChanged);
			entity.data.aliveProperty.RegisterShieldChangeEvent(OnShieldChange);
		}
		RefreshPetEntityEvent();
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			if (_heroId == _moduleHeroHeadEffect.GetHeroId())
			{
				DoRefresh();
				return;
			}
			StopTimer();
			int formationMainControlIndex = AzurWorld.playerMgr.myPlayerData.formationMainControlIndex;
			_moduleHeroHeadEffect.PlayMobileHideAnim(formationMainControlIndex == _moduleHeroHeadEffect.GetIndex());
			_delayTimerId = TimerMgr.instance.Once((float d) =>
			{
				DoRefresh();
				_moduleHeroHeadEffect.PlayMobileShowAnim();
				EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(_index);
				if (heroEntity != null && heroEntity.IsValid())
				{
					SkillProperty skillProperty = heroEntity.GetEntity<HeroEntity>().data.skillProperty;
					_joinOrExitSkill = skillProperty.GetSkillBySlot(203) ?? skillProperty.GetSkillBySlot(201);
					if (_cdTween != null)
					{
						_cdTween.Kill();
					}
					if (_joinOrExitSkill == null || _joinOrExitSkill.coolDown.Ready())
					{
						_joinSkillCD = 1f;
						bind.SetFloat(Const.joinSkillCD, 1f);
						ShowEndSkillCDEffect();
						_bShowingJoinSkillCD = false;
					}
					else
					{
						float num = MyFloatUtility.GetFloat(_joinOrExitSkill.coolDown.coolDown);
						float num2 = MyFloatUtility.GetFloat(_joinOrExitSkill.coolDown.coolTime);
						_joinSkillCD = (num - num2) / num;
						bind.SetFloat(Const.joinSkillCD, _joinSkillCD);
						ShowStartSkillCDEffect();
						_bShowingJoinSkillCD = true;
					}
				}
			}, 0.1f);
		}
		else
		{
			DoRefresh();
		}
	}

	private void RemoveActorEntityEvent()
	{
		if (_heroEntityHandle != null && _heroEntityHandle.IsValid())
		{
			HeroEntity entity = _heroEntityHandle.GetEntity<HeroEntity>();
			if (entity != null)
			{
				entity.data.aliveProperty.RemoveSpHpChangeEvent(OnHeroSpHpChanged);
				entity.data.aliveProperty.RemoveShieldChangeEvent(OnShieldChange);
			}
		}
		_heroEntityHandle = null;
		RemovePetEntityEvent();
	}

	private void TryRebindHeroEntity()
	{
		EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(_index);
		if (heroEntity != null && heroEntity.IsValid() && heroEntity != _heroEntityHandle)
		{
			HeroEntity entity = heroEntity.GetEntity<HeroEntity>();
			if (entity != null)
			{
				_heroEntityHandle = heroEntity;
				entity.data.aliveProperty.RegisterSpHpChangeEvent(OnHeroSpHpChanged);
				entity.data.aliveProperty.RegisterShieldChangeEvent(OnShieldChange);
				_heroHpDirty = true;
				_heroSpDirty = true;
				_shieldDirty = true;
			}
		}
	}

	private void RefreshPetEntityEvent()
	{
		EntityHandle petEntity = AzurWorld.playerMgr.myPlayerData.GetPetEntity(_index);
		if (_petCsEntityHandle == petEntity)
		{
			return;
		}
		RemovePetEntityEvent();
		_petCsEntityHandle = petEntity;
		if (_petCsEntityHandle != null && _petCsEntityHandle.IsValid())
		{
			PetEntity entity = _petCsEntityHandle.GetEntity<PetEntity>();
			if (entity != null)
			{
				entity.data.RegisterAliveStateChangeEvent(OnPetAliveStateChange);
				entity.data.aliveProperty.RegisterSpHpChangeEvent(OnPetSpHpChanged);
			}
		}
	}

	private void RemovePetEntityEvent()
	{
		if (_petCsEntityHandle != null && _petCsEntityHandle.IsValid())
		{
			PetEntity entity = _petCsEntityHandle.GetEntity<PetEntity>();
			if (entity != null)
			{
				entity.data.RemoveAliveStateChangeEvent(OnPetAliveStateChange);
				entity.data.aliveProperty.RemoveSpHpChangeEvent(OnPetSpHpChanged);
			}
		}
		_petCsEntityHandle = null;
	}

	private void ResetPetRebornDisplay()
	{
		_petRebornDisplayProgress = 0f;
		_petRebornDisplayActive = false;
		_petRebornDisplayCompleted = false;
		_petAlive = false;
	}

	private void OnPetAliveStateChange(EEntityAliveState oldState, EEntityAliveState newState)
	{
		switch (newState)
		{
		case EEntityAliveState.Reborn:
		{
			PetEntity petEntity = _petCsEntityHandle?.GetEntity<PetEntity>();
			if (petEntity != null)
			{
				_petRebornDisplayProgress = GetPetHpProgress(petEntity.data);
				_petRebornDisplayActive = true;
				_petRebornDisplayCompleted = false;
			}
			break;
		}
		case EEntityAliveState.Alive:
			_petRebornDisplayProgress = 1f;
			_petRebornDisplayActive = false;
			_petRebornDisplayCompleted = true;
			break;
		}
		RefreshPetRebornIcon();
	}

	private static float GetPetHpProgress(Lens.Gameplay.Modules.BigWorld.PetData petData)
	{
		int luaMaxHp = petData.aliveProperty.luaMaxHp;
		if (luaMaxHp <= 0)
		{
			return 0f;
		}
		return Mathf.Clamp01((float)petData.aliveProperty.luaHp / (float)luaMaxHp);
	}

	private void SetPetHpProgress(float progress)
	{
		progress = Mathf.Clamp01(progress);
		if (!(Mathf.Abs(_fillPetHp - progress) <= 0.001f))
		{
			bind.SetFloat(Const.fill_petHp, progress);
			_fillPetHp = progress;
		}
	}

	private void UpdatePetRebornDisplay(Lens.Gameplay.Modules.BigWorld.PetData petData, float deltaTime)
	{
		if (_petRebornDisplayActive && petData.aliveState == EEntityAliveState.Reborn && !petData.isPaused && !(deltaTime <= 0f) && !(petData.RebornTime <= 0f))
		{
			HeroEntity heroEntity = petData.heroEntity?.GetEntity<HeroEntity>();
			if (heroEntity != null && heroEntity.isAlive)
			{
				_petRebornDisplayProgress = Mathf.Max(_petRebornDisplayProgress, GetPetHpProgress(petData));
				_petRebornDisplayProgress = Mathf.Min(0.999f, _petRebornDisplayProgress + deltaTime / petData.RebornTime);
				SetPetHpProgress(_petRebornDisplayProgress);
			}
		}
	}

	private void OnPetBasicInfoUpdate(EServiceEvent id, VarList args)
	{
		if (_petCsEntityHandle != null && _petCsEntityHandle.IsValid())
		{
			PetEntity entity = _petCsEntityHandle.GetEntity<PetEntity>();
			if (entity != null && args.GetUlong(0) == entity.data.UUID && entity.data.aliveState == EEntityAliveState.Alive && (_petRebornDisplayActive || _petAlive))
			{
				_petRebornDisplayProgress = 1f;
				_petRebornDisplayActive = false;
				_petRebornDisplayCompleted = true;
				SetPetHpProgress(1f);
				RefreshPetRebornIcon();
			}
		}
	}

	private void RefreshPetRebornIcon()
	{
		if (_petCsEntityHandle == null || !_petCsEntityHandle.IsValid())
		{
			return;
		}
		PetEntity entity = _petCsEntityHandle.GetEntity<PetEntity>();
		if (entity == null)
		{
			return;
		}
		bool flag = entity.data.aliveState == EEntityAliveState.Reborn;
		if (_petAlive != flag)
		{
			_petAlive = flag;
			if (flag)
			{
				bind.SetBool(Const.goPerReborn, val: true);
				bind.SetColor(Const.color_petIcon, PetGreenColor);
				bind.SetColor(Const.color_petHp, PetGreenColor);
			}
			else
			{
				bind.SetBool(Const.goPerReborn, val: false);
				bind.SetColor(Const.color_petIcon, Color.white);
				bind.SetColor(Const.color_petHp, PetRedColor);
			}
		}
	}

	private void OnPetSpHpChanged(EAliveSpHpChangeType arg1, int arg2)
	{
		if (arg1 == EAliveSpHpChangeType.HpChange || arg1 == EAliveSpHpChangeType.MaxHpChange)
		{
			_petHpDirty = true;
		}
	}

	private void OnPetHpChanged()
	{
		if (_petCsEntityHandle != null && _petCsEntityHandle.IsValid())
		{
			Lens.Gameplay.Modules.BigWorld.PetData data = _petCsEntityHandle.GetEntity<PetEntity>().data;
			_petEntityId = data.entityId;
			float num = GetPetHpProgress(data);
			if (data.aliveState == EEntityAliveState.Reborn && _petRebornDisplayActive)
			{
				_petRebornDisplayProgress = Mathf.Max(_petRebornDisplayProgress, num);
				num = _petRebornDisplayProgress;
			}
			else if (data.aliveState == EEntityAliveState.Alive && _petRebornDisplayCompleted && num <= 0f)
			{
				num = 1f;
			}
			else if (num > 0f)
			{
				_petRebornDisplayCompleted = false;
			}
			SetPetHpProgress(num);
		}
	}

	private void OnHeroSpHpChanged(EAliveSpHpChangeType arg1, int arg2)
	{
		if (arg1 == EAliveSpHpChangeType.HpChange || arg1 == EAliveSpHpChangeType.MaxHpChange)
		{
			_heroHpDirty = true;
		}
		else
		{
			_heroSpDirty = true;
		}
	}

	private void OnHeroSpChanged(AliveProperty property)
	{
		float num = 0f;
		if (_fillHp > 0f)
		{
			num = 0.05f + 0.95f * (float)property.luaSp / ((float)property.luaMaxSp * 1f);
		}
		if (Mathf.Abs(num - _fillSp) > 0.001f)
		{
			bind.SetFloat(Const.fill_sp, num);
			_fillSp = num;
		}
		CheckSpEffect();
	}

	private void OnHeroHpChanged(AliveProperty property)
	{
		int luaHp = property.luaHp;
		if (luaHp <= 0)
		{
			DoDead();
			_goHpShield.ActiveTrans(isActive: false);
			SetPet();
		}
		else if (_bDead)
		{
			OnDeadChange();
		}
		float num = (float)luaHp / ((float)property.luaMaxHp * 1f);
		if (Mathf.Abs(num - _fillHp) > 0.001f)
		{
			bind.SetFloat(Const.fill_hp, num);
			_fillHp = num;
		}
	}

	private void DoRefresh()
	{
		Refresh();
		if (_heroEntityHandle != null && _heroEntityHandle.IsValid())
		{
			OnHeroSpChanged(_heroEntityHandle.GetEntity<HeroEntity>().data.aliveProperty);
			OnHeroHpChanged(_heroEntityHandle.GetEntity<HeroEntity>().data.aliveProperty);
			RefreshShield();
		}
		RefreshPetRebornIcon();
		if (_petCsEntityHandle != null && _petCsEntityHandle.IsValid())
		{
			OnPetHpChanged();
		}
		SetTime(0f);
		PlaySelectAnim();
		_bInited = true;
	}

	private void StopTimer()
	{
		if (_delayTimerId > 0)
		{
			TimerMgr.instance.Stop(_delayTimerId);
		}
	}

	public override void OnOpen()
	{
		SetTime(0f);
		_timer.AddTimer("CellHeroAvatar", SetTime, 0.1f);
		RegisterListeners();
		RefreshSpActive();
		if (_heroId != 0)
		{
			RefreshShortCut(recreate: true);
		}
		_petChargeRightSkillId = -1;
		_petChargeLeftSkillId = -1;
		_lastLeftProgress = 0f;
		_lastRightProgress = 0f;
		if (AzurWorld.QuickItemMgr.isShowQuickItemBar)
		{
			SetFormationNodeVisible(isVisible: false);
		}
	}

	private void OnList_AddCellWorldBuff(GameObject go, int index, bool isAnim)
	{
		_worldBuffList.Spawn(go, index).SetBuffId(_worldBuffDataList.get_Item(index));
	}

	private void OnList_DeleteCellWorldBuff(GameObject go, int index, bool isAnim)
	{
		_worldBuffList.Despawn(index);
	}

	private void OnDeadChange()
	{
		_moduleHeroHeadEffect.RefreshDead();
		if (_bDead)
		{
			bind.SetColor(Const.color_hero, Color.white);
			bind.SetBool(Const.dead, val: false);
			_bDead = false;
		}
	}

	private void OnShieldChange()
	{
		_shieldDirty = true;
	}

	private void RefreshShield()
	{
		if (_heroEntityHandle != null && _heroEntityHandle.IsValid())
		{
			AliveProperty aliveProperty = _heroEntityHandle.GetEntity<HeroEntity>().data.aliveProperty;
			if (aliveProperty.luaShieldOutputCount > 0)
			{
				UpdateShieldDisplay(aliveProperty.luaShieldOutputHp, aliveProperty.luaMaxHp);
				return;
			}
			if (aliveProperty.luaShieldHitCount > 0)
			{
				UpdateShieldDisplay(aliveProperty.luaShieldHitHp, aliveProperty.luaMaxHp);
				return;
			}
			_goHpShield.ActiveTrans(isActive: false);
			bind.SetFloat(Const.img_hpShield, 1f);
		}
	}

	private void SetTime(float deltaTime)
	{
		if (_heroId != 0 && (_heroEntityHandle == null || !_heroEntityHandle.IsValid()))
		{
			TryRebindHeroEntity();
		}
		if (_heroEntityHandle == null || !_heroEntityHandle.IsValid())
		{
			return;
		}
		RefreshJoinSkillCdFromBackend();
		if (_heroEntityHandle != null && _heroEntityHandle.IsValid())
		{
			AliveProperty aliveProperty = _heroEntityHandle.GetEntity<HeroEntity>().data.aliveProperty;
			if (_heroHpDirty)
			{
				_heroHpDirty = false;
				OnHeroHpChanged(aliveProperty);
			}
			if (_heroSpDirty)
			{
				_heroSpDirty = false;
				OnHeroSpChanged(aliveProperty);
			}
		}
		if (_shieldDirty)
		{
			_shieldDirty = false;
			RefreshShield();
		}
		if (_petHpDirty)
		{
			_petHpDirty = false;
			OnPetHpChanged();
		}
		SetPet(deltaTime);
	}

	private void SetPet(float deltaTime = 0f)
	{
		RefreshPetEntityEvent();
		RefreshPetRebornIcon();
		if (_petCsEntityHandle != null && _petCsEntityHandle.IsValid())
		{
			Lens.Gameplay.Modules.BigWorld.PetData data = _petCsEntityHandle.GetEntity<PetEntity>().data;
			if (data.aliveState == EEntityAliveState.Reborn && !_petRebornDisplayActive)
			{
				_petRebornDisplayProgress = GetPetHpProgress(data);
				_petRebornDisplayActive = true;
				_petRebornDisplayCompleted = false;
			}
			else if (data.aliveState == EEntityAliveState.Alive && _petRebornDisplayActive)
			{
				_petRebornDisplayProgress = 1f;
				_petRebornDisplayActive = false;
				_petRebornDisplayCompleted = true;
			}
			OnPetHpChanged();
			UpdatePetRebornDisplay(data, deltaTime);
			if (!_hasRefreshPetChargeSkillInfo)
			{
				RefreshPetChargeSkillInfo(_petCsEntityHandle.GetEntity<PetEntity>().data);
				RefreshPetSkillCharge(_petGuid, _petCsEntityHandle.GetEntity<PetEntity>().data);
				_hasRefreshPetChargeSkillInfo = true;
			}
		}
		else
		{
			if (_bShowPetCharge)
			{
				bind.SetBool(Const.active_petCharge, val: false);
				_bShowPetCharge = false;
			}
			_petEntityId = -1;
		}
	}

	private void UpdateShieldDisplay(float hp, float maxHp)
	{
		_goHpShield.ActiveTrans(isActive: true);
		if (hp <= maxHp)
		{
			_goFXhpShield.ActiveTrans(isActive: true);
			float num = hp / maxHp;
			num = num * 0.905f + 0.055f;
			num = Mathf.Clamp(num, 0.055f, 0.96f);
			m_ahchor.x = 1f - num;
			_rectHpShield.anchorMax = m_ahchor;
			_rectHpShield.anchorMin = m_ahchor;
			_rectHpShield.anchoredPosition = Vector2.zero;
			bind.SetFloat(Const.img_hpShield, num);
		}
		else
		{
			_goFXhpShield.ActiveTrans(isActive: false);
			bind.SetFloat(Const.img_hpShield, 1f);
		}
	}

	private void RefreshPetChargeSkillInfo(Lens.Gameplay.Modules.BigWorld.PetData petData)
	{
		List<SkillProperty.Skill> skills = petData.skillProperty.skills;
		for (int i = 0; i < skills.Count; i++)
		{
			SkillProperty.Skill skill = skills.get_Item(i);
			Dictionary<int, float> petSkillLogicTag = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skill.id).GetPetSkillLogicTag();
			if (petSkillLogicTag == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, float> item in petSkillLogicTag)
			{
				if (item.Key == 150)
				{
					if (_petChargeRightSkillId > 0 && _petChargeRightSkillId != skill.id)
					{
						_petChargeLeftSkillId = skill.id;
						_petChargeLeftSkillSpMax = (int)item.Value;
					}
					else
					{
						_petChargeRightSkillId = skill.id;
						_petChargeRightSkillSpMax = (int)item.Value;
					}
				}
			}
		}
	}

	private void RefreshPetSkillCharge(ulong petGuid, Lens.Gameplay.Modules.BigWorld.PetData petData)
	{
		if (petGuid == 0)
		{
			if (_bShowPetCharge)
			{
				bind.SetBool(Const.active_petCharge, val: false);
				_bShowPetCharge = false;
			}
			return;
		}
		if (!_hasRefreshPetChargeSkillInfo)
		{
			RefreshPetChargeSkillInfo(petData);
			_hasRefreshPetChargeSkillInfo = true;
		}
		if (_petChargeLeftSkillId <= 0 && _petChargeRightSkillId <= 0)
		{
			if (_bShowPetCharge)
			{
				bind.SetBool(Const.active_petCharge, val: false);
				_bShowPetCharge = false;
			}
			return;
		}
		if (!_bShowPetCharge)
		{
			bind.SetBool(Const.active_petCharge, val: true);
			_bShowPetCharge = true;
		}
		bool flag = _petChargeLeftSkillId > 0;
		if (_bShowLeftPetCharge != flag)
		{
			bind.SetBool(Const.active_petCharge_left, flag);
			_bShowLeftPetCharge = flag;
		}
		if (flag)
		{
			float num = petData.skillProperty.GetSkill(_petChargeLeftSkillId).petResponseSp / (float)_petChargeLeftSkillSpMax;
			bind.SetFloat(Const.fillAmount_petCharge_left, num);
			bind.SetFloat(Const.fillAmount_petCharge_left_1, num);
			bind.SetColor(Const.imgAlpha_petCharge_left_1, new Color(1f, 1f, 1f, num));
			if (num >= 1f)
			{
				_bPlayPetChargeAni = true;
				if (_lastLeftProgress < 1f)
				{
					bind.SetBool(Const.active_petCharge_left_full, val: true);
				}
				_timer.AddTimer("leftChargeTimer", (float deltaTime) =>
				{
					_bPlayPetChargeAni = false;
					CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
					e.intArg = _petChargeLeftSkillId;
					OnPetResponseSpChange(e);
					e.Free();
				}, 0.2f);
			}
			else
			{
				_bPlayPetChargeAni = false;
				if (_timer.FindTimer("leftChargeTimer"))
				{
					_timer.RemoveTimer("leftChargeTimer");
				}
			}
			_lastLeftProgress = num;
		}
		bool flag2 = _petChargeRightSkillId > 0;
		if (_bShowRightPetCharge != flag2)
		{
			bind.SetBool(Const.active_petCharge_right, flag2);
			_bShowRightPetCharge = flag2;
		}
		if (!flag2)
		{
			return;
		}
		float num2 = petData.skillProperty.GetSkill(_petChargeRightSkillId).petResponseSp / (float)_petChargeRightSkillSpMax;
		bind.SetFloat(Const.fillAmount_petCharge_right, num2);
		bind.SetFloat(Const.fillAmount_petCharge_right_1, num2);
		bind.SetColor(Const.imgAlpha_petCharge_right_1, new Color(1f, 1f, 1f, num2));
		if (num2 >= 1f)
		{
			_bPlayPetChargeAni = true;
			if (_lastRightProgress < 1f)
			{
				bind.SetBool(Const.active_petCharge_right_full, val: true);
			}
			_timer.AddTimer("rightChargeTimer", (float deltaTime) =>
			{
				_bPlayPetChargeAni = false;
				CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
				e.intArg = _petChargeRightSkillId;
				OnPetResponseSpChange(e);
				e.Free();
			}, 0.2f);
		}
		else
		{
			_bPlayPetChargeAni = false;
			if (_timer.FindTimer("rightChargeTimer"))
			{
				_timer.RemoveTimer("rightChargeTimer");
			}
		}
		_lastRightProgress = num2;
	}

	public void PlaySelectAnim()
	{
		uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
		ulong mainControl = AzurWorld.formationMgr.GetFormation(curFormationType).mainControl;
		_moduleHeroHeadEffect.SetChoiceEffect(mainControl == _heroId, init: true);
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		ulong num = ((controllingEntity?.GetEntity<HeroEntity>() == null) ? _heroId : controllingEntity.GetEntity<HeroEntity>().data.UUID);
		bind.SetFloat(Const.indexAlpha, (num == _heroId) ? 0.5f : 1f);
		_oldMainId = mainControl;
	}

	private void ShowStartSkillCDEffect()
	{
		_animJoinSkillCD.Play("anim_SwitchHero_btn", 0);
		bind.SetBool(Const.pre_SwitchHero_CD_up, val: false);
		bind.SetBool(Const.pre_SwitchHero_CD_loop, val: false);
		bind.SetBool(Const.pre_SwitchHero_CD_down, val: true);
	}

	private void ShowEndSkillCDEffect()
	{
		_animJoinSkillCD.Play("anim_SwitchHero_btn", 0);
		bind.SetBool(Const.pre_SwitchHero_CD_up, val: true);
		bind.SetBool(Const.pre_SwitchHero_CD_loop, val: true);
		bind.SetBool(Const.pre_SwitchHero_CD_down, val: false);
	}

	private void HideSkillCDEffect()
	{
		_goCdEffect.ActiveTrans(isActive: false);
	}

	public void SetFormationNodeVisible(bool isVisible)
	{
		bind.GetComponent<RectTransform>("formationNode").ActiveTrans(isVisible);
	}

	private void RefreshSkillCd()
	{
		ClearTween();
		ShowStartSkillCDEffect();
		_bShowingJoinSkillCD = true;
		bind.SetFloat(Const.joinSkillCD, 0f);
		_joinSkillCD = 0f;
	}

	private void RefreshJoinSkillCdFromBackend()
	{
		if (_heroId == 0 || _bDead)
		{
			return;
		}
		EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(_index);
		if (heroEntity == null || !heroEntity.IsValid())
		{
			return;
		}
		SkillProperty skillProperty = heroEntity.GetEntity<HeroEntity>().data.skillProperty;
		SkillProperty.Skill skill = skillProperty.GetSkillBySlot(203) ?? skillProperty.GetSkillBySlot(201);
		if (skill == null)
		{
			return;
		}
		_joinOrExitSkill = skill;
		CoolDown coolDown = skill.coolDown;
		float num = MyFloatUtility.GetFloat(coolDown.coolTime);
		float num2 = MyFloatUtility.GetFloat(coolDown.coolDown);
		if (num <= 0f || num2 <= 0f)
		{
			if (_bShowingJoinSkillCD)
			{
				bind.SetFloat(Const.joinSkillCD, 1f);
				_joinSkillCD = 1f;
				ShowEndSkillCDEffect();
				_bShowingJoinSkillCD = false;
			}
			return;
		}
		float num3 = 1f - num / num2;
		if (Mathf.Abs(num3 - _joinSkillCD) > 0.001f)
		{
			bind.SetFloat(Const.joinSkillCD, num3);
			_joinSkillCD = num3;
		}
		if (num3 >= 1f)
		{
			ShowEndSkillCDEffect();
			_bShowingJoinSkillCD = false;
		}
		else if (!_bShowingJoinSkillCD)
		{
			ShowStartSkillCDEffect();
			_bShowingJoinSkillCD = true;
		}
	}

	private void Refresh()
	{
		if (_heroId == 0)
		{
			return;
		}
		_moduleHeroHeadEffect.InitHeroId(_heroId, _index);
		if (AzurWorld.playerMgr.GetPlayerUnit(AzurWorld.playerMgr.myPlayerId) == null)
		{
			return;
		}
		EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(_index);
		if (heroEntity != null && heroEntity != _moduleBattleBuff.AliveEntityHandle)
		{
			_moduleBattleBuff.InitBuff(heroEntity, 5, 5, subBuff: true);
		}
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(_heroId);
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			int num = 0;
			int num2 = 0;
			if (AzurWorld.service.entity.TryGetEntitySyncBlock(_heroId, out var syncBlock))
			{
				num = syncBlock.hp;
				num2 = syncBlock.sp;
			}
			float attValueByHeroGuid = Singleton<AttributeManager>.Instance.GetAttValueByHeroGuid(_heroId, 5);
			bool flag = num <= 0;
			_fillHp = (float)num / attValueByHeroGuid;
			bind.SetFloat(Const.fill_hp, _fillHp);
			_fillSp = (flag ? 0f : (0.05f + 0.95f * (float)num2 / 100f));
			bind.SetFloat(Const.fill_sp, _fillSp);
			CheckSpEffect();
			bind.SetBool(Const.dead, flag);
			_bDead = flag;
			_moduleHeroHeadEffect.RefreshDead();
			bind.SetColor(Const.color_hero, flag ? DeadHeroColor : Color.white);
			if (flag)
			{
				HideSkillCDEffect();
			}
			else
			{
				_goCdEffect.ActiveTrans(isActive: true);
			}
		}
		uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
		int heroPlaceInFormation = AzurWorld.formationMgr.GetHeroPlaceInFormation(curFormationType, AzurWorld.formationMgr.GetUsingTeamIndex(curFormationType), _heroId);
		bind.GetComponent<LTextMeshProUGUI>("txtShorCutDesc").text = (heroPlaceInFormation + 1).ToString();
		RefreshShortCut(recreate: true);
		int configId = hero.configId;
		LPhotoImage component = bind.GetComponent<LPhotoImage>("imgItem");
		if (configId == 199001 || configId == 199002)
		{
			string photoName = LuaShitManager.L_PlayerStore.DoFunc<int, string>("getAvatarTexturePath", 6);
			component.LoadPhoto(photoName);
		}
		else
		{
			component.UnLoadPhoto();
			if (_heroId != AzurWorld.heroMgr.GetDefaultHeroGuid())
			{
				int usingClothingId = AzurWorld.heroMgr.GetUsingClothingId(_heroId, hero.configId);
				bind.SetString(Const.imgPlayer, GameUtil.GetAvatarTexturePath(usingClothingId, 1));
			}
		}
		bind.SetBool(Const.active_pet, _petGuid != 0);
		if (_petGuid != 0)
		{
			PetData pet = StoreManager.GetStore<PetStore>().GetPet(_petGuid);
			if (pet != null)
			{
				TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId);
				int color = (int)pet.color;
				string val = ((color <= 0) ? data.petIcon[0] : data.GetPetIconSp().get_Item(color - 1));
				bind.SetString(Const.imgPet, val);
				EntityHandle petEntity = AzurWorld.playerMgr.myPlayerData.GetPetEntity(_index);
				if (petEntity?.GetEntity<PetEntity>() != null && petEntity.GetEntity<PetEntity>().data != null)
				{
					OnPetHpChanged();
				}
				else
				{
					bind.SetFloat(Const.fill_petHp, 1f);
					_fillPetHp = 1f;
				}
				bind.SetBool(Const.go_trialPet, pet.GetIsTrial());
				RefreshPetAnnoyState(_petGuid, pet.GetPetAbilityLimited());
			}
			else
			{
				if (_petCsEntityHandle != null && _petCsEntityHandle.IsValid())
				{
					PetEntity entity = _petCsEntityHandle.GetEntity<PetEntity>();
					if (entity != null && entity.data != null)
					{
						TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(entity.data.configId);
						if (data2 != null && data2.petIcon != null && data2.petIcon.Length != 0)
						{
							bind.SetString(Const.imgPet, data2.petIcon[0]);
						}
						OnPetHpChanged();
					}
				}
				bind.SetBool(Const.go_trialPet, val: false);
				ResetPetAnnoyState();
			}
		}
		else
		{
			bind.SetBool(Const.go_trialPet, val: false);
			bind.SetString(Const.imgPet, null);
			ResetPetAnnoyState();
		}
		RefreshWorldBuff();
		_hasRefreshPetChargeSkillInfo = false;
		_petChargeRightSkillId = -1;
		_petChargeLeftSkillId = -1;
		bind.SetBool(Const.go_trialHero, hero.GetIsTrialHero());
	}

	private void DoDead()
	{
		if (!_bDead)
		{
			bind.SetFloat(Const.fill_sp, 0f);
			_fillSp = 0f;
			CheckSpEffect();
			bind.SetFloat(Const.fill_hp, 0f);
			_fillHp = 0f;
			bind.SetBool(Const.dead, val: true);
			_bDead = true;
			_moduleHeroHeadEffect.RefreshDead();
			bind.SetColor(Const.color_hero, DeadHeroColor);
			HideSkillCDEffect();
		}
	}

	private void RefreshWorldBuff()
	{
		_worldBuffDataList.Clear();
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer) && !IsDead())
		{
			foreach (KeyValuePair<uint, WordBuffInfo> buffData in AzurWorld.buffMgr.GetBuffDatas())
			{
				TDWorldBuff data = TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetData((int)buffData.Value.buffId);
				if (data != null && data.buffIcon != null && data.buffIcon.Length != 0)
				{
					_worldBuffDataList.Add((int)buffData.Value.buffId);
				}
			}
		}
		_lListWorldBuff.totalCount = _worldBuffDataList.Count;
		_lListWorldBuff.ReloadData(isReload: false, hideOldItemsBeforeReload: false);
	}

	private void OnBattleStartOrExit()
	{
		CheckSpEffect();
	}

	private void CheckSpEffect()
	{
		bool flag = _fillSp >= 1f;
		bool flag2 = BattleManager.IsInBattle(EntityManager.MainPlayer);
		if (_lastMax != flag || _bInBattleState != flag2)
		{
			_lastMax = flag;
			_bInBattleState = flag2;
			bind.SetBool(Const.active_spMax, flag & flag2);
		}
	}

	private void RefreshSpActive()
	{
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(3003);
		bind.SetBool(Const.active_sp, systemIsOpen);
	}

	private void OnSystemUnlockUpdate(ESystemUnlockEvent id, VarList args)
	{
		RefreshSpActive();
	}

	public bool IsDead()
	{
		return _bDead;
	}

	private void ResetAnimNodeShow(bool isPet = false)
	{
		if (isPet)
		{
			bind.SetFloat(Const.alpha_imgHpRed, 1f);
			bind.SetFloat(Const.alpha_imgPetDead, 1f);
			bind.SetFloat(Const.alpha_petChargeRoot, 1f);
			return;
		}
		bind.SetFloat(Const.alpha_bgHp, 1f);
		bind.SetVector3(Const.pos_bgHp, new Vector3(-80.557f, -32f, 0f));
		bind.SetFloat(Const.alpha_bgSp, 1f);
		bind.SetVector3(Const.pos_bgSp, new Vector3(-57.057f, -41f, 0f));
		bind.SetFloat(Const.alpha_nodeBuff, 1f);
		bind.SetVector3(Const.pos_nodeBuff, new Vector3(-51.5f, -8.3f, 0f));
	}

	public void PlayHeroLevelUpFx()
	{
		bool flag = false;
		bind.SetBool(Const.go_heroLevelUp, val: false);
		bind.SetBool(Const.go_heroFavorLevelUp, val: false);
		LuaTable luaTable = LuaShitManager.BattleDataManager.DoFunc<ulong, LuaTable>("getHeroLevelSettleData", _heroId);
		bool num = luaTable != null && luaTable.ContainsKey("levelUp") && luaTable.Get<bool>("levelUp");
		bool flag2 = luaTable != null && luaTable.ContainsKey("favorLevelUp") && luaTable.Get<bool>("favorLevelUp");
		if (num)
		{
			bind.SetBool(Const.go_heroLevelUp, val: true);
			flag = true;
			int lv = AzurWorld.heroMgr.GetHero(_heroId).lv;
			bind.SetString(Const.txt_heroLevel, $"LV. {lv}");
			AudioManager.Play("Play_SFX_System_Summary_CHAR_LevelUp");
			_timer.AddTimerOnce("heroLevelUpVFX_hide", (float deltaTime) =>
			{
				bind.SetBool(Const.go_heroLevelUp, val: false);
				ResetAnimNodeShow();
			}, 3f);
		}
		if (flag2)
		{
			float interval = (flag ? 3 : 0);
			_timer.AddTimerOnce("heroFavorLevelUpVFX_delay", (float deltaTime) =>
			{
				bind.SetBool(Const.go_heroFavorLevelUp, val: true);
				AudioManager.Play("Play_SFX_System_Summary_CHAR_LikelUp");
				int favorabilityLevel = AzurWorld.heroMgr.GetHero(_heroId).favorabilityLevel;
				bind.SetString(Const.txt_heroFavorLevel, $"LV.{favorabilityLevel}");
				_timer.AddTimerOnce("heroFavorLevelUpVFX_show", (float num2) =>
				{
					_timer.AddTimerOnce("heroFavorLevelUpVFX_hide", (float num3) =>
					{
						bind.SetBool(Const.go_heroFavorLevelUp, val: false);
						ResetAnimNodeShow();
					}, 1f);
				}, 1f);
			}, interval);
		}
		LuaShitManager.BattleDataManager.DoAction("clearLevelSettleDataByGuid", 1, _heroId);
	}

	public void PlayPetLevelUpFx()
	{
		bool flag = false;
		bind.SetBool(Const.go_petLevelUp, val: false);
		bind.SetBool(Const.go_petFavorLevelUp, val: false);
		LuaTable luaTable = LuaShitManager.BattleDataManager.DoFunc<ulong, LuaTable>("getPetLevelSettleData", _petGuid);
		bool num = luaTable != null && luaTable.ContainsKey("levelUp") && luaTable.Get<bool>("levelUp");
		bool flag2 = luaTable != null && luaTable.ContainsKey("favorLevelUp") && luaTable.Get<bool>("favorLevelUp");
		if (num)
		{
			bind.SetBool(Const.go_petLevelUp, val: true);
			flag = true;
			int num2 = LuaShitManager.L_PetStore.DoFunc<ulong, LuaTable>("getPetItem", _petGuid).Get<int>("lv");
			bind.SetString(Const.txt_petLevel, $"LV.{num2}");
			_timer.AddTimerOnce("petLevelUpVFX_show", (float deltaTime) =>
			{
				AudioManager.Play("Play_SFX_System_Summary_Qibo_LevelUp");
				_timer.AddTimerOnce("petLevelUpVFX_hide", (float num3) =>
				{
					bind.SetBool(Const.go_petLevelUp, val: false);
					ResetAnimNodeShow(isPet: true);
				}, 1f);
			}, 2f);
		}
		if (flag2)
		{
			float interval = (flag ? 3 : 0);
			_timer.AddTimerOnce("petFavorLevelUpVFX_delay", (float deltaTime) =>
			{
				float interval2 = (_bPlayPetChargeAni ? 1 : 0);
				_timer.AddTimerOnce("petFavorLevelUpVFX_delay2", (float num4) =>
				{
					bind.SetBool(Const.go_petFavorLevelUp, val: true);
					bind.SetBool(Const.active_img_bg, val: false);
					bind.SetBool(Const.active_img_hp_red, val: false);
					AudioManager.Play("Play_SFX_System_Summary_Qibo_LikeUp");
					int num3 = LuaShitManager.L_PetStore.DoFunc<ulong, LuaTable>("getPetItem", _petGuid).Get<int>("favor_lv");
					bind.SetString(Const.txt_petFavorLevel, $"LV.{num3}");
					_timer.AddTimerOnce("petFavorLevelUpVFX_show", (float num5) =>
					{
						_timer.AddTimerOnce("petFavorLevelUpVFX_hide", (float num6) =>
						{
							bind.SetBool(Const.go_petFavorLevelUp, val: false);
							bind.SetBool(Const.active_img_bg, val: true);
							bind.SetBool(Const.active_img_hp_red, val: true);
							ResetAnimNodeShow(isPet: true);
						}, 1f);
					}, 1f);
				}, interval2);
			}, interval);
		}
		LuaShitManager.BattleDataManager.DoAction("clearLevelSettleDataByGuid", 2, _petGuid);
	}

	public ulong GetHeroId()
	{
		return _heroId;
	}

	public ulong GetPetId()
	{
		return _petGuid;
	}

	private void ClearTween()
	{
		if (_cdTween != null)
		{
			_cdTween.Kill();
			_cdTween = null;
		}
	}

	private void OnCastSwitchSkill(BaseEventArgs args)
	{
		CastSkillArgs castSkillArgs = args as CastSkillArgs;
		int castConfigId = castSkillArgs.castConfigId;
		int configId = AzurWorld.heroMgr.GetHero(_heroId).configId;
		if (castConfigId == configId)
		{
			int type = castSkillArgs.type;
			EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(_index);
			if (type == 203)
			{
				_joinOrExitSkill = heroEntity.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(203);
				RefreshSkillCd();
			}
			else
			{
				_joinOrExitSkill = heroEntity.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(201);
				RefreshSkillCd();
			}
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		if (_heroId != 0)
		{
			ulong num = ((AzurWorld.playerMgr.myPlayerData.formationMainControlIndex == _index) ? _heroId : 0);
			if (num == _heroId)
			{
				_moduleHeroHeadEffect.SetChoiceEffect(flag: true);
			}
			else if (_oldMainId == _heroId)
			{
				_moduleHeroHeadEffect.SetChoiceEffect(flag: false);
			}
			if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
			{
				_moduleHeroHeadEffect.DoChangeCdAnim(isInCD: false);
			}
			else if (BattleManager.IsInBattle(EntityManager.MainPlayer) && AzurWorld.UIBattleDataMgr.GetHeroInCD())
			{
				_moduleHeroHeadEffect.DoChangeCdAnim(num != _heroId);
			}
			else
			{
				_moduleHeroHeadEffect.DoChangeCdAnim(isInCD: false);
			}
			bind.SetFloat(Const.indexAlpha, (num == _heroId) ? 0.5f : 1f);
			_oldMainId = num;
			RefreshWorldBuff();
		}
	}

	private void OnPlayStarHealingEffect(ulong heroId)
	{
		if (_heroId == heroId)
		{
			_timer.RemoveTimer("starHealingVFX_hide");
			bind.SetBool(Const.activt_recover, val: false);
			bind.SetBool(Const.activt_recover, val: true);
			_timer.AddTimerOnce("starHealingVFX_hide", (float deltaTime) =>
			{
				bind.SetBool(Const.activt_recover, val: false);
			}, 1.5f);
		}
	}

	private void OnPetResponseSpChange(BaseEventArgs args)
	{
		if (args is PetResponseSpChangeArgs petResponseSpChangeArgs && petResponseSpChangeArgs.castEntityId == _petEntityId && (petResponseSpChangeArgs.skillId == _petChargeLeftSkillId || petResponseSpChangeArgs.skillId == _petChargeRightSkillId) && _heroId != 0)
		{
			EntityHandle petEntity = AzurWorld.playerMgr.myPlayerData.GetPetEntity(_index);
			if (petEntity != null)
			{
				Lens.Gameplay.Modules.BigWorld.PetData data = petEntity.GetEntity<PetEntity>().data;
				RefreshPetSkillCharge(_petGuid, data);
			}
		}
	}

	private void OnRefreshBuff()
	{
		RefreshWorldBuff();
	}

	private void OnRefreshPet(LuaTable petItem)
	{
		if (_petGuid == petItem.Get<ulong>("guid"))
		{
			Refresh();
		}
	}

	private void OnPlayerInfoRefresh(EPlayerEvent id, VarList args)
	{
		if (_petGuid != 0)
		{
			PetData pet = StoreManager.GetStore<PetStore>().GetPet(_petGuid);
			if (pet != null)
			{
				RefreshPetAnnoyState(_petGuid, pet.GetPetAbilityLimited());
			}
			else
			{
				ResetPetAnnoyState();
			}
		}
		else
		{
			ResetPetAnnoyState();
		}
	}

	private void RefreshPetAnnoyState(ulong petGuid, bool isAbilityLimited)
	{
		if (petGuid == 0)
		{
			ResetPetAnnoyState();
			return;
		}
		if (_petAnnoyStateGuid != petGuid)
		{
			_petAnnoyStateGuid = petGuid;
			_hasInitPetAnnoyState = false;
		}
		if (!_hasInitPetAnnoyState)
		{
			_hasInitPetAnnoyState = true;
			_isPetAnnoy = isAbilityLimited;
			if (isAbilityLimited)
			{
				PlayPetAnnoyAnimation("anim_pet_annoy_init");
			}
		}
		else if (_isPetAnnoy != isAbilityLimited)
		{
			_isPetAnnoy = isAbilityLimited;
			if (isAbilityLimited)
			{
				PlayPetAnnoyAnimation("anim_pet_annoy_init");
			}
			else
			{
				PlayPetAnnoyAnimation("anim_pet_annoy_release");
			}
		}
	}

	private void ResetPetAnnoyState()
	{
		_isPetAnnoy = false;
		_hasInitPetAnnoyState = false;
		_petAnnoyStateGuid = 0uL;
	}

	private void PlayPetAnnoyAnimation(string clipName)
	{
		if (!(_animPetAnnoy == null) && !(_animPetAnnoy.GetClip(clipName) == null))
		{
			_animPetAnnoy.Stop();
			_animPetAnnoy.Play(clipName);
		}
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.OnCastSwitchSkill, OnCastSwitchSkill);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		m_starHealingStore.DoStoreListenCallFunc<ulong>("playStarHealingEffect", OnPlayStarHealingEffect);
		m_buffStore.DoStoreListenCallFunc("buffRefresh", OnRefreshBuff);
		ExternalManager.AddEvent(EExternalEventType.PetResponseSpChange, OnPetResponseSpChange);
		m_petStore.DoStoreListenCallFunc<LuaTable>("refreshPet", OnRefreshPet);
		EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.OnEntityBasicInfoUpdate, OnPetBasicInfoUpdate);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnPlayerInfoRefresh);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdate);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.OnBanChange, OnSystemUnlockUpdate);
		LuaShitManager.L_BattleManager.DoMgrAddListenerFunc("battleStart", OnBattleStartOrExit);
		LuaShitManager.L_BattleManager.DoMgrAddListenerFunc("exitBattle", OnBattleStartOrExit);
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.OnCastSwitchSkill, OnCastSwitchSkill);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		m_starHealingStore.DoStoreUnListenCallFunc<ulong>("playStarHealingEffect", OnPlayStarHealingEffect);
		m_buffStore.DoStoreUnListenCallFunc("buffRefresh", OnRefreshBuff);
		ExternalManager.RemoveEvent(EExternalEventType.PetResponseSpChange, OnPetResponseSpChange);
		m_petStore.DoStoreUnListenCallFunc<LuaTable>("refreshPet", OnRefreshPet);
		EventAdapter<EServiceEvent>.instance.Cancel(EServiceEvent.OnEntityBasicInfoUpdate, OnPetBasicInfoUpdate);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnPlayerInfoRefresh);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdate);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.OnBanChange, OnSystemUnlockUpdate);
		LuaShitManager.L_BattleManager.DoMgrRemoveListenerFunc("battleStart", OnBattleStartOrExit);
		LuaShitManager.L_BattleManager.DoMgrRemoveListenerFunc("exitBattle", OnBattleStartOrExit);
	}

	public override void OnHide()
	{
		_timer.RemoveTimer("starHealingVFX_hide");
		bind.SetBool(Const.activt_recover, val: false);
	}

	public override void OnClose()
	{
		_timer.RemoveTimer("starHealingVFX_hide");
		bind.SetBool(Const.activt_recover, val: false);
		RemoveActorEntityEvent();
		ResetPetRebornDisplay();
		StopTimer();
		ResetPetAnnoyState();
		_bInited = false;
		ClearTween();
		RemoveListeners();
		ClearShortKeyFlag();
		_timer.RemoveTimer("CellHeroAvatar");
	}

	private void RefreshShortCut(bool recreate)
	{
		uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
		int heroPlaceInFormation = AzurWorld.formationMgr.GetHeroPlaceInFormation(curFormationType, AzurWorld.formationMgr.GetUsingTeamIndex(curFormationType), _heroId);
		RectTransform component = bind.GetComponent<RectTransform>("rect_partShortKey");
		if ((bool)component)
		{
			string t = "MainSwitchHero" + (heroPlaceInFormation + 1);
			bind.GetComponent<LTextMeshProUGUI>("txtShorCutDesc").SetActive(!InputManager.IsEnableGamePad);
			component.gameObject.SetActive(value: false);
			if (recreate)
			{
				LuaShitManager.ShortCutManager.DoAction("removeShortKeyFlag", (object)this, t, LuaCallMode.Self);
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, t, 5, component.parent.transform as RectTransform, component.localPosition, 1f, LuaCallMode.Self);
			}
			LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)this, t, InputManager.IsEnableGamePad, LuaCallMode.Self);
			if (InputManager.IsEnableGamePad)
			{
				bind.GetComponent<RectTransform>("rect_JoinSkillCD").SetScale(1.7f, 1.7f, 1.7f);
				_goCdEffect.transform.SetScale(1.7f, 1.7f, 1.7f);
			}
			else
			{
				bind.GetComponent<RectTransform>("rect_JoinSkillCD").SetScale(1f, 1f, 1f);
				_goCdEffect.transform.SetScale(1f, 1f, 1f);
			}
		}
	}

	private void ClearShortKeyFlag()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshShortCut(recreate: false);
	}
}

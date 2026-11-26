using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCellHeroHeadEffect : UIModule
{
	private ulong _heroId;

	private int _index;

	private bool _isDoLeave;

	private bool _isDead;

	private Animator _doChangeAnim;

	private Animation _noEnergyTipAnim;

	private int _delayTimerId;

	public override void Created()
	{
		_doChangeAnim = bind.GetComponent<Animator>("doChangeAnim");
		_noEnergyTipAnim = bind.GetComponent<Animation>("noEnergyTipAnim");
	}

	public override void OnOpen()
	{
		RegisterListeners();
		EntityManager.AddOnEntityDeadHandler(OnEntityDead);
		_isDoLeave = false;
		_doChangeAnim.Rebind();
		InitChoice();
	}

	public override void OnShow()
	{
		RefreshSwitchCD();
	}

	public void InitHeroId(ulong heroId, int index)
	{
		_heroId = heroId;
		_index = index;
	}

	public ulong GetHeroId()
	{
		return _heroId;
	}

	public int GetIndex()
	{
		return _index;
	}

	private void RefreshSwitchCD()
	{
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			DoChangeCdAnim(isInCD: false);
			return;
		}
		HeroEntity heroEntity = EntityManager.ControllingEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			bool flag = heroEntity.data.UUID == _heroId;
			bool heroInCD = AzurWorld.UIBattleDataMgr.GetHeroInCD();
			if (!flag && (heroInCD || _isDoLeave))
			{
				DoChangeCdAnim(isInCD: true);
			}
			else
			{
				DoChangeCdAnim(isInCD: false);
			}
		}
	}

	public void DoChangeCdAnim(bool isInCD)
	{
		if (isInCD)
		{
			SetBoolVal("InCD", val: true);
		}
		else
		{
			SetBoolVal("InCD", val: false);
		}
	}

	private void InitChoice()
	{
		_doChangeAnim.Play("Init", 0, 0f);
		_doChangeAnim.Play("Init", 1, 0f);
		string stateName = (_isDead ? "Init_dead" : "Init");
		_doChangeAnim.Play(stateName, 2, 0f);
		_doChangeAnim.Update(0f);
	}

	private void OnEntityDead(EntityHandle deadHeroEntityHandle)
	{
		EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(_index);
		if (heroEntity != null && heroEntity?.GetEntity<AliveEntity>() != null && deadHeroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			_isDead = true;
			if (deadHeroEntityHandle.GetEntity<HeroEntity>().data.entityId == heroEntity.GetEntity<AliveEntity>().data.entityId)
			{
				_doChangeAnim.Play("Init", 0);
				_doChangeAnim.Play("Init", 1);
				_doChangeAnim.Play("Init_dead", 2);
			}
		}
	}

	public void RefreshDead()
	{
		if (_isDead != (parent as CellHeroAvatar).IsDead())
		{
			_isDead = (parent as CellHeroAvatar).IsDead();
			_doChangeAnim.Play(_isDead ? "Init_dead" : "Init", 2);
		}
	}

	private void SetBoolVal(string name, bool val)
	{
		_doChangeAnim.Update(0f);
		_doChangeAnim.SetBool(name, val);
	}

	private void PlayAni(string name, int layer)
	{
		if (!(parent is CellHeroAvatar cellHeroAvatar) || cellHeroAvatar.IsDead())
		{
			InitChoice();
			return;
		}
		_doChangeAnim.Play(name, layer, 0f);
		_doChangeAnim.Update(0f);
	}

	public void SetChoiceEffect(bool flag, bool init = false)
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			return;
		}
		if (flag)
		{
			_doChangeAnim.Play("Init", 0);
			if (BattleManager.IsInBattle(EntityManager.MainPlayer))
			{
				PlayAni("anim_battle_hero_instage", 0);
			}
			else
			{
				PlayAni("anim_battle_hero_instage_outbattle", 0);
			}
		}
		else if (init)
		{
			PlayAni("Init", 0);
		}
		else if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			PlayAni("anim_battle_hero_outstage", 0);
		}
		else
		{
			PlayAni("anim_battle_hero_outstage_outbattle", 0);
		}
	}

	public void PlayMobileHideAnim(bool preIsMain)
	{
		if (preIsMain)
		{
			PlayAni("anim_battle_hero_mobile_onstage", 0);
		}
		else
		{
			PlayAni("anim_battle_hero_mobile_hide", 0);
		}
	}

	public void PlayMobileShowAnim()
	{
		PlayAni("anim_battle_hero_mobile_show", 0);
	}

	private void OnHeroLeave(BaseEventArgs args)
	{
		HeroLeaveEventArgs e = args as HeroLeaveEventArgs;
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer) || _heroId == 0L)
		{
			return;
		}
		EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(_index);
		if (heroEntity != null && e.entityId == heroEntity.GetEntity<HeroEntity>().data.entityId)
		{
			_isDoLeave = e.isLeaveStart;
			if (_isDoLeave)
			{
				SetBoolVal("InCD", val: true);
				return;
			}
			PlayAni("anim_battle_hero_readybackstage", 0);
			RefreshSwitchCD();
		}
	}

	private void OnFormationNoEnergy(ulong heroGuid)
	{
		if (heroGuid == _heroId)
		{
			_noEnergyTipAnim.Stop();
			_noEnergyTipAnim.Play("anim_battle_hero_cannotswitch");
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		PlayAni("Init", 1);
	}

	private void OnBattleHeroWaringLock(EUIBattleDataEvent id, VarList args)
	{
		ulong num = args.GetUlong(0);
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity?.GetEntity<HeroEntity>() != null && num == controllingEntity.GetEntity<HeroEntity>().data.UUID)
		{
			if (AzurWorld.UIBattleDataMgr.GetHeroWarningLock(num) && LuaShitManager.PlayerManager.DoFunc<ulong, bool>("getCanChangeHero", _heroId) && num != _heroId)
			{
				SetBoolVal("CanSwitch", val: true);
			}
			else
			{
				PlayAni("Init", 1);
			}
		}
	}

	private void OnBattleHeroSwitchCD(EUIBattleDataEvent id, VarList args)
	{
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			DoChangeCdAnim(isInCD: false);
		}
		else
		{
			RefreshSwitchCD();
		}
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.HeroLeave, OnHeroLeave);
		LuaShitManager.FormationManager.DoMgrAddListenerFunc<ulong>("formationNoEnergy", OnFormationNoEnergy);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.UIBattleDataMgr.RegisterEvent(EUIBattleDataEvent.BattleHeroWaringLock, OnBattleHeroWaringLock);
		AzurWorld.UIBattleDataMgr.RegisterEvent(EUIBattleDataEvent.BattleHeroSwitchCD, OnBattleHeroSwitchCD);
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.HeroLeave, OnHeroLeave);
		LuaShitManager.FormationManager.DoMgrRemoveListenerFunc<ulong>("formationNoEnergy", OnFormationNoEnergy);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.UIBattleDataMgr.UnregisterEvent(EUIBattleDataEvent.BattleHeroWaringLock, OnBattleHeroWaringLock);
		AzurWorld.UIBattleDataMgr.UnregisterEvent(EUIBattleDataEvent.BattleHeroSwitchCD, OnBattleHeroSwitchCD);
	}

	public override void OnClose()
	{
		RemoveListeners();
		EntityManager.RemoveOnEntityDeadHandler(OnEntityDead);
	}
}

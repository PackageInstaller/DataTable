using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld;

public static class WalkMoveUtility
{
	private const string SWITCH_WALK_MOVE_ACTION = "MainSwitchWalkMove";

	private const string DEFAULT_KEY_SHOW_NAME = "Ctrl";

	private const string WORDS_TO_WALK = "notice_switch_to_walk";

	private const string WORDS_TO_RUN = "notice_switch_to_run";

	private const string WORDS_TO_WALK_PHONE = "notice_switch_to_walk_phone";

	private const string WORDS_TO_RUN_PHONE = "notice_switch_to_run_phone";

	public static void SwitchWalkState(PlayerEntity playerEntity, bool onWalk, bool showFlyMsg = false)
	{
		if (playerEntity != null && !playerEntity.data.replaying)
		{
			if (playerEntity.data.onWalk != onWalk)
			{
				Singleton<RecordInputManager>.Instance.OnWalkSwitch(playerEntity, onWalk);
			}
			playerEntity.Transmit(ETransmitType.CastInput, null);
			if (showFlyMsg)
			{
				ShowSwitchFlyMsg(onWalk);
			}
			ApplyWalkState(playerEntity, onWalk);
		}
	}

	public static void ApplyWalkState(PlayerEntity playerEntity, bool onWalk)
	{
		Entity entity = playerEntity?.data.controllingEntity?.entity;
		if (entity == null)
		{
			return;
		}
		playerEntity.data.SetOnWalk(onWalk);
		onWalk = playerEntity.data.onWalk;
		entity.data.animator.SetBool(AnimParamHash.Walk, onWalk);
		using GroundIKClothConstraintTransmitArgs groundIKClothConstraintTransmitArgs = ClassManager.Get<GroundIKClothConstraintTransmitArgs>();
		groundIKClothConstraintTransmitArgs.active = onWalk;
		entity.Transmit(ETransmitType.GroundIKClothConstraint, groundIKClothConstraintTransmitArgs);
		using HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
		heroSetIKWeightTransmitArgs.weight = (onWalk ? 1 : 0);
		entity.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
	}

	public static void ShowSwitchFlyMsg(bool targetIsWalk)
	{
		string msgStrOrKey;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			string arg = "Ctrl";
			InputAction action = InputManager.GetAction("MainSwitchWalkMove");
			if (action != null)
			{
				arg = InputManager.GetKeyDisplayName(action, 0);
			}
			msgStrOrKey = string.Format(TDWordsTable.GetValue(targetIsWalk ? "notice_switch_to_walk" : "notice_switch_to_run"), arg);
		}
		else
		{
			msgStrOrKey = TDWordsTable.GetValue(targetIsWalk ? "notice_switch_to_walk_phone" : "notice_switch_to_run_phone");
		}
		WorldAdapter.ShowFlyMsg(msgStrOrKey);
	}

	public static bool TrySetupMainControlRunState(EntityHandle movingEntity)
	{
		if (!InputManager.IsEnableGamePad && !AppConfigManager.IsMobilePlatformForInput)
		{
			return false;
		}
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		AliveEntity aliveEntity = playerEntity?.data?.controllingEntity?.entity as AliveEntity;
		AliveEntity aliveEntity2 = movingEntity?.GetEntity<AliveEntity>();
		if (playerEntity == null || aliveEntity == null || aliveEntity2 == null || aliveEntity != aliveEntity2)
		{
			return false;
		}
		if (playerEntity.data.playerWalkMoveLock)
		{
			return false;
		}
		playerEntity.data.SetOnWalk(onWalk: false);
		aliveEntity.data.animator.SetBool(AnimParamHash.Walk, value: false);
		GroundIKClothConstraintTransmitArgs groundIKClothConstraintTransmitArgs = ClassManager.Get<GroundIKClothConstraintTransmitArgs>();
		groundIKClothConstraintTransmitArgs.active = false;
		aliveEntity.Transmit(ETransmitType.GroundIKClothConstraint, groundIKClothConstraintTransmitArgs);
		groundIKClothConstraintTransmitArgs.Free();
		HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
		heroSetIKWeightTransmitArgs.weight = 0f;
		aliveEntity.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
		heroSetIKWeightTransmitArgs.Free();
		return true;
	}
}

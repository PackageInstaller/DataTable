using System;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientTickXlsTriggerSystem : MonoUpdateSystemBase<Game>, IInitializeSystem, ISystem
{
	private EClientInteractAudioTag[] mTagArray;

	public override bool ExecuteInOBMode => false;

	protected override uint ExecuteFrameInterval => 4u;

	public void Initialize()
	{
		if (mTagArray == null)
		{
			mTagArray = (EClientInteractAudioTag[])Enum.GetValues(typeof(EClientInteractAudioTag));
		}
	}

	public ClientTickXlsTriggerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(3).NoneOfTags(4, 17);
	}

	protected override void MonoUpdate(Entity _playerEntity, float _dt)
	{
		World world = GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, _playerEntity);
		if (playerControlRole == null)
		{
			return;
		}
		CombatActorRole combatActor = PawnUtil.GetCombatActor<CombatActorRole>(playerControlRole);
		if (combatActor == null)
		{
			return;
		}
		EClientInteractAudioTag[] array = mTagArray;
		foreach (EClientInteractAudioTag eClientInteractAudioTag in array)
		{
			if (eClientInteractAudioTag != EClientInteractAudioTag.None)
			{
				bool inBoundary = MonoSingleton<TriggerClientManager>.Instance.CheckInAudioTagInteract(world, eClientInteractAudioTag, playerControlRole);
				UpdateRoleInside(world, _playerEntity, playerControlRole, eClientInteractAudioTag, inBoundary);
			}
		}
	}

	private void UpdateRoleInside(World _world, Entity _playerEntity, Entity _roleEntity, EClientInteractAudioTag _tag, bool _inBoundary)
	{
		switch (_tag)
		{
		case EClientInteractAudioTag.InRoom:
			UpdateRoleInside_InRoom(_world, _playerEntity, _roleEntity, _inBoundary);
			break;
		case EClientInteractAudioTag.FiringRangeMonsRoom:
			UpdateRoleInside_FiringMonsRoom(_world, _playerEntity, _roleEntity, _inBoundary);
			break;
		case EClientInteractAudioTag.FiringRangeShootRoom:
			UpdateRoleInside_FiringShootRoom(_world, _playerEntity, _roleEntity, _inBoundary);
			break;
		}
	}

	private void UpdateRoleInside_InRoom(World _world, Entity _playerEntity, Entity _roleEntity, bool _inBoundary)
	{
		if (_inBoundary)
		{
			if (!_playerEntity.HasTag(57))
			{
				_playerEntity.AddTag(57);
				IEntityActor entityActor = _roleEntity.GetEntityActor<IEntityActor>();
				if (entityActor != null && entityActor is IAudioHandler audioHandler)
				{
					GameObject akGameObj = audioHandler.GetAkGameObj();
					AudioManager.Instance.SetSwitch(AudioSetting.inRoomSwitchGroup, AudioSetting.inRoomStateIn, akGameObj);
				}
			}
		}
		else if (_playerEntity.HasTag(57))
		{
			_playerEntity.RemoveTag(57);
			IEntityActor entityActor2 = _roleEntity.GetEntityActor<IEntityActor>();
			if (entityActor2 != null && entityActor2 is IAudioHandler audioHandler2)
			{
				GameObject akGameObj2 = audioHandler2.GetAkGameObj();
				AudioManager.Instance.SetSwitch(AudioSetting.inRoomSwitchGroup, AudioSetting.inRoomStateOut, akGameObj2);
			}
		}
	}

	private void UpdateRoleInside_FiringMonsRoom(World _world, Entity _playerEntity, Entity _roleEntity, bool _inBoundary)
	{
		if (_inBoundary)
		{
			if (!_playerEntity.HasTag(58))
			{
				_playerEntity.AddTag(58);
			}
		}
		else if (_playerEntity.HasTag(58))
		{
			_playerEntity.RemoveTag(58);
		}
	}

	private void UpdateRoleInside_FiringShootRoom(World _world, Entity _playerEntity, Entity _roleEntity, bool _inBoundary)
	{
		if (_inBoundary)
		{
			if (!_playerEntity.HasTag(59))
			{
				_playerEntity.AddTag(59);
			}
		}
		else if (_playerEntity.HasTag(59))
		{
			_playerEntity.RemoveTag(59);
		}
	}
}

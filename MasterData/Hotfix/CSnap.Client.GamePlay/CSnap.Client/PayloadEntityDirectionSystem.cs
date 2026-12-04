using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class PayloadEntityDirectionSystem : MatchPhaseSystemBase, IMonoUpdateSystem, ISystem
{
	private PayloadGameModeComponent mPayloadCom;

	private DirectionGuideService mDirectionGuideService;

	private DirectionGuideDataBase mDirectionGuideData;

	private int mDirectionId_1 = -1;

	private int mDirectionId_2 = -1;

	private void EnsureInit()
	{
		if (mPayloadCom == null)
		{
			World world = GetWorld();
			mPayloadCom = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
			if (mPayloadCom != null)
			{
				mDirectionGuideService = world.GetService<DirectionGuideService>("DirectionGuideService");
				List<int> intArray = GameConfigManager.GetTables(world).TbGameConst.Get(60023).IntArray;
				mDirectionId_1 = intArray.get_Item(0);
				mDirectionId_2 = intArray.get_Item(1);
			}
		}
	}

	public void MonoUpdate(float deltaTime)
	{
		EnsureInit();
		if (mPayloadCom != null)
		{
			RefreshDirectionGuide(GetWorld());
		}
	}

	private void RefreshDirectionGuide(World _world)
	{
		if (mDirectionGuideService != null)
		{
			int directionId = GetDirectionId(_world);
			if (mDirectionGuideData != null && mDirectionGuideData.Id != directionId)
			{
				mDirectionGuideService.RemoveDirectionGuide(_world, EDirectionGuideLevelType.EnemyIndicator, mDirectionGuideData.SourceId);
				mDirectionGuideData = null;
			}
			if (directionId > 0 && mDirectionGuideData == null)
			{
				DirectionGuideSpawnData _spawnData = new DirectionGuideSpawnData
				{
					NavigationId = directionId,
					LevelType = EDirectionGuideLevelType.EnemyIndicator,
					SourceId = mPayloadCom.PayloadEntityId,
					SubSourceId = -1L,
					TargetEntityId = mPayloadCom.PayloadEntityId,
					TargetEventName = "",
					TargetEntityTag = GameTagEnumExtend.MonsterTag,
					TargetShift = Vector3.zero
				};
				mDirectionGuideData = mDirectionGuideService.AddDirectionGuide(_world, ref _spawnData);
			}
		}
	}

	private int GetDirectionId(World _world)
	{
		if (mPayloadCom == null)
		{
			return -1;
		}
		if (!mPayloadCom.CheckBotOpen(_world))
		{
			return mDirectionId_1;
		}
		return mDirectionId_2;
	}
}

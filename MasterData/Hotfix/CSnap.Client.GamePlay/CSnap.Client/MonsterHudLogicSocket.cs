using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Execution;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class MonsterHudLogicSocket : MonsterBaseLogicSocket
{
	public bool HasShownHud;

	public bool HasShownBattleStateHud;

	private bool m_bIsBoss;

	[Header("Boss UI显示距离")]
	private float m_BossHudShowDistance = 30f;

	private const string BodyPartHudName = "HUD_PlaceHp";

	private HashSet<int> BodyPartHudMap;

	private TaskOperationHandle<uint> loadTaskOperationHandle;

	private ExecutorService executorService;

	private Action<TaskOperationHandle<uint>> _spawnHudAction;

	public bool BMeshLoadComplete { get; private set; }

	public MonsterHudLogicSocket()
	{
		_spawnHudAction = StartShowAllHud;
	}

	protected override void OnInit()
	{
		m_bIsBoss = MonsterUtility.IsBossType(Entity);
		executorService = World?.GetService<ExecutorService>("ExecutorService");
	}

	public void OnMeshLoadComplete()
	{
		BMeshLoadComplete = true;
		if (executorService != null)
		{
			loadTaskOperationHandle = executorService.GetExecutor().StartSpawnTaskOperation(0);
			loadTaskOperationHandle.Completed += _spawnHudAction;
		}
	}

	protected void StartShowAllHud(TaskOperationHandle<uint> handle)
	{
		ShowAllHud();
	}

	public void ShowBodyPartHud(EFireColliderHardness hardness, int bodyPartID, string socketName)
	{
		int item = (int)(hardness + bodyPartID);
		if (BodyPartHudMap == null)
		{
			BodyPartHudMap = new HashSet<int>();
		}
		if (BodyPartHudMap.Contains(item))
		{
			return;
		}
		BodyPartHudMap.Add(item);
		bool flag = false;
		EPropertyEnum ePropertyEnum = EPropertyEnum.None;
		EPropertyEnum property = EPropertyEnum.None;
		BodyPartData bodyPartConfig = GameConfigManager.GetIConfigData<BodyPartTableInterface>(World).GetBodyPartConfig(bodyPartID);
		if (bodyPartConfig != null)
		{
			ePropertyEnum = (EPropertyEnum)(7010 + bodyPartConfig.OffsetNum);
			property = (EPropertyEnum)(7030 + bodyPartConfig.OffsetNum);
			flag = bodyPartConfig.IsLeft;
		}
		else
		{
			if (HitTypeMask.TryGetBodyPartStruct(hardness, out var bodyPartStruct))
			{
				ePropertyEnum = bodyPartStruct.HealthProperty;
				property = bodyPartStruct.MaxHealthProperty;
			}
			flag = hardness == EFireColliderHardness.LeftLeg || hardness == EFireColliderHardness.LeftArm;
		}
		if (ePropertyEnum != EPropertyEnum.None)
		{
			uint iD = Entity.ID;
			FAIEPropertyEnumHudInfo arg = new FAIEPropertyEnumHudInfo
			{
				OwnerEntityId = iD,
				HudName = "HUD_PlaceHp",
				SocketName = socketName,
				IsLeft = flag,
				Property1 = ePropertyEnum,
				Property2 = property
			};
			Signals.Get<ShowBodyPartHudSignal>().Dispatch(arg);
		}
	}

	public void CloseBodyPartHud(EFireColliderHardness hardness, int bodyPartID, string socketName)
	{
		int item = (int)(hardness + bodyPartID);
		if (BodyPartHudMap != null && BodyPartHudMap.Contains(item))
		{
			BodyPartHudMap.Remove(item);
			uint iD = Entity.ID;
			if (HitTypeMask.TryGetBodyPartStruct(hardness, out var _))
			{
				Signals.Get<CloseBodyPartHudSignal>().Dispatch(new FAIEPropertyEnumHudInfo
				{
					OwnerEntityId = iD,
					HudName = "HUD_PlaceHp",
					SocketName = socketName
				});
			}
		}
	}

	protected override void OnMonoUpdate(float dt)
	{
		if (!PawnUtil.IsDead(Entity) && m_bIsBoss && !HasShownHud)
		{
			Entity localPlayerEntity = PawnUtil.GetLocalPlayerEntity(World);
			if (localPlayerEntity != null && localPlayerEntity.GetEntityActor<IEntityActor>() is ITransformView transformView && Vector3.Distance(transformView.GetPosition().ToVector3(), monsterEntityActor.GetPosition().ToVector3()) <= m_BossHudShowDistance)
			{
				ShowAllHud();
			}
		}
	}

	public override void OnTakenDamage()
	{
		if (!HasShownHud)
		{
			ShowAllHud();
		}
	}

	public void ShowAllHud()
	{
		if (!HasShownHud)
		{
			HasShownHud = MonoSingleton<UIViewManager>.Instance.ShowAIHud(Entity);
		}
	}

	public void HideAllHud()
	{
		if (executorService != null && HasShownHud)
		{
			executorService.GetExecutor().ReleaseSpawnTaskOperation(loadTaskOperationHandle);
		}
		MonoSingleton<UIViewManager>.Instance.CloseAIHud(Entity);
		FAIHudInfo arg = new FAIHudInfo
		{
			OwnerEntityId = Entity.ID
		};
		if (BodyPartHudMap != null && BodyPartHudMap.Count > 0)
		{
			Signals.Get<ClearBodyPartHudSignal>().Dispatch(arg);
			BodyPartHudMap.Clear();
		}
		HasShownHud = false;
	}

	public void EnableBattleStateHud(bool enable = true)
	{
		if (!MonsterUtility.IsBossType(Entity))
		{
			FAIHudInfo arg = new FAIHudInfo
			{
				OwnerEntityId = Entity.ID
			};
			if (enable)
			{
				Signals.Get<ShowAIBattleStateHudSignal>().Dispatch(arg);
			}
			else
			{
				Signals.Get<CloseAIBattleStateHudSignal>().Dispatch(arg);
			}
			HasShownBattleStateHud = enable;
		}
	}

	public override void OnKilled(BattleKillNotifyKeyMsg msg)
	{
		HideAllHud();
	}

	protected override void OnShutDown()
	{
		BMeshLoadComplete = false;
		HideAllHud();
		executorService = null;
	}
}

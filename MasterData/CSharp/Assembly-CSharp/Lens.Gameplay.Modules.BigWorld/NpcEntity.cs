using System.Threading;
using Azur.Gameplay.Core.Monitor;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class NpcEntity : WorldEntity
{
	public new NpcData data;

	public new NpcHandler handler;

	private const string m_LookatDefault = "lookatDefault";

	public override string className => "NpcEntity";

	public bool IsHeroNpc()
	{
		return EntityUtility.IsHeroNpc(data);
	}

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as NpcData;
		this.handler = handler as NpcHandler;
		base.Ctor(data, handler);
		if (this.data.worldType == EWorldObjectType.NpcKiBo)
		{
			GameRuntimeStats.npcKiboCount++;
		}
		else
		{
			GameRuntimeStats.npcCount++;
		}
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		if (!string.IsNullOrEmpty(data.specialIdleAnim))
		{
			state?.SetTrigger(state.globalData.SpecialIdle);
		}
		InitMoveType();
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(data.GetModePath().GetHashCode(), null, worldData.bornPos, Quaternion.identity, autoActive: false, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		avatarBehaviour.shadowBev.SetCircleShadowEnable(value: true);
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(_token.Value);
		}
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(_token.Value);
		}
		await base.InitCom(_token);
		data.characterControlProperty.IKPropertyInit(_bindHandle);
		data.controlProperty.SetAllowMoveType(ControlProperty.EMoveType.Ground);
		data.controlProperty.SetDefaultMoveType(ControlProperty.EMoveType.Ground);
		data.controlProperty.currentMoveType = data.controlProperty.defaultMoveType;
		switch (data.worldType)
		{
		case EWorldObjectType.Npc:
			data.controlProperty.SetIsRoadFirst(isRoadFirst: true);
			break;
		case EWorldObjectType.GuideNavigator:
			data.controlProperty.SetAllowMoveType(ControlProperty.EMoveType.Air);
			break;
		}
		data.moveProperty.SetCantBePushed(_cantBePushed: true);
		data.moveProperty.SetIgnoreEntityBlock(_ignoreEntityBlock: true);
		BiologyAvatar biologyAvatar = model?.Get<BiologyAvatar>();
		if (biologyAvatar != null)
		{
			biologyAvatar.SetAssetLoadPriority((int)data.LoadPriority);
		}
		InitRVOController();
		InitLookAt();
	}

	public override void SetAnimatorInfo()
	{
		base.SetAnimatorInfo();
		data.animator.SetOverrideTypeId(101);
	}

	public bool IsVATNpc()
	{
		if (worldData.worldMapId != 0)
		{
			return AzurWorld.worldNpcMgr.IsVATNPC(worldData.worldId, worldData.worldMapId);
		}
		return false;
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		if (worldData.worldMapId != 0 && AzurWorld.worldNpcMgr.IsVATNPC(worldData.worldId, worldData.worldMapId))
		{
			SetWorldBaseSystemForNpcEntity(_token);
		}
		else
		{
			SetWorldBaseSystem(_token);
			await AddSystem(ClassManager.Get<DoMoveSystem>(), _token);
		}
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<NpcControlSystem>(), _token);
		await AddSystem(ClassManager.Get<WeaponSystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionProbeSystem>(), _token);
		await AddSystem(ClassManager.Get<NpcLookAtDefaultTargetSystem>(), _token);
		await AddSystem(ClassManager.Get<NpcAlertSystem>(), _token);
		await AddSystem(ClassManager.Get<WorldWaitColliderLoadSystem>(), _token);
		await AddSystem(ClassManager.Get<WorldBindModelSystem>(), _token);
		await AddSystemInit(fsmSystem, _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
	}

	public override void InitMoveType()
	{
		if (data.worldType == EWorldObjectType.NpcKiBo || data.worldType == EWorldObjectType.GuideNavigator || data.worldType == EWorldObjectType.PopperPartySpeedFlower)
		{
			data.aliveProperty.SetBaseAttribute(37, -1f);
			state.SetInteger(state.globalData.CurrentMoveType, (int)data.controlProperty.currentMoveType);
			state.SetBool(state.globalData.CanWaterSurface, data.controlProperty.CanWaterSurface);
			state.SetBool(state.globalData.CanGround, data.controlProperty.CanGround);
			state.SetBool(state.globalData.CanAir, data.controlProperty.CanAir);
			data.animator.SetInteger(AnimParamHash.CurrentMoveType, (int)data.controlProperty.currentMoveType);
			data.animator.SetBool(AnimParamHash.CanWaterSurface, data.controlProperty.CanWaterSurface);
			data.animator.SetBool(AnimParamHash.CanGround, data.controlProperty.CanGround);
			data.animator.SetBool(AnimParamHash.CanAir, data.controlProperty.CanAir);
		}
		RefreshMovementLOD();
	}

	public bool IsIdle()
	{
		return state.GetCurrentStateType() == EFsmStateType.Idle;
	}

	public override void Transmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.ChangeAnimatorUseLod && data.animator != null)
		{
			ChangeAnimatorUseLodArgs changeAnimatorUseLodArgs = args as ChangeAnimatorUseLodArgs;
			data.animator.useLod = changeAnimatorUseLodArgs.useLod;
		}
		base.Transmit(type, args);
	}

	private void InitLookAt()
	{
		if (data.worldType == EWorldObjectType.Npc)
		{
			string expandParam = data.spwanerData.GetExpandParam("lookatDefault");
			int result;
			if (string.IsNullOrEmpty(expandParam))
			{
				data.characterControlProperty.SetBodyWeight(0f);
				data.characterControlProperty.SetHeadWeight(1f);
			}
			else if (int.TryParse(expandParam, out result) && result == 1)
			{
				data.characterControlProperty.SetBodyWeight(0f);
				data.characterControlProperty.SetHeadWeight(1f);
			}
		}
	}

	public override void OnReset()
	{
		if (data.worldType == EWorldObjectType.NpcKiBo)
		{
			GameRuntimeStats.npcKiboCount--;
		}
		else
		{
			GameRuntimeStats.npcCount--;
		}
		base.OnReset();
		data = null;
		state = null;
	}

	protected override string GetEntityTypeName()
	{
		if (data != null && data.worldType == EWorldObjectType.NpcKiBo)
		{
			return "NpcKiBoEntity";
		}
		return base.GetEntityTypeName();
	}
}

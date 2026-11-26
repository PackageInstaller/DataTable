using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.NestCoop;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoAIFriendEntity : AliveEntity
{
	public new KiBoAIFriendData data;

	public override float defaultUpdatePriorityDistance => 20f;

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as KiBoAIFriendData;
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		data.SetCorpseTime(0);
		forceFrameUpdatePriority = EFrameUpdatePriority.High;
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		int modelId = data.unitConfig.model[0].GetHashCode();
		data.SetConfigModelId(modelId);
		model = await ModelManager.Get(modelId, null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		if (model == null)
		{
			MJLog.LogError("模型未加载到，模型ID为：{0}", modelId, ELogModule.Entity);
		}
		data.transform.Initialize(model.gameObject);
		TransformUtility.SetLayerRecursively(model.transform, LayerMask.NameToLayer("Character"));
		useUnityRootMotion = false;
		data.isAvatarController = false;
		model.transform.localPosition = Vector3.zero;
		model.transform.localRotation = Quaternion.identity;
		await base.InitCom(_token);
		InitRVOController();
		data.characterControlProperty.IKPropertyInit(_bindHandle);
	}

	public override void SetAnimatorInfo()
	{
		base.SetAnimatorInfo();
		data.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		data.kiBoAICardProperty.InitAIFriendKiBoCardList(data.UUID);
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSkillSystem(_token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveGraphSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<BNetSyncSystem>(), _token);
		await AddSystem(ClassManager.Get<CharacterControlSystem>(), _token);
		await AddSystem(ClassManager.Get<NormalIKSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<AIControlSystem>(), _token);
		await AddSystem(ClassManager.Get<AIKiBoSummonSystem>(), _token);
		await AddSystem(ClassManager.Get<HeroVoiceSystem>(), _token);
		await AddSystemInit(fsmSystem, _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
		await base.InitSystem(_token);
		AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.Battle, OnBattleStart);
		if (AzurWorld.NestCoopMgr.CurrentPhaseType == ENestCoopPhaseType.Battle)
		{
			ai.StartGraph();
		}
		AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.Result, OnResult);
	}

	private void OnResult(ENestCoopEvent id, VarList args)
	{
		ai.StopGraph();
	}

	private void OnBattleStart(ENestCoopEvent id, VarList args)
	{
		ai.StartGraph();
	}

	public override void HandlePlayerInput()
	{
		if (data.controlProperty.movementDirectionType != EMovementDirectionType.NavAgent)
		{
			return;
		}
		NavMeshAgent navmeshAgent = data.characterControlProperty.navmeshAgent;
		if (navmeshAgent != null && navmeshAgent.InPathing)
		{
			state.globalData.movementDirection = Vector3.forward;
			state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(navmeshAgent.nextPathPoint - transform.position, state.globalData.limitInputPlanar);
		}
		else
		{
			state.globalData.movementDirection = Vector3.zero;
		}
		data.inputVector = new Vector2(state.globalData.movementDirection.x, state.globalData.movementDirection.z);
		Vector3 vector = transform.InverseTransformDirection(state.globalData.movementDirection);
		data.animator.SetFloat(AnimParamHash.InputDir_X, vector.x);
		data.animator.SetFloat(AnimParamHash.InputDir_Y, vector.z);
		if (!data.controlProperty.canMove)
		{
			state.globalData.movementDirection = Vector3.zero;
		}
		data.animator.SetFloat(AnimParamHash.InputDirectionMagnitude, data.inputVector.magnitude);
		data.characterControlProperty.SetMovementDirection(state.globalData.movementDirection);
		data.moveProperty.SetMoveDirection(state.globalData.movementDirection);
		state.SetBool(state.globalData.CanMove, data.controlProperty.canMove);
		if (characterMovement == null)
		{
			return;
		}
		Vector3 movementDirection = data.characterControlProperty.GetMovementDirection();
		if (movementDirection != Vector3.zero)
		{
			state.SetBool(state.globalData.Run, v: true);
			data.animator.SetBool(AnimParamHash.Running, value: true);
		}
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = data.animator.GetCurrentAnimatorStateInfo(0);
		data.animator.SetFloat(AnimParamHash.RunTimeProperty, (float)currentAnimatorStateInfo.normalizedTime);
		float magnitude = data.characterControlProperty.GetMovementDirection().magnitude;
		state.globalData.inputDirEaseX = Mathf.Lerp(state.globalData.inputDirEaseX, vector.x, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * Time.deltaTime));
		state.globalData.inputDirEaseY = Mathf.Lerp(state.globalData.inputDirEaseY, vector.z, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * Time.deltaTime));
		state.globalData.speedRate = Mathf.Lerp(state.globalData.speedRate, magnitude, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * Time.deltaTime));
		state.globalData.fastRunSpeedRate = Mathf.SmoothStep(state.globalData.fastRunSpeedRate, magnitude, data.characterControlProperty.runningSpeedDelta * Time.deltaTime);
		if (state.currentFsmStateType == EFsmStateType.Run || state.currentFsmStateType == EFsmStateType.FastRun)
		{
			state.globalData.rotationAngle = Mathf.Lerp(state.globalData.rotationAngle, state.globalData.targetRotationAngle, data.characterControlProperty.animRotationAngleRate * Time.deltaTime);
		}
		else
		{
			state.globalData.rotationAngle = Mathf.Lerp(state.globalData.rotationAngle, 0f, data.characterControlProperty.animRotationAngleRate * Time.deltaTime);
		}
		if (movementDirection == Vector3.zero)
		{
			if (state.globalData.speedRate <= 0.5f)
			{
				state.SetBool(state.globalData.Run, v: false);
				data.animator.SetBool(AnimParamHash.Running, value: false);
			}
			if (state.globalData.fastRunSpeedRate <= 0.5f)
			{
				state.SetBool(state.globalData.FastRun, v: false);
				data.animator.SetBool(AnimParamHash.FastRunning, value: false);
			}
		}
		state.globalData.slopAngleEase = Mathf.Lerp(state.globalData.slopAngleEase, state.globalData.slopAngle, data.characterControlProperty.slopRotationAngle * Time.deltaTime);
		data.animator.SetFloat(AnimParamHash.SlopAngle, state.globalData.slopAngleEase);
		data.animator.SetFloat(AnimParamHash.RotationRate, Mathf.Clamp(state.globalData.rotationAngle / data.characterControlProperty.animRotationLimitAngle, -1f, 1f));
		data.animator.SetFloat(AnimParamHash.InputDirEase_X, state.globalData.inputDirEaseX);
		data.animator.SetFloat(AnimParamHash.InputDirEase_Y, state.globalData.inputDirEaseY);
		data.animator.SetFloat(AnimParamHash.SpeedRate, Mathf.Abs(state.globalData.speedRate));
		data.moveProperty.OnAnyGround = data.characterControlProperty.IsGrounded();
		state.SetBool(state.globalData.OnGround, data.characterControlProperty.IsGrounded());
		data.animator.SetBool(AnimParamHash.OnGround, data.characterControlProperty.IsGrounded());
		data.animator.SetFloat(AnimParamHash.RunSpeedRate, data.aliveProperty.SpeedReviseRatio);
		state.SetFloat(state.globalData.LastUpVelocity, state.globalData.lastVelocitySpeed);
		data.animator.SetFloat(AnimParamHash.LastUpVelocity, state.globalData.lastVelocitySpeed);
	}

	public override void OnReset()
	{
		GetPlayer()?.GetEntity<PlayerEntity>().RemoveChild(_bindHandle);
		AzurWorld.NestCoopMgr.UnregisterEvent(ENestCoopEvent.Battle, OnBattleStart);
		AzurWorld.NestCoopMgr.UnregisterEvent(ENestCoopEvent.Result, OnResult);
		base.OnReset();
	}
}

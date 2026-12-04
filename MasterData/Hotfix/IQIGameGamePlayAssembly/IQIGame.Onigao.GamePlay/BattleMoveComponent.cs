using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleMoveComponent : TComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAIMove_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleMoveComponent _003C_003E4__this;

		public List<UpdateVector2> path;

		public Action onArrived;

		private CfgBattleAIMove _003CrMoveConfig_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleMoveComponent battleMoveComponent = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter2;
				Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter;
				bool flag;
				switch (num)
				{
				default:
				{
					battleMoveComponent.maxDistance = (long)(-LFloat.one);
					battleMoveComponent.aiPath.Clear();
					for (int i = 0; i < path.Count; i++)
					{
						battleMoveComponent.aiPath.Add(path.get_Item(i).ToLVector().ToVector3XZ());
					}
					if (battleMoveComponent.aiMoveType != 0 && battleMoveComponent.aiPath.Count > 0)
					{
						_003CrMoveConfig_003E5__2 = TableCenter.battleAIMove.Get(battleMoveComponent.aiMoveType);
						int type = _003CrMoveConfig_003E5__2.Type;
						if (type != 0)
						{
							if (type == 1)
							{
								battleMoveComponent.maxSpeed = (float)_003CrMoveConfig_003E5__2.Param.get_Item(1) / 1000f;
								LVector2 forward = path.get_Item(0).ToLVector() - battleMoveComponent.unit.pos;
								battleMoveComponent.unit.forward = forward;
								awaiter2 = battleMoveComponent.unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).SyncPos().GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_018c;
							}
						}
						else
						{
							battleMoveComponent.maxSpeed = battleMoveComponent.normalSpeed;
						}
						goto IL_0291;
					}
					battleMoveComponent.maxSpeed = battleMoveComponent.normalSpeed;
					goto IL_02a6;
				}
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018c;
				case 1:
					try
					{
						if (num != 1)
						{
							awaiter2 = battleMoveComponent._rushTimer.AwaitTimer().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						else
						{
							awaiter2 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter2.GetResult();
					}
					catch (OperationCanceledException)
					{
					}
					finally
					{
						if (num < 0)
						{
							battleMoveComponent.StopRushTimer();
						}
					}
					if (battleMoveComponent.unit == null || battleMoveComponent.unit.disposed)
					{
						result = false;
						break;
					}
					goto IL_0291;
				case 2:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0318;
					}
					IL_0318:
					awaiter.GetResult();
					if (battleMoveComponent.unit == null || battleMoveComponent.unit.disposed)
					{
						battleMoveComponent.onAIArrived = null;
						result = false;
						break;
					}
					goto IL_033f;
					IL_018c:
					awaiter2.GetResult();
					if (battleMoveComponent.unit == null || battleMoveComponent.unit.disposed)
					{
						battleMoveComponent.StopRushTimer();
						result = false;
						break;
					}
					battleMoveComponent.unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent).SetRush(bRush: true);
					battleMoveComponent.StopRushTimer();
					battleMoveComponent._rushTimer = Singleton<TimerManager>.Instance.StartOneTimer((float)_003CrMoveConfig_003E5__2.Param.get_Item(0) / 1000f);
					goto case 1;
					IL_0291:
					_003CrMoveConfig_003E5__2 = null;
					goto IL_02a6;
					IL_02a6:
					battleMoveComponent.onAIArrived = onArrived;
					battleMoveComponent.moveType = EMoveType.AI;
					goto IL_033f;
					IL_033f:
					if (battleMoveComponent.moveType == EMoveType.AI)
					{
						awaiter = UniTask.Yield().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0318;
					}
					flag = battleMoveComponent.moveType == EMoveType.AIArrived;
					if (flag)
					{
						battleMoveComponent.Stop();
						battleMoveComponent.onAIArrived?.Invoke();
					}
					battleMoveComponent.onAIArrived = null;
					result = flag;
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CImpact_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleMoveComponent _003C_003E4__this;

		public LVector2 aspect;

		public LFloat speed;

		public LVector2 targetPos;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleMoveComponent battleMoveComponent = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					battleMoveComponent.unit.forward = aspect;
					battleMoveComponent.maxSpeed = speed.ToFloat();
					battleMoveComponent.moveType = EMoveType.Impact;
					battleMoveComponent.impactTargetPos = targetPos.ToVector3XZ();
					battleMoveComponent.SetSpeedAspect(aspect.ToVector3XZ().normalized);
					goto IL_00db;
				}
				Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00c3;
				IL_00c3:
				awaiter.GetResult();
				if (!battleMoveComponent.unit.disposed)
				{
					goto IL_00db;
				}
				result = false;
				goto end_IL_000e;
				IL_00db:
				if (battleMoveComponent.moveType == EMoveType.Impact)
				{
					awaiter = UniTask.Yield().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00c3;
				}
				bool flag = battleMoveComponent.moveType == EMoveType.ImpactArrived;
				if (flag)
				{
					battleMoveComponent.Stop();
				}
				result = flag;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const float arriveSqrDistance = 0.001f;

	private UnitView unit;

	private bool pause;

	private float realSpeed;

	public float expectedSpeed;

	public Vector3 moveAspect;

	private EMoveType _moveType;

	private Vector3 moveCenter;

	private float maxDistance = (long)(-LFloat.one);

	private List<Vector3> aiPath = new List<Vector3>();

	private Vector3 impactTargetPos;

	private Action onAIArrived;

	private float maxSpeed;

	public int aiMoveType;

	private Vector3 posBeforeTempMove;

	private Quaternion rotBeforeTempMove;

	private uint _rushTimer;

	private BattleSceneEntityView _moveRangeEffect;

	public EMoveType moveType
	{
		get
		{
			return _moveType;
		}
		private set
		{
			if (_moveType == value)
			{
				return;
			}
			EMoveType eMoveType = _moveType;
			_moveType = value;
			if ((eMoveType != EMoveType.AI && eMoveType != EMoveType.Input) || unit.unitType != EUnitType.Hero || unit.teamIndex != 0)
			{
				return;
			}
			foreach (UnitView unit in Singleton<BattleManager>.Instance.ctrl.data.teams.get_Item(0).units)
			{
				unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).HideComboEffect();
			}
		}
	}

	private float normalSpeed
	{
		get
		{
			if (unit.unitType != EUnitType.Hero)
			{
				return 2.5f;
			}
			return 2.5f;
		}
	}

	private BattleSceneEntityView moveRangeEffect
	{
		get
		{
			return _moveRangeEffect;
		}
		set
		{
			if (_moveRangeEffect != null)
			{
				BattleSceneEntityView battleSceneEntityView = _moveRangeEffect;
				_moveRangeEffect = null;
				battleSceneEntityView.Put();
			}
			_moveRangeEffect = value;
		}
	}

	public void SetSpeedAspect(Vector3 speed)
	{
		if (speed == Vector3.zero)
		{
			moveAspect = Vector2.zero;
			expectedSpeed = 0f;
		}
		else
		{
			expectedSpeed = speed.magnitude * maxSpeed;
			moveAspect = speed.normalized;
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		if (pause)
		{
			return;
		}
		base.OnUpdate(deltaTime);
		UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		switch (moveType)
		{
		case EMoveType.Input:
		{
			Vector3 vector5 = moveCenter;
			realSpeed = Mathf.Lerp(realSpeed, expectedSpeed, 0.3f);
			Vector3 vector6 = realSpeed * deltaTime * moveAspect;
			Vector3 vector7 = component.position + vector6 - vector5;
			vector7 = Vector3.ClampMagnitude(vector7, maxDistance);
			vector6 = Vector3.ClampMagnitude(vector5 + vector7, Singleton<BattleManager>.Instance.ctrl.sceneCtrl.mapRadius) - component.position;
			if (moveAspect != Vector3.zero)
			{
				component.transform.rotation = Quaternion.Lerp(component.rotation, Quaternion.LookRotation(moveAspect), 0.3f);
			}
			if (vector6 != Vector3.zero)
			{
				component.characterCtrl.Move(vector6);
				Singleton<BattleManager>.Instance.ctrl.cameraCtrl.CameraOnCharacterMove(component, forceLerp: false);
				unit.GetComponent<CollisionViewComponent>(ETComponentType.CollisionViewComponent)?.SetPos(component.position.ToLVector2XZ());
			}
			break;
		}
		case EMoveType.AI:
			if (aiPath.Count > 0)
			{
				Vector3 vector8 = aiPath.get_Item(0);
				Vector3 position2 = component.position;
				Vector3 vector9 = vector8 - position2;
				realSpeed = Mathf.Lerp(realSpeed, expectedSpeed, 0.3f);
				Vector3 translation = realSpeed * deltaTime * moveAspect;
				if (vector9.x * vector9.x + vector9.z * vector9.z <= translation.sqrMagnitude || Math.Abs(vector9.x) + Math.Abs(vector9.z) <= 0.001f)
				{
					aiPath.RemoveAt(0);
					translation = vector8 - position2;
				}
				else
				{
					vector9.y = 0f;
					SetSpeedAspect(vector9.normalized);
					component.transform.rotation = Quaternion.Lerp(component.rotation, Quaternion.LookRotation(moveAspect), 0.3f);
				}
				component.transform.Translate(translation, Space.World);
				unit.GetComponent<CollisionViewComponent>(ETComponentType.CollisionViewComponent)?.SetPos(component.position.ToLVector2XZ());
				Singleton<BattleManager>.Instance.ctrl.cameraCtrl.CameraOnCharacterMove(component);
			}
			else
			{
				moveType = EMoveType.AIArrived;
			}
			break;
		case EMoveType.Impact:
		{
			bool flag = false;
			Vector3 position = component.position;
			Vector3 vector = impactTargetPos;
			Vector3 vector2 = vector - position;
			realSpeed = Mathf.Lerp(realSpeed, expectedSpeed, 0.3f);
			Vector3 vector3 = realSpeed * deltaTime * moveAspect;
			Vector3 vector4 = position + vector3;
			if (vector2.x * vector2.x + vector2.z * vector2.z <= vector3.sqrMagnitude || (vector4 - vector).sqrMagnitude <= 0.001f)
			{
				vector3 = vector - position;
				flag = true;
			}
			component.transform.Translate(vector3, Space.World);
			unit.GetComponent<CollisionViewComponent>(ETComponentType.CollisionViewComponent)?.SetPos(component.position.ToLVector2XZ());
			Singleton<BattleManager>.Instance.ctrl.cameraCtrl.CameraOnCharacterMove(component);
			if (flag)
			{
				moveType = EMoveType.ImpactArrived;
			}
			break;
		}
		}
		unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent).SetAnimeSpeed(realSpeed / normalSpeed);
	}

	public async UniTask SetInputMove(Vector3 center)
	{
		moveCenter = center;
		AttributeViewComponent component = unit.GetComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent);
		maxDistance = (component.Get(EAttributeType.MoveRange) / LFloat.thousand).ToFloat();
		maxSpeed = normalSpeed;
		moveType = EMoveType.Input;
		BattleSceneEntityView rEntity = (moveRangeEffect = ManagerCenter.Entity.Get(PathConstant.GetBattleCommonPrefabPath("MoveRange"), 5) as BattleSceneEntityView);
		if (await rEntity.Load() != EntityLoadState.Error && moveRangeEffect != null && moveRangeEffect == rEntity)
		{
			moveRangeEffect.transform.position = moveCenter;
			moveRangeEffect.gameObject.GetComponent<ExCircleRegion>().Radius = maxDistance;
		}
	}

	public void OutInput()
	{
		moveRangeEffect = null;
		Stop();
	}

	[AsyncStateMachine(typeof(_003CAIMove_003Ed__30))]
	public UniTask<bool> AIMove(List<UpdateVector2> path, Action onArrived = null)
	{
		_003CAIMove_003Ed__30 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.onArrived = onArrived;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Pause(bool pause)
	{
		this.pause = pause;
	}

	private void StopRushTimer()
	{
		if (_rushTimer != 0)
		{
			uint rushTimer = _rushTimer;
			_rushTimer = 0u;
			rushTimer.StopTimer();
		}
	}

	[AsyncStateMachine(typeof(_003CImpact_003Ed__33))]
	public UniTask<bool> Impact(LVector2 targetPos, LFloat speed, LVector2 aspect)
	{
		_003CImpact_003Ed__33 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.targetPos = targetPos;
		stateMachine.speed = speed;
		stateMachine.aspect = aspect;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void TempMove()
	{
		moveType = EMoveType.TempMove;
		UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		posBeforeTempMove = component.position;
		rotBeforeTempMove = component.rotation;
	}

	public void Stop()
	{
		UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if (moveType == EMoveType.TempMove)
		{
			component.transform.localPosition = posBeforeTempMove;
			component.transform.localRotation = rotBeforeTempMove;
			posBeforeTempMove = Vector3.zero;
			rotBeforeTempMove = Quaternion.identity;
		}
		moveType = EMoveType.None;
		moveAspect = Vector3.zero;
		realSpeed = 0f;
		expectedSpeed = 0f;
	}

	protected override void OnDispose()
	{
		moveRangeEffect = null;
		_moveType = EMoveType.None;
		StopRushTimer();
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
	}
}

using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class InteractStateJump : InteractStateBase
{
	private LevelInteractState _prevStateId;

	private CancellationTokenSource _jumpCancellation;

	private Tween _jumpTween;

	public override LevelInteractState stateId => LevelInteractState.Jump;

	public InteractStateJump(LevelPlayRegionController regionCtrl)
		: base(regionCtrl)
	{
	}

	public override void OnInit()
	{
	}

	public override bool IsNextStateValid(LevelInteractState nextId)
	{
		return true;
	}

	public async UniTaskVoid StartJump(InteractJump jumpData)
	{
		CancelJump();
		if (!active)
		{
			return;
		}
		CancellationTokenSource cancellation = new CancellationTokenSource();
		CancellationToken token = cancellation.Token;
		_jumpCancellation = cancellation;
		try
		{
			LevelCharacterEntity character = regionCtrl.entityCtrl.GetMainCharacter();
			Quaternion quaternion = GameMathUtil.IntEuler2Quaternion(jumpData.ledgeEntity.dirEuler);
			Vector3 vector = LevelMathUtil.MoveInDirection(character.GetRecastVec3Pos(), quaternion, GameMathUtil.LogicValue2Float(jumpData.jumpDistance));
			Vector3 airPosition = vector;
			Vector3 navMeshPos = jumpData.endPos;
			jumpData.endPos = default;
			if (GameScenePlayUtil.TryGroundRaycast(navMeshPos.x, navMeshPos.y, navMeshPos.z, out var hitInfo))
			{
				navMeshPos = new Vector3(navMeshPos.x, hitInfo.point.y, navMeshPos.z);
			}
			float logicHeight = navMeshPos.y - airPosition.y;
			bool rotationCompleted = false;
			_jumpTween = character.transform.DORotateQuaternionSpeedBase(quaternion, 180f).SetLink(character.gameObject).SetRecyclable(recyclable: false)
				.OnComplete(() =>
				{
					rotationCompleted = true;
				});
			_jumpTween = _jumpTween.OnKill(() =>
			{
				if (_jumpCancellation == cancellation)
				{
					_jumpTween = null;
				}
			});
			UniTask uniTask = _jumpTween.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
			UniTask<JumpConfigAsset> task = regionCtrl.playerCharacterCtrl.GetJumpConfig().AttachExternalCancellation(token);
			JumpConfigAsset item = (await UniTask.WhenAll(uniTask.AsAsyncUnitUniTask(), task)).Item2;
			if (!active || _jumpCancellation != cancellation || token.IsCancellationRequested || !rotationCompleted)
			{
				return;
			}
			_jumpTween = null;
			if (item == null)
			{
				LogGame.LogError("JumpConfigAsset is null");
				character.transform.position = navMeshPos;
				character.UpdatePosToData(navMeshPos);
				ChangeState(_prevStateId);
				return;
			}
			airPosition.y += item.jumpHeightOffset;
			float num = (Mathf.Abs(logicHeight) + item.jumpHeightOffset) / item.jumpFallSpeed;
			float atPosition = item.jumpStartCrossTime + item.jumpToHightTime + num * item.switchEndProgress;
			float interval = Mathf.Max(item.jumpEndTime - num * (1f - item.switchEndProgress), 0f);
			character.GetAnimationComponent().PlayJumpStartTrigger();
			if (!active || _jumpCancellation != cancellation || token.IsCancellationRequested)
			{
				return;
			}
			bool jumpCompleted = false;
			_jumpTween = DOTween.Sequence().SetLink(character.gameObject).SetTarget((Transform)character.transform)
				.AppendInterval(item.jumpStartCrossTime)
				.Append(character.transform.DOMove(airPosition, item.jumpToHightTime).SetEase(item.jumpToHeightCurve))
				.Append(character.transform.DOMove(navMeshPos, num).SetEase(item.jumpFallCurve))
				.InsertCallback(atPosition, () =>
				{
					if (active && _jumpCancellation == cancellation && !token.IsCancellationRequested)
					{
						character.GetAnimationComponent().TriggerJumpEnd();
					}
				})
				.AppendInterval(interval)
				.SetRecyclable(recyclable: false)
				.OnComplete(() =>
				{
					jumpCompleted = true;
				});
			_jumpTween = _jumpTween.OnKill(() =>
			{
				if (_jumpCancellation == cancellation)
				{
					_jumpTween = null;
				}
			});
			await _jumpTween.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
			if (active && _jumpCancellation == cancellation && !token.IsCancellationRequested && jumpCompleted)
			{
				_jumpTween = null;
				character.UpdatePosToData(navMeshPos);
				ChangeState(_prevStateId);
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
		finally
		{
			if (_jumpCancellation == cancellation)
			{
				CancelJump();
			}
		}
	}

	private void CancelJump()
	{
		CancellationTokenSource jumpCancellation = _jumpCancellation;
		Tween jumpTween = _jumpTween;
		_jumpCancellation = null;
		_jumpTween = null;
		try
		{
			jumpCancellation?.Cancel();
		}
		finally
		{
			jumpTween?.Kill();
			jumpCancellation?.Dispose();
		}
	}

	public override void OnEnter(LevelInteractState prevStateId)
	{
		_prevStateId = prevStateId;
		fsm.TryGetState(LevelInteractState.Operational, out InteractStateOperational result);
		StartJump(result.interactJump).Forget();
	}

	public override void OnExit()
	{
		CancelJump();
	}

	public override void Dispose()
	{
		CancelJump();
	}
}

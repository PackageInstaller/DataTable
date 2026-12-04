using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class TEntityViewController : TModuleController
{
	private struct BubbleRequest
	{
		public ulong id;

		public Quaternion? originalRotation;
	}

	protected HashSet<EntityUIViewComponent> _stopMoveView = new HashSet<EntityUIViewComponent>();

	protected HashSet<TViewEntity> _awaitViewList = new HashSet<TViewEntity>();

	private readonly Dictionary<TViewEntity, BubbleRequest> _bubbleRequests = new Dictionary<TViewEntity, BubbleRequest>();

	private ulong _nextBubbleRequestId;

	protected Action<TEntity> actionOnEntityReleased;

	protected abstract TViewEntity playerAvatarEntity { get; }

	protected virtual void OnBubbleStarted(TViewEntity entity, CfgEntityBubbleGroup config, ulong bubbleId)
	{
	}

	protected virtual void OnBubbleEnded(TViewEntity entity, ulong bubbleId, bool isDisposing)
	{
	}

	protected override void OnModuleGameplayInit()
	{
		actionOnEntityReleased = OnEntityReleased;
	}

	protected override void OnSceneLoaded()
	{
	}

	public void AddStopMoveView(EntityUIViewComponent viewCom)
	{
		_stopMoveView.Add(viewCom);
		MsgDispatcher.Broadcast(MsgEventType.EntityEnterStateBubble);
	}

	public void RemoveStopMoveView(EntityUIViewComponent viewCom)
	{
		if (_stopMoveView.Remove(viewCom) && _stopMoveView.Count == 0)
		{
			MsgDispatcher.Broadcast(MsgEventType.EntityExitStateBubble);
		}
	}

	public bool AddAwaitView(TViewEntity entity)
	{
		if (_awaitViewList.Add(entity))
		{
			entity.onDisposeEvent += actionOnEntityReleased;
			return true;
		}
		return false;
	}

	public bool RemoveAwaitView(TViewEntity entity)
	{
		if (_bubbleRequests.ContainsKey(entity))
		{
			return false;
		}
		if (_awaitViewList.Remove(entity))
		{
			entity.onDisposeEvent -= actionOnEntityReleased;
			return true;
		}
		return false;
	}

	private void OnEntityReleased(TEntity entity)
	{
		_bubbleRequests.TryGetValue((TViewEntity)entity, out var value);
		_bubbleRequests.Remove((TViewEntity)entity);
		if (value.id != 0L)
		{
			OnBubbleEnded((TViewEntity)entity, value.id, isDisposing: true);
		}
		entity.GetComponent<EntityMoveComponent>(ETComponentType.EntityMove)?.CancelBubbleRotation();
		entity.GetComponent<EntityAnimationComponent>(ETComponentType.EntityAnimation)?.EndBubbleAnimation(restoreDefault: false);
		RemoveAwaitView((TViewEntity)entity);
		EntityUIViewComponent component = entity.GetComponent<EntityUIViewComponent>(ETComponentType.EntityUIView);
		RemoveStopMoveView(component);
		component?.HideAllAwaitView();
	}

	private bool IsCurrentBubble(TViewEntity entity, BubbleRequest request)
	{
		if (_bubbleRequests.TryGetValue(entity, out var value))
		{
			return value.id == request.id;
		}
		return false;
	}

	private void UpdateBubbleRequest(TViewEntity entity, BubbleRequest request)
	{
		if (IsCurrentBubble(entity, request))
		{
			_bubbleRequests.set_Item(entity, request);
		}
	}

	private void RestoreBubbleRotation(TViewEntity entity, Quaternion? originalRotation)
	{
		if (originalRotation.HasValue && entity.transform != null && !entity.transform.isValueNull)
		{
			EntityMoveComponent component = entity.GetComponent<EntityMoveComponent>(ETComponentType.EntityMove);
			component?.StopLookAtEntity();
			component?.Rotate2(originalRotation.Value);
		}
	}

	public async UniTaskVoid StartEntityBubble(TViewEntity entity, int bubbleGroupId, List<int> validBubbleIds)
	{
		if (entity == null || entity.transform == null || entity.transform.isValueNull)
		{
			return;
		}
		EntityUIViewComponent view = entity.GetComponent<EntityUIViewComponent>(ETComponentType.EntityUIView);
		if (view == null)
		{
			return;
		}
		CfgEntityBubbleGroup bubblueGroupCfg = TableCenter.entityBubbleGroup.Get(bubbleGroupId);
		if (bubblueGroupCfg == null || validBubbleIds.Count <= 0)
		{
			LogGame.LogError("bubble group is null or bubbleId List is null :" + bubbleGroupId);
			return;
		}
		int index = UnityEngine.Random.Range(0, validBubbleIds.Count);
		int key = validBubbleIds.get_Item(index);
		CfgEntityBubble cfgEntityBubble = TableCenter.entityBubble.Get(key);
		if (cfgEntityBubble == null)
		{
			return;
		}
		bool flag = _bubbleRequests.TryGetValue(entity, out var value);
		BubbleRequest request = new BubbleRequest
		{
			id = ++_nextBubbleRequestId,
			originalRotation = value.originalRotation
		};
		_bubbleRequests.set_Item(entity, request);
		AddAwaitView(entity);
		EntityMoveComponent moveComponent = entity.GetComponent<EntityMoveComponent>(ETComponentType.EntityMove);
		EntityAnimationComponent animComponent = entity.GetComponent<EntityAnimationComponent>(ETComponentType.EntityAnimation);
		try
		{
			moveComponent?.CancelBubbleRotation();
			OnBubbleStarted(entity, bubblueGroupCfg, request.id);
			if (!entity.isPlayerAvatarEntity)
			{
				animComponent?.BeginBubbleAnimation(bubblueGroupCfg.IsItFaceTo || bubblueGroupCfg.IsItNPCImmovable);
			}
			if (flag)
			{
				OnBubbleEnded(entity, value.id, isDisposing: false);
			}
			if (bubblueGroupCfg.IsItFaceTo && moveComponent != null)
			{
				ref Quaternion? originalRotation = ref request.originalRotation;
				originalRotation.GetValueOrDefault();
				if (!originalRotation.HasValue)
				{
					Quaternion rotation = entity.transform.rotation;
					originalRotation = rotation;
				}
				UpdateBubbleRequest(entity, request);
				moveComponent.StartLookAtTarget(playerAvatarEntity);
			}
			else if (flag)
			{
				moveComponent?.StopLookAtEntity();
			}
			if (bubblueGroupCfg.IsItImmovable)
			{
				AddStopMoveView(view);
			}
			else
			{
				RemoveStopMoveView(view);
			}
			bool flag2 = await view.ShowHeadDialogByBubble(cfgEntityBubble.Id);
			if (!IsCurrentBubble(entity, request))
			{
				return;
			}
			RemoveStopMoveView(view);
			if (!request.originalRotation.HasValue || moveComponent == null)
			{
				return;
			}
			moveComponent.StopLookAtEntity();
			if (flag2)
			{
				float duration = Mathf.Max(0.2f, bubblueGroupCfg.FaceBackDuration.MillisecToSec());
				await moveComponent.RotateAfterBubble(request.originalRotation.Value, duration, entity.isPlayerAvatarEntity);
				if (IsCurrentBubble(entity, request))
				{
					request.originalRotation = null;
					UpdateBubbleRequest(entity, request);
				}
			}
		}
		finally
		{
			if (IsCurrentBubble(entity, request))
			{
				_bubbleRequests.Remove(entity);
				RestoreBubbleRotation(entity, request.originalRotation);
				RemoveStopMoveView(view);
				if (!view.hasAlertView)
				{
					RemoveAwaitView(entity);
				}
				animComponent?.EndBubbleAnimation(restoreDefault: true);
				OnBubbleEnded(entity, request.id, isDisposing: false);
			}
		}
	}

	public UniTask ShowDependentUI()
	{
		return ManagerCenter.UI.ShowWindowAsync<UILightDialog>();
	}

	public void HideTweenView()
	{
		ClearAwaitViews(resetAnimation: true);
		ManagerCenter.UI.CloseWindow<UILightDialog>();
	}

	private void ClearAwaitViews(bool resetAnimation)
	{
		List<(TViewEntity, BubbleRequest)> list = ListPool<(TViewEntity, BubbleRequest)>.Get();
		foreach (TViewEntity awaitView in _awaitViewList)
		{
			_bubbleRequests.TryGetValue(awaitView, out var value);
			list.Add((awaitView, value));
		}
		try
		{
			foreach (var item4 in list)
			{
				TViewEntity item = item4.Item1;
				_bubbleRequests.Remove(item);
				RemoveAwaitView(item);
			}
			foreach (var item5 in list)
			{
				TViewEntity item2 = item5.Item1;
				BubbleRequest item3 = item5.Item2;
				EntityMoveComponent component = item2.GetComponent<EntityMoveComponent>(ETComponentType.EntityMove);
				component?.CancelBubbleRotation();
				component?.StopLookAtEntity();
				RestoreBubbleRotation(item2, item3.originalRotation);
				EntityUIViewComponent component2 = item2.GetComponent<EntityUIViewComponent>(ETComponentType.EntityUIView);
				RemoveStopMoveView(component2);
				component2?.HideAllAwaitView();
				item2.GetComponent<EntityAnimationComponent>(ETComponentType.EntityAnimation)?.EndBubbleAnimation(resetAnimation);
				if (item3.id != 0L)
				{
					OnBubbleEnded(item2, item3.id, !resetAnimation);
				}
			}
		}
		finally
		{
			ListPool<(TViewEntity, BubbleRequest)>.Put(list);
		}
	}

	protected override void OnDispose()
	{
		ClearAwaitViews(resetAnimation: false);
		actionOnEntityReleased = null;
	}
}

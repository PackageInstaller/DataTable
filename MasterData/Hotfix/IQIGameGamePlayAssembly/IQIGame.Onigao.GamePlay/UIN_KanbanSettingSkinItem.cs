using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_KanbanSettingSkinItem : UIBaseNode
{
	protected class UIB_UIN_KanbanSettingSkinItem
	{
		public GameObject commonSkinItem { get; protected set; }

		public GameObject select_Add_Mode { get; protected set; }

		public GameObject select_Delete_Mode { get; protected set; }

		public Animation kanbanSettingSkinItemAni { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonSkinItem", out var value);
			commonSkinItem = value;
			__binding.TryGetVariableValue<GameObject>("select_Add_Mode", out var value2);
			select_Add_Mode = value2;
			__binding.TryGetVariableValue<GameObject>("select_Delete_Mode", out var value3);
			select_Delete_Mode = value3;
			__binding.TryGetVariableValue<Animation>("kanbanSettingSkinItemAni", out var value4);
			kanbanSettingSkinItemAni = value4;
		}
	}

	private UIN_CommonSkinItem _skinItem;

	private CancellationTokenSource _animationDelayCancellation;

	protected UIB_UIN_KanbanSettingSkinItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_KanbanSettingSkinItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_skinItem = InitChildNode<UIN_CommonSkinItem>(ui.commonSkinItem, showFollowParent: true);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		CancelAnimationDelay();
		ResetAnimation();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		CancelAnimationDelay();
	}

	public void Show(SkinData skin, KanbanOperationType showType)
	{
		Show();
		CancelAnimationDelay();
		_skinItem.Refresh(skin.cid);
		ui.select_Add_Mode.SetActive(showType == KanbanOperationType.AddKanBanMode);
		ui.select_Delete_Mode.SetActive(showType == KanbanOperationType.DeleteKanBanMode);
		ResetAnimation();
		_skinItem.PlayInAnimation();
		if (showType == KanbanOperationType.DeleteKanBanMode)
		{
			PlayDeleteAnimationWithRandomDelay().Forget();
		}
	}

	private void ResetAnimation()
	{
		ui.kanbanSettingSkinItemAni.Stop();
		ui.kanbanSettingSkinItemAni.Rewind();
	}

	private void CancelAnimationDelay()
	{
		CancellationTokenSource animationDelayCancellation = _animationDelayCancellation;
		_animationDelayCancellation = null;
		animationDelayCancellation?.Cancel();
	}

	private async UniTaskVoid PlayDeleteAnimationWithRandomDelay()
	{
		CancellationTokenSource cancellation = (_animationDelayCancellation = new CancellationTokenSource());
		try
		{
			await UniTask.Delay(TimeSpan.FromSeconds(UnityEngine.Random.Range(0f, APIUIPlayerProfileSetting.MaxDelayTime)), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellation.Token);
			if (_animationDelayCancellation == cancellation && isActive)
			{
				ui.kanbanSettingSkinItemAni.Play();
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (_animationDelayCancellation == cancellation)
			{
				_animationDelayCancellation = null;
			}
			cancellation.Dispose();
		}
	}
}

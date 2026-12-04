using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class Spine : UniAnim
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public Spine _003C_003E4__this;

		public string path;

		public Transform parent;

		private int _003CnOldID_003E5__2;

		private int _003CloadTargetFormId_003E5__3;

		private SpineEntity _003CrPrefabEntity_003E5__4;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			Spine spine = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					_003CnOldID_003E5__2 = spine.guid;
					_003CloadTargetFormId_003E5__3 = spine.formId;
					_003CrPrefabEntity_003E5__4 = ManagerCenter.Entity.Get(path, 15) as SpineEntity;
					spine.entity = _003CrPrefabEntity_003E5__4;
					awaiter = _003CrPrefabEntity_003E5__4.Load().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (awaiter.GetResult() == EntityLoadState.Error)
				{
					result = false;
				}
				else if (spine.formId != _003CloadTargetFormId_003E5__3)
				{
					result = false;
				}
				else if (spine.entity == null || _003CnOldID_003E5__2 != spine.guid)
				{
					result = false;
				}
				else
				{
					spine.gameObject = _003CrPrefabEntity_003E5__4.gameObject;
					_003CrPrefabEntity_003E5__4 = null;
					spine.RecordRendererEnabledStates();
					if ((bool)parent)
					{
						spine.gameObject.transform.SetParent(parent);
						spine.gameObject.transform.localPosition = Vector3.zero;
						spine.gameObject.transform.localScale = Vector3.one;
					}
					SkeletonGraphic component = spine.gameObject.GetComponent<SkeletonGraphic>();
					if ((bool)component)
					{
						spine._type = ESpineType.UI;
						spine.graphic = component;
					}
					else
					{
						SkeletonAnimation component2 = spine.gameObject.GetComponent<SkeletonAnimation>();
						if ((bool)component2)
						{
							spine._type = ESpineType.Animation;
							spine._animation = component2;
						}
					}
					spine.SetController(spine.gameObject.GetComponent<SpineBehaviorController>());
					if (!spine._controller)
					{
						LogGame.LogError("Spine控制器缺失：" + path);
						result = false;
					}
					else
					{
						spine.touchRegions = spine._controller?.touchRegions ?? UniAnim.s_emptyTouchRegions;
						spine.textBG = spine._controller.textBG;
						spine.text = spine._controller.text;
						spine.bgTrans = spine._controller.bgTrans;
						RectTransform dragTrans = spine.dragTrans;
						if (!dragTrans)
						{
							LogGame.LogError("Spine拖拽根节点缺失：" + path);
							result = false;
						}
						else
						{
							dragTrans.anchoredPosition = spine._cachedAnchoredPos;
							dragTrans.localScale = Vector3.one * spine.scale;
							spine.OnLoadComplete();
							result = true;
						}
					}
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

	private ESpineType _type;

	private SkeletonAnimation _animation;

	private AutoResetUniTaskCompletionSource _animationTask;

	[ClassPoolCheckIgnore]
	private ulong _animationVersion;

	private SpineEntity _entity;

	public SkeletonGraphic graphic { get; private set; }

	private SpineEntity entity
	{
		get
		{
			return _entity;
		}
		set
		{
			if (_entity != null)
			{
				SpineEntity spineEntity = _entity;
				_entity = null;
				ManagerCenter.Entity.HideEntity(spineEntity);
			}
			_entity = value;
		}
	}

	protected override RectTransform dragTrans => _controller.dragRoot;

	[AsyncStateMachine(typeof(_003CLoad_003Ed__14))]
	public override UniTask<bool> Load(string path, Transform parent, string layerName, int orderLayer)
	{
		_003CLoad_003Ed__14 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.parent = parent;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public override void PlayAnimation(string animationName, bool loop)
	{
		switch (_type)
		{
		case ESpineType.Animation:
			_animation.AnimationState.SetAnimation(0, animationName, loop);
			break;
		case ESpineType.UI:
			graphic.AnimationState.SetAnimation(0, animationName, loop);
			break;
		}
	}

	public override async UniTask PlayAnimationAsync(string animationName, CancellationToken cancel = default(CancellationToken))
	{
		cancel.ThrowIfCancellationRequested();
		if (_isResetting)
		{
			return;
		}
		ulong version = ++_animationVersion;
		AutoResetUniTaskCompletionSource animationTask = _animationTask;
		_animationTask = null;
		animationTask?.TrySetCanceled();
		if (version != _animationVersion)
		{
			throw new OperationCanceledException();
		}
		global::Spine.AnimationState animationState = _type switch
		{
			ESpineType.Animation => _animation?.AnimationState, 
			ESpineType.UI => graphic?.AnimationState, 
			_ => null, 
		};
		if (animationState == null)
		{
			LogGame.LogError("Spine动画状态获取失败：" + animationName);
			return;
		}
		TrackEntry rTrackEntry = animationState.SetAnimation(0, animationName, loop: false);
		cancel.ThrowIfCancellationRequested();
		if (version != _animationVersion || animationState.GetCurrent(0) != rTrackEntry)
		{
			throw new OperationCanceledException();
		}
		if (rTrackEntry == null)
		{
			LogGame.LogError("Spine动画不存在：" + animationName);
			return;
		}
		AutoResetUniTaskCompletionSource rTask = AutoResetUniTaskCompletionSource.Create();
		UniTask task = rTask.Task;
		_animationTask = rTask;
		CancellationTokenRegistration rRegistration = default;
		global::Spine.AnimationState.TrackEntryDelegate rAction = (TrackEntry x) =>
		{
			if (x == rTrackEntry && version == _animationVersion && _animationTask == rTask)
			{
				_animationTask = null;
				rTask.TrySetResult();
			}
		};
		global::Spine.AnimationState.TrackEntryDelegate rInterrupted = (TrackEntry x) =>
		{
			if (x == rTrackEntry && version == _animationVersion && _animationTask == rTask)
			{
				CancelAnimation();
			}
		};
		animationState.Complete += rAction;
		animationState.Interrupt += rInterrupted;
		animationState.End += rInterrupted;
		try
		{
			rRegistration = cancel.Register(() =>
			{
				if (version == _animationVersion && _animationTask == rTask)
				{
					CancelAnimation();
				}
			});
			await task;
		}
		finally
		{
			rRegistration.Dispose();
			animationState.Complete -= rAction;
			animationState.Interrupt -= rInterrupted;
			animationState.End -= rInterrupted;
			if (version == _animationVersion && _animationTask == rTask)
			{
				_animationTask = null;
			}
		}
	}

	protected override async UniTask PlayActionSequence(CfgUniAnimAction actionConfig, CancellationToken token)
	{
		List<UniTask> rTaskList = ListPool<UniTask>.Get();
		try
		{
			int nLen = actionConfig.Action.Count;
			for (int i = 0; i < nLen; i++)
			{
				token.ThrowIfCancellationRequested();
				string text = actionConfig.Action.get_Item(i);
				if (actionConfig.CVId.Count > i && actionConfig.CVId.get_Item(i) > 0)
				{
					CfgCV cfgCV = TableCenter.cv.Get(actionConfig.CVId.get_Item(i));
					if ((bool)textBG && (bool)base.text && !string.IsNullOrEmpty(cfgCV.Text) && textBGSwitch)
					{
						textBG.SetActive(value: true);
						base.text.text = cfgCV.Text;
					}
					if (cfgCV.AudioID != 0)
					{
						rTaskList.Add(PlayAudio(cfgCV.AudioID));
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					rTaskList.Add(PlayAnimationAsync(text, token));
				}
				if (actionConfig.WaitType.Count <= i || actionConfig.WaitType.get_Item(i) != 1)
				{
					await UniTask.WhenAll(rTaskList).AttachExternalCancellation(token);
				}
				else
				{
					await UniTask.WhenAny(rTaskList).AttachExternalCancellation(token);
				}
				token.ThrowIfCancellationRequested();
				rTaskList.Clear();
			}
		}
		finally
		{
			ListPool<UniTask>.Put(rTaskList);
		}
	}

	protected override void PlayIdle()
	{
		string animationName = ((!string.IsNullOrEmpty(formConfig?.Idle)) ? formConfig.Idle : "Idle");
		PlayAnimation(animationName, loop: true);
	}

	protected override void CancelAllActions()
	{
		if (CancelActionRequest() == actionVersion && actionCancel == null)
		{
			CancelAnimation();
			if ((bool)_controller?.textBG)
			{
				_controller.textBG.SetActive(value: false);
			}
		}
	}

	private void CancelAnimation()
	{
		_animationVersion++;
		AutoResetUniTaskCompletionSource animationTask = _animationTask;
		_animationTask = null;
		animationTask?.TrySetCanceled();
	}

	protected override void UnloadCurrentResource()
	{
		if (entity != null)
		{
			entity = null;
		}
		UnbindController();
		_animation = null;
		graphic = null;
		gameObject = null;
	}

	protected override string GetPrefabPath(string prefabName)
	{
		return PathConstant.GetSpinePrefabPath(prefabName);
	}

	protected override void OnBeforeFormSwitch()
	{
		_cachedParent = gameObject?.transform.parent;
		_cachedAnchoredPos = dragTrans?.anchoredPosition ?? Vector2.zero;
	}

	public override void Free()
	{
		if (entity != null)
		{
			entity = null;
		}
		ClassPool.Put(this);
	}

	public override void OnReset()
	{
		_isResetting = true;
		try
		{
			CancelAllActions();
			base.OnReset();
			_type = ESpineType.None;
			_animation = null;
			graphic = null;
			entity = null;
			actionCancel = null;
			_animationTask = null;
		}
		finally
		{
			_isResetting = false;
		}
	}
}

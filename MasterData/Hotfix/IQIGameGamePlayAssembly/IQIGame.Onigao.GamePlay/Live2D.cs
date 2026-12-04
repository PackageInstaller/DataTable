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
using Live2D.Cubism.Framework.Expression;
using Live2D.Cubism.Rendering;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class Live2D : UniAnim
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public Live2D _003C_003E4__this;

		public string path;

		public Transform parent;

		public string layerName;

		public int orderLayer;

		private int _003CnOldID_003E5__2;

		private int _003CloadTargetFormId_003E5__3;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			Live2D live2D = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					_003CnOldID_003E5__2 = live2D.guid;
					_003CloadTargetFormId_003E5__3 = live2D.formId;
					Live2DEntity live2DEntity = (live2D.entity = ManagerCenter.Entity.Get(path, 11) as Live2DEntity);
					awaiter = live2DEntity.Load().GetAwaiter();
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
				else if (live2D.formId != _003CloadTargetFormId_003E5__3)
				{
					result = false;
				}
				else if (live2D.entity == null || _003CnOldID_003E5__2 != live2D.guid)
				{
					result = false;
				}
				else
				{
					live2D.gameObject = live2D.entity.gameObject;
					live2D.RecordRendererEnabledStates();
					if ((bool)parent)
					{
						live2D.gameObject.transform.SetParent(parent);
					}
					live2D.SetController(live2D.gameObject.GetComponent<Live2DBehaviorController>());
					live2D.render = live2D.controller.render;
					live2D._expressionController = live2D.controller.expression;
					live2D._animator = live2D.controller.animator;
					live2D.touchRegions = live2D.controller.touchRegions ?? UniAnim.s_emptyTouchRegions;
					live2D.textBG = live2D.controller.textBG;
					live2D.text = live2D.controller.text;
					live2D.bgTrans = live2D.controller.bgTrans;
					live2D._bgController = live2D.controller.bgController;
					live2D.gameObject.transform.localScale = Vector3.one * live2D.scale;
					live2D.gameObject.transform.localPosition = Vector3.zero;
					live2D.controller.SetSortingOrder(layerName, orderLayer);
					live2D.controller.ResetState(live2D.resourceName);
					live2D.dragTrans.anchoredPosition = Vector2.zero;
					live2D.dragTrans.localScale = Vector3.one * live2D.scale;
					live2D.textBG.SetActive(value: false);
					if (live2D._bgController != null)
					{
						live2D._bgController.SetSortingOrder(layerName, orderLayer);
						live2D._bgController.ResetState();
					}
					live2D.HideModelPart(live2D._hidePart);
					live2D.OnLoadComplete();
					result = true;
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

	private const string DummySimulate = "DummySimulate";

	private Live2DEntity _entity;

	private Animator _animator;

	private ELive2DModelPart _hidePart;

	private CubismRenderController _render;

	private CubismExpressionController _expressionController;

	private Live2DBehaviorController _bgController;

	private AutoResetUniTaskCompletionSource _animationTask;

	private bool _animationIsInCurTask;

	private bool _animationIsSameChanged;

	private float _animationLastNormalizedTime;

	private string _targetAnimation;

	[ClassPoolCheckIgnore]
	private ulong _animationVersion;

	private Live2DEntity entity
	{
		get
		{
			return _entity;
		}
		set
		{
			if (_entity != null)
			{
				Live2DEntity live2DEntity = entity;
				_entity = null;
				ManagerCenter.Entity.HideEntity(live2DEntity);
			}
			_entity = value;
		}
	}

	private Live2DBehaviorController controller => _controller as Live2DBehaviorController;

	public CubismRenderController render
	{
		get
		{
			return _render;
		}
		private set
		{
			_render = value;
			if (_render != null)
			{
				_render.OverwriteFlagForModelMultiplyColors = true;
			}
		}
	}

	protected override RectTransform dragTrans => controller.dragRoot;

	[AsyncStateMachine(typeof(_003CLoad_003Ed__23))]
	public override UniTask<bool> Load(string path, Transform parent, string layerName, int orderLayer)
	{
		_003CLoad_003Ed__23 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.parent = parent;
		stateMachine.layerName = layerName;
		stateMachine.orderLayer = orderLayer;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (_animationTask != null && (bool)_animator)
		{
			AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
			if (!_animationIsInCurTask)
			{
				_animationIsInCurTask = (!_animationIsSameChanged && currentAnimatorStateInfo.IsName(_targetAnimation)) || (_animationIsSameChanged && currentAnimatorStateInfo.normalizedTime < _animationLastNormalizedTime);
			}
			else if (!currentAnimatorStateInfo.IsName(_targetAnimation) || currentAnimatorStateInfo.normalizedTime >= 1f)
			{
				AutoResetUniTaskCompletionSource animationTask = _animationTask;
				_animationTask = null;
				animationTask?.TrySetResult();
			}
		}
	}

	public override async UniTask PlayAnimationAsync(string animation, CancellationToken cancel = default(CancellationToken))
	{
		cancel.ThrowIfCancellationRequested();
		if (_isResetting || _animator == null)
		{
			return;
		}
		ulong version = ++_animationVersion;
		AutoResetUniTaskCompletionSource animationTask = _animationTask;
		_animationTask = null;
		animationTask?.TrySetCanceled();
		if (version != _animationVersion || _animator == null)
		{
			throw new OperationCanceledException();
		}
		Animator animator = _animator;
		AnimatorStateInfo rLastStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		bool flag = rLastStateInfo.IsName(animation);
		if (flag && !animation.Contains("_start", StringComparison.OrdinalIgnoreCase) && !animation.Contains("_loop", StringComparison.OrdinalIgnoreCase) && !animation.Contains("idle", StringComparison.OrdinalIgnoreCase))
		{
			AnimatorStateInfo animatorStateInfo = rLastStateInfo;
			while (animatorStateInfo.IsName(animation))
			{
				await UniTask.Yield();
				cancel.ThrowIfCancellationRequested();
				if (version != _animationVersion || !animator || animator != _animator)
				{
					throw new OperationCanceledException();
				}
				animatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
			}
			flag = false;
		}
		cancel.ThrowIfCancellationRequested();
		AutoResetUniTaskCompletionSource source = AutoResetUniTaskCompletionSource.Create();
		UniTask task = source.Task;
		_animationTask = source;
		_animationIsInCurTask = false;
		_targetAnimation = animation;
		_animationIsSameChanged = flag;
		_animationLastNormalizedTime = rLastStateInfo.normalizedTime;
		CancellationTokenRegistration registration = default;
		bool observed = false;
		try
		{
			registration = cancel.Register(() =>
			{
				if (version == _animationVersion && _animationTask == source)
				{
					CancelAnimation();
				}
			});
			if (version == _animationVersion)
			{
				PlayAnimation(animation, loop: false);
			}
			observed = true;
			await task;
		}
		finally
		{
			registration.Dispose();
			if (version == _animationVersion && _animationTask == source)
			{
				_animationTask = null;
			}
			if (!observed)
			{
				source.TrySetCanceled();
				try
				{
					task.GetAwaiter().GetResult();
				}
				catch (OperationCanceledException)
				{
				}
			}
		}
	}

	public override void PlayAnimation(string animationName, bool loop)
	{
		controller.PlayAnimation(animationName);
	}

	protected override PlayableDirector GetTimelineDirector()
	{
		if (!(controller != null))
		{
			return null;
		}
		return controller.timelineDirector;
	}

	protected override Animator GetTimelineAnimator()
	{
		return _animator;
	}

	public override void SetTimelineAlpha(float alpha)
	{
		if ((bool)render)
		{
			render.Opacity = alpha;
		}
	}

	protected override async UniTask PlayActionSequence(CfgUniAnimAction actionConfig, CancellationToken token)
	{
		CfgUniAnimAction rBgActionConfig = null;
		if (actionConfig.BgAction > 0)
		{
			rBgActionConfig = TableCenter.uniAnimAction.Get(actionConfig.BgAction);
		}
		List<UniTask> rTaskList = ListPool<UniTask>.Get();
		HashSet<string> rEffectDummy = new HashSet<string>();
		try
		{
			int nLen = actionConfig.Action.Count;
			for (int i = 0; i < nLen; i++)
			{
				token.ThrowIfCancellationRequested();
				string text = actionConfig.Action.get_Item(i);
				if (actionConfig.Expression.Count > i && !string.IsNullOrEmpty(actionConfig.Expression.get_Item(i)))
				{
					PlayExpression(actionConfig.Expression.get_Item(i));
				}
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
				if (actionConfig.Effect.Count > i && actionConfig.Effect.get_Item(i).Count > 0 && actionConfig.Dummy.Count > i && actionConfig.Dummy.get_Item(i).Count > 0)
				{
					int num = Mathf.Min(actionConfig.Effect.get_Item(i).Count, actionConfig.Dummy.get_Item(i).Count);
					for (int j = 0; j < num; j++)
					{
						string effect = actionConfig.Effect.get_Item(i).get_Item(j);
						string text2 = actionConfig.Dummy.get_Item(i).get_Item(j);
						rEffectDummy.Add(text2);
						PlayEffectInDummy(text2, effect).Forget();
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					rTaskList.Add(PlayAnimationAsync(text, token));
				}
				if (rBgActionConfig != null)
				{
					if (rBgActionConfig.Action.Count > i && !string.IsNullOrEmpty(rBgActionConfig.Action.get_Item(i)))
					{
						_bgController.PlayAnimation(rBgActionConfig.Action.get_Item(i));
					}
					if (rBgActionConfig.Expression.Count > i && !string.IsNullOrEmpty(rBgActionConfig.Expression.get_Item(i)))
					{
						_bgController.PlayExpression(rBgActionConfig.Expression.get_Item(i));
					}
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
			foreach (string item in rEffectDummy)
			{
				HideEffectInDummy(item);
			}
			ListPool<UniTask>.Put(rTaskList);
		}
	}

	protected override void PlayIdle()
	{
		if (!string.IsNullOrEmpty(formConfig?.Idle))
		{
			PlayAnimation(formConfig.Idle);
		}
		else
		{
			PlayAnimation(AnimationConst.Name_Idle);
		}
		if (_bgController != null)
		{
			_bgController.animator.CrossFade(AnimationConst.Name_Idle, 0f, 0);
		}
		PlayExpression(string.Empty);
	}

	private void PlayAnimation(int animationHash)
	{
		if ((bool)_animator)
		{
			_animator.CrossFade(animationHash, 0f, 0);
		}
	}

	private void PlayAnimation(string animation)
	{
		if ((bool)_animator)
		{
			_animator.CrossFade(animation, 0f, 0);
		}
	}

	public void PlayExpression(string expression)
	{
		controller.PlayExpression(expression, resourceName);
	}

	public void HideModelPart(ELive2DModelPart partType)
	{
		_hidePart = partType;
		if (!controller)
		{
			return;
		}
		foreach (Live2DBehaviorController.ModelPart modelPart in controller.modelParts)
		{
			if ((modelPart.partType & partType) > ELive2DModelPart.None)
			{
				modelPart.gameObject.SetActive(value: false);
				if ((bool)modelPart.dummyGameObject)
				{
					modelPart.dummyGameObject.SetActive(value: false);
				}
			}
			else
			{
				modelPart.gameObject.SetActive(value: true);
				if ((bool)modelPart.dummyGameObject)
				{
					modelPart.dummyGameObject.SetActive(value: true);
				}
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

	protected override bool GetDummy(string dummy, out Transform dummyTrans)
	{
		dummyTrans = null;
		if (dragTrans == null)
		{
			return false;
		}
		dummyTrans = dragTrans.Find("DummySimulate").Find(dummy);
		return dummyTrans != null;
	}

	protected override void CancelAllActions()
	{
		if (CancelActionRequest() == actionVersion && actionCancel == null)
		{
			CancelAnimation();
			if ((bool)textBG)
			{
				textBG.SetActive(value: false);
			}
		}
	}

	protected override void UnloadCurrentResource()
	{
		if (entity != null)
		{
			entity = null;
		}
		UnbindController();
		render = null;
		_animator = null;
		_expressionController = null;
		gameObject = null;
	}

	protected override string GetPrefabPath(string prefabName)
	{
		return PathConstant.GetLive2DPath(prefabName);
	}

	protected override void OnBeforeFormSwitch()
	{
		_cachedLayerName = render?.SortingLayer ?? "";
		_cachedOrderLayer = render?.SortingOrder ?? 0;
		_cachedParent = gameObject?.transform.parent;
	}

	public override void OnReset()
	{
		_isResetting = true;
		try
		{
			CancelAnimation();
			base.OnReset();
			entity = null;
			_render = null;
			_animator = null;
			_render = null;
			_expressionController = null;
			_animationTask = null;
			_animationIsInCurTask = false;
			_animationLastNormalizedTime = 0f;
			actionCancel = null;
			_targetAnimation = null;
			_hidePart = ELive2DModelPart.None;
			_animationIsSameChanged = false;
			_bgController = null;
		}
		finally
		{
			_isResetting = false;
		}
	}

	public override void Free()
	{
		if (entity != null)
		{
			entity = null;
		}
		HideEffect();
		ClassPool.Put(this);
	}
}

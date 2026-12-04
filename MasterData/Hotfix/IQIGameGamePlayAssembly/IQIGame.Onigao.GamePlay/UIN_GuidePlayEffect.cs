using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GuidePlayEffect : UIBaseNode
{
	protected class UIB_UIN_GuidePlayEffect
	{
		public RectTransform playEffectNode { get; protected set; }

		public ExCanvas playEffectCanvas { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("playEffectNode", out var value);
			playEffectNode = value;
			__binding.TryGetVariableValue<ExCanvas>("playEffectCanvas", out var value2);
			playEffectCanvas = value2;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowEffect_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIN_GuidePlayEffect _003C_003E4__this;

		public int version;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIN_GuidePlayEffect uIN_GuidePlayEffect = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					uIN_GuidePlayEffect.StopShowTimer();
					if (uIN_GuidePlayEffect.templateData.startTime <= 0)
					{
						goto IL_00c2;
					}
					uIN_GuidePlayEffect._delayShowTimer = ManagerCenter.Timer.StartOneTimer(uIN_GuidePlayEffect.templateData.startTime);
					awaiter = uIN_GuidePlayEffect._delayShowTimer.AwaitTimer().GetAwaiter();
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
				awaiter.GetResult();
				if (version == uIN_GuidePlayEffect._showVersion)
				{
					uIN_GuidePlayEffect._delayShowTimer = 0u;
					goto IL_00c2;
				}
				result = false;
				goto end_IL_000e;
				IL_00c2:
				if (version != uIN_GuidePlayEffect._showVersion || uIN_GuidePlayEffect.effectEntity?.gameObject == null)
				{
					result = false;
				}
				else
				{
					uIN_GuidePlayEffect.effectEntity.gameObject.SetActive(value: true);
					result = true;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadEffect_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIN_GuidePlayEffect _003C_003E4__this;

		public int version;

		private UIEffectEntityView _003Ceffect_003E5__2;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIN_GuidePlayEffect uIN_GuidePlayEffect = _003C_003E4__this;
			bool result2;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					uIN_GuidePlayEffect.ui.playEffectCanvas.UpdateSortingOrderByParent();
					Vector3 offset = new Vector3(uIN_GuidePlayEffect.templateData.offsetX, uIN_GuidePlayEffect.templateData.offsetY, 0f);
					_003Ceffect_003E5__2 = Singleton<UIEffectManager>.Instance.CreateEntity(uIN_GuidePlayEffect.templateData.effectID);
					uIN_GuidePlayEffect.effectEntity = _003Ceffect_003E5__2;
					awaiter = Singleton<UIEffectManager>.Instance.LoadEntity(_003Ceffect_003E5__2, uIN_GuidePlayEffect.ui.playEffectNode, offset).GetAwaiter();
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
				EntityLoadState result = awaiter.GetResult();
				if (version != uIN_GuidePlayEffect._showVersion || uIN_GuidePlayEffect.effectEntity != _003Ceffect_003E5__2)
				{
					result2 = false;
				}
				else if (result == EntityLoadState.Error || uIN_GuidePlayEffect.isDisposed || uIN_GuidePlayEffect.gameObject == null || uIN_GuidePlayEffect.targetObject == null)
				{
					uIN_GuidePlayEffect.HideEffect();
					result2 = false;
				}
				else
				{
					_003Ceffect_003E5__2.gameObject.transform.localScale = new Vector3(uIN_GuidePlayEffect.templateData.scaleX, uIN_GuidePlayEffect.templateData.scaleY, 1f);
					Renderer[] componentsInChildren = _003Ceffect_003E5__2.gameObject.GetComponentsInChildren<Renderer>();
					foreach (Renderer obj in componentsInChildren)
					{
						obj.sortingLayerName = "Guide";
						obj.sortingOrder = uIN_GuidePlayEffect.ui.playEffectCanvas.sortingOrder + 1;
					}
					_003Ceffect_003E5__2.gameObject.SetActive(value: false);
					result2 = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ceffect_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ceffect_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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

	private GameObject targetObject;

	private UIEffectEntityView effectEntity;

	private uint _delayShowTimer;

	private uint _delayCloseTimer;

	private int _showVersion;

	private bool _isFindingTarget;

	private int guideId { get; set; }

	private int guideSubId { get; set; }

	private GuideStepPlayEffectTemplateData templateData { get; set; }

	private Vector3 lastPosition { get; set; }

	protected UIB_UIN_GuidePlayEffect ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GuidePlayEffect();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
	}

	protected override void OnShow()
	{
		RefreshPosition(force: true);
		DelayCloseEffect().Forget();
	}

	public override void Hide()
	{
		CancelShow();
		base.Hide();
	}

	protected override void OnHide()
	{
		CancelShow();
	}

	private void CancelShow()
	{
		_showVersion++;
		if (_isFindingTarget)
		{
			_isFindingTarget = false;
			Singleton<GuideModule>.Instance.CancelFindTargetObject(GuideStepTemplateType.PlayEffect);
		}
		StopCloseTimer();
		StopShowTimer();
		HideEffect();
		targetObject = null;
		templateData = null;
		lastPosition = default;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		CancelShow();
	}

	protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (!(targetObject == null))
		{
			RefreshPosition();
		}
	}

	private void HideEffect()
	{
		UIEffectEntityView uIEffectEntityView = effectEntity;
		effectEntity = null;
		if (uIEffectEntityView != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(uIEffectEntityView);
		}
	}

	private async UniTask DelayCloseEffect()
	{
		int version = _showVersion;
		StopCloseTimer();
		if (templateData.closeTime > 0)
		{
			try
			{
				_delayCloseTimer = ManagerCenter.Timer.StartOneTimer(templateData.closeTime);
				await _delayCloseTimer.AwaitTimer();
			}
			catch (OperationCanceledException)
			{
				return;
			}
			if (version == _showVersion)
			{
				_delayCloseTimer = 0u;
				Hide();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CShowEffect_003Ed__41))]
	private UniTask<bool> ShowEffect(int version)
	{
		_003CShowEffect_003Ed__41 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.version = version;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void RefreshPosition(bool force = false)
	{
		Vector3 position = targetObject.transform.position;
		if (force || !(lastPosition == position))
		{
			lastPosition = position;
			Vector3 vector = new Vector3(templateData.offsetX, templateData.offsetY, 0f);
			ui.playEffectNode.transform.position = position + vector;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadEffect_003Ed__43))]
	private UniTask<bool> LoadEffect(int version)
	{
		_003CLoadEffect_003Ed__43 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.version = version;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public async UniTaskVoid Show(int guideId, int guideSubId, GuideStepPlayEffectTemplateData templateData)
	{
		Hide();
		int version = _showVersion;
		this.guideId = guideId;
		this.guideSubId = guideSubId;
		this.templateData = templateData;
		_isFindingTarget = true;
		try
		{
			GameObject gameObject = await Singleton<GuideModule>.Instance.FindTargetObject(templateData.templateType, templateData.guidePath);
			if (version == _showVersion)
			{
				_isFindingTarget = false;
				targetObject = gameObject;
				bool flag = !(await LoadEffect(version));
				if (!flag)
				{
					flag = !(await ShowEffect(version));
				}
				if (!flag)
				{
					Show();
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			LogGame.LogError($"引导特效显示失败: {ex2.Message}，引导ID: {guideId} 子引导ID: {guideSubId}");
		}
		finally
		{
			if (version == _showVersion)
			{
				_isFindingTarget = false;
				if (!isActive)
				{
					HideEffect();
				}
			}
		}
	}

	private void StopShowTimer()
	{
		if (_delayShowTimer != 0)
		{
			uint delayShowTimer = _delayShowTimer;
			_delayShowTimer = 0u;
			delayShowTimer.StopTimer();
		}
	}

	private void StopCloseTimer()
	{
		if (_delayCloseTimer != 0)
		{
			uint delayCloseTimer = _delayCloseTimer;
			_delayCloseTimer = 0u;
			delayCloseTimer.StopTimer();
		}
	}
}

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class TransitionComponent : UIComponent, IInitSystem<GameObject>, IUISystem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTransition_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TransitionComponent _003C_003E4__this;

		public EUITransitionType type;

		public float modifyDuration;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TransitionComponent transitionComponent = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013f;
				}
				if (transitionComponent.m_taskSource != null)
				{
					transitionComponent.m_taskSource.TrySetResult(result: true);
				}
				transitionComponent.m_taskSource = AutoResetUniTaskCompletionSource<bool>.Create();
				LBlendDefinition blendDefinition = transitionComponent.blendDefinition;
				switch (type)
				{
				case EUITransitionType.Open:
					blendDefinition.OpenReset();
					blendDefinition.PlayOpen(transitionComponent.TransitionComplete, modifyDuration);
					break;
				case EUITransitionType.Show:
					blendDefinition.ShowReset();
					blendDefinition.PlayShow(transitionComponent.TransitionComplete, modifyDuration);
					break;
				case EUITransitionType.Hide:
					blendDefinition.HideReset();
					blendDefinition.PlayHide(transitionComponent.TransitionComplete, modifyDuration);
					break;
				case EUITransitionType.Close:
					blendDefinition.CloseReset();
					blendDefinition.PlayClose(transitionComponent.TransitionComplete, modifyDuration);
					break;
				}
				if (transitionComponent.m_taskSource != null)
				{
					awaiter = transitionComponent.m_taskSource.Task.GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_013f;
				}
				result = true;
				goto end_IL_000e;
				IL_013f:
				bool result2 = awaiter.GetResult();
				transitionComponent.m_taskSource = null;
				result = result2;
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

	private AutoResetUniTaskCompletionSource<bool> m_taskSource;

	public CanvasGroup group { get; private set; }

	public LBlendDefinition blendDefinition { get; private set; }

	public void Initialize(GameObject gameObject)
	{
		group = gameObject.GetOrAddComponent<CanvasGroup>();
		blendDefinition = gameObject.GetOrAddComponent<LBlendDefinition>();
		if (parent is Page page)
		{
			LBlendDefinition[] componentsInChildren = page.gameObject.GetComponentsInChildren<LBlendDefinition>(includeInactive: true);
			foreach (LBlendDefinition lBlendDefinition in componentsInChildren)
			{
				if (lBlendDefinition.includedInParentBlendDefinition)
				{
					lBlendDefinition.SetParentBlendDefinition(blendDefinition);
					blendDefinition.AddChildBlendDefinitionNotBind(lBlendDefinition.gameObject.GetInstanceID(), bAdd: true, lBlendDefinition);
				}
			}
		}
		else
		{
			if (!(parent is UIModule uIModule))
			{
				return;
			}
			UIModule uIModule2 = uIModule;
			while (uIModule2.parent != null && uIModule2.parent is UIModule)
			{
				uIModule2 = uIModule2.parent as UIModule;
			}
			if (uIModule2 == null)
			{
				MJLog.LogError("TransitionComponent: module parent is null");
				return;
			}
			if (!(uIModule2.parent is Page page2))
			{
				MJLog.LogError("TransitionComponent: module parent is not Page");
				return;
			}
			if (page2.transition == null)
			{
				MJLog.LogError("TransitionComponent: parentPage transition is null");
				return;
			}
			LBlendDefinition lBlendDefinition2 = page2.transition.blendDefinition;
			if (lBlendDefinition2 == null)
			{
				MJLog.LogError("TransitionComponent: parentPage transition blendDefinition is null");
				return;
			}
			blendDefinition.SetParentBlendDefinition(lBlendDefinition2);
			lBlendDefinition2.AddChildBlendDefinitionTime(blendDefinition.gameObject.GetInstanceID(), bAdd: true, blendDefinition);
		}
	}

	public void DoDefaultAnim()
	{
		LBlendDefinition.BlendStyle openStyle = blendDefinition.m_openStyle;
		openStyle.SetBlendStyle(1);
		openStyle.duration = 0.2f;
		openStyle.startValue = 0f;
		openStyle.endValue = 1f;
		openStyle.canvasGroup = group;
		LBlendDefinition.BlendStyle closeStyle = blendDefinition.m_closeStyle;
		closeStyle.SetBlendStyle(1);
		closeStyle.duration = 0.2f;
		closeStyle.startValue = 1f;
		closeStyle.endValue = 0f;
		closeStyle.canvasGroup = group;
	}

	public void Fade(float alpha)
	{
		group.alpha = alpha;
	}

	[AsyncStateMachine(typeof(_003CPlayTransition_003Ed__12))]
	public UniTask<bool> PlayTransition(EUITransitionType type, float modifyDuration = float.NaN)
	{
		_003CPlayTransition_003Ed__12 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.type = type;
		stateMachine.modifyDuration = modifyDuration;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void TransitionComplete()
	{
		if (m_taskSource != null)
		{
			m_taskSource.TrySetResult(result: true);
		}
	}

	public override void OnReset()
	{
		TransitionComplete();
		m_taskSource = null;
		group = null;
		if (blendDefinition != null)
		{
			blendDefinition.Reset();
		}
		blendDefinition = null;
	}
}

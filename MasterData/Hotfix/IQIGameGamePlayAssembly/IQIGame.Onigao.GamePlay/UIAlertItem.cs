using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIAlertItem : UIBaseNode
{
	protected class UIB_UIAlertItem
	{
		public GameObject normal { get; protected set; }

		public GameObject max { get; protected set; }

		public ExImage progress { get; protected set; }

		public CanvasGroup main { get; protected set; }

		protected virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("normal", out var value);
			normal = value;
			__binding.TryGetVariableValue<GameObject>("max", out var value2);
			max = value2;
			__binding.TryGetVariableValue<ExImage>("progress", out var value3);
			progress = value3;
			__binding.TryGetVariableValue<CanvasGroup>("main", out var value4);
			main = value4;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTweenHide_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIAlertItem _003C_003E4__this;

		private uint _003Cversion_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIAlertItem uIAlertItem = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					uIAlertItem.CancelHide();
					_003Cversion_003E5__2 = uIAlertItem._hideVersion;
					uIAlertItem.isHiding = true;
					awaiter = uIAlertItem.ui.main.DOFade(0f, 1f).SetTarget(uIAlertItem).SetLink(uIAlertItem.gameObject)
						.OnUpdate(uIAlertItem.RefreshPosition)
						.ToUniTask()
						.GetAwaiter();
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
				if (_003Cversion_003E5__2 != uIAlertItem._hideVersion)
				{
					result = false;
				}
				else
				{
					uIAlertItem.ui.main.alpha = 1f;
					uIAlertItem.isHiding = false;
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

	private uint _hideVersion;

	private TEntity _followEntity;

	private Transform _followTarget;

	private Vector3 _offsetWorld;

	private Vector2 _uiOffset;

	protected UIB_UIAlertItem ui { get; set; }

	public bool isHiding { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIAlertItem();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		CancelHide();
		_followEntity = null;
		_followTarget = null;
		_offsetWorld = default;
		_uiOffset = default;
	}

	public void SetAlert(int alertValue)
	{
		ui.normal.SetActive(alertValue < 100);
		ui.max.SetActive(alertValue >= 100);
		ui.progress.fillAmount = (float)alertValue / 100f;
	}

	public void SetFllowTarget(TEntity followEntity, Vector3 offsetWorld, Vector2 uiOffset)
	{
		_followEntity = followEntity;
		_followTarget = TryGetBindPoint();
		_offsetWorld = offsetWorld;
		_uiOffset = uiOffset;
		RefreshPosition();
	}

	private Transform TryGetBindPoint()
	{
		EntityBindPointComponent entityBindPointComponent = _followEntity?.GetComponent<EntityBindPointComponent>(ETComponentType.EntityBindPoint);
		if (entityBindPointComponent?.bindPointRoot == null)
		{
			return null;
		}
		return entityBindPointComponent.GetBindPoint(EntityBindPointCommonType.Top);
	}

	public void RefreshPosition()
	{
		if (_followTarget == null)
		{
			_followTarget = TryGetBindPoint();
		}
		if (!(_followTarget == null))
		{
			Vector2 vector = ManagerCenter.UI.World2UIPosition(_followTarget.position + _offsetWorld);
			transform.anchoredPosition = vector + _uiOffset;
		}
	}

	[AsyncStateMachine(typeof(_003CTweenHide_003Ed__22))]
	public UniTask<bool> TweenHide()
	{
		_003CTweenHide_003Ed__22 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void CancelHide()
	{
		_hideVersion++;
		ui.main.alpha = 1f;
		isHiding = false;
		DOTween.Kill(this);
	}

	protected override void OnDispose()
	{
	}
}

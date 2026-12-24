namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/Data/显隐 【ActiveComponent】 UIDataBindActiveComponent l")]
	public sealed class UIDataBindActiveComponent : UIDataBindBool
	{
		[CompilerGenerated]
		private sealed class <WaitTime>d__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public UIDataBindActiveComponent <>4__this;

			public bool result;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <WaitTime>d__6(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				UIDataBindActiveComponent uIDataBindActiveComponent = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = uIDataBindActiveComponent.m_WaitForSeconds;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					uIDataBindActiveComponent.m_Target.enabled = result;
					uIDataBindActiveComponent.m_Coroutine = null;
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[SerializeField]
		private Behaviour m_Target;

		[SerializeField]
		private UITransitionModeEnum m_TransitionMode;

		[SerializeField]
		private float m_TransitionTime = 0.1f;

		private WaitForSeconds m_WaitForSeconds;

		private Coroutine m_Coroutine;

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1150))
			{
				WrappersManagerImpl.GetPatch(1150).__Gen_Wrap_11(this);
			}
			else
			{
				if (m_Target == null)
				{
					return;
				}
				bool result = GetResult();
				if (m_TransitionMode == UITransitionModeEnum.Instant)
				{
					m_Target.enabled = result;
					return;
				}
				if (m_WaitForSeconds == null)
				{
					m_WaitForSeconds = new WaitForSeconds(m_TransitionTime);
				}
				m_Coroutine = StartCoroutine(WaitTime(result));
			}
		}

		[IteratorStateMachine(typeof(<WaitTime>d__6))]
		private IEnumerator WaitTime(bool result)
		{
			if (WrappersManagerImpl.IsPatched(1151))
			{
				return WrappersManagerImpl.GetPatch(1151).__Gen_Wrap_269(this, result);
			}
			return new <WaitTime>d__6(0)
			{
				<>4__this = this,
				result = result
			};
		}

		private new void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1158))
			{
				WrappersManagerImpl.GetPatch(1158).__Gen_Wrap_11(this);
			}
			else if (m_Coroutine != null)
			{
				StopCoroutine(m_Coroutine);
			}
		}
	}
}

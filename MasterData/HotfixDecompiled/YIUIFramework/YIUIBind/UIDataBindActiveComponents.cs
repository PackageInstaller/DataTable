namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/Data/显隐 【ActiveComponents】 UIDataBindActiveComponents s")]
	public sealed class UIDataBindActiveComponents : UIDataBindBool
	{
		[CompilerGenerated]
		private sealed class <WaitTime>d__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public UIDataBindActiveComponents <>4__this;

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
				UIDataBindActiveComponents uIDataBindActiveComponents = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = uIDataBindActiveComponents.m_WaitForSeconds;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					uIDataBindActiveComponents.SetEnabled(result);
					uIDataBindActiveComponents.m_Coroutine = null;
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
		private List<Behaviour> m_Targets = new List<Behaviour>();

		[SerializeField]
		private UITransitionModeEnum m_TransitionMode;

		[SerializeField]
		private float m_TransitionTime = 0.1f;

		private WaitForSeconds m_WaitForSeconds;

		private Coroutine m_Coroutine;

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1159))
			{
				WrappersManagerImpl.GetPatch(1159).__Gen_Wrap_11(this);
			}
			else
			{
				if (m_Targets == null)
				{
					return;
				}
				bool result = GetResult();
				if (m_TransitionMode == UITransitionModeEnum.Instant)
				{
					SetEnabled(result);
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
			if (WrappersManagerImpl.IsPatched(1161))
			{
				return WrappersManagerImpl.GetPatch(1161).__Gen_Wrap_269(this, result);
			}
			return new <WaitTime>d__6(0)
			{
				<>4__this = this,
				result = result
			};
		}

		private void SetEnabled(bool set)
		{
			if (WrappersManagerImpl.IsPatched(1160))
			{
				WrappersManagerImpl.GetPatch(1160).__Gen_Wrap_22(this, set);
				return;
			}
			foreach (Behaviour target in m_Targets)
			{
				target.enabled = set;
			}
		}

		private new void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1168))
			{
				WrappersManagerImpl.GetPatch(1168).__Gen_Wrap_11(this);
			}
			else if (m_Coroutine != null)
			{
				StopCoroutine(m_Coroutine);
			}
		}
	}
}

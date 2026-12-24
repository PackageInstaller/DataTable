namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/Data/显隐 【ActiveGameObjects】 UIDataBindActiveGameObjects y")]
	public sealed class UIDataBindActiveGameObjects : UIDataBindBool
	{
		[CompilerGenerated]
		private sealed class <WaitTime>d__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public UIDataBindActiveGameObjects <>4__this;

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
				UIDataBindActiveGameObjects uIDataBindActiveGameObjects = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = uIDataBindActiveGameObjects.m_WaitForSeconds;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					uIDataBindActiveGameObjects.SetActive(result);
					uIDataBindActiveGameObjects.m_Coroutine = null;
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
		private GameObject[] m_Targets;

		[SerializeField]
		private UITransitionModeEnum m_TransitionMode;

		[SerializeField]
		private float m_TransitionTime = 0.1f;

		private WaitForSeconds m_WaitForSeconds;

		private Coroutine m_Coroutine;

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1169))
			{
				WrappersManagerImpl.GetPatch(1169).__Gen_Wrap_11(this);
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
					SetActive(result);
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
			if (WrappersManagerImpl.IsPatched(1171))
			{
				return WrappersManagerImpl.GetPatch(1171).__Gen_Wrap_269(this, result);
			}
			return new <WaitTime>d__6(0)
			{
				<>4__this = this,
				result = result
			};
		}

		private void SetActive(bool set)
		{
			if (WrappersManagerImpl.IsPatched(1170))
			{
				WrappersManagerImpl.GetPatch(1170).__Gen_Wrap_22(this, set);
				return;
			}
			GameObject[] targets = m_Targets;
			for (int i = 0; i < targets.Length; i++)
			{
				targets[i].SetActive(set);
			}
		}

		private new void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1178))
			{
				WrappersManagerImpl.GetPatch(1178).__Gen_Wrap_11(this);
			}
			else if (m_Coroutine != null)
			{
				StopCoroutine(m_Coroutine);
			}
		}
	}
}

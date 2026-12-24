namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/Data/显隐 【Active】 UIDataBindActive")]
	public sealed class UIDataBindActive : UIDataBindBool
	{
		[CompilerGenerated]
		private sealed class <TransitionFade>d__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public UIDataBindActive <>4__this;

			public CanvasGroup group;

			public float alphaTarget;

			public bool activeTarget;

			private float <leftTime>5__2;

			private float <alphaStart>5__3;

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
			public <TransitionFade>d__4(int <>1__state)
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
				UIDataBindActive uIDataBindActive = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<leftTime>5__2 = uIDataBindActive.m_TransitionTime;
					<alphaStart>5__3 = group.alpha;
					break;
				case 1:
				{
					<>1__state = -1;
					<leftTime>5__2 -= Time.deltaTime;
					float alpha = Mathf.Lerp(<alphaStart>5__3, alphaTarget, 1f - <leftTime>5__2 / uIDataBindActive.m_TransitionTime);
					group.alpha = alpha;
					break;
				}
				}
				if (<leftTime>5__2 > 0f)
				{
					<>2__current = null;
					<>1__state = 1;
					return true;
				}
				group.gameObject.SetActive(activeTarget);
				return false;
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
		private UITransitionModeEnum m_TransitionMode;

		[SerializeField]
		private float m_TransitionTime = 0.5f;

		private CanvasGroup m_CanvasGroup;

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1142))
			{
				WrappersManagerImpl.GetPatch(1142).__Gen_Wrap_11(this);
			}
			else
			{
				if (gameObject == null)
				{
					return;
				}
				bool result = GetResult();
				if (m_TransitionMode == UITransitionModeEnum.Instant)
				{
					gameObject.SetActive(result);
					return;
				}
				if (m_CanvasGroup == null)
				{
					m_CanvasGroup = gameObject.GetOrAddComponent<CanvasGroup>();
				}
				if (m_CanvasGroup != null)
				{
					StopAllCoroutines();
					switch (m_TransitionMode)
					{
					case UITransitionModeEnum.Fade:
						if (result)
						{
							gameObject.SetActive(value: true);
							StartCoroutine(TransitionFade(m_CanvasGroup, 1f, activeTarget: true));
						}
						else
						{
							StartCoroutine(TransitionFade(m_CanvasGroup, 0f, activeTarget: false));
						}
						break;
					case UITransitionModeEnum.FadeIn:
						if (result)
						{
							gameObject.SetActive(value: true);
							m_CanvasGroup.alpha = 0f;
							StartCoroutine(TransitionFade(m_CanvasGroup, 1f, activeTarget: true));
						}
						else
						{
							gameObject.SetActive(value: false);
						}
						break;
					case UITransitionModeEnum.FadeOut:
						if (result)
						{
							m_CanvasGroup.alpha = 1f;
							gameObject.SetActive(value: true);
						}
						else
						{
							m_CanvasGroup.alpha = 1f;
							StartCoroutine(TransitionFade(m_CanvasGroup, 0f, activeTarget: false));
						}
						break;
					default:
						gameObject.SetActive(result);
						UnityEngine.Debug.LogError($"不支持的功能 {m_TransitionMode}");
						break;
					}
				}
				else
				{
					gameObject.SetActive(result);
				}
			}
		}

		[IteratorStateMachine(typeof(<TransitionFade>d__4))]
		private IEnumerator TransitionFade(CanvasGroup group, float alphaTarget, bool activeTarget)
		{
			if (WrappersManagerImpl.IsPatched(1143))
			{
				return WrappersManagerImpl.GetPatch(1143).__Gen_Wrap_268(this, group, alphaTarget, activeTarget);
			}
			return new <TransitionFade>d__4(0)
			{
				<>4__this = this,
				group = group,
				alphaTarget = alphaTarget,
				activeTarget = activeTarget
			};
		}
	}
}

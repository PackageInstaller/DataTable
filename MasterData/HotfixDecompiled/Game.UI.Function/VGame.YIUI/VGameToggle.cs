namespace VGame.YIUI
{
	[AddComponentMenu("YIUI/VGameToggle")]
	public class VGameToggle : Button, IAnimationClipSource
	{
		[CompilerGenerated]
		private sealed class <DelayApplyUnselectedState>d__28 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public float delay;

			public VGameToggle <>4__this;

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
			public <DelayApplyUnselectedState>d__28(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 5;
				VGameToggle vGameToggle = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 8:
						if (!vGameToggle.m_IsOn)
						{
							num = 1;
							break;
						}
						goto IL_0139;
					case 7:
						((UIStateBinder)(vGameToggle.m_UIStateBinder)).ApplyState((1));
						goto IL_0123;
					default:
						num2 = <>1__state;
						vGameToggle = <>4__this;
						num = ((num2 != 0) ? 2 : 6);
						break;
					case 0:
						<>1__state = -1;
						vGameToggle.m_DeselectAnimPending = (byte)(0) != 0;
						if ((UnityEngine.Object)(vGameToggle.m_UIStateBinder) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_0123;
					case 6:
						<>1__state = -1;
						<>2__current = new WaitForSeconds(delay);
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 1:
						((VGameToggle)(vGameToggle)).PlayAnimatorHoverState(((vGameToggle.m_PointerInside ? ((byte)1) : ((byte)0))) != 0);
						goto IL_0139;
					case 9:
						vGameToggle.m_ApplyStateCoroutine = null;
						if (vGameToggle.playAnimatorTrigger)
						{
							num = 8;
							break;
						}
						goto IL_0139;
					case 2:
						num = ((num2 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 0);
						break;
					case 3:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 4:
						{
							return (byte)(0) != 0;
						}
						IL_0139:
						num = 4;
						break;
						IL_0123:
						num = 9;
						break;
					}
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

		[CompilerGenerated]
		private sealed class <ReleasePlayableAfter>d__37 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public float delay;

			public VGameToggle <>4__this;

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
			public <ReleasePlayableAfter>d__37(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private unsafe bool MoveNext()
			{
				int num = 14;
				VGameToggle vGameToggle = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						return (byte)(0) != 0;
					case 1:
						if ((vGameToggle.m_CurrentPlayable).IsValid())
						{
							num = 4;
							break;
						}
						goto IL_0078;
					case 4:
						(vGameToggle.m_CurrentPlayable).SetTime((delay));
						((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref vGameToggle.m_PlayableGraph)))->Evaluate((1913848805));
						goto IL_0078;
					case 5:
						(vGameToggle.m_CurrentPlayable).Destroy();
						vGameToggle.m_CurrentPlayable = default;
						goto IL_0173;
					case 8:
						<>2__current = new WaitForSeconds(delay);
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 12:
						if ((vGameToggle.m_CurrentPlayable).IsValid())
						{
							num = 5;
							break;
						}
						goto IL_0173;
					case 10:
						return (byte)(0) != 0;
					case 7:
						vGameToggle.m_ReleasePlayableCoroutine = null;
						num = ((!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref vGameToggle.m_PlayableGraph)))->IsValid()) ? 10 : 1);
						break;
					default:
						num2 = <>1__state;
						vGameToggle = <>4__this;
						num = ((num2 == 0) ? 3 : 11);
						break;
					case 2:
						if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref vGameToggle.m_PlayableGraph)))->IsPlaying())
						{
							num = 16;
							break;
						}
						goto IL_008b;
					case 0:
						(vGameToggle.m_PlayableOutput).SetSourcePlayable((Playable.Null));
						goto IL_0096;
					case 11:
						num = ((num2 == (1)) ? 9 : 6);
						break;
					case 16:
						((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref vGameToggle.m_PlayableGraph)))->Stop();
						goto IL_008b;
					case 3:
						<>1__state = -1;
						if (delay > 1913848805)
						{
							num = 8;
							break;
						}
						goto IL_021b;
					case 9:
						<>1__state = -1;
						goto IL_021b;
					case 15:
						if ((vGameToggle.m_PlayableOutput).IsOutputValid())
						{
							num = 0;
							break;
						}
						goto IL_0096;
					case 13:
						{
							return (byte)(0) != 0;
						}
						IL_021b:
						num = 7;
						break;
						IL_0078:
						num = 15;
						break;
						IL_0096:
						num = 12;
						break;
						IL_008b:
						num = 13;
						break;
						IL_0173:
						num = 2;
						break;
					}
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
		private bool enableBtnAudio = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		[HideInInspector]
		public int btnAudioId;

		[SerializeField]
		private bool playBtnAnim = (byte)(1) != 0;

		[SerializeField]
		private AnimationClip btnAnimStartTime;

		[SerializeField]
		private AnimationClip btnAnimEndTime;

		[SerializeField]
		private bool playAnimatorTrigger;

		private UIStateBinder m_UIStateBinder;

		private Animator m_Animator;

		private PlayableGraph m_PlayableGraph;

		private AnimationPlayableOutput m_PlayableOutput;

		private Playable m_CurrentPlayable;

		private Coroutine m_ApplyStateCoroutine;

		private Coroutine m_ReleasePlayableCoroutine;

		private bool m_IsOn;

		private bool m_PointerInside;

		private bool m_DeselectAnimPending;

		private bool m_SuppressAnimOnce;

		private static readonly int TriggerNormal = Animator.StringToHash((string)("Normal"));

		private static readonly int TriggerHighlighted = Animator.StringToHash((string)("Highlighted"));

		private static readonly int TriggerPressed = Animator.StringToHash((string)("Pressed"));

		private static readonly int TriggerSelected = Animator.StringToHash((string)("Selected"));

		public bool isOn
		{
			get
			{
				return m_IsOn;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (m_IsOn == value)
						{
							return;
						}
						break;
					case 0:
						((VGameToggle)(this)).ApplyUIState(((value ? ((byte)1) : ((byte)0))) != 0);
						m_IsOn = value;
						return;
					}
					num = 0;
				}
			}
		}

		public void SuppressNextAnimOnce()
		{
			m_SuppressAnimOnce = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public void RefreshSelectLookSilently()
		{
			int num = 0;
			Animator animator3 = default;
			Animator animator = default;
			object obj = default;
			while (true)
			{
				Animator animator4;
				string text;
				switch (num)
				{
				case 1:
					((MonoBehaviour)(this)).StopCoroutine((Coroutine)(m_ApplyStateCoroutine));
					m_ApplyStateCoroutine = null;
					goto IL_00f6;
				case 3:
					animator4 = animator3;
					text = "Selected";
					goto IL_0134;
				case 7:
					if (!(UnityEngine.Object)(m_Animator) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				default:
					m_SuppressAnimOnce = (byte)(0) != 0;
					if (m_ApplyStateCoroutine != null)
					{
						num = 1;
						break;
					}
					goto IL_00f6;
				case 4:
					animator4 = animator3;
					text = "Pressed";
					goto IL_0134;
				case 8:
				{
					((VGameToggle)(this)).ResetAnimatorTriggers();
					Animator animator2 = m_Animator;
					if (!m_IsOn)
					{
						animator3 = animator2;
						num = 3;
					}
					else
					{
						animator3 = animator2;
						num = 4;
					}
					break;
				}
				case 5:
					if (((Behaviour)(m_Animator)).isActiveAndEnabled)
					{
						num = 8;
						break;
					}
					return;
				case 2:
					m_DeselectAnimPending = (byte)(0) != 0;
					if (playAnimatorTrigger)
					{
						num = 7;
						break;
					}
					return;
				case 6:
					{
						((Animator)(animator)).Play((string)(obj), (0), (1908845755));
						return;
					}
					IL_00f6:
					num = 2;
					break;
					IL_0134:
					obj = text;
					animator = animator4;
					num = 6;
					break;
				}
			}
		}

		public void GetAnimationClips(List<AnimationClip> clips)
		{
			if (clips == null)
			{
				return;
			}
						goto __obf_state_35_default;
			__obf_state_35_1:
				clips.Add(btnAnimStartTime);
				goto IL_00ad;
			__obf_state_35_default:
				if ((UnityEngine.Object)(btnAnimStartTime) != (UnityEngine.Object)(null))
				{
					goto __obf_state_35_5;
				}
				goto IL_00ad;
			__obf_state_35_0:
				clips.Add(btnAnimEndTime);
				return;
			__obf_state_35_2:
				if (!clips.Contains(btnAnimEndTime))
				{
					goto __obf_state_35_0;
				}
				return;
			__obf_state_35_3:
				if ((UnityEngine.Object)(btnAnimEndTime) != (UnityEngine.Object)(null))
				{
					goto __obf_state_35_2;
				}
				return;
			__obf_state_35_5:
				{
					if (!clips.Contains(btnAnimStartTime))
					{
						goto __obf_state_35_1;
					}
					goto IL_00ad;
				}
			IL_00ad:
				goto __obf_state_35_3;


		}

		private void ApplyUIState(bool isSelected)
		{
			int num = 11;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(btnAnimEndTime) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0151;
				case 4:
					if (num2 > 269102542)
					{
						num = 1;
						break;
					}
					goto IL_0334;
				case 12:
					num4 = ((AnimationClip)(btnAnimEndTime)).length;
					goto IL_037e;
				case 19:
					if ((UnityEngine.Object)(btnAnimEndTime) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_023d;
				case 2:
					num2 = ((AnimationClip)(btnAnimEndTime)).length;
					goto IL_023d;
				case 18:
					((VGameToggle)(this)).PlayAnimatorSelectState((((byte)(1))) != 0);
					return;
				case 1:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						num = 20;
						break;
					}
					goto IL_0334;
				case 8:
					m_DeselectAnimPending = (byte)(1) != 0;
					m_ApplyStateCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((VGameToggle)(this)).DelayApplyUnselectedState((num2))));
					return;
				case 5:
					if (((AnimationClip)(btnAnimEndTime)).length > num2)
					{
						num = 2;
						break;
					}
					goto IL_023d;
				case 9:
					((VGameToggle)(this)).PlayAnimatorSelectState((((byte)(0))) != 0);
					goto IL_01d4;
				case 17:
					((MonoBehaviour)(this)).StopCoroutine((Coroutine)(m_ApplyStateCoroutine));
					m_ApplyStateCoroutine = null;
					goto IL_030a;
				case 14:
					((UIStateBinder)(m_UIStateBinder)).ApplyState((0));
					goto IL_034a;
				case 3:
					if ((UnityEngine.Object)(m_UIStateBinder) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_034a;
				case 7:
					((VGameToggle)(this)).PlayToggleAnimation((((byte)(1))) != 0);
					if (playAnimatorTrigger)
					{
						num = 18;
						break;
					}
					return;
				case 20:
					if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
					{
						num = 8;
						break;
					}
					goto IL_0334;
				case 16:
					((UIStateBinder)(m_UIStateBinder)).ApplyState((1));
					return;
				default:
					if (m_ApplyStateCoroutine != null)
					{
						num = 17;
						break;
					}
					goto IL_030a;
				case 13:
					((VGameToggle)(this)).PlayToggleAnimation((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (playAnimatorTrigger)
					{
						num = 9;
						break;
					}
					goto IL_01d4;
				case 15:
					if (playBtnAnim)
					{
						num = 0;
						break;
					}
					goto IL_0151;
				case 10:
					num2 = num3;
					if (playAnimatorTrigger)
					{
						num = 19;
						break;
					}
					goto IL_023d;
				case 6:
					{
						m_DeselectAnimPending = (byte)(0) != 0;
						if ((UnityEngine.Object)(m_UIStateBinder) != (UnityEngine.Object)(null))
						{
							num = 16;
							break;
						}
						return;
					}
					IL_0151:
					num4 = 1913848805;
					goto IL_037e;
					IL_023d:
					num = 13;
					break;
					IL_034a:
					num = 7;
					break;
					IL_030a:
					num = ((!isSelected) ? 15 : 3);
					break;
					IL_037e:
					num3 = num4;
					num = 10;
					break;
					IL_01d4:
					num = 4;
					break;
					IL_0334:
					num = 6;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<DelayApplyUnselectedState>d__28))]
		private IEnumerator DelayApplyUnselectedState(float delay)
		{
			return new <DelayApplyUnselectedState>d__28(0)
			{
				<>4__this = this,
				delay = delay
			};
		}

		private void ResetAnimatorTriggers()
		{
			((Animator)(m_Animator)).ResetTrigger((TriggerNormal));
			((Animator)(m_Animator)).ResetTrigger((TriggerHighlighted));
			((Animator)(m_Animator)).ResetTrigger((TriggerPressed));
			((Animator)(m_Animator)).ResetTrigger((TriggerSelected));
		}

		private void PlayAnimatorHoverState(bool highlighted)
		{
			int num = 0;
			Animator animator3 = default;
			Animator animator = default;
			object obj = default;
			while (true)
			{
				Animator animator2;
				string text;
				switch (num)
				{
				case 6:
					animator2 = animator3;
					text = "Normal";
					goto IL_00c7;
				case 5:
					if (((Selectable)(this)).IsInteractable())
					{
						num = 4;
						break;
					}
					return;
				case 4:
				{
					((VGameToggle)(this)).ResetAnimatorTriggers();
					Animator animator4 = m_Animator;
					if (!highlighted)
					{
						animator3 = animator4;
						num = 6;
					}
					else
					{
						animator3 = animator4;
						num = 1;
					}
					break;
				}
				case 1:
					animator2 = animator3;
					text = "Highlighted";
					goto IL_00c7;
				case 3:
					if (((Behaviour)(m_Animator)).isActiveAndEnabled)
					{
						num = 5;
						break;
					}
					return;
				default:
					if (!(UnityEngine.Object)(m_Animator) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					{
						((Animator)(animator)).Play((string)(obj), (ExprUtility.Multiply((-1691519837), (0))), (1913848805));
						return;
					}
					IL_00c7:
					obj = text;
					animator = animator2;
					num = 2;
					break;
				}
			}
		}

		private void PlayAnimatorSelectState(bool isSelected)
		{
			int num;
			if (isSelected)
			{
				num = 12;
				goto IL_0008;
			}
			goto IL_0097;
			IL_0097:
			num = 8;
			goto IL_0008;
			IL_0008:
			Animator animator3 = default;
			object obj3 = default;
			int num7 = default;
			Animator animator7 = default;
			object obj4 = default;
			bool flag = default;
			Animator animator5 = default;
			int num5 = default;
			Animator animator = default;
			object obj = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				Animator animator2;
				object obj2;
				int num6;
				float num8;
				int num4;
				Animator animator6;
				string text;
				switch (num)
				{
				case 11:
					animator2 = animator3;
					obj2 = obj3;
					num6 = num7;
					num8 = 1908845755;
					goto IL_0204;
				case 10:
					num4 = (((((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01af;
				case 9:
					if (!((Behaviour)(m_Animator)).isActiveAndEnabled)
					{
						return;
					}
					num = 4;
					continue;
				case 8:
					if (!m_SuppressAnimOnce)
					{
						num = 3;
						continue;
					}
					goto IL_0063;
				case 2:
					animator2 = animator3;
					obj2 = obj3;
					num6 = num7;
					num8 = 1913848805;
					goto IL_0204;
				case 0:
				{
					Animator animator8 = animator7;
					object obj5 = obj4;
					int num9 = 0;
					if (!flag)
					{
						num7 = num9;
						obj3 = obj5;
						animator3 = animator8;
						num = 2;
					}
					else
					{
						num7 = num9;
						obj3 = obj5;
						animator3 = animator8;
						num = 11;
					}
					continue;
				}
				case 7:
					animator6 = animator5;
					text = "Selected";
					goto IL_01d3;
				case 3:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						num = 10;
						continue;
					}
					goto IL_0063;
				case 5:
					animator6 = animator5;
					text = "Pressed";
					goto IL_01d3;
				case 4:
				{
					((VGameToggle)(this)).ResetAnimatorTriggers();
					Animator animator4 = m_Animator;
					if (!isSelected)
					{
						animator5 = animator4;
						num = 7;
					}
					else
					{
						animator5 = animator4;
						num = 5;
					}
					continue;
				}
				case 6:
					flag = (byte)num5 != 0;
					m_SuppressAnimOnce = (byte)(0) != 0;
					if (!(UnityEngine.Object)(m_Animator) == (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					return;
				case 1:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01af;
				case 13:
					{
						((Animator)(animator)).Play((string)(obj), (num2), (num3));
						return;
					}
					IL_0063:
					num = 1;
					continue;
					IL_0204:
					num3 = num8;
					num2 = num6;
					obj = obj2;
					animator = animator2;
					num = 13;
					continue;
					IL_01d3:
					obj4 = text;
					animator7 = animator6;
					num = 0;
					continue;
					IL_01af:
					num5 = num4;
					num = 6;
					continue;
				}
				break;
			}
			m_DeselectAnimPending = (byte)(0) != 0;
			goto IL_0097;
		}

		public override void OnPointerEnter(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					if (!m_IsOn)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					((Animator)(m_Animator)).SetTrigger((TriggerHighlighted));
					return;
				case 2:
					if ((UnityEngine.Object)(m_Animator) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					if (!m_DeselectAnimPending)
					{
						num = 2;
						continue;
					}
					return;
				}
				((Selectable)(this)).OnPointerEnter((PointerEventData)(eventData));
				m_PointerInside = (byte)(1) != 0;
				if (playAnimatorTrigger)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					if (!m_IsOn)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					if ((UnityEngine.Object)(m_Animator) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					if (!m_DeselectAnimPending)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					((Animator)(m_Animator)).SetTrigger((TriggerNormal));
					return;
				}
				((Selectable)(this)).OnPointerExit((PointerEventData)(eventData));
				m_PointerInside = (byte)(0) != 0;
				if (playAnimatorTrigger)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void PlayToggleAnimation(bool isSelected)
		{
			int num = 1;
			AnimationClip animationClip = default;
			AnimationClip animationClip3 = default;
			while (true)
			{
				AnimationClip animationClip2;
				switch (num)
				{
				case 0:
					animationClip = animationClip3;
					if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 3:
					animationClip2 = btnAnimEndTime;
					goto IL_0069;
				default:
					if (!playBtnAnim)
					{
						return;
					}
					if (isSelected)
					{
						animationClip2 = btnAnimStartTime;
						goto IL_0069;
					}
					num = 3;
					break;
				case 2:
					{
						((VGameToggle)(this)).PlayClipViaPlayable((AnimationClip)(animationClip));
						return;
					}
					IL_0069:
					animationClip3 = animationClip2;
					num = 0;
					break;
				}
			}
		}

		private unsafe void EnsurePlayableGraph()
		{
						goto __obf_state_36_default;
			__obf_state_36_default:
				if ((UnityEngine.Object)(m_Animator) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_36_1;
			__obf_state_36_1:
				if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_PlayableGraph)))->IsValid())
				{
					return;
				}
				goto __obf_state_36_2;
			__obf_state_36_2:
				m_PlayableGraph = PlayableGraph.Create((string)("VGameToggle_" + ((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name));
				((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_PlayableGraph)))->SetTimeUpdateMode((DirectorUpdateMode)(1));
				m_PlayableOutput = AnimationPlayableOutput.Create((m_PlayableGraph), (string)("AnimOutput"), (Animator)(m_Animator));
				return;


		}

		private unsafe void PlayClipViaPlayable(AnimationClip clip)
		{
						goto __obf_state_37_default;
			__obf_state_37_4:
				(m_CurrentPlayable).Destroy();
				m_CurrentPlayable = default;
				goto IL_0079;
			__obf_state_37_10:
				if (m_ReleasePlayableCoroutine != null)
				{
					goto __obf_state_37_1;
				}
				goto IL_00d2;
			__obf_state_37_0:
				if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
				{
					goto __obf_state_37_5;
				}
				return;
			__obf_state_37_3:
				((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_PlayableGraph)))->Play();
				goto IL_00dd;
			__obf_state_37_7:
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					goto __obf_state_37_0;
				}
				return;
			__obf_state_37_2:
				if ((UnityEngine.Object)(m_Animator) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_37_11;
			__obf_state_37_1:
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(m_ReleasePlayableCoroutine));
				m_ReleasePlayableCoroutine = null;
				goto IL_00d2;
			__obf_state_37_default:
				if ((UnityEngine.Object)(clip) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_37_2;
			__obf_state_37_11:
				((VGameToggle)(this)).EnsurePlayableGraph();
				if (!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_PlayableGraph)))->IsValid())
				{
					return;
				}
				goto __obf_state_37_10;
			__obf_state_37_9:
				if ((m_CurrentPlayable).IsValid())
				{
					goto __obf_state_37_4;
				}
				goto IL_0079;
			__obf_state_37_5:
				m_ReleasePlayableCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((VGameToggle)(this)).ReleasePlayableAfter((((AnimationClip)(clip)).length))));
				return;
			__obf_state_37_8:
				{
					AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create((m_PlayableGraph), (AnimationClip)(clip));
					(animationClipPlayable).SetTime((1124146265));
					(animationClipPlayable).SetDuration((((AnimationClip)(clip)).length));
					(m_PlayableOutput).SetSourcePlayable((animationClipPlayable));
					m_CurrentPlayable = (Playable)(animationClipPlayable);
					if (!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_PlayableGraph)))->IsPlaying())
					{
						goto __obf_state_37_3;
					}
					goto IL_00dd;
				}
			IL_00dd:
				goto __obf_state_37_7;
			IL_0079:
				goto __obf_state_37_8;
			IL_00d2:
				goto __obf_state_37_9;


		}

		[IteratorStateMachine(typeof(<ReleasePlayableAfter>d__37))]
		private IEnumerator ReleasePlayableAfter(float delay)
		{
			return new <ReleasePlayableAfter>d__37(0)
			{
				<>4__this = this,
				delay = delay
			};
		}

		private void Reset()
		{
		}

		private void OnValidate()
		{
		}

		private void InitializeUIStateBinderStates()
		{
			int num = 3;
			UIStateBinder uIStateBinder = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					uIStateBinder.savedStates.Add(new UIStateBinder.SavedState
					{
						stateName = "Selected status"
					});
					uIStateBinder.savedStates.Add(new UIStateBinder.SavedState
					{
						stateName = "Unselected status"
					});
					return;
				case 4:
					if (uIStateBinder.savedStates == null)
					{
						num = 2;
						continue;
					}
					goto IL_008d;
				case 2:
					uIStateBinder.savedStates = new List<UIStateBinder.SavedState>();
					goto IL_008d;
				case 5:
					if (uIStateBinder.savedStates != null)
					{
						num = 1;
						continue;
					}
					goto IL_00c8;
				case 1:
					{
						if (uIStateBinder.savedStates.Count == 0)
						{
							goto IL_00c8;
						}
						return;
					}
					IL_008d:
					num = 0;
					continue;
					IL_00c8:
					num = 4;
					continue;
				}
				uIStateBinder = ((UnityEngine.Component)(this)).GetComponent<UIStateBinder>();
				if ((UnityEngine.Object)(uIStateBinder) != (UnityEngine.Object)(null))
				{
					num = 5;
					continue;
				}
				return;
			}
		}

		protected override void Awake()
		{
			int num = 4;
			UIStateBinder uIStateBinder2 = default;
			UIStateBinder uIStateBinder4 = default;
			int num3 = default;
			YIUIClickEffect yIUIClickEffect = default;
			while (true)
			{
				UIStateBinder uIStateBinder;
				int num2;
				switch (num)
				{
				case 1:
					m_UIStateBinder = ((UnityEngine.Component)(this)).GetComponent<UIStateBinder>();
					if (playAnimatorTrigger)
					{
						num = 8;
						break;
					}
					goto IL_012b;
				case 11:
				{
					UIStateBinder uIStateBinder3 = m_UIStateBinder;
					if (!m_IsOn)
					{
						uIStateBinder2 = uIStateBinder3;
						num = 5;
					}
					else
					{
						uIStateBinder2 = uIStateBinder3;
						num = 9;
					}
					break;
				}
				case 6:
					((UIStateBinder)(uIStateBinder4)).ApplyState((num3));
					return;
				case 3:
					((VGameToggle)(this)).InitializeUIStateBinderStates();
					if (!playBtnAnim)
					{
						num = 0;
						break;
					}
					goto IL_0120;
				case 2:
					m_Animator = ((UnityEngine.Component)(this)).GetOrAddComponent<Animator>();
					goto IL_00fd;
				case 5:
					uIStateBinder = uIStateBinder2;
					num2 = 1;
					goto IL_01ae;
				case 8:
					m_UIStateBinder = null;
					goto IL_012b;
				case 10:
					((Behaviour)(yIUIClickEffect)).enabled = ((playBtnAnim ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00f2;
				case 7:
					if ((UnityEngine.Object)(m_UIStateBinder) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					return;
				default:
					((Selectable)(this)).Awake();
					yIUIClickEffect = ((UnityEngine.Component)(this)).GetComponent<YIUIClickEffect>();
					if ((UnityEngine.Object)(yIUIClickEffect) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00f2;
				case 0:
					if (!playAnimatorTrigger)
					{
						goto IL_00fd;
					}
					goto IL_0120;
				case 9:
					{
						uIStateBinder = uIStateBinder2;
						num2 = 0;
						goto IL_01ae;
					}
					IL_00f2:
					num = 1;
					break;
					IL_01ae:
					num3 = num2;
					uIStateBinder4 = uIStateBinder;
					num = 6;
					break;
					IL_00fd:
					num = 7;
					break;
					IL_012b:
					num = 3;
					break;
					IL_0120:
					num = 2;
					break;
				}
			}
		}

		protected unsafe override void OnDestroy()
		{
						goto __obf_state_38_default;
			__obf_state_38_1:
				((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_PlayableGraph)))->Destroy();
				return;
			__obf_state_38_default:
				((UIBehaviour)(this)).OnDestroy();
				if ((m_CurrentPlayable).IsValid())
				{
					goto __obf_state_38_0;
				}
				goto IL_0057;
			__obf_state_38_2:
				if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_PlayableGraph)))->IsValid())
				{
					goto __obf_state_38_1;
				}
				return;
			__obf_state_38_0:
				{
					(m_CurrentPlayable).Destroy();
					m_CurrentPlayable = default;
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_38_2;


		}

		public override void OnPointerClick(PointerEventData eventData)
		{
						goto __obf_state_39_default;
			__obf_state_39_5:
				if (btnAudioId == 0)
				{
					goto __obf_state_39_3;
				}
				goto IL_0067;
			__obf_state_39_0:
				((YIUIEventInterface)(YIUIEventInterface.Instance)).PlaySound((btnAudioId));
				goto IL_0026;
			__obf_state_39_default:
				if (((PointerEventData)(eventData)).button != PointerEventData.InputButton.Left)
				{
					return;
				}
				goto __obf_state_39_1;
			__obf_state_39_3:
				btnAudioId = 9999;
				goto IL_0067;
			__obf_state_39_1:
				if (enableBtnAudio)
				{
					goto __obf_state_39_5;
				}
				goto IL_0026;
			__obf_state_39_4:
				{
					((Button)(this)).OnPointerClick((PointerEventData)(eventData));
					return;
				}
			IL_0067:
				goto __obf_state_39_0;
			IL_0026:
				goto __obf_state_39_4;


		}
	}
}

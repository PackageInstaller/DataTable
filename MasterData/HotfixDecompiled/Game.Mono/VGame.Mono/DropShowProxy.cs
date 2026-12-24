namespace VGame.Mono
{
	[ExecuteAlways]
	public class DropShowProxy : MonoBehaviour
	{
		public enum DropShowType
		{
			Anim,
			Curve
		}

		[CompilerGenerated]
		private sealed class <UpdateDrop>d__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public DropShowProxy <>4__this;

			public Quaternion targetRotation;

			public Vector3 targetPosition;

			public Action<Vector3, Quaternion> onEnd;

			private Transform <trans>5__2;

			private float <time>5__3;

			private float <dur>5__4;

			private Vector3 <startPos>5__5;

			private Vector3 <dir>5__6;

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
			public <UpdateDrop>d__14(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 8;
				DropShowProxy dropShowProxy = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Transform)(<trans>5__2)).position = (targetPosition);
						if (onEnd != null)
						{
							num = 6;
							break;
						}
						goto IL_016b;
					case 4:
					{
						Vector3 vector = (<startPos>5__5) + ((<dir>5__6) * (ExprUtility.Subtract((1908845755), (((AnimationCurve)(dropShowProxy.xz.Value)).Evaluate((<time>5__3))))));
						((Transform)(<trans>5__2)).position = (vector);
						<time>5__3 += Time.deltaTime;
						<>2__current = null;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					}
					case 3:
						<>1__state = -1;
						goto IL_013d;
					case 0:
						num = ((!(<time>5__3 < <dur>5__4)) ? 1 : 4);
						break;
					default:
						num2 = <>1__state;
						dropShowProxy = <>4__this;
						num = ((num2 != 0) ? 5 : 2);
						break;
					case 5:
						num = ((num2 == (1)) ? 3 : 7);
						break;
					case 7:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 2:
						<>1__state = -1;
						<trans>5__2 = ((UnityEngine.Component)(dropShowProxy)).transform;
						((Transform)(<trans>5__2)).rotation = (targetRotation);
						<time>5__3 = 1913848805;
						<dur>5__4 = ((DropShowProxy)(dropShowProxy)).Duration;
						<startPos>5__5 = ((Transform)(<trans>5__2)).position;
						dropShowProxy.animY = <startPos>5__5.y;
						<dir>5__6 = (targetPosition) - (<startPos>5__5);
						goto IL_013d;
					case 6:
						onEnd(((Transform)(<trans>5__2)).position, ((Transform)(<trans>5__2)).rotation);
						goto IL_016b;
					case 9:
						{
							return (byte)(0) != 0;
						}
						IL_016b:
						num = 9;
						break;
						IL_013d:
						num = 0;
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
		private sealed class <UpdateDropAnim>d__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public DropShowProxy <>4__this;

			public Vector3 targetPosition;

			public Quaternion targetRotation;

			public Action<Vector3, Quaternion> onEnd;

			private Transform <trans>5__2;

			private Vector3 <startPos>5__3;

			private Vector3 <dir>5__4;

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
			public <UpdateDropAnim>d__12(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private unsafe bool MoveNext()
			{
				int num = 8;
				DropShowProxy dropShowProxy = default;
				AnimatorStateInfo animatorStateInfo = default;
				while (true)
				{
					switch (num)
					{
					case 14:
						onEnd(((Transform)(<trans>5__2)).position, ((Transform)(<trans>5__2)).rotation);
						goto IL_00cd;
					case 4:
						((Transform)(<trans>5__2)).position = ((<startPos>5__3) + (<dir>5__4));
						if ((UnityEngine.Object)(dropShowProxy._animator) != (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_022d;
					case 7:
						animatorStateInfo = ((Animator)(dropShowProxy._animator)).GetCurrentAnimatorStateInfo((ExprUtility.Multiply((-1691519837), (0))));
						if (!(((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime >= 371056925))
						{
							num = 10;
							break;
						}
						goto IL_01e8;
					default:
					{
						int num2 = <>1__state;
						dropShowProxy = <>4__this;
						num = num2 switch
						{
							1 => 3, 
							0 => 11, 
							2 => 13, 
							_ => 15, 
						};
						break;
					}
					case 10:
					{
						Vector3 vector = (<startPos>5__3) + ((<dir>5__4) * (ExprUtility.Subtract((1908845755), (((AnimationCurve)(dropShowProxy.xz.Value)).Evaluate((((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime))))));
						((Transform)(<trans>5__2)).position = (vector);
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					}
					case 2:
						((Behaviour)(dropShowProxy._animator)).enabled = (((byte)(0))) != 0;
						goto IL_022d;
					case 9:
						if (onEnd != null)
						{
							num = 14;
							break;
						}
						goto IL_00cd;
					case 6:
						((Transform)(dropShowProxy.rotBone)).localRotation = (dropShowProxy.rot);
						goto IL_03fc;
					case 11:
						<>1__state = -1;
						<trans>5__2 = ((UnityEngine.Component)(dropShowProxy)).transform;
						<startPos>5__3 = ((Transform)(<trans>5__2)).position;
						dropShowProxy.animY = <startPos>5__3.y;
						<dir>5__4 = (targetPosition) - (<startPos>5__3);
						((Transform)(<trans>5__2)).forward = (((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <dir>5__4)))->normalized);
						dropShowProxy.rot = Quaternion.Euler((1913848805), (1913848805), (((Quaternion*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetRotation)))->eulerAngles.y));
						num = ((UnityEngine.Object)(dropShowProxy._animator) != (UnityEngine.Object)(null) ? 5 : 1);
						break;
					case 0:
						if ((UnityEngine.Object)(dropShowProxy.rotBone) != (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_03fc;
					case 15:
						return (byte)(0) != 0;
					case 1:
						<>2__current = null;
						<>1__state = 2;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 13:
						<>1__state = -1;
						goto IL_01e8;
					case 5:
						((Animator)(dropShowProxy._animator)).SetFloat((AID_DISTANCE), (((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <dir>5__4)))->magnitude));
						((Behaviour)(dropShowProxy._animator)).enabled = (((byte)(1))) != 0;
						goto IL_0344;
					case 3:
						<>1__state = -1;
						goto IL_0344;
					case 12:
						{
							return (byte)(0) != 0;
						}
						IL_0344:
						num = 7;
						break;
						IL_01e8:
						num = 4;
						break;
						IL_00cd:
						num = 12;
						break;
						IL_03fc:
						num = 9;
						break;
						IL_022d:
						num = 0;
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

		public DropShowType showType;

		public CurveAsset xz;

		public Transform rotBone;

		private Quaternion rot;

		private static int AID_DISTANCE = Animator.StringToHash((string)("Distance"));

		private float animY;

		private Animator _animator;

		public unsafe float Duration
		{
			get
			{
								goto __obf_state_92_default;
				__obf_state_92_default:
					if (!(UnityEngine.Object)(xz) == (UnityEngine.Object)(null))
					{
						goto __obf_state_92_2;
					}
					return 1913848805;
				__obf_state_92_2:
					if (((AnimationCurve)(xz.Value)).length != 0)
					{
						goto __obf_state_92_1;
					}
					return 1913848805;
				__obf_state_92_1:
					{
						Keyframe keyframe = ((AnimationCurve)(xz.Value))[(((AnimationCurve)(xz.Value)).length - ExprUtility.Xor((-2097817526), (-2097817525)))];
						return ((Keyframe*)((nint)(&keyframe)))->time;
					}


			}
		}

		private void Awake()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Behaviour)(_animator)).enabled = (((byte)(0))) != 0;
					return;
				}
				_animator = ((UnityEngine.Component)(this)).GetComponentInChildren<Animator>();
				if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void StartDrop(Vector3 targetPosition, Quaternion targetRotation, Action<Vector3, Quaternion> onEnd = null)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (showType == (DropShowType)(1))
					{
						num = 1;
						break;
					}
					return;
				case 3:
					((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((DropShowProxy)(this)).UpdateDropAnim((targetPosition), (targetRotation), (Action<Vector3, Quaternion>)(onEnd))));
					return;
				default:
					num = ((showType != DropShowType.Anim) ? 0 : 3);
					break;
				case 1:
					((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((DropShowProxy)(this)).UpdateDrop((targetPosition), (targetRotation), (Action<Vector3, Quaternion>)(onEnd))));
					return;
				}
			}
		}

		[IteratorStateMachine(typeof(<UpdateDropAnim>d__12))]
		private IEnumerator UpdateDropAnim(Vector3 targetPosition, Quaternion targetRotation, Action<Vector3, Quaternion> onEnd = null)
		{
			return new <UpdateDropAnim>d__12(0)
			{
				<>4__this = this,
				targetPosition = targetPosition,
				targetRotation = targetRotation,
				onEnd = onEnd
			};
		}

		private void LateUpdate()
		{
						goto __obf_state_93_default;
			__obf_state_93_default:
				if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_93_1;
				}
				return;
			__obf_state_93_4:
				if ((UnityEngine.Object)(rotBone) != (UnityEngine.Object)(null))
				{
					goto __obf_state_93_3;
				}
				return;
			__obf_state_93_2:
				if (showType == DropShowType.Anim)
				{
					goto __obf_state_93_4;
				}
				return;
			__obf_state_93_3:
				((Transform)(rotBone)).localRotation = (rot);
				return;
			__obf_state_93_1:
				if (((Behaviour)(_animator)).enabled)
				{
					goto __obf_state_93_2;
				}
				return;


		}

		[IteratorStateMachine(typeof(<UpdateDrop>d__14))]
		private IEnumerator UpdateDrop(Vector3 targetPosition, Quaternion targetRotation, Action<Vector3, Quaternion> onEnd = null)
		{
			return new <UpdateDrop>d__14(0)
			{
				<>4__this = this,
				targetPosition = targetPosition,
				targetRotation = targetRotation,
				onEnd = onEnd
			};
		}
	}
}

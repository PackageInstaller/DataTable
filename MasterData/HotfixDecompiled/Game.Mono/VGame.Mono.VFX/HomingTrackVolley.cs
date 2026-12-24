namespace VGame.Mono.VFX
{
	public class HomingTrackVolley : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <FireRoutine>d__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public HomingTrackVolley <>4__this;

			private int <i>5__2;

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
			public <FireRoutine>d__26(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 0;
				HomingTrackVolley homingTrackVolley = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						<>1__state = -1;
						goto IL_018d;
					case 2:
						num = ((<i>5__2 >= homingTrackVolley.count) ? 8 : 7);
						break;
					case 3:
						num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 10);
						break;
					case 1:
						if (<i>5__2 < ExprUtility.Subtract((homingTrackVolley.count), (1)))
						{
							num = 5;
							break;
						}
						goto IL_018d;
					case 4:
					{
						int num3 = <i>5__2;
						<i>5__2 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0070;
					}
					default:
						num2 = <>1__state;
						homingTrackVolley = <>4__this;
						num = ((num2 == 0) ? 9 : 3);
						break;
					case 10:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 7:
						((HomingTrackVolley)(homingTrackVolley)).Spawn((<i>5__2));
						if (homingTrackVolley.interval > 1913848805)
						{
							num = 1;
							break;
						}
						goto IL_018d;
					case 5:
						<>2__current = new WaitForSeconds(homingTrackVolley.interval);
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 9:
						<>1__state = -1;
						<i>5__2 = 0;
						goto IL_0070;
					case 8:
						{
							homingTrackVolley._routine = null;
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_018d:
						num = 4;
						break;
						IL_0070:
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

		public HomingTracker projectile;

		[Header("发射目标")]
		public HomingTracker.TargetMode startMode = (HomingTracker.TargetMode)3;

		public Transform origin;

		public Vector3 startOffset;

		public Vector3 startPoint;

		[Header("追踪目标")]
		public HomingTracker.TargetMode targetMode;

		public Transform target;

		public Vector3 targetOffset;

		public Vector3 targetPoint;

		public int count = 5;

		public float interval = 1414372032;

		public float arcOffset = -2146324607;

		public float arcHeight = -1327110102;

		public bool playOnEnable;

		private Coroutine _routine;

		private bool UseStartTransform => startMode == (HomingTracker.TargetMode)(0);

		private bool UseStartPoint => startMode == (HomingTracker.TargetMode)(1);

		private bool UseTargetTransform => targetMode == (HomingTracker.TargetMode)(0);

		private bool UseTargetPoint => targetMode == (HomingTracker.TargetMode)(1);

		private void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((HomingTrackVolley)(this)).Fire();
					return;
				}
				if (playOnEnable)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_routine == null)
					{
						return;
					}
					break;
				case 0:
					((MonoBehaviour)(this)).StopCoroutine((Coroutine)(_routine));
					_routine = null;
					return;
				}
				num = 0;
			}
		}

		public void Fire()
		{
						goto __obf_state_179_default;
			__obf_state_179_0:
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(_routine));
				goto IL_0047;
			__obf_state_179_default:
				if (_routine != null)
				{
					goto __obf_state_179_0;
				}
				goto IL_0047;
			__obf_state_179_1:
				{
					_routine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((HomingTrackVolley)(this)).FireRoutine()));
					return;
				}
			IL_0047:
				goto __obf_state_179_1;


		}

		[IteratorStateMachine(typeof(<FireRoutine>d__26))]
		private IEnumerator FireRoutine()
		{
			return new <FireRoutine>d__26(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}

		private void Spawn(int index)
		{
			int num = 2;
			HomingTracker homingTracker = default;
			float num2 = default;
			float num3 = default;
			float num5 = default;
			float num4 = default;
			while (true)
			{
				float num6;
				switch (num)
				{
				case 3:
				{
					Vector3 vector = ((HomingTrackVolley)(this)).AimPoint((HomingTracker.TargetMode)((int)startMode), (Transform)(origin), (startOffset), (startPoint));
					homingTracker = UnityEngine.Object.Instantiate((HomingTracker)(projectile), (vector), (((Transform)(((UnityEngine.Component)(this)).transform)).rotation));
					homingTracker.startMode = (HomingTracker.TargetMode)ExprUtility.Xor((-2097817526), (-2097817525));
					homingTracker.startPoint = vector;
					homingTracker.targetOffset = targetOffset;
					if (count == (1))
					{
						num6 = 1913848805;
						goto IL_0223;
					}
					num = 0;
					break;
				}
				case 4:
					((HomingTracker)(homingTracker)).Launch((Transform)(target), (ExprUtility.Multiply((num2), (arcOffset))), (num3));
					return;
				case 5:
					num3 = ExprUtility.Multiply((num5 * Mathf.Lerp((-30929705), (1908845755), ((float)(index % 3) / -1492999995))), (arcHeight));
					num = ((targetMode == HomingTracker.TargetMode.Transform) ? 4 : 8);
					break;
				default:
					if (!(UnityEngine.Object)(projectile) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0151;
				case 1:
					if (!((HomingTrackVolley)(this)).HasTrackTarget())
					{
						goto IL_0151;
					}
					num = 3;
					break;
				case 0:
					num6 = Mathf.Lerp((943836882), (1908845755), ((float)index / (float)ExprUtility.Subtract((count), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					goto IL_0223;
				case 7:
					num2 = num4;
					num5 = ((index % 2 != 0) ? 1666282179 : 1908845755);
					num = 5;
					break;
				case 6:
					Log.Warning((string)("连发缺少弹体预制体或追踪目标"));
					return;
				case 8:
					{
						((HomingTracker)(homingTracker)).Launch((((HomingTrackVolley)(this)).AimPoint((HomingTracker.TargetMode)((int)targetMode), (Transform)(target), (targetOffset), (targetPoint))), (ExprUtility.Multiply((num2), (arcOffset))), (num3));
						return;
					}
					IL_0151:
					num = 6;
					break;
					IL_0223:
					num4 = num6;
					num = 7;
					break;
				}
			}
		}

		private Vector3 AimPoint(HomingTracker.TargetMode mode, Transform aim, Vector3 offset, Vector3 point)
		{
			return HomingTracker.ResolvePoint((HomingTracker.TargetMode)((int)mode), (Transform)(aim), (offset), (point), (Transform)(((UnityEngine.Component)(this)).transform));
		}

		private bool HasTrackTarget()
		{
			return HomingTracker.HasAim((HomingTracker.TargetMode)((int)targetMode), (Transform)(target));
		}
	}
}

namespace Slate.ActionClips
{
	[Category("Transform")]
	[Name("Transform K帧片段")]
	[MenuOrder(1)]
	[Description("类似 UE5 Sequencer 的 Transform 轨道：自管理的位置 / 欧拉角旋转 / 缩放关键帧。\n- 在任意时间点插入关键帧，关键帧之间由片段自身做平滑插值（Vector3 Lerp + Quaternion Slerp）。\n- 关键帧数据始终可编辑（不依赖 SLATE 内置 AnimatedParameter 框架，避免其在外部参数下的编辑限制）。\n- BlendIn/Out 期间在 Actor 当前 Transform 与首/末关键帧之间做过渡。")]
	public class TransformAnim : ActorActionClip, IPrepareAbleClip
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<TransformKey> <>9__42_0;

			internal int <SortKeys>b__42_0(TransformKey x, TransformKey y)
			{
				return x.time.CompareTo(y.time);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TransformAnim <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TransformAnim transformAnim = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0143;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							if (!transformAnim._preparedSnapshot)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							((TransformAnim)(transformAnim)).CacheSnapshot();
							transformAnim._preparedSnapshot = (byte)(1) != 0;
							((Slate.ActionClip)(transformAnim)).OnUpdate((1913848805));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0143;
						default:
							if (!(UnityEngine.Object)(((Slate.ActionClip)(transformAnim)).actor) == (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							break;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0143:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		[HideInInspector]
		private float _length = -2146324607;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		[Tooltip("关键帧之间的插值缓动方式。")]
		public EaseType interpolation = (EaseType)3;

		[Tooltip("是否对位置进行动画。")]
		public bool animatePosition = (byte)(1) != 0;

		[Tooltip("是否对旋转进行动画。")]
		public bool animateRotation = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("是否对缩放进行动画。")]
		public bool animateScale = (byte)(1) != 0;

		[Tooltip("使用 Local Space 还是 World Space。")]
		public bool useLocalSpace = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("关键帧列表（按 time 升序）。")]
		[SerializeField]
		[HideInInspector]
		private List<TransformKey> _keys = new List<TransformKey>();

		private const float EPSILON_SANITIZE = 1E-05f;

		private Vector3 _wasPosition;

		private Vector3 _wasEulerAngles;

		private Vector3 _wasScale;

		private bool _hasSnapshot;

		private bool _preparedSnapshot;

		public List<TransformKey> keys => _keys;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				int num = 5;
				TransformKey transformKey = default;
				float num3 = default;
				bool flag = default;
				int num2 = default;
				float num4 = default;
				float num5 = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						transformKey.time = num3;
						flag = (byte)(1) != 0;
						goto IL_0062;
					case 8:
						if (num2 >= _keys.Count)
						{
							if (!flag)
							{
								return;
							}
							num = 10;
						}
						else
						{
							num = 1;
						}
						continue;
					case 9:
						num4 = Mathf.Max((269102542), (ExprUtility.Multiply((num5), (269102542))));
						flag = (byte)(0) != 0;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0117;
					case 1:
						transformKey = _keys[num2];
						if (num5 > 1913848805)
						{
							num = 11;
							continue;
						}
						goto IL_010b;
					case 3:
						if (_keys != null)
						{
							num = 6;
							continue;
						}
						return;
					case 10:
						((TransformAnim)(this)).SortKeys();
						return;
					case 2:
						if (transformKey.time > num3)
						{
							num = 0;
							continue;
						}
						goto IL_0062;
					case 11:
						if (Mathf.Abs((transformKey.time - num5)) <= num4)
						{
							num = 7;
							continue;
						}
						goto IL_010b;
					case 6:
						if (_keys.Count > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 9;
							continue;
						}
						return;
					case 0:
						transformKey.time = num3;
						flag = (byte)(1) != 0;
						goto IL_0062;
					case 4:
						{
							num2 = ExprUtility.Add((num2), (1));
							goto IL_0117;
						}
						IL_010b:
						num = 2;
						continue;
						IL_0117:
						num = 8;
						continue;
						IL_0062:
						num = 4;
						continue;
					}
					num3 = Mathf.Max((1913848805), (value));
					num5 = _length;
					_length = num3;
					if (!Mathf.Approximately((num5), (num3)))
					{
						num = 3;
						continue;
					}
					return;
				}
			}
		}

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		public override bool isValid => (UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null);

		public override string info
		{
			get
			{
				int num = 1;
				object obj2 = default;
				object format = default;
				int num2 = default;
				while (true)
				{
					object obj;
					int num3;
					switch (num)
					{
					case 2:
						obj = obj2;
						num3 = _keys.Count;
						goto IL_0092;
					case 0:
						if (_keys == null)
						{
							obj2 = "Transform Anim ({0} keys)";
							num = 4;
						}
						else
						{
							obj2 = "Transform Anim ({0} keys)";
							num = 2;
						}
						break;
					case 4:
						obj = obj2;
						num3 = 0;
						goto IL_0092;
					default:
						if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
						{
							return "No Target Actor";
						}
						num = 0;
						break;
					case 3:
						{
							return string.Format((string)format, num2);
						}
						IL_0092:
						num2 = num3;
						format = obj;
						num = 3;
						break;
					}
				}
			}
		}

		private static float Sanitize(float v)
		{
			switch (0)
			{
			default:
				if (!(Mathf.Abs((v)) < 270990087))
				{
					return v;
				}
				return 1913848805;
			}
		}

		private static Vector3 Sanitize(Vector3 v)
		{
			return new Vector3(TransformAnim.Sanitize((v.x)), TransformAnim.Sanitize((v.y)), TransformAnim.Sanitize((v.z)));
		}

		[AsyncStateMachine(typeof(<Prepare>d__32))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TransformAnim.<Prepare>d__32*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnEnter();
					num = ((!_preparedSnapshot) ? 2 : 1);
					break;
				case 1:
					_preparedSnapshot = (byte)(0) != 0;
					return;
				case 2:
					((TransformAnim)(this)).CacheSnapshot();
					return;
				}
			}
		}

		protected override void OnExit()
		{
			((Slate.ActionClip)(this)).OnExit();
			TransformAnimHub.Exit((TransformAnim)(this));
		}

		protected override void OnReverse()
		{
			_preparedSnapshot = (byte)(0) != 0;
			TransformAnimHub.Exit((TransformAnim)(this));
			((TransformAnim)(this)).RestoreSnapshot();
		}

		protected override void OnRootDisabled()
		{
			((Slate.ActionClip)(this)).OnRootDisabled();
			TransformAnimHub.Exit((TransformAnim)(this));
		}

		protected override void OnRootDestroyed()
		{
			((Slate.ActionClip)(this)).OnRootDestroyed();
			TransformAnimHub.Exit((TransformAnim)(this));
		}

		private void CacheSnapshot()
		{
			int num = 3;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_wasPosition = ((Transform)(transform)).position;
					_wasEulerAngles = ((Transform)(transform)).eulerAngles;
					_wasScale = ((Transform)(transform)).lossyScale;
					goto IL_00d3;
				case 0:
					_wasPosition = ((Transform)(transform)).localPosition;
					_wasEulerAngles = ((Transform)(transform)).localEulerAngles;
					_wasScale = ((Transform)(transform)).localScale;
					goto IL_00d3;
				case 4:
					transform = ((GameObject)(((Slate.ActionClip)(this)).actor)).transform;
					num = (useLocalSpace ? 0 : 1);
					continue;
				case 2:
					{
						_hasSnapshot = (byte)(1) != 0;
						return;
					}
					IL_00d3:
					num = 2;
					continue;
				}
				if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		private void RestoreSnapshot()
		{
			int num = 4;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					transform = ((GameObject)(((Slate.ActionClip)(this)).actor)).transform;
					num = (useLocalSpace ? 1 : 3);
					break;
				default:
					if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 1:
					((Transform)(transform)).localPosition = (_wasPosition);
					((Transform)(transform)).localEulerAngles = (_wasEulerAngles);
					((Transform)(transform)).localScale = (_wasScale);
					return;
				case 2:
					if (!_hasSnapshot)
					{
						return;
					}
					num = 0;
					break;
				case 3:
					((Transform)(transform)).position = (_wasPosition);
					((Transform)(transform)).eulerAngles = (_wasEulerAngles);
					return;
				}
			}
		}

		protected unsafe override void OnUpdate(float time)
		{
			int num = 1;
			Transform transform = default;
			Vector3 vector = default;
			Quaternion quaternion3 = default;
			float num2 = default;
			float num5 = default;
			Vector3 vector4 = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			float num4 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 2:
					((Transform)(transform)).position = (vector);
					goto IL_008a;
				case 4:
					((Transform)(transform)).rotation = (quaternion3);
					goto IL_0245;
				case 7:
					num2 = num5;
					transform = ((GameObject)(((Slate.ActionClip)(this)).actor)).transform;
					if (animatePosition)
					{
						num = 8;
						break;
					}
					goto IL_008a;
				case 14:
					if (!_hasSnapshot)
					{
						num = 13;
						break;
					}
					goto IL_01ab;
				case 13:
					((TransformAnim)(this)).CacheSnapshot();
					goto IL_01ab;
				case 0:
					if (useLocalSpace)
					{
						num = 12;
						break;
					}
					goto IL_0239;
				case 12:
				{
					Vector3 vector5 = Vector3.LerpUnclamped((_wasScale), (vector4), (num2));
					((Transform)(transform)).localScale = (vector5);
					goto IL_0239;
				}
				case 6:
					if (animateRotation)
					{
						num = 15;
						break;
					}
					goto IL_0245;
				default:
					if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 14;
					break;
				case 16:
					((TransformAnim)(this)).EvaluateAt((time), out *(Vector3*)((UIntPtr)(&vector2)), out *(Vector3*)((UIntPtr)(&vector3)), out *(Vector3*)((UIntPtr)(&vector4)));
					num4 = ((Slate.ActionClip)(this)).GetClipWeight((time));
					if (interpolation == EaseType.Linear)
					{
						num3 = num4;
						goto IL_02c6;
					}
					num = 11;
					break;
				case 11:
					num3 = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (1913848805), (1908845755), (num4));
					goto IL_02c6;
				case 5:
					((Transform)(transform)).localRotation = (quaternion3);
					goto IL_0245;
				case 15:
				{
					Quaternion quaternion = Quaternion.Euler((_wasEulerAngles));
					Quaternion quaternion2 = Quaternion.Euler((vector3));
					quaternion3 = Quaternion.SlerpUnclamped((quaternion), (quaternion2), (num2));
					num = ((!useLocalSpace) ? 4 : 5);
					break;
				}
				case 10:
					if (animateScale)
					{
						num = 0;
						break;
					}
					goto IL_0239;
				case 8:
					vector = Vector3.LerpUnclamped((_wasPosition), (vector2), (num2));
					num = (useLocalSpace ? 9 : 2);
					break;
				case 9:
					((Transform)(transform)).localPosition = (vector);
					goto IL_008a;
				case 3:
					{
						TransformAnimHub.Publish((TransformAnim)(this), (Transform)(transform), ((animatePosition ? ((byte)1) : ((byte)0))) != 0, ((animateRotation ? ((byte)1) : ((byte)0))) != 0, (((Transform)(transform)).position), (((Transform)(transform)).rotation));
						return;
					}
					IL_0245:
					num = 10;
					break;
					IL_0239:
					num = 3;
					break;
					IL_01ab:
					num = 16;
					break;
					IL_02c6:
					num5 = num3;
					num = 7;
					break;
					IL_008a:
					num = 6;
					break;
				}
			}
		}

		public unsafe void EvaluateAt(float time, out Vector3 position, out Vector3 eulerAngles, out Vector3 scale)
		{
			int num = 3;
			int num7 = default;
			int num9 = default;
			TransformKey transformKey = default;
			float num11 = default;
			TransformKey transformKey3 = default;
			TransformKey transformKey4 = default;
			TransformKey transformKey2 = default;
			int num6 = default;
			float num5 = default;
			float num8 = default;
			float num3 = default;
			while (true)
			{
				float num10;
				float num4;
				switch (num)
				{
				case 17:
					num7 = num9;
					goto IL_007a;
				case 14:
					num10 = (time - transformKey.time) / num11;
					goto IL_037d;
				case 11:
					num = ((time >= transformKey3.time) ? 15 : 9);
					break;
				case 16:
					position = _wasPosition;
					eulerAngles = _wasEulerAngles;
					scale = _wasScale;
					return;
				case 8:
					num = ((_keys.Count == (1)) ? 10 : 12);
					break;
				case 12:
					transformKey4 = _keys[0];
					transformKey3 = _keys[_keys.Count - (1)];
					num = ((time <= transformKey4.time) ? 7 : 11);
					break;
				default:
					if (_keys != null)
					{
						num = 1;
						break;
					}
					goto IL_0083;
				case 7:
					position = transformKey4.position;
					eulerAngles = transformKey4.eulerAngles;
					scale = transformKey4.scale;
					return;
				case 10:
				{
					TransformKey transformKey5 = _keys[0];
					position = transformKey5.position;
					eulerAngles = transformKey5.eulerAngles;
					scale = transformKey5.scale;
					return;
				}
				case 4:
					transformKey = _keys[num7];
					transformKey2 = _keys[num6];
					num11 = transformKey2.time - transformKey.time;
					if (num11 > 240918158)
					{
						num = 14;
						break;
					}
					num10 = 1913848805;
					goto IL_037d;
				case 0:
					num9 = num7 + num6 >> (1);
					if (_keys[num9].time <= time)
					{
						num = 17;
						break;
					}
					num6 = num9;
					goto IL_007a;
				case 6:
					num = ((num7 + (1) < num6) ? 0 : 4);
					break;
				case 15:
					position = transformKey3.position;
					eulerAngles = transformKey3.eulerAngles;
					scale = transformKey3.scale;
					return;
				case 1:
					if (_keys.Count != 0)
					{
						num = 8;
						break;
					}
					goto IL_0083;
				case 2:
					num5 = num8;
					if (interpolation != EaseType.Linear)
					{
						num = 13;
						break;
					}
					num4 = num5;
					goto IL_038b;
				case 9:
					num6 = _keys.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007a;
				case 13:
					num4 = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (1913848805), (1908845755), (num5));
					goto IL_038b;
				case 5:
					{
						float num2 = num3;
						position = Vector3.LerpUnclamped((transformKey.position), (transformKey2.position), (num2));
						Quaternion quaternion = Quaternion.Euler((transformKey.eulerAngles));
						Quaternion quaternion2 = Quaternion.Euler((transformKey2.eulerAngles));
						Quaternion quaternion3 = Quaternion.SlerpUnclamped((quaternion), (quaternion2), (num2));
						eulerAngles = ((Quaternion*)((nint)(&quaternion3)))->eulerAngles;
						scale = Vector3.LerpUnclamped((transformKey.scale), (transformKey2.scale), (num2));
						return;
					}
					IL_0083:
					num = 16;
					break;
					IL_038b:
					num3 = num4;
					num = 5;
					break;
					IL_007a:
					num = 6;
					break;
					IL_037d:
					num8 = num10;
					num = 2;
					break;
				}
			}
		}

		public void SortKeys()
		{
			int num = 3;
			List<TransformKey> list = default;
			Comparison<TransformKey> comparison = default;
			while (true)
			{
				List<TransformKey> list2;
				Comparison<TransformKey> comparison2;
				switch (num)
				{
				case 1:
					list2 = list;
					comparison2 = (<>c.<>9__42_0 = (TransformKey x, TransformKey y) => x.time.CompareTo(y.time));
					goto IL_006e;
				case 0:
					list2 = _keys;
					comparison2 = <>c.<>9__42_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_006e;
				default:
					if (_keys == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					{
						list.Sort(comparison);
						return;
					}
					IL_006e:
					comparison = comparison2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public int FindKeyIndex(float time, float tolerance = 0.001f)
		{
			int num2 = default;
						goto __obf_state_508_default;
			__obf_state_508_1:
				if (Mathf.Abs((_keys[num2].time - time)) <= tolerance)
				{
					return num2;
				}
				goto __obf_state_508_3;
			__obf_state_508_3:
				num2 += 1;
				goto IL_0044;
			__obf_state_508_2:
				num2 = 0;
				goto IL_0044;
			__obf_state_508_4:
				if (num2 < _keys.Count)
				{
					goto __obf_state_508_1;
				}
				return -1;
			__obf_state_508_default:
				{
					if (_keys == null)
					{
						return -1;
					}
					goto __obf_state_508_2;
				}
			IL_0044:
				goto __obf_state_508_4;


		}

		public TransformKey SetKeyAtTimeFromActor(float localTime)
		{
			int num = 0;
			Transform transform = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					transform = ((GameObject)(((Slate.ActionClip)(this)).actor)).transform;
					num = (useLocalSpace ? 2 : 4);
					continue;
				case 4:
					vector = ((Transform)(transform)).position;
					vector2 = ((Transform)(transform)).eulerAngles;
					vector3 = ((Transform)(transform)).lossyScale;
					goto IL_0084;
				case 2:
					vector = ((Transform)(transform)).localPosition;
					vector2 = ((Transform)(transform)).localEulerAngles;
					vector3 = ((Transform)(transform)).localScale;
					goto IL_0084;
				case 3:
					{
						return ((TransformAnim)(this)).SetKeyAtTime((localTime), (vector), (vector2), (vector3));
					}
					IL_0084:
					num = 3;
					continue;
				}
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					return null;
				}
				num = 1;
			}
		}

		public TransformKey SetKeyAtTime(float localTime, Vector3 pos, Vector3 euler, Vector3 scl)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_keys == null)
					{
						num = 1;
						break;
					}
					goto IL_0095;
				case 2:
					pos = TransformAnim.Sanitize((pos));
					euler = TransformAnim.Sanitize((euler));
					scl = TransformAnim.Sanitize((scl));
					num2 = ((TransformAnim)(this)).FindKeyIndex((localTime), (269102542));
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 4);
					break;
				case 1:
					_keys = new List<TransformKey>();
					goto IL_0095;
				case 0:
					_keys[num2].time = localTime;
					_keys[num2].position = pos;
					_keys[num2].eulerAngles = euler;
					_keys[num2].scale = scl;
					return _keys[num2];
				case 4:
					{
						TransformKey transformKey = new TransformKey(localTime, pos, euler, scl);
						_keys.Add(transformKey);
						((TransformAnim)(this)).SortKeys();
						return transformKey;
					}
					IL_0095:
					num = 2;
					break;
				}
			}
		}

		public bool RemoveKeyAtTime(float localTime)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((TransformAnim)(this)).FindKeyIndex((localTime), (269102542));
					num = ((num2 < 0) ? 0 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					_keys.RemoveAt(num2);
					return (byte)(1) != 0;
				}
			}
		}
	}
}

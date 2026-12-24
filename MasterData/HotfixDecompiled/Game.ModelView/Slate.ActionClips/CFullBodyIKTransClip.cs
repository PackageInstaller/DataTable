namespace Slate.ActionClips
{
	[Name("全身IK配置")]
	[Attachable(new System.Type[] { typeof(CFullBodyIKTransTrack) })]
	[Category("C类编辑器")]
	public class CFullBodyIKTransClip : BaseDialogueActorActionClip<CFullBodyIKParams>, IPrepareAbleClip, IFullBodyIKTargetSource
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CFullBodyIKTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CFullBodyIKTransClip cFullBodyIKTransClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((Slate.ActionClip)(cFullBodyIKTransClip)).OnUpdate((1913848805), (1913848805));
							((CharacterPerformMaster)(cFullBodyIKTransClip._master)).SetFullBodyIKSource((IFullBodyIKTargetSource)(cFullBodyIKTransClip));
							goto IL_0146;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (((CFullBodyIKTransClip)(cFullBodyIKTransClip)).Initialize())
							{
								num2 = 1;
								continue;
							}
							goto IL_0146;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d0;
						case 4:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00d0;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d0:
							num2 = 0;
							continue;
							IL_0146:
							num2 = 4;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CFullBodyIKTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CFullBodyIKTransClip cFullBodyIKTransClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((Slate.ActionClip)(cFullBodyIKTransClip)).OnEnterAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
							num2 = 1;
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

		private const int ChainCount = 5;

		private CharacterPerformMaster _master;

		private CFullBodyIKParams _cfg;

		private float _weight;

		private readonly Transform[] _targetBones = new Transform[5];

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override string info => "全身IK配置";

		[AsyncStateMachine(typeof(<Prepare>d__11))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CFullBodyIKTransClip.<Prepare>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__12))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CFullBodyIKTransClip.<OnEnterAsync>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 5;
			float num3 = default;
			float num5 = default;
			CFullBodyIKTransClip cFullBodyIKTransClip3 = default;
			CFullBodyIKTransClip cFullBodyIKTransClip = default;
			float weight = default;
			while (true)
			{
				CFullBodyIKTransClip cFullBodyIKTransClip4;
				float num4;
				CFullBodyIKTransClip cFullBodyIKTransClip2;
				float num2;
				switch (num)
				{
				case 2:
					num3 = num5;
					cFullBodyIKTransClip4 = this;
					if (_cfg.weightCurve != null)
					{
						cFullBodyIKTransClip3 = cFullBodyIKTransClip4;
						num = 0;
						break;
					}
					goto IL_0110;
				case 0:
					cFullBodyIKTransClip4 = cFullBodyIKTransClip3;
					if (((AnimationCurve)(_cfg.weightCurve)).length <= 0)
					{
						goto IL_0110;
					}
					cFullBodyIKTransClip3 = cFullBodyIKTransClip4;
					num = 6;
					break;
				case 7:
					if (!(((Slate.ActionClip)(this)).length > 1913848805))
					{
						num4 = 1908845755;
						goto IL_00f8;
					}
					num = 3;
					break;
				case 3:
					num4 = Mathf.Clamp01((time / ((Slate.ActionClip)(this)).length));
					goto IL_00f8;
				default:
					if (_cfg != null)
					{
						num = 7;
						break;
					}
					return;
				case 4:
					cFullBodyIKTransClip2 = cFullBodyIKTransClip3;
					num2 = 1908845755;
					goto IL_0128;
				case 6:
					cFullBodyIKTransClip2 = cFullBodyIKTransClip3;
					num2 = ((AnimationCurve)(_cfg.weightCurve)).Evaluate((num3));
					goto IL_0128;
				case 1:
					{
						cFullBodyIKTransClip._weight = weight;
						return;
					}
					IL_0128:
					weight = num2;
					cFullBodyIKTransClip = cFullBodyIKTransClip2;
					num = 1;
					break;
					IL_0110:
					cFullBodyIKTransClip3 = cFullBodyIKTransClip4;
					num = 4;
					break;
					IL_00f8:
					num5 = num4;
					num = 2;
					break;
				}
			}
		}

		protected override void OnRootDisabled()
		{
			((CFullBodyIKTransClip)(this)).Release();
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		protected override void OnExit()
		{
			((CFullBodyIKTransClip)(this)).Release();
		}

		public unsafe bool TryGetChainTarget(RigIKChain chain, out FullBodyIKChainTarget target)
		{
			int num = 6;
			ref FullBodyIKChainTarget reference3 = default;
			ref FullBodyIKChainTarget reference = default;
			int hasPose = default;
			while (true)
			{
				ref FullBodyIKChainTarget reference2;
				bool flag;
				switch (num)
				{
				default:
					target = default;
					if (_cfg != null)
					{
						num = 7;
						break;
					}
					goto IL_0092;
				case 1:
					reference2 = ref reference3;
					flag = ((CFullBodyIKTransClip)(this)).TryGetCustomPose((RigIKChain)((int)chain), out target.Pose);
					goto IL_0136;
				case 2:
					return (byte)(0) != 0;
				case 7:
					if (!((CFullBodyIKParams)(_cfg)).Claims((RigIKChain)((int)chain)))
					{
						goto IL_0092;
					}
					num = 0;
					break;
				case 0:
					target.Weight = _weight;
					num = ((_cfg.mode != CFullBodyIKParams.IKMode.Animation) ? 8 : 3);
					break;
				case 8:
					if (_cfg.mode != (CFullBodyIKParams.IKMode)(1))
					{
						reference3 = ref target;
						num = 4;
					}
					else
					{
						reference3 = ref target;
						num = 1;
					}
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					reference2 = ref reference3;
					flag = ((CFullBodyIKTransClip)(this)).TryGetBonePose((RigIKChain)((int)chain), out target.Pose);
					goto IL_0136;
				case 5:
					{
						reference.HasPose = (byte)hasPose != 0;
						return target.HasPose;
					}
					IL_0136:
					hasPose = (flag ? 1 : 0);
					reference = ref reference2;
					num = 5;
					break;
					IL_0092:
					num = 2;
					break;
				}
			}
		}

		private unsafe bool TryGetCustomPose(RigIKChain chain, out Pose pose)
		{
			RigConstraintHandler rigConstraintHandler = default;
			Transform transform2 = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
						goto __obf_state_638_default;
			__obf_state_638_4:
				if (((RigConstraintHandler)(rigConstraintHandler)).TryGetTarget((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform2))))
				{
					goto __obf_state_638_2;
				}
				goto IL_0048;
			__obf_state_638_default:
				pose = default;
				rigConstraintHandler = ((CharacterPerformMaster)(_master)).GetRigIKHandler();
				if (!(UnityEngine.Object)(rigConstraintHandler) == (UnityEngine.Object)(null))
				{
					goto __obf_state_638_4;
				}
				goto IL_0048;
			__obf_state_638_3:
				return (byte)(0) != 0;
			__obf_state_638_2:
				if (!(UnityEngine.Object)(((Transform)(transform2)).parent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_638_0;
				}
				goto IL_0048;
			__obf_state_638_0:
				{
					((CFullBodyIKParams)(_cfg)).GetCustomPose((RigIKChain)((int)chain), out *(Vector3*)((UIntPtr)(&vector)), out *(Vector3*)((UIntPtr)(&vector2)));
					Transform transform = ((Transform)(transform2)).parent;
					pose = new Pose(((Transform)(transform)).TransformPoint((vector)), (((Transform)(transform)).rotation) * (Quaternion.Euler((vector2))));
					return (byte)(1) != 0;
				}
			IL_0048:
				goto __obf_state_638_3;


		}

		private unsafe bool TryGetBonePose(RigIKChain chain, out Pose pose)
		{
			int num = 2;
			Transform transform = default;
			string text = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			Quaternion quaternion = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					pose = default;
					transform = _targetBones[(int)chain];
					num = ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null) ? 0 : 1);
					break;
				case 1:
					((CFullBodyIKParams)(_cfg)).GetBoneBinding((RigIKChain)((int)chain), out *(string*)((UIntPtr)(&text)), out *(Vector3*)((UIntPtr)(&vector)), out *(Vector3*)((UIntPtr)(&vector2)));
					((Transform)(transform)).GetPositionAndRotation(out *(Vector3*)((UIntPtr)(&vector3)), out *(Quaternion*)((UIntPtr)(&quaternion)));
					pose = new Pose((vector3) + ((quaternion) * (vector)), (quaternion) * (Quaternion.Euler((vector2))));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private unsafe bool Initialize()
		{
			int num = 4;
			CFullBodyIKTransClip cFullBodyIKTransClip2 = default;
			CFullBodyIKTransClip cFullBodyIKTransClip3 = default;
			object master = default;
			int num2 = default;
			string text = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			GameObject gameObject = default;
			while (true)
			{
				CFullBodyIKTransClip cFullBodyIKTransClip;
				object obj;
				switch (num)
				{
				case 9:
					cFullBodyIKTransClip = cFullBodyIKTransClip2;
					obj = null;
					goto IL_022a;
				case 8:
					_cfg = null;
					return (byte)(0) != 0;
				case 7:
					cFullBodyIKTransClip3._master = (CharacterPerformMaster)master;
					if (_cfg != null)
					{
						num = 0;
						continue;
					}
					goto IL_004b;
				case 10:
					((CFullBodyIKParams)(_cfg)).GetBoneBinding((RigIKChain)(num2), out *(string*)((UIntPtr)(&text)), out *(Vector3*)((UIntPtr)(&vector)), out *(Vector3*)((UIntPtr)(&vector2)));
					if (!string.IsNullOrEmpty(text))
					{
						num = 1;
						continue;
					}
					goto IL_01c2;
				case 1:
					_targetBones[num2] = ((Transform)(((GameObject)(gameObject)).transform)).Find((string)(text));
					goto IL_01c2;
				case 12:
					if (((CFullBodyIKParams)(_cfg)).Claims((RigIKChain)(num2)))
					{
						num = 10;
						continue;
					}
					goto IL_01c2;
				case 5:
					cFullBodyIKTransClip = cFullBodyIKTransClip2;
					obj = ((GameObject)(gameObject)).GetComponent<CharacterPerformMaster>();
					goto IL_022a;
				case 11:
					num2 = 0;
					goto IL_01b6;
				case 13:
					num = ((num2 < 5) ? 3 : 2);
					continue;
				case 3:
					_targetBones[num2] = null;
					if (_cfg.mode == (CFullBodyIKParams.IKMode)2)
					{
						num = 12;
						continue;
					}
					goto IL_01c2;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01b6;
				case 0:
					if (!(UnityEngine.Object)(_master) == (UnityEngine.Object)(null))
					{
						num = 11;
						continue;
					}
					goto IL_004b;
				case 2:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_01c2:
					num = 6;
					continue;
					IL_01b6:
					num = 13;
					continue;
					IL_022a:
					master = obj;
					cFullBodyIKTransClip3 = cFullBodyIKTransClip;
					num = 7;
					continue;
					IL_004b:
					num = 8;
					continue;
				}
				gameObject = ((Slate.ActionClip)(this)).GetActor();
				_cfg = ((BaseDialogueActorActionClip<CFullBodyIKParams>)(this)).GetCfg();
				if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					cFullBodyIKTransClip2 = this;
					num = 9;
				}
				else
				{
					cFullBodyIKTransClip2 = this;
					num = 5;
				}
			}
		}

		private void Release()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CharacterPerformMaster)(_master)).ClearFullBodyIKSource((IFullBodyIKTargetSource)(this));
					return;
				}
				if ((UnityEngine.Object)(_master) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}

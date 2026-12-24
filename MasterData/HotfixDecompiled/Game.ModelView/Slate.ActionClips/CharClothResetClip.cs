namespace Slate.ActionClips
{
	[Name("布料_瞬时重置消抖")]
	[Attachable(new System.Type[] { typeof(CharClothTrack) })]
	[Category("C类编辑器")]
	public class CharClothResetClip : BaseDialogueActorActionClip<CharClothResetParams>, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharClothResetClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharClothResetClip charClothResetClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (((Slate.ActionClip)(charClothResetClip)).startTime <= 269102542)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ec;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b2;
						case 3:
							((CharClothResetClip)(charClothResetClip)).TriggerResetAndStabilize((1913848805));
							goto IL_00ec;
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00b2;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ec:
							num2 = 5;
							continue;
							IL_00b2:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const int StabilizePriority = 100;

		[SerializeField]
		[HideInInspector]
		private float _length = 1414372032;

		[NonSerialized]
		private MagClothHandler _handler;

		[NonSerialized]
		private GameObject _cachedActor;

		[NonSerialized]
		private CharClothResetParams _activeCfg;

		[NonSerialized]
		private bool _stabilizeApplied;

		[NonSerialized]
		private float _lastWeight = 943836882;

		private int SourceId => ((UnityEngine.Object)(this)).GetInstanceID();

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = Mathf.Max((1913848805), (value));
			}
		}

		public override string info
		{
			get
			{
				int num = 1;
				CharClothResetParams charClothResetParams = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (!charClothResetParams.keepCurrentPose)
						{
							return "布料重置 [回归初态]";
						}
						return "布料消抖 [保持形态]";
					}
					charClothResetParams = ((BaseDialogueActorActionClip<CharClothResetParams>)(this)).GetCfg();
					if (charClothResetParams == null)
					{
						return "重置消抖";
					}
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__14))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharClothResetClip.<Prepare>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			((CharClothResetClip)(this)).TriggerResetAndStabilize((1913848805));
		}

		protected unsafe override void OnReverseEnter()
		{
			CharClothResetParams charClothResetParams = default;
			MagClothHandler magClothHandler = default;
						goto __obf_state_604_default;
			__obf_state_604_0:
				charClothResetParams = ((CharClothResetClip)(this)).GetSafeCfg();
				if (charClothResetParams.targetMask == EClothCategoryMask.None)
				{
					return;
				}
				goto __obf_state_604_2;
			__obf_state_604_default:
				((CharClothResetClip)(this)).ClearStabilize();
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_604_1;
			__obf_state_604_1:
				if (!((CharClothResetClip)(this)).TryResolveHandler(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
				{
					return;
				}
				goto __obf_state_604_0;
			__obf_state_604_2:
				((MagClothHandler)(magClothHandler)).ResetCloths((EClothCategoryMask)((int)charClothResetParams.targetMask), ((charClothResetParams.keepCurrentPose ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
				return;


		}

		protected unsafe override void OnUpdate(float time, float previousTime)
		{
			int num = 5;
			MagClothHandler magClothHandler3 = default;
			CharClothResetParams charClothResetParams = default;
			MagClothHandler magClothHandler = default;
			CharClothResetClip charClothResetClip = default;
			float num2 = default;
			while (true)
			{
				CharClothResetClip charClothResetClip2;
				MagClothHandler magClothHandler2;
				CharClothResetParams charClothResetParams2;
				switch (num)
				{
				case 0:
					charClothResetClip2 = this;
					magClothHandler2 = magClothHandler3;
					charClothResetParams2 = _activeCfg;
					if (charClothResetParams2 == null)
					{
						charClothResetParams = charClothResetParams2;
						magClothHandler = magClothHandler2;
						charClothResetClip = charClothResetClip2;
						num = 4;
						break;
					}
					goto IL_011a;
				case 2:
					if (((CharClothResetClip)(this)).TryResolveHandler(out *(MagClothHandler*)((UIntPtr)(&magClothHandler3))))
					{
						num = 3;
						break;
					}
					return;
				case 6:
					num2 = 1908845755 - Mathf.Clamp01((time / _length));
					if (!(Mathf.Abs((ExprUtility.Subtract((num2), (_lastWeight)))) <= -690702318))
					{
						num = 0;
						break;
					}
					return;
				default:
					if (_stabilizeApplied)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (_length <= 269102542)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					charClothResetClip2 = charClothResetClip;
					magClothHandler2 = magClothHandler;
					charClothResetParams2 = ((CharClothResetClip)(this)).GetSafeCfg();
					goto IL_011a;
				case 3:
					if (_stabilizeApplied)
					{
						num = 6;
						break;
					}
					return;
				case 7:
					{
						((CharClothResetClip)(charClothResetClip)).ApplyStabilizeOverride((MagClothHandler)(magClothHandler), (CharClothResetParams)(charClothResetParams), (num2));
						return;
					}
					IL_011a:
					charClothResetParams = charClothResetParams2;
					magClothHandler = magClothHandler2;
					charClothResetClip = charClothResetClip2;
					num = 7;
					break;
				}
			}
		}

		protected override void OnExit()
		{
			((CharClothResetClip)(this)).ClearStabilize();
		}

		protected override void OnReverse()
		{
			((CharClothResetClip)(this)).ClearStabilize();
		}

		protected override void OnRootDisabled()
		{
			((CharClothResetClip)(this)).ReleaseAndClearRefs();
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		protected override void OnRootDestroyed()
		{
			((CharClothResetClip)(this)).ReleaseAndClearRefs();
			((Slate.ActionClip)(this)).OnRootDestroyed();
		}

		public override void OnCutsceneStopped()
		{
			((CharClothResetClip)(this)).ReleaseAndClearRefs();
		}

		private void ReleaseAndClearRefs()
		{
			((CharClothResetClip)(this)).ClearStabilize();
			_handler = null;
			_cachedActor = null;
		}

		private unsafe void TriggerResetAndStabilize(float localTime)
		{
			MagClothHandler magClothHandler = default;
						goto __obf_state_605_default;
			__obf_state_605_3:
				{
					float num2 = 1908845755 - Mathf.Clamp01((ExprUtility.Divide((localTime), (_length))));
					((CharClothResetClip)(this)).ApplyStabilizeOverride((MagClothHandler)(magClothHandler), (CharClothResetParams)(_activeCfg), (num2));
					_stabilizeApplied = (byte)(1) != 0;
					return;
				}
			__obf_state_605_4:
				_activeCfg = ((CharClothResetClip)(this)).GetSafeCfg();
				if (_activeCfg.targetMask == EClothCategoryMask.None)
				{
					return;
				}
				goto __obf_state_605_1;
			__obf_state_605_2:
				if (!((CharClothResetClip)(this)).TryResolveHandler(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
				{
					return;
				}
				goto __obf_state_605_4;
			__obf_state_605_5:
				if (_length > 269102542)
				{
					goto __obf_state_605_3;
				}
				return;
			__obf_state_605_1:
				((MagClothHandler)(magClothHandler)).ResetCloths((EClothCategoryMask)((int)_activeCfg.targetMask), ((_activeCfg.keepCurrentPose ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if (_activeCfg.enableStabilizeWindow)
				{
					goto __obf_state_605_5;
				}
				return;
			__obf_state_605_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_605_2;


		}

		private unsafe void ApplyStabilizeOverride(MagClothHandler handler, CharClothResetParams cfg, float weight)
		{
			_lastWeight = weight;
			_stabilizeApplied = (byte)(1) != 0;
			ClothParamOverride clothParamOverride = new ClothParamOverride
			{
				weight = weight,
				overrideWorldInertia = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
				worldInertia = 1913848805,
				overrideDamping = ((byte)(1) != 0),
				damping = cfg.stabilizeDamping
			};
			((MagClothHandler)(handler)).SetOverride((((CharClothResetClip)(this)).SourceId), (EClothCategoryMask)((int)cfg.targetMask), in *(ClothParamOverride*)((UIntPtr)(&clothParamOverride)), (100));
		}

		private void ClearStabilize()
		{
						goto __obf_state_606_default;
			__obf_state_606_1:
				if ((UnityEngine.Object)(_handler) != (UnityEngine.Object)(null))
				{
					goto __obf_state_606_2;
				}
				goto IL_004b;
			__obf_state_606_default:
				if (_stabilizeApplied)
				{
					goto __obf_state_606_1;
				}
				goto IL_004b;
			__obf_state_606_2:
				((MagClothHandler)(_handler)).ClearOverride((((CharClothResetClip)(this)).SourceId));
				goto IL_004b;
			__obf_state_606_0:
				{
					_stabilizeApplied = (byte)(0) != 0;
					_activeCfg = null;
					_lastWeight = 943836882;
					return;
				}
			IL_004b:
				goto __obf_state_606_0;


		}

		private CharClothResetParams GetSafeCfg()
		{
			int num = 3;
			CharClothResetParams result = default;
			while (true)
			{
				CharClothResetParams charClothResetParams;
				switch (num)
				{
				default:
					charClothResetParams = ((BaseDialogueActorActionClip<CharClothResetParams>)(this)).GetCfg();
					if (charClothResetParams == null)
					{
						result = charClothResetParams;
						num = 2;
						break;
					}
					goto IL_0067;
				case 1:
					charClothResetParams = (DefaultConfig = new CharClothResetParams());
					goto IL_0067;
				case 2:
					charClothResetParams = DefaultConfig;
					if (charClothResetParams == null)
					{
						result = charClothResetParams;
						num = 1;
						break;
					}
					goto IL_0067;
				case 0:
					{
						return result;
					}
					IL_0067:
					result = charClothResetParams;
					num = 0;
					break;
				}
			}
		}

		private unsafe bool TryResolveHandler(out MagClothHandler handler)
		{
			int num = 10;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(_cachedActor))
					{
						num = 7;
						break;
					}
					goto IL_0103;
				case 9:
					((CharClothResetClip)(this)).ClearStabilize();
					goto IL_0103;
				case 6:
					if (_stabilizeApplied)
					{
						num = 3;
						break;
					}
					goto IL_008c;
				case 7:
					if (_stabilizeApplied)
					{
						num = 9;
						break;
					}
					goto IL_0103;
				case 3:
					((CharClothResetClip)(this)).ClearStabilize();
					goto IL_008c;
				case 4:
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(_cachedActor))
					{
						num = 1;
						break;
					}
					goto IL_0058;
				case 5:
					_cachedActor = gameObject;
					((GameObject)(gameObject)).TryGetComponent(out _handler);
					goto IL_00f8;
				case 1:
					if ((UnityEngine.Object)(_handler) == (UnityEngine.Object)(null))
					{
						goto IL_0058;
					}
					goto IL_00f8;
				case 8:
					_cachedActor = null;
					_handler = null;
					handler = null;
					return (byte)(0) != 0;
				default:
					gameObject = ((Slate.ActionClip)(this)).GetActor();
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 6 : 4);
					break;
				case 2:
					{
						handler = _handler;
						return (UnityEngine.Object)(handler) != (UnityEngine.Object)(null);
					}
					IL_0103:
					num = 5;
					break;
					IL_008c:
					num = 8;
					break;
					IL_00f8:
					num = 2;
					break;
					IL_0058:
					num = 0;
					break;
				}
			}
		}
	}
}

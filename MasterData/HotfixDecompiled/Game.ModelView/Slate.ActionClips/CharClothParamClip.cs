namespace Slate.ActionClips
{
	[Name("布料_状态与参数精修")]
	[Attachable(new System.Type[] { typeof(CharClothTrack) })]
	[Category("C类编辑器")]
	public class CharClothParamClip : BaseDialogueActorActionClip<CharClothParamConfig>, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharClothParamClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharClothParamClip charClothParamClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011d;
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_011d;
						default:
							if (((Slate.ActionClip)(charClothParamClip)).startTime <= 269102542)
							{
								num2 = 4;
								continue;
							}
							goto IL_00df;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((CharClothParamClip)(charClothParamClip)).ApplyAtLocalTime((1913848805), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_00df;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00df:
							num2 = 5;
							continue;
							IL_011d:
							num2 = 0;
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
		private float _length = -1719887780;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		[NonSerialized]
		private MagClothHandler _handler;

		[NonSerialized]
		private GameObject _cachedActor;

		[NonSerialized]
		private CharClothParamConfig _activeCfg;

		[NonSerialized]
		private float _lastAppliedWeight = 943836882;

		[NonSerialized]
		private bool _activeApplied;

		private int SourceId => ((UnityEngine.Object)(this)).GetInstanceID();

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = Mathf.Max((755033775), (value));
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
				_blendIn = Mathf.Max((1913848805), (value));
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
				_blendOut = Mathf.Max((1913848805), (value));
			}
		}

		public override bool canCrossBlend => (byte)(1) != 0;

		public override string info
		{
			get
			{
				int num = 5;
				CharClothParamConfig charClothParamConfig = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return "布料参数 [剧烈防炸]";
					default:
						charClothParamConfig = ((BaseDialogueActorActionClip<CharClothParamConfig>)(this)).GetCfg();
						if (charClothParamConfig != null)
						{
							num = 4;
							break;
						}
						return "参数精修";
					case 4:
						switch (charClothParamConfig.preset)
						{
						case EClothPresetMode.DisableCloth:
							num = 3;
							break;
						default:
							return "布料参数 [自定义微调]";
						case EClothPresetMode.HandKeyedAnimation:
							num = 1;
							break;
						case EClothPresetMode.HeavyAction:
							num = 0;
							break;
						case EClothPresetMode.SitTight:
							num = 2;
							break;
						}
						break;
					case 3:
						return "布料参数 [关闭模拟]";
					case 2:
						return "布料参数 [坐姿防穿]";
					case 1:
						return "布料参数 [切纯手K]";
					}
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__23))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharClothParamClip.<Prepare>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			((CharClothParamClip)(this)).ApplyAtLocalTime((1913848805), ((((_activeApplied ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnReverseEnter()
		{
			((CharClothParamClip)(this)).ApplyAtLocalTime((_length), (((byte)(1))) != 0);
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			((CharClothParamClip)(this)).ApplyAtLocalTime((time), ((((_activeApplied ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnExit()
		{
			((CharClothParamClip)(this)).ClearFromHandler();
		}

		protected override void OnReverse()
		{
			((CharClothParamClip)(this)).ClearFromHandler();
		}

		protected override void OnRootDisabled()
		{
			((CharClothParamClip)(this)).ReleaseAndClearRefs();
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		protected override void OnRootDestroyed()
		{
			((CharClothParamClip)(this)).ReleaseAndClearRefs();
			((Slate.ActionClip)(this)).OnRootDestroyed();
		}

		public override void OnCutsceneStopped()
		{
			((CharClothParamClip)(this)).ReleaseAndClearRefs();
		}

		private void ReleaseAndClearRefs()
		{
			((CharClothParamClip)(this)).ClearFromHandler();
			_handler = null;
			_cachedActor = null;
		}

		private unsafe void ApplyAtLocalTime(float localTime, bool force)
		{
			int num = 8;
			CharClothParamClip charClothParamClip2 = default;
			CharClothParamConfig activeCfg = default;
			float num2 = default;
			MagClothHandler magClothHandler = default;
			while (true)
			{
				CharClothParamClip charClothParamClip;
				CharClothParamConfig charClothParamConfig;
				switch (num)
				{
				case 4:
					charClothParamClip = charClothParamClip2;
					charClothParamConfig = DefaultConfig;
					if (charClothParamConfig == null)
					{
						activeCfg = charClothParamConfig;
						charClothParamClip2 = charClothParamClip;
						num = 3;
						break;
					}
					goto IL_0156;
				case 9:
					charClothParamClip = this;
					charClothParamConfig = ((BaseDialogueActorActionClip<CharClothParamConfig>)(this)).GetCfg();
					if (charClothParamConfig == null)
					{
						activeCfg = charClothParamConfig;
						charClothParamClip2 = charClothParamClip;
						num = 4;
						break;
					}
					goto IL_0156;
				case 2:
					if (_activeCfg == null)
					{
						goto IL_005f;
					}
					goto IL_00cb;
				case 0:
					num2 = ((Slate.ActionClip)(this)).GetClipWeight((localTime));
					if (!force)
					{
						num = 6;
						break;
					}
					goto IL_007f;
				case 6:
					if (Mathf.Abs((num2 - _lastAppliedWeight)) <= 269102542)
					{
						return;
					}
					goto IL_007f;
				case 7:
					charClothParamClip2._activeCfg = activeCfg;
					goto IL_00cb;
				case 5:
					if (((CharClothParamClip)(this)).TryResolveHandler(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
					{
						if (!force)
						{
							num = 2;
							break;
						}
						goto IL_005f;
					}
					return;
				default:
					if (Application.isPlaying)
					{
						num = 5;
						break;
					}
					return;
				case 3:
					charClothParamClip = charClothParamClip2;
					charClothParamConfig = (DefaultConfig = new CharClothParamConfig());
					goto IL_0156;
				case 1:
					{
						_lastAppliedWeight = num2;
						_activeApplied = (byte)(1) != 0;
						ClothParamOverride clothParamOverride = ((CharClothParamConfig)(_activeCfg)).BuildOverride((num2));
						((MagClothHandler)(magClothHandler)).SetOverride((((CharClothParamClip)(this)).SourceId), (EClothCategoryMask)((int)_activeCfg.targetMask), in *(ClothParamOverride*)((UIntPtr)(&clothParamOverride)), (0));
						return;
					}
					IL_00cb:
					num = 0;
					break;
					IL_0156:
					activeCfg = charClothParamConfig;
					charClothParamClip2 = charClothParamClip;
					num = 7;
					break;
					IL_007f:
					num = 1;
					break;
					IL_005f:
					num = 9;
					break;
				}
			}
		}

		private void ClearFromHandler()
		{
						goto __obf_state_603_default;
			__obf_state_603_0:
				if ((UnityEngine.Object)(_handler) != (UnityEngine.Object)(null))
				{
					goto __obf_state_603_2;
				}
				goto IL_0033;
			__obf_state_603_2:
				((MagClothHandler)(_handler)).ClearOverride((((CharClothParamClip)(this)).SourceId));
				goto IL_0033;
			__obf_state_603_default:
				if (_activeApplied)
				{
					goto __obf_state_603_0;
				}
				goto IL_0033;
			__obf_state_603_3:
				{
					_activeApplied = (byte)(0) != 0;
					_activeCfg = null;
					_lastAppliedWeight = 943836882;
					return;
				}
			IL_0033:
				goto __obf_state_603_3;


		}

		private unsafe bool TryResolveHandler(out MagClothHandler handler)
		{
			int num = 6;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(_cachedActor))
					{
						num = 7;
						break;
					}
					goto IL_0067;
				case 3:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(_cachedActor))
					{
						num = 0;
						break;
					}
					goto IL_0117;
				default:
					gameObject = ((Slate.ActionClip)(this)).GetActor();
					num = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 1 : 8);
					break;
				case 9:
					((CharClothParamClip)(this)).ClearFromHandler();
					goto IL_014a;
				case 8:
					if (_activeApplied)
					{
						num = 9;
						break;
					}
					goto IL_014a;
				case 0:
					if (_activeApplied)
					{
						num = 5;
						break;
					}
					goto IL_0117;
				case 7:
					if ((UnityEngine.Object)(_handler) == (UnityEngine.Object)(null))
					{
						goto IL_0067;
					}
					goto IL_00de;
				case 5:
					((CharClothParamClip)(this)).ClearFromHandler();
					goto IL_0117;
				case 10:
					_cachedActor = gameObject;
					((GameObject)(gameObject)).TryGetComponent(out _handler);
					goto IL_00de;
				case 4:
					_cachedActor = null;
					_handler = null;
					handler = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					{
						handler = _handler;
						return (UnityEngine.Object)(handler) != (UnityEngine.Object)(null);
					}
					IL_00de:
					num = 2;
					break;
					IL_0067:
					num = 3;
					break;
					IL_014a:
					num = 4;
					break;
					IL_0117:
					num = 10;
					break;
				}
			}
		}
	}
}

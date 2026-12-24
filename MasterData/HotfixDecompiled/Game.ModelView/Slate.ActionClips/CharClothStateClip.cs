namespace Slate.ActionClips
{
	[Name("布料_状态机控制")]
	[Attachable(new System.Type[] { typeof(CharClothTrack) })]
	[Category("C类编辑器")]
	public class CharClothStateClip : BaseDialogueActorActionClip<CharClothStateConfig>, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharClothStateClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharClothStateClip charClothStateClip = <>4__this;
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
							if (((Slate.ActionClip)(charClothStateClip)).startTime <= 269102542)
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
							((CharClothStateClip)(charClothStateClip)).ApplyAtLocalTime((1913848805), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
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
		private float _length = -1492999995;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = -300083321;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = -300083321;

		[NonSerialized]
		private MagClothHandler _handler;

		[NonSerialized]
		private CharClothStateDriver _driver;

		[NonSerialized]
		private GameObject _cachedActor;

		[NonSerialized]
		private CharClothStateConfig _activeCfg;

		[NonSerialized]
		private bool _activeOwned;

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

		public override string info
		{
			get
			{
				int num = 1;
				CharClothStateConfig charClothStateConfig = default;
				List<ClothStateParamItem> list = default;
				int? num4 = default;
				int valueOrDefault = default;
				while (true)
				{
					int? num2;
					switch (num)
					{
					case 0:
						num2 = null;
						goto IL_00d4;
					case 6:
					{
						List<ClothStateParamItem> parameters = charClothStateConfig.parameters;
						if (parameters == null)
						{
							list = parameters;
							num = 0;
						}
						else
						{
							list = parameters;
							num = 5;
						}
						break;
					}
					default:
					{
						CharClothStateConfig charClothStateConfig2 = ((BaseDialogueActorActionClip<CharClothStateConfig>)(this)).GetCfg();
						if (charClothStateConfig2 == null)
						{
							charClothStateConfig = charClothStateConfig2;
							num = 3;
						}
						else
						{
							charClothStateConfig = charClothStateConfig2;
							num = 6;
						}
						break;
					}
					case 4:
					{
						int? num3 = num4;
						valueOrDefault = num3.GetValueOrDefault();
						if (valueOrDefault > 0)
						{
							num = 2;
							break;
						}
						return "布料状态机";
					}
					case 5:
						num2 = list.Count;
						goto IL_00d4;
					case 3:
						num2 = null;
						goto IL_00d4;
					case 2:
						{
							return $"布料状态机 [{valueOrDefault}参]";
						}
						IL_00d4:
						num4 = num2;
						num = 4;
						break;
					}
				}
			}
		}

		protected override void OnCreate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					DefaultConfig = new CharClothStateConfig();
					return;
				}
				((Slate.ActionClip)(this)).OnCreate();
				if (DefaultConfig == null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__23))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharClothStateClip.<Prepare>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			((CharClothStateClip)(this)).ApplyAtLocalTime((1913848805), ((((_activeOwned ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnReverseEnter()
		{
			((CharClothStateClip)(this)).ApplyAtLocalTime((_length), (((byte)(1))) != 0);
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			((CharClothStateClip)(this)).ApplyAtLocalTime((time), ((((_activeOwned ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnExit()
		{
			CharClothStateConfig charClothStateConfig = default;
						goto __obf_state_607_default;
			__obf_state_607_1:
				if (charClothStateConfig.keepUntilCutsceneEnd)
				{
					return;
				}
				goto IL_0045;
			__obf_state_607_default:
				charClothStateConfig = ((BaseDialogueActorActionClip<CharClothStateConfig>)(this)).GetCfg();
				if (charClothStateConfig != null)
				{
					goto __obf_state_607_1;
				}
				goto IL_0045;
			__obf_state_607_2:
				{
					((CharClothStateClip)(this)).CleanupState();
					return;
				}
			IL_0045:
				goto __obf_state_607_2;


		}

		protected override void OnReverse()
		{
			((CharClothStateClip)(this)).CleanupState();
		}

		protected override void OnRootDisabled()
		{
			((CharClothStateClip)(this)).ReleaseAndClearRefs();
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		protected override void OnRootDestroyed()
		{
			((CharClothStateClip)(this)).ReleaseAndClearRefs();
			((Slate.ActionClip)(this)).OnRootDestroyed();
		}

		public override void OnCutsceneStopped()
		{
			((CharClothStateClip)(this)).ReleaseAndClearRefs();
		}

		private void ReleaseAndClearRefs()
		{
			((CharClothStateClip)(this)).CleanupState();
			_driver = null;
			_handler = null;
			_cachedActor = null;
		}

		private unsafe void ApplyAtLocalTime(float localTime, bool force)
		{
			int num = 7;
			CharClothStateClip charClothStateClip2 = default;
			float num3 = default;
			CharClothStateDriver charClothStateDriver = default;
			CharClothStateConfig activeCfg = default;
			MagClothHandler magClothHandler = default;
			RuntimeAnimatorController runtimeAnimatorController = default;
			CharClothStateConfig activeCfg2 = default;
			int num7 = default;
			float num5 = default;
			while (true)
			{
				CharClothStateClip charClothStateClip;
				CharClothStateConfig charClothStateConfig;
				int num6;
				float num2;
				switch (num)
				{
				case 11:
					charClothStateClip = charClothStateClip2;
					charClothStateConfig = (DefaultConfig = new CharClothStateConfig());
					goto IL_04f8;
				case 25:
					_activeOwned = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_lastWeight = num3;
					CharClothStateClip.ApplyParameters((((CharClothStateDriver)(charClothStateDriver)).GetPlayable((((CharClothStateClip)(this)).SourceId))), (List<ClothStateParamItem>)(activeCfg.parameters));
					return;
				case 18:
					if (!((CharClothStateDriver)(charClothStateDriver)).Begin((((CharClothStateClip)(this)).SourceId), (MagClothHandler)(magClothHandler), (RuntimeAnimatorController)(runtimeAnimatorController), (num3)))
					{
						return;
					}
					num = 25;
					break;
				case 9:
					activeCfg = _activeCfg;
					if (!_activeOwned)
					{
						num = 1;
						break;
					}
					goto IL_02fc;
				case 20:
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0516;
				case 22:
					num6 = ((((CharClothStateDriver)(_driver)).OwnerId == 0) ? 1 : 0);
					goto IL_0516;
				case 28:
					if (((MagClothHandler)(magClothHandler)).LifecycleState == EClothLifecycleState.Disabled)
					{
						goto IL_0314;
					}
					if (!force)
					{
						num = 14;
						break;
					}
					goto IL_0402;
				case 21:
					num = ((!(UnityEngine.Object)(_driver) != (UnityEngine.Object)(null)) ? 8 : 22);
					break;
				case 2:
					num = ((!activeCfg.keepUntilCutsceneEnd) ? 16 : 10);
					break;
				case 3:
					if (localTime >= ExprUtility.Subtract((_length), (240918158)))
					{
						return;
					}
					goto IL_02fc;
				case 0:
					num2 = Mathf.Clamp01((localTime / ((Slate.ActionClip)(this)).blendIn));
					goto IL_0508;
				case 26:
					charClothStateClip = charClothStateClip2;
					charClothStateConfig = DefaultConfig;
					if (charClothStateConfig == null)
					{
						activeCfg2 = charClothStateConfig;
						charClothStateClip2 = charClothStateClip;
						num = 11;
						break;
					}
					goto IL_04f8;
				case 14:
					if (_activeCfg != null)
					{
						goto IL_03f6;
					}
					goto IL_0402;
				case 24:
					_lastWeight = num3;
					if ((UnityEngine.Object)(_driver) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 5:
					((CharClothStateDriver)(_driver)).UpdateWeight((((CharClothStateClip)(this)).SourceId), (num3));
					return;
				case 27:
					charClothStateClip2._activeCfg = activeCfg2;
					goto IL_03f6;
				case 6:
					if (num7 == 0)
					{
						if (!force)
						{
							num = 12;
							break;
						}
						goto IL_0200;
					}
					num = 23;
					break;
				case 23:
					charClothStateDriver = ((CharClothStateClip)(this)).EnsureDriver((GameObject)(((UnityEngine.Component)(magClothHandler)).gameObject));
					if (!(UnityEngine.Object)(charClothStateDriver) == (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					return;
				case 15:
					runtimeAnimatorController = ((MagClothHandler)(magClothHandler)).ClothPoseController;
					if (!(UnityEngine.Object)(runtimeAnimatorController) == (UnityEngine.Object)(null))
					{
						num = 28;
						break;
					}
					goto IL_0314;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 4;
					break;
				case 19:
					((CharClothStateClip)(this)).CleanupState();
					return;
				case 4:
					if (((CharClothStateClip)(this)).TryResolveHandler(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
					{
						num = 15;
						break;
					}
					return;
				case 13:
					charClothStateClip = this;
					charClothStateConfig = ((BaseDialogueActorActionClip<CharClothStateConfig>)(this)).GetCfg();
					if (charClothStateConfig == null)
					{
						activeCfg2 = charClothStateConfig;
						charClothStateClip2 = charClothStateClip;
						num = 26;
						break;
					}
					goto IL_04f8;
				case 8:
					num6 = 0;
					goto IL_0516;
				case 1:
					if (!activeCfg.keepUntilCutsceneEnd)
					{
						num = 3;
						break;
					}
					goto IL_02fc;
				case 16:
					num2 = ((Slate.ActionClip)(this)).GetClipWeight((localTime));
					goto IL_0508;
				case 17:
				{
					float num4 = num5;
					num3 = ExprUtility.Multiply((Mathf.Clamp01((activeCfg.maxWeight))), (num4));
					num = (_activeOwned ? 21 : 20);
					break;
				}
				case 12:
					if (Mathf.Abs((num3 - _lastWeight)) <= 269102542)
					{
						return;
					}
					goto IL_0200;
				case 10:
					{
						if (!(((Slate.ActionClip)(this)).blendIn > 240918158))
						{
							num2 = 1908845755;
							goto IL_0508;
						}
						num = 0;
						break;
					}
					IL_02fc:
					num = 2;
					break;
					IL_0314:
					num = 19;
					break;
					IL_04f8:
					activeCfg2 = charClothStateConfig;
					charClothStateClip2 = charClothStateClip;
					num = 27;
					break;
					IL_0402:
					num = 13;
					break;
					IL_0200:
					num = 24;
					break;
					IL_03f6:
					num = 9;
					break;
					IL_0516:
					num7 = num6;
					num = 6;
					break;
					IL_0508:
					num5 = num2;
					num = 17;
					break;
				}
			}
		}

		private unsafe CharClothStateDriver EnsureDriver(GameObject actorGo)
		{
						goto __obf_state_608_default;
			__obf_state_608_4:
				if ((UnityEngine.Object)(((UnityEngine.Component)(_driver)).gameObject) == (UnityEngine.Object)(actorGo))
				{
					goto __obf_state_608_5;
				}
				goto IL_0086;
			__obf_state_608_2:
				_driver = ((GameObject)(actorGo)).AddComponent<CharClothStateDriver>();
				((UnityEngine.Object)(_driver)).hideFlags = (HideFlags)(61);
				goto IL_0026;
			__obf_state_608_default:
				if ((UnityEngine.Object)(_driver) != (UnityEngine.Object)(null))
				{
					goto __obf_state_608_4;
				}
				goto IL_0086;
			__obf_state_608_1:
				if (!((GameObject)(actorGo)).TryGetComponent(out _driver))
				{
					goto __obf_state_608_2;
				}
				goto IL_0026;
			__obf_state_608_5:
				return _driver;
			__obf_state_608_0:
				{
					return _driver;
				}
			IL_0086:
				goto __obf_state_608_1;
			IL_0026:
				goto __obf_state_608_0;


		}

		private unsafe static void ApplyParameters(AnimatorControllerPlayable playable, List<ClothStateParamItem> parameters)
		{
			int num = 0;
			int num2 = default;
			ClothStateParamItem clothStateParamItem = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= parameters.Count)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					((AnimatorControllerPlayable*)((nint)(&playable)))->SetTrigger((string)(clothStateParamItem.paramName));
					goto IL_0151;
				case 1:
					((AnimatorControllerPlayable*)((nint)(&playable)))->SetFloat((string)(clothStateParamItem.paramName), (clothStateParamItem.floatValue));
					goto IL_0151;
				case 6:
					switch (clothStateParamItem.paramType)
					{
					case EClothStateParamType.Trigger:
						num = 5;
						goto end_IL_0007;
					case EClothStateParamType.Bool:
						num = 8;
						goto end_IL_0007;
					case EClothStateParamType.Int:
						num = 4;
						goto end_IL_0007;
					case EClothStateParamType.Float:
						num = 1;
						goto end_IL_0007;
					}
					goto IL_0151;
				default:
					if ((playable).IsValid() && parameters != null)
					{
						num = 7;
						break;
					}
					return;
				case 2:
					clothStateParamItem = parameters[num2];
					if (!string.IsNullOrEmpty(clothStateParamItem.paramName))
					{
						num = 6;
						break;
					}
					goto IL_0151;
				case 4:
					((AnimatorControllerPlayable*)((nint)(&playable)))->SetInteger((string)(clothStateParamItem.paramName), (clothStateParamItem.intValue));
					goto IL_0151;
				case 10:
					num2 += 1;
					goto IL_0120;
				case 7:
					if (parameters.Count == 0)
					{
						return;
					}
					num = 9;
					break;
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0120;
				case 8:
					{
						((AnimatorControllerPlayable*)((nint)(&playable)))->SetBool((string)(clothStateParamItem.paramName), ((clothStateParamItem.boolValue ? ((byte)1) : ((byte)0))) != 0);
						goto IL_0151;
					}
					IL_0120:
					num = 3;
					break;
					IL_0151:
					num = 10;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private void CleanupState()
		{
						goto __obf_state_609_default;
			__obf_state_609_default:
				if (_activeOwned)
				{
					goto __obf_state_609_2;
				}
				goto IL_0055;
			__obf_state_609_0:
				((CharClothStateDriver)(_driver)).Release((((CharClothStateClip)(this)).SourceId));
				goto IL_0055;
			__obf_state_609_2:
				if ((UnityEngine.Object)(_driver) != (UnityEngine.Object)(null))
				{
					goto __obf_state_609_0;
				}
				goto IL_0055;
			__obf_state_609_3:
				{
					_activeOwned = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_activeCfg = null;
					_lastWeight = 943836882;
					return;
				}
			IL_0055:
				goto __obf_state_609_3;


		}

		private unsafe bool TryResolveHandler(out MagClothHandler handler)
		{
			int num = 1;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					_cachedActor = gameObject;
					((GameObject)(gameObject)).TryGetComponent(out _handler);
					_driver = null;
					goto IL_00f8;
				case 2:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(_cachedActor))
					{
						num = 6;
						break;
					}
					goto IL_0031;
				case 3:
					if ((UnityEngine.Object)(_handler) == (UnityEngine.Object)(null))
					{
						goto IL_0041;
					}
					goto IL_00f8;
				case 7:
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(_cachedActor))
					{
						num = 3;
						break;
					}
					goto IL_0041;
				default:
					gameObject = ((Slate.ActionClip)(this)).GetActor();
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 4 : 7);
					break;
				case 4:
					((CharClothStateClip)(this)).CleanupState();
					_cachedActor = null;
					_handler = null;
					_driver = null;
					handler = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					((CharClothStateClip)(this)).CleanupState();
					goto IL_0031;
				case 5:
					{
						handler = _handler;
						return (UnityEngine.Object)(handler) != (UnityEngine.Object)(null);
					}
					IL_00f8:
					num = 5;
					break;
					IL_0031:
					num = 0;
					break;
					IL_0041:
					num = 2;
					break;
				}
			}
		}
	}
}

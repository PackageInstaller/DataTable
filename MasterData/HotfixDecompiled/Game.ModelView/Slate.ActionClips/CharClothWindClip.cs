namespace Slate.ActionClips
{
	[Name("布料_特写风场")]
	[Attachable(new System.Type[] { typeof(CharClothTrack) })]
	[Category("C类编辑器")]
	public class CharClothWindClip : BaseDialogueActorActionClip<CharClothWindParams>, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharClothWindClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharClothWindClip charClothWindClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0095;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0095;
						case 3:
							((CharClothWindClip)(charClothWindClip)).EnsureAndApplyWind((1913848805), (((byte)(1))) != 0);
							goto IL_0083;
						default:
							if (((Slate.ActionClip)(charClothWindClip)).startTime <= 269102542)
							{
								num2 = 3;
								continue;
							}
							goto IL_0083;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0083:
							num2 = 0;
							continue;
							IL_0095:
							num2 = 2;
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

		private const float LocalZoneRadius = 1.15f;

		private const int UnselectedMaskSourceOffset = 100000;

		[SerializeField]
		[HideInInspector]
		private float _length = -1492999995;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 645235676;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 645235676;

		[NonSerialized]
		private MagClothHandler _handler;

		[NonSerialized]
		private GameObject _cachedActor;

		[NonSerialized]
		private CharClothWindParams _activeCfg;

		[NonSerialized]
		private GameObject _windZoneGo;

		[NonSerialized]
		private MagicaWindZone _windZone;

		[NonSerialized]
		private Vector3 _lastZonePos;

		[NonSerialized]
		private float _lastWeight = 943836882;

		[NonSerialized]
		private bool _selectedOverrideApplied;

		[NonSerialized]
		private bool _muteOverrideApplied;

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

		public override bool canCrossBlend => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override string info => "特写风场";

		[AsyncStateMachine(typeof(<Prepare>d__29))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharClothWindClip.<Prepare>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			((CharClothWindClip)(this)).EnsureAndApplyWind((1913848805), (((UnityEngine.Object)(_windZone) == (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnReverseEnter()
		{
			((CharClothWindClip)(this)).EnsureAndApplyWind((_length), (((byte)(1))) != 0);
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			((CharClothWindClip)(this)).EnsureAndApplyWind((time), (((UnityEngine.Object)(_windZone) == (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnExit()
		{
			((CharClothWindClip)(this)).CleanupWind();
		}

		protected override void OnReverse()
		{
			((CharClothWindClip)(this)).CleanupWind();
		}

		protected override void OnRootDisabled()
		{
			((CharClothWindClip)(this)).ReleaseAndClearRefs();
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		protected override void OnRootDestroyed()
		{
			((CharClothWindClip)(this)).ReleaseAndClearRefs();
			((Slate.ActionClip)(this)).OnRootDestroyed();
		}

		public override void OnCutsceneStopped()
		{
			((CharClothWindClip)(this)).ReleaseAndClearRefs();
		}

		private void ReleaseAndClearRefs()
		{
			((CharClothWindClip)(this)).CleanupWind();
			_handler = null;
			_cachedActor = null;
		}

		private unsafe void EnsureAndApplyWind(float localTime, bool force)
		{
			int num = 23;
			CharClothWindParams activeCfg = default;
			MagClothHandler magClothHandler = default;
			float num2 = default;
			MagicaWindZone magicaWindZone3 = default;
			MagicaWindZone magicaWindZone = default;
			float radius = default;
			Vector3 vector = default;
			EClothCategoryMask eClothCategoryMask = default;
			CharClothWindClip charClothWindClip2 = default;
			CharClothWindParams activeCfg2 = default;
			while (true)
			{
				MagicaWindZone magicaWindZone2;
				float num3;
				CharClothWindClip charClothWindClip;
				CharClothWindParams charClothWindParams;
				switch (num)
				{
				case 12:
					num = ((activeCfg.directionSpace != (EClothWindSpace)(1)) ? 9 : 18);
					break;
				case 18:
					if ((((Transform)(((GameObject)(_windZoneGo)).transform)).rotation) != (Quaternion.identity))
					{
						num = 3;
						break;
					}
					goto IL_02e0;
				case 2:
					if (((CharClothWindClip)(this)).TryResolveHandler(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
					{
						if (!force)
						{
							num = 6;
							break;
						}
						goto IL_041e;
					}
					return;
				case 19:
					if (Mathf.Abs((ExprUtility.Subtract((num2), (_lastWeight)))) <= 881761525)
					{
						return;
					}
					goto IL_016f;
				case 14:
					_lastWeight = num2;
					num = (Mathf.Approximately((activeCfg.influenceScale), (1908845755)) ? 26 : 17);
					break;
				case 1:
					((MagClothHandler)(magClothHandler)).ClearOverride((((CharClothWindClip)(this)).SourceId));
					_selectedOverrideApplied = (byte)(0) != 0;
					goto IL_028b;
				case 8:
				{
					MagicaWindZone windZone = _windZone;
					if (!(activeCfg.zoneRadius > 1555229842))
					{
						magicaWindZone3 = windZone;
						num = 15;
					}
					else
					{
						magicaWindZone3 = windZone;
						num = 11;
					}
					break;
				}
				case 7:
					magicaWindZone.radius = radius;
					_windZone.directionAngleX = activeCfg.pitchAngle;
					_windZone.directionAngleY = activeCfg.yawAngle;
					_windZone.turbulence = activeCfg.turbulence;
					_windZone.isAddition = activeCfg.additiveToSceneWind;
					num2 = ((Slate.ActionClip)(this)).GetClipWeight((localTime));
					_windZone.main = ExprUtility.Multiply((activeCfg.windSpeed), (num2));
					if (!force)
					{
						num = 19;
						break;
					}
					goto IL_016f;
				case 20:
					((Transform)(((GameObject)(_windZoneGo)).transform)).position = (vector);
					_lastZonePos = vector;
					goto IL_027f;
				case 27:
					eClothCategoryMask = (EClothCategoryMask)((int)(~activeCfg.targetMask) & (63));
					num = ((activeCfg.muteUnselectedParts && eClothCategoryMask != EClothCategoryMask.None) ? 22 : 5);
					break;
				case 11:
					magicaWindZone2 = magicaWindZone3;
					num3 = activeCfg.zoneRadius;
					goto IL_072a;
				case 16:
					charClothWindClip = charClothWindClip2;
					charClothWindParams = DefaultConfig;
					if (charClothWindParams == null)
					{
						activeCfg2 = charClothWindParams;
						charClothWindClip2 = charClothWindClip;
						num = 0;
						break;
					}
					goto IL_06fe;
				case 29:
					((Transform)(((GameObject)(_windZoneGo)).transform)).localRotation = (Quaternion.identity);
					goto IL_02e0;
				case 17:
				{
					ClothParamOverride clothParamOverride2 = new ClothParamOverride
					{
						weight = num2,
						overrideWindScale = ((byte)(1) != 0),
						windScale = activeCfg.influenceScale
					};
					((MagClothHandler)(magClothHandler)).SetOverride((((CharClothWindClip)(this)).SourceId), (EClothCategoryMask)((int)activeCfg.targetMask), in *(ClothParamOverride*)((UIntPtr)(&clothParamOverride2)), (10));
					_selectedOverrideApplied = (byte)(1) != 0;
					goto IL_028b;
				}
				case 28:
					charClothWindClip2._activeCfg = activeCfg2;
					goto IL_00d0;
				case 5:
					if (_muteOverrideApplied)
					{
						num = 4;
						break;
					}
					return;
				case 21:
					activeCfg = _activeCfg;
					if (activeCfg.targetMask != EClothCategoryMask.None)
					{
						num = 25;
						break;
					}
					return;
				case 26:
					if (_selectedOverrideApplied)
					{
						num = 1;
						break;
					}
					goto IL_028b;
				case 4:
					((MagClothHandler)(magClothHandler)).ClearOverride((((CharClothWindClip)(this)).SourceId + 100000));
					_muteOverrideApplied = (byte)(0) != 0;
					return;
				case 9:
					if ((((Transform)(((GameObject)(_windZoneGo)).transform)).localRotation) != (Quaternion.identity))
					{
						num = 29;
						break;
					}
					goto IL_02e0;
				case 13:
					charClothWindClip = this;
					charClothWindParams = ((BaseDialogueActorActionClip<CharClothWindParams>)(this)).GetCfg();
					if (charClothWindParams == null)
					{
						activeCfg2 = charClothWindParams;
						charClothWindClip2 = charClothWindClip;
						num = 16;
						break;
					}
					goto IL_06fe;
				case 24:
				{
					GameObject gameObject = new GameObject("[CharClothWindZone]");
					((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(52);
					_windZoneGo = gameObject;
					((Transform)(((GameObject)(_windZoneGo)).transform)).SetParent((Transform)(((UnityEngine.Component)(magClothHandler)).transform), (((byte)(0))) != 0);
					_windZone = ((GameObject)(_windZoneGo)).AddComponent<MagicaWindZone>();
					_windZone.mode = (MagicaWindZone.Mode)(1);
					_windZone.radius = 77489137;
					_lastZonePos = new Vector3(198212703, 198212703, 198212703);
					goto IL_0335;
				}
				case 0:
					charClothWindClip = charClothWindClip2;
					charClothWindParams = (DefaultConfig = new CharClothWindParams());
					goto IL_06fe;
				case 10:
				{
					vector = ((MagClothHandler)(magClothHandler)).GetActorBodyCenter();
					Vector3 vector2 = (vector) - (_lastZonePos);
					if (((Vector3*)((nint)(&vector2)))->sqrMagnitude > 1654600189)
					{
						num = 20;
						break;
					}
					goto IL_027f;
				}
				case 6:
					if (_activeCfg != null)
					{
						goto IL_00d0;
					}
					goto IL_041e;
				case 15:
					magicaWindZone2 = magicaWindZone3;
					num3 = 77489137;
					goto IL_072a;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					((Transform)(((GameObject)(_windZoneGo)).transform)).rotation = (Quaternion.identity);
					goto IL_02e0;
				case 22:
				{
					ClothParamOverride clothParamOverride = new ClothParamOverride
					{
						weight = num2,
						overrideWindScale = ((byte)(1) != 0),
						windScale = 1913848805
					};
					((MagClothHandler)(magClothHandler)).SetOverride((((CharClothWindClip)(this)).SourceId + 100000), (EClothCategoryMask)((int)eClothCategoryMask), in *(ClothParamOverride*)((UIntPtr)(&clothParamOverride)), (10));
					_muteOverrideApplied = (byte)(1) != 0;
					return;
				}
				case 25:
					{
						if ((UnityEngine.Object)(_windZone) == (UnityEngine.Object)(null))
						{
							num = 24;
							break;
						}
						goto IL_0335;
					}
					IL_0335:
					num = 10;
					break;
					IL_02e0:
					num = 8;
					break;
					IL_028b:
					num = 27;
					break;
					IL_00d0:
					num = 21;
					break;
					IL_041e:
					num = 13;
					break;
					IL_06fe:
					activeCfg2 = charClothWindParams;
					charClothWindClip2 = charClothWindClip;
					num = 28;
					break;
					IL_072a:
					radius = num3;
					magicaWindZone = magicaWindZone2;
					num = 7;
					break;
					IL_016f:
					num = 14;
					break;
					IL_027f:
					num = 12;
					break;
				}
			}
		}

		private void CleanupWind()
		{
						goto __obf_state_613_default;
			__obf_state_613_3:
				((MagClothHandler)(_handler)).ClearOverride((((CharClothWindClip)(this)).SourceId));
				goto IL_0091;
			__obf_state_613_5:
				UnityEngine.Object.Destroy((UnityEngine.Object)(_windZoneGo));
				_windZoneGo = null;
				_windZone = null;
				goto IL_0144;
			__obf_state_613_4:
				if (_muteOverrideApplied)
				{
					goto __obf_state_613_2;
				}
				goto IL_0121;
			__obf_state_613_2:
				((MagClothHandler)(_handler)).ClearOverride((((CharClothWindClip)(this)).SourceId + 100000));
				goto IL_0121;
			__obf_state_613_6:
				_selectedOverrideApplied = (byte)(0) != 0;
				_muteOverrideApplied = (byte)(0) != 0;
				if ((UnityEngine.Object)(_windZoneGo) != (UnityEngine.Object)(null))
				{
					goto __obf_state_613_5;
				}
				goto IL_0144;
			__obf_state_613_default:
				if ((UnityEngine.Object)(_handler) != (UnityEngine.Object)(null))
				{
					goto __obf_state_613_1;
				}
				goto IL_0121;
			__obf_state_613_1:
				if (_selectedOverrideApplied)
				{
					goto __obf_state_613_3;
				}
				goto IL_0091;
			__obf_state_613_7:
				{
					_activeCfg = null;
					_lastWeight = 943836882;
					return;
				}
			IL_0144:
				goto __obf_state_613_7;
			IL_0091:
				goto __obf_state_613_4;
			IL_0121:
				goto __obf_state_613_6;


		}

		private unsafe bool TryResolveHandler(out MagClothHandler handler)
		{
			int num = 4;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((CharClothWindClip)(this)).CleanupWind();
					goto IL_0090;
				default:
					gameObject = ((Slate.ActionClip)(this)).GetActor();
					num = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 6 : 1);
					break;
				case 2:
					_cachedActor = gameObject;
					((GameObject)(gameObject)).TryGetComponent(out _handler);
					goto IL_007d;
				case 5:
					if (!(UnityEngine.Object)(_handler) == (UnityEngine.Object)(null))
					{
						goto IL_007d;
					}
					goto IL_0085;
				case 6:
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(_cachedActor))
					{
						num = 5;
						break;
					}
					goto IL_0085;
				case 3:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(_cachedActor))
					{
						num = 7;
						break;
					}
					goto IL_0090;
				case 1:
					((CharClothWindClip)(this)).CleanupWind();
					_cachedActor = null;
					_handler = null;
					handler = null;
					return (byte)(0) != 0;
				case 0:
					{
						handler = _handler;
						return (UnityEngine.Object)(handler) != (UnityEngine.Object)(null);
					}
					IL_0090:
					num = 2;
					break;
					IL_0085:
					num = 3;
					break;
					IL_007d:
					num = 0;
					break;
				}
			}
		}
	}
}

namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Name("播放Legacy动画", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画")]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_PlayLegacyAnimation : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_PlayLegacyAnimation>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_PlayLegacyAnimationFormatter : MemoryPackFormatter<CLIP_PlayLegacyAnimation>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PlayLegacyAnimation value)
			{
				CLIP_PlayLegacyAnimation.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PlayLegacyAnimation value)
			{
				CLIP_PlayLegacyAnimation.Deserialize(ref reader, ref value);
			}
		}

		private Animation _animationComponent;

		public string _animationClipKey;

		private AnimationClip _animationClip;

		private float _cachedAnimationClipLength = 943836882;

		[fsSerializeAs("astl")]
		[MemoryPackOrder(2)]
		public bool autoScaleTimeline;

		[fsHideInInspector]
		public FP startPlayTime;

		[fsHideInInspector]
		public FP lastTime;

		[NonSerialized]
		private EventDispatcherComponent alignDispatcher;

		[NonSerialized]
		public Action AlignCallback;

		public Vector3 actorPostion { get; set; } = Vector3.zero;

		public Quaternion actorRotation { get; set; } = Quaternion.identity;

		public Animation AnimationComponentComponent
		{
			get
			{
				GameObject gameObject = default;
								goto __obf_state_785_default;
				__obf_state_785_default:
					gameObject = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject();
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return null;
					}
					goto __obf_state_785_3;
				__obf_state_785_0:
					_animationComponent = ((GameObject)(gameObject)).GetComponentInChildren<Animation>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((UnityEngine.Object)(_animationComponent) == (UnityEngine.Object)(null))
					{
						goto __obf_state_785_1;
					}
					goto IL_0022;
				__obf_state_785_3:
					if ((UnityEngine.Object)(_animationComponent) == (UnityEngine.Object)(null))
					{
						goto __obf_state_785_0;
					}
					goto IL_0022;
				__obf_state_785_1:
					_animationComponent = ((GameObject)(gameObject)).AddComponent<Animation>();
					((Animation)(_animationComponent)).playAutomatically = (((byte)(0))) != 0;
					((UnityEngine.Object)(_animationComponent)).hideFlags = (HideFlags)(52);
					goto IL_0022;
				__obf_state_785_4:
					{
						return _animationComponent;
					}
				IL_0022:
					goto __obf_state_785_4;


			}
		}

		public unsafe AnimationClip AnimationClip
		{
			get
			{
				int num = 5;
				AnimationClip animationClip = default;
				CLIP_PlayLegacyAnimation cLIP_PlayLegacyAnimation = default;
				CLIP_PlayLegacyAnimation cLIP_PlayLegacyAnimation3 = default;
				float cachedAnimationClipLength = default;
				while (true)
				{
					CLIP_PlayLegacyAnimation cLIP_PlayLegacyAnimation2;
					float num2;
					switch (num)
					{
					case 7:
						if (((CLIP_PlayLegacyAnimation)(this)).TryGetAnimationClip((string)(_animationClipKey), out *(AnimationClip*)((UIntPtr)(&animationClip))))
						{
							num = 3;
							break;
						}
						goto IL_00cf;
					case 2:
						cLIP_PlayLegacyAnimation2 = cLIP_PlayLegacyAnimation;
						num2 = 1913848805;
						goto IL_010f;
					case 8:
						return _animationClip;
					case 6:
						if (!string.IsNullOrEmpty(_animationClipKey))
						{
							num = 7;
							break;
						}
						return null;
					case 0:
						cLIP_PlayLegacyAnimation2 = cLIP_PlayLegacyAnimation;
						num2 = ((AnimationClip)(_animationClip)).length;
						goto IL_010f;
					case 4:
						cLIP_PlayLegacyAnimation3._cachedAnimationClipLength = cachedAnimationClipLength;
						goto IL_00cf;
					default:
						num = ((UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null) ? 8 : 6);
						break;
					case 3:
						_animationClip = animationClip;
						if (!(UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null))
						{
							cLIP_PlayLegacyAnimation = this;
							num = 2;
						}
						else
						{
							cLIP_PlayLegacyAnimation = this;
							num = 0;
						}
						break;
					case 1:
						{
							return _animationClip;
						}
						IL_00cf:
						num = 1;
						break;
						IL_010f:
						cachedAnimationClipLength = num2;
						cLIP_PlayLegacyAnimation3 = cLIP_PlayLegacyAnimation2;
						num = 4;
						break;
					}
				}
			}
		}

		public override bool isValid => (UnityEngine.Object)(((CLIP_PlayLegacyAnimation)(this)).AnimationClip) != (UnityEngine.Object)(null);

		public override FP length
		{
			get
			{
				int num = 2;
				FP fP2 = default;
				float num2 = default;
				FP fP = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						return (FP)(ExprUtility.Multiply((-1691519837), (0)));
					default:
					{
						TraceRt.ViewEnter((506863190));
						bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
						TraceRt.ViewExit();
						num = (flag ? 0 : 7);
						break;
					}
					case 1:
						fP2 = (FP)(num2);
						goto IL_00a6;
					case 3:
					{
						FP fP3 = (fP2) - (fP);
						if (!(fP3) < ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
						{
							return fP3;
						}
						num = 6;
						break;
					}
					case 5:
						fP2 = ((FP)(((CLIP_PlayLegacyAnimation)(this)).endCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
						if ((fP2) > ((FP)(num2)))
						{
							num = 4;
							break;
						}
						goto IL_00a6;
					case 4:
						fP2 = (FP)(num2);
						goto IL_00a6;
					case 0:
						num2 = ((CLIP_PlayLegacyAnimation)(this)).animationClipLength;
						fP = ((FP)(((CLIP_PlayLegacyAnimation)(this)).startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
						num = ((((CLIP_PlayLegacyAnimation)(this)).endCutFrame > 0) ? 5 : 1);
						break;
					case 6:
						{
							return (FP)(0);
						}
						IL_00a6:
						num = 3;
						break;
					}
				}
			}
		}

		private FP originLength
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (FP)(ExprUtility.Multiply((-1691519837), (0)));
					case 2:
						return ((FP)(TSMath.CeilToInt((((FP)(((CLIP_PlayLegacyAnimation)(this)).animationClipLength)) / (EngineTime.fixedDeltaTime_Orignal))))) * (EngineTime.fixedDeltaTime_Orignal);
					}
					TraceRt.ViewEnter((34089050));
					bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
					TraceRt.ViewExit();
					num = (flag ? 2 : 1);
				}
			}
		}

		private float animationClipLength
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((UnityEngine.Object)(((CLIP_PlayLegacyAnimation)(this)).AnimationClip) != (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						return 1913848805;
					default:
						num = ((_cachedAnimationClipLength > 1913848805) ? 1 : 3);
						break;
					case 2:
						return ((AnimationClip)(((CLIP_PlayLegacyAnimation)(this)).AnimationClip)).length;
					case 1:
						return _cachedAnimationClipLength;
					}
				}
			}
		}

		public override bool preSample => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public int startCutFrame { get; set; }

		public int endCutFrame { get; set; }

		public void UpdateActorTransform()
		{
			int num = 0;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject();
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Transform)(((GameObject)(gameObject)).transform)).SetLocalPositionAndRotation((((CLIP_PlayLegacyAnimation)(this)).actorPostion), (((CLIP_PlayLegacyAnimation)(this)).actorRotation));
					return;
				}
				num = 1;
			}
		}

		private bool TryGetAnimationClip(string key, out AnimationClip clip)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					clip = null;
					num = ((!string.IsNullOrEmpty(key)) ? 0 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					clip = MonoUtil.LoadAnimationClip((string)(key));
					return (UnityEngine.Object)(clip) != (UnityEngine.Object)(null);
				}
			}
		}

		public void AutoScale()
		{
			Timeline timeline2 = default;
						goto __obf_state_786_default;
			__obf_state_786_1:
				{
					Timeline timeline = timeline2;
					TraceRt.ViewEnter((ExprUtility.Xor((-1354897954), (-1171605877))));
					FP fP = ((Game.Base.UniScript.TL.ActionClip)(this)).length;
					TraceRt.ViewExit();
					TraceRt.ViewEnter((400919003));
					((Timeline)(timeline)).length = (fP);
					TraceRt.ViewExit();
					return;
				}
			__obf_state_786_4:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_786_0;
			__obf_state_786_2:
				{
					TraceRt.ViewEnter((99876887));
					FP fP2 = ((Game.Base.UniScript.TL.ActionClip)(this)).length;
					TraceRt.ViewExit();
					if ((fP2) > ((FP)(0)))
					{
						goto __obf_state_786_1;
					}
					return;
				}
			__obf_state_786_0:
				timeline2 = ((Game.Base.UniScript.TL.ActionClip)(this)).root as Timeline;
				if (timeline2 != null)
				{
					goto __obf_state_786_2;
				}
				return;
			__obf_state_786_default:
				if (!autoScaleTimeline)
				{
					return;
				}
				goto __obf_state_786_4;


		}

		public unsafe void RegisterAlignAnimation()
		{
			ClipAlignRegistration.Register((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor), ref alignDispatcher, (Action)(AlignCallback));
		}

		public unsafe void UnregisterAlignAnimation()
		{
			ClipAlignRegistration.Unregister(ref alignDispatcher, (Action)(AlignCallback));
		}

		static CLIP_PlayLegacyAnimation()
		{
			CLIP_PlayLegacyAnimation.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_787_default;
			__obf_state_787_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PlayLegacyAnimation[]>())
				{
					goto __obf_state_787_3;
				}
				return;
			__obf_state_787_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PlayLegacyAnimation>())
				{
					goto __obf_state_787_2;
				}
				goto IL_003a;
			__obf_state_787_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PlayLegacyAnimation[]>)(new ArrayFormatter<CLIP_PlayLegacyAnimation>()));
				return;
			__obf_state_787_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PlayLegacyAnimation>)(new CLIP_PlayLegacyAnimationFormatter()));
					goto IL_003a;
				}
			IL_003a:
				goto __obf_state_787_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PlayLegacyAnimation? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.autoScaleTimeline);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PlayLegacyAnimation? value)
		{
			int num = 5;
			byte b = default;
			int id = default;
			bool flag = default;
			int num2 = default;
			byte b2 = default;
			FP fP = default;
			int uid = default;
			bool enable = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_070c;
				case 29:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 17:
					value._id = id;
					goto IL_04c8;
				case 25:
					value.autoScaleTimeline = flag;
					return;
				case 28:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0374;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_0594;
				case 16:
					value = new CLIP_PlayLegacyAnimation();
					num = (MemoryPackSerializer.release ? 0 : 7);
					break;
				case 2:
					if (value != null)
					{
						goto IL_043b;
					}
					goto IL_04e3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 26;
					}
					else
					{
						num = 3;
					}
					break;
				case 39:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_053c;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_0594;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 5)
					{
					}
					goto IL_0594;
				case 4:
					num = ((value == null) ? 42 : 9);
					break;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PlayLegacyAnimation)), ((b2)), ((b)));
					return;
				case 13:
					value._startTime = fP;
					goto IL_053c;
				case 30:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_03c2;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0594;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_0594;
				case 12:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.autoScaleTimeline = flag;
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0594;
				case 21:
					num = ((b <= b2) ? 4 : 43);
					break;
				case 9:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					flag = value.autoScaleTimeline;
					goto IL_0290;
				case 34:
					value.autoScaleTimeline = flag;
					return;
				case 8:
					value._startTime = fP;
					goto IL_0374;
				case 3:
					value = null;
					return;
				case 42:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0290;
				case 0:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_04c8;
				case 26:
					b2 = (byte)num2;
					num = ((b == b2) ? 33 : 21);
					break;
				case 19:
					value._uid = uid;
					goto IL_070c;
				case 33:
					num = ((value == null) ? 40 : 20);
					break;
				case 23:
					value._id = id;
					goto IL_02f8;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0594;
				case 35:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0212;
				case 41:
					value._enable = enable;
					goto IL_0284;
				case 20:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					flag = value.autoScaleTimeline;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_043b;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_0594;
				case 7:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_02f8;
				case 27:
					value._uid = uid;
					goto IL_03c2;
				case 37:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 18:
					value._enable = enable;
					goto IL_0212;
				case 36:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0284;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 15;
						break;
					}
					goto IL_0594;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, bool>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_04e3;
				case 24:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
						_ = 5;
						goto IL_0594;
					}
					IL_0284:
					num = 1;
					break;
					IL_0212:
					num = 30;
					break;
					IL_070c:
					num = 37;
					break;
					IL_02f8:
					num = 28;
					break;
					IL_0594:
					num = 2;
					break;
					IL_053c:
					num = 36;
					break;
					IL_0290:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 31 : 14);
						break;
					}
					goto IL_0594;
					IL_0374:
					num = 35;
					break;
					IL_043b:
					num = 12;
					break;
					IL_04e3:
					num = 16;
					break;
					IL_04c8:
					num = 39;
					break;
					IL_03c2:
					num = 29;
					break;
				}
			}
		}
	}
}

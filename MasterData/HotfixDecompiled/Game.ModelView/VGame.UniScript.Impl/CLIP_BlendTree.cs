namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_BlendTree : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_BlendTree>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_BlendTreeFormatter : MemoryPackFormatter<CLIP_BlendTree>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_BlendTree value)
			{
				CLIP_BlendTree.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_BlendTree value)
			{
				CLIP_BlendTree.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		private CharacterAnimator _animation;

		[SerializeField]
		public float ExitFade;

		[fsSerializeAs("_blendIn")]
		[MemoryPackOrder(0)]
		public FP _blendIn = (FP)(CharacterAnimator.DefaultFadeDuration);

		[NonSerialized]
		public AnimancerState _state;

		public CharacterAnimator animatorComponent;

		[fsSerializeAs("_animationClipKey1")]
		[MemoryPackOrder(1)]
		public string _animationClipKey1;

		[fsSerializeAs("_animationClipKey2")]
		[MemoryPackOrder(2)]
		public string _animationClipKey2;

		public LinearMixerState blendTree;

		public CharacterAnimator AnimationComponent
		{
			get
			{
				GameObject gameObject = default;
								goto __obf_state_767_default;
				__obf_state_767_1:
					_animation = ((GameObject)(gameObject)).GetComponentInChildren<CharacterAnimator>();
					if ((UnityEngine.Object)(_animation) == (UnityEngine.Object)(null))
					{
						goto __obf_state_767_4;
					}
					goto IL_0034;
				__obf_state_767_0:
					if ((UnityEngine.Object)(_animation) == (UnityEngine.Object)(null))
					{
						goto __obf_state_767_1;
					}
					goto IL_0034;
				__obf_state_767_default:
					gameObject = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject();
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						goto __obf_state_767_0;
					}
					return null;
				__obf_state_767_4:
					_animation = ((GameObject)(gameObject)).AddComponent<CharacterAnimator>();
					((UnityEngine.Object)(_animation)).hideFlags = (HideFlags)(ExprUtility.Add((582985239), (-582985187)));
					goto IL_0034;
				__obf_state_767_2:
					{
						return _animation;
					}
				IL_0034:
					goto __obf_state_767_2;


			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_768_default;
				__obf_state_768_default:
					if ((UnityEngine.Object)(((CLIP_BlendTree)(this)).AnimationComponent) != (UnityEngine.Object)(null))
					{
						goto __obf_state_768_0;
					}
					goto IL_0048;
				__obf_state_768_0:
					if ((UnityEngine.Object)(((CLIP_BlendTree)(this)).AnimationClip1) != (UnityEngine.Object)(null))
					{
						goto __obf_state_768_2;
					}
					goto IL_0048;
				__obf_state_768_2:
					return (UnityEngine.Object)(((CLIP_BlendTree)(this)).AnimationClip2) != (UnityEngine.Object)(null);
				__obf_state_768_3:
					{
						return (byte)(0) != 0;
					}
				IL_0048:
					goto __obf_state_768_3;


			}
		}

		public override FP length
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (FP)(ExprUtility.Multiply((-1691519837), (0)));
					case 1:
						return (((FP)(TSMath.CeilToInt((((FP)(((AnimationClip)(((CLIP_BlendTree)(this)).AnimationClip1)).length - ExitFade)) / (EngineTime.fixedDeltaTime_Orignal))))) * (EngineTime.fixedDeltaTime_Orignal)) - ((FP)(240918158));
					}
					TraceRt.ViewEnter((ExprUtility.Xor((1054553210), (558008811))));
					bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
					TraceRt.ViewExit();
					num = ((!flag) ? 2 : 1);
				}
			}
		}

		public override FP blendIn => _blendIn;

		public AnimationClip AnimationClip1
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (string.IsNullOrEmpty(_animationClipKey1))
						{
							return null;
						}
						break;
					case 1:
						return AssetCache.GetCachedAssetAutoLoad<AnimationClip>((string)(_animationClipKey1));
					}
					num = 1;
				}
			}
		}

		public AnimationClip AnimationClip2
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (string.IsNullOrEmpty(_animationClipKey2))
						{
							return null;
						}
						break;
					case 0:
						return AssetCache.GetCachedAssetAutoLoad<AnimationClip>((string)(_animationClipKey2));
					}
					num = 0;
				}
			}
		}

		static CLIP_BlendTree()
		{
			CLIP_BlendTree.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_769_default;
			__obf_state_769_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_BlendTree>)(new CLIP_BlendTreeFormatter()));
				goto IL_003f;
			__obf_state_769_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_BlendTree>())
				{
					goto __obf_state_769_3;
				}
				goto IL_003f;
			__obf_state_769_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_BlendTree[]>)(new ArrayFormatter<CLIP_BlendTree>()));
				return;
			__obf_state_769_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_BlendTree[]>())
					{
						goto __obf_state_769_2;
					}
					return;
				}
			IL_003f:
				goto __obf_state_769_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_BlendTree? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._blendIn);
			writer.WriteString(value._animationClipKey1);
			writer.WriteString(value._animationClipKey2);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_BlendTree? value)
		{
			int num = 6;
			bool enable = default;
			byte b = default;
			int id = default;
			FP fP2 = default;
			int uid = default;
			FP fP = default;
			string animationClipKey = default;
			string animationClipKey2 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_0125;
				case 35:
					id = 0;
					fP2 = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP = default;
					animationClipKey = null;
					animationClipKey2 = null;
					goto IL_05fb;
				case 28:
					if (4 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0916;
				case 10:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._blendIn;
					animationClipKey = value._animationClipKey1;
					animationClipKey2 = value._animationClipKey2;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					animationClipKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					animationClipKey2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_065a;
				case 20:
					value._blendIn = fP;
					goto IL_038d;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_0125;
				case 36:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05bf;
				case 26:
					animationClipKey2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 7;
					goto IL_0125;
				case 23:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 17:
					value = null;
					return;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_0125;
				case 43:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_04f0;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_0125;
				case 30:
					b2 = (byte)num2;
					num = ((b != b2) ? 19 : 39);
					break;
				case 14:
					value._uid = uid;
					goto IL_0826;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0125;
				case 55:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_038d;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_0125;
				case 3:
					num = ((value == null) ? 35 : 4);
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 31;
						break;
					}
					goto IL_0125;
				case 49:
					value._animationClipKey2 = animationClipKey2;
					return;
				case 52:
					value._id = id;
					goto IL_049a;
				case 32:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0328;
				case 7:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_04e4;
				case 13:
					value._animationClipKey1 = animationClipKey;
					goto IL_0328;
				case 50:
					value._uid = uid;
					goto IL_0916;
				case 4:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._blendIn;
					animationClipKey = value._animationClipKey1;
					animationClipKey2 = value._animationClipKey2;
					goto IL_05fb;
				case 45:
					value._enable = enable;
					goto IL_05cb;
				case 22:
					value._animationClipKey2 = animationClipKey2;
					return;
				case 8:
					value._startTime = fP2;
					goto IL_04f0;
				case 27:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0636;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_0125;
				case 38:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_BlendTree)), ((b2)), ((b)));
					return;
				case 19:
					num = ((b <= b2) ? 3 : 38);
					break;
				case 39:
					num = ((value == null) ? 18 : 10);
					break;
				case 15:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 24:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._uid = uid;
					value._blendIn = fP;
					value._animationClipKey1 = animationClipKey;
					value._animationClipKey2 = animationClipKey2;
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP2)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(FP*)((UIntPtr)(&fP)));
					animationClipKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					animationClipKey2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0171;
				case 0:
					value._id = id;
					goto IL_04e4;
				case 41:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_067c;
				case 51:
					animationClipKey2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
					}
					goto IL_0125;
				case 16:
					value._startTime = fP2;
					goto IL_067c;
				case 9:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0826;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 30;
					}
					else
					{
						num = 17;
					}
					break;
				case 11:
					value._animationClipKey1 = animationClipKey;
					goto IL_08fe;
				case 5:
					value._blendIn = fP;
					goto IL_0636;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_0125;
				case 12:
					value._enable = enable;
					goto IL_05bf;
				case 44:
					animationClipKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_0125;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0125;
				case 2:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_05cb;
				case 42:
					if (value == null)
					{
						goto IL_0171;
					}
					goto IL_065a;
				case 29:
					value = new CLIP_BlendTree();
					num = ((!MemoryPackSerializer.release) ? 7 : 37);
					break;
				case 33:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_08fe;
				case 37:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_049a;
				case 53:
					{
						animationClipKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 6)
						{
							num = 51;
							break;
						}
						goto IL_0125;
					}
					IL_05bf:
					num = 9;
					break;
					IL_0125:
					num = 42;
					break;
					IL_038d:
					num = 32;
					break;
					IL_08fe:
					num = 23;
					break;
					IL_0826:
					num = 27;
					break;
					IL_065a:
					num = 24;
					break;
					IL_067c:
					num = 2;
					break;
					IL_0171:
					num = 29;
					break;
					IL_04f0:
					num = 36;
					break;
					IL_0916:
					num = 55;
					break;
					IL_0636:
					num = 33;
					break;
					IL_05cb:
					num = 28;
					break;
					IL_04e4:
					num = 41;
					break;
					IL_0328:
					num = 15;
					break;
					IL_049a:
					num = 43;
					break;
					IL_05fb:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 1);
						break;
					}
					goto IL_0125;
				}
			}
		}
	}
}

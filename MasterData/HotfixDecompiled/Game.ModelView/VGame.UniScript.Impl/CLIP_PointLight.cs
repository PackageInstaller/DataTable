namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(PointLightTimelineTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Game.Base.UniScript.CanvasCore.Design.Name("点光源", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("点光源", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("灯光")]
	[ViewScript]
	[ExecuteInEdit]
	public class CLIP_PointLight : KeyableActionClip, IMemoryPackable<CLIP_PointLight>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_PointLightFormatter : MemoryPackFormatter<CLIP_PointLight>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PointLight value)
			{
				CLIP_PointLight.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PointLight value)
			{
				CLIP_PointLight.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length = (FP)(ExprUtility.Xor((-2097817526), (-2097817525)));

		public override FP length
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

		public override object animatedParametersTarget
		{
			get
			{
				int num = 1;
				PointLightTimelineTrack pointLightTimelineTrack = default;
				while (true)
				{
					switch (num)
					{
					default:
						pointLightTimelineTrack = ((Game.Base.UniScript.TL.ActionClip)(this)).parent as PointLightTimelineTrack;
						if (pointLightTimelineTrack != null)
						{
							break;
						}
						return null;
					case 0:
						return ((PointLightTimelineTrack)(pointLightTimelineTrack)).PointLightGo;
					}
					num = 0;
				}
			}
		}

		static CLIP_PointLight()
		{
			CLIP_PointLight.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_829_default;
			__obf_state_829_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.Animation.EaseType>)(new UnmanagedFormatter<Game.Base.UniScript.CanvasCore.Animation.EaseType>()));
				return;
			__obf_state_829_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PointLight[]>())
				{
					goto __obf_state_829_1;
				}
				goto IL_003f;
			__obf_state_829_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.Animation.EaseType>())
				{
					goto __obf_state_829_0;
				}
				return;
			__obf_state_829_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PointLight[]>)(new ArrayFormatter<CLIP_PointLight>()));
				goto IL_003f;
			__obf_state_829_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PointLight>())
				{
					goto __obf_state_829_5;
				}
				goto IL_0037;
			__obf_state_829_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PointLight>)(new CLIP_PointLightFormatter()));
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_829_3;
			IL_003f:
				goto __obf_state_829_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PointLight? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.interpolation, in value._blendOut, in value._blendIn);
			writer.WritePackable(in value._animationData);
			writer.WriteUnmanaged(in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PointLight? value)
		{
			int num = 34;
			int uid = default;
			byte b2 = default;
			FP fP3 = default;
			FP fP2 = default;
			bool enable = default;
			Game.Base.UniScript.CanvasCore.Animation.EaseType easeType = default;
			FP fP = default;
			VGame.ModelView.UniScript.Timeline.AnimationDataCollection animationDataCollection = default;
			int id = default;
			FP fP4 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b2 != 8)
					{
						num = 13;
						break;
					}
					goto IL_0156;
				case 18:
					value._blendIn = fP3;
					goto IL_02e4;
				case 42:
					if (5 <= b2)
					{
						num = 56;
						break;
					}
					goto IL_02d8;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b2 != 9)
					{
					}
					goto IL_0156;
				case 64:
					num = ((value == null) ? 50 : 7);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b2 != 7)
					{
						num = 8;
						break;
					}
					goto IL_0156;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType, FP, FP>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)), out *(FP*)((UIntPtr)(&fP)), out *(FP*)((UIntPtr)(&fP3)));
					animationDataCollection = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<VGame.ModelView.UniScript.Timeline.AnimationDataCollection>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP4)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(FP*)((UIntPtr)(&fP2)));
					goto IL_022d;
				case 20:
					if (7 <= b2)
					{
						num = 19;
						break;
					}
					goto IL_0215;
				case 52:
					if (5 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_0841;
				case 2:
					num = ((b2 <= b) ? 64 : 24);
					break;
				case 30:
					if (9 <= b2)
					{
						num = 41;
						break;
					}
					return;
				case 4:
					if (6 <= b2)
					{
						num = 22;
						break;
					}
					goto IL_09e4;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					if (b2 != (1))
					{
						num = 29;
						break;
					}
					goto IL_0156;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					if (b2 != 4)
					{
						num = 25;
						break;
					}
					goto IL_0156;
				case 46:
					value._animationData = animationDataCollection;
					goto IL_084d;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PointLight)), ((b)), ((b2)));
					return;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b2 != 5)
					{
						num = 36;
						break;
					}
					goto IL_0156;
				case 55:
					if (4 <= b2)
					{
						num = 46;
						break;
					}
					goto IL_084d;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b2 != 2)
					{
						num = 53;
						break;
					}
					goto IL_0156;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 54;
						break;
					}
					goto IL_037a;
				case 59:
					value._animationData = animationDataCollection;
					goto IL_026e;
				case 45:
					if (6 <= b2)
					{
						num = 32;
						break;
					}
					goto IL_0865;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					if (b2 != 6)
					{
						num = 63;
						break;
					}
					goto IL_0156;
				case 65:
					num = ((value != null) ? 6 : 51);
					break;
				case 56:
					value._id = id;
					goto IL_02d8;
				case 54:
					value.interpolation = easeType;
					goto IL_037a;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					if (b2 != 4)
					{
						num = 26;
						break;
					}
					goto IL_0156;
				case 22:
					value._startTime = fP4;
					goto IL_09e4;
				case 7:
					easeType = value.interpolation;
					fP = value._blendOut;
					fP3 = value._blendIn;
					animationDataCollection = value._animationData;
					id = value._id;
					fP4 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					goto IL_087d;
				case 39:
					if (8 <= b2)
					{
						num = 57;
						break;
					}
					goto IL_02b4;
				case 32:
					value._startTime = fP4;
					goto IL_0865;
				case 57:
					value._uid = uid;
					goto IL_02b4;
				case 62:
					if (7 <= b2)
					{
						num = 48;
						break;
					}
					goto IL_02c0;
				case 37:
					value._blendIn = fP3;
					goto IL_0888;
				case 48:
					value._enable = enable;
					goto IL_02c0;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = (MemoryPackSerializer.release ? 9 : 9);
						num = 47;
					}
					else
					{
						num = 5;
					}
					break;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					if (b2 != 6)
					{
						num = 16;
						break;
					}
					goto IL_0156;
				case 33:
					value.interpolation = easeType;
					goto IL_0300;
				case 19:
					value._enable = enable;
					goto IL_0215;
				case 27:
					value._id = id;
					goto IL_0841;
				case 44:
					if (2 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_06b4;
				case 43:
					if (2 <= b2)
					{
						num = 60;
						break;
					}
					goto IL_098c;
				case 6:
					easeType = value.interpolation;
					fP = value._blendOut;
					fP3 = value._blendIn;
					animationDataCollection = value._animationData;
					id = value._id;
					fP4 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					goto IL_0b27;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b2 != 7)
					{
						num = 67;
						break;
					}
					goto IL_0156;
				case 5:
					value = null;
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b2 != 8)
					{
						num = 3;
						break;
					}
					goto IL_0156;
				case 60:
					value._blendOut = fP;
					goto IL_098c;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b2 != 5)
					{
						num = 66;
						break;
					}
					goto IL_0156;
				case 61:
					value.interpolation = easeType;
					value._blendOut = fP;
					value._blendIn = fP3;
					value._animationData = animationDataCollection;
					value._id = id;
					value._startTime = fP4;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					return;
				case 28:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 33;
						break;
					}
					goto IL_0300;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					if (b2 != 3)
					{
						num = 0;
						break;
					}
					goto IL_0156;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					if (b2 != 3)
					{
						num = 23;
						break;
					}
					goto IL_0156;
				case 49:
					value._uid = uid;
					goto IL_01ec;
				case 41:
					value._length = fP2;
					return;
				case 15:
					if (4 <= b2)
					{
						num = 59;
						break;
					}
					goto IL_026e;
				case 40:
					value = new CLIP_PointLight();
					num = (MemoryPackSerializer.release ? 1 : 28);
					break;
				case 58:
					if (8 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_01ec;
				case 31:
					value._length = fP2;
					return;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b2 != 2)
					{
						num = 9;
						break;
					}
					goto IL_0156;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_0156;
				case 17:
					if (3 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_0888;
				case 50:
					easeType = (Game.Base.UniScript.CanvasCore.Animation.EaseType)(0);
					fP = default;
					fP3 = default;
					animationDataCollection = null;
					id = 0;
					fP4 = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP2 = default;
					goto IL_087d;
				case 14:
					if (value == null)
					{
						goto IL_022d;
					}
					goto IL_0b27;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					_ = 9;
					goto IL_0156;
				case 35:
					if (3 <= b2)
					{
						num = 18;
						break;
					}
					goto IL_02e4;
				case 10:
					if (9 <= b2)
					{
						num = 31;
						break;
					}
					return;
				case 47:
					b = (byte)num2;
					num = ((b2 != b) ? 2 : 65);
					break;
				case 38:
					{
						value._blendOut = fP;
						goto IL_06b4;
					}
					IL_02d8:
					num = 4;
					break;
					IL_0865:
					num = 62;
					break;
					IL_026e:
					num = 42;
					break;
					IL_0215:
					num = 58;
					break;
					IL_037a:
					num = 44;
					break;
					IL_01ec:
					num = 10;
					break;
					IL_022d:
					num = 40;
					break;
					IL_0b27:
					num = 61;
					break;
					IL_084d:
					num = 52;
					break;
					IL_098c:
					num = 35;
					break;
					IL_06b4:
					num = 17;
					break;
					IL_0300:
					num = 43;
					break;
					IL_02e4:
					num = 55;
					break;
					IL_09e4:
					num = 20;
					break;
					IL_0888:
					num = 15;
					break;
					IL_02c0:
					num = 39;
					break;
					IL_02b4:
					num = 30;
					break;
					IL_087d:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 12 : 11);
						break;
					}
					goto IL_0156;
					IL_0156:
					num = 14;
					break;
					IL_0841:
					num = 45;
					break;
				}
			}
		}
	}
}

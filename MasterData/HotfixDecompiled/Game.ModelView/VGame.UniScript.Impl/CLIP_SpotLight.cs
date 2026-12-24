namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(SpotLightTimelineTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Game.Base.UniScript.CanvasCore.Design.Name("聚光灯", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("聚光灯", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("灯光")]
	[ViewScript]
	[ExecuteInEdit]
	public class CLIP_SpotLight : KeyableActionClip, IMemoryPackable<CLIP_SpotLight>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_SpotLightFormatter : MemoryPackFormatter<CLIP_SpotLight>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SpotLight value)
			{
				CLIP_SpotLight.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_SpotLight value)
			{
				CLIP_SpotLight.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length = (FP)(1);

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
				SpotLightTimelineTrack spotLightTimelineTrack = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((SpotLightTimelineTrack)(spotLightTimelineTrack)).LightGo;
					}
					spotLightTimelineTrack = ((Game.Base.UniScript.TL.ActionClip)(this)).parent as SpotLightTimelineTrack;
					if (spotLightTimelineTrack != null)
					{
						num = 0;
						continue;
					}
					return null;
				}
			}
		}

		static CLIP_SpotLight()
		{
			CLIP_SpotLight.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_830_default;
			__obf_state_830_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SpotLight>)(new CLIP_SpotLightFormatter()));
				goto IL_0081;
			__obf_state_830_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.Animation.EaseType>())
				{
					goto __obf_state_830_4;
				}
				return;
			__obf_state_830_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SpotLight>())
				{
					goto __obf_state_830_5;
				}
				goto IL_0081;
			__obf_state_830_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SpotLight[]>())
				{
					goto __obf_state_830_2;
				}
				goto IL_0037;
			__obf_state_830_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.Animation.EaseType>)(new UnmanagedFormatter<Game.Base.UniScript.CanvasCore.Animation.EaseType>()));
				return;
			__obf_state_830_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SpotLight[]>)(new ArrayFormatter<CLIP_SpotLight>()));
					goto IL_0037;
				}
			IL_0081:
				goto __obf_state_830_3;
			IL_0037:
				goto __obf_state_830_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SpotLight? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_SpotLight? value)
		{
			int num = 2;
			FP fP4 = default;
			byte b = default;
			Game.Base.UniScript.CanvasCore.Animation.EaseType easeType = default;
			FP fP2 = default;
			FP fP = default;
			int id = default;
			FP fP3 = default;
			bool enable = default;
			int num2 = default;
			VGame.ModelView.UniScript.Timeline.AnimationDataCollection animationDataCollection = default;
			int uid = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					value._blendIn = fP4;
					goto IL_013d;
				case 43:
					if (9 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 58:
					if (value != null)
					{
						goto IL_0155;
					}
					goto IL_0447;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0a80;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_0a80;
				case 9:
					value._blendIn = fP4;
					goto IL_0ac1;
				case 55:
					if (9 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 27:
					value._blendOut = fP2;
					goto IL_0b3d;
				case 45:
					value._length = fP;
					return;
				case 0:
					value._id = id;
					goto IL_03a0;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					if (b != 6)
					{
						num = 64;
						break;
					}
					goto IL_0a80;
				case 42:
					num = ((value != null) ? 65 : 48);
					break;
				case 63:
					value = new CLIP_SpotLight();
					num = ((!MemoryPackSerializer.release) ? 67 : 51);
					break;
				case 8:
					value._startTime = fP3;
					goto IL_063b;
				case 52:
					value.interpolation = easeType;
					goto IL_04c4;
				case 36:
					value._enable = enable;
					goto IL_0b25;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_0a80;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_0a80;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 9 : 9);
						num = 13;
					}
					else
					{
						num = 53;
					}
					break;
				case 25:
					value._animationData = animationDataCollection;
					goto IL_0b49;
				case 56:
					value.interpolation = easeType;
					value._blendOut = fP2;
					value._blendIn = fP4;
					value._animationData = animationDataCollection;
					value._id = id;
					value._startTime = fP3;
					value._enable = enable;
					value._uid = uid;
					value._length = fP;
					return;
				case 62:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					goto IL_07fd;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 41;
						break;
					}
					goto IL_0a80;
				case 35:
					easeType = value.interpolation;
					fP2 = value._blendOut;
					fP4 = value._blendIn;
					animationDataCollection = value._animationData;
					id = value._id;
					fP3 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					goto IL_09b7;
				case 13:
					b2 = (byte)num2;
					num = ((b != b2) ? 1 : 42);
					break;
				case 17:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0182;
				case 28:
					if (8 <= b)
					{
						num = 3;
						break;
					}
					goto IL_026b;
				case 47:
					value.interpolation = easeType;
					goto IL_06f6;
				case 57:
					value._uid = uid;
					goto IL_0453;
				case 26:
					value._enable = enable;
					goto IL_07fd;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_0a80;
				case 53:
					value = null;
					return;
				case 67:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_04c4;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 7)
					{
						num = 37;
						break;
					}
					goto IL_0a80;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0a80;
				case 65:
					easeType = value.interpolation;
					fP2 = value._blendOut;
					fP4 = value._blendIn;
					animationDataCollection = value._animationData;
					id = value._id;
					fP3 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					goto IL_0155;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType, FP, FP>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)), out *(FP*)((UIntPtr)(&fP2)), out *(FP*)((UIntPtr)(&fP4)));
					animationDataCollection = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<VGame.ModelView.UniScript.Timeline.AnimationDataCollection>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP3)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(FP*)((UIntPtr)(&fP)));
					goto IL_0447;
				case 32:
					value._animationData = animationDataCollection;
					goto IL_0182;
				case 38:
					value._blendOut = fP2;
					goto IL_0af2;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 8)
					{
						num = 31;
						break;
					}
					goto IL_0a80;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_0a80;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 8)
					{
						num = 46;
						break;
					}
					goto IL_0a80;
				case 4:
					num = ((value != null) ? 35 : 30);
					break;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 7)
					{
						num = 20;
						break;
					}
					goto IL_0a80;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					if (b != 6)
					{
						num = 61;
						break;
					}
					goto IL_0a80;
				case 18:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0a05;
				case 19:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_013d;
				case 51:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_06f6;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 9)
					{
					}
					goto IL_0a80;
				case 14:
					if (4 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0b49;
				case 1:
					num = ((b > b2) ? 6 : 4);
					break;
				case 23:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0453;
				case 66:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03a0;
				case 10:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0af2;
				case 33:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0b3d;
				case 30:
					easeType = (Game.Base.UniScript.CanvasCore.Animation.EaseType)(0);
					fP2 = default;
					fP4 = default;
					animationDataCollection = null;
					id = 0;
					fP3 = default;
					enable = (byte)(0) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					goto IL_09b7;
				case 3:
					value._uid = uid;
					goto IL_026b;
				case 22:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0a11;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					_ = 9;
					goto IL_0a80;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_0a80;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_SpotLight)), ((b2)), ((b)));
					return;
				case 29:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_063b;
				case 7:
					value._startTime = fP3;
					goto IL_0a05;
				case 59:
					value._id = id;
					goto IL_0a11;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0a80;
				case 39:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0ac1;
				case 50:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0b25;
				case 60:
					{
						value._length = fP;
						return;
					}
					IL_0b3d:
					num = 39;
					break;
					IL_07fd:
					num = 28;
					break;
					IL_0a11:
					num = 29;
					break;
					IL_0b49:
					num = 22;
					break;
					IL_0ac1:
					num = 14;
					break;
					IL_013d:
					num = 17;
					break;
					IL_0a05:
					num = 62;
					break;
					IL_0b25:
					num = 23;
					break;
					IL_04c4:
					num = 10;
					break;
					IL_063b:
					num = 50;
					break;
					IL_0af2:
					num = 19;
					break;
					IL_0a80:
					num = 58;
					break;
					IL_0453:
					num = 55;
					break;
					IL_06f6:
					num = 33;
					break;
					IL_026b:
					num = 43;
					break;
					IL_0155:
					num = 56;
					break;
					IL_0182:
					num = 66;
					break;
					IL_0447:
					num = 63;
					break;
					IL_09b7:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 21);
						break;
					}
					goto IL_0a80;
					IL_03a0:
					num = 18;
					break;
				}
			}
		}
	}
}

namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("相机")]
	[Game.Base.UniScript.CanvasCore.Design.Name("横板相机策略", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_HorizontalCommonCamera : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_HorizontalCommonCamera>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_HorizontalCommonCameraFormatter : MemoryPackFormatter<CLIP_HorizontalCommonCamera>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_HorizontalCommonCamera value)
			{
				CLIP_HorizontalCommonCamera.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_HorizontalCommonCamera value)
			{
				CLIP_HorizontalCommonCamera.Deserialize(ref reader, ref value);
			}
		}

		public bool bSet;

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private FP _length = (FP)(1908845755);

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

		static CLIP_HorizontalCommonCamera()
		{
			CLIP_HorizontalCommonCamera.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_779_default;
			__obf_state_779_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_HorizontalCommonCamera[]>())
				{
					goto __obf_state_779_1;
				}
				return;
			__obf_state_779_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_HorizontalCommonCamera>())
				{
					goto __obf_state_779_2;
				}
				goto IL_001e;
			__obf_state_779_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_HorizontalCommonCamera[]>)(new ArrayFormatter<CLIP_HorizontalCommonCamera>()));
				return;
			__obf_state_779_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_HorizontalCommonCamera>)(new CLIP_HorizontalCommonCameraFormatter()));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_779_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_HorizontalCommonCamera? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_HorizontalCommonCamera? value)
		{
			int num = 22;
			byte b = default;
			int id = default;
			FP fP2 = default;
			bool enable = default;
			int uid = default;
			FP fP = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 31:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0698;
				case 37:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					goto IL_03d1;
				case 39:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0517;
				case 3:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					goto IL_03f9;
				case 13:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_00e5;
				case 1:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0663;
				case 19:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					goto IL_03f9;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					_ = 5;
					goto IL_04d1;
				case 30:
					value._startTime = fP2;
					goto IL_05af;
				case 20:
					b2 = (byte)num2;
					num = ((b == b2) ? 41 : 26);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_04d1;
				case 14:
					value._uid = uid;
					goto IL_0393;
				case 0:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._uid = uid;
					value._length = fP;
					return;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_04d1;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 5)
					{
					}
					goto IL_04d1;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_HorizontalCommonCamera)), ((b2)), ((b)));
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP2)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(FP*)((UIntPtr)(&fP)));
					goto IL_02f8;
				case 17:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_068c;
				case 2:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_04d1;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_04d1;
				case 23:
					value._uid = uid;
					goto IL_00e5;
				case 42:
					num = ((value != null) ? 19 : 3);
					break;
				case 27:
					value._enable = enable;
					goto IL_02de;
				case 4:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02de;
				case 33:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0393;
				case 32:
					if (value == null)
					{
						goto IL_02f8;
					}
					goto IL_03d1;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 40;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 20;
					break;
				case 40:
					value = null;
					return;
				case 26:
					num = ((b <= b2) ? 42 : 11);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_04d1;
				case 12:
					value._length = fP;
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_04d1;
				case 9:
					value._startTime = fP2;
					goto IL_068c;
				case 41:
					num = ((value == null) ? 24 : 37);
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_04d1;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_04d1;
				case 16:
					value._id = id;
					goto IL_0698;
				case 35:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_05af;
				case 6:
					value._id = id;
					goto IL_0517;
				case 21:
					value._length = fP;
					return;
				case 29:
					value = new CLIP_HorizontalCommonCamera();
					num = ((!MemoryPackSerializer.release) ? 39 : 31);
					break;
				case 43:
					value._enable = enable;
					goto IL_0663;
				case 8:
					{
						if (5 <= b)
						{
							num = 12;
							break;
						}
						return;
					}
					IL_03d1:
					num = 0;
					break;
					IL_0393:
					num = 2;
					break;
					IL_04d1:
					num = 32;
					break;
					IL_05af:
					num = 1;
					break;
					IL_0698:
					num = 35;
					break;
					IL_0663:
					num = 33;
					break;
					IL_02de:
					num = 13;
					break;
					IL_0517:
					num = 17;
					break;
					IL_00e5:
					num = 8;
					break;
					IL_03f9:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 36 : 18);
						break;
					}
					goto IL_04d1;
					IL_068c:
					num = 4;
					break;
					IL_02f8:
					num = 29;
					break;
				}
			}
		}
	}
}

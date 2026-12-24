namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("镜头组内切换机位", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SwitchCamerInSequence : SimpleTask, IMemoryPackable<AT_SwitchCamerInSequence>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SwitchCamerInSequenceFormatter : MemoryPackFormatter<AT_SwitchCamerInSequence>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchCamerInSequence value)
			{
				AT_SwitchCamerInSequence.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SwitchCamerInSequence value)
			{
				AT_SwitchCamerInSequence.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("id")]
		[MemoryPackOrder(0)]
		public int id;

		[fsSerializeAs("idx")]
		[MemoryPackOrder(1)]
		public int idx;

		[fsSerializeAs("bRand")]
		[MemoryPackOrder(2)]
		public bool bRand;

		[fsSerializeAs("bLockPriority")]
		[MemoryPackOrder(3)]
		public bool bLockPriority;

		[fsSerializeAs("priority")]
		[MemoryPackOrder(4)]
		public int priority = 10;

		static AT_SwitchCamerInSequence()
		{
			AT_SwitchCamerInSequence.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_760_default;
			__obf_state_760_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchCamerInSequence[]>)(new ArrayFormatter<AT_SwitchCamerInSequence>()));
				return;
			__obf_state_760_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchCamerInSequence>())
				{
					goto __obf_state_760_2;
				}
				goto IL_0064;
			__obf_state_760_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchCamerInSequence[]>())
				{
					goto __obf_state_760_3;
				}
				return;
			__obf_state_760_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchCamerInSequence>)(new AT_SwitchCamerInSequenceFormatter()));
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_760_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchCamerInSequence? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.id, in value.idx, in value.bRand, in value.bLockPriority, in value.priority);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SwitchCamerInSequence? value)
		{
			int num = 22;
			byte b = default;
			bool isUserDisabled = default;
			int num2 = default;
			int num3 = default;
			bool flag2 = default;
			bool flag = default;
			int num5 = default;
			byte b2 = default;
			int num4 = default;
			AT_SwitchCamerInSequence aT_SwitchCamerInSequence = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0513;
				case 20:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_02c2;
				case 18:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0838;
				case 45:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_02ce;
				case 30:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_02b6;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int, bool, bool, int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num5)));
					goto IL_0346;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_01b4;
				case 11:
					value.priority = num5;
					goto IL_0838;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_01b4;
				case 19:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0775;
				case 42:
					num = ((b > b2) ? 25 : 46);
					break;
				case 51:
					value.idx = num3;
					goto IL_02c2;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_01b4;
				case 14:
					b2 = (byte)num4;
					num = ((b == b2) ? 15 : 42);
					break;
				case 47:
					return;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_01b4;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_02ce;
				case 34:
					if (value == null)
					{
						goto IL_0346;
					}
					goto IL_0417;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_01b4;
				case 48:
					isUserDisabled = value._isUserDisabled;
					num2 = value.id;
					num3 = value.idx;
					flag2 = value.bRand;
					flag = value.bLockPriority;
					num5 = value.priority;
					goto IL_07e9;
				case 15:
					num = ((value == null) ? 44 : 26);
					break;
				case 49:
					value.bLockPriority = flag;
					goto IL_0303;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SwitchCamerInSequence)), ((b2)), ((b)));
					goto IL_0838;
				case 39:
					value._isUserDisabled = isUserDisabled;
					goto IL_0513;
				case 31:
					value.bRand = flag2;
					goto IL_0282;
				case 32:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0303;
				case 46:
					num = ((value == null) ? 52 : 48);
					break;
				case 52:
					isUserDisabled = (byte)(0) != 0;
					num2 = 0;
					num3 = 0;
					flag2 = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num5 = 0;
					goto IL_07e9;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 6)
					{
					}
					goto IL_01b4;
				case 7:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_07b4;
				case 3:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0749;
				case 37:
					value.priority = num5;
					goto IL_0838;
				case 9:
				{
					AT_SwitchCamerInSequence? obj = value;
					if (obj == null)
					{
						aT_SwitchCamerInSequence = obj;
						num = 47;
					}
					else
					{
						aT_SwitchCamerInSequence = obj;
						num = 36;
					}
					break;
				}
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					_ = 6;
					goto IL_01b4;
				case 23:
					value.id = num2;
					goto IL_0749;
				case 6:
					value = null;
					goto IL_0838;
				case 26:
					isUserDisabled = value._isUserDisabled;
					num2 = value.id;
					num3 = value.idx;
					flag2 = value.bRand;
					flag = value.bLockPriority;
					num5 = value.priority;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					goto IL_0417;
				case 4:
					value.id = num2;
					goto IL_057d;
				case 1:
					value.bLockPriority = flag;
					goto IL_0775;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 14;
					}
					else
					{
						num = 6;
					}
					break;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_01b4;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_01b4;
				case 17:
					value._isUserDisabled = isUserDisabled;
					value.id = num2;
					value.idx = num3;
					value.bRand = flag2;
					value.bLockPriority = flag;
					value.priority = num5;
					goto IL_0838;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_01b4;
				case 33:
					value = new AT_SwitchCamerInSequence();
					num = (MemoryPackSerializer.release ? 45 : 12);
					break;
				case 28:
					value.idx = num3;
					goto IL_02b6;
				case 10:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_057d;
				case 40:
					value.bRand = flag2;
					goto IL_07b4;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_01b4;
				case 2:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0838;
				case 41:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0282;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_01b4;
				case 36:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SwitchCamerInSequence)).OnAfterDeserialize();
						return;
					}
					IL_0417:
					num = 17;
					break;
					IL_0513:
					num = 10;
					break;
					IL_02b6:
					num = 7;
					break;
					IL_02c2:
					num = 41;
					break;
					IL_02ce:
					num = 3;
					break;
					IL_057d:
					num = 20;
					break;
					IL_0749:
					num = 30;
					break;
					IL_0775:
					num = 2;
					break;
					IL_07b4:
					num = 19;
					break;
					IL_0838:
					num = 9;
					break;
					IL_0282:
					num = 32;
					break;
					IL_0303:
					num = 18;
					break;
					IL_07e9:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 27 : 35);
						break;
					}
					goto IL_01b4;
					IL_01b4:
					num = 34;
					break;
					IL_0346:
					num = 33;
					break;
				}
			}
		}
	}
}

namespace VGame.UniScript.Impl
{
	[Name("自身角色消失", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_HiddenSelf : SimpleTask, IMemoryPackable<AT_HiddenSelf>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_HiddenSelfFormatter : MemoryPackFormatter<AT_HiddenSelf>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_HiddenSelf value)
			{
				AT_HiddenSelf.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_HiddenSelf value)
			{
				AT_HiddenSelf.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bForce")]
		[MemoryPackOrder(0)]
		public bool bForce;

		[fsSerializeAs("bIgnoreEffect")]
		[MemoryPackOrder(2)]
		public bool bIgnoreEffect;

		static AT_HiddenSelf()
		{
			AT_HiddenSelf.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_HiddenSelf[]>())
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_HiddenSelf[]>)(new ArrayFormatter<AT_HiddenSelf>()));
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_HiddenSelf>)(new AT_HiddenSelfFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_HiddenSelf>())
					{
						num = 1;
						continue;
					}
					break;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_HiddenSelf? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bForce, in value.bIgnoreEffect);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_HiddenSelf? value)
		{
			int num = 34;
			byte b2 = default;
			byte b = default;
			bool flag2 = default;
			bool isUserDisabled = default;
			bool flag = default;
			AT_HiddenSelf aT_HiddenSelf = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					num = ((value == null) ? 19 : 29);
					break;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_HiddenSelf)), ((b2)), ((b)));
					goto IL_011d;
				case 6:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_011d;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_00e9;
				case 13:
					return;
				case 21:
					value.bIgnoreEffect = flag2;
					goto IL_011d;
				case 17:
					isUserDisabled = value._isUserDisabled;
					flag = value.bForce;
					flag2 = value.bIgnoreEffect;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_015b;
				case 28:
					if (value != null)
					{
						goto IL_015b;
					}
					goto IL_01d9;
				case 3:
					value = null;
					goto IL_011d;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_040d;
				case 31:
				{
					AT_HiddenSelf? obj = value;
					if (obj == null)
					{
						aT_HiddenSelf = obj;
						num = 13;
					}
					else
					{
						aT_HiddenSelf = obj;
						num = 32;
					}
					break;
				}
				case 23:
					value = new AT_HiddenSelf();
					num = (MemoryPackSerializer.release ? 14 : 2);
					break;
				case 19:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					goto IL_01ce;
				case 8:
					value.bForce = flag;
					goto IL_0519;
				case 5:
					value.bForce = flag;
					goto IL_050d;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_00e9;
				case 10:
					b2 = (byte)num2;
					num = ((b == b2) ? 18 : 25);
					break;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0419;
				case 11:
					value._isUserDisabled = isUserDisabled;
					value.bForce = flag;
					value.bIgnoreEffect = flag2;
					goto IL_011d;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					_ = 3;
					goto IL_040d;
				case 29:
					isUserDisabled = value._isUserDisabled;
					flag = value.bForce;
					flag2 = value.bIgnoreEffect;
					goto IL_01ce;
				case 33:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0519;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_040d;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out isUserDisabled, out flag, out flag2);
					goto IL_01d9;
				case 15:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_050d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 3;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 10;
					break;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_0419;
				case 25:
					num = ((b > b2) ? 22 : 26);
					break;
				case 12:
					value.bIgnoreEffect = flag2;
					goto IL_011d;
				case 0:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_011d;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_040d;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 3)
					{
					}
					goto IL_040d;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_040d;
				case 18:
					num = ((value == null) ? 27 : 17);
					break;
				case 32:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_HiddenSelf)).OnAfterDeserialize();
						return;
					}
					IL_01ce:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 30);
						break;
					}
					goto IL_040d;
					IL_015b:
					num = 11;
					break;
					IL_011d:
					num = 31;
					break;
					IL_00e9:
					num = 33;
					break;
					IL_040d:
					num = 28;
					break;
					IL_0419:
					num = 15;
					break;
					IL_01d9:
					num = 23;
					break;
					IL_050d:
					num = 6;
					break;
					IL_0519:
					num = 0;
					break;
				}
			}
		}
	}
}

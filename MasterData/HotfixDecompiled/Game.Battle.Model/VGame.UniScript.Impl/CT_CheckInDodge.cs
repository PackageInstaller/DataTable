namespace VGame.UniScript.Impl
{
	[Name("是否处于闪避中", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckInDodge : ConditionTask, IMemoryPackable<CT_CheckInDodge>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckInDodgeFormatter : MemoryPackFormatter<CT_CheckInDodge>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckInDodge value)
			{
				CT_CheckInDodge.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckInDodge value)
			{
				CT_CheckInDodge.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("be")]
		[MemoryPackOrder(0)]
		public bool isEnemy;

		[fsSerializeAs("v")]
		[MemoryPackOrder(1)]
		public bool value = (byte)(1) != 0;

		static CT_CheckInDodge()
		{
			CT_CheckInDodge.RegisterFormatter();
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
					if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckInDodge[]>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckInDodge>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckInDodge>)(new CT_CheckInDodgeFormatter()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckInDodge[]>)(new ArrayFormatter<CT_CheckInDodge>()));
					return;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckInDodge? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.isEnemy, in value.value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckInDodge? value)
		{
			int num = 18;
			bool flag2 = default;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			bool flag = default;
			byte b2 = default;
			CT_CheckInDodge cT_CheckInDodge = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 26:
					value.value = flag2;
					goto IL_0123;
				case 30:
					value = null;
					goto IL_0123;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 4)
					{
					}
					goto IL_033a;
				case 40:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_02d4;
				case 34:
					num2 = 4;
					goto IL_0676;
				case 4:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0607;
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.isEnemy = flag;
					value.value = flag2;
					goto IL_0123;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckInDodge)), ((b2)), ((b)));
					goto IL_0123;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_033a;
				case 1:
					value.value = flag2;
					goto IL_0123;
				case 41:
					if (value != null)
					{
						goto IL_02ec;
					}
					goto IL_04ea;
				case 15:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0547;
				case 29:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					goto IL_0643;
				case 14:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_049d;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_02e0;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_033a;
				case 38:
					num = ((value != null) ? 32 : 29);
					break;
				case 19:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.isEnemy;
					flag2 = value.value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_02ec;
				case 32:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.isEnemy;
					flag2 = value.value;
					goto IL_0643;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_033a;
				case 11:
				{
					CT_CheckInDodge? obj = value;
					if (obj == null)
					{
						cT_CheckInDodge = obj;
						num = 33;
					}
					else
					{
						cT_CheckInDodge = obj;
						num = 2;
					}
					break;
				}
				case 12:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_064e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 34 : 37);
					}
					else
					{
						num = 30;
					}
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_033a;
				case 17:
					value = new CT_CheckInDodge();
					num = ((!MemoryPackSerializer.release) ? 20 : 40);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					_ = 4;
					goto IL_033a;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0123;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_02e0;
				case 31:
					b2 = (byte)num3;
					num = ((b == b2) ? 39 : 8);
					break;
				case 5:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0123;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_033a;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_02d4;
				case 35:
					value.Invert = invert;
					goto IL_064e;
				case 39:
					num = ((value == null) ? 22 : 19);
					break;
				case 8:
					num = ((b <= b2) ? 38 : 42);
					break;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_033a;
				case 37:
					num2 = 4;
					goto IL_0676;
				case 10:
					value.Invert = invert;
					goto IL_0607;
				case 23:
					value.isEnemy = flag;
					goto IL_049d;
				case 25:
					value.isEnemy = flag;
					goto IL_0547;
				case 33:
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, bool>(out isUserDisabled, out invert, out flag, out flag2);
					goto IL_04ea;
				case 2:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckInDodge)).OnAfterDeserialize();
						return;
					}
					IL_02e0:
					num = 4;
					break;
					IL_049d:
					num = 36;
					break;
					IL_0643:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 28);
						break;
					}
					goto IL_033a;
					IL_0123:
					num = 11;
					break;
					IL_02d4:
					num = 12;
					break;
					IL_033a:
					num = 41;
					break;
					IL_0547:
					num = 5;
					break;
					IL_02ec:
					num = 3;
					break;
					IL_04ea:
					num = 17;
					break;
					IL_064e:
					num = 14;
					break;
					IL_0607:
					num = 15;
					break;
					IL_0676:
					num3 = num2;
					num = 31;
					break;
				}
			}
		}
	}
}

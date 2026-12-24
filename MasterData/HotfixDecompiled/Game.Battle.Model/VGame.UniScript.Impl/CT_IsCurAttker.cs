namespace VGame.UniScript.Impl
{
	[Name("是否是当前攻击者", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[IgnoreOutBattle]
	[MemoryPackable(GenerateType.Object)]
	public class CT_IsCurAttker : ConditionTask, IMemoryPackable<CT_IsCurAttker>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_IsCurAttkerFormatter : MemoryPackFormatter<CT_IsCurAttker>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_IsCurAttker value)
			{
				CT_IsCurAttker.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_IsCurAttker value)
			{
				CT_IsCurAttker.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ise")]
		[MemoryPackOrder(1)]
		public bool isEnemy;

		static CT_IsCurAttker()
		{
			CT_IsCurAttker.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2058_default;
			__obf_state_2058_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_IsCurAttker>())
				{
					goto __obf_state_2058_0;
				}
				goto IL_004d;
			__obf_state_2058_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_IsCurAttker>)(new CT_IsCurAttkerFormatter()));
				goto IL_004d;
			__obf_state_2058_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_IsCurAttker[]>())
				{
					goto __obf_state_2058_2;
				}
				return;
			__obf_state_2058_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_IsCurAttker[]>)(new ArrayFormatter<CT_IsCurAttker>()));
					return;
				}
			IL_004d:
				goto __obf_state_2058_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_IsCurAttker? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.isEnemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_IsCurAttker? value)
		{
			int num = 10;
			bool isUserDisabled = default;
			bool invert = default;
			bool flag = default;
			byte b = default;
			CT_IsCurAttker cT_IsCurAttker = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0109;
				case 13:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03aa;
				case 0:
					value.isEnemy = flag;
					goto IL_03aa;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out isUserDisabled, out invert, out flag);
					goto IL_00b5;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_0356;
				case 17:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.isEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0519;
				case 6:
					value.isEnemy = flag;
					goto IL_03aa;
				case 7:
					value.Invert = invert;
					goto IL_03d5;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_00a9;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_00a9;
				case 9:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.isEnemy;
					goto IL_0109;
				case 4:
				{
					CT_IsCurAttker? obj = value;
					if (obj == null)
					{
						cT_IsCurAttker = obj;
						num = 27;
					}
					else
					{
						cT_IsCurAttker = obj;
						num = 1;
					}
					break;
				}
				case 28:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0356;
				case 14:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_03aa;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_00a9;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 19;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 5;
					break;
				case 25:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.isEnemy = flag;
					goto IL_03aa;
				case 22:
					num = ((value == null) ? 20 : 9);
					break;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_IsCurAttker)), ((b2)), ((b)));
					goto IL_03aa;
				case 5:
					b2 = (byte)num2;
					num = ((b != b2) ? 29 : 15);
					break;
				case 18:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_03d5;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
					}
					goto IL_00a9;
				case 24:
					value = new CT_IsCurAttker();
					num = (MemoryPackSerializer.release ? 28 : 31);
					break;
				case 27:
					return;
				case 2:
					if (value == null)
					{
						goto IL_00b5;
					}
					goto IL_0519;
				case 31:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0136;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 3;
					goto IL_00a9;
				case 23:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_045e;
				case 15:
					num = ((value == null) ? 33 : 17);
					break;
				case 19:
					value = null;
					goto IL_03aa;
				case 12:
					value.Invert = invert;
					goto IL_045e;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 16;
						break;
					}
					goto IL_00a9;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0136;
				case 29:
					num = ((b > b2) ? 26 : 22);
					break;
				case 1:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_IsCurAttker)).OnAfterDeserialize();
						return;
					}
					IL_00a9:
					num = 2;
					break;
					IL_03aa:
					num = 4;
					break;
					IL_045e:
					num = 14;
					break;
					IL_0136:
					num = 18;
					break;
					IL_0109:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 30);
						break;
					}
					goto IL_00a9;
					IL_03d5:
					num = 13;
					break;
					IL_0519:
					num = 25;
					break;
					IL_0356:
					num = 23;
					break;
					IL_00b5:
					num = 24;
					break;
				}
			}
		}
	}
}

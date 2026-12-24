namespace VGame.UniScript.Impl
{
	[Name("换人技存在旧角色行为", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class CT_ChangeOldAction : ConditionTask, IMemoryPackable<CT_ChangeOldAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_ChangeOldActionFormatter : MemoryPackFormatter<CT_ChangeOldAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_ChangeOldAction value)
			{
				CT_ChangeOldAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_ChangeOldAction value)
			{
				CT_ChangeOldAction.Deserialize(ref reader, ref value);
			}
		}

		static CT_ChangeOldAction()
		{
			CT_ChangeOldAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2039_default;
			__obf_state_2039_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_ChangeOldAction>())
				{
					goto __obf_state_2039_2;
				}
				goto IL_0063;
			__obf_state_2039_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_ChangeOldAction>)(new CT_ChangeOldActionFormatter()));
				goto IL_0063;
			__obf_state_2039_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_ChangeOldAction[]>())
				{
					goto __obf_state_2039_1;
				}
				return;
			__obf_state_2039_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_ChangeOldAction[]>)(new ArrayFormatter<CT_ChangeOldAction>()));
					return;
				}
			IL_0063:
				goto __obf_state_2039_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_ChangeOldAction? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_ChangeOldAction? value)
		{
			int num = 17;
			bool isUserDisabled = default;
			bool invert = default;
			byte b = default;
			CT_ChangeOldAction cT_ChangeOldAction = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_012e;
				case 27:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_01bd;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_0362;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_0362;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
					}
					goto IL_0362;
				case 25:
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_0362;
				case 8:
					value = null;
					goto IL_03ae;
				case 6:
					if (value == null)
					{
						goto IL_01c5;
					}
					goto IL_01e7;
				case 14:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_03ae;
				case 16:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_027e;
				case 22:
					num = ((value != null) ? 10 : 1);
					break;
				case 2:
					num = ((value == null) ? 13 : 27);
					break;
				case 19:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_012e;
				case 21:
				{
					CT_ChangeOldAction? obj = value;
					if (obj == null)
					{
						cT_ChangeOldAction = obj;
						num = 25;
					}
					else
					{
						cT_ChangeOldAction = obj;
						num = 12;
					}
					break;
				}
				case 10:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_01e7;
				case 13:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_01bd;
				case 26:
					value = new CT_ChangeOldAction();
					num = (MemoryPackSerializer.release ? 19 : 16);
					break;
				case 9:
					value.Invert = invert;
					goto IL_03ae;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_ChangeOldAction)), ((b2)), ((b)));
					goto IL_03ae;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_027e;
				case 5:
					b2 = (byte)num2;
					num = ((b != b2) ? 18 : 22);
					break;
				case 4:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_03ae;
				case 18:
					num = ((b <= b2) ? 2 : 7);
					break;
				case 28:
					value.Invert = invert;
					goto IL_03ae;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 5;
					}
					else
					{
						num = 8;
					}
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_01c5;
				case 23:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_03ae;
				case 12:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_ChangeOldAction)).OnAfterDeserialize();
						return;
					}
					IL_012e:
					num = 4;
					break;
					IL_01bd:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 11);
						break;
					}
					goto IL_0362;
					IL_027e:
					num = 14;
					break;
					IL_0362:
					num = 6;
					break;
					IL_01e7:
					num = 23;
					break;
					IL_01c5:
					num = 26;
					break;
					IL_03ae:
					num = 21;
					break;
				}
			}
		}
	}
}

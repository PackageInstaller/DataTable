namespace VGame.UniScript.Impl
{
	[Name("修改Buff图标数值", 0)]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetBuffViewValue : SimpleTask, IMemoryPackable<AT_SetBuffViewValue>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetBuffViewValueFormatter : MemoryPackFormatter<AT_SetBuffViewValue>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetBuffViewValue value)
			{
				AT_SetBuffViewValue.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetBuffViewValue value)
			{
				AT_SetBuffViewValue.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[MemoryPackOrder(0)]
		public string key = "Default";

		[fsSerializeAs("v")]
		[MemoryPackOrder(1)]
		public FP value;

		static AT_SetBuffViewValue()
		{
			AT_SetBuffViewValue.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2295_default;
			__obf_state_2295_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetBuffViewValue>)(new AT_SetBuffViewValueFormatter()));
				goto IL_0045;
			__obf_state_2295_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetBuffViewValue[]>())
				{
					goto __obf_state_2295_1;
				}
				return;
			__obf_state_2295_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetBuffViewValue[]>)(new ArrayFormatter<AT_SetBuffViewValue>()));
				return;
			__obf_state_2295_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetBuffViewValue>())
					{
						goto __obf_state_2295_0;
					}
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_2295_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetBuffViewValue? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.key);
			writer.WriteUnmanaged(in value.value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetBuffViewValue? value)
		{
			int num = 4;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			FP fP = default;
			AT_SetBuffViewValue aT_SetBuffViewValue = default;
			byte b2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 18;
					}
					else
					{
						num = 15;
					}
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_02e1;
				case 7:
					value = new AT_SetBuffViewValue();
					num = (MemoryPackSerializer.release ? 21 : 25);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 3)
					{
					}
					goto IL_02e1;
				case 26:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					fP = value.value;
					goto IL_01d7;
				case 13:
					value._isUserDisabled = isUserDisabled;
					goto IL_037e;
				case 20:
					num = ((value != null) ? 26 : 8);
					break;
				case 31:
				{
					AT_SetBuffViewValue? obj = value;
					if (obj == null)
					{
						aT_SetBuffViewValue = obj;
						num = 32;
					}
					else
					{
						aT_SetBuffViewValue = obj;
						num = 23;
					}
					break;
				}
				case 25:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0114;
				case 12:
					value.value = fP;
					goto IL_0496;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_02e1;
				case 33:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0310;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_0505;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_0114;
				case 21:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_037e;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.key = text;
					value.value = fP;
					goto IL_0496;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_02e1;
				case 14:
					if (value != null)
					{
						goto IL_03ae;
					}
					goto IL_0505;
				case 29:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_03e1;
				case 24:
					num = ((value == null) ? 16 : 34);
					break;
				case 18:
					b2 = (byte)num2;
					num = ((b != b2) ? 5 : 24);
					break;
				case 15:
					value = null;
					goto IL_0496;
				case 34:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					fP = value.value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_03ae;
				case 27:
					value.key = text;
					goto IL_03e1;
				case 8:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					fP = default;
					goto IL_01d7;
				case 5:
					num = ((b > b2) ? 1 : 20);
					break;
				case 9:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0496;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					_ = 3;
					goto IL_02e1;
				case 22:
					value.key = text;
					goto IL_0310;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetBuffViewValue)), ((b2)), ((b)));
					goto IL_0496;
				case 11:
					value.value = fP;
					goto IL_0496;
				case 17:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0496;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_02e1;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetBuffViewValue)).OnAfterDeserialize();
						return;
					}
					IL_0496:
					num = 31;
					break;
					IL_0114:
					num = 33;
					break;
					IL_02e1:
					num = 14;
					break;
					IL_03e1:
					num = 9;
					break;
					IL_03ae:
					num = 6;
					break;
					IL_037e:
					num = 29;
					break;
					IL_0505:
					num = 7;
					break;
					IL_0310:
					num = 17;
					break;
					IL_01d7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 19);
						break;
					}
					goto IL_02e1;
				}
			}
		}
	}
}

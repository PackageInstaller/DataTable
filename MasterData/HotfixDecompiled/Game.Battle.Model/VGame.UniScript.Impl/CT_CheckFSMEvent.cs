namespace VGame.UniScript.Impl
{
	[Name("状态机事件检测", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckFSMEvent : ConditionTask, IMemoryPackable<CT_CheckFSMEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckFSMEventFormatter : MemoryPackFormatter<CT_CheckFSMEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckFSMEvent value)
			{
				CT_CheckFSMEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckFSMEvent value)
			{
				CT_CheckFSMEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Key")]
		[MemoryPackOrder(0)]
		public string Key;

		public EInputKey vKey = (EInputKey)(20000);

		protected override string info => Key;

		static CT_CheckFSMEvent()
		{
			CT_CheckFSMEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2041_default;
			__obf_state_2041_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckFSMEvent>)(new CT_CheckFSMEventFormatter()));
				goto IL_0074;
			__obf_state_2041_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckFSMEvent[]>)(new ArrayFormatter<CT_CheckFSMEvent>()));
				return;
			__obf_state_2041_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckFSMEvent>())
				{
					goto __obf_state_2041_3;
				}
				goto IL_0074;
			__obf_state_2041_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckFSMEvent[]>())
					{
						goto __obf_state_2041_1;
					}
					return;
				}
			IL_0074:
				goto __obf_state_2041_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckFSMEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WriteString(value.Key);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckFSMEvent? value)
		{
			int num = 16;
			bool isUserDisabled = default;
			bool invert = default;
			string key = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckFSMEvent cT_CheckFSMEvent = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					value = null;
					goto IL_0176;
				case 5:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					key = value.Key;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_019e;
				case 2:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_037a;
				case 29:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					key = null;
					goto IL_009f;
				case 7:
					value.Invert = invert;
					goto IL_037a;
				case 33:
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
					}
					goto IL_050f;
				case 34:
					b2 = (byte)num2;
					num = ((b != b2) ? 23 : 9);
					break;
				case 26:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0176;
				case 1:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Key = key;
					goto IL_0176;
				case 4:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_00aa;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_031f;
				case 23:
					num = ((b <= b2) ? 12 : 6);
					break;
				case 28:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_04ce;
				case 31:
					value._isUserDisabled = isUserDisabled;
					goto IL_00aa;
				case 9:
					num = ((value == null) ? 30 : 5);
					break;
				case 10:
					value.Invert = invert;
					goto IL_04ce;
				case 21:
					if (value != null)
					{
						goto IL_019e;
					}
					goto IL_031f;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_050f;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_050f;
				case 12:
					num = ((value != null) ? 8 : 29);
					break;
				case 13:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0176;
				case 3:
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 3;
					goto IL_050f;
				case 32:
					value.Key = key;
					goto IL_0176;
				case 11:
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 34;
					}
					else
					{
						num = 27;
					}
					break;
				case 24:
				{
					CT_CheckFSMEvent? obj = value;
					if (obj == null)
					{
						cT_CheckFSMEvent = obj;
						num = 11;
					}
					else
					{
						cT_CheckFSMEvent = obj;
						num = 15;
					}
					break;
				}
				case 18:
					value.Key = key;
					goto IL_0176;
				case 8:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					key = value.Key;
					goto IL_009f;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_050f;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckFSMEvent)), ((b2)), ((b)));
					goto IL_0176;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_050f;
				case 17:
					value = new CT_CheckFSMEvent();
					num = (MemoryPackSerializer.release ? 0 : 4);
					break;
				case 0:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_039f;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_039f;
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckFSMEvent)).OnAfterDeserialize();
						return;
					}
					IL_04ce:
					num = 26;
					break;
					IL_039f:
					num = 28;
					break;
					IL_019e:
					num = 1;
					break;
					IL_031f:
					num = 17;
					break;
					IL_050f:
					num = 21;
					break;
					IL_00aa:
					num = 2;
					break;
					IL_0176:
					num = 24;
					break;
					IL_037a:
					num = 13;
					break;
					IL_009f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 14);
						break;
					}
					goto IL_050f;
				}
			}
		}
	}
}

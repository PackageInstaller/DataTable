namespace Game.Base.UniScript.CanvasCore.Framework.Runtime.Tasks.Blackboard
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckEnumFlag : ConditionTask, IMemoryPackable<CheckEnumFlag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckEnumFlagFormatter : MemoryPackFormatter<CheckEnumFlag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckEnumFlag value)
			{
				CheckEnumFlag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckEnumFlag value)
			{
				CheckEnumFlag.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(CheckEnumFlag?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[RequiredField]
		[fsSerializeAs("Variable")]
		[MemoryPackOrder(0)]
		public BBObjectParameter Variable = new BBObjectParameter(typeof(Enum));

		[fsSerializeAs("Flag")]
		[MemoryPackOrder(1)]
		public BBObjectParameter Flag = new BBObjectParameter(typeof(Enum));

		protected override string info => $"{Variable} has {Flag} flag";

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((Enum)((BBObjectParameter)(Variable)).value).HasFlag((Enum)((BBObjectParameter)(Flag)).value);
			}
			TraceRt.E0((155523123));
			goto IL_0020;
		}

		static CheckEnumFlag()
		{
			CheckEnumFlag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_226_default;
			__obf_state_226_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckEnumFlag>)(new CheckEnumFlagFormatter()));
				goto IL_0074;
			__obf_state_226_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckEnumFlag[]>())
				{
					goto __obf_state_226_2;
				}
				return;
			__obf_state_226_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckEnumFlag[]>)(new ArrayFormatter<CheckEnumFlag>()));
				return;
			__obf_state_226_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CheckEnumFlag>())
					{
						goto __obf_state_226_3;
					}
					goto IL_0074;
				}
			IL_0074:
				goto __obf_state_226_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckEnumFlag? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.Variable);
			writer.WritePackable(in value.Flag);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckEnumFlag? value)
		{
			int num = 7;
			BBObjectParameter flag = default;
			byte b = default;
			byte b2 = default;
			bool invert = default;
			BBObjectParameter variable = default;
			bool isUserDisabled = default;
			int num3 = default;
			CheckEnumFlag checkEnumFlag = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 40:
					value.Flag = flag;
					goto IL_0503;
				case 35:
					num = ((b <= b2) ? 9 : 22);
					break;
				case 2:
					value.Flag = flag;
					goto IL_0503;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0281;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&variable)));
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0281;
				case 18:
					value = null;
					goto IL_0503;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					variable = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					flag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					goto IL_0130;
				case 38:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0503;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0281;
				case 28:
					value.Invert = invert;
					goto IL_0471;
				case 39:
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 27);
					}
					else
					{
						num = 18;
					}
					break;
				case 0:
					num2 = 4;
					goto IL_066e;
				case 27:
					num2 = 4;
					goto IL_066e;
				case 32:
					value.Invert = invert;
					goto IL_0222;
				case 17:
					value = new CheckEnumFlag();
					num = ((!MemoryPackSerializer.release) ? 26 : 31);
					break;
				case 36:
					value._isUserDisabled = isUserDisabled;
					goto IL_04c8;
				case 26:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_04c8;
				case 37:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0503;
				case 3:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0222;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0281;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&flag)));
					_ = 4;
					goto IL_0281;
				case 25:
					b2 = (byte)num3;
					num = ((b != b2) ? 35 : 34);
					break;
				case 4:
					value.Variable = variable;
					goto IL_02f2;
				case 19:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					variable = value.Variable;
					flag = value.Flag;
					goto IL_01aa;
				case 9:
					num = ((value == null) ? 10 : 19);
					break;
				case 30:
				{
					CheckEnumFlag? obj = value;
					if (obj == null)
					{
						checkEnumFlag = obj;
						num = 39;
					}
					else
					{
						checkEnumFlag = obj;
						num = 23;
					}
					break;
				}
				case 10:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					variable = null;
					flag = null;
					goto IL_01aa;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_0417;
				case 14:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Variable = variable;
					value.Flag = flag;
					goto IL_0503;
				case 29:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_02f2;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&flag)));
					if (b != 4)
					{
					}
					goto IL_0281;
				case 5:
					if (value == null)
					{
						goto IL_0130;
					}
					goto IL_05bc;
				case 12:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					variable = value.Variable;
					flag = value.Flag;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&variable)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&flag)));
					goto IL_05bc;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&variable)));
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_0281;
				case 16:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0471;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckEnumFlag)), ((b2)), ((b)));
					goto IL_0503;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0281;
				case 33:
					value.Variable = variable;
					goto IL_0329;
				case 31:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0417;
				case 21:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0329;
				case 34:
					num = ((value != null) ? 12 : 1);
					break;
				case 23:
					{
						((Task)(checkEnumFlag)).OnAfterDeserialize();
						return;
					}
					IL_0329:
					num = 38;
					break;
					IL_0222:
					num = 29;
					break;
					IL_05bc:
					num = 14;
					break;
					IL_066e:
					num3 = num2;
					num = 25;
					break;
					IL_0417:
					num = 16;
					break;
					IL_0503:
					num = 30;
					break;
					IL_01aa:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 6 : 13);
						break;
					}
					goto IL_0281;
					IL_0281:
					num = 5;
					break;
					IL_0471:
					num = 21;
					break;
					IL_02f2:
					num = 37;
					break;
					IL_0130:
					num = 17;
					break;
					IL_04c8:
					num = 3;
					break;
				}
			}
		}
	}
}

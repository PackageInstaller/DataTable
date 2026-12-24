namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class StringContains : ConditionTask, IMemoryPackable<StringContains>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class StringContainsFormatter : MemoryPackFormatter<StringContains>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StringContains value)
			{
				StringContains.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StringContains value)
			{
				Game.Base.UniScript.NodeCanvas.Tasks.Conditions.StringContains.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Conditions.StringContains?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<string> targetString;

		public BBParameter<string> checkString;

		protected override string info => ZString.Format((string)("{0} Contains {1}"), (BBParameter<string>)(targetString), (BBParameter<string>)(checkString));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((BBParameter<string>)(targetString)).value.Contains(((BBParameter<string>)(checkString)).value);
			}
			TraceRt.E0((ExprUtility.Multiply((2027381063), (-1741987620))));
			goto IL_0049;
		}

		static StringContains()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Conditions.StringContains.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_27_default;
			__obf_state_27_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.StringContains>)(new StringContainsFormatter()));
				goto IL_0037;
			__obf_state_27_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.StringContains>())
				{
					goto __obf_state_27_0;
				}
				goto IL_0037;
			__obf_state_27_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.StringContains[]>())
				{
					goto __obf_state_27_1;
				}
				return;
			__obf_state_27_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.StringContains[]>)(new ArrayFormatter<StringContains>()));
					return;
				}
			IL_0037:
				goto __obf_state_27_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StringContains? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StringContains? value)
		{
			int num = 1;
			byte b2 = default;
			int num2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			StringContains stringContains = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 5;
					}
					else
					{
						num = 3;
					}
					break;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0330;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
					}
					goto IL_0371;
				case 17:
					return;
				case 4:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0318;
				case 19:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_020c;
				case 2:
					value = new StringContains();
					num = (MemoryPackSerializer.release ? 8 : 23);
					break;
				case 6:
				{
					StringContains? obj = value;
					if (obj == null)
					{
						stringContains = obj;
						num = 17;
					}
					else
					{
						stringContains = obj;
						num = 20;
					}
					break;
				}
				case 9:
					num = ((value == null) ? 18 : 19);
					break;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_0371;
				case 23:
					if ((1) <= b2)
					{
						num = 11;
						break;
					}
					goto IL_0330;
				case 0:
					num = ((value != null) ? 26 : 10);
					break;
				case 14:
					if (value == null)
					{
						goto IL_01af;
					}
					goto IL_020c;
				case 21:
					value.Invert = invert;
					goto IL_0318;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 12;
						break;
					}
					goto IL_0371;
				case 28:
					num = ((b2 <= b) ? 0 : 15);
					break;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(StringContains)), ((b)), ((b2)));
					goto IL_0318;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0324;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 25;
						break;
					}
					goto IL_0371;
				case 22:
					if (2 <= b2)
					{
						num = 21;
						break;
					}
					goto IL_0318;
				case 26:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_02a6;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_01af;
				case 24:
					value.Invert = invert;
					goto IL_0318;
				case 27:
					if (2 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_0318;
				case 10:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					goto IL_02a6;
				case 8:
					if ((1) <= b2)
					{
						num = 16;
						break;
					}
					goto IL_0324;
				case 5:
					b = (byte)num2;
					num = ((b2 == b) ? 9 : 28);
					break;
				case 3:
					value = null;
					goto IL_0318;
				case 20:
					{
						((Task)(stringContains)).OnAfterDeserialize();
						return;
					}
					IL_02a6:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 13);
						break;
					}
					goto IL_0371;
					IL_0318:
					num = 6;
					break;
					IL_0371:
					num = 14;
					break;
					IL_0324:
					num = 27;
					break;
					IL_0330:
					num = 22;
					break;
					IL_01af:
					num = 2;
					break;
					IL_020c:
					num = 4;
					break;
				}
			}
		}
	}
}

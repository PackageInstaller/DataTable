namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckString : ConditionTask, IMemoryPackable<CheckString>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckStringFormatter : MemoryPackFormatter<CheckString>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckString value)
			{
				CheckString.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckString value)
			{
				Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckString.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckString?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		public BBParameter<string> valueA;

		public BBParameter<string> valueB;

		protected override string info => ZString.Concat((BBParameter<string>)(valueA), (string)(" == "), (BBParameter<string>)(valueB));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((BBParameter<string>)(valueA)).value == ((BBParameter<string>)(valueB)).value;
			}
			TraceRt.E0((141218739));
			goto IL_0031;
		}

		static CheckString()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckString.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_24_default;
			__obf_state_24_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckString[]>)(new ArrayFormatter<CheckString>()));
				return;
			__obf_state_24_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckString>)(new CheckStringFormatter()));
				goto IL_004e;
			__obf_state_24_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckString[]>())
				{
					goto __obf_state_24_2;
				}
				return;
			__obf_state_24_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckString>())
					{
						goto __obf_state_24_3;
					}
					goto IL_004e;
				}
			IL_004e:
				goto __obf_state_24_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckString? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckString? value)
		{
			int num = 24;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			CheckString checkString = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 13;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 4;
					break;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_0256;
				case 25:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0163;
				case 7:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_014b;
				case 21:
					value.Invert = invert;
					goto IL_0163;
				case 15:
					value.Invert = invert;
					goto IL_0163;
				case 20:
					if (value != null)
					{
						goto IL_014b;
					}
					goto IL_0307;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_0307;
				case 17:
				{
					CheckString? obj = value;
					if (obj == null)
					{
						checkString = obj;
						num = 18;
					}
					else
					{
						checkString = obj;
						num = 28;
					}
					break;
				}
				case 4:
					b2 = (byte)num2;
					num = ((b == b2) ? 10 : 3);
					break;
				case 6:
					num = ((value != null) ? 2 : 12);
					break;
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_00fb;
				case 5:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0163;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_00fb;
				case 14:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0163;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_0157;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_0157;
				case 10:
					num = ((value != null) ? 7 : 27);
					break;
				case 2:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_0294;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
					}
					goto IL_0157;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckString)), ((b2)), ((b)));
					goto IL_0163;
				case 12:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0294;
				case 19:
					value = new CheckString();
					num = (MemoryPackSerializer.release ? 16 : 23);
					break;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_0157;
				case 23:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0256;
				case 13:
					value = null;
					goto IL_0163;
				case 3:
					num = ((b > b2) ? 9 : 6);
					break;
				case 18:
					return;
				case 28:
					{
						((Task)(checkString)).OnAfterDeserialize();
						return;
					}
					IL_014b:
					num = 5;
					break;
					IL_0163:
					num = 17;
					break;
					IL_0294:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 8 : 1);
						break;
					}
					goto IL_0157;
					IL_0256:
					num = 25;
					break;
					IL_0307:
					num = 19;
					break;
					IL_0157:
					num = 20;
					break;
					IL_00fb:
					num = 14;
					break;
				}
			}
		}
	}
}

namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckBoolean : ConditionTask, IMemoryPackable<CheckBoolean>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckBooleanFormatter : MemoryPackFormatter<CheckBoolean>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckBoolean value)
			{
				CheckBoolean.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckBoolean value)
			{
				Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBoolean.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBoolean?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		public BBParameter<bool> valueA;

		public BBParameter<bool> valueB = (BBParameter<bool>)((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);

		protected override string info => ZString.Concat((BBParameter<bool>)(valueA), (string)(" == "), (BBParameter<bool>)(valueB));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((BBParameter<bool>)(valueA)).value == ((BBParameter<bool>)(valueB)).value;
			}
			TraceRt.E0((398177156));
			goto IL_0040;
		}

		static CheckBoolean()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBoolean.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_18_default;
			__obf_state_18_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBoolean[]>)(new ArrayFormatter<CheckBoolean>()));
				return;
			__obf_state_18_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBoolean>())
				{
					goto __obf_state_18_2;
				}
				goto IL_0045;
			__obf_state_18_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBoolean[]>())
				{
					goto __obf_state_18_1;
				}
				return;
			__obf_state_18_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBoolean>)(new CheckBooleanFormatter()));
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_18_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckBoolean? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckBoolean? value)
		{
			int num = 3;
			byte b = default;
			bool invert = default;
			bool isUserDisabled = default;
			int num2 = default;
			byte b2 = default;
			CheckBoolean checkBoolean = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0257;
				case 15:
					value.Invert = invert;
					goto IL_0087;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_00bf;
				case 5:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_0307;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
					}
					goto IL_00bf;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_03dd;
				case 28:
					num = ((value == null) ? 13 : 5);
					break;
				case 25:
					value.Invert = invert;
					goto IL_0087;
				case 10:
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 24;
					}
					else
					{
						num = 27;
					}
					break;
				case 20:
					num = ((value != null) ? 4 : 17);
					break;
				case 16:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0087;
				case 4:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_037f;
				case 14:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_031f;
				case 8:
					num = ((b > b2) ? 6 : 20);
					break;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0257;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_00bf;
				case 17:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_037f;
				case 1:
					value = new CheckBoolean();
					num = ((!MemoryPackSerializer.release) ? 18 : 14);
					break;
				case 27:
					value = null;
					goto IL_0087;
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0087;
				case 24:
					b2 = (byte)num2;
					num = ((b != b2) ? 8 : 28);
					break;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_00bf;
				case 11:
					if (value != null)
					{
						goto IL_0307;
					}
					goto IL_03dd;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckBoolean)), ((b2)), ((b)));
					goto IL_0087;
				case 7:
				{
					CheckBoolean? obj = value;
					if (obj == null)
					{
						checkBoolean = obj;
						num = 10;
					}
					else
					{
						checkBoolean = obj;
						num = 12;
					}
					break;
				}
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_031f;
				case 2:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0087;
				case 12:
					{
						((Task)(checkBoolean)).OnAfterDeserialize();
						return;
					}
					IL_0307:
					num = 19;
					break;
					IL_00bf:
					num = 11;
					break;
					IL_0257:
					num = 16;
					break;
					IL_031f:
					num = 2;
					break;
					IL_037f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 22);
						break;
					}
					goto IL_00bf;
					IL_0087:
					num = 7;
					break;
					IL_03dd:
					num = 1;
					break;
				}
			}
		}
	}
}

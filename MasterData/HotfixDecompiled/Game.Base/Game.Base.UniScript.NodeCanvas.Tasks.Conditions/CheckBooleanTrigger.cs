namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Check if a boolean variable is true and if so, it is immediately reset to false.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckBooleanTrigger : ConditionTask, IMemoryPackable<CheckBooleanTrigger>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckBooleanTriggerFormatter : MemoryPackFormatter<CheckBooleanTrigger>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckBooleanTrigger value)
			{
				CheckBooleanTrigger.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckBooleanTrigger value)
			{
				Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBooleanTrigger.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBooleanTrigger?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		public BBParameter<bool> trigger;

		protected override string info => ZString.Format((string)("Trigger {0}"), (BBParameter<bool>)(trigger));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!((BBParameter<bool>)(trigger)).value) ? 2 : 1);
					continue;
				case 1:
					((BBParameter<bool>)(trigger)).value = (((byte)(0))) != 0;
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((394885584));
			goto IL_0038;
		}

		static CheckBooleanTrigger()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBooleanTrigger.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_19_default;
			__obf_state_19_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBooleanTrigger[]>)(new ArrayFormatter<CheckBooleanTrigger>()));
				return;
			__obf_state_19_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBooleanTrigger[]>())
				{
					goto __obf_state_19_1;
				}
				return;
			__obf_state_19_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBooleanTrigger>())
				{
					goto __obf_state_19_2;
				}
				goto IL_0026;
			__obf_state_19_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckBooleanTrigger>)(new CheckBooleanTriggerFormatter()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_19_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckBooleanTrigger? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckBooleanTrigger? value)
		{
			int num = 5;
			byte b2 = default;
			int num2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			byte b = default;
			CheckBooleanTrigger checkBooleanTrigger = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 0;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 22;
					break;
				case 23:
					if (2 <= b2)
					{
						num = 10;
						break;
					}
					goto IL_0253;
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_01ad;
				case 16:
					num = ((b2 <= b) ? 17 : 19);
					break;
				case 17:
					num = ((value == null) ? 28 : 18);
					break;
				case 10:
					value.Invert = invert;
					goto IL_0253;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckBooleanTrigger)), ((b)), ((b2)));
					goto IL_0253;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 6;
						break;
					}
					goto IL_01a1;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_01b8;
				case 12:
					value.Invert = invert;
					goto IL_0253;
				case 25:
					return;
				case 0:
					value = null;
					goto IL_0253;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 27;
						break;
					}
					goto IL_0344;
				case 13:
				{
					CheckBooleanTrigger? obj = value;
					if (obj == null)
					{
						checkBooleanTrigger = obj;
						num = 25;
					}
					else
					{
						checkBooleanTrigger = obj;
						num = 15;
					}
					break;
				}
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_017a;
				case 24:
					value = new CheckBooleanTrigger();
					num = ((!MemoryPackSerializer.release) ? 20 : 4);
					break;
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0253;
				case 4:
					if ((1) <= b2)
					{
						num = 8;
						break;
					}
					goto IL_01b8;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_0344;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
					}
					goto IL_0344;
				case 7:
					num = ((value != null) ? 21 : 1);
					break;
				case 14:
					if (2 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_0253;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_01a1;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 2;
						break;
					}
					goto IL_0344;
				case 9:
					if (value != null)
					{
						goto IL_0084;
					}
					goto IL_017a;
				case 22:
					b = (byte)num2;
					num = ((b2 == b) ? 7 : 16);
					break;
				case 21:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_0084;
				case 28:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_01ad;
				case 15:
					{
						((Task)(checkBooleanTrigger)).OnAfterDeserialize();
						return;
					}
					IL_01ad:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 26 : 11);
						break;
					}
					goto IL_0344;
					IL_0084:
					num = 3;
					break;
					IL_01a1:
					num = 23;
					break;
					IL_017a:
					num = 24;
					break;
					IL_0253:
					num = 13;
					break;
					IL_0344:
					num = 9;
					break;
					IL_01b8:
					num = 14;
					break;
				}
			}
		}
	}
}

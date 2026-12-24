namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Set a blackboard boolean variable at random between min and max value", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SetBooleanRandom : ActionTask, IMemoryPackable<SetBooleanRandom>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetBooleanRandomFormatter : MemoryPackFormatter<SetBooleanRandom>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetBooleanRandom value)
			{
				SetBooleanRandom.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SetBooleanRandom value)
			{
				SetBooleanRandom.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SetBooleanRandom?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("boolVariable")]
		[MemoryPackOrder(0)]
		public BBParameter<bool> boolVariable;

		protected override string info => ZString.Concat((string)("Set "), (BBParameter<bool>)(boolVariable), (string)(" Random"));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 4;
			goto IL_0008;
			IL_0008:
			BBParameter<bool> bBParameter3 = default;
			BBParameter<bool> bBParameter = default;
			int num2 = default;
			while (true)
			{
				BBParameter<bool> bBParameter2;
				int num3;
				switch (num)
				{
				case 1:
					bBParameter2 = bBParameter3;
					num3 = 0;
					goto IL_00d8;
				case 4:
				{
					BBParameter<bool> bBParameter4 = boolVariable;
					TSRandom tSRandom = ((EngineRuntime)(((ITaskSystem)(((Task)(this)).ownerSystem)).engine)).random;
					int num4 = 0;
					int num5 = 2;
					TraceRt.Rand((371832423));
					if (((TSRandom)(tSRandom)).Range((num4), (num5)) != 0)
					{
						bBParameter3 = bBParameter4;
						num = 2;
					}
					else
					{
						bBParameter3 = bBParameter4;
						num = 1;
					}
					continue;
				}
				case 2:
					bBParameter2 = bBParameter3;
					num3 = 1;
					goto IL_00d8;
				case 3:
					{
						((BBParameter<bool>)(bBParameter)).value = (((byte)num2)) != 0;
						((ActionTask)(this)).EndAction();
						return;
					}
					IL_00d8:
					num2 = num3;
					bBParameter = bBParameter2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((302480029));
			goto IL_003e;
		}

		static SetBooleanRandom()
		{
			SetBooleanRandom.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_37_default;
			__obf_state_37_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SetBooleanRandom>())
				{
					goto __obf_state_37_2;
				}
				goto IL_001e;
			__obf_state_37_0:
				if (!MemoryPackFormatterProvider.IsRegistered<SetBooleanRandom[]>())
				{
					goto __obf_state_37_1;
				}
				return;
			__obf_state_37_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetBooleanRandom>)(new SetBooleanRandomFormatter()));
				goto IL_001e;
			__obf_state_37_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetBooleanRandom[]>)(new ArrayFormatter<SetBooleanRandom>()));
					return;
				}
			IL_001e:
				goto __obf_state_37_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetBooleanRandom? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.boolVariable);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetBooleanRandom? value)
		{
			int num = 1;
			bool isUserDisabled = default;
			BBParameter<bool> bBParameter = default;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			SetBooleanRandom setBooleanRandom = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					isUserDisabled = (byte)(0) != 0;
					bBParameter = null;
					goto IL_0171;
				case 27:
					if (2 <= b2)
					{
						num = 20;
						break;
					}
					goto IL_0263;
				case 11:
					value._isUserDisabled = isUserDisabled;
					value.boolVariable = bBParameter;
					goto IL_0263;
				case 23:
					b = (byte)num2;
					num = ((b2 == b) ? 8 : 4);
					break;
				case 24:
					if (value == null)
					{
						goto IL_00e4;
					}
					goto IL_0125;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 23;
					}
					else
					{
						num = 16;
					}
					break;
				case 14:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.boolVariable;
					goto IL_0171;
				case 21:
					value = new SetBooleanRandom();
					num = (MemoryPackSerializer.release ? 12 : 6);
					break;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_01a5;
				case 10:
					return;
				case 28:
					if (2 <= b2)
					{
						num = 3;
						break;
					}
					goto IL_0263;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_0084;
				case 6:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 26;
						break;
					}
					goto IL_01a5;
				case 4:
					num = ((b2 <= b) ? 2 : 15);
					break;
				case 7:
				{
					SetBooleanRandom? obj = value;
					if (obj == null)
					{
						setBooleanRandom = obj;
						num = 10;
					}
					else
					{
						setBooleanRandom = obj;
						num = 5;
					}
					break;
				}
				case 20:
					value.boolVariable = bBParameter;
					goto IL_0263;
				case 3:
					value.boolVariable = bBParameter;
					goto IL_0263;
				case 19:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.boolVariable;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					goto IL_0125;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetBooleanRandom)), ((b)), ((b2)));
					goto IL_0263;
				case 12:
					if ((1) <= b2)
					{
						num = 18;
						break;
					}
					goto IL_010d;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 0;
						break;
					}
					goto IL_0084;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_010d;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<bool>>();
					goto IL_00e4;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					if (b2 != 2)
					{
					}
					goto IL_0084;
				case 8:
					num = ((value == null) ? 25 : 19);
					break;
				case 2:
					num = ((value != null) ? 14 : 9);
					break;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					_ = 2;
					goto IL_0084;
				case 16:
					value = null;
					goto IL_0263;
				case 5:
					{
						((Task)(setBooleanRandom)).OnAfterDeserialize();
						return;
					}
					IL_0171:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 22);
						break;
					}
					goto IL_0084;
					IL_010d:
					num = 27;
					break;
					IL_0084:
					num = 24;
					break;
					IL_0263:
					num = 7;
					break;
					IL_0125:
					num = 11;
					break;
					IL_00e4:
					num = 21;
					break;
					IL_01a5:
					num = 28;
					break;
				}
			}
		}
	}
}

namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Set a blackboard float variable at random between min and max value", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SetFPRandom : ActionTask, IMemoryPackable<SetFPRandom>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetFPRandomFormatter : MemoryPackFormatter<SetFPRandom>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetFPRandom value)
			{
				SetFPRandom.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SetFPRandom value)
			{
				SetFPRandom.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SetFPRandom?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("minValue")]
		[MemoryPackOrder(0)]
		public BBParameter<FP> minValue;

		[fsSerializeAs("maxValue")]
		[MemoryPackOrder(1)]
		public BBParameter<FP> maxValue;

		[BlackboardOnly]
		[fsSerializeAs("floatVariable")]
		[MemoryPackOrder(2)]
		public BBParameter<FP> floatVariable;

		protected override string info => ZString.Concat((string)("Set "), (BBParameter<FP>)(floatVariable), (string)(" Random("), (BBParameter<FP>)(minValue), (string)(", "), (BBParameter<FP>)(maxValue), (string)(")"));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				BBParameter<FP> bBParameter = floatVariable;
				TSRandom tSRandom = ((EngineRuntime)(((ITaskSystem)(((Task)(this)).ownerSystem)).engine)).random;
				FP fP = ((BBParameter<FP>)(minValue)).value;
				FP fP2 = ((BBParameter<FP>)(maxValue)).value;
				TraceRt.Rand((213013076));
				((BBParameter<FP>)(bBParameter)).value = ((FP)(((TSRandom)(tSRandom)).Range((fP), (fP2))));
				((ActionTask)(this)).EndAction();
				return;
			}
			}
			TraceRt.E0((532381825));
			goto IL_0018;
		}

		static SetFPRandom()
		{
			SetFPRandom.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_41_default;
			__obf_state_41_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetFPRandom[]>)(new ArrayFormatter<SetFPRandom>()));
				return;
			__obf_state_41_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SetFPRandom>())
				{
					goto __obf_state_41_2;
				}
				goto IL_003f;
			__obf_state_41_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetFPRandom>)(new SetFPRandomFormatter()));
				goto IL_003f;
			__obf_state_41_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SetFPRandom[]>())
					{
						goto __obf_state_41_0;
					}
					return;
				}
			IL_003f:
				goto __obf_state_41_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetFPRandom? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.minValue);
			writer.WritePackable(in value.maxValue);
			writer.WritePackable(in value.floatVariable);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetFPRandom? value)
		{
			int num = 4;
			BBParameter<FP> bBParameter3 = default;
			byte b = default;
			BBParameter<FP> bBParameter2 = default;
			byte b2 = default;
			SetFPRandom setFPRandom = default;
			bool isUserDisabled = default;
			BBParameter<FP> bBParameter = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					_ = 4;
					goto IL_0289;
				case 11:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0142;
				case 7:
					value.maxValue = bBParameter2;
					goto IL_0240;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetFPRandom)), ((b2)), ((b)));
					goto IL_01cb;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_0289;
				case 6:
					num = ((value == null) ? 18 : 42);
					break;
				case 23:
					num = ((value != null) ? 39 : 3);
					break;
				case 21:
					num = ((b <= b2) ? 23 : 27);
					break;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0658;
				case 17:
					value.floatVariable = bBParameter3;
					goto IL_01cb;
				case 1:
				{
					SetFPRandom? obj = value;
					if (obj == null)
					{
						setFPRandom = obj;
						num = 33;
					}
					else
					{
						setFPRandom = obj;
						num = 14;
					}
					break;
				}
				case 3:
					isUserDisabled = (byte)(0) != 0;
					bBParameter = null;
					bBParameter2 = null;
					bBParameter3 = null;
					goto IL_035a;
				case 33:
					return;
				case 24:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0240;
				case 20:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0689;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0289;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					bBParameter3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					goto IL_0555;
				case 41:
					num3 = 4;
					goto IL_0689;
				case 31:
					value.maxValue = bBParameter2;
					goto IL_0142;
				case 19:
					value = new SetFPRandom();
					num = (MemoryPackSerializer.release ? 34 : 40);
					break;
				case 25:
					value._isUserDisabled = isUserDisabled;
					value.minValue = bBParameter;
					value.maxValue = bBParameter2;
					value.floatVariable = bBParameter3;
					goto IL_01cb;
				case 12:
					value.minValue = bBParameter;
					goto IL_03c5;
				case 13:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_04ed;
				case 32:
					b2 = (byte)num2;
					num = ((b == b2) ? 6 : 21);
					break;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0549;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0289;
				case 39:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.minValue;
					bBParameter2 = value.maxValue;
					bBParameter3 = value.floatVariable;
					goto IL_035a;
				case 2:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_03c5;
				case 9:
					value = null;
					goto IL_01cb;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0289;
				case 37:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_01cb;
				case 5:
					if (value != null)
					{
						goto IL_045c;
					}
					goto IL_0555;
				case 30:
					value.minValue = bBParameter;
					goto IL_04ed;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0289;
				case 38:
					value.floatVariable = bBParameter3;
					goto IL_01cb;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_0658;
				case 16:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_01cb;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0289;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_0289;
				case 42:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.minValue;
					bBParameter2 = value.maxValue;
					bBParameter3 = value.floatVariable;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					goto IL_045c;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 20 : 41);
					}
					else
					{
						num = 9;
					}
					break;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_0549;
				case 14:
					{
						((Task)(setFPRandom)).OnAfterDeserialize();
						return;
					}
					IL_035a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 10);
						break;
					}
					goto IL_0289;
					IL_0289:
					num = 5;
					break;
					IL_0142:
					num = 16;
					break;
					IL_045c:
					num = 25;
					break;
					IL_0549:
					num = 13;
					break;
					IL_0658:
					num = 2;
					break;
					IL_01cb:
					num = 1;
					break;
					IL_04ed:
					num = 11;
					break;
					IL_03c5:
					num = 24;
					break;
					IL_0555:
					num = 19;
					break;
					IL_0240:
					num = 37;
					break;
					IL_0689:
					num2 = num3;
					num = 32;
					break;
				}
			}
		}
	}
}

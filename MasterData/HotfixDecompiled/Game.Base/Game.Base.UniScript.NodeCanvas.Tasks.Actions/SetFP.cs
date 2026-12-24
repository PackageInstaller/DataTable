namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Set a blackboard float variable", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SetFP : ActionTask, IMemoryPackable<SetFP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetFPFormatter : MemoryPackFormatter<SetFP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetFP value)
			{
				SetFP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SetFP value)
			{
				SetFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SetFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBParameter<FP> valueA;

		[fsSerializeAs("Operation")]
		[MemoryPackOrder(1)]
		public OperationMethod Operation;

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(2)]
		public BBParameter<FP> valueB;

		protected override string info => ZString.Format((string)("{0} {1} {2}{3}"), (BBParameter<FP>)(valueA), (string)(OperationTools.GetOperationString((OperationMethod)((int)Operation))), (BBParameter<FP>)(valueB), (string)(""));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BBParameter<FP>)(valueA)).value = (OperationTools.Operate((((BBParameter<FP>)(valueA)).value), (((BBParameter<FP>)(valueB)).value), (OperationMethod)((int)Operation), ((FP)(1908845755))));
				((ActionTask)(this)).EndAction((((byte)(1))) != 0);
				return;
			}
			TraceRt.E0((503305024));
			goto IL_003a;
		}

		static SetFP()
		{
			SetFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_40_default;
			__obf_state_40_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetFP>)(new SetFPFormatter()));
				goto IL_00a6;
			__obf_state_40_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SetFP>())
				{
					goto __obf_state_40_3;
				}
				goto IL_00a6;
			__obf_state_40_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OperationMethod>)(new UnmanagedFormatter<OperationMethod>()));
				return;
			__obf_state_40_0:
				if (!MemoryPackFormatterProvider.IsRegistered<OperationMethod>())
				{
					goto __obf_state_40_2;
				}
				return;
			__obf_state_40_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetFP[]>)(new ArrayFormatter<SetFP>()));
				goto IL_009b;
			__obf_state_40_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SetFP[]>())
					{
						goto __obf_state_40_1;
					}
					goto IL_009b;
				}
			IL_00a6:
				goto __obf_state_40_5;
			IL_009b:
				goto __obf_state_40_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetFP? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.valueA);
			writer.WriteUnmanaged(in value.Operation);
			writer.WritePackable(in value.valueB);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetFP? value)
		{
			int num = 20;
			bool isUserDisabled = default;
			byte b = default;
			BBParameter<FP> bBParameter = default;
			OperationMethod operation = default;
			BBParameter<FP> bBParameter2 = default;
			SetFP setFP = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0697;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_02b9;
				case 14:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.valueA;
					operation = value.Operation;
					bBParameter2 = value.valueB;
					goto IL_02ae;
				case 32:
					value.valueA = bBParameter;
					goto IL_05db;
				case 27:
					num3 = 4;
					goto IL_06a3;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operation)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					goto IL_0106;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					_ = 4;
					goto IL_0697;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operation)));
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_0697;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operation)));
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_0697;
				case 25:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_00bf;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_01d0;
				case 19:
					num = ((value == null) ? 36 : 8);
					break;
				case 15:
					value = new SetFP();
					num = ((!MemoryPackSerializer.release) ? 17 : 12);
					break;
				case 10:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_05db;
				case 7:
				{
					SetFP? obj = value;
					if (obj == null)
					{
						setFP = obj;
						num = 35;
					}
					else
					{
						setFP = obj;
						num = 39;
					}
					break;
				}
				case 6:
					value = null;
					goto IL_0531;
				case 12:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_01d0;
				case 16:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_06a3;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0697;
				case 1:
					value.valueA = bBParameter;
					goto IL_00fa;
				case 11:
					b2 = (byte)num2;
					num = ((b != b2) ? 5 : 19);
					break;
				case 38:
					if (value == null)
					{
						goto IL_0106;
					}
					goto IL_03d8;
				case 13:
					num = ((value == null) ? 22 : 14);
					break;
				case 5:
					num = ((b > b2) ? 23 : 13);
					break;
				case 18:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_00fa;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetFP)), ((b2)), ((b)));
					goto IL_0531;
				case 42:
					value.valueB = bBParameter2;
					goto IL_0531;
				case 30:
					value._isUserDisabled = isUserDisabled;
					value.valueA = bBParameter;
					value.Operation = operation;
					value.valueB = bBParameter2;
					goto IL_0531;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0697;
				case 35:
					return;
				case 9:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_01c4;
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0531;
				case 8:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.valueA;
					operation = value.Operation;
					bBParameter2 = value.valueB;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operation)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					goto IL_03d8;
				case 3:
					value.valueB = bBParameter2;
					goto IL_0531;
				case 22:
					isUserDisabled = (byte)(0) != 0;
					bBParameter = null;
					operation = (OperationMethod)(0);
					bBParameter2 = null;
					goto IL_02ae;
				case 24:
					value.Operation = operation;
					goto IL_00bf;
				case 40:
					value._isUserDisabled = isUserDisabled;
					goto IL_02b9;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 27 : 16);
					}
					else
					{
						num = 6;
					}
					break;
				case 26:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0531;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_0697;
				case 34:
					value.Operation = operation;
					goto IL_01c4;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0697;
				case 39:
					{
						((Task)(setFP)).OnAfterDeserialize();
						return;
					}
					IL_05db:
					num = 9;
					break;
					IL_02ae:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 41 : 33);
						break;
					}
					goto IL_0697;
					IL_0697:
					num = 38;
					break;
					IL_01d0:
					num = 10;
					break;
					IL_01c4:
					num = 28;
					break;
					IL_02b9:
					num = 18;
					break;
					IL_00bf:
					num = 26;
					break;
					IL_03d8:
					num = 30;
					break;
					IL_00fa:
					num = 25;
					break;
					IL_0106:
					num = 15;
					break;
					IL_0531:
					num = 7;
					break;
					IL_06a3:
					num2 = num3;
					num = 11;
					break;
				}
			}
		}
	}
}

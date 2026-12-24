namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Set a blackboard Vector3 variable", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SetTSVector : ActionTask, IMemoryPackable<SetTSVector>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetTSVectorFormatter : MemoryPackFormatter<SetTSVector>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetTSVector value)
			{
				SetTSVector.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SetTSVector value)
			{
				SetTSVector.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SetTSVector?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBParameter<TSVector> valueA;

		[fsSerializeAs("operation")]
		[MemoryPackOrder(1)]
		public OperationMethod operation;

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(2)]
		public BBParameter<TSVector> valueB;

		protected override string info => ZString.Format((string)("{0} {1} {2}{3}"), (BBParameter<TSVector>)(valueA), (string)(OperationTools.GetOperationString((OperationMethod)((int)operation))), (BBParameter<TSVector>)(valueB), (string)(""));

		protected override void OnExecute()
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
				((BBParameter<TSVector>)(valueA)).value = (OperationTools.Operate((((BBParameter<TSVector>)(valueA)).value), (((BBParameter<TSVector>)(valueB)).value), (OperationMethod)((int)operation), (1908845755)));
				((ActionTask)(this)).EndAction();
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((890104847), (1637572276))));
			goto IL_0049;
		}

		static SetTSVector()
		{
			SetTSVector.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_44_default;
			__obf_state_44_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SetTSVector[]>())
				{
					goto __obf_state_44_1;
				}
				goto IL_0069;
			__obf_state_44_4:
				if (!MemoryPackFormatterProvider.IsRegistered<OperationMethod>())
				{
					goto __obf_state_44_0;
				}
				return;
			__obf_state_44_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OperationMethod>)(new UnmanagedFormatter<OperationMethod>()));
				return;
			__obf_state_44_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SetTSVector>())
				{
					goto __obf_state_44_3;
				}
				goto IL_009b;
			__obf_state_44_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetTSVector[]>)(new ArrayFormatter<SetTSVector>()));
				goto IL_0069;
			__obf_state_44_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetTSVector>)(new SetTSVectorFormatter()));
					goto IL_009b;
				}
			IL_009b:
				goto __obf_state_44_2;
			IL_0069:
				goto __obf_state_44_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetTSVector? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.valueA);
			writer.WriteUnmanaged(in value.operation);
			writer.WritePackable(in value.valueB);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetTSVector? value)
		{
			int num = 0;
			byte b2 = default;
			BBParameter<TSVector> bBParameter = default;
			OperationMethod operationMethod = default;
			bool isUserDisabled = default;
			BBParameter<TSVector> bBParameter2 = default;
			byte b = default;
			SetTSVector setTSVector = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 11:
					if (3 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_0655;
				case 29:
					value = null;
					goto IL_02b2;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					if (b2 != 4)
					{
					}
					goto IL_039f;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operationMethod)));
					if (b2 != 3)
					{
						num = 31;
						break;
					}
					goto IL_039f;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 14;
						break;
					}
					goto IL_039f;
				case 23:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bBParameter2 = null;
					operationMethod = (OperationMethod)(0);
					bBParameter = null;
					goto IL_05dd;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<TSVector>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operationMethod)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<TSVector>>();
					goto IL_0426;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					if (b2 != 2)
					{
						num = 20;
						break;
					}
					goto IL_039f;
				case 5:
					value.valueB = bBParameter;
					goto IL_02b2;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 15;
						break;
					}
					goto IL_039f;
				case 34:
					num = ((b2 <= b) ? 28 : 10);
					break;
				case 38:
					value.valueA = bBParameter2;
					goto IL_03da;
				case 4:
					return;
				case 16:
					if (4 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_02b2;
				case 33:
					value.valueB = bBParameter;
					goto IL_02b2;
				case 32:
				{
					SetTSVector? obj = value;
					if (obj == null)
					{
						setTSVector = obj;
						num = 4;
					}
					else
					{
						setTSVector = obj;
						num = 9;
					}
					break;
				}
				case 7:
					if (2 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_0601;
				case 30:
					num3 = 4;
					goto IL_0679;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_018e;
				case 27:
					if ((1) <= b2)
					{
						num = 19;
						break;
					}
					goto IL_018e;
				case 35:
					value = new SetTSVector();
					num = (MemoryPackSerializer.release ? 26 : 27);
					break;
				case 36:
					if (3 <= b2)
					{
						num = 39;
						break;
					}
					goto IL_02f0;
				case 8:
					if (2 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_03da;
				case 24:
					value.operation = operationMethod;
					goto IL_0655;
				case 42:
					isUserDisabled = value._isUserDisabled;
					bBParameter2 = value.valueA;
					operationMethod = value.operation;
					bBParameter = value.valueB;
					goto IL_05dd;
				case 26:
					if ((1) <= b2)
					{
						num = 40;
						break;
					}
					goto IL_0176;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operationMethod)));
					if (b2 != 3)
					{
						num = 18;
						break;
					}
					goto IL_039f;
				case 2:
					value._isUserDisabled = isUserDisabled;
					value.valueA = bBParameter2;
					value.operation = operationMethod;
					value.valueB = bBParameter;
					goto IL_02b2;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetTSVector)), ((b)), ((b2)));
					goto IL_02b2;
				case 1:
					if (4 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_02b2;
				case 25:
					isUserDisabled = value._isUserDisabled;
					bBParameter2 = value.valueA;
					operationMethod = value.operation;
					bBParameter = value.valueB;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operationMethod)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					goto IL_052d;
				case 39:
					value.operation = operationMethod;
					goto IL_02f0;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					_ = 4;
					goto IL_039f;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					if (b2 != 2)
					{
						num = 17;
						break;
					}
					goto IL_039f;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 30);
					}
					else
					{
						num = 29;
					}
					break;
				case 12:
					num3 = 4;
					goto IL_0679;
				case 37:
					value.valueA = bBParameter2;
					goto IL_0601;
				case 6:
					num = ((value != null) ? 25 : 22);
					break;
				case 13:
					b = (byte)num2;
					num = ((b2 != b) ? 34 : 6);
					break;
				case 40:
					value._isUserDisabled = isUserDisabled;
					goto IL_0176;
				case 41:
					if (value == null)
					{
						goto IL_0426;
					}
					goto IL_052d;
				case 28:
					num = ((value == null) ? 23 : 42);
					break;
				case 9:
					{
						((Task)(setTSVector)).OnAfterDeserialize();
						return;
					}
					IL_02b2:
					num = 32;
					break;
					IL_03da:
					num = 36;
					break;
					IL_052d:
					num = 2;
					break;
					IL_0655:
					num = 16;
					break;
					IL_0176:
					num = 8;
					break;
					IL_02f0:
					num = 1;
					break;
					IL_0426:
					num = 35;
					break;
					IL_05dd:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 3);
						break;
					}
					goto IL_039f;
					IL_018e:
					num = 7;
					break;
					IL_0679:
					num2 = num3;
					num = 13;
					break;
					IL_039f:
					num = 41;
					break;
					IL_0601:
					num = 11;
					break;
				}
			}
		}
	}
}

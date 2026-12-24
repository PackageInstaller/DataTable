namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Name("Set Integer", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Set a blackboard integer variable", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SetInt : ActionTask, IMemoryPackable<SetInt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetIntFormatter : MemoryPackFormatter<SetInt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetInt value)
			{
				SetInt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SetInt value)
			{
				SetInt.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SetInt?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBParameter<int> valueA;

		[fsSerializeAs("Operation")]
		[MemoryPackOrder(1)]
		public OperationMethod Operation;

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(2)]
		public BBParameter<int> valueB;

		protected override string info => ZString.Concat((BBParameter<int>)(valueA), (string)(OperationTools.GetOperationString((OperationMethod)((int)Operation))), (BBParameter<int>)(valueB));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BBParameter<int>)(valueA)).value = (OperationTools.Operate((((BBParameter<int>)(valueA)).value), (((BBParameter<int>)(valueB)).value), (OperationMethod)((int)Operation)));
				((ActionTask)(this)).EndAction();
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-437657916), (-251589329))));
			goto IL_0040;
		}

		static SetInt()
		{
			SetInt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_42_default;
			__obf_state_42_3:
				if (!MemoryPackFormatterProvider.IsRegistered<OperationMethod>())
				{
					goto __obf_state_42_1;
				}
				return;
			__obf_state_42_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetInt[]>)(new ArrayFormatter<SetInt>()));
				goto IL_0074;
			__obf_state_42_4:
				if (!MemoryPackFormatterProvider.IsRegistered<SetInt[]>())
				{
					goto __obf_state_42_5;
				}
				goto IL_0074;
			__obf_state_42_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SetInt>())
				{
					goto __obf_state_42_0;
				}
				goto IL_0064;
			__obf_state_42_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetInt>)(new SetIntFormatter()));
				goto IL_0064;
			__obf_state_42_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<OperationMethod>)(new UnmanagedFormatter<OperationMethod>()));
					return;
				}
			IL_0074:
				goto __obf_state_42_3;
			IL_0064:
				goto __obf_state_42_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetInt? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetInt? value)
		{
			int num = 41;
			bool isUserDisabled = default;
			byte b = default;
			BBParameter<int> bBParameter2 = default;
			BBParameter<int> bBParameter = default;
			OperationMethod operation = default;
			SetInt setInt = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_023d;
				case 18:
					num2 = 4;
					goto IL_0682;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 12);
					}
					else
					{
						num = 2;
					}
					break;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_0107;
				case 0:
					num = ((value != null) ? 32 : 10);
					break;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					_ = 4;
					goto IL_023d;
				case 26:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_030b;
				case 2:
					value = null;
					goto IL_04a9;
				case 39:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0629;
				case 11:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0107;
				case 16:
					value.valueA = bBParameter;
					goto IL_030b;
				case 17:
					value.Operation = operation;
					goto IL_01be;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					if (b != 4)
					{
					}
					goto IL_023d;
				case 29:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0374;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operation)));
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_023d;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_023d;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operation)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					goto IL_0582;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_0629;
				case 42:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_04a9;
				case 23:
				{
					SetInt? obj = value;
					if (obj == null)
					{
						setInt = obj;
						num = 34;
					}
					else
					{
						setInt = obj;
						num = 6;
					}
					break;
				}
				case 38:
					num = ((b > b2) ? 4 : 0);
					break;
				case 27:
					if (value != null)
					{
						goto IL_04b5;
					}
					goto IL_0582;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operation)));
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_023d;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_023d;
				case 35:
					value._isUserDisabled = isUserDisabled;
					value.valueA = bBParameter;
					value.Operation = operation;
					value.valueB = bBParameter2;
					goto IL_04a9;
				case 34:
					return;
				case 33:
					value.Operation = operation;
					goto IL_05c8;
				case 15:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_05c8;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetInt)), ((b2)), ((b)));
					goto IL_04a9;
				case 21:
					b2 = (byte)num3;
					num = ((b == b2) ? 9 : 38);
					break;
				case 37:
					value.valueB = bBParameter2;
					goto IL_04a9;
				case 20:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_01be;
				case 24:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.valueA;
					operation = value.Operation;
					bBParameter2 = value.valueB;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operation)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					goto IL_04b5;
				case 28:
					value.valueA = bBParameter;
					goto IL_0374;
				case 10:
					isUserDisabled = (byte)(0) != 0;
					bBParameter = null;
					operation = (OperationMethod)(0);
					bBParameter2 = null;
					goto IL_021d;
				case 36:
					value = new SetInt();
					num = (MemoryPackSerializer.release ? 11 : 39);
					break;
				case 22:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_04a9;
				case 9:
					num = ((value == null) ? 40 : 24);
					break;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_023d;
				case 14:
					value.valueB = bBParameter2;
					goto IL_04a9;
				case 32:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.valueA;
					operation = value.Operation;
					bBParameter2 = value.valueB;
					goto IL_021d;
				case 12:
					num2 = 4;
					goto IL_0682;
				case 6:
					{
						((Task)(setInt)).OnAfterDeserialize();
						return;
					}
					IL_0107:
					num = 29;
					break;
					IL_0374:
					num = 15;
					break;
					IL_01be:
					num = 42;
					break;
					IL_021d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 31);
						break;
					}
					goto IL_023d;
					IL_0629:
					num = 26;
					break;
					IL_05c8:
					num = 22;
					break;
					IL_04a9:
					num = 23;
					break;
					IL_04b5:
					num = 35;
					break;
					IL_0682:
					num3 = num2;
					num = 21;
					break;
					IL_030b:
					num = 20;
					break;
					IL_0582:
					num = 36;
					break;
					IL_023d:
					num = 27;
					break;
				}
			}
		}
	}
}

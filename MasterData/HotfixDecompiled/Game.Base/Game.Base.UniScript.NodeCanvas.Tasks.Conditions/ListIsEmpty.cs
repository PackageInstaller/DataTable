namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class ListIsEmpty : ConditionTask, IMemoryPackable<ListIsEmpty>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ListIsEmptyFormatter : MemoryPackFormatter<ListIsEmpty>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ListIsEmpty value)
			{
				ListIsEmpty.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ListIsEmpty value)
			{
				Game.Base.UniScript.NodeCanvas.Tasks.Conditions.ListIsEmpty.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Conditions.ListIsEmpty?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<IList> targetList;

		protected override string info => ZString.Format((string)("{0} Is Empty"), (BBParameter<IList>)(targetList));

		protected override bool OnCheck()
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
				return ((BBParameter<IList>)(targetList)).value.Count == ExprUtility.Multiply((-1691519837), (0));
			}
			TraceRt.E0((423988123));
			goto IL_0018;
		}

		static ListIsEmpty()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Conditions.ListIsEmpty.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_26_default;
			__obf_state_26_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.ListIsEmpty[]>())
				{
					goto __obf_state_26_3;
				}
				return;
			__obf_state_26_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.ListIsEmpty[]>)(new ArrayFormatter<ListIsEmpty>()));
				return;
			__obf_state_26_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.ListIsEmpty>())
				{
					goto __obf_state_26_1;
				}
				goto IL_0064;
			__obf_state_26_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.ListIsEmpty>)(new ListIsEmptyFormatter()));
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_26_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ListIsEmpty? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ListIsEmpty? value)
		{
			int num = 20;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			ListIsEmpty listIsEmpty = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 5;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 24;
					break;
				case 5:
					value = null;
					goto IL_010b;
				case 18:
					value = new ListIsEmpty();
					num = ((!MemoryPackSerializer.release) ? 1 : 19);
					break;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_02d9;
				case 16:
					num = ((value == null) ? 7 : 22);
					break;
				case 27:
					num = ((value == null) ? 21 : 23);
					break;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_0152;
				case 7:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					goto IL_00f1;
				case 15:
				{
					ListIsEmpty? obj = value;
					if (obj == null)
					{
						listIsEmpty = obj;
						num = 25;
					}
					else
					{
						listIsEmpty = obj;
						num = 0;
					}
					break;
				}
				case 26:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_010b;
				case 22:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_00f1;
				case 23:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_0408;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_0152;
				case 10:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_010b;
				case 13:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_010b;
				case 24:
					b2 = (byte)num2;
					num = ((b == b2) ? 27 : 3);
					break;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_03f8;
				case 2:
					if (value == null)
					{
						goto IL_032e;
					}
					goto IL_0408;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
					}
					goto IL_0152;
				case 14:
					value.Invert = invert;
					goto IL_010b;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_0152;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ListIsEmpty)), ((b2)), ((b)));
					goto IL_010b;
				case 1:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_02d9;
				case 3:
					num = ((b > b2) ? 4 : 16);
					break;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_032e;
				case 6:
					value.Invert = invert;
					goto IL_010b;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_03f8;
				case 25:
					return;
				case 0:
					{
						((Task)(listIsEmpty)).OnAfterDeserialize();
						return;
					}
					IL_00f1:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 12);
						break;
					}
					goto IL_0152;
					IL_032e:
					num = 18;
					break;
					IL_03f8:
					num = 10;
					break;
					IL_02d9:
					num = 26;
					break;
					IL_0152:
					num = 2;
					break;
					IL_0408:
					num = 13;
					break;
					IL_010b:
					num = 15;
					break;
				}
			}
		}
	}
}

namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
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
				Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.ListIsEmpty.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.ListIsEmpty?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[RequiredField]
		[BlackboardOnly]
		[fsSerializeAs("targetList")]
		[MemoryPackOrder(0)]
		public BBParameter<IList> targetList;

		protected override string info => ZString.Format((string)("{0} Is Empty"), (BBParameter<IList>)(targetList));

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
				return ((BBParameter<IList>)(targetList)).value.Count == ExprUtility.Multiply((-1691519837), (0));
			}
			TraceRt.E0((188194172));
			goto IL_0040;
		}

		static ListIsEmpty()
		{
			Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.ListIsEmpty.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_240_default;
			__obf_state_240_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.ListIsEmpty>)(new ListIsEmptyFormatter()));
				goto IL_0063;
			__obf_state_240_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.ListIsEmpty[]>())
				{
					goto __obf_state_240_2;
				}
				return;
			__obf_state_240_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.ListIsEmpty>())
				{
					goto __obf_state_240_0;
				}
				goto IL_0063;
			__obf_state_240_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.ListIsEmpty[]>)(new ArrayFormatter<ListIsEmpty>()));
					return;
				}
			IL_0063:
				goto __obf_state_240_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ListIsEmpty? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.targetList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ListIsEmpty? value)
		{
			int num = 27;
			bool isUserDisabled = default;
			bool invert = default;
			BBParameter<IList> bBParameter = default;
			byte b = default;
			ListIsEmpty listIsEmpty = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((value == null) ? 26 : 25);
					break;
				case 26:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					bBParameter = null;
					goto IL_015f;
				case 11:
					value.Invert = invert;
					goto IL_04f6;
				case 16:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0477;
				case 0:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_03b9;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_0428;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_0428;
				case 34:
					num = ((value == null) ? 18 : 24);
					break;
				case 17:
					if (value == null)
					{
						goto IL_00f1;
					}
					goto IL_034e;
				case 22:
					value.targetList = bBParameter;
					goto IL_0477;
				case 2:
					return;
				case 24:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.targetList;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<IList>?*)((UIntPtr)(&bBParameter)));
					goto IL_034e;
				case 4:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0477;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<IList>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
					}
					goto IL_0428;
				case 8:
				{
					ListIsEmpty? obj = value;
					if (obj == null)
					{
						listIsEmpty = obj;
						num = 2;
					}
					else
					{
						listIsEmpty = obj;
						num = 30;
					}
					break;
				}
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ListIsEmpty)), ((b2)), ((b)));
					goto IL_0477;
				case 23:
					value.Invert = invert;
					goto IL_03b9;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 3;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 14;
					break;
				case 3:
					value = null;
					goto IL_0477;
				case 5:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.targetList = bBParameter;
					goto IL_0477;
				case 7:
					value = new ListIsEmpty();
					num = (MemoryPackSerializer.release ? 12 : 21);
					break;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0428;
				case 12:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0306;
				case 13:
					value.targetList = bBParameter;
					goto IL_0477;
				case 14:
					b2 = (byte)num2;
					num = ((b == b2) ? 34 : 9);
					break;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_0306;
				case 31:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_04f6;
				case 21:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0402;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<IList>>();
					goto IL_00f1;
				case 9:
					num = ((b > b2) ? 20 : 1);
					break;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<IList>?*)((UIntPtr)(&bBParameter)));
					_ = 3;
					goto IL_0428;
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_0402;
				case 25:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.targetList;
					goto IL_015f;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0428;
				case 30:
					{
						((Task)(listIsEmpty)).OnAfterDeserialize();
						return;
					}
					IL_0477:
					num = 8;
					break;
					IL_0402:
					num = 0;
					break;
					IL_034e:
					num = 5;
					break;
					IL_00f1:
					num = 7;
					break;
					IL_0306:
					num = 31;
					break;
					IL_04f6:
					num = 16;
					break;
					IL_015f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 33);
						break;
					}
					goto IL_0428;
					IL_03b9:
					num = 4;
					break;
					IL_0428:
					num = 17;
					break;
				}
			}
		}
	}
}

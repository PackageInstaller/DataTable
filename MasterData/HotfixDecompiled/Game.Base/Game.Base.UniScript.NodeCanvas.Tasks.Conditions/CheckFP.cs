namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckFP : ConditionTask, IMemoryPackable<CheckFP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckFPFormatter : MemoryPackFormatter<CheckFP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckFP value)
			{
				CheckFP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckFP value)
			{
				Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBParameter<FP> valueA;

		[fsSerializeAs("checkType")]
		[MemoryPackOrder(1)]
		public CompareMethod checkType;

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(2)]
		public BBParameter<FP> valueB;

		[fsSerializeAs("differenceThreshold")]
		[MemoryPackOrder(3)]
		public FP differenceThreshold = (FP)(1555229842);

		protected override string info => ZString.Concat((BBParameter<FP>)(valueA), (string)(OperationTools.GetCompareString((CompareMethod)((int)checkType))), (BBParameter<FP>)(valueB));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return OperationTools.Compare(((FP)((float)(((BBParameter<FP>)(valueA)).value))), ((FP)((float)(((BBParameter<FP>)(valueB)).value))), (CompareMethod)((int)checkType), (differenceThreshold));
			}
			TraceRt.E0((450388286));
			goto IL_0029;
		}

		static CheckFP()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_21_default;
			__obf_state_21_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckFP[]>)(new ArrayFormatter<CheckFP>()));
				goto IL_005e;
			__obf_state_21_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckFP>())
				{
					goto __obf_state_21_2;
				}
				goto IL_0066;
			__obf_state_21_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckFP>)(new CheckFPFormatter()));
				goto IL_0066;
			__obf_state_21_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckFP[]>())
				{
					goto __obf_state_21_1;
				}
				goto IL_005e;
			__obf_state_21_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompareMethod>)(new UnmanagedFormatter<CompareMethod>()));
				return;
			__obf_state_21_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CompareMethod>())
					{
						goto __obf_state_21_5;
					}
					return;
				}
			IL_0066:
				goto __obf_state_21_4;
			IL_005e:
				goto __obf_state_21_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckFP? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.valueA);
			writer.WriteUnmanaged(in value.checkType);
			writer.WritePackable(in value.valueB);
			writer.WriteUnmanaged(in value.differenceThreshold);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckFP? value)
		{
			int num = 48;
			BBParameter<FP> bBParameter2 = default;
			byte b = default;
			BBParameter<FP> bBParameter = default;
			byte b2 = default;
			int num2 = default;
			CompareMethod compareMethod = default;
			FP fP = default;
			CheckFP checkFP = default;
			bool isUserDisabled = default;
			bool invert = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_04ad;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_04ad;
				case 12:
					value.valueA = bBParameter;
					goto IL_063f;
				case 7:
					value = null;
					goto IL_00e7;
				case 38:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0680;
				case 35:
					b2 = (byte)num2;
					num = ((b == b2) ? 20 : 15);
					break;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 29;
						break;
					}
					goto IL_04ad;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 6)
					{
					}
					goto IL_04ad;
				case 42:
					value.checkType = compareMethod;
					goto IL_0680;
				case 49:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_03c0;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckFP)), ((b2)), ((b)));
					goto IL_00e7;
				case 28:
					value.valueA = bBParameter;
					goto IL_03c0;
				case 43:
				{
					CheckFP? obj = value;
					if (obj == null)
					{
						checkFP = obj;
						num = 4;
					}
					else
					{
						checkFP = obj;
						num = 32;
					}
					break;
				}
				case 45:
					value.differenceThreshold = fP;
					goto IL_00e7;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 35;
					}
					else
					{
						num = 7;
					}
					break;
				case 34:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.valueA;
					compareMethod = value.checkType;
					bBParameter2 = value.valueB;
					fP = value.differenceThreshold;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					goto IL_068c;
				case 51:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_063f;
				case 20:
					num = ((value == null) ? 27 : 34);
					break;
				case 0:
					num = ((value != null) ? 47 : 19);
					break;
				case 52:
					value = new CheckFP();
					num = ((!MemoryPackSerializer.release) ? 3 : 6);
					break;
				case 33:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_050c;
				case 15:
					num = ((b <= b2) ? 0 : 8);
					break;
				case 17:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_00e7;
				case 30:
					value.checkType = compareMethod;
					goto IL_050c;
				case 2:
					value.Invert = invert;
					goto IL_05fc;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_04ad;
				case 18:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.valueA = bBParameter;
					value.checkType = compareMethod;
					value.valueB = bBParameter2;
					value.differenceThreshold = fP;
					goto IL_00e7;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 31;
						break;
					}
					goto IL_04ad;
				case 1:
					value.valueB = bBParameter2;
					goto IL_07e9;
				case 37:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_00e7;
				case 19:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bBParameter = null;
					compareMethod = (CompareMethod)ExprUtility.Multiply((-1691519837), (0));
					bBParameter2 = null;
					fP = default;
					goto IL_0136;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_04ad;
				case 47:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.valueA;
					compareMethod = value.checkType;
					bBParameter2 = value.valueB;
					fP = value.differenceThreshold;
					goto IL_0136;
				case 36:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_07e9;
				case 23:
					value.valueB = bBParameter2;
					goto IL_085b;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					_ = 6;
					goto IL_04ad;
				case 4:
					return;
				case 6:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0451;
				case 21:
					if (value != null)
					{
						goto IL_068c;
					}
					goto IL_0698;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0829;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_04ad;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_04ad;
				case 40:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_05fc;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_04ad;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_04ad;
				case 50:
					value._isUserDisabled = isUserDisabled;
					goto IL_0451;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					goto IL_0698;
				case 25:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0469;
				case 41:
					value.differenceThreshold = fP;
					goto IL_00e7;
				case 46:
					value.Invert = invert;
					goto IL_0469;
				case 24:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_085b;
				case 3:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0829;
				case 32:
					{
						((Task)(checkFP)).OnAfterDeserialize();
						return;
					}
					IL_0469:
					num = 49;
					break;
					IL_063f:
					num = 33;
					break;
					IL_068c:
					num = 18;
					break;
					IL_0829:
					num = 40;
					break;
					IL_0698:
					num = 52;
					break;
					IL_0451:
					num = 25;
					break;
					IL_085b:
					num = 37;
					break;
					IL_04ad:
					num = 21;
					break;
					IL_0136:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 16);
						break;
					}
					goto IL_04ad;
					IL_0680:
					num = 36;
					break;
					IL_07e9:
					num = 17;
					break;
					IL_05fc:
					num = 51;
					break;
					IL_00e7:
					num = 43;
					break;
					IL_050c:
					num = 24;
					break;
					IL_03c0:
					num = 38;
					break;
				}
			}
		}
	}
}

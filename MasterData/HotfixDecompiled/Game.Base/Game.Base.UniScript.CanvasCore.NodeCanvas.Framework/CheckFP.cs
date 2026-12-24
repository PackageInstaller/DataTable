namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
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
				Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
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
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return OperationTools.Compare((((BBParameter<FP>)(valueA)).value), (((BBParameter<FP>)(valueB)).value), (CompareMethod)((int)checkType), (differenceThreshold));
			}
			TraceRt.E0((94233893));
			goto IL_0020;
		}

		static CheckFP()
		{
			Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_236_default;
			__obf_state_236_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckFP[]>())
				{
					goto __obf_state_236_2;
				}
				goto IL_005a;
			__obf_state_236_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckFP>())
				{
					goto __obf_state_236_3;
				}
				goto IL_0034;
			__obf_state_236_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckFP>)(new CheckFPFormatter()));
				goto IL_0034;
			__obf_state_236_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckFP[]>)(new ArrayFormatter<CheckFP>()));
				goto IL_005a;
			__obf_state_236_5:
				if (!MemoryPackFormatterProvider.IsRegistered<CompareMethod>())
				{
					goto __obf_state_236_0;
				}
				return;
			__obf_state_236_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompareMethod>)(new UnmanagedFormatter<CompareMethod>()));
					return;
				}
			IL_005a:
				goto __obf_state_236_5;
			IL_0034:
				goto __obf_state_236_1;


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
			int num = 26;
			CompareMethod compareMethod = default;
			byte b = default;
			bool invert = default;
			bool isUserDisabled = default;
			BBParameter<FP> bBParameter = default;
			BBParameter<FP> bBParameter2 = default;
			FP fP = default;
			byte b2 = default;
			int num2 = default;
			CheckFP checkFP = default;
			while (true)
			{
				switch (num)
				{
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_02c8;
				case 36:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_03df;
				case 6:
					value.Invert = invert;
					goto IL_05fd;
				case 4:
					num = ((value == null) ? 29 : 27);
					break;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 39;
						break;
					}
					goto IL_02c8;
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.valueA;
					compareMethod = value.checkType;
					bBParameter2 = value.valueB;
					fP = value.differenceThreshold;
					goto IL_0799;
				case 24:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_05fd;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0324;
				case 51:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckFP)), ((b2)), ((b)));
					goto IL_028b;
				case 38:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_028b;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_02c8;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_0882;
				case 47:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_02c8;
				case 17:
					return;
				case 50:
					value.checkType = compareMethod;
					goto IL_0773;
				case 41:
					num = ((b > b2) ? 51 : 5);
					break;
				case 52:
					b2 = (byte)num2;
					num = ((b == b2) ? 4 : 41);
					break;
				case 46:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_04e0;
				case 8:
				{
					CheckFP? obj = value;
					if (obj == null)
					{
						checkFP = obj;
						num = 17;
					}
					else
					{
						checkFP = obj;
						num = 14;
					}
					break;
				}
				case 34:
					value.Invert = invert;
					goto IL_0876;
				case 49:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					bBParameter = null;
					compareMethod = (CompareMethod)ExprUtility.Multiply((-1691519837), (0));
					bBParameter2 = null;
					fP = default;
					goto IL_0799;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_02c8;
				case 27:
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
					goto IL_061e;
				case 1:
					value.differenceThreshold = fP;
					goto IL_028b;
				case 25:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_028b;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 6)
					{
					}
					goto IL_02c8;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0324;
				case 3:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0773;
				case 12:
					value.valueA = bBParameter;
					goto IL_03df;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_02c8;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_02c8;
				case 11:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0882;
				case 40:
					value = null;
					goto IL_028b;
				case 2:
					value = new CheckFP();
					num = (MemoryPackSerializer.release ? 11 : 19);
					break;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					_ = 6;
					goto IL_02c8;
				case 35:
					if (value == null)
					{
						goto IL_02bc;
					}
					goto IL_061e;
				case 23:
					value.valueB = bBParameter2;
					goto IL_04e0;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 40;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 52;
					break;
				case 37:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0876;
				case 30:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.valueA = bBParameter;
					value.checkType = compareMethod;
					value.valueB = bBParameter2;
					value.differenceThreshold = fP;
					goto IL_028b;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_02c8;
				case 5:
					num = ((value == null) ? 49 : 18);
					break;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_02c8;
				case 45:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_047f;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_02c8;
				case 28:
					value.differenceThreshold = fP;
					goto IL_028b;
				case 13:
					value.checkType = compareMethod;
					goto IL_06e2;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					goto IL_02bc;
				case 33:
					value.valueB = bBParameter2;
					goto IL_01f8;
				case 32:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_06e2;
				case 15:
					value.valueA = bBParameter;
					goto IL_047f;
				case 10:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_01f8;
				case 14:
					{
						((Task)(checkFP)).OnAfterDeserialize();
						return;
					}
					IL_0799:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 42 : 48);
						break;
					}
					goto IL_02c8;
					IL_04e0:
					num = 38;
					break;
					IL_01f8:
					num = 25;
					break;
					IL_06e2:
					num = 10;
					break;
					IL_047f:
					num = 32;
					break;
					IL_05fd:
					num = 45;
					break;
					IL_0773:
					num = 46;
					break;
					IL_0882:
					num = 37;
					break;
					IL_02c8:
					num = 35;
					break;
					IL_02bc:
					num = 2;
					break;
					IL_03df:
					num = 3;
					break;
					IL_028b:
					num = 8;
					break;
					IL_0324:
					num = 24;
					break;
					IL_061e:
					num = 30;
					break;
					IL_0876:
					num = 36;
					break;
				}
			}
		}
	}
}

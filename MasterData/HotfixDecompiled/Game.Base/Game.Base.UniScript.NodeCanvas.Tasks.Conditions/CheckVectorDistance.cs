namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckVectorDistance : ConditionTask, IMemoryPackable<CheckVectorDistance>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckVectorDistanceFormatter : MemoryPackFormatter<CheckVectorDistance>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckVectorDistance value)
			{
				CheckVectorDistance.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckVectorDistance value)
			{
				CheckVectorDistance.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(CheckVectorDistance?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("vectorA")]
		[MemoryPackOrder(0)]
		public BBParameter<TSVector> vectorA;

		[BlackboardOnly]
		[fsSerializeAs("vectorB")]
		[MemoryPackOrder(1)]
		public BBParameter<TSVector> vectorB;

		[fsSerializeAs("comparison")]
		[MemoryPackOrder(2)]
		public CompareMethod comparison;

		[fsSerializeAs("distance")]
		[MemoryPackOrder(3)]
		public BBParameter<FP> distance;

		protected override string info => ZString.Format((string)("Distance ({0}, {1}) {2} {3}"), (BBParameter<TSVector>)(vectorA), (BBParameter<TSVector>)(vectorB), (string)(OperationTools.GetCompareString((CompareMethod)((int)comparison))), (BBParameter<FP>)(distance));

		protected override bool OnCheck()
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
				return OperationTools.Compare(((FP)((float)(TSVector.Distance((((BBParameter<TSVector>)(vectorA)).value), (((BBParameter<TSVector>)(vectorB)).value))))), ((FP)((float)(((BBParameter<FP>)(distance)).value))), (CompareMethod)((int)comparison), ((FP)(1913848805)));
			}
			TraceRt.E0((429139696));
			goto IL_003a;
		}

		static CheckVectorDistance()
		{
			CheckVectorDistance.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_25_default;
			__obf_state_25_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckVectorDistance>())
				{
					goto __obf_state_25_2;
				}
				goto IL_0026;
			__obf_state_25_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CompareMethod>())
				{
					goto __obf_state_25_5;
				}
				return;
			__obf_state_25_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckVectorDistance[]>)(new ArrayFormatter<CheckVectorDistance>()));
				goto IL_0036;
			__obf_state_25_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckVectorDistance[]>())
				{
					goto __obf_state_25_0;
				}
				goto IL_0036;
			__obf_state_25_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckVectorDistance>)(new CheckVectorDistanceFormatter()));
				goto IL_0026;
			__obf_state_25_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompareMethod>)(new UnmanagedFormatter<CompareMethod>()));
					return;
				}
			IL_0036:
				goto __obf_state_25_1;
			IL_0026:
				goto __obf_state_25_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckVectorDistance? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.vectorA);
			writer.WritePackable(in value.vectorB);
			writer.WriteUnmanaged(in value.comparison);
			writer.WritePackable(in value.distance);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckVectorDistance? value)
		{
			int num = 31;
			byte b2 = default;
			bool isUserDisabled = default;
			BBParameter<TSVector> bBParameter = default;
			bool invert = default;
			BBParameter<TSVector> bBParameter2 = default;
			CompareMethod compareMethod = default;
			BBParameter<FP> bBParameter3 = default;
			byte b = default;
			CheckVectorDistance checkVectorDistance = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (2 <= b2)
					{
						num = 9;
						break;
					}
					goto IL_033f;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 30;
						break;
					}
					goto IL_0519;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					if (b2 != 3)
					{
						num = 28;
						break;
					}
					goto IL_0519;
				case 15:
					if (2 <= b2)
					{
						num = 45;
						break;
					}
					goto IL_0571;
				case 45:
					value.Invert = invert;
					goto IL_0571;
				case 0:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 14;
						break;
					}
					goto IL_027d;
				case 24:
					if (4 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_0413;
				case 37:
					if (5 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_01ae;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0519;
				case 29:
					value = new CheckVectorDistance();
					num = (MemoryPackSerializer.release ? 22 : 39);
					break;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					if (b2 != 4)
					{
						num = 50;
						break;
					}
					goto IL_0519;
				case 9:
					value.Invert = invert;
					goto IL_033f;
				case 12:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bBParameter = null;
					bBParameter2 = null;
					compareMethod = (CompareMethod)ExprUtility.Multiply((-1691519837), (0));
					bBParameter3 = null;
					goto IL_015b;
				case 27:
					value.vectorB = bBParameter2;
					goto IL_0413;
				case 17:
					if (5 <= b2)
					{
						num = 36;
						break;
					}
					goto IL_07f8;
				case 21:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.vectorA;
					bBParameter2 = value.vectorB;
					compareMethod = value.comparison;
					bBParameter3 = value.distance;
					goto IL_015b;
				case 11:
					value.vectorA = bBParameter;
					goto IL_0846;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 43;
						break;
					}
					goto IL_0519;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
						num = 26;
						break;
					}
					goto IL_0519;
				case 49:
					num = ((b2 <= b) ? 4 : 8);
					break;
				case 7:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.vectorA;
					bBParameter2 = value.vectorB;
					compareMethod = value.comparison;
					bBParameter3 = value.distance;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					goto IL_06fc;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_0680;
				case 35:
					value._isUserDisabled = isUserDisabled;
					goto IL_0565;
				case 36:
					value.comparison = compareMethod;
					goto IL_07f8;
				case 4:
					num = ((value != null) ? 21 : 12);
					break;
				case 51:
					if (3 <= b2)
					{
						num = 6;
						break;
					}
					goto IL_024f;
				case 40:
				{
					CheckVectorDistance? obj = value;
					if (obj == null)
					{
						checkVectorDistance = obj;
						num = 48;
					}
					else
					{
						checkVectorDistance = obj;
						num = 23;
					}
					break;
				}
				case 44:
					if (6 <= b2)
					{
						num = 2;
						break;
					}
					goto IL_04da;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					if (b2 != 6)
					{
					}
					goto IL_0519;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<TSVector>>();
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<TSVector>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					bBParameter3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					goto IL_088a;
				case 39:
					if ((1) <= b2)
					{
						num = 32;
						break;
					}
					goto IL_0680;
				case 52:
					value.distance = bBParameter3;
					goto IL_04da;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
						num = 13;
						break;
					}
					goto IL_0519;
				case 2:
					value.distance = bBParameter3;
					goto IL_04da;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckVectorDistance)), ((b)), ((b2)));
					goto IL_04da;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					if (b2 != 3)
					{
						num = 10;
						break;
					}
					goto IL_0519;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 35;
						break;
					}
					goto IL_0565;
				case 47:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					_ = 6;
					goto IL_0519;
				case 14:
					value.vectorB = bBParameter2;
					goto IL_027d;
				case 50:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b2 != 5)
					{
						num = 47;
						break;
					}
					goto IL_0519;
				case 48:
					return;
				case 1:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.vectorA = bBParameter;
					value.vectorB = bBParameter2;
					value.comparison = compareMethod;
					value.distance = bBParameter3;
					goto IL_04da;
				case 46:
					if (3 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_0846;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 19;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
					num = 34;
					break;
				case 19:
					value = null;
					goto IL_04da;
				case 6:
					value.vectorA = bBParameter;
					goto IL_024f;
				case 41:
					num = ((value == null) ? 20 : 7);
					break;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b2 != 5)
					{
						num = 25;
						break;
					}
					goto IL_0519;
				case 33:
					if (6 <= b2)
					{
						num = 52;
						break;
					}
					goto IL_04da;
				case 42:
					if (value != null)
					{
						goto IL_06fc;
					}
					goto IL_088a;
				case 34:
					b = (byte)num2;
					num = ((b2 == b) ? 41 : 49);
					break;
				case 38:
					value.comparison = compareMethod;
					goto IL_01ae;
				case 23:
					{
						((Task)(checkVectorDistance)).OnAfterDeserialize();
						return;
					}
					IL_0413:
					num = 37;
					break;
					IL_0846:
					num = 0;
					break;
					IL_07f8:
					num = 33;
					break;
					IL_015b:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 16);
						break;
					}
					goto IL_0519;
					IL_033f:
					num = 51;
					break;
					IL_027d:
					num = 17;
					break;
					IL_088a:
					num = 29;
					break;
					IL_0519:
					num = 42;
					break;
					IL_04da:
					num = 40;
					break;
					IL_0571:
					num = 46;
					break;
					IL_024f:
					num = 24;
					break;
					IL_0565:
					num = 15;
					break;
					IL_0680:
					num = 18;
					break;
					IL_06fc:
					num = 1;
					break;
					IL_01ae:
					num = 44;
					break;
				}
			}
		}
	}
}

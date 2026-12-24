namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckTSVectorDistance : ConditionTask, IMemoryPackable<CheckTSVectorDistance>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckTSVectorDistanceFormatter : MemoryPackFormatter<CheckTSVectorDistance>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckTSVectorDistance value)
			{
				CheckTSVectorDistance.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckTSVectorDistance value)
			{
				CheckTSVectorDistance.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(CheckTSVectorDistance?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBParameter<TSVector> vectorA;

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
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return OperationTools.Compare(((FP)((float)(TSVector.Distance((((BBParameter<TSVector>)(vectorA)).value), (((BBParameter<TSVector>)(vectorB)).value))))), ((FP)((float)(((BBParameter<FP>)(distance)).value))), (CompareMethod)((int)comparison), ((FP)(240918158)));
			}
			TraceRt.E0((0x7C9E0303 ^ 1995343203));
			goto IL_0038;
		}

		static CheckTSVectorDistance()
		{
			CheckTSVectorDistance.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_239_default;
			__obf_state_239_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CompareMethod>())
				{
					goto __obf_state_239_0;
				}
				return;
			__obf_state_239_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckTSVectorDistance>)(new CheckTSVectorDistanceFormatter()));
				goto IL_0076;
			__obf_state_239_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckTSVectorDistance[]>)(new ArrayFormatter<CheckTSVectorDistance>()));
				goto IL_0026;
			__obf_state_239_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckTSVectorDistance>())
				{
					goto __obf_state_239_5;
				}
				goto IL_0076;
			__obf_state_239_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompareMethod>)(new UnmanagedFormatter<CompareMethod>()));
				return;
			__obf_state_239_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CheckTSVectorDistance[]>())
					{
						goto __obf_state_239_2;
					}
					goto IL_0026;
				}
			IL_0076:
				goto __obf_state_239_1;
			IL_0026:
				goto __obf_state_239_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckTSVectorDistance? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckTSVectorDistance? value)
		{
			int num = 50;
			byte b = default;
			bool invert = default;
			bool isUserDisabled = default;
			CompareMethod compareMethod = default;
			byte b2 = default;
			int num2 = default;
			BBParameter<TSVector> bBParameter = default;
			BBParameter<TSVector> bBParameter2 = default;
			BBParameter<FP> bBParameter3 = default;
			CheckTSVectorDistance checkTSVectorDistance = default;
			while (true)
			{
				switch (num)
				{
				case 41:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_06b2;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0203;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_0203;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_0203;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_0203;
				case 52:
					value = null;
					goto IL_00f3;
				case 1:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_00f3;
				case 42:
					value.comparison = compareMethod;
					goto IL_0284;
				case 12:
					b2 = (byte)num2;
					num = ((b != b2) ? 40 : 17);
					break;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0203;
				case 29:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_00e7;
				case 37:
					value.vectorA = bBParameter2;
					goto IL_0391;
				case 47:
					if (value != null)
					{
						goto IL_0196;
					}
					goto IL_0237;
				case 9:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0284;
				case 6:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_07f8;
				case 25:
					value = new CheckTSVectorDistance();
					num = (MemoryPackSerializer.release ? 29 : 2);
					break;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_0203;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<TSVector>>();
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<TSVector>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					bBParameter3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					goto IL_0237;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_0203;
				case 17:
					num = ((value == null) ? 32 : 49);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 52;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
					num = 12;
					break;
				case 24:
					num = ((value != null) ? 45 : 16);
					break;
				case 33:
					value._isUserDisabled = isUserDisabled;
					goto IL_021b;
				case 35:
					value.distance = bBParameter3;
					goto IL_00f3;
				case 27:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0880;
				case 45:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter2 = value.vectorA;
					bBParameter = value.vectorB;
					compareMethod = value.comparison;
					bBParameter3 = value.distance;
					goto IL_079d;
				case 44:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0243;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0203;
				case 22:
					value.Invert = invert;
					goto IL_07f8;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_0203;
				case 46:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0391;
				case 38:
					value.vectorB = bBParameter;
					goto IL_02fa;
				case 16:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bBParameter2 = null;
					bBParameter = null;
					compareMethod = (CompareMethod)ExprUtility.Multiply((-1691519837), (0));
					bBParameter3 = null;
					goto IL_079d;
				case 36:
					value.distance = bBParameter3;
					goto IL_00f3;
				case 2:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_021b;
				case 19:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_02fa;
				case 51:
					value.comparison = compareMethod;
					goto IL_06b2;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					_ = 6;
					goto IL_0203;
				case 34:
					if (6 <= b)
					{
						num = 35;
						break;
					}
					goto IL_00f3;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					if (b != 6)
					{
					}
					goto IL_0203;
				case 8:
				{
					CheckTSVectorDistance? obj = value;
					if (obj == null)
					{
						checkTSVectorDistance = obj;
						num = 20;
					}
					else
					{
						checkTSVectorDistance = obj;
						num = 31;
					}
					break;
				}
				case 4:
					value.vectorA = bBParameter2;
					goto IL_0880;
				case 40:
					num = ((b <= b2) ? 24 : 11);
					break;
				case 28:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_02e2;
				case 49:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter2 = value.vectorA;
					bBParameter = value.vectorB;
					compareMethod = value.comparison;
					bBParameter3 = value.distance;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					goto IL_0196;
				case 15:
					value._isUserDisabled = isUserDisabled;
					goto IL_00e7;
				case 48:
					value.Invert = invert;
					goto IL_02e2;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckTSVectorDistance)), ((b2)), ((b)));
					goto IL_00f3;
				case 10:
					value.vectorB = bBParameter;
					goto IL_0243;
				case 20:
					return;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.vectorA = bBParameter2;
					value.vectorB = bBParameter;
					value.comparison = compareMethod;
					value.distance = bBParameter3;
					goto IL_00f3;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 23;
						break;
					}
					goto IL_0203;
				case 31:
					{
						((Task)(checkTSVectorDistance)).OnAfterDeserialize();
						return;
					}
					IL_02e2:
					num = 27;
					break;
					IL_00f3:
					num = 8;
					break;
					IL_07f8:
					num = 46;
					break;
					IL_02fa:
					num = 41;
					break;
					IL_06b2:
					num = 1;
					break;
					IL_0196:
					num = 0;
					break;
					IL_0243:
					num = 9;
					break;
					IL_079d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 39);
						break;
					}
					goto IL_0203;
					IL_0237:
					num = 25;
					break;
					IL_0391:
					num = 44;
					break;
					IL_0880:
					num = 19;
					break;
					IL_021b:
					num = 6;
					break;
					IL_00e7:
					num = 28;
					break;
					IL_0203:
					num = 47;
					break;
					IL_0284:
					num = 34;
					break;
				}
			}
		}
	}
}

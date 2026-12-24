namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckInt : ConditionTask, IMemoryPackable<CheckInt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckIntFormatter : MemoryPackFormatter<CheckInt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckInt value)
			{
				CheckInt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckInt value)
			{
				Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckInt.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckInt?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBParameter<int> valueA;

		[fsSerializeAs("checkType")]
		[MemoryPackOrder(1)]
		public CompareMethod checkType;

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(2)]
		public BBParameter<int> valueB;

		protected override string info => ZString.Concat((BBParameter<int>)(valueA), (string)(OperationTools.GetCompareString((CompareMethod)((int)checkType))), (BBParameter<int>)(valueB));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return OperationTools.Compare((((BBParameter<int>)(valueA)).value), (((BBParameter<int>)(valueB)).value), (CompareMethod)((int)checkType));
			}
			TraceRt.E0((ExprUtility.Xor((157704580), (337387311))));
			goto IL_0029;
		}

		static CheckInt()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckInt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_22_default;
			__obf_state_22_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckInt[]>())
				{
					goto __obf_state_22_1;
				}
				goto IL_0026;
			__obf_state_22_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckInt>())
				{
					goto __obf_state_22_4;
				}
				goto IL_004c;
			__obf_state_22_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CompareMethod>())
				{
					goto __obf_state_22_2;
				}
				return;
			__obf_state_22_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckInt[]>)(new ArrayFormatter<CheckInt>()));
				goto IL_0026;
			__obf_state_22_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompareMethod>)(new UnmanagedFormatter<CompareMethod>()));
				return;
			__obf_state_22_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckInt>)(new CheckIntFormatter()));
					goto IL_004c;
				}
			IL_0026:
				goto __obf_state_22_3;
			IL_004c:
				goto __obf_state_22_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckInt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.valueA);
			writer.WriteUnmanaged(in value.checkType);
			writer.WritePackable(in value.valueB);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckInt? value)
		{
			int num = 34;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			CheckInt checkInt = default;
			CompareMethod compareMethod = default;
			bool isUserDisabled = default;
			bool invert = default;
			BBParameter<int> bBParameter = default;
			BBParameter<int> bBParameter2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 46:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0720;
				case 39:
					b2 = (byte)num2;
					num = ((b != b2) ? 28 : 6);
					break;
				case 19:
				{
					CheckInt? obj = value;
					if (obj == null)
					{
						checkInt = obj;
						num = 2;
					}
					else
					{
						checkInt = obj;
						num = 44;
					}
					break;
				}
				case 32:
					value.checkType = compareMethod;
					goto IL_03fa;
				case 31:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0331;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 0;
						break;
					}
					goto IL_0278;
				case 36:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.valueA;
					compareMethod = value.checkType;
					bBParameter2 = value.valueB;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					goto IL_063f;
				case 8:
					value.valueA = bBParameter;
					goto IL_0331;
				case 10:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.valueA;
					compareMethod = value.checkType;
					bBParameter2 = value.valueB;
					goto IL_06e6;
				case 38:
					value.valueB = bBParameter2;
					goto IL_0128;
				case 28:
					num = ((b > b2) ? 45 : 33);
					break;
				case 17:
					value.valueB = bBParameter2;
					goto IL_0128;
				case 45:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckInt)), ((b2)), ((b)));
					goto IL_0128;
				case 11:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					bBParameter = null;
					compareMethod = (CompareMethod)ExprUtility.Multiply((-1691519837), (0));
					bBParameter2 = null;
					goto IL_06e6;
				case 41:
					value = null;
					goto IL_0128;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_0278;
				case 5:
					value.valueA = bBParameter;
					goto IL_072c;
				case 22:
					if (value == null)
					{
						goto IL_0361;
					}
					goto IL_063f;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					if (b != 5)
					{
					}
					goto IL_0278;
				case 23:
					value = new CheckInt();
					num = (MemoryPackSerializer.release ? 46 : 40);
					break;
				case 20:
					value.checkType = compareMethod;
					goto IL_0134;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0278;
				case 24:
					value.Invert = invert;
					goto IL_0355;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 39;
					}
					else
					{
						num = 41;
					}
					break;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					_ = 5;
					goto IL_0278;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					goto IL_0361;
				case 6:
					num = ((value == null) ? 29 : 36);
					break;
				case 35:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0128;
				case 13:
					value.Invert = invert;
					goto IL_0349;
				case 3:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_072c;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_0278;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_0720;
				case 33:
					num = ((value == null) ? 11 : 10);
					break;
				case 43:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0349;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_0278;
				case 40:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_06ce;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_0278;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_06ce;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_0278;
				case 9:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_03fa;
				case 42:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0134;
				case 14:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.valueA = bBParameter;
					value.checkType = compareMethod;
					value.valueB = bBParameter2;
					goto IL_0128;
				case 37:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0355;
				case 4:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0128;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0278;
				case 44:
					{
						((Task)(checkInt)).OnAfterDeserialize();
						return;
					}
					IL_072c:
					num = 9;
					break;
					IL_06ce:
					num = 37;
					break;
					IL_0331:
					num = 42;
					break;
					IL_0128:
					num = 19;
					break;
					IL_0349:
					num = 3;
					break;
					IL_06e6:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 15);
						break;
					}
					goto IL_0278;
					IL_03fa:
					num = 35;
					break;
					IL_063f:
					num = 14;
					break;
					IL_0355:
					num = 31;
					break;
					IL_0720:
					num = 43;
					break;
					IL_0134:
					num = 4;
					break;
					IL_0278:
					num = 22;
					break;
					IL_0361:
					num = 23;
					break;
				}
			}
		}
	}
}

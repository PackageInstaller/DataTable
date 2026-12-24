namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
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
				Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckInt.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckInt?*)((UIntPtr)Unsafe.AsPointer(ref value)));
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
				return OperationTools.Compare((((BBParameter<int>)(valueA)).value), (((BBParameter<int>)(valueB)).value), (CompareMethod)((int)checkType));
			}
			TraceRt.E0((326102734));
			goto IL_0040;
		}

		static CheckInt()
		{
			Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckInt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_237_default;
			__obf_state_237_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CompareMethod>())
				{
					goto __obf_state_237_5;
				}
				return;
			__obf_state_237_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckInt[]>())
				{
					goto __obf_state_237_0;
				}
				goto IL_0084;
			__obf_state_237_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckInt>())
				{
					goto __obf_state_237_2;
				}
				goto IL_0037;
			__obf_state_237_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckInt>)(new CheckIntFormatter()));
				goto IL_0037;
			__obf_state_237_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompareMethod>)(new UnmanagedFormatter<CompareMethod>()));
				return;
			__obf_state_237_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckInt[]>)(new ArrayFormatter<CheckInt>()));
					goto IL_0084;
				}
			IL_0084:
				goto __obf_state_237_1;
			IL_0037:
				goto __obf_state_237_3;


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
			int num = 40;
			CompareMethod compareMethod = default;
			byte b2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			BBParameter<int> bBParameter2 = default;
			BBParameter<int> bBParameter = default;
			byte b = default;
			CheckInt checkInt = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b2 != 4)
					{
						num = 2;
						break;
					}
					goto IL_0581;
				case 46:
					num = ((value != null) ? 29 : 3);
					break;
				case 1:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter2 = value.valueA;
					compareMethod = value.checkType;
					bBParameter = value.valueB;
					goto IL_05b3;
				case 39:
					return;
				case 10:
					if (value == null)
					{
						goto IL_069e;
					}
					goto IL_06c5;
				case 27:
					value.checkType = compareMethod;
					goto IL_00e5;
				case 34:
					value.valueB = bBParameter;
					goto IL_0343;
				case 24:
					if (5 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_0343;
				case 43:
					value.Invert = invert;
					goto IL_0150;
				case 19:
					value.valueA = bBParameter2;
					goto IL_035b;
				case 29:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter2 = value.valueA;
					compareMethod = value.checkType;
					bBParameter = value.valueB;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					goto IL_06c5;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 30;
						break;
					}
					goto IL_0581;
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckInt)), ((b)), ((b2)));
					goto IL_0343;
				case 26:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.valueA = bBParameter2;
					value.checkType = compareMethod;
					value.valueB = bBParameter;
					goto IL_0343;
				case 33:
					value.valueA = bBParameter2;
					goto IL_06b9;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_04ca;
				case 5:
					value.valueB = bBParameter;
					goto IL_0343;
				case 15:
					value = null;
					goto IL_0343;
				case 11:
					if (4 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_00e5;
				case 0:
					value.Invert = invert;
					goto IL_027a;
				case 13:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					bBParameter2 = null;
					compareMethod = (CompareMethod)(0);
					bBParameter = null;
					goto IL_05b3;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						break;
					}
					goto IL_0581;
				case 4:
					if (2 <= b2)
					{
						num = 43;
						break;
					}
					goto IL_0150;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					if (b2 != 3)
					{
						num = 14;
						break;
					}
					goto IL_0581;
				case 45:
					if (5 <= b2)
					{
						num = 34;
						break;
					}
					goto IL_0343;
				case 35:
					if (3 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_06b9;
				case 36:
					if (3 <= b2)
					{
						num = 19;
						break;
					}
					goto IL_035b;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_034f;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
						num = 8;
						break;
					}
					goto IL_0581;
				case 6:
					num = ((b2 <= b) ? 20 : 44);
					break;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 37;
						break;
					}
					goto IL_0581;
				case 17:
				{
					CheckInt? obj = value;
					if (obj == null)
					{
						checkInt = obj;
						num = 39;
					}
					else
					{
						checkInt = obj;
						num = 42;
					}
					break;
				}
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
						num = 31;
						break;
					}
					goto IL_0581;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					goto IL_069e;
				case 12:
					if ((1) <= b2)
					{
						num = 18;
						break;
					}
					goto IL_04ca;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 15;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 25;
					break;
				case 22:
					value = new CheckInt();
					num = (MemoryPackSerializer.release ? 7 : 12);
					break;
				case 23:
					if (2 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_027a;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					_ = 5;
					goto IL_0581;
				case 38:
					value.checkType = compareMethod;
					goto IL_04f2;
				case 41:
					if (4 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_04f2;
				case 7:
					if ((1) <= b2)
					{
						num = 32;
						break;
					}
					goto IL_034f;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					if (b2 != 3)
					{
						num = 28;
						break;
					}
					goto IL_0581;
				case 20:
					num = ((value != null) ? 1 : 13);
					break;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b2 != 5)
					{
					}
					goto IL_0581;
				case 25:
					b = (byte)num2;
					num = ((b2 != b) ? 6 : 46);
					break;
				case 42:
					{
						((Task)(checkInt)).OnAfterDeserialize();
						return;
					}
					IL_027a:
					num = 36;
					break;
					IL_04ca:
					num = 23;
					break;
					IL_04f2:
					num = 24;
					break;
					IL_06b9:
					num = 11;
					break;
					IL_035b:
					num = 41;
					break;
					IL_0150:
					num = 35;
					break;
					IL_0581:
					num = 10;
					break;
					IL_0343:
					num = 17;
					break;
					IL_034f:
					num = 4;
					break;
					IL_00e5:
					num = 45;
					break;
					IL_06c5:
					num = 26;
					break;
					IL_069e:
					num = 22;
					break;
					IL_05b3:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 16);
						break;
					}
					goto IL_0581;
				}
			}
		}
	}
}

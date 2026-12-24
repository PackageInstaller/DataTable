namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckBoolean : ConditionTask, IMemoryPackable<CheckBoolean>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckBooleanFormatter : MemoryPackFormatter<CheckBoolean>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckBoolean value)
			{
				CheckBoolean.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckBoolean value)
			{
				Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBoolean.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBoolean?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBParameter<bool> valueA;

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(1)]
		public BBParameter<bool> valueB = (BBParameter<bool>)((((byte)(1))) != 0);

		protected override string info => ZString.Concat((BBParameter<bool>)(valueA), (string)(" == "), (BBParameter<bool>)(valueB));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((BBParameter<bool>)(valueA)).value == ((BBParameter<bool>)(valueB)).value;
			}
			TraceRt.E0((64050241));
			goto IL_0037;
		}

		static CheckBoolean()
		{
			Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBoolean.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_233_default;
			__obf_state_233_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBoolean[]>)(new ArrayFormatter<CheckBoolean>()));
				return;
			__obf_state_233_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBoolean[]>())
				{
					goto __obf_state_233_1;
				}
				return;
			__obf_state_233_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBoolean>)(new CheckBooleanFormatter()));
				goto IL_003d;
			__obf_state_233_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBoolean>())
					{
						goto __obf_state_233_3;
					}
					goto IL_003d;
				}
			IL_003d:
				goto __obf_state_233_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckBoolean? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.valueA);
			writer.WritePackable(in value.valueB);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckBoolean? value)
		{
			int num = 36;
			bool isUserDisabled = default;
			bool invert = default;
			BBParameter<bool> bBParameter = default;
			BBParameter<bool> bBParameter2 = default;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			CheckBoolean checkBoolean = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<bool>>();
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<bool>>();
					goto IL_0249;
				case 19:
					value.Invert = invert;
					goto IL_00bf;
				case 0:
					num = ((value != null) ? 42 : 39);
					break;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckBoolean)), ((b2)), ((b)));
					goto IL_057a;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0126;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_04d8;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_04d8;
				case 16:
					b2 = (byte)num3;
					num = ((b == b2) ? 0 : 41);
					break;
				case 5:
					if (value == null)
					{
						goto IL_0249;
					}
					goto IL_029f;
				case 3:
					value.Invert = invert;
					goto IL_0209;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_0126;
				case 8:
					value = null;
					goto IL_057a;
				case 9:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					bBParameter = null;
					bBParameter2 = null;
					goto IL_01c3;
				case 24:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0141;
				case 7:
					num = ((value == null) ? 9 : 38);
					break;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter2)));
					_ = 4;
					goto IL_04d8;
				case 4:
				{
					CheckBoolean? obj = value;
					if (obj == null)
					{
						checkBoolean = obj;
						num = 32;
					}
					else
					{
						checkBoolean = obj;
						num = 31;
					}
					break;
				}
				case 42:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.valueA;
					bBParameter2 = value.valueB;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter2)));
					goto IL_029f;
				case 41:
					num = ((b <= b2) ? 7 : 12);
					break;
				case 2:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_057a;
				case 1:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_00bf;
				case 30:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_03c3;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 33;
						break;
					}
					goto IL_04d8;
				case 29:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_067a;
				case 35:
					value.valueA = bBParameter;
					goto IL_0141;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_04d8;
				case 34:
					value._isUserDisabled = isUserDisabled;
					goto IL_03c3;
				case 38:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.valueA;
					bBParameter2 = value.valueB;
					goto IL_01c3;
				case 17:
					value.valueB = bBParameter2;
					goto IL_057a;
				case 10:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0209;
				case 21:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.valueA = bBParameter;
					value.valueB = bBParameter2;
					goto IL_057a;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter2)));
					if (b != 4)
					{
					}
					goto IL_04d8;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_04d8;
				case 6:
					value.valueB = bBParameter2;
					goto IL_057a;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 40 : 29);
					}
					else
					{
						num = 8;
					}
					break;
				case 22:
					value.valueA = bBParameter;
					goto IL_0631;
				case 13:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0631;
				case 32:
					return;
				case 15:
					value = new CheckBoolean();
					num = ((!MemoryPackSerializer.release) ? 23 : 30);
					break;
				case 37:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_057a;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_04d8;
				case 40:
					num2 = 4;
					goto IL_067a;
				case 31:
					{
						((Task)(checkBoolean)).OnAfterDeserialize();
						return;
					}
					IL_00bf:
					num = 24;
					break;
					IL_0141:
					num = 37;
					break;
					IL_01c3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 28);
						break;
					}
					goto IL_04d8;
					IL_0126:
					num = 10;
					break;
					IL_0631:
					num = 2;
					break;
					IL_057a:
					num = 4;
					break;
					IL_0209:
					num = 13;
					break;
					IL_067a:
					num3 = num2;
					num = 16;
					break;
					IL_029f:
					num = 21;
					break;
					IL_03c3:
					num = 1;
					break;
					IL_0249:
					num = 15;
					break;
					IL_04d8:
					num = 5;
					break;
				}
			}
		}
	}
}

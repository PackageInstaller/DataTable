namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckString : ConditionTask, IMemoryPackable<CheckString>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckStringFormatter : MemoryPackFormatter<CheckString>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckString value)
			{
				CheckString.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckString value)
			{
				Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckString.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckString?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBParameter<string> valueA;

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(1)]
		public BBParameter<string> valueB;

		protected override string info => ZString.Concat((BBParameter<string>)(valueA), (string)(" == "), (BBParameter<string>)(valueB));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((BBParameter<string>)(valueA)).value == ((BBParameter<string>)(valueB)).value;
			}
			TraceRt.E0((40997952));
			goto IL_0021;
		}

		static CheckString()
		{
			Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckString.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckString[]>)(new ArrayFormatter<CheckString>()));
					return;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckString[]>())
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckString>)(new CheckStringFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckString>())
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckString? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.valueA);
			writer.WritePackable(in value.valueB);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckString? value)
		{
			int num = 24;
			bool invert = default;
			BBParameter<string> bBParameter = default;
			bool isUserDisabled = default;
			BBParameter<string> bBParameter2 = default;
			byte b = default;
			byte b2 = default;
			CheckString checkString = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					value.Invert = invert;
					goto IL_03ce;
				case 7:
					value.valueB = bBParameter;
					goto IL_011f;
				case 29:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter2 = value.valueA;
					bBParameter = value.valueB;
					goto IL_0263;
				case 5:
					num = ((b <= b2) ? 4 : 27);
					break;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_03da;
				case 41:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_01be;
				case 23:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_00cc;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_0625;
				case 25:
					value.valueA = bBParameter2;
					goto IL_01be;
				case 32:
					value.valueB = bBParameter;
					goto IL_011f;
				case 10:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_03ce;
				case 11:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_011f;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0625;
				case 22:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter2 = value.valueA;
					bBParameter = value.valueB;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
					goto IL_0137;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0625;
				case 17:
					if (value != null)
					{
						goto IL_0137;
					}
					goto IL_0631;
				case 30:
					value.valueA = bBParameter2;
					goto IL_00cc;
				case 14:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					bBParameter2 = null;
					bBParameter = null;
					goto IL_0263;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 13 : 16);
					}
					else
					{
						num = 26;
					}
					break;
				case 31:
					value._isUserDisabled = isUserDisabled;
					goto IL_0546;
				case 8:
					value = new CheckString();
					num = (MemoryPackSerializer.release ? 40 : 20);
					break;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_0625;
				case 42:
					return;
				case 26:
					value = null;
					goto IL_011f;
				case 37:
				{
					CheckString? obj = value;
					if (obj == null)
					{
						checkString = obj;
						num = 42;
					}
					else
					{
						checkString = obj;
						num = 0;
					}
					break;
				}
				case 16:
					num2 = 4;
					goto IL_0686;
				case 4:
					num = ((value == null) ? 14 : 29);
					break;
				case 34:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_011f;
				case 20:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0546;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckString)), ((b2)), ((b)));
					goto IL_011f;
				case 19:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0216;
				case 2:
					num = ((value == null) ? 35 : 22);
					break;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
					if (b != 4)
					{
					}
					goto IL_0625;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0625;
				case 21:
					b2 = (byte)num3;
					num = ((b != b2) ? 5 : 2);
					break;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<string>>();
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<string>>();
					goto IL_0631;
				case 18:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.valueA = bBParameter2;
					value.valueB = bBParameter;
					goto IL_011f;
				case 13:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0686;
				case 28:
					value.Invert = invert;
					goto IL_0216;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_03da;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_0625;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
					_ = 4;
					goto IL_0625;
				case 0:
					{
						((Task)(checkString)).OnAfterDeserialize();
						return;
					}
					IL_0137:
					num = 18;
					break;
					IL_0625:
					num = 17;
					break;
					IL_0216:
					num = 41;
					break;
					IL_0263:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 36 : 6);
						break;
					}
					goto IL_0625;
					IL_0686:
					num3 = num2;
					num = 21;
					break;
					IL_011f:
					num = 37;
					break;
					IL_00cc:
					num = 11;
					break;
					IL_0546:
					num = 10;
					break;
					IL_01be:
					num = 34;
					break;
					IL_03ce:
					num = 23;
					break;
					IL_03da:
					num = 19;
					break;
					IL_0631:
					num = 8;
					break;
				}
			}
		}
	}
}

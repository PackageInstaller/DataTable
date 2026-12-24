namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class StringContains : ConditionTask, IMemoryPackable<StringContains>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class StringContainsFormatter : MemoryPackFormatter<StringContains>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StringContains value)
			{
				StringContains.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StringContains value)
			{
				Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.StringContains.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.StringContains?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[RequiredField]
		[BlackboardOnly]
		[fsSerializeAs("targetString")]
		[MemoryPackOrder(0)]
		public BBParameter<string> targetString;

		[fsSerializeAs("checkString")]
		[MemoryPackOrder(1)]
		public BBParameter<string> checkString;

		protected override string info => ZString.Format((string)("{0} Contains {1}"), (BBParameter<string>)(targetString), (BBParameter<string>)(checkString));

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
				return ((BBParameter<string>)(targetString)).value.Contains(((BBParameter<string>)(checkString)).value);
			}
			TraceRt.E0((193714701));
			goto IL_0020;
		}

		static StringContains()
		{
			Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.StringContains.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.StringContains[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.StringContains>)(new StringContainsFormatter()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.StringContains[]>)(new ArrayFormatter<StringContains>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.StringContains>())
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StringContains? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.targetString);
			writer.WritePackable(in value.checkString);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StringContains? value)
		{
			int num = 9;
			bool isUserDisabled = default;
			bool invert = default;
			BBParameter<string> bBParameter = default;
			BBParameter<string> bBParameter2 = default;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			StringContains stringContains = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 24:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					bBParameter = null;
					bBParameter2 = null;
					goto IL_0546;
				case 13:
					b2 = (byte)num3;
					num = ((b == b2) ? 1 : 22);
					break;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_04ef;
				case 40:
					value.Invert = invert;
					goto IL_062c;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0230;
				case 25:
					value.targetString = bBParameter;
					goto IL_05af;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0357;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(StringContains)), ((b2)), ((b)));
					goto IL_027b;
				case 31:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.targetString;
					bBParameter2 = value.checkString;
					goto IL_0546;
				case 7:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.targetString = bBParameter;
					value.checkString = bBParameter2;
					goto IL_027b;
				case 29:
					return;
				case 1:
					num = ((value != null) ? 14 : 36);
					break;
				case 5:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_05af;
				case 11:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_00ff;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<string>>();
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<string>>();
					goto IL_0175;
				case 17:
					value.checkString = bBParameter2;
					goto IL_027b;
				case 16:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_027b;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 33 : 28);
					}
					else
					{
						num = 20;
					}
					break;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0357;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter2)));
					_ = 4;
					goto IL_0230;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter2)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0230;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 42;
						break;
					}
					goto IL_0230;
				case 22:
					num = ((b > b2) ? 41 : 34);
					break;
				case 6:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_027b;
				case 3:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_062c;
				case 2:
					if (value == null)
					{
						goto IL_0175;
					}
					goto IL_026b;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_0230;
				case 21:
					value.targetString = bBParameter;
					goto IL_00ff;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_0230;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_0230;
				case 4:
					value.Invert = invert;
					goto IL_0522;
				case 12:
					value.checkString = bBParameter2;
					goto IL_027b;
				case 33:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_069e;
				case 34:
					num = ((value != null) ? 31 : 24);
					break;
				case 15:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_04ef;
				case 20:
					value = null;
					goto IL_027b;
				case 18:
				{
					StringContains? obj = value;
					if (obj == null)
					{
						stringContains = obj;
						num = 29;
					}
					else
					{
						stringContains = obj;
						num = 8;
					}
					break;
				}
				case 28:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_069e;
				case 38:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0522;
				case 35:
					value = new StringContains();
					num = (MemoryPackSerializer.release ? 10 : 15);
					break;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0230;
				case 14:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.targetString;
					bBParameter2 = value.checkString;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter2)));
					goto IL_026b;
				case 8:
					{
						((Task)(stringContains)).OnAfterDeserialize();
						return;
					}
					IL_0175:
					num = 35;
					break;
					IL_04ef:
					num = 3;
					break;
					IL_00ff:
					num = 16;
					break;
					IL_0546:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 26 : 39);
						break;
					}
					goto IL_0230;
					IL_069e:
					num3 = num2;
					num = 13;
					break;
					IL_0522:
					num = 5;
					break;
					IL_0230:
					num = 2;
					break;
					IL_026b:
					num = 7;
					break;
					IL_027b:
					num = 18;
					break;
					IL_0357:
					num = 38;
					break;
					IL_05af:
					num = 6;
					break;
					IL_062c:
					num = 11;
					break;
				}
			}
		}
	}
}

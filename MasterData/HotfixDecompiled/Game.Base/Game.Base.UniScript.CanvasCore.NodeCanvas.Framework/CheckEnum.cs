namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckEnum : ConditionTask, IMemoryPackable<CheckEnum>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckEnumFormatter : MemoryPackFormatter<CheckEnum>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckEnum value)
			{
				CheckEnum.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckEnum value)
			{
				Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckEnum.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckEnum?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBObjectParameter valueA = new BBObjectParameter(typeof(Enum));

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(1)]
		public BBObjectParameter valueB = new BBObjectParameter(typeof(Enum));

		protected override string info => ZString.Concat((BBObjectParameter)(valueA), (string)(" == "), (BBObjectParameter)(valueB));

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
				return object.Equals(((BBObjectParameter)(valueA)).value, ((BBObjectParameter)(valueB)).value);
			}
			TraceRt.E0((363066128));
			goto IL_003a;
		}

		static CheckEnum()
		{
			Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckEnum.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_235_default;
			__obf_state_235_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckEnum>)(new CheckEnumFormatter()));
				goto IL_0063;
			__obf_state_235_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckEnum>())
				{
					goto __obf_state_235_0;
				}
				goto IL_0063;
			__obf_state_235_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckEnum[]>())
				{
					goto __obf_state_235_2;
				}
				return;
			__obf_state_235_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckEnum[]>)(new ArrayFormatter<CheckEnum>()));
					return;
				}
			IL_0063:
				goto __obf_state_235_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckEnum? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.valueA);
			writer.WritePackable(in value.valueB);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckEnum? value)
		{
			int num = 29;
			BBObjectParameter bBObjectParameter2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			byte b2 = default;
			BBObjectParameter bBObjectParameter = default;
			byte b = default;
			int num3 = default;
			CheckEnum checkEnum = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 22:
					value.valueA = bBObjectParameter2;
					goto IL_0353;
				case 12:
					num2 = 4;
					goto IL_067a;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_0600;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
						num = 20;
						break;
					}
					goto IL_0508;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
						num = 15;
						break;
					}
					goto IL_0508;
				case 1:
					value.valueB = bBObjectParameter;
					goto IL_01ca;
				case 4:
					value.Invert = invert;
					goto IL_03c5;
				case 8:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.valueA = bBObjectParameter2;
					value.valueB = bBObjectParameter;
					goto IL_01ca;
				case 7:
					value.Invert = invert;
					goto IL_03f1;
				case 16:
					value = new CheckEnum();
					num = ((!MemoryPackSerializer.release) ? 5 : 37);
					break;
				case 28:
					if (3 <= b2)
					{
						num = 22;
						break;
					}
					goto IL_0353;
				case 42:
					num2 = 4;
					goto IL_067a;
				case 11:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBObjectParameter2 = value.valueA;
					bBObjectParameter = value.valueB;
					goto IL_05f5;
				case 37:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 3;
						break;
					}
					goto IL_0142;
				case 38:
					num = ((b2 <= b) ? 41 : 30);
					break;
				case 13:
					if (2 <= b2)
					{
						num = 7;
						break;
					}
					goto IL_03f1;
				case 31:
					num = ((value != null) ? 6 : 10);
					break;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0508;
				case 25:
					b = (byte)num3;
					num = ((b2 == b) ? 31 : 38);
					break;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 35;
						break;
					}
					goto IL_0508;
				case 6:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBObjectParameter2 = value.valueA;
					bBObjectParameter = value.valueB;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					goto IL_0514;
				case 19:
					if (2 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_03c5;
				case 36:
					return;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_0142;
				case 41:
					num = ((value == null) ? 34 : 11);
					break;
				case 0:
					value = null;
					goto IL_01ca;
				case 18:
					if (4 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_01ca;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter2)));
					if (b2 != 3)
					{
						num = 14;
						break;
					}
					goto IL_0508;
				case 17:
					value.valueA = bBObjectParameter2;
					goto IL_018f;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 12 : 42);
					}
					else
					{
						num = 0;
					}
					break;
				case 27:
				{
					CheckEnum? obj = value;
					if (obj == null)
					{
						checkEnum = obj;
						num = 36;
					}
					else
					{
						checkEnum = obj;
						num = 21;
					}
					break;
				}
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBObjectParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					bBObjectParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					goto IL_035f;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 32;
						break;
					}
					goto IL_0508;
				case 5:
					if ((1) <= b2)
					{
						num = 24;
						break;
					}
					goto IL_0600;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter2)));
					if (b2 != 3)
					{
						num = 33;
						break;
					}
					goto IL_0508;
				case 39:
					if (3 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_018f;
				case 26:
					if (value == null)
					{
						goto IL_035f;
					}
					goto IL_0514;
				case 34:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bBObjectParameter2 = null;
					bBObjectParameter = null;
					goto IL_05f5;
				case 9:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 1;
						break;
					}
					goto IL_01ca;
				case 23:
					value.valueB = bBObjectParameter;
					goto IL_01ca;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckEnum)), ((b)), ((b2)));
					goto IL_01ca;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					_ = 4;
					goto IL_0508;
				case 21:
					{
						((Task)(checkEnum)).OnAfterDeserialize();
						return;
					}
					IL_0142:
					num = 13;
					break;
					IL_035f:
					num = 16;
					break;
					IL_05f5:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 2 : 40);
						break;
					}
					goto IL_0508;
					IL_0353:
					num = 9;
					break;
					IL_0508:
					num = 26;
					break;
					IL_018f:
					num = 18;
					break;
					IL_0600:
					num = 19;
					break;
					IL_067a:
					num3 = num2;
					num = 25;
					break;
					IL_0514:
					num = 8;
					break;
					IL_03f1:
					num = 39;
					break;
					IL_03c5:
					num = 28;
					break;
					IL_01ca:
					num = 27;
					break;
				}
			}
		}
	}
}

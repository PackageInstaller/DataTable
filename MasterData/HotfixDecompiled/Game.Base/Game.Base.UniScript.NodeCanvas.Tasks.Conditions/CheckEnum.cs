namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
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
				Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckEnum.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckEnum?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		public BBObjectParameter valueA = new BBObjectParameter(typeof(Enum));

		public BBObjectParameter valueB = new BBObjectParameter(typeof(Enum));

		protected override string info => ZString.Concat((BBObjectParameter)(valueA), (string)(" == "), (BBObjectParameter)(valueB));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return object.Equals(((BBObjectParameter)(valueA)).value, ((BBObjectParameter)(valueB)).value);
			}
			TraceRt.E0((271512495));
			goto IL_0018;
		}

		static CheckEnum()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckEnum.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_20_default;
			__obf_state_20_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckEnum>())
				{
					goto __obf_state_20_1;
				}
				goto IL_005b;
			__obf_state_20_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckEnum[]>())
				{
					goto __obf_state_20_3;
				}
				return;
			__obf_state_20_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckEnum[]>)(new ArrayFormatter<CheckEnum>()));
				return;
			__obf_state_20_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckEnum>)(new CheckEnumFormatter()));
					goto IL_005b;
				}
			IL_005b:
				goto __obf_state_20_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckEnum? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckEnum? value)
		{
			int num = 12;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			bool invert = default;
			CheckEnum checkEnum = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_00bf;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckEnum)), ((b)), ((b2)));
					goto IL_0101;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_02f0;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 11;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 25;
					break;
				case 14:
					if ((1) <= b2)
					{
						num = 1;
						break;
					}
					goto IL_02f0;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_03cc;
				case 7:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_0169;
				case 26:
					if (value != null)
					{
						goto IL_01eb;
					}
					goto IL_03cc;
				case 18:
					num = ((value == null) ? 7 : 2);
					break;
				case 6:
					value.Invert = invert;
					goto IL_0101;
				case 9:
				{
					CheckEnum? obj = value;
					if (obj == null)
					{
						checkEnum = obj;
						num = 0;
					}
					else
					{
						checkEnum = obj;
						num = 27;
					}
					break;
				}
				case 10:
					num = ((b2 <= b) ? 18 : 3);
					break;
				case 4:
					if (2 <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0101;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 8;
						break;
					}
					goto IL_0121;
				case 16:
					num = ((value == null) ? 5 : 13);
					break;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_0121;
				case 0:
					return;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 23;
						break;
					}
					goto IL_0121;
				case 11:
					value = null;
					goto IL_0101;
				case 15:
					if (2 <= b2)
					{
						num = 19;
						break;
					}
					goto IL_0101;
				case 2:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_0169;
				case 25:
					b = (byte)num2;
					num = ((b2 != b) ? 10 : 16);
					break;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
					}
					goto IL_0121;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 17;
						break;
					}
					goto IL_00bf;
				case 13:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_01eb;
				case 28:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0101;
				case 19:
					value.Invert = invert;
					goto IL_0101;
				case 22:
					value = new CheckEnum();
					num = ((!MemoryPackSerializer.release) ? 14 : 21);
					break;
				case 27:
					{
						((Task)(checkEnum)).OnAfterDeserialize();
						return;
					}
					IL_02f0:
					num = 15;
					break;
					IL_01eb:
					num = 28;
					break;
					IL_0169:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 24 : 20);
						break;
					}
					goto IL_0121;
					IL_00bf:
					num = 4;
					break;
					IL_0101:
					num = 9;
					break;
					IL_0121:
					num = 26;
					break;
					IL_03cc:
					num = 22;
					break;
				}
			}
		}
	}
}

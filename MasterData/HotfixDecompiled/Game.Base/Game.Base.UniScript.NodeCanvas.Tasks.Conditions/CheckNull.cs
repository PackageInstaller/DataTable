namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Check whether or not a variable is null", "")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckNull : ConditionTask, IMemoryPackable<CheckNull>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckNullFormatter : MemoryPackFormatter<CheckNull>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckNull value)
			{
				CheckNull.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckNull value)
			{
				Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckNull.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckNull?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		public BBParameter<object> variable;

		protected override string info => ZString.Concat((BBParameter<object>)(variable), (string)(" == null"));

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
				return ObjectUtils.AnyEquals((((BBParameter<object>)(variable)).value), (null));
			}
			TraceRt.E0((11718255));
			goto IL_0018;
		}

		static CheckNull()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckNull.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_23_default;
			__obf_state_23_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckNull>())
				{
					goto __obf_state_23_1;
				}
				goto IL_001e;
			__obf_state_23_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckNull>)(new CheckNullFormatter()));
				goto IL_001e;
			__obf_state_23_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckNull[]>)(new ArrayFormatter<CheckNull>()));
				return;
			__obf_state_23_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.CheckNull[]>())
					{
						goto __obf_state_23_3;
					}
					return;
				}
			IL_001e:
				goto __obf_state_23_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckNull? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckNull? value)
		{
			int num = 4;
			bool isUserDisabled = default;
			bool invert = default;
			byte b = default;
			CheckNull checkNull = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_014b;
				case 15:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0111;
				case 2:
					num = ((value == null) ? 15 : 6);
					break;
				case 14:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_025b;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_0340;
				case 26:
				{
					CheckNull? obj = value;
					if (obj == null)
					{
						checkNull = obj;
						num = 0;
					}
					else
					{
						checkNull = obj;
						num = 9;
					}
					break;
				}
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_0328;
				case 25:
					num = ((b > b2) ? 24 : 2);
					break;
				case 28:
					value.Invert = invert;
					goto IL_025b;
				case 5:
					b2 = (byte)num2;
					num = ((b != b2) ? 25 : 7);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 12;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 5;
					break;
				case 8:
					value.Invert = invert;
					goto IL_025b;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_0340;
				case 6:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_0111;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckNull)), ((b2)), ((b)));
					goto IL_025b;
				case 10:
					if (value == null)
					{
						goto IL_0132;
					}
					goto IL_0270;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0328;
				case 3:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_025b;
				case 11:
					value = new CheckNull();
					num = (MemoryPackSerializer.release ? 27 : 13);
					break;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
					}
					goto IL_0340;
				case 12:
					value = null;
					goto IL_025b;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_0340;
				case 0:
					return;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_0132;
				case 27:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_014b;
				case 7:
					num = ((value == null) ? 23 : 21);
					break;
				case 21:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_0270;
				case 17:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_025b;
				case 9:
					{
						((Task)(checkNull)).OnAfterDeserialize();
						return;
					}
					IL_025b:
					num = 26;
					break;
					IL_0328:
					num = 14;
					break;
					IL_0270:
					num = 17;
					break;
					IL_0132:
					num = 11;
					break;
					IL_014b:
					num = 3;
					break;
					IL_0111:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 20);
						break;
					}
					goto IL_0340;
					IL_0340:
					num = 10;
					break;
				}
			}
		}
	}
}

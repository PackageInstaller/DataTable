namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[DoNotList]
	[Game.Base.UniScript.CanvasCore.Design.Description("Please resolve the MissingCondition issue by either replacing the condition, importing the missing condition type, or refactoring the type in GraphRefactor.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class MissingCondition : ConditionTask, IMissingRecoverable, IMemoryPackable<MissingCondition>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MissingConditionFormatter : MemoryPackFormatter<MissingCondition>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingCondition value)
			{
				MissingCondition.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MissingCondition value)
			{
				MissingCondition.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MissingCondition?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_missingType")]
		[MemoryPackOrder(0)]
		private long _missingType;

		[fsSerializeAs("_missingTypeName")]
		[MemoryPackOrder(1)]
		private string _missingTypeName;

		[fsSerializeAs("_recoveryState")]
		[MemoryPackOrder(2)]
		private string _recoveryState;

		long IMissingRecoverable.missingType
		{
			get
			{
				return _missingType;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_0023;
				IL_0023:
				num = 3;
				goto IL_000b;
				IL_000b:
				long num2 = default;
				MissingCondition missingCondition = default;
				while (true)
				{
					MissingCondition missingCondition2;
					long num3;
					switch (num)
					{
					case 3:
						missingCondition2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							missingCondition = missingCondition2;
							num = 0;
							continue;
						}
						goto IL_00a1;
					case 0:
						missingCondition2 = missingCondition;
						num3 = TraceRt.WL((num2), (211631359));
						goto IL_00a1;
					case 1:
						{
							missingCondition._missingType = num2;
							return;
						}
						IL_00a1:
						num2 = num3;
						missingCondition = missingCondition2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((ExprUtility.Multiply((1574870559), (1489917643))), ((int)(value ^ ExprUtility.ShiftRight((value), (32)))));
				goto IL_0023;
			}
		}

		string IMissingRecoverable.missingTypeName
		{
			get
			{
				return _missingTypeName;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 2;
				goto IL_0008;
				IL_0008:
				object obj = default;
				MissingCondition missingCondition = default;
				while (true)
				{
					MissingCondition missingCondition2;
					object obj2;
					switch (num)
					{
					case 2:
						missingCondition2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingCondition = missingCondition2;
							num = 3;
							continue;
						}
						goto IL_0080;
					case 3:
						missingCondition2 = missingCondition;
						obj2 = obj;
						TraceRt.WO((obj2), (19757982));
						goto IL_0080;
					case 0:
						{
							missingCondition._missingTypeName = (string)obj;
							return;
						}
						IL_0080:
						obj = obj2;
						missingCondition = missingCondition2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((288579564));
				goto IL_0040;
			}
		}

		string IMissingRecoverable.recoveryState
		{
			get
			{
				return _recoveryState;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				MissingCondition missingCondition = default;
				object obj = default;
				while (true)
				{
					MissingCondition missingCondition2;
					object obj2;
					switch (num)
					{
					case 0:
						missingCondition2 = missingCondition;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Multiply((2063469539), (-351900736))));
						goto IL_008c;
					case 3:
						missingCondition2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingCondition = missingCondition2;
							num = 0;
							continue;
						}
						goto IL_008c;
					case 1:
						{
							missingCondition._recoveryState = (string)obj;
							return;
						}
						IL_008c:
						obj = obj2;
						missingCondition = missingCondition2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((138224117));
				goto IL_0020;
			}
		}

		protected override string info => ((string)(ReflectionTools.FriendlyTypeName((string)(_missingType.ToString())))).FormatError();

		static MissingCondition()
		{
			MissingCondition.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_251_default;
			__obf_state_251_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingCondition[]>)(new ArrayFormatter<MissingCondition>()));
				return;
			__obf_state_251_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingCondition>())
				{
					goto __obf_state_251_3;
				}
				goto IL_002f;
			__obf_state_251_0:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingCondition[]>())
				{
					goto __obf_state_251_1;
				}
				return;
			__obf_state_251_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingCondition>)(new MissingConditionFormatter()));
					goto IL_002f;
				}
			IL_002f:
				goto __obf_state_251_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingCondition? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value._missingType);
			writer.WriteString(value._missingTypeName);
			writer.WriteString(value._recoveryState);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MissingCondition? value)
		{
			int num = 43;
			bool isUserDisabled = default;
			byte b = default;
			bool invert = default;
			long missingType = default;
			string missingTypeName = default;
			string recoveryState = default;
			MissingCondition missingCondition = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_0680;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, long>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)), out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_048d;
				case 25:
					if (value == null)
					{
						goto IL_048d;
					}
					goto IL_06a5;
				case 45:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 29;
						break;
					}
					goto IL_0680;
				case 20:
					value._missingTypeName = missingTypeName;
					goto IL_0409;
				case 34:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05b4;
				case 1:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_01b5;
				case 27:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_06a5;
				case 15:
					return;
				case 33:
					value._recoveryState = recoveryState;
					goto IL_01b5;
				case 14:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value._missingType = missingType;
					value._missingTypeName = missingTypeName;
					value._recoveryState = recoveryState;
					goto IL_01b5;
				case 41:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					missingType = ExprUtility.Multiply((-1691519837), (0));
					missingTypeName = null;
					recoveryState = null;
					goto IL_027e;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_0680;
				case 36:
				{
					MissingCondition? obj = value;
					if (obj == null)
					{
						missingCondition = obj;
						num = 15;
					}
					else
					{
						missingCondition = obj;
						num = 37;
					}
					break;
				}
				case 39:
					b2 = (byte)num2;
					num = ((b == b2) ? 40 : 35);
					break;
				case 24:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0409;
				case 31:
					value.Invert = invert;
					goto IL_04e8;
				case 11:
					value = null;
					goto IL_01b5;
				case 8:
					value._missingType = missingType;
					goto IL_065a;
				case 19:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_06f9;
				case 40:
					num = ((value != null) ? 27 : 17);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 39;
					}
					else
					{
						num = 11;
					}
					break;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_0297;
				case 4:
					value = new MissingCondition();
					num = ((!MemoryPackSerializer.release) ? 6 : 18);
					break;
				case 44:
					value._isUserDisabled = isUserDisabled;
					goto IL_0553;
				case 35:
					num = ((b <= b2) ? 3 : 23);
					break;
				case 46:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_065a;
				case 28:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_037e;
				case 38:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_01b5;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_0680;
				case 29:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 5;
					goto IL_0680;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0680;
				case 6:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0297;
				case 0:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0680;
				case 26:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
					}
					goto IL_0680;
				case 18:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0553;
				case 3:
					num = ((value == null) ? 41 : 22);
					break;
				case 22:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					goto IL_027e;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0680;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0680;
				case 12:
					value.Invert = invert;
					goto IL_05b4;
				case 9:
					value._missingType = missingType;
					goto IL_06f9;
				case 16:
					value._recoveryState = recoveryState;
					goto IL_01b5;
				case 42:
					value._missingTypeName = missingTypeName;
					goto IL_037e;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MissingCondition)), ((b2)), ((b)));
					goto IL_01b5;
				case 13:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_04e8;
				case 37:
					{
						((Task)(missingCondition)).OnAfterDeserialize();
						return;
					}
					IL_04e8:
					num = 19;
					break;
					IL_05b4:
					num = 46;
					break;
					IL_0409:
					num = 1;
					break;
					IL_037e:
					num = 38;
					break;
					IL_0680:
					num = 25;
					break;
					IL_027e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 30);
						break;
					}
					goto IL_0680;
					IL_0553:
					num = 13;
					break;
					IL_06a5:
					num = 14;
					break;
					IL_0297:
					num = 34;
					break;
					IL_048d:
					num = 4;
					break;
					IL_01b5:
					num = 36;
					break;
					IL_06f9:
					num = 24;
					break;
					IL_065a:
					num = 28;
					break;
				}
			}
		}
	}
}

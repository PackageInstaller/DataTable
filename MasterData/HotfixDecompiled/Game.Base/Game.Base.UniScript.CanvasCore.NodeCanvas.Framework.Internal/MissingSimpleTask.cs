namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[DoNotList]
	[Game.Base.UniScript.CanvasCore.Design.Description("Please resolve the MissingSimpleTask issue by either replacing the action, importing the missing action type, or refactoring the type in GraphRefactor.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class MissingSimpleTask : SimpleTask, IMissingRecoverable, IMemoryPackable<MissingSimpleTask>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MissingSimpleTaskFormatter : MemoryPackFormatter<MissingSimpleTask>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingSimpleTask value)
			{
				MissingSimpleTask.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MissingSimpleTask value)
			{
				MissingSimpleTask.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MissingSimpleTask?*)((UIntPtr)Unsafe.AsPointer(ref value)));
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
				MissingSimpleTask missingSimpleTask = default;
				while (true)
				{
					MissingSimpleTask missingSimpleTask2;
					long num3;
					switch (num)
					{
					case 3:
						missingSimpleTask2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							missingSimpleTask = missingSimpleTask2;
							num = 0;
							continue;
						}
						goto IL_00a1;
					case 0:
						missingSimpleTask2 = missingSimpleTask;
						num3 = TraceRt.WL((num2), (ExprUtility.Add((-1997029413), (-1762621571))));
						goto IL_00a1;
					case 1:
						{
							missingSimpleTask._missingType = num2;
							return;
						}
						IL_00a1:
						num2 = num3;
						missingSimpleTask = missingSimpleTask2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((478725923), ((int)(value ^ ExprUtility.ShiftRight((value), (32)))));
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
					num = 2;
					goto IL_0008;
				}
				goto IL_0077;
				IL_0077:
				num = 0;
				goto IL_0008;
				IL_0008:
				MissingSimpleTask missingSimpleTask = default;
				object obj = default;
				while (true)
				{
					MissingSimpleTask missingSimpleTask2;
					object obj2;
					switch (num)
					{
					case 3:
						missingSimpleTask2 = missingSimpleTask;
						obj2 = obj;
						TraceRt.WO((obj2), (49077216 ^ 0x14F9A847));
						goto IL_008c;
					case 0:
						missingSimpleTask2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingSimpleTask = missingSimpleTask2;
							num = 3;
							continue;
						}
						goto IL_008c;
					case 1:
						{
							missingSimpleTask._missingTypeName = (string)obj;
							return;
						}
						IL_008c:
						obj = obj2;
						missingSimpleTask = missingSimpleTask2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((990709605), (849808791))));
				goto IL_0077;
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
					num = 0;
					goto IL_0008;
				}
				goto IL_005c;
				IL_005c:
				num = 3;
				goto IL_0008;
				IL_0008:
				MissingSimpleTask missingSimpleTask = default;
				object obj = default;
				while (true)
				{
					MissingSimpleTask missingSimpleTask2;
					object obj2;
					switch (num)
					{
					case 2:
						missingSimpleTask2 = missingSimpleTask;
						obj2 = obj;
						TraceRt.WO((obj2), (10238021));
						goto IL_007a;
					case 3:
						missingSimpleTask2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingSimpleTask = missingSimpleTask2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 1:
						{
							missingSimpleTask._recoveryState = (string)obj;
							return;
						}
						IL_007a:
						obj = obj2;
						missingSimpleTask = missingSimpleTask2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((530129023));
				goto IL_005c;
			}
		}

		protected override string info => ((string)(ReflectionTools.FriendlyTypeName((string)(_missingType.ToString())))).FormatError();

		static MissingSimpleTask()
		{
			MissingSimpleTask.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_252_default;
			__obf_state_252_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingSimpleTask[]>)(new ArrayFormatter<MissingSimpleTask>()));
				return;
			__obf_state_252_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingSimpleTask>)(new MissingSimpleTaskFormatter()));
				goto IL_0040;
			__obf_state_252_2:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingSimpleTask[]>())
				{
					goto __obf_state_252_1;
				}
				return;
			__obf_state_252_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<MissingSimpleTask>())
					{
						goto __obf_state_252_3;
					}
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_252_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingSimpleTask? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value._missingType);
			writer.WriteString(value._missingTypeName);
			writer.WriteString(value._recoveryState);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MissingSimpleTask? value)
		{
			int num = 23;
			byte b = default;
			bool isUserDisabled = default;
			long missingType = default;
			string missingTypeName = default;
			string recoveryState = default;
			byte b2 = default;
			int num3 = default;
			MissingSimpleTask missingSimpleTask = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 26:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_065c;
				case 41:
					num2 = 4;
					goto IL_0678;
				case 31:
					isUserDisabled = value._isUserDisabled;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_00bf;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_03c4;
				case 32:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0267;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_047e;
				case 25:
					value._missingTypeName = missingTypeName;
					goto IL_03e1;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MissingSimpleTask)), ((b2)), ((b)));
					goto IL_0267;
				case 24:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_03c4;
				case 37:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_047e;
				case 15:
					value._missingType = missingType;
					goto IL_065c;
				case 29:
					num = ((value != null) ? 22 : 0);
					break;
				case 34:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_039f;
				case 8:
					num2 = 4;
					goto IL_0678;
				case 19:
					value._recoveryState = recoveryState;
					goto IL_0267;
				case 18:
					value._missingTypeName = missingTypeName;
					goto IL_04af;
				case 27:
					value = new MissingSimpleTask();
					num = (MemoryPackSerializer.release ? 36 : 24);
					break;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_02a4;
				case 42:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0267;
				case 0:
					isUserDisabled = (byte)(0) != 0;
					missingType = 0;
					missingTypeName = null;
					recoveryState = null;
					goto IL_05e1;
				case 21:
					return;
				case 35:
					b2 = (byte)num3;
					num = ((b != b2) ? 40 : 30);
					break;
				case 9:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_03e1;
				case 6:
					if (value != null)
					{
						goto IL_00bf;
					}
					goto IL_01f7;
				case 33:
				{
					MissingSimpleTask? obj = value;
					if (obj == null)
					{
						missingSimpleTask = obj;
						num = 21;
					}
					else
					{
						missingSimpleTask = obj;
						num = 4;
					}
					break;
				}
				case 16:
					value._recoveryState = recoveryState;
					goto IL_0267;
				case 22:
					isUserDisabled = value._isUserDisabled;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					goto IL_05e1;
				case 14:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_047e;
				case 36:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_02a4;
				case 1:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_047e;
				case 39:
					value._isUserDisabled = isUserDisabled;
					value._missingType = missingType;
					value._missingTypeName = missingTypeName;
					value._recoveryState = recoveryState;
					goto IL_0267;
				case 20:
					value._missingType = missingType;
					goto IL_039f;
				case 28:
					value = null;
					goto IL_0267;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_047e;
				case 7:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 4;
					goto IL_047e;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_047e;
				case 40:
					num = ((b <= b2) ? 29 : 2);
					break;
				case 30:
					num = ((value == null) ? 10 : 31);
					break;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, long>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_01f7;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_047e;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 8 : 41);
					}
					else
					{
						num = 28;
					}
					break;
				case 13:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_04af;
				case 4:
					{
						((Task)(missingSimpleTask)).OnAfterDeserialize();
						return;
					}
					IL_03c4:
					num = 26;
					break;
					IL_04af:
					num = 42;
					break;
					IL_039f:
					num = 13;
					break;
					IL_00bf:
					num = 39;
					break;
					IL_0678:
					num3 = num2;
					num = 35;
					break;
					IL_01f7:
					num = 27;
					break;
					IL_03e1:
					num = 32;
					break;
					IL_05e1:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 12);
						break;
					}
					goto IL_047e;
					IL_047e:
					num = 6;
					break;
					IL_065c:
					num = 9;
					break;
					IL_0267:
					num = 33;
					break;
					IL_02a4:
					num = 34;
					break;
				}
			}
		}
	}
}

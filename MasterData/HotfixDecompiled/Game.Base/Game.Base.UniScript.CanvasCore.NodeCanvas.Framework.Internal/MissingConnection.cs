namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[DoNotList]
	[Game.Base.UniScript.CanvasCore.Design.Description("Please resolve the MissingConnection issue by either replacing the connection, importing the missing connection type, or refactoring the type in GraphRefactor.", "")]
	[MemoryPackable(GenerateType.Object)]
	public sealed class MissingConnection : Connection, IMissingRecoverable, IMemoryPackable<MissingConnection>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MissingConnectionFormatter : MemoryPackFormatter<MissingConnection>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingConnection value)
			{
				MissingConnection.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MissingConnection value)
			{
				MissingConnection.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MissingConnection?*)((UIntPtr)Unsafe.AsPointer(ref value)));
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
					num = 3;
					goto IL_0008;
				}
				goto IL_0052;
				IL_0052:
				num = 0;
				goto IL_0008;
				IL_0008:
				long num2 = default;
				MissingConnection missingConnection = default;
				while (true)
				{
					MissingConnection missingConnection2;
					long num3;
					switch (num)
					{
					case 0:
						missingConnection2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							missingConnection = missingConnection2;
							num = 1;
							continue;
						}
						goto IL_0083;
					case 1:
						missingConnection2 = missingConnection;
						num3 = TraceRt.WL((num2), (198307466));
						goto IL_0083;
					case 2:
						{
							missingConnection._missingType = num2;
							return;
						}
						IL_0083:
						num2 = num3;
						missingConnection = missingConnection2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((98871924), ((int)(value ^ (value >> 32))));
				goto IL_0052;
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
				goto IL_0046;
				IL_0046:
				num = 3;
				goto IL_0008;
				IL_0008:
				MissingConnection missingConnection = default;
				object obj = default;
				while (true)
				{
					MissingConnection missingConnection2;
					object obj2;
					switch (num)
					{
					case 0:
						missingConnection2 = missingConnection;
						obj2 = obj;
						TraceRt.WO((obj2), (362503695));
						goto IL_007a;
					case 3:
						missingConnection2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingConnection = missingConnection2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 1:
						{
							missingConnection._missingTypeName = (string)obj;
							return;
						}
						IL_007a:
						obj = obj2;
						missingConnection = missingConnection2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((283602735));
				goto IL_0046;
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
					num = 3;
					goto IL_0008;
				}
				goto IL_0066;
				IL_0066:
				num = 2;
				goto IL_0008;
				IL_0008:
				MissingConnection missingConnection = default;
				object obj = default;
				while (true)
				{
					MissingConnection missingConnection2;
					object obj2;
					switch (num)
					{
					case 0:
						missingConnection2 = missingConnection;
						obj2 = obj;
						TraceRt.WO((obj2), (200707641));
						goto IL_0080;
					case 2:
						missingConnection2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingConnection = missingConnection2;
							num = 0;
							continue;
						}
						goto IL_0080;
					case 1:
						{
							missingConnection._recoveryState = (string)obj;
							return;
						}
						IL_0080:
						obj = obj2;
						missingConnection = missingConnection2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((0x4EC7419 ^ 40368511));
				goto IL_0066;
			}
		}

		static MissingConnection()
		{
			MissingConnection.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_248_default;
			__obf_state_248_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingConnection>())
				{
					goto __obf_state_248_0;
				}
				goto IL_002c;
			__obf_state_248_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingConnection[]>)(new ArrayFormatter<MissingConnection>()));
				return;
			__obf_state_248_1:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingConnection[]>())
				{
					goto __obf_state_248_2;
				}
				return;
			__obf_state_248_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingConnection>)(new MissingConnectionFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_248_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingConnection? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			MissingConnection? obj = value;
			if (obj != null)
			{
				((Connection)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.sourceNodeID, in value._missingType);
			writer.WriteString(value._missingTypeName);
			writer.WriteString(value._recoveryState);
			writer.WriteUnmanaged(in value.targetNodeID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MissingConnection? value)
		{
			int num = 21;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			long missingType = default;
			int num2 = default;
			string missingTypeName = default;
			string recoveryState = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_04eb;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MissingConnection)), ((b2)), ((b)));
					return;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_06f2;
				case 30:
					num = ((value != null) ? 42 : 41);
					break;
				case 25:
					num = ((value == null) ? 4 : 15);
					break;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_06f2;
				case 10:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_03d1;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, long>(out *(int*)((UIntPtr)(&num4)), out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_05f9;
				case 15:
					num4 = value.sourceNodeID;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					num2 = value.targetNodeID;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_04df;
				case 1:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 23:
					value._missingType = missingType;
					goto IL_021a;
				case 8:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_06f2;
				case 27:
					value = null;
					return;
				case 43:
					if (value != null)
					{
						goto IL_04df;
					}
					goto IL_05f9;
				case 17:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_070e;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_06f2;
				case 16:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_03ac;
				case 33:
					value.sourceNodeID = num4;
					goto IL_019b;
				case 22:
					b2 = (byte)num3;
					num = ((b == b2) ? 25 : 39);
					break;
				case 14:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 24;
						break;
					}
					goto IL_06f2;
				case 39:
					num = ((b <= b2) ? 30 : 29);
					break;
				case 0:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_019b;
				case 41:
					num4 = 0;
					missingType = ExprUtility.Multiply((-1691519837), (0));
					missingTypeName = null;
					recoveryState = null;
					num2 = 0;
					goto IL_06bc;
				case 34:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_06f2;
				case 36:
					value._missingType = missingType;
					goto IL_04eb;
				case 20:
					value._recoveryState = recoveryState;
					goto IL_03d1;
				case 11:
					value = new MissingConnection();
					num = (MemoryPackSerializer.release ? 35 : 0);
					break;
				case 9:
					value.sourceNodeID = num4;
					goto IL_00cf;
				case 19:
					value.targetNodeID = num2;
					return;
				case 32:
					value.sourceNodeID = num4;
					value._missingType = missingType;
					value._missingTypeName = missingTypeName;
					value._recoveryState = recoveryState;
					value.targetNodeID = num2;
					return;
				case 7:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_04d3;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_06f2;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 5)
					{
					}
					goto IL_06f2;
				case 42:
					num4 = value.sourceNodeID;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					num2 = value.targetNodeID;
					goto IL_06bc;
				case 35:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_00cf;
				case 6:
					value._recoveryState = recoveryState;
					goto IL_070e;
				case 2:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					value.targetNodeID = num2;
					return;
				case 40:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_06f2;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 22;
					}
					else
					{
						num = 27;
					}
					break;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 5;
					goto IL_06f2;
				case 18:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_021a;
				case 5:
					value._missingTypeName = missingTypeName;
					goto IL_03ac;
				case 37:
					{
						value._missingTypeName = missingTypeName;
						goto IL_04d3;
					}
					IL_03ac:
					num = 10;
					break;
					IL_04eb:
					num = 16;
					break;
					IL_06f2:
					num = 43;
					break;
					IL_070e:
					num = 2;
					break;
					IL_04d3:
					num = 17;
					break;
					IL_00cf:
					num = 28;
					break;
					IL_021a:
					num = 7;
					break;
					IL_06bc:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 12 : 13);
						break;
					}
					goto IL_06f2;
					IL_04df:
					num = 32;
					break;
					IL_05f9:
					num = 11;
					break;
					IL_03d1:
					num = 1;
					break;
					IL_019b:
					num = 18;
					break;
				}
			}
		}
	}
}

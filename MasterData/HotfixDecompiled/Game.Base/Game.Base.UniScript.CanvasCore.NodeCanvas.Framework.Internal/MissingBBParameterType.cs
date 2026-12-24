namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[MemoryPackable(GenerateType.Object)]
	public class MissingBBParameterType : BBParameter<object>, IMissingRecoverable, IMemoryPackable<MissingBBParameterType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MissingBBParameterTypeFormatter : MemoryPackFormatter<MissingBBParameterType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingBBParameterType value)
			{
				MissingBBParameterType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MissingBBParameterType value)
			{
				MissingBBParameterType.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MissingBBParameterType?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_missingType")]
		[MemoryPackOrder(0)]
		private long _missingType;

		[fsSerializeAs("_missingTypeName")]
		[MemoryPackOrder(1)]
		private string _missingTypeName;

		[MemoryPackOrder(2)]
		[fsSerializeAs("_recoveryState")]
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
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				MissingBBParameterType missingBBParameterType = default;
				long num2 = default;
				while (true)
				{
					MissingBBParameterType missingBBParameterType2;
					long num3;
					switch (num)
					{
					case 0:
						missingBBParameterType2 = missingBBParameterType;
						num3 = TraceRt.WL((num2), (ExprUtility.Xor((-217655135), (-111463313))));
						goto IL_00a7;
					case 1:
						missingBBParameterType2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							missingBBParameterType = missingBBParameterType2;
							num = 0;
							continue;
						}
						goto IL_00a7;
					case 3:
						{
							missingBBParameterType._missingType = num2;
							return;
						}
						IL_00a7:
						num2 = num3;
						missingBBParameterType = missingBBParameterType2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((532973591), ((int)ExprUtility.Xor((value), (ExprUtility.ShiftRight((value), (32))))));
				goto IL_0029;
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
					num = 3;
					goto IL_0008;
				}
				goto IL_0057;
				IL_0057:
				num = 2;
				goto IL_0008;
				IL_0008:
				MissingBBParameterType missingBBParameterType = default;
				object obj = default;
				while (true)
				{
					MissingBBParameterType missingBBParameterType2;
					object obj2;
					switch (num)
					{
					case 0:
						missingBBParameterType2 = missingBBParameterType;
						obj2 = obj;
						TraceRt.WO((obj2), (81975223));
						goto IL_007a;
					case 2:
						missingBBParameterType2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingBBParameterType = missingBBParameterType2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 1:
						{
							missingBBParameterType._missingTypeName = (string)obj;
							return;
						}
						IL_007a:
						obj = obj2;
						missingBBParameterType = missingBBParameterType2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((254633310));
				goto IL_0057;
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
				goto IL_0020;
				IL_0020:
				num = 1;
				goto IL_0008;
				IL_0008:
				MissingBBParameterType missingBBParameterType = default;
				object obj = default;
				while (true)
				{
					MissingBBParameterType missingBBParameterType2;
					object obj2;
					switch (num)
					{
					case 2:
						missingBBParameterType2 = missingBBParameterType;
						obj2 = obj;
						TraceRt.WO((obj2), (172770335));
						goto IL_007a;
					case 1:
						missingBBParameterType2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingBBParameterType = missingBBParameterType2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 3:
						{
							missingBBParameterType._recoveryState = (string)obj;
							return;
						}
						IL_007a:
						obj = obj2;
						missingBBParameterType = missingBBParameterType2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((184815379));
				goto IL_0020;
			}
		}

		static MissingBBParameterType()
		{
			MissingBBParameterType.RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_255_default;
			__obf_state_255_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingBBParameterType[]>)(new ArrayFormatter<MissingBBParameterType>()));
				return;
			__obf_state_255_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingBBParameterType>())
				{
					goto __obf_state_255_1;
				}
				goto IL_002f;
			__obf_state_255_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingBBParameterType>)(new MissingBBParameterTypeFormatter()));
				goto IL_002f;
			__obf_state_255_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<MissingBBParameterType[]>())
					{
						goto __obf_state_255_3;
					}
					return;
				}
			IL_002f:
				goto __obf_state_255_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingBBParameterType? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			MissingBBParameterType? obj = value;
			if (obj != null)
			{
				((BBParameter)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._name);
			writer.WriteString(value._targetVariableID);
			writer.WriteUnmanaged(in value._missingType);
			writer.WriteString(value._missingTypeName);
			writer.WriteString(value._recoveryState);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MissingBBParameterType? value)
		{
			int num = 24;
			long missingType = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			MissingBBParameterType missingBBParameterType = default;
			string text = default;
			string text2 = default;
			string missingTypeName = default;
			string recoveryState = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					text = null;
					text2 = null;
					missingType = 0;
					missingTypeName = null;
					recoveryState = null;
					goto IL_058e;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_062b;
				case 12:
					value._missingTypeName = missingTypeName;
					goto IL_02e1;
				case 21:
					b2 = (byte)num2;
					num = ((b != b2) ? 30 : 42);
					break;
				case 33:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 25;
						break;
					}
					goto IL_062b;
				case 19:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 5;
					goto IL_062b;
				case 26:
					value._missingType = missingType;
					goto IL_0244;
				case 42:
					num = ((value == null) ? 8 : 22);
					break;
				case 45:
					return;
				case 25:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
					}
					goto IL_062b;
				case 3:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_01a5;
				case 7:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_036d;
				case 20:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_062b;
				case 4:
					value._targetVariableID = text2;
					goto IL_0438;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 5 : 5);
						num = 21;
					}
					else
					{
						num = 1;
					}
					break;
				case 28:
					value._missingTypeName = missingTypeName;
					goto IL_036d;
				case 38:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 19;
						break;
					}
					goto IL_062b;
				case 31:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0244;
				case 16:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_062b;
				case 35:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0582;
				case 23:
					value._name = text;
					goto IL_061f;
				case 11:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_020b;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_062b;
				case 2:
					num = ((value == null) ? 36 : 13);
					break;
				case 43:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_050b;
				case 37:
					value._recoveryState = recoveryState;
					goto IL_050b;
				case 29:
					value._missingType = missingType;
					goto IL_01a5;
				case 17:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_061f;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MissingBBParameterType)), ((b2)), ((b)));
					goto IL_050b;
				case 9:
					if (value == null)
					{
						goto IL_039e;
					}
					goto IL_03b7;
				case 32:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_050b;
				case 15:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_02e1;
				case 34:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_062b;
				case 1:
					value = null;
					goto IL_050b;
				case 0:
					value = new MissingBBParameterType();
					num = (MemoryPackSerializer.release ? 35 : 17);
					break;
				case 13:
					text = value._name;
					text2 = value._targetVariableID;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					goto IL_058e;
				case 18:
					value._name = text;
					value._targetVariableID = text2;
					value._missingType = missingType;
					value._missingTypeName = missingTypeName;
					value._recoveryState = recoveryState;
					goto IL_050b;
				case 44:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_062b;
				case 30:
					num = ((b > b2) ? 5 : 2);
					break;
				case 10:
				{
					MissingBBParameterType? obj = value;
					if (obj == null)
					{
						missingBBParameterType = obj;
						num = 45;
					}
					else
					{
						missingBBParameterType = obj;
						num = 46;
					}
					break;
				}
				case 41:
					value._targetVariableID = text2;
					goto IL_020b;
				case 22:
					text = value._name;
					text2 = value._targetVariableID;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_03b7;
				case 8:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_039e;
				case 14:
					value._recoveryState = recoveryState;
					goto IL_050b;
				case 40:
					value._name = text;
					goto IL_0582;
				case 6:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0438;
				case 46:
					{
						((BBParameter)(missingBBParameterType)).OnAfterDeserialize();
						return;
					}
					IL_0244:
					num = 7;
					break;
					IL_062b:
					num = 9;
					break;
					IL_0438:
					num = 3;
					break;
					IL_03b7:
					num = 18;
					break;
					IL_039e:
					num = 0;
					break;
					IL_058e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 44 : 16);
						break;
					}
					goto IL_062b;
					IL_036d:
					num = 43;
					break;
					IL_050b:
					num = 10;
					break;
					IL_01a5:
					num = 15;
					break;
					IL_020b:
					num = 31;
					break;
					IL_061f:
					num = 11;
					break;
					IL_0582:
					num = 6;
					break;
					IL_02e1:
					num = 32;
					break;
				}
			}
		}
	}
}

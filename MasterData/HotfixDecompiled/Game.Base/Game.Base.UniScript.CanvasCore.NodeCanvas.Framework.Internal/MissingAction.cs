namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[DoNotList]
	[Game.Base.UniScript.CanvasCore.Design.Description("Please resolve the MissingAction issue by either replacing the action, importing the missing action type, or refactoring the type in GraphRefactor.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class MissingAction : ActionTask, IMissingRecoverable, IMemoryPackable<MissingAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MissingActionFormatter : MemoryPackFormatter<MissingAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingAction value)
			{
				MissingAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MissingAction value)
			{
				MissingAction.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MissingAction?*)((UIntPtr)Unsafe.AsPointer(ref value)));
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
					num = 1;
					goto IL_0008;
				}
				goto IL_0083;
				IL_0083:
				num = 2;
				goto IL_0008;
				IL_0008:
				long num2 = default;
				MissingAction missingAction = default;
				while (true)
				{
					MissingAction missingAction2;
					long num3;
					switch (num)
					{
					case 2:
						missingAction2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							missingAction = missingAction2;
							num = 3;
							continue;
						}
						goto IL_009b;
					case 3:
						missingAction2 = missingAction;
						num3 = TraceRt.WL((num2), (67529411));
						goto IL_009b;
					case 0:
						{
							missingAction._missingType = num2;
							return;
						}
						IL_009b:
						num2 = num3;
						missingAction = missingAction2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E1((ExprUtility.Add((-549321615), (594990477))), ((int)ExprUtility.Xor((value), (value >> 32))));
				goto IL_0083;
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
					num = 0;
					goto IL_0008;
				}
				goto IL_0043;
				IL_0043:
				num = 1;
				goto IL_0008;
				IL_0008:
				MissingAction missingAction = default;
				object obj = default;
				while (true)
				{
					MissingAction missingAction2;
					object obj2;
					switch (num)
					{
					case 2:
						missingAction2 = missingAction;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Add((-948301341), (1022410589))));
						goto IL_008c;
					case 1:
						missingAction2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingAction = missingAction2;
							num = 2;
							continue;
						}
						goto IL_008c;
					case 3:
						{
							missingAction._missingTypeName = (string)obj;
							return;
						}
						IL_008c:
						obj = obj2;
						missingAction = missingAction2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((48590265));
				goto IL_0043;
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
					num = 1;
					goto IL_0008;
				}
				goto IL_0049;
				IL_0049:
				num = 2;
				goto IL_0008;
				IL_0008:
				object obj = default;
				MissingAction missingAction = default;
				while (true)
				{
					MissingAction missingAction2;
					object obj2;
					switch (num)
					{
					case 2:
						missingAction2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingAction = missingAction2;
							num = 3;
							continue;
						}
						goto IL_008c;
					case 3:
						missingAction2 = missingAction;
						obj2 = obj;
						TraceRt.WO((obj2), (0x711E87C3 ^ 1971469283));
						goto IL_008c;
					case 0:
						{
							missingAction._recoveryState = (string)obj;
							return;
						}
						IL_008c:
						obj = obj2;
						missingAction = missingAction2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Add((-660002601), (807197469))));
				goto IL_0049;
			}
		}

		protected override string info => ((string)(ReflectionTools.FriendlyTypeName((string)(_missingType.ToString())))).FormatError();

		static MissingAction()
		{
			MissingAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_250_default;
			__obf_state_250_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingAction[]>)(new ArrayFormatter<MissingAction>()));
				return;
			__obf_state_250_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingAction>())
				{
					goto __obf_state_250_2;
				}
				goto IL_0066;
			__obf_state_250_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingAction>)(new MissingActionFormatter()));
				goto IL_0066;
			__obf_state_250_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<MissingAction[]>())
					{
						goto __obf_state_250_0;
					}
					return;
				}
			IL_0066:
				goto __obf_state_250_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingAction? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value._missingType);
			writer.WriteString(value._missingTypeName);
			writer.WriteString(value._recoveryState);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MissingAction? value)
		{
			int num = 42;
			byte b = default;
			bool isUserDisabled = default;
			long missingType = default;
			string recoveryState = default;
			string missingTypeName = default;
			byte b2 = default;
			MissingAction missingAction = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 23:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0157;
				case 34:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
					}
					goto IL_0445;
				case 29:
					isUserDisabled = value._isUserDisabled;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0666;
				case 18:
					num = ((b <= b2) ? 14 : 6);
					break;
				case 35:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0445;
				case 21:
					num = ((value == null) ? 9 : 29);
					break;
				case 38:
					isUserDisabled = value._isUserDisabled;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					goto IL_0226;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value._missingType = missingType;
					value._missingTypeName = missingTypeName;
					value._recoveryState = recoveryState;
					goto IL_00cf;
				case 37:
					num2 = 4;
					goto IL_0672;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MissingAction)), ((b2)), ((b)));
					goto IL_00cf;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, long>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_041b;
				case 16:
					return;
				case 11:
					value._recoveryState = recoveryState;
					goto IL_00cf;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0445;
				case 19:
				{
					MissingAction? obj = value;
					if (obj == null)
					{
						missingAction = obj;
						num = 16;
					}
					else
					{
						missingAction = obj;
						num = 12;
					}
					break;
				}
				case 2:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0672;
				case 24:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0391;
				case 40:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_02ba;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0445;
				case 22:
					value._recoveryState = recoveryState;
					goto IL_00cf;
				case 7:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0445;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_03f1;
				case 31:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_00cf;
				case 41:
					value = null;
					goto IL_00cf;
				case 27:
					b2 = (byte)num3;
					num = ((b == b2) ? 21 : 18);
					break;
				case 3:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_03f1;
				case 20:
					if (value == null)
					{
						goto IL_041b;
					}
					goto IL_0666;
				case 4:
					value = new MissingAction();
					num = ((!MemoryPackSerializer.release) ? 3 : 24);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 37);
					}
					else
					{
						num = 41;
					}
					break;
				case 15:
					isUserDisabled = (byte)(0) != 0;
					missingType = 0;
					missingTypeName = null;
					recoveryState = null;
					goto IL_0226;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_0445;
				case 14:
					num = ((value != null) ? 38 : 15);
					break;
				case 26:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_00cf;
				case 30:
					value._missingTypeName = missingTypeName;
					goto IL_02ba;
				case 33:
					value._missingType = missingType;
					goto IL_04d3;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_0445;
				case 10:
					value._missingTypeName = missingTypeName;
					goto IL_04df;
				case 13:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_04df;
				case 8:
					value._missingType = missingType;
					goto IL_0157;
				case 36:
					value._isUserDisabled = isUserDisabled;
					goto IL_0391;
				case 1:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_04d3;
				case 5:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 4;
					goto IL_0445;
				case 12:
					{
						((Task)(missingAction)).OnAfterDeserialize();
						return;
					}
					IL_04df:
					num = 26;
					break;
					IL_0445:
					num = 20;
					break;
					IL_04d3:
					num = 40;
					break;
					IL_041b:
					num = 4;
					break;
					IL_0672:
					num3 = num2;
					num = 27;
					break;
					IL_00cf:
					num = 19;
					break;
					IL_0226:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 39);
						break;
					}
					goto IL_0445;
					IL_0157:
					num = 13;
					break;
					IL_03f1:
					num = 23;
					break;
					IL_0666:
					num = 0;
					break;
					IL_02ba:
					num = 31;
					break;
					IL_0391:
					num = 1;
					break;
				}
			}
		}
	}
}

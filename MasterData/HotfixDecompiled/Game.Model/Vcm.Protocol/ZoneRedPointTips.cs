namespace Vcm.Protocol
{
	public sealed class ZoneRedPointTips : IMessage<ZoneRedPointTips>, IMessage, IEquatable<ZoneRedPointTips>, IDeepCloneable<ZoneRedPointTips>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRedPointTips> _parser = new MessageParser<ZoneRedPointTips>(() => new ZoneRedPointTips());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int DigitListFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_digitList_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> digitList_ = new RepeatedField<int>();

		public const int StringListFieldNumber = 4;

		private static readonly FieldCodec<ByteString> _repeated_stringList_codec = FieldCodec.ForBytes(((uint)34));

		private readonly RepeatedField<ByteString> stringList_ = new RepeatedField<ByteString>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRedPointTips> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRedPointTips.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> DigitList => digitList_;

		[DebuggerNonUserCode]
		public RepeatedField<ByteString> StringList => stringList_;

		[DebuggerNonUserCode]
		public ZoneRedPointTips()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRedPointTips(ZoneRedPointTips other)
			: this()
		{
			id_ = other.id_;
			digitList_ = ((RepeatedField<int>)(other.digitList_)).Clone();
			stringList_ = ((RepeatedField<ByteString>)(other.stringList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneRedPointTips Clone()
		{
			return new ZoneRedPointTips(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRedPointTips)(this)).Equals((ZoneRedPointTips)(other as ZoneRedPointTips));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRedPointTips other)
		{
			int num = ((other == null) ? 4 : 7);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = (((RepeatedField<ByteString>)(stringList_)).Equals((RepeatedField<ByteString>)(other.stringList_)) ? 9 : 1);
					break;
				case 0:
					num = ((((ZoneRedPointTips)(this)).Id == ((ZoneRedPointTips)(other)).Id) ? 2 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other != this) ? 0 : 6);
					break;
				case 2:
					num = ((!((RepeatedField<int>)(digitList_)).Equals((RepeatedField<int>)(other.digitList_))) ? 5 : 8);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 ^= digitList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (stringList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneRedPointTips)(this)).Id.GetHashCode();
					goto IL_00a4;
				default:
					{
						num2 = 1;
						if (((ZoneRedPointTips)(this)).Id != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00a4;
					}
					IL_00a4:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_510_default;
			__obf_state_510_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneRedPointTips)(this)).Id));
				goto IL_0026;
			__obf_state_510_default:
				if (((ZoneRedPointTips)(this)).Id != 0)
				{
					goto __obf_state_510_1;
				}
				goto IL_0026;
			__obf_state_510_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_510_0:
				{
					((RepeatedField<int>)(digitList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_digitList_codec));
					((RepeatedField<ByteString>)(stringList_)).WriteTo(ref output, (FieldCodec<ByteString>)(_repeated_stringList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_510_3;
					}
					return;
				}
			IL_0026:
				goto __obf_state_510_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ((RepeatedField<int>)(digitList_)).CalculateSize((FieldCodec<int>)(_repeated_digitList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ByteString>)(stringList_)).CalculateSize((FieldCodec<ByteString>)(_repeated_stringList_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneRedPointTips)(this)).Id))));
					goto IL_0021;
				default:
					{
						num2 = 0;
						if (((ZoneRedPointTips)(this)).Id != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0021;
					}
					IL_0021:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRedPointTips other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_511_default;
			__obf_state_511_default:
				if (((ZoneRedPointTips)(other)).Id != 0)
				{
					goto __obf_state_511_0;
				}
				goto IL_002b;
			__obf_state_511_0:
				((ZoneRedPointTips)(this)).Id = (((ZoneRedPointTips)(other)).Id);
				goto IL_002b;
			__obf_state_511_2:
				{
					((RepeatedField<int>)(digitList_)).Add((IEnumerable<int>)(other.digitList_));
					((RepeatedField<ByteString>)(stringList_)).Add((IEnumerable<ByteString>)(other.stringList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002b:
				goto __obf_state_511_2;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)(24)) ? 9 : 4);
						continue;
					case 6:
						((ZoneRedPointTips)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 == (uint)34)
						{
							num = 2;
							continue;
						}
						goto IL_0043;
					case 7:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_003b;
						}
						goto IL_0043;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						((RepeatedField<int>)(digitList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_digitList_codec));
						break;
					case 2:
						((RepeatedField<ByteString>)(stringList_)).AddEntriesFrom(ref input, (FieldCodec<ByteString>)(_repeated_stringList_codec));
						break;
					case 9:
						if (num2 != (uint)(26))
						{
							num = 8;
							continue;
						}
						goto IL_003b;
					case 4:
						{
							num = ((num2 == (uint)8) ? 6 : 7);
							continue;
						}
						IL_0043:
						num = 1;
						continue;
						IL_003b:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

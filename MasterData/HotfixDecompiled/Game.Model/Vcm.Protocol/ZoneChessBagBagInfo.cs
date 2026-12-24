namespace Vcm.Protocol
{
	public sealed class ZoneChessBagBagInfo : IMessage<ZoneChessBagBagInfo>, IMessage, IEquatable<ZoneChessBagBagInfo>, IDeepCloneable<ZoneChessBagBagInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneChessBagBagInfo> _parser = new MessageParser<ZoneChessBagBagInfo>(() => new ZoneChessBagBagInfo());

		private UnknownFieldSet _unknownFields;

		public const int ChessListFieldNumber = 1;

		private static readonly FieldCodec<ZoneChessBagChessInfo> _repeated_chessList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneChessBagChessInfo>)(ZoneChessBagChessInfo.Parser));

		private readonly RepeatedField<ZoneChessBagChessInfo> chessList_ = new RepeatedField<ZoneChessBagChessInfo>();

		public const int NameFieldNumber = 2;

		private string name_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChessBagBagInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleChessReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChessBagBagInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneChessBagChessInfo> ChessList => chessList_;

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneChessBagBagInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChessBagBagInfo(ZoneChessBagBagInfo other)
			: this()
		{
			chessList_ = ((RepeatedField<ZoneChessBagChessInfo>)(other.chessList_)).Clone();
			name_ = other.name_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneChessBagBagInfo Clone()
		{
			return new ZoneChessBagBagInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChessBagBagInfo)(this)).Equals((ZoneChessBagBagInfo)(other as ZoneChessBagBagInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChessBagBagInfo other)
		{
			int num = ((other != null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!(((ZoneChessBagBagInfo)(this)).Name != ((ZoneChessBagBagInfo)(other)).Name)) ? 3 : 6);
					break;
				case 7:
					num = ((other != this) ? 2 : 5);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<ZoneChessBagChessInfo>)(chessList_)).Equals((RepeatedField<ZoneChessBagChessInfo>)(other.chessList_))) ? 0 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (chessList_.GetHashCode()));
					if (((ZoneChessBagBagInfo)(this)).Name.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007b;
				case 2:
					num2 ^= ((ZoneChessBagBagInfo)(this)).Name.GetHashCode();
					goto IL_007b;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_007b:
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
						goto __obf_state_589_default;
			__obf_state_589_default:
				((RepeatedField<ZoneChessBagChessInfo>)(chessList_)).WriteTo(ref output, (FieldCodec<ZoneChessBagChessInfo>)(_repeated_chessList_codec));
				if (((ZoneChessBagBagInfo)(this)).Name.Length != 0)
				{
					goto __obf_state_589_2;
				}
				goto IL_0078;
			__obf_state_589_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneChessBagBagInfo)(this)).Name));
				goto IL_0078;
			__obf_state_589_0:
				if (_unknownFields != null)
				{
					goto __obf_state_589_1;
				}
				return;
			__obf_state_589_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0078:
				goto __obf_state_589_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<ZoneChessBagChessInfo>)(chessList_)).CalculateSize((FieldCodec<ZoneChessBagChessInfo>)(_repeated_chessList_codec));
					if (((ZoneChessBagBagInfo)(this)).Name.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0043;
				case 2:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((ZoneChessBagBagInfo)(this)).Name))));
						goto IL_0043;
					}
					IL_0043:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChessBagBagInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_590_default;
			__obf_state_590_0:
				((ZoneChessBagBagInfo)(this)).Name = (string)(((ZoneChessBagBagInfo)(other)).Name);
				goto IL_004a;
			__obf_state_590_default:
				((RepeatedField<ZoneChessBagChessInfo>)(chessList_)).Add((IEnumerable<ZoneChessBagChessInfo>)(other.chessList_));
				if (((ZoneChessBagBagInfo)(other)).Name.Length != 0)
				{
					goto __obf_state_590_0;
				}
				goto IL_004a;
			__obf_state_590_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004a:
				goto __obf_state_590_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						((RepeatedField<ZoneChessBagChessInfo>)(chessList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneChessBagChessInfo>)(_repeated_chessList_codec));
						break;
					case 0:
						num = ((num2 == (uint)18) ? 3 : 4);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneChessBagBagInfo)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Token
{
	public sealed class CTokenTemplete : IMessage<CTokenTemplete>, IMessage, IEquatable<CTokenTemplete>, IDeepCloneable<CTokenTemplete>, IBufferMessage
	{
		private static readonly MessageParser<CTokenTemplete> _parser = new MessageParser<CTokenTemplete>(() => new CTokenTemplete());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int DefaultBoxTypeFieldNumber = 2;

		private EBoxType defaultBoxType_;

		public const int CostTokensFieldNumber = 3;

		private static readonly FieldCodec<CostToken> _repeated_costTokens_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<Cfg.Token.CostToken>)(Cfg.Token.CostToken.Parser));

		private readonly RepeatedField<CostToken> costTokens_ = new RepeatedField<CostToken>();

		[DebuggerNonUserCode]
		public static MessageParser<CTokenTemplete> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTokenReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Token.CTokenTemplete.Descriptor;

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
		public EBoxType DefaultBoxType
		{
			get
			{
				return defaultBoxType_;
			}
			set
			{
				defaultBoxType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CostToken> CostTokens => costTokens_;

		[DebuggerNonUserCode]
		public CTokenTemplete()
		{
		}

		[DebuggerNonUserCode]
		public CTokenTemplete(CTokenTemplete other)
			: this()
		{
			id_ = other.id_;
			defaultBoxType_ = other.defaultBoxType_;
			costTokens_ = ((RepeatedField<Cfg.Token.CostToken>)(other.costTokens_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CTokenTemplete Clone()
		{
			return new CTokenTemplete(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Token.CTokenTemplete)(this)).Equals((Cfg.Token.CTokenTemplete)(other as CTokenTemplete));
		}

		[DebuggerNonUserCode]
		public bool Equals(CTokenTemplete other)
		{
			int num = ((other != null) ? 7 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((other == this) ? 2 : 6);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.Token.CostToken>)(costTokens_)).Equals((RepeatedField<Cfg.Token.CostToken>)(other.costTokens_))) ? 4 : 8);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((Cfg.Token.CTokenTemplete)(this)).DefaultBoxType != ((Cfg.Token.CTokenTemplete)(other)).DefaultBoxType) ? 0 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Token.CTokenTemplete)(this)).Id == ((Cfg.Token.CTokenTemplete)(other)).Id) ? 9 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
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
				case 1:
					num2 ^= ((Cfg.Token.CTokenTemplete)(this)).DefaultBoxType.GetHashCode();
					goto IL_00d8;
				case 0:
					if (((Cfg.Token.CTokenTemplete)(this)).DefaultBoxType != EBoxType.Nan)
					{
						num = 1;
						continue;
					}
					goto IL_00d8;
				case 5:
					num2 ^= costTokens_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.Token.CTokenTemplete)(this)).Id.GetHashCode();
					goto IL_00e3;
				default:
					{
						num2 = 1;
						if (((Cfg.Token.CTokenTemplete)(this)).Id != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00e3;
					}
					IL_00e3:
					num = 0;
					continue;
					IL_00d8:
					num = 5;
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
						goto __obf_state_41_default;
			__obf_state_41_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Token.CTokenTemplete)(this)).DefaultBoxType));
				goto IL_00cd;
			__obf_state_41_1:
				if (((Cfg.Token.CTokenTemplete)(this)).DefaultBoxType != EBoxType.Nan)
				{
					goto __obf_state_41_2;
				}
				goto IL_00cd;
			__obf_state_41_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_41_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Token.CTokenTemplete)(this)).Id));
				goto IL_0068;
			__obf_state_41_default:
				if (((Cfg.Token.CTokenTemplete)(this)).Id != 0)
				{
					goto __obf_state_41_4;
				}
				goto IL_0068;
			__obf_state_41_5:
				{
					((RepeatedField<Cfg.Token.CostToken>)(costTokens_)).WriteTo(ref output, (FieldCodec<Cfg.Token.CostToken>)(_repeated_costTokens_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_41_3;
					}
					return;
				}
			IL_00cd:
				goto __obf_state_41_5;
			IL_0068:
				goto __obf_state_41_1;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Token.CTokenTemplete)(this)).Id));
					goto IL_0064;
				case 2:
					if (((Cfg.Token.CTokenTemplete)(this)).DefaultBoxType != EBoxType.Nan)
					{
						num = 1;
						continue;
					}
					goto IL_00e3;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Token.CTokenTemplete)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0064;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Token.CTokenTemplete)(this)).DefaultBoxType));
					goto IL_00e3;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						num2 += ((RepeatedField<Cfg.Token.CostToken>)(costTokens_)).CalculateSize((FieldCodec<Cfg.Token.CostToken>)(_repeated_costTokens_codec));
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00e3:
					num = 5;
					continue;
					IL_0064:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CTokenTemplete other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_42_default;
			__obf_state_42_0:
				((Cfg.Token.CTokenTemplete)(this)).Id = (((Cfg.Token.CTokenTemplete)(other)).Id);
				goto IL_0024;
			__obf_state_42_2:
				if (((Cfg.Token.CTokenTemplete)(other)).DefaultBoxType != EBoxType.Nan)
				{
					goto __obf_state_42_3;
				}
				goto IL_008f;
			__obf_state_42_default:
				if (((Cfg.Token.CTokenTemplete)(other)).Id != 0)
				{
					goto __obf_state_42_0;
				}
				goto IL_0024;
			__obf_state_42_3:
				((Cfg.Token.CTokenTemplete)(this)).DefaultBoxType = (Cfg.Token.EBoxType)((int)((Cfg.Token.CTokenTemplete)(other)).DefaultBoxType);
				goto IL_008f;
			__obf_state_42_4:
				{
					((RepeatedField<Cfg.Token.CostToken>)(costTokens_)).Add((IEnumerable<Cfg.Token.CostToken>)(other.costTokens_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_42_2;
			IL_008f:
				goto __obf_state_42_4;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 5:
						((RepeatedField<Cfg.Token.CostToken>)(costTokens_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Token.CostToken>)(_repeated_costTokens_codec));
						break;
					case 2:
						((Cfg.Token.CTokenTemplete)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Token.CTokenTemplete)(this)).DefaultBoxType = (Cfg.Token.EBoxType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 4:
						num = ((num2 != (uint)(26)) ? 7 : 5);
						continue;
					case 3:
						num = ((num2 != (uint)16) ? 4 : 1);
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

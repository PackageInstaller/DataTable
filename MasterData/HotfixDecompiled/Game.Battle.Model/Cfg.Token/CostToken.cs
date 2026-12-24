namespace Cfg.Token
{
	public sealed class CostToken : IMessage<CostToken>, IMessage, IEquatable<CostToken>, IDeepCloneable<CostToken>, IBufferMessage
	{
		private static readonly MessageParser<CostToken> _parser = new MessageParser<CostToken>(() => new CostToken());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private ETokenType type_;

		public const int BEnemyFieldNumber = 2;

		private bool bEnemy_;

		[DebuggerNonUserCode]
		public static MessageParser<CostToken> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTokenReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Token.CostToken.Descriptor;

		[DebuggerNonUserCode]
		public ETokenType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool BEnemy
		{
			get
			{
				return bEnemy_;
			}
			set
			{
				bEnemy_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CostToken()
		{
		}

		[DebuggerNonUserCode]
		public CostToken(CostToken other)
			: this()
		{
			type_ = other.type_;
			bEnemy_ = other.bEnemy_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CostToken Clone()
		{
			return new CostToken(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Token.CostToken)(this)).Equals((Cfg.Token.CostToken)(other as CostToken));
		}

		[DebuggerNonUserCode]
		public bool Equals(CostToken other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Token.CostToken)(this)).Type != ((Cfg.Token.CostToken)(other)).Type) ? 0 : 7);
					break;
				case 7:
					num = ((((Cfg.Token.CostToken)(this)).BEnemy == ((Cfg.Token.CostToken)(other)).BEnemy) ? 4 : 1);
					break;
				case 3:
					num = ((other == this) ? 5 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= ((Cfg.Token.CostToken)(this)).BEnemy.GetHashCode();
					goto IL_00ae;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Token.CostToken)(this)).Type != ETokenType.Focus)
					{
						num = 1;
						continue;
					}
					goto IL_00e0;
				case 2:
					if (((Cfg.Token.CostToken)(this)).BEnemy)
					{
						num = 4;
						continue;
					}
					goto IL_00ae;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Token.CostToken)(this)).Type.GetHashCode()));
						goto IL_00e0;
					}
					IL_00ae:
					num = 5;
					continue;
					IL_00e0:
					num = 2;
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
						goto __obf_state_43_default;
			__obf_state_43_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_43_3:
				if (_unknownFields != null)
				{
					goto __obf_state_43_2;
				}
				return;
			__obf_state_43_default:
				if (((Cfg.Token.CostToken)(this)).Type != ETokenType.Focus)
				{
					goto __obf_state_43_1;
				}
				goto IL_0044;
			__obf_state_43_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Token.CostToken)(this)).Type));
				goto IL_0044;
			__obf_state_43_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Token.CostToken)(this)).BEnemy ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00c3;
			__obf_state_43_0:
				{
					if (((Cfg.Token.CostToken)(this)).BEnemy)
					{
						goto __obf_state_43_4;
					}
					goto IL_00c3;
				}
			IL_00c3:
				goto __obf_state_43_3;
			IL_0044:
				goto __obf_state_43_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Token.CostToken)(this)).Type));
					goto IL_00c4;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Token.CostToken)(this)).BEnemy)
					{
						num = 3;
						continue;
					}
					goto IL_00d9;
				default:
					num2 = 0;
					if (((Cfg.Token.CostToken)(this)).Type != ETokenType.Focus)
					{
						num = 2;
						continue;
					}
					goto IL_00c4;
				case 3:
					{
						num2 += 2;
						goto IL_00d9;
					}
					IL_00d9:
					num = 0;
					continue;
					IL_00c4:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CostToken other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_44_default;
			__obf_state_44_3:
				((Cfg.Token.CostToken)(this)).Type = (Cfg.Token.ETokenType)((int)((Cfg.Token.CostToken)(other)).Type);
				goto IL_0054;
			__obf_state_44_0:
				((Cfg.Token.CostToken)(this)).BEnemy = ((((Cfg.Token.CostToken)(other)).BEnemy ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0034;
			__obf_state_44_default:
				if (((Cfg.Token.CostToken)(other)).Type != ETokenType.Focus)
				{
					goto __obf_state_44_3;
				}
				goto IL_0054;
			__obf_state_44_2:
				if (((Cfg.Token.CostToken)(other)).BEnemy)
				{
					goto __obf_state_44_0;
				}
				goto IL_0034;
			__obf_state_44_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_44_2;
			IL_0034:
				goto __obf_state_44_4;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					case 3:
						((Cfg.Token.CostToken)(this)).BEnemy = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 5:
						((Cfg.Token.CostToken)(this)).Type = (Cfg.Token.ETokenType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)16) ? 0 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}

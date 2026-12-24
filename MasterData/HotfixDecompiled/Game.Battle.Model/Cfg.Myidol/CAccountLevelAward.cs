namespace Cfg.Myidol
{
	public sealed class CAccountLevelAward : IMessage<CAccountLevelAward>, IMessage, IEquatable<CAccountLevelAward>, IDeepCloneable<CAccountLevelAward>, IBufferMessage
	{
		private static readonly MessageParser<CAccountLevelAward> _parser = new MessageParser<CAccountLevelAward>(() => new CAccountLevelAward());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int ExpFieldNumber = 2;

		private int exp_;

		[DebuggerNonUserCode]
		public static MessageParser<CAccountLevelAward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CAccountLevelAward.Descriptor;

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Exp
		{
			get
			{
				return exp_;
			}
			set
			{
				exp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CAccountLevelAward()
		{
		}

		[DebuggerNonUserCode]
		public CAccountLevelAward(CAccountLevelAward other)
			: this()
		{
			level_ = other.level_;
			exp_ = other.exp_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAccountLevelAward Clone()
		{
			return new CAccountLevelAward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CAccountLevelAward)(this)).Equals((CAccountLevelAward)(other as CAccountLevelAward));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAccountLevelAward other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((CAccountLevelAward)(this)).Level != ((CAccountLevelAward)(other)).Level) ? 0 : 4);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 6 : 1);
					break;
				case 4:
					num = ((((CAccountLevelAward)(this)).Exp == ((CAccountLevelAward)(other)).Exp) ? 7 : 3);
					break;
				case 7:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (((CAccountLevelAward)(this)).Exp != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e3;
				case 1:
					num2 ^= ((CAccountLevelAward)(this)).Level.GetHashCode();
					goto IL_0086;
				default:
					num2 = 1;
					if (((CAccountLevelAward)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0086;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((CAccountLevelAward)(this)).Exp.GetHashCode()));
						goto IL_00e3;
					}
					IL_0086:
					num = 0;
					continue;
					IL_00e3:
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
						goto __obf_state_682_default;
			__obf_state_682_5:
				if (((CAccountLevelAward)(this)).Exp != 0)
				{
					goto __obf_state_682_3;
				}
				goto IL_0036;
			__obf_state_682_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CAccountLevelAward)(this)).Exp));
				goto IL_0036;
			__obf_state_682_default:
				if (((CAccountLevelAward)(this)).Level != 0)
				{
					goto __obf_state_682_2;
				}
				goto IL_002e;
			__obf_state_682_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CAccountLevelAward)(this)).Level));
				goto IL_002e;
			__obf_state_682_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_682_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_682_4;
					}
					return;
				}
			IL_0036:
				goto __obf_state_682_1;
			IL_002e:
				goto __obf_state_682_5;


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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CAccountLevelAward)(this)).Level))));
					goto IL_00eb;
				default:
					num2 = 0;
					if (((CAccountLevelAward)(this)).Level != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00eb;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CAccountLevelAward)(this)).Exp))));
					goto IL_0101;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (((CAccountLevelAward)(this)).Exp != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0101;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00eb:
					num = 1;
					continue;
					IL_0101:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAccountLevelAward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_683_default;
			__obf_state_683_1:
				if (((CAccountLevelAward)(other)).Exp != 0)
				{
					goto __obf_state_683_3;
				}
				goto IL_002a;
			__obf_state_683_3:
				((CAccountLevelAward)(this)).Exp = (((CAccountLevelAward)(other)).Exp);
				goto IL_002a;
			__obf_state_683_0:
				((CAccountLevelAward)(this)).Level = (((CAccountLevelAward)(other)).Level);
				goto IL_0041;
			__obf_state_683_default:
				if (((CAccountLevelAward)(other)).Level != 0)
				{
					goto __obf_state_683_0;
				}
				goto IL_0041;
			__obf_state_683_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002a:
				goto __obf_state_683_4;
			IL_0041:
				goto __obf_state_683_1;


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
					default:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						num = ((num2 == (uint)16) ? 4 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((CAccountLevelAward)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((CAccountLevelAward)(this)).Exp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

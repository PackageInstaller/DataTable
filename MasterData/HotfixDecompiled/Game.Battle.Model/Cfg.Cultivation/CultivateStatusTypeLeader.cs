namespace Cfg.Cultivation
{
	public sealed class CultivateStatusTypeLeader : IMessage<CultivateStatusTypeLeader>, IMessage, IEquatable<CultivateStatusTypeLeader>, IDeepCloneable<CultivateStatusTypeLeader>, IBufferMessage
	{
		private static readonly MessageParser<CultivateStatusTypeLeader> _parser = new MessageParser<CultivateStatusTypeLeader>(() => new CultivateStatusTypeLeader());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivateStatusTypeLeader> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[49];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CultivateStatusTypeLeader.Descriptor;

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
		public CultivateStatusTypeLeader()
		{
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeLeader(CultivateStatusTypeLeader other)
			: this()
		{
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeLeader Clone()
		{
			return new CultivateStatusTypeLeader(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CultivateStatusTypeLeader)(this)).Equals((Cfg.Cultivation.CultivateStatusTypeLeader)(other as CultivateStatusTypeLeader));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateStatusTypeLeader other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 2 : 5);
					break;
				case 2:
					num = ((((Cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level != ((Cfg.Cultivation.CultivateStatusTypeLeader)(other)).Level) ? 4 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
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
					num2 = 1;
					if (((Cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level != 0)
					{
						num = 0;
						continue;
					}
					goto IL_007c;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level.GetHashCode()));
					goto IL_007c;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_007c:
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
						goto __obf_state_997_default;
			__obf_state_997_default:
				if (((Cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level != 0)
				{
					goto __obf_state_997_0;
				}
				goto IL_003f;
			__obf_state_997_2:
				if (_unknownFields != null)
				{
					goto __obf_state_997_1;
				}
				return;
			__obf_state_997_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level));
				goto IL_003f;
			__obf_state_997_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_003f:
				goto __obf_state_997_2;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007c;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level));
						goto IL_007c;
					}
					IL_007c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateStatusTypeLeader other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_998_default;
			__obf_state_998_0:
				((Cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level = (((Cfg.Cultivation.CultivateStatusTypeLeader)(other)).Level);
				goto IL_0045;
			__obf_state_998_default:
				if (((Cfg.Cultivation.CultivateStatusTypeLeader)(other)).Level != 0)
				{
					goto __obf_state_998_0;
				}
				goto IL_0045;
			__obf_state_998_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0045:
				goto __obf_state_998_1;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}

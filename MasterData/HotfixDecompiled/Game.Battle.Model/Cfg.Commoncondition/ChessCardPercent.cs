namespace Cfg.Commoncondition
{
	public sealed class ChessCardPercent : IMessage<ChessCardPercent>, IMessage, IEquatable<ChessCardPercent>, IDeepCloneable<ChessCardPercent>, IBufferMessage
	{
		private static readonly MessageParser<ChessCardPercent> _parser = new MessageParser<ChessCardPercent>(() => new ChessCardPercent());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		public const int PercentFieldNumber = 2;

		private int percent_;

		[DebuggerNonUserCode]
		public static MessageParser<ChessCardPercent> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.ChessCardPercent.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Percent
		{
			get
			{
				return percent_;
			}
			set
			{
				percent_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessCardPercent()
		{
		}

		[DebuggerNonUserCode]
		public ChessCardPercent(ChessCardPercent other)
			: this()
		{
			num_ = other.num_;
			percent_ = other.percent_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessCardPercent Clone()
		{
			return new ChessCardPercent(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.ChessCardPercent)(this)).Equals((Cfg.Commoncondition.ChessCardPercent)(other as ChessCardPercent));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessCardPercent other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 6 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Commoncondition.ChessCardPercent)(this)).Num == ((Cfg.Commoncondition.ChessCardPercent)(other)).Num) ? 7 : 5);
					break;
				case 7:
					num = ((((Cfg.Commoncondition.ChessCardPercent)(this)).Percent == ((Cfg.Commoncondition.ChessCardPercent)(other)).Percent) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 0:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.ChessCardPercent)(this)).Num != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00cc;
				case 5:
					if (((Cfg.Commoncondition.ChessCardPercent)(this)).Percent != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c1;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Commoncondition.ChessCardPercent)(this)).Percent.GetHashCode();
					goto IL_00c1;
				case 3:
					{
						num2 ^= ((Cfg.Commoncondition.ChessCardPercent)(this)).Num.GetHashCode();
						goto IL_00cc;
					}
					IL_00cc:
					num = 5;
					continue;
					IL_00c1:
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
						goto __obf_state_1201_default;
			__obf_state_1201_0:
				if (((Cfg.Commoncondition.ChessCardPercent)(this)).Percent != 0)
				{
					goto __obf_state_1201_4;
				}
				goto IL_005b;
			__obf_state_1201_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1201_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ChessCardPercent)(this)).Num));
				goto IL_00cc;
			__obf_state_1201_default:
				if (((Cfg.Commoncondition.ChessCardPercent)(this)).Num != 0)
				{
					goto __obf_state_1201_3;
				}
				goto IL_00cc;
			__obf_state_1201_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ChessCardPercent)(this)).Percent));
				goto IL_005b;
			__obf_state_1201_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1201_2;
					}
					return;
				}
			IL_005b:
				goto __obf_state_1201_1;
			IL_00cc:
				goto __obf_state_1201_0;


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
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Commoncondition.ChessCardPercent)(this)).Percent != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00f0;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ChessCardPercent)(this)).Percent))));
					goto IL_00f0;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ChessCardPercent)(this)).Num));
					goto IL_0046;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.ChessCardPercent)(this)).Num != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0046;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00f0:
					num = 5;
					continue;
					IL_0046:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessCardPercent other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1202_default;
			__obf_state_1202_0:
				((Cfg.Commoncondition.ChessCardPercent)(this)).Percent = (((Cfg.Commoncondition.ChessCardPercent)(other)).Percent);
				goto IL_0054;
			__obf_state_1202_4:
				if (((Cfg.Commoncondition.ChessCardPercent)(other)).Percent != 0)
				{
					goto __obf_state_1202_0;
				}
				goto IL_0054;
			__obf_state_1202_default:
				if (((Cfg.Commoncondition.ChessCardPercent)(other)).Num != 0)
				{
					goto __obf_state_1202_3;
				}
				goto IL_0034;
			__obf_state_1202_3:
				((Cfg.Commoncondition.ChessCardPercent)(this)).Num = (((Cfg.Commoncondition.ChessCardPercent)(other)).Num);
				goto IL_0034;
			__obf_state_1202_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_1202_4;
			IL_0054:
				goto __obf_state_1202_1;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((num2 != (uint)16) ? 1 : 4);
						continue;
					case 4:
						((Cfg.Commoncondition.ChessCardPercent)(this)).Percent = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Commoncondition.ChessCardPercent)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

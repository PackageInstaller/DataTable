namespace Cfg.Pvparena
{
	public sealed class CRoundAward : IMessage<CRoundAward>, IMessage, IEquatable<CRoundAward>, IDeepCloneable<CRoundAward>, IBufferMessage
	{
		private static readonly MessageParser<CRoundAward> _parser = new MessageParser<CRoundAward>(() => new CRoundAward());

		private UnknownFieldSet _unknownFields;

		public const int WinRoundFieldNumber = 1;

		private int winRound_;

		public const int WinRewardIdFieldNumber = 2;

		private int winRewardId_;

		[DebuggerNonUserCode]
		public static MessageParser<CRoundAward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Pvparena.CRoundAward.Descriptor;

		[DebuggerNonUserCode]
		public int WinRound
		{
			get
			{
				return winRound_;
			}
			set
			{
				winRound_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WinRewardId
		{
			get
			{
				return winRewardId_;
			}
			set
			{
				winRewardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CRoundAward()
		{
		}

		[DebuggerNonUserCode]
		public CRoundAward(CRoundAward other)
			: this()
		{
			winRound_ = other.winRound_;
			winRewardId_ = other.winRewardId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CRoundAward Clone()
		{
			return new CRoundAward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Pvparena.CRoundAward)(this)).Equals((Cfg.Pvparena.CRoundAward)(other as CRoundAward));
		}

		[DebuggerNonUserCode]
		public bool Equals(CRoundAward other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 4 : 7);
					break;
				case 2:
					num = ((((Cfg.Pvparena.CRoundAward)(this)).WinRewardId == ((Cfg.Pvparena.CRoundAward)(other)).WinRewardId) ? 3 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Pvparena.CRoundAward)(this)).WinRound != ((Cfg.Pvparena.CRoundAward)(other)).WinRound) ? 6 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CRoundAward)(this)).WinRewardId.GetHashCode()));
					goto IL_0047;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Pvparena.CRoundAward)(this)).WinRewardId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0047;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Pvparena.CRoundAward)(this)).WinRound.GetHashCode();
					goto IL_0064;
				default:
					{
						num2 = 1;
						if (((Cfg.Pvparena.CRoundAward)(this)).WinRound != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0064;
					}
					IL_0047:
					num = 0;
					continue;
					IL_0064:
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
						goto __obf_state_604_default;
			__obf_state_604_5:
				if (_unknownFields != null)
				{
					goto __obf_state_604_4;
				}
				return;
			__obf_state_604_1:
				if (((Cfg.Pvparena.CRoundAward)(this)).WinRewardId != 0)
				{
					goto __obf_state_604_2;
				}
				goto IL_008f;
			__obf_state_604_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CRoundAward)(this)).WinRewardId));
				goto IL_008f;
			__obf_state_604_default:
				if (((Cfg.Pvparena.CRoundAward)(this)).WinRound != 0)
				{
					goto __obf_state_604_3;
				}
				goto IL_00e0;
			__obf_state_604_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CRoundAward)(this)).WinRound));
				goto IL_00e0;
			__obf_state_604_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008f:
				goto __obf_state_604_5;
			IL_00e0:
				goto __obf_state_604_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CRoundAward)(this)).WinRound))));
					goto IL_00f7;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Pvparena.CRoundAward)(this)).WinRound != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00f7;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CRoundAward)(this)).WinRewardId));
					goto IL_0102;
				case 5:
					{
						if (((Cfg.Pvparena.CRoundAward)(this)).WinRewardId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0102;
					}
					IL_0102:
					num = 4;
					continue;
					IL_00f7:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CRoundAward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_605_default;
			__obf_state_605_4:
				if (((Cfg.Pvparena.CRoundAward)(other)).WinRewardId != 0)
				{
					goto __obf_state_605_3;
				}
				goto IL_007d;
			__obf_state_605_2:
				((Cfg.Pvparena.CRoundAward)(this)).WinRound = (((Cfg.Pvparena.CRoundAward)(other)).WinRound);
				goto IL_0075;
			__obf_state_605_default:
				if (((Cfg.Pvparena.CRoundAward)(other)).WinRound != 0)
				{
					goto __obf_state_605_2;
				}
				goto IL_0075;
			__obf_state_605_3:
				((Cfg.Pvparena.CRoundAward)(this)).WinRewardId = (((Cfg.Pvparena.CRoundAward)(other)).WinRewardId);
				goto IL_007d;
			__obf_state_605_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007d:
				goto __obf_state_605_0;
			IL_0075:
				goto __obf_state_605_4;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)16) ? 4 : 1);
						continue;
					case 3:
						((Cfg.Pvparena.CRoundAward)(this)).WinRound = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						((Cfg.Pvparena.CRoundAward)(this)).WinRewardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}

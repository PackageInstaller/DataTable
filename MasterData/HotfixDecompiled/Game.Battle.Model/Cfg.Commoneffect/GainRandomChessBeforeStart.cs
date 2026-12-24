namespace Cfg.Commoneffect
{
	public sealed class GainRandomChessBeforeStart : IMessage<GainRandomChessBeforeStart>, IMessage, IEquatable<GainRandomChessBeforeStart>, IDeepCloneable<GainRandomChessBeforeStart>, IBufferMessage
	{
		private static readonly MessageParser<GainRandomChessBeforeStart> _parser = new MessageParser<GainRandomChessBeforeStart>(() => new GainRandomChessBeforeStart());

		private UnknownFieldSet _unknownFields;

		public const int RewardIDFieldNumber = 1;

		private int rewardID_;

		[DebuggerNonUserCode]
		public static MessageParser<GainRandomChessBeforeStart> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[54];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.GainRandomChessBeforeStart.Descriptor;

		[DebuggerNonUserCode]
		public int RewardID
		{
			get
			{
				return rewardID_;
			}
			set
			{
				rewardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public GainRandomChessBeforeStart()
		{
		}

		[DebuggerNonUserCode]
		public GainRandomChessBeforeStart(GainRandomChessBeforeStart other)
			: this()
		{
			rewardID_ = other.rewardID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GainRandomChessBeforeStart Clone()
		{
			return new GainRandomChessBeforeStart(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.GainRandomChessBeforeStart)(this)).Equals((Cfg.Commoneffect.GainRandomChessBeforeStart)(other as GainRandomChessBeforeStart));
		}

		[DebuggerNonUserCode]
		public bool Equals(GainRandomChessBeforeStart other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.GainRandomChessBeforeStart)(this)).RewardID == ((Cfg.Commoneffect.GainRandomChessBeforeStart)(other)).RewardID) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 2 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.GainRandomChessBeforeStart)(this)).RewardID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0083;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 ^= ((Cfg.Commoneffect.GainRandomChessBeforeStart)(this)).RewardID.GetHashCode();
						goto IL_0083;
					}
					IL_0083:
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
						goto __obf_state_1129_default;
			__obf_state_1129_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainRandomChessBeforeStart)(this)).RewardID));
				goto IL_008a;
			__obf_state_1129_default:
				if (((Cfg.Commoneffect.GainRandomChessBeforeStart)(this)).RewardID != 0)
				{
					goto __obf_state_1129_3;
				}
				goto IL_008a;
			__obf_state_1129_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1129_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1129_2;
					}
					return;
				}
			IL_008a:
				goto __obf_state_1129_1;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainRandomChessBeforeStart)(this)).RewardID));
					goto IL_0056;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.GainRandomChessBeforeStart)(this)).RewardID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0056;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0056:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GainRandomChessBeforeStart other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1130_default;
			__obf_state_1130_1:
				((Cfg.Commoneffect.GainRandomChessBeforeStart)(this)).RewardID = (((Cfg.Commoneffect.GainRandomChessBeforeStart)(other)).RewardID);
				goto IL_003d;
			__obf_state_1130_default:
				if (((Cfg.Commoneffect.GainRandomChessBeforeStart)(other)).RewardID != 0)
				{
					goto __obf_state_1130_1;
				}
				goto IL_003d;
			__obf_state_1130_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003d:
				goto __obf_state_1130_0;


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
					case 0:
						((Cfg.Commoneffect.GainRandomChessBeforeStart)(this)).RewardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 0 : 1);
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

namespace Vcm.Protocol
{
	public sealed class ZoneArenaRoundRewardInfo : IMessage<ZoneArenaRoundRewardInfo>, IMessage, IEquatable<ZoneArenaRoundRewardInfo>, IDeepCloneable<ZoneArenaRoundRewardInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaRoundRewardInfo> _parser = new MessageParser<ZoneArenaRoundRewardInfo>(() => new ZoneArenaRoundRewardInfo());

		private UnknownFieldSet _unknownFields;

		public const int WinRoundFieldNumber = 1;

		private int winRound_;

		public const int RewardItemFieldNumber = 2;

		private static readonly FieldCodec<ZoneArenaRoundRewardItemInfo> _repeated_rewardItem_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneArenaRoundRewardItemInfo>)(ZoneArenaRoundRewardItemInfo.Parser));

		private readonly RepeatedField<ZoneArenaRoundRewardItemInfo> rewardItem_ = new RepeatedField<ZoneArenaRoundRewardItemInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaRoundRewardInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[0x23965891 ^ 597055631];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaRoundRewardInfo.Descriptor;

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
		public RepeatedField<ZoneArenaRoundRewardItemInfo> RewardItem => rewardItem_;

		[DebuggerNonUserCode]
		public ZoneArenaRoundRewardInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaRoundRewardInfo(ZoneArenaRoundRewardInfo other)
			: this()
		{
			winRound_ = other.winRound_;
			rewardItem_ = ((RepeatedField<ZoneArenaRoundRewardItemInfo>)(other.rewardItem_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaRoundRewardInfo Clone()
		{
			return new ZoneArenaRoundRewardInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaRoundRewardInfo)(this)).Equals((ZoneArenaRoundRewardInfo)(other as ZoneArenaRoundRewardInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaRoundRewardInfo other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((!((RepeatedField<ZoneArenaRoundRewardItemInfo>)(rewardItem_)).Equals((RepeatedField<ZoneArenaRoundRewardItemInfo>)(other.rewardItem_))) ? 5 : 2);
					break;
				case 3:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
					num = ((((ZoneArenaRoundRewardInfo)(this)).WinRound != ((ZoneArenaRoundRewardInfo)(other)).WinRound) ? 6 : 7);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((ZoneArenaRoundRewardInfo)(this)).WinRound.GetHashCode();
					goto IL_002e;
				case 3:
					num2 ^= rewardItem_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((ZoneArenaRoundRewardInfo)(this)).WinRound != 0)
						{
							num = 0;
							continue;
						}
						goto IL_002e;
					}
					IL_002e:
					num = 3;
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
						goto __obf_state_448_default;
			__obf_state_448_3:
				((RepeatedField<ZoneArenaRoundRewardItemInfo>)(rewardItem_)).WriteTo(ref output, (FieldCodec<ZoneArenaRoundRewardItemInfo>)(_repeated_rewardItem_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_448_1;
				}
				return;
			__obf_state_448_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_448_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaRoundRewardInfo)(this)).WinRound));
				goto IL_001e;
			__obf_state_448_default:
				{
					if (((ZoneArenaRoundRewardInfo)(this)).WinRound != 0)
					{
						goto __obf_state_448_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_448_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaRoundRewardInfo)(this)).WinRound));
					goto IL_0070;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneArenaRoundRewardInfo)(this)).WinRound != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0070;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 += ((RepeatedField<ZoneArenaRoundRewardItemInfo>)(rewardItem_)).CalculateSize((FieldCodec<ZoneArenaRoundRewardItemInfo>)(_repeated_rewardItem_codec));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0070:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaRoundRewardInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_449_default;
			__obf_state_449_default:
				if (((ZoneArenaRoundRewardInfo)(other)).WinRound != 0)
				{
					goto __obf_state_449_2;
				}
				goto IL_0059;
			__obf_state_449_2:
				((ZoneArenaRoundRewardInfo)(this)).WinRound = (((ZoneArenaRoundRewardInfo)(other)).WinRound);
				goto IL_0059;
			__obf_state_449_0:
				{
					((RepeatedField<ZoneArenaRoundRewardItemInfo>)(rewardItem_)).Add((IEnumerable<ZoneArenaRoundRewardItemInfo>)(other.rewardItem_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_449_0;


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
					case 1:
						((ZoneArenaRoundRewardInfo)(this)).WinRound = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 5:
						((RepeatedField<ZoneArenaRoundRewardItemInfo>)(rewardItem_)).AddEntriesFrom(ref input, (FieldCodec<ZoneArenaRoundRewardItemInfo>)(_repeated_rewardItem_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)18) ? 2 : 5);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}

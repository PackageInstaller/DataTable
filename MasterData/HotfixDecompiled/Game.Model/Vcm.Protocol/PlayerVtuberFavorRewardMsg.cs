namespace Vcm.Protocol
{
	public sealed class PlayerVtuberFavorRewardMsg : IMessage<PlayerVtuberFavorRewardMsg>, IMessage, IEquatable<PlayerVtuberFavorRewardMsg>, IDeepCloneable<PlayerVtuberFavorRewardMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberFavorRewardMsg> _parser = new MessageParser<PlayerVtuberFavorRewardMsg>(() => new PlayerVtuberFavorRewardMsg());

		private UnknownFieldSet _unknownFields;

		public const int RewardListFieldNumber = 1;

		private static readonly FieldCodec<PlayerVtuberFavorRewardMsgInfo> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<PlayerVtuberFavorRewardMsgInfo>)(PlayerVtuberFavorRewardMsgInfo.Parser));

		private readonly RepeatedField<PlayerVtuberFavorRewardMsgInfo> rewardList_ = new RepeatedField<PlayerVtuberFavorRewardMsgInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberFavorRewardMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((-935193495), (935193581))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberFavorRewardMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerVtuberFavorRewardMsgInfo> RewardList => rewardList_;

		[DebuggerNonUserCode]
		public PlayerVtuberFavorRewardMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerVtuberFavorRewardMsg(PlayerVtuberFavorRewardMsg other)
			: this()
		{
			rewardList_ = ((RepeatedField<PlayerVtuberFavorRewardMsgInfo>)(other.rewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerVtuberFavorRewardMsg Clone()
		{
			return new PlayerVtuberFavorRewardMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberFavorRewardMsg)(this)).Equals((PlayerVtuberFavorRewardMsg)(other as PlayerVtuberFavorRewardMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberFavorRewardMsg other)
		{
			int num = ((other != null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!((RepeatedField<PlayerVtuberFavorRewardMsgInfo>)(rewardList_)).Equals((RepeatedField<PlayerVtuberFavorRewardMsgInfo>)(other.rewardList_))) ? 4 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 3 : 1);
					break;
				case 0:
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
				default:
					num2 = 1;
					num2 ^= rewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_005b:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<PlayerVtuberFavorRewardMsgInfo>)(rewardList_)).WriteTo(ref output, (FieldCodec<PlayerVtuberFavorRewardMsgInfo>)(_repeated_rewardList_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
			}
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
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<PlayerVtuberFavorRewardMsgInfo>)(rewardList_)).CalculateSize((FieldCodec<PlayerVtuberFavorRewardMsgInfo>)(_repeated_rewardList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberFavorRewardMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<PlayerVtuberFavorRewardMsgInfo>)(rewardList_)).Add((IEnumerable<PlayerVtuberFavorRewardMsgInfo>)(other.rewardList_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<PlayerVtuberFavorRewardMsgInfo>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerVtuberFavorRewardMsgInfo>)(_repeated_rewardList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

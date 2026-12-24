namespace Vcm.Protocol
{
	public sealed class PlayerVtuberPersonalStoryInfo : IMessage<PlayerVtuberPersonalStoryInfo>, IMessage, IEquatable<PlayerVtuberPersonalStoryInfo>, IDeepCloneable<PlayerVtuberPersonalStoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberPersonalStoryInfo> _parser = new MessageParser<PlayerVtuberPersonalStoryInfo>(() => new PlayerVtuberPersonalStoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int PersonalStoryListFieldNumber = 2;

		private static readonly FieldCodec<PlayerVtuberPersonalStoryItem> _repeated_personalStoryList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<PlayerVtuberPersonalStoryItem>)(PlayerVtuberPersonalStoryItem.Parser));

		private readonly RepeatedField<PlayerVtuberPersonalStoryItem> personalStoryList_ = new RepeatedField<PlayerVtuberPersonalStoryItem>();

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberPersonalStoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[89];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberPersonalStoryInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerVtuberPersonalStoryItem> PersonalStoryList => personalStoryList_;

		[DebuggerNonUserCode]
		public PlayerVtuberPersonalStoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public PlayerVtuberPersonalStoryInfo(PlayerVtuberPersonalStoryInfo other)
			: this()
		{
			personalStoryList_ = ((RepeatedField<PlayerVtuberPersonalStoryItem>)(other.personalStoryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerVtuberPersonalStoryInfo Clone()
		{
			return new PlayerVtuberPersonalStoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberPersonalStoryInfo)(this)).Equals((PlayerVtuberPersonalStoryInfo)(other as PlayerVtuberPersonalStoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberPersonalStoryInfo other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 0 : 3);
					break;
				case 0:
					num = ((!((RepeatedField<PlayerVtuberPersonalStoryItem>)(personalStoryList_)).Equals((RepeatedField<PlayerVtuberPersonalStoryItem>)(other.personalStoryList_))) ? 2 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= personalStoryList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<PlayerVtuberPersonalStoryItem>)(personalStoryList_)).WriteTo(ref output, (FieldCodec<PlayerVtuberPersonalStoryItem>)(_repeated_personalStoryList_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
			}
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<PlayerVtuberPersonalStoryItem>)(personalStoryList_)).CalculateSize((FieldCodec<PlayerVtuberPersonalStoryItem>)(_repeated_personalStoryList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberPersonalStoryInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<PlayerVtuberPersonalStoryItem>)(personalStoryList_)).Add((IEnumerable<PlayerVtuberPersonalStoryItem>)(other.personalStoryList_));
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<PlayerVtuberPersonalStoryItem>)(personalStoryList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerVtuberPersonalStoryItem>)(_repeated_personalStoryList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)18) ? 3 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}

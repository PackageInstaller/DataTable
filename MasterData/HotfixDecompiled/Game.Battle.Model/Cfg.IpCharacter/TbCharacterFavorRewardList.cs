namespace Cfg.IpCharacter
{
	public sealed class TbCharacterFavorRewardList : IMessage<TbCharacterFavorRewardList>, IMessage, IEquatable<TbCharacterFavorRewardList>, IDeepCloneable<TbCharacterFavorRewardList>, IBufferMessage
	{
		private static readonly MessageParser<TbCharacterFavorRewardList> _parser = new MessageParser<TbCharacterFavorRewardList>(() => new TbCharacterFavorRewardList());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CFavorLevelReward> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.IpCharacter.CFavorLevelReward>)(Cfg.IpCharacter.CFavorLevelReward.Parser));

		private readonly RepeatedField<CFavorLevelReward> dataList_ = new RepeatedField<CFavorLevelReward>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCharacterFavorRewardList> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.TbCharacterFavorRewardList.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CFavorLevelReward> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCharacterFavorRewardList()
		{
		}

		[DebuggerNonUserCode]
		public TbCharacterFavorRewardList(TbCharacterFavorRewardList other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.IpCharacter.CFavorLevelReward>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCharacterFavorRewardList Clone()
		{
			return new TbCharacterFavorRewardList(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.TbCharacterFavorRewardList)(this)).Equals((Cfg.IpCharacter.TbCharacterFavorRewardList)(other as TbCharacterFavorRewardList));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCharacterFavorRewardList other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<Cfg.IpCharacter.CFavorLevelReward>)(dataList_)).Equals((RepeatedField<Cfg.IpCharacter.CFavorLevelReward>)(other.dataList_)) ? 4 : 2);
					break;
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0037;
					}
					break;
				}
				break;
				IL_0037:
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
				((RepeatedField<Cfg.IpCharacter.CFavorLevelReward>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CFavorLevelReward>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.IpCharacter.CFavorLevelReward>)(dataList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CFavorLevelReward>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbCharacterFavorRewardList other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.CFavorLevelReward>)(dataList_)).Add((IEnumerable<Cfg.IpCharacter.CFavorLevelReward>)(other.dataList_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)(10)) ? 3 : 1);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<Cfg.IpCharacter.CFavorLevelReward>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CFavorLevelReward>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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

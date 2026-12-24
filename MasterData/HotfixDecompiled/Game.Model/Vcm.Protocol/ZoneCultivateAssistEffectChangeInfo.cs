namespace Vcm.Protocol
{
	public sealed class ZoneCultivateAssistEffectChangeInfo : IMessage<ZoneCultivateAssistEffectChangeInfo>, IMessage, IEquatable<ZoneCultivateAssistEffectChangeInfo>, IDeepCloneable<ZoneCultivateAssistEffectChangeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateAssistEffectChangeInfo> _parser = new MessageParser<ZoneCultivateAssistEffectChangeInfo>(() => new ZoneCultivateAssistEffectChangeInfo());

		private UnknownFieldSet _unknownFields;

		public const int CardListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_cardList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> cardList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateAssistEffectChangeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[76];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateAssistEffectChangeInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> CardList => cardList_;

		[DebuggerNonUserCode]
		public ZoneCultivateAssistEffectChangeInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateAssistEffectChangeInfo(ZoneCultivateAssistEffectChangeInfo other)
			: this()
		{
			cardList_ = ((RepeatedField<int>)(other.cardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateAssistEffectChangeInfo Clone()
		{
			return new ZoneCultivateAssistEffectChangeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateAssistEffectChangeInfo)(this)).Equals((ZoneCultivateAssistEffectChangeInfo)(other as ZoneCultivateAssistEffectChangeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateAssistEffectChangeInfo other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (((RepeatedField<int>)(cardList_)).Equals((RepeatedField<int>)(other.cardList_)) ? 2 : 3);
					break;
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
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
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (cardList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0064:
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
				default:
					((RepeatedField<int>)(cardList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_cardList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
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
					num2 += ((RepeatedField<int>)(cardList_)).CalculateSize((FieldCodec<int>)(_repeated_cardList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateAssistEffectChangeInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(cardList_)).Add((IEnumerable<int>)(other.cardList_));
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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						((RepeatedField<int>)(cardList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_cardList_codec));
						break;
					case 1:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 2;
							continue;
						}
						goto IL_00ae;
					default:
						if (num2 != (uint)8)
						{
							num = 1;
							continue;
						}
						goto IL_00ae;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00ae:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}

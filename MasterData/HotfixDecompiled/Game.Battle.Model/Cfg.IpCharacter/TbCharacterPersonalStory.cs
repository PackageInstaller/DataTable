namespace Cfg.IpCharacter
{
	public sealed class TbCharacterPersonalStory : IMessage<TbCharacterPersonalStory>, IMessage, IEquatable<TbCharacterPersonalStory>, IDeepCloneable<TbCharacterPersonalStory>, IBufferMessage
	{
		private static readonly MessageParser<TbCharacterPersonalStory> _parser = new MessageParser<TbCharacterPersonalStory>(() => new TbCharacterPersonalStory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacterPersonalStory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.IpCharacter.CCharacterPersonalStory>)(Cfg.IpCharacter.CCharacterPersonalStory.Parser));

		private readonly RepeatedField<CCharacterPersonalStory> dataList_ = new RepeatedField<CCharacterPersonalStory>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCharacterPersonalStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[35];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.TbCharacterPersonalStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacterPersonalStory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCharacterPersonalStory()
		{
		}

		[DebuggerNonUserCode]
		public TbCharacterPersonalStory(TbCharacterPersonalStory other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.IpCharacter.CCharacterPersonalStory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCharacterPersonalStory Clone()
		{
			return new TbCharacterPersonalStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.TbCharacterPersonalStory)(this)).Equals((Cfg.IpCharacter.TbCharacterPersonalStory)(other as TbCharacterPersonalStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCharacterPersonalStory other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (((RepeatedField<Cfg.IpCharacter.CCharacterPersonalStory>)(dataList_)).Equals((RepeatedField<Cfg.IpCharacter.CCharacterPersonalStory>)(other.dataList_)) ? 4 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 3 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_001e:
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
				default:
					((RepeatedField<Cfg.IpCharacter.CCharacterPersonalStory>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CCharacterPersonalStory>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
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
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.IpCharacter.CCharacterPersonalStory>)(dataList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CCharacterPersonalStory>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCharacterPersonalStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.CCharacterPersonalStory>)(dataList_)).Add((IEnumerable<Cfg.IpCharacter.CCharacterPersonalStory>)(other.dataList_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						((RepeatedField<Cfg.IpCharacter.CCharacterPersonalStory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CCharacterPersonalStory>)(_repeated_dataList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}

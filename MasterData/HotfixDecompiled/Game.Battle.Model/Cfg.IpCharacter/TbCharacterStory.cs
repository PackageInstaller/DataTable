namespace Cfg.IpCharacter
{
	public sealed class TbCharacterStory : IMessage<TbCharacterStory>, IMessage, IEquatable<TbCharacterStory>, IDeepCloneable<TbCharacterStory>, IBufferMessage
	{
		private static readonly MessageParser<TbCharacterStory> _parser = new MessageParser<TbCharacterStory>(() => new TbCharacterStory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacterStory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.IpCharacter.CCharacterStory>)(Cfg.IpCharacter.CCharacterStory.Parser));

		private readonly RepeatedField<CCharacterStory> dataList_ = new RepeatedField<CCharacterStory>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCharacterStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[37];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.TbCharacterStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacterStory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCharacterStory()
		{
		}

		[DebuggerNonUserCode]
		public TbCharacterStory(TbCharacterStory other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.IpCharacter.CCharacterStory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCharacterStory Clone()
		{
			return new TbCharacterStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.TbCharacterStory)(this)).Equals((Cfg.IpCharacter.TbCharacterStory)(other as TbCharacterStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCharacterStory other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.IpCharacter.CCharacterStory>)(dataList_)).Equals((RepeatedField<Cfg.IpCharacter.CCharacterStory>)(other.dataList_))) ? 2 : 0);
					break;
				case 5:
					num = ((other == this) ? 4 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0042;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0042:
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
					((RepeatedField<Cfg.IpCharacter.CCharacterStory>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CCharacterStory>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.IpCharacter.CCharacterStory>)(dataList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CCharacterStory>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCharacterStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.CCharacterStory>)(dataList_)).Add((IEnumerable<Cfg.IpCharacter.CCharacterStory>)(other.dataList_));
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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
					case 1:
						((RepeatedField<Cfg.IpCharacter.CCharacterStory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CCharacterStory>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

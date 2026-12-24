namespace Cfg.IpCharacter
{
	public sealed class TbCharacterDetail : IMessage<TbCharacterDetail>, IMessage, IEquatable<TbCharacterDetail>, IDeepCloneable<TbCharacterDetail>, IBufferMessage
	{
		private static readonly MessageParser<TbCharacterDetail> _parser = new MessageParser<TbCharacterDetail>(() => new TbCharacterDetail());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacterDetail> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.IpCharacter.CCharacterDetail>)(Cfg.IpCharacter.CCharacterDetail.Parser));

		private readonly RepeatedField<CCharacterDetail> dataList_ = new RepeatedField<CCharacterDetail>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCharacterDetail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.TbCharacterDetail.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacterDetail> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCharacterDetail()
		{
		}

		[DebuggerNonUserCode]
		public TbCharacterDetail(TbCharacterDetail other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.IpCharacter.CCharacterDetail>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCharacterDetail Clone()
		{
			return new TbCharacterDetail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.TbCharacterDetail)(this)).Equals((Cfg.IpCharacter.TbCharacterDetail)(other as TbCharacterDetail));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCharacterDetail other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (((RepeatedField<Cfg.IpCharacter.CCharacterDetail>)(dataList_)).Equals((RepeatedField<Cfg.IpCharacter.CCharacterDetail>)(other.dataList_)) ? 1 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 2 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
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
				((RepeatedField<Cfg.IpCharacter.CCharacterDetail>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CCharacterDetail>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.IpCharacter.CCharacterDetail>)(dataList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CCharacterDetail>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbCharacterDetail other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.CCharacterDetail>)(dataList_)).Add((IEnumerable<Cfg.IpCharacter.CCharacterDetail>)(other.dataList_));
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
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<Cfg.IpCharacter.CCharacterDetail>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CCharacterDetail>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}

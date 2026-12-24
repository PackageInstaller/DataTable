namespace Cfg.Style
{
	public sealed class TBCharacterSkill : IMessage<TBCharacterSkill>, IMessage, IEquatable<TBCharacterSkill>, IDeepCloneable<TBCharacterSkill>, IBufferMessage
	{
		private static readonly MessageParser<TBCharacterSkill> _parser = new MessageParser<TBCharacterSkill>(() => new TBCharacterSkill());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacterSkill> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Style.CCharacterSkill>)(Cfg.Style.CCharacterSkill.Parser));

		private readonly RepeatedField<CCharacterSkill> dataList_ = new RepeatedField<CCharacterSkill>();

		[DebuggerNonUserCode]
		public static MessageParser<TBCharacterSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStyleReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Style.TBCharacterSkill.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacterSkill> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBCharacterSkill()
		{
		}

		[DebuggerNonUserCode]
		public TBCharacterSkill(TBCharacterSkill other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Style.CCharacterSkill>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBCharacterSkill Clone()
		{
			return new TBCharacterSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Style.TBCharacterSkill)(this)).Equals((Cfg.Style.TBCharacterSkill)(other as TBCharacterSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBCharacterSkill other)
		{
			int num = ((other != null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				case 3:
					num = ((!((RepeatedField<Cfg.Style.CCharacterSkill>)(dataList_)).Equals((RepeatedField<Cfg.Style.CCharacterSkill>)(other.dataList_))) ? 5 : 2);
					break;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0053;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0053:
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
				((RepeatedField<Cfg.Style.CCharacterSkill>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Style.CCharacterSkill>)(_repeated_dataList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Style.CCharacterSkill>)(dataList_)).CalculateSize((FieldCodec<Cfg.Style.CCharacterSkill>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBCharacterSkill other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Style.CCharacterSkill>)(dataList_)).Add((IEnumerable<Cfg.Style.CCharacterSkill>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((RepeatedField<Cfg.Style.CCharacterSkill>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Style.CCharacterSkill>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

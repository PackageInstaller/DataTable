namespace Cfg.Passiveskill
{
	public sealed class TBPassiveSkill : IMessage<TBPassiveSkill>, IMessage, IEquatable<TBPassiveSkill>, IDeepCloneable<TBPassiveSkill>, IBufferMessage
	{
		private static readonly MessageParser<TBPassiveSkill> _parser = new MessageParser<TBPassiveSkill>(() => new TBPassiveSkill());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<PassiveSkill> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Passiveskill.PassiveSkill>)(Cfg.Passiveskill.PassiveSkill.Parser));

		private readonly RepeatedField<PassiveSkill> dataList_ = new RepeatedField<PassiveSkill>();

		[DebuggerNonUserCode]
		public static MessageParser<TBPassiveSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.TBPassiveSkill.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<PassiveSkill> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBPassiveSkill()
		{
		}

		[DebuggerNonUserCode]
		public TBPassiveSkill(TBPassiveSkill other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Passiveskill.PassiveSkill>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBPassiveSkill Clone()
		{
			return new TBPassiveSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.TBPassiveSkill)(this)).Equals((Cfg.Passiveskill.TBPassiveSkill)(other as TBPassiveSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBPassiveSkill other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<Cfg.Passiveskill.PassiveSkill>)(dataList_)).Equals((RepeatedField<Cfg.Passiveskill.PassiveSkill>)(other.dataList_))) ? 5 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 0 : 3);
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
					((RepeatedField<Cfg.Passiveskill.PassiveSkill>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.PassiveSkill>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Passiveskill.PassiveSkill>)(dataList_)).CalculateSize((FieldCodec<Cfg.Passiveskill.PassiveSkill>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TBPassiveSkill other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Passiveskill.PassiveSkill>)(dataList_)).Add((IEnumerable<Cfg.Passiveskill.PassiveSkill>)(other.dataList_));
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
					case 1:
						((RepeatedField<Cfg.Passiveskill.PassiveSkill>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.PassiveSkill>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
					case 3:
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

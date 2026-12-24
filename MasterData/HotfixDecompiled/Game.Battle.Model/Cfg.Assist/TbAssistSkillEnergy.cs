namespace Cfg.Assist
{
	public sealed class TbAssistSkillEnergy : IMessage<TbAssistSkillEnergy>, IMessage, IEquatable<TbAssistSkillEnergy>, IDeepCloneable<TbAssistSkillEnergy>, IBufferMessage
	{
		private static readonly MessageParser<TbAssistSkillEnergy> _parser = new MessageParser<TbAssistSkillEnergy>(() => new TbAssistSkillEnergy());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CAssistSkillEnergy> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CAssistSkillEnergy>)(CAssistSkillEnergy.Parser));

		private readonly RepeatedField<CAssistSkillEnergy> dataList_ = new RepeatedField<CAssistSkillEnergy>();

		[DebuggerNonUserCode]
		public static MessageParser<TbAssistSkillEnergy> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbAssistSkillEnergy.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CAssistSkillEnergy> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbAssistSkillEnergy()
		{
		}

		[DebuggerNonUserCode]
		public TbAssistSkillEnergy(TbAssistSkillEnergy other)
			: this()
		{
			dataList_ = ((RepeatedField<CAssistSkillEnergy>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbAssistSkillEnergy Clone()
		{
			return new TbAssistSkillEnergy(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbAssistSkillEnergy)(this)).Equals((TbAssistSkillEnergy)(other as TbAssistSkillEnergy));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbAssistSkillEnergy other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((other != this) ? 5 : 4);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<CAssistSkillEnergy>)(dataList_)).Equals((RepeatedField<CAssistSkillEnergy>)(other.dataList_)) ? 0 : 3);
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0043;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0043:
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
					((RepeatedField<CAssistSkillEnergy>)(dataList_)).WriteTo(ref output, (FieldCodec<CAssistSkillEnergy>)(_repeated_dataList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<CAssistSkillEnergy>)(dataList_)).CalculateSize((FieldCodec<CAssistSkillEnergy>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbAssistSkillEnergy other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CAssistSkillEnergy>)(dataList_)).Add((IEnumerable<CAssistSkillEnergy>)(other.dataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<CAssistSkillEnergy>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CAssistSkillEnergy>)(_repeated_dataList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}

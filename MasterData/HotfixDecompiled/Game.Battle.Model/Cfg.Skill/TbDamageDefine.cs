namespace Cfg.Skill
{
	public sealed class TbDamageDefine : IMessage<TbDamageDefine>, IMessage, IEquatable<TbDamageDefine>, IDeepCloneable<TbDamageDefine>, IBufferMessage
	{
		private static readonly MessageParser<TbDamageDefine> _parser = new MessageParser<TbDamageDefine>(() => new TbDamageDefine());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CDamageDefine> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Skill.CDamageDefine>)(Cfg.Skill.CDamageDefine.Parser));

		private readonly RepeatedField<CDamageDefine> dataList_ = new RepeatedField<CDamageDefine>();

		[DebuggerNonUserCode]
		public static MessageParser<TbDamageDefine> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSkillReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Skill.TbDamageDefine.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CDamageDefine> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbDamageDefine()
		{
		}

		[DebuggerNonUserCode]
		public TbDamageDefine(TbDamageDefine other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Skill.CDamageDefine>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbDamageDefine Clone()
		{
			return new TbDamageDefine(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Skill.TbDamageDefine)(this)).Equals((Cfg.Skill.TbDamageDefine)(other as TbDamageDefine));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbDamageDefine other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Skill.CDamageDefine>)(dataList_)).Equals((RepeatedField<Cfg.Skill.CDamageDefine>)(other.dataList_)) ? 0 : 1);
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
				default:
					((RepeatedField<Cfg.Skill.CDamageDefine>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Skill.CDamageDefine>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Skill.CDamageDefine>)(dataList_)).CalculateSize((FieldCodec<Cfg.Skill.CDamageDefine>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbDamageDefine other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Skill.CDamageDefine>)(dataList_)).Add((IEnumerable<Cfg.Skill.CDamageDefine>)(other.dataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 1);
						continue;
					case 2:
						((RepeatedField<Cfg.Skill.CDamageDefine>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Skill.CDamageDefine>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

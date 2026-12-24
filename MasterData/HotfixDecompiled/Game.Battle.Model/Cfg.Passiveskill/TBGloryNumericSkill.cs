namespace Cfg.Passiveskill
{
	public sealed class TBGloryNumericSkill : IMessage<TBGloryNumericSkill>, IMessage, IEquatable<TBGloryNumericSkill>, IDeepCloneable<TBGloryNumericSkill>, IBufferMessage
	{
		private static readonly MessageParser<TBGloryNumericSkill> _parser = new MessageParser<TBGloryNumericSkill>(() => new TBGloryNumericSkill());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CGloryNumericSkill> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Passiveskill.CGloryNumericSkill>)(Cfg.Passiveskill.CGloryNumericSkill.Parser));

		private readonly RepeatedField<CGloryNumericSkill> dataList_ = new RepeatedField<CGloryNumericSkill>();

		[DebuggerNonUserCode]
		public static MessageParser<TBGloryNumericSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.TBGloryNumericSkill.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CGloryNumericSkill> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBGloryNumericSkill()
		{
		}

		[DebuggerNonUserCode]
		public TBGloryNumericSkill(TBGloryNumericSkill other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Passiveskill.CGloryNumericSkill>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBGloryNumericSkill Clone()
		{
			return new TBGloryNumericSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.TBGloryNumericSkill)(this)).Equals((Cfg.Passiveskill.TBGloryNumericSkill)(other as TBGloryNumericSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBGloryNumericSkill other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Passiveskill.CGloryNumericSkill>)(dataList_)).Equals((RepeatedField<Cfg.Passiveskill.CGloryNumericSkill>)(other.dataList_)) ? 0 : 2);
					break;
				case 1:
					num = ((other == this) ? 4 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004a:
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
				((RepeatedField<Cfg.Passiveskill.CGloryNumericSkill>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.CGloryNumericSkill>)(_repeated_dataList_codec));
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Passiveskill.CGloryNumericSkill>)(dataList_)).CalculateSize((FieldCodec<Cfg.Passiveskill.CGloryNumericSkill>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0044;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0044:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBGloryNumericSkill other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Passiveskill.CGloryNumericSkill>)(dataList_)).Add((IEnumerable<Cfg.Passiveskill.CGloryNumericSkill>)(other.dataList_));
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
					case 1:
						((RepeatedField<Cfg.Passiveskill.CGloryNumericSkill>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.CGloryNumericSkill>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}

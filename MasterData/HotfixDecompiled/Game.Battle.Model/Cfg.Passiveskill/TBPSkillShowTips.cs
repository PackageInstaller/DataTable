namespace Cfg.Passiveskill
{
	public sealed class TBPSkillShowTips : IMessage<TBPSkillShowTips>, IMessage, IEquatable<TBPSkillShowTips>, IDeepCloneable<TBPSkillShowTips>, IBufferMessage
	{
		private static readonly MessageParser<TBPSkillShowTips> _parser = new MessageParser<TBPSkillShowTips>(() => new TBPSkillShowTips());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CPSkillShowTips> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Passiveskill.CPSkillShowTips>)(Cfg.Passiveskill.CPSkillShowTips.Parser));

		private readonly RepeatedField<CPSkillShowTips> dataList_ = new RepeatedField<CPSkillShowTips>();

		[DebuggerNonUserCode]
		public static MessageParser<TBPSkillShowTips> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[ExprUtility.Xor((1470916642), (1470916667))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.TBPSkillShowTips.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CPSkillShowTips> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBPSkillShowTips()
		{
		}

		[DebuggerNonUserCode]
		public TBPSkillShowTips(TBPSkillShowTips other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Passiveskill.CPSkillShowTips>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBPSkillShowTips Clone()
		{
			return new TBPSkillShowTips(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.TBPSkillShowTips)(this)).Equals((Cfg.Passiveskill.TBPSkillShowTips)(other as TBPSkillShowTips));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBPSkillShowTips other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 4 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<Cfg.Passiveskill.CPSkillShowTips>)(dataList_)).Equals((RepeatedField<Cfg.Passiveskill.CPSkillShowTips>)(other.dataList_))) ? 2 : 0);
					break;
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_004b;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004b:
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
					((RepeatedField<Cfg.Passiveskill.CPSkillShowTips>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.CPSkillShowTips>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Passiveskill.CPSkillShowTips>)(dataList_)).CalculateSize((FieldCodec<Cfg.Passiveskill.CPSkillShowTips>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBPSkillShowTips other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Passiveskill.CPSkillShowTips>)(dataList_)).Add((IEnumerable<Cfg.Passiveskill.CPSkillShowTips>)(other.dataList_));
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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
					case 1:
						((RepeatedField<Cfg.Passiveskill.CPSkillShowTips>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.CPSkillShowTips>)(_repeated_dataList_codec));
						break;
					case 3:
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

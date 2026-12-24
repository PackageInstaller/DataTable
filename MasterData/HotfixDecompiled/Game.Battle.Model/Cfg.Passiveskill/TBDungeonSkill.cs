namespace Cfg.Passiveskill
{
	public sealed class TBDungeonSkill : IMessage<TBDungeonSkill>, IMessage, IEquatable<TBDungeonSkill>, IDeepCloneable<TBDungeonSkill>, IBufferMessage
	{
		private static readonly MessageParser<TBDungeonSkill> _parser = new MessageParser<TBDungeonSkill>(() => new TBDungeonSkill());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CDungeonSkill> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Passiveskill.CDungeonSkill>)(Cfg.Passiveskill.CDungeonSkill.Parser));

		private readonly RepeatedField<CDungeonSkill> dataList_ = new RepeatedField<CDungeonSkill>();

		[DebuggerNonUserCode]
		public static MessageParser<TBDungeonSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.TBDungeonSkill.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CDungeonSkill> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBDungeonSkill()
		{
		}

		[DebuggerNonUserCode]
		public TBDungeonSkill(TBDungeonSkill other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Passiveskill.CDungeonSkill>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBDungeonSkill Clone()
		{
			return new TBDungeonSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.TBDungeonSkill)(this)).Equals((Cfg.Passiveskill.TBDungeonSkill)(other as TBDungeonSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBDungeonSkill other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 1 : 0);
					break;
				case 1:
					num = (((RepeatedField<Cfg.Passiveskill.CDungeonSkill>)(dataList_)).Equals((RepeatedField<Cfg.Passiveskill.CDungeonSkill>)(other.dataList_)) ? 2 : 3);
					break;
				case 0:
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
				default:
					((RepeatedField<Cfg.Passiveskill.CDungeonSkill>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.CDungeonSkill>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Passiveskill.CDungeonSkill>)(dataList_)).CalculateSize((FieldCodec<Cfg.Passiveskill.CDungeonSkill>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0059;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0059:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBDungeonSkill other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Passiveskill.CDungeonSkill>)(dataList_)).Add((IEnumerable<Cfg.Passiveskill.CDungeonSkill>)(other.dataList_));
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
						((RepeatedField<Cfg.Passiveskill.CDungeonSkill>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.CDungeonSkill>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 1);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

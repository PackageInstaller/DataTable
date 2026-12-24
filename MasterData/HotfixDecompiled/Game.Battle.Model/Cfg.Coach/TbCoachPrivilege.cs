namespace Cfg.Coach
{
	public sealed class TbCoachPrivilege : IMessage<TbCoachPrivilege>, IMessage, IEquatable<TbCoachPrivilege>, IDeepCloneable<TbCoachPrivilege>, IBufferMessage
	{
		private static readonly MessageParser<TbCoachPrivilege> _parser = new MessageParser<TbCoachPrivilege>(() => new TbCoachPrivilege());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCoachPrivilege> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Coach.CCoachPrivilege>)(Cfg.Coach.CCoachPrivilege.Parser));

		private readonly RepeatedField<CCoachPrivilege> dataList_ = new RepeatedField<CCoachPrivilege>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCoachPrivilege> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.TbCoachPrivilege.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCoachPrivilege> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCoachPrivilege()
		{
		}

		[DebuggerNonUserCode]
		public TbCoachPrivilege(TbCoachPrivilege other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Coach.CCoachPrivilege>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCoachPrivilege Clone()
		{
			return new TbCoachPrivilege(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.TbCoachPrivilege)(this)).Equals((Cfg.Coach.TbCoachPrivilege)(other as TbCoachPrivilege));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCoachPrivilege other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 4 : 2);
					break;
				case 4:
					num = ((!((RepeatedField<Cfg.Coach.CCoachPrivilege>)(dataList_)).Equals((RepeatedField<Cfg.Coach.CCoachPrivilege>)(other.dataList_))) ? 5 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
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
						goto IL_005c;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_005c:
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
				((RepeatedField<Cfg.Coach.CCoachPrivilege>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Coach.CCoachPrivilege>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Coach.CCoachPrivilege>)(dataList_)).CalculateSize((FieldCodec<Cfg.Coach.CCoachPrivilege>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbCoachPrivilege other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Coach.CCoachPrivilege>)(dataList_)).Add((IEnumerable<Cfg.Coach.CCoachPrivilege>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 2 : 1);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<Cfg.Coach.CCoachPrivilege>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Coach.CCoachPrivilege>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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

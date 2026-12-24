namespace Cfg.Myidol
{
	public sealed class TbStreamerLetterTagID : IMessage<TbStreamerLetterTagID>, IMessage, IEquatable<TbStreamerLetterTagID>, IDeepCloneable<TbStreamerLetterTagID>, IBufferMessage
	{
		private static readonly MessageParser<TbStreamerLetterTagID> _parser = new MessageParser<TbStreamerLetterTagID>(() => new TbStreamerLetterTagID());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CStreamerLetterTagID> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Myidol.CStreamerLetterTagID>)(Cfg.Myidol.CStreamerLetterTagID.Parser));

		private readonly RepeatedField<CStreamerLetterTagID> dataList_ = new RepeatedField<CStreamerLetterTagID>();

		[DebuggerNonUserCode]
		public static MessageParser<TbStreamerLetterTagID> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Myidol.TbStreamerLetterTagID.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CStreamerLetterTagID> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbStreamerLetterTagID()
		{
		}

		[DebuggerNonUserCode]
		public TbStreamerLetterTagID(TbStreamerLetterTagID other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Myidol.CStreamerLetterTagID>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbStreamerLetterTagID Clone()
		{
			return new TbStreamerLetterTagID(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Myidol.TbStreamerLetterTagID)(this)).Equals((Cfg.Myidol.TbStreamerLetterTagID)(other as TbStreamerLetterTagID));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbStreamerLetterTagID other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.Myidol.CStreamerLetterTagID>)(dataList_)).Equals((RepeatedField<Cfg.Myidol.CStreamerLetterTagID>)(other.dataList_))) ? 2 : 4);
					break;
				case 5:
					num = ((other == this) ? 0 : 1);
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004b;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
					((RepeatedField<Cfg.Myidol.CStreamerLetterTagID>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Myidol.CStreamerLetterTagID>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Myidol.CStreamerLetterTagID>)(dataList_)).CalculateSize((FieldCodec<Cfg.Myidol.CStreamerLetterTagID>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbStreamerLetterTagID other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Myidol.CStreamerLetterTagID>)(dataList_)).Add((IEnumerable<Cfg.Myidol.CStreamerLetterTagID>)(other.dataList_));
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
						((RepeatedField<Cfg.Myidol.CStreamerLetterTagID>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Myidol.CStreamerLetterTagID>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

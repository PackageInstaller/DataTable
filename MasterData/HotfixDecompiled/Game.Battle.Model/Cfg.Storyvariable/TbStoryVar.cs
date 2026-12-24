namespace Cfg.Storyvariable
{
	public sealed class TbStoryVar : IMessage<TbStoryVar>, IMessage, IEquatable<TbStoryVar>, IDeepCloneable<TbStoryVar>, IBufferMessage
	{
		private static readonly MessageParser<TbStoryVar> _parser = new MessageParser<TbStoryVar>(() => new TbStoryVar());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CStoryVar> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Storyvariable.CStoryVar>)(Cfg.Storyvariable.CStoryVar.Parser));

		private readonly RepeatedField<CStoryVar> dataList_ = new RepeatedField<CStoryVar>();

		[DebuggerNonUserCode]
		public static MessageParser<TbStoryVar> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryvariableReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyvariable.TbStoryVar.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CStoryVar> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbStoryVar()
		{
		}

		[DebuggerNonUserCode]
		public TbStoryVar(TbStoryVar other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Storyvariable.CStoryVar>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbStoryVar Clone()
		{
			return new TbStoryVar(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyvariable.TbStoryVar)(this)).Equals((Cfg.Storyvariable.TbStoryVar)(other as TbStoryVar));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbStoryVar other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<Cfg.Storyvariable.CStoryVar>)(dataList_)).Equals((RepeatedField<Cfg.Storyvariable.CStoryVar>)(other.dataList_)) ? 5 : 1);
					break;
				case 0:
					num = ((other != this) ? 2 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
						goto IL_003a;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_003a:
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
					((RepeatedField<Cfg.Storyvariable.CStoryVar>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Storyvariable.CStoryVar>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Storyvariable.CStoryVar>)(dataList_)).CalculateSize((FieldCodec<Cfg.Storyvariable.CStoryVar>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbStoryVar other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Storyvariable.CStoryVar>)(dataList_)).Add((IEnumerable<Cfg.Storyvariable.CStoryVar>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<Cfg.Storyvariable.CStoryVar>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Storyvariable.CStoryVar>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}

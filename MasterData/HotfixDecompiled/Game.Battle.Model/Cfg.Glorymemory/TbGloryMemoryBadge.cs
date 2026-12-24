namespace Cfg.Glorymemory
{
	public sealed class TbGloryMemoryBadge : IMessage<TbGloryMemoryBadge>, IMessage, IEquatable<TbGloryMemoryBadge>, IDeepCloneable<TbGloryMemoryBadge>, IBufferMessage
	{
		private static readonly MessageParser<TbGloryMemoryBadge> _parser = new MessageParser<TbGloryMemoryBadge>(() => new TbGloryMemoryBadge());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CGloryMemoryBadge> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Glorymemory.CGloryMemoryBadge>)(Cfg.Glorymemory.CGloryMemoryBadge.Parser));

		private readonly RepeatedField<CGloryMemoryBadge> dataList_ = new RepeatedField<CGloryMemoryBadge>();

		[DebuggerNonUserCode]
		public static MessageParser<TbGloryMemoryBadge> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Glorymemory.TbGloryMemoryBadge.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CGloryMemoryBadge> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbGloryMemoryBadge()
		{
		}

		[DebuggerNonUserCode]
		public TbGloryMemoryBadge(TbGloryMemoryBadge other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Glorymemory.CGloryMemoryBadge>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbGloryMemoryBadge Clone()
		{
			return new TbGloryMemoryBadge(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Glorymemory.TbGloryMemoryBadge)(this)).Equals((Cfg.Glorymemory.TbGloryMemoryBadge)(other as TbGloryMemoryBadge));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbGloryMemoryBadge other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Glorymemory.CGloryMemoryBadge>)(dataList_)).Equals((RepeatedField<Cfg.Glorymemory.CGloryMemoryBadge>)(other.dataList_)) ? 0 : 5);
					break;
				case 4:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 4 : 3);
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0052;
					}
					break;
				}
				break;
				IL_0052:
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
				((RepeatedField<Cfg.Glorymemory.CGloryMemoryBadge>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Glorymemory.CGloryMemoryBadge>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Glorymemory.CGloryMemoryBadge>)(dataList_)).CalculateSize((FieldCodec<Cfg.Glorymemory.CGloryMemoryBadge>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbGloryMemoryBadge other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Glorymemory.CGloryMemoryBadge>)(dataList_)).Add((IEnumerable<Cfg.Glorymemory.CGloryMemoryBadge>)(other.dataList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					case 3:
						((RepeatedField<Cfg.Glorymemory.CGloryMemoryBadge>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Glorymemory.CGloryMemoryBadge>)(_repeated_dataList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

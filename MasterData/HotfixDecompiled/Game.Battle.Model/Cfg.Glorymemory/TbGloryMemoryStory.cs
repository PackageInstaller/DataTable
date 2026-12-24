namespace Cfg.Glorymemory
{
	public sealed class TbGloryMemoryStory : IMessage<TbGloryMemoryStory>, IMessage, IEquatable<TbGloryMemoryStory>, IDeepCloneable<TbGloryMemoryStory>, IBufferMessage
	{
		private static readonly MessageParser<TbGloryMemoryStory> _parser = new MessageParser<TbGloryMemoryStory>(() => new TbGloryMemoryStory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CGloryMemoryStory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Glorymemory.CGloryMemoryStory>)(Cfg.Glorymemory.CGloryMemoryStory.Parser));

		private readonly RepeatedField<CGloryMemoryStory> dataList_ = new RepeatedField<CGloryMemoryStory>();

		[DebuggerNonUserCode]
		public static MessageParser<TbGloryMemoryStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Glorymemory.TbGloryMemoryStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CGloryMemoryStory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbGloryMemoryStory()
		{
		}

		[DebuggerNonUserCode]
		public TbGloryMemoryStory(TbGloryMemoryStory other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Glorymemory.CGloryMemoryStory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbGloryMemoryStory Clone()
		{
			return new TbGloryMemoryStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Glorymemory.TbGloryMemoryStory)(this)).Equals((Cfg.Glorymemory.TbGloryMemoryStory)(other as TbGloryMemoryStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbGloryMemoryStory other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.Glorymemory.CGloryMemoryStory>)(dataList_)).Equals((RepeatedField<Cfg.Glorymemory.CGloryMemoryStory>)(other.dataList_))) ? 3 : 5);
					break;
				case 2:
					num = ((other == this) ? 0 : 1);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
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
					((RepeatedField<Cfg.Glorymemory.CGloryMemoryStory>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Glorymemory.CGloryMemoryStory>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Glorymemory.CGloryMemoryStory>)(dataList_)).CalculateSize((FieldCodec<Cfg.Glorymemory.CGloryMemoryStory>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbGloryMemoryStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Glorymemory.CGloryMemoryStory>)(dataList_)).Add((IEnumerable<Cfg.Glorymemory.CGloryMemoryStory>)(other.dataList_));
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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((RepeatedField<Cfg.Glorymemory.CGloryMemoryStory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Glorymemory.CGloryMemoryStory>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Vtuberchallenge
{
	public sealed class TbVtuberGloryMemory : IMessage<TbVtuberGloryMemory>, IMessage, IEquatable<TbVtuberGloryMemory>, IDeepCloneable<TbVtuberGloryMemory>, IBufferMessage
	{
		private static readonly MessageParser<TbVtuberGloryMemory> _parser = new MessageParser<TbVtuberGloryMemory>(() => new TbVtuberGloryMemory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CVtuberGloryMemory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CVtuberGloryMemory>)(CVtuberGloryMemory.Parser));

		private readonly RepeatedField<CVtuberGloryMemory> dataList_ = new RepeatedField<CVtuberGloryMemory>();

		[DebuggerNonUserCode]
		public static MessageParser<TbVtuberGloryMemory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbVtuberGloryMemory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CVtuberGloryMemory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbVtuberGloryMemory()
		{
		}

		[DebuggerNonUserCode]
		public TbVtuberGloryMemory(TbVtuberGloryMemory other)
			: this()
		{
			dataList_ = ((RepeatedField<CVtuberGloryMemory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbVtuberGloryMemory Clone()
		{
			return new TbVtuberGloryMemory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbVtuberGloryMemory)(this)).Equals((TbVtuberGloryMemory)(other as TbVtuberGloryMemory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbVtuberGloryMemory other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<CVtuberGloryMemory>)(dataList_)).Equals((RepeatedField<CVtuberGloryMemory>)(other.dataList_)) ? 0 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 2 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0064:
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
					((RepeatedField<CVtuberGloryMemory>)(dataList_)).WriteTo(ref output, (FieldCodec<CVtuberGloryMemory>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CVtuberGloryMemory>)(dataList_)).CalculateSize((FieldCodec<CVtuberGloryMemory>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbVtuberGloryMemory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CVtuberGloryMemory>)(dataList_)).Add((IEnumerable<CVtuberGloryMemory>)(other.dataList_));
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((RepeatedField<CVtuberGloryMemory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CVtuberGloryMemory>)(_repeated_dataList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}

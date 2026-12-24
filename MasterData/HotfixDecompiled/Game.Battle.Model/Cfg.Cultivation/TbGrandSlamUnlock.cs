namespace Cfg.Cultivation
{
	public sealed class TbGrandSlamUnlock : IMessage<TbGrandSlamUnlock>, IMessage, IEquatable<TbGrandSlamUnlock>, IDeepCloneable<TbGrandSlamUnlock>, IBufferMessage
	{
		private static readonly MessageParser<TbGrandSlamUnlock> _parser = new MessageParser<TbGrandSlamUnlock>(() => new TbGrandSlamUnlock());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CGrandSlamUnlock> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CGrandSlamUnlock>)(CGrandSlamUnlock.Parser));

		private readonly RepeatedField<CGrandSlamUnlock> dataList_ = new RepeatedField<CGrandSlamUnlock>();

		[DebuggerNonUserCode]
		public static MessageParser<TbGrandSlamUnlock> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[116];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbGrandSlamUnlock.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CGrandSlamUnlock> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbGrandSlamUnlock()
		{
		}

		[DebuggerNonUserCode]
		public TbGrandSlamUnlock(TbGrandSlamUnlock other)
			: this()
		{
			dataList_ = ((RepeatedField<CGrandSlamUnlock>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbGrandSlamUnlock Clone()
		{
			return new TbGrandSlamUnlock(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbGrandSlamUnlock)(this)).Equals((TbGrandSlamUnlock)(other as TbGrandSlamUnlock));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbGrandSlamUnlock other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<CGrandSlamUnlock>)(dataList_)).Equals((RepeatedField<CGrandSlamUnlock>)(other.dataList_))) ? 5 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 2 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_005b:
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
					((RepeatedField<CGrandSlamUnlock>)(dataList_)).WriteTo(ref output, (FieldCodec<CGrandSlamUnlock>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CGrandSlamUnlock>)(dataList_)).CalculateSize((FieldCodec<CGrandSlamUnlock>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbGrandSlamUnlock other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CGrandSlamUnlock>)(dataList_)).Add((IEnumerable<CGrandSlamUnlock>)(other.dataList_));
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
					case 3:
						((RepeatedField<CGrandSlamUnlock>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CGrandSlamUnlock>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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

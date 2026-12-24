namespace Cfg.Setting
{
	public sealed class TbClientVersion : IMessage<TbClientVersion>, IMessage, IEquatable<TbClientVersion>, IDeepCloneable<TbClientVersion>, IBufferMessage
	{
		private static readonly MessageParser<TbClientVersion> _parser = new MessageParser<TbClientVersion>(() => new TbClientVersion());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CClientVersion> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CClientVersion>)(CClientVersion.Parser));

		private readonly RepeatedField<CClientVersion> dataList_ = new RepeatedField<CClientVersion>();

		[DebuggerNonUserCode]
		public static MessageParser<TbClientVersion> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSettingReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbClientVersion.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CClientVersion> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbClientVersion()
		{
		}

		[DebuggerNonUserCode]
		public TbClientVersion(TbClientVersion other)
			: this()
		{
			dataList_ = ((RepeatedField<CClientVersion>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbClientVersion Clone()
		{
			return new TbClientVersion(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbClientVersion)(this)).Equals((TbClientVersion)(other as TbClientVersion));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbClientVersion other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<CClientVersion>)(dataList_)).Equals((RepeatedField<CClientVersion>)(other.dataList_)) ? 0 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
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
						goto IL_003a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
					((RepeatedField<CClientVersion>)(dataList_)).WriteTo(ref output, (FieldCodec<CClientVersion>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<CClientVersion>)(dataList_)).CalculateSize((FieldCodec<CClientVersion>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbClientVersion other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CClientVersion>)(dataList_)).Add((IEnumerable<CClientVersion>)(other.dataList_));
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
						((RepeatedField<CClientVersion>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CClientVersion>)(_repeated_dataList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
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
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneCultivateStoryRecordSetFieldInfoReq : IMessage<ZoneCultivateStoryRecordSetFieldInfoReq>, IMessage, IEquatable<ZoneCultivateStoryRecordSetFieldInfoReq>, IDeepCloneable<ZoneCultivateStoryRecordSetFieldInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateStoryRecordSetFieldInfoReq> _parser = new MessageParser<ZoneCultivateStoryRecordSetFieldInfoReq>(() => new ZoneCultivateStoryRecordSetFieldInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int FieldInfoListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateStoryRecordFieldInfo> _repeated_fieldInfoList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivateStoryRecordFieldInfo>)(ZoneCultivateStoryRecordFieldInfo.Parser));

		private readonly RepeatedField<ZoneCultivateStoryRecordFieldInfo> fieldInfoList_ = new RepeatedField<ZoneCultivateStoryRecordFieldInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateStoryRecordSetFieldInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[116];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateStoryRecordSetFieldInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateStoryRecordFieldInfo> FieldInfoList => fieldInfoList_;

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordSetFieldInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordSetFieldInfoReq(ZoneCultivateStoryRecordSetFieldInfoReq other)
			: this()
		{
			fieldInfoList_ = ((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(other.fieldInfoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordSetFieldInfoReq Clone()
		{
			return new ZoneCultivateStoryRecordSetFieldInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateStoryRecordSetFieldInfoReq)(this)).Equals((ZoneCultivateStoryRecordSetFieldInfoReq)(other as ZoneCultivateStoryRecordSetFieldInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateStoryRecordSetFieldInfoReq other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 4 : 1);
					break;
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((!((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).Equals((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(other.fieldInfoList_))) ? 5 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					num2 ^= fieldInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004a:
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
				((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateStoryRecordFieldInfo>)(_repeated_fieldInfoList_codec));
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
					num2 += ((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).CalculateSize((FieldCodec<ZoneCultivateStoryRecordFieldInfo>)(_repeated_fieldInfoList_codec));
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
		public void MergeFrom(ZoneCultivateStoryRecordSetFieldInfoReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).Add((IEnumerable<ZoneCultivateStoryRecordFieldInfo>)(other.fieldInfoList_));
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
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateStoryRecordFieldInfo>)(_repeated_fieldInfoList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

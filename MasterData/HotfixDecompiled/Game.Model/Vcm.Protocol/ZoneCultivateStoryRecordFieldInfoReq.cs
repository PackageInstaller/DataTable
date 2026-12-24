namespace Vcm.Protocol
{
	public sealed class ZoneCultivateStoryRecordFieldInfoReq : IMessage<ZoneCultivateStoryRecordFieldInfoReq>, IMessage, IEquatable<ZoneCultivateStoryRecordFieldInfoReq>, IDeepCloneable<ZoneCultivateStoryRecordFieldInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateStoryRecordFieldInfoReq> _parser = new MessageParser<ZoneCultivateStoryRecordFieldInfoReq>(() => new ZoneCultivateStoryRecordFieldInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int FieldTypeListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_fieldTypeList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((-201418147), (201418157))));

		private readonly RepeatedField<int> fieldTypeList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateStoryRecordFieldInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[114];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateStoryRecordFieldInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> FieldTypeList => fieldTypeList_;

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordFieldInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordFieldInfoReq(ZoneCultivateStoryRecordFieldInfoReq other)
			: this()
		{
			fieldTypeList_ = ((RepeatedField<int>)(other.fieldTypeList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordFieldInfoReq Clone()
		{
			return new ZoneCultivateStoryRecordFieldInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateStoryRecordFieldInfoReq)(this)).Equals((ZoneCultivateStoryRecordFieldInfoReq)(other as ZoneCultivateStoryRecordFieldInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateStoryRecordFieldInfoReq other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 1 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<int>)(fieldTypeList_)).Equals((RepeatedField<int>)(other.fieldTypeList_)) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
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
					num2 = 1;
					num2 ^= fieldTypeList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0052;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<int>)(fieldTypeList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_fieldTypeList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(fieldTypeList_)).CalculateSize((FieldCodec<int>)(_repeated_fieldTypeList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateStoryRecordFieldInfoReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(fieldTypeList_)).Add((IEnumerable<int>)(other.fieldTypeList_));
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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						if (num2 != (uint)(10))
						{
							num = 0;
							continue;
						}
						goto IL_00a5;
					case 2:
						((RepeatedField<int>)(fieldTypeList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_fieldTypeList_codec));
						break;
					default:
						if (num2 != (uint)8)
						{
							num = 4;
							continue;
						}
						goto IL_00a5;
					case 0:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00a5:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}

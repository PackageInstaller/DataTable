namespace Vcm.Protocol
{
	public sealed class ZoneCultivateStoryRecordFieldInfo : IMessage<ZoneCultivateStoryRecordFieldInfo>, IMessage, IEquatable<ZoneCultivateStoryRecordFieldInfo>, IDeepCloneable<ZoneCultivateStoryRecordFieldInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateStoryRecordFieldInfo> _parser = new MessageParser<ZoneCultivateStoryRecordFieldInfo>(() => new ZoneCultivateStoryRecordFieldInfo());

		private UnknownFieldSet _unknownFields;

		public const int FieldTypeFieldNumber = 1;

		private int fieldType_;

		public const int FieldListFieldNumber = 2;

		private static readonly FieldCodec<IntKV> _repeated_fieldList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> fieldList_ = new RepeatedField<IntKV>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateStoryRecordFieldInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Add((1531728474), (-1531728361))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateStoryRecordFieldInfo.Descriptor;

		[DebuggerNonUserCode]
		public int FieldType
		{
			get
			{
				return fieldType_;
			}
			set
			{
				fieldType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> FieldList => fieldList_;

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordFieldInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordFieldInfo(ZoneCultivateStoryRecordFieldInfo other)
			: this()
		{
			fieldType_ = other.fieldType_;
			fieldList_ = ((RepeatedField<IntKV>)(other.fieldList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordFieldInfo Clone()
		{
			return new ZoneCultivateStoryRecordFieldInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateStoryRecordFieldInfo)(this)).Equals((ZoneCultivateStoryRecordFieldInfo)(other as ZoneCultivateStoryRecordFieldInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateStoryRecordFieldInfo other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 7 : 6);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ZoneCultivateStoryRecordFieldInfo)(this)).FieldType != ((ZoneCultivateStoryRecordFieldInfo)(other)).FieldType) ? 1 : 2);
					break;
				case 2:
					num = (((RepeatedField<IntKV>)(fieldList_)).Equals((RepeatedField<IntKV>)(other.fieldList_)) ? 3 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((ZoneCultivateStoryRecordFieldInfo)(this)).FieldType.GetHashCode();
					goto IL_009d;
				default:
					num2 = 1;
					if (((ZoneCultivateStoryRecordFieldInfo)(this)).FieldType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009d;
				case 0:
					num2 = ExprUtility.Xor((num2), (fieldList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_009d:
					num = 0;
					continue;
				}
				break;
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
				case 1:
					((RepeatedField<IntKV>)(fieldList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_fieldList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateStoryRecordFieldInfo)(this)).FieldType));
					break;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((ZoneCultivateStoryRecordFieldInfo)(this)).FieldType != 0)
					{
						num = 3;
						continue;
					}
					break;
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
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateStoryRecordFieldInfo)(this)).FieldType))));
					goto IL_001e;
				default:
					num2 = 0;
					if (((ZoneCultivateStoryRecordFieldInfo)(this)).FieldType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<IntKV>)(fieldList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_fieldList_codec))));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_001e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateStoryRecordFieldInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_780_default;
			__obf_state_780_default:
				if (((ZoneCultivateStoryRecordFieldInfo)(other)).FieldType != 0)
				{
					goto __obf_state_780_2;
				}
				goto IL_0051;
			__obf_state_780_2:
				((ZoneCultivateStoryRecordFieldInfo)(this)).FieldType = (((ZoneCultivateStoryRecordFieldInfo)(other)).FieldType);
				goto IL_0051;
			__obf_state_780_1:
				{
					((RepeatedField<IntKV>)(fieldList_)).Add((IEnumerable<IntKV>)(other.fieldList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_780_1;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 2);
						continue;
					case 2:
						((ZoneCultivateStoryRecordFieldInfo)(this)).FieldType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)18) ? 4 : 1);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<IntKV>)(fieldList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_fieldList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

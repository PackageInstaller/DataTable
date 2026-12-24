public sealed class PbpFieldMetaInfo : IMessage<PbpFieldMetaInfo>, IMessage, IEquatable<PbpFieldMetaInfo>, IDeepCloneable<PbpFieldMetaInfo>, IBufferMessage
{
	private static readonly MessageParser<PbpFieldMetaInfo> _parser = new MessageParser<PbpFieldMetaInfo>(() => new PbpFieldMetaInfo());

	private UnknownFieldSet _unknownFields;

	public const int FieldNumFieldNumber = 1;

	private int fieldNum_;

	public const int FieldTypeFieldNumber = 2;

	private int fieldType_;

	public const int FieldOffsetFieldNumber = 3;

	private int fieldOffset_;

	public const int FieldLenFieldNumber = 4;

	private int fieldLen_;

	public const int PbpOptLenFieldNumber = 5;

	private int pbpOptLen_;

	public const int PbpOptNumFieldNumber = 6;

	private int pbpOptNum_;

	public const int MsgNameFieldNumber = 7;

	private string msgName_ = "";

	public const int IsRepeatedFieldNumber = 8;

	private bool isRepeated_;

	public const int IsFixedFieldNumber = 9;

	private bool isFixed_;

	public const int IsEmbeddedMetaFieldNumber = 10;

	private bool isEmbeddedMeta_;

	public const int IsSkipDataMagicFieldNumber = 11;

	private bool isSkipDataMagic_;

	[DebuggerNonUserCode]
	public static MessageParser<PbpFieldMetaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ((FileDescriptor)(PbpOptionsReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => PbpFieldMetaInfo.Descriptor;

	[DebuggerNonUserCode]
	public int FieldNum
	{
		get
		{
			return fieldNum_;
		}
		set
		{
			fieldNum_ = value;
		}
	}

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
	public int FieldOffset
	{
		get
		{
			return fieldOffset_;
		}
		set
		{
			fieldOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FieldLen
	{
		get
		{
			return fieldLen_;
		}
		set
		{
			fieldLen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PbpOptLen
	{
		get
		{
			return pbpOptLen_;
		}
		set
		{
			pbpOptLen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PbpOptNum
	{
		get
		{
			return pbpOptNum_;
		}
		set
		{
			pbpOptNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MsgName
	{
		get
		{
			return msgName_;
		}
		set
		{
			msgName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
		}
	}

	[DebuggerNonUserCode]
	public bool IsRepeated
	{
		get
		{
			return isRepeated_;
		}
		set
		{
			isRepeated_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFixed
	{
		get
		{
			return isFixed_;
		}
		set
		{
			isFixed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsEmbeddedMeta
	{
		get
		{
			return isEmbeddedMeta_;
		}
		set
		{
			isEmbeddedMeta_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSkipDataMagic
	{
		get
		{
			return isSkipDataMagic_;
		}
		set
		{
			isSkipDataMagic_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PbpFieldMetaInfo()
	{
	}

	[DebuggerNonUserCode]
	public PbpFieldMetaInfo(PbpFieldMetaInfo other)
		: this()
	{
		fieldNum_ = other.fieldNum_;
		fieldType_ = other.fieldType_;
		fieldOffset_ = other.fieldOffset_;
		fieldLen_ = other.fieldLen_;
		pbpOptLen_ = other.pbpOptLen_;
		pbpOptNum_ = other.pbpOptNum_;
		msgName_ = other.msgName_;
		isRepeated_ = other.isRepeated_;
		isFixed_ = other.isFixed_;
		isEmbeddedMeta_ = other.isEmbeddedMeta_;
		isSkipDataMagic_ = other.isSkipDataMagic_;
		_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
	}

	[DebuggerNonUserCode]
	public PbpFieldMetaInfo Clone()
	{
		return new PbpFieldMetaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return ((PbpFieldMetaInfo)(this)).Equals((PbpFieldMetaInfo)(other as PbpFieldMetaInfo));
	}

	[DebuggerNonUserCode]
	public bool Equals(PbpFieldMetaInfo other)
	{
		int num = ((other == null) ? 1 : 14);
		while (true)
		{
			switch (num)
			{
			case 2:
				num = ((((PbpFieldMetaInfo)(this)).IsFixed == ((PbpFieldMetaInfo)(other)).IsFixed) ? 20 : 7);
				break;
			case 11:
				return (byte)(1) != 0;
			case 25:
				num = ((!(((PbpFieldMetaInfo)(this)).MsgName != ((PbpFieldMetaInfo)(other)).MsgName)) ? 6 : 23);
				break;
			case 5:
				num = ((((PbpFieldMetaInfo)(this)).FieldNum != ((PbpFieldMetaInfo)(other)).FieldNum) ? 8 : 24);
				break;
			case 10:
				num = ((((PbpFieldMetaInfo)(this)).IsSkipDataMagic == ((PbpFieldMetaInfo)(other)).IsSkipDataMagic) ? 22 : 19);
				break;
			case 14:
				num = ((other == this) ? 11 : 5);
				break;
			default:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 7:
				return (byte)(0) != 0;
			case 16:
				return (byte)(0) != 0;
			case 13:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 12:
				return (byte)(0) != 0;
			case 20:
				num = ((((PbpFieldMetaInfo)(this)).IsEmbeddedMeta != ((PbpFieldMetaInfo)(other)).IsEmbeddedMeta) ? 21 : 10);
				break;
			case 18:
				num = ((((PbpFieldMetaInfo)(this)).FieldOffset != ((PbpFieldMetaInfo)(other)).FieldOffset) ? 15 : 17);
				break;
			case 9:
				num = ((((PbpFieldMetaInfo)(this)).PbpOptNum == ((PbpFieldMetaInfo)(other)).PbpOptNum) ? 25 : 13);
				break;
			case 23:
				return (byte)(0) != 0;
			case 8:
				return (byte)(0) != 0;
			case 4:
				num = ((((PbpFieldMetaInfo)(this)).PbpOptLen == ((PbpFieldMetaInfo)(other)).PbpOptLen) ? 9 : 16);
				break;
			case 0:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 24:
				num = ((((PbpFieldMetaInfo)(this)).FieldType != ((PbpFieldMetaInfo)(other)).FieldType) ? 12 : 18);
				break;
			case 21:
				return (byte)(0) != 0;
			case 6:
				num = ((((PbpFieldMetaInfo)(this)).IsRepeated != ((PbpFieldMetaInfo)(other)).IsRepeated) ? 0 : 2);
				break;
			case 17:
				num = ((((PbpFieldMetaInfo)(this)).FieldLen == ((PbpFieldMetaInfo)(other)).FieldLen) ? 4 : 3);
				break;
			case 15:
				return (byte)(0) != 0;
			case 3:
				return (byte)(0) != 0;
			case 19:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 22:
				return object.Equals(_unknownFields, other._unknownFields);
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 12;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				num2 = 1;
				if (((PbpFieldMetaInfo)(this)).FieldNum != 0)
				{
					num = 23;
					continue;
				}
				goto IL_0260;
			case 6:
				if (((PbpFieldMetaInfo)(this)).FieldLen != 0)
				{
					num = 4;
					continue;
				}
				goto IL_0128;
			case 23:
				num2 = ExprUtility.Xor((num2), (((PbpFieldMetaInfo)(this)).FieldNum.GetHashCode()));
				goto IL_0260;
			case 1:
				if (((PbpFieldMetaInfo)(this)).PbpOptNum != 0)
				{
					num = 20;
					continue;
				}
				goto IL_030b;
			case 15:
				if (((PbpFieldMetaInfo)(this)).IsFixed)
				{
					num = 3;
					continue;
				}
				goto IL_0133;
			case 16:
				if (_unknownFields != null)
				{
					num = 11;
					continue;
				}
				break;
			case 4:
				num2 ^= ((PbpFieldMetaInfo)(this)).FieldLen.GetHashCode();
				goto IL_0128;
			case 11:
				num2 ^= _unknownFields.GetHashCode();
				break;
			case 20:
				num2 ^= ((PbpFieldMetaInfo)(this)).PbpOptNum.GetHashCode();
				goto IL_030b;
			case 2:
				if (((PbpFieldMetaInfo)(this)).FieldOffset != 0)
				{
					num = 7;
					continue;
				}
				goto IL_01fc;
			case 14:
				num2 ^= ((PbpFieldMetaInfo)(this)).MsgName.GetHashCode();
				goto IL_0194;
			case 0:
				if (((PbpFieldMetaInfo)(this)).IsEmbeddedMeta)
				{
					num = 13;
					continue;
				}
				goto IL_02b0;
			case 13:
				num2 ^= ((PbpFieldMetaInfo)(this)).IsEmbeddedMeta.GetHashCode();
				goto IL_02b0;
			case 7:
				num2 ^= ((PbpFieldMetaInfo)(this)).FieldOffset.GetHashCode();
				goto IL_01fc;
			case 19:
				num2 ^= ((PbpFieldMetaInfo)(this)).FieldType.GetHashCode();
				goto IL_006e;
			case 3:
				num2 = ExprUtility.Xor((num2), (((PbpFieldMetaInfo)(this)).IsFixed.GetHashCode()));
				goto IL_0133;
			case 9:
				if (((PbpFieldMetaInfo)(this)).FieldType != 0)
				{
					num = 19;
					continue;
				}
				goto IL_006e;
			case 21:
				if (((PbpFieldMetaInfo)(this)).IsRepeated)
				{
					num = 18;
					continue;
				}
				goto IL_01b1;
			case 18:
				num2 ^= ((PbpFieldMetaInfo)(this)).IsRepeated.GetHashCode();
				goto IL_01b1;
			case 10:
				num2 = ExprUtility.Xor((num2), (((PbpFieldMetaInfo)(this)).PbpOptLen.GetHashCode()));
				goto IL_029a;
			case 22:
				if (((PbpFieldMetaInfo)(this)).IsSkipDataMagic)
				{
					num = 17;
					continue;
				}
				goto IL_00b1;
			case 17:
				num2 ^= ((PbpFieldMetaInfo)(this)).IsSkipDataMagic.GetHashCode();
				goto IL_00b1;
			case 5:
				if (((PbpFieldMetaInfo)(this)).PbpOptLen != 0)
				{
					num = 10;
					continue;
				}
				goto IL_029a;
			case 8:
				{
					if (((PbpFieldMetaInfo)(this)).MsgName.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0194;
				}
				IL_0128:
				num = 5;
				continue;
				IL_0133:
				num = 0;
				continue;
				IL_00b1:
				num = 16;
				continue;
				IL_029a:
				num = 1;
				continue;
				IL_01b1:
				num = 15;
				continue;
				IL_030b:
				num = 8;
				continue;
				IL_006e:
				num = 2;
				continue;
				IL_02b0:
				num = 22;
				continue;
				IL_0194:
				num = 21;
				continue;
				IL_01fc:
				num = 6;
				continue;
				IL_0260:
				num = 9;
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
				goto __obf_state_0_default;
		__obf_state_0_17:
			if (((PbpFieldMetaInfo)(this)).FieldOffset != 0)
			{
				goto __obf_state_0_8;
			}
			goto IL_02fe;
		__obf_state_0_23:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PbpFieldMetaInfo)(this)).IsFixed ? ((byte)1) : ((byte)0))) != 0);
			goto IL_0266;
		__obf_state_0_22:
			if (((PbpFieldMetaInfo)(this)).FieldLen != 0)
			{
				goto __obf_state_0_14;
			}
			goto IL_0071;
		__obf_state_0_4:
			if (((PbpFieldMetaInfo)(this)).IsFixed)
			{
				goto __obf_state_0_23;
			}
			goto IL_0266;
		__obf_state_0_2:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PbpFieldMetaInfo)(this)).IsRepeated ? ((byte)1) : ((byte)0))) != 0);
			goto IL_035e;
		__obf_state_0_0:
			if (_unknownFields != null)
			{
				goto __obf_state_0_18;
			}
			return;
		__obf_state_0_10:
			if (((PbpFieldMetaInfo)(this)).IsRepeated)
			{
				goto __obf_state_0_2;
			}
			goto IL_035e;
		__obf_state_0_5:
			if (((PbpFieldMetaInfo)(this)).IsEmbeddedMeta)
			{
				goto __obf_state_0_15;
			}
			goto IL_0079;
		__obf_state_0_8:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PbpFieldMetaInfo)(this)).FieldOffset));
			goto IL_02fe;
		__obf_state_0_6:
			if (((PbpFieldMetaInfo)(this)).MsgName.Length != 0)
			{
				goto __obf_state_0_11;
			}
			goto IL_0438;
		__obf_state_0_19:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PbpFieldMetaInfo)(this)).PbpOptNum));
			goto IL_01e9;
		__obf_state_0_18:
			((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
			return;
		__obf_state_0_16:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PbpFieldMetaInfo)(this)).PbpOptLen));
			goto IL_012a;
		__obf_state_0_11:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((PbpFieldMetaInfo)(this)).MsgName));
			goto IL_0438;
		__obf_state_0_15:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PbpFieldMetaInfo)(this)).IsEmbeddedMeta ? ((byte)1) : ((byte)0))) != 0);
			goto IL_0079;
		__obf_state_0_12:
			if (((PbpFieldMetaInfo)(this)).IsSkipDataMagic)
			{
				goto __obf_state_0_9;
			}
			goto IL_0417;
		__obf_state_0_7:
			if (((PbpFieldMetaInfo)(this)).PbpOptLen != 0)
			{
				goto __obf_state_0_16;
			}
			goto IL_012a;
		__obf_state_0_14:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PbpFieldMetaInfo)(this)).FieldLen));
			goto IL_0071;
		__obf_state_0_default:
			if (((PbpFieldMetaInfo)(this)).FieldNum != 0)
			{
				goto __obf_state_0_13;
			}
			goto IL_020e;
		__obf_state_0_3:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PbpFieldMetaInfo)(this)).FieldType));
			goto IL_03e8;
		__obf_state_0_9:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PbpFieldMetaInfo)(this)).IsSkipDataMagic ? ((byte)1) : ((byte)0))) != 0);
			goto IL_0417;
		__obf_state_0_20:
			if (((PbpFieldMetaInfo)(this)).FieldType != 0)
			{
				goto __obf_state_0_3;
			}
			goto IL_03e8;
		__obf_state_0_1:
			if (((PbpFieldMetaInfo)(this)).PbpOptNum != 0)
			{
				goto __obf_state_0_19;
			}
			goto IL_01e9;
		__obf_state_0_13:
			{
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PbpFieldMetaInfo)(this)).FieldNum));
				goto IL_020e;
			}
		IL_035e:
			goto __obf_state_0_4;
		IL_03e8:
			goto __obf_state_0_17;
		IL_020e:
			goto __obf_state_0_20;
		IL_0417:
			goto __obf_state_0_0;
		IL_012a:
			goto __obf_state_0_1;
		IL_01e9:
			goto __obf_state_0_6;
		IL_02fe:
			goto __obf_state_0_22;
		IL_0438:
			goto __obf_state_0_10;
		IL_0071:
			goto __obf_state_0_7;
		IL_0079:
			goto __obf_state_0_12;
		IL_0266:
			goto __obf_state_0_5;


	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 5;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				num2 = 0;
				if (((PbpFieldMetaInfo)(this)).FieldNum != 0)
				{
					num = 7;
					continue;
				}
				goto IL_0166;
			case 18:
				if (((PbpFieldMetaInfo)(this)).IsFixed)
				{
					num = 22;
					continue;
				}
				goto IL_03e1;
			case 14:
				if (((PbpFieldMetaInfo)(this)).FieldOffset != 0)
				{
					num = 20;
					continue;
				}
				goto IL_03ec;
			case 8:
				if (((PbpFieldMetaInfo)(this)).PbpOptLen != 0)
				{
					num = 3;
					continue;
				}
				goto IL_024e;
			case 21:
				if (((PbpFieldMetaInfo)(this)).FieldLen != 0)
				{
					num = 16;
					continue;
				}
				goto IL_00f4;
			case 3:
				num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PbpFieldMetaInfo)(this)).PbpOptLen))));
				goto IL_024e;
			case 17:
				num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
				break;
			case 19:
				num2 = ExprUtility.Add((num2), (2));
				goto IL_0243;
			case 9:
				if (((PbpFieldMetaInfo)(this)).IsRepeated)
				{
					num = 19;
					continue;
				}
				goto IL_0243;
			case 7:
				num2 += (1) + CodedOutputStream.ComputeInt32Size((((PbpFieldMetaInfo)(this)).FieldNum));
				goto IL_0166;
			case 20:
				num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PbpFieldMetaInfo)(this)).FieldOffset))));
				goto IL_03ec;
			case 10:
				if (_unknownFields != null)
				{
					num = 17;
					continue;
				}
				break;
			case 15:
				num2 = ExprUtility.Add((num2), (2));
				goto IL_00e9;
			case 13:
				num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((PbpFieldMetaInfo)(this)).MsgName))))));
				goto IL_037a;
			case 4:
				num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PbpFieldMetaInfo)(this)).FieldType))));
				goto IL_029f;
			case 11:
				if (((PbpFieldMetaInfo)(this)).MsgName.Length != 0)
				{
					num = 13;
					continue;
				}
				goto IL_037a;
			case 2:
				if (((PbpFieldMetaInfo)(this)).FieldType != 0)
				{
					num = 4;
					continue;
				}
				goto IL_029f;
			case 22:
				num2 += 2;
				goto IL_03e1;
			case 6:
				if (((PbpFieldMetaInfo)(this)).IsEmbeddedMeta)
				{
					num = 15;
					continue;
				}
				goto IL_00e9;
			case 0:
				if (((PbpFieldMetaInfo)(this)).PbpOptNum != 0)
				{
					num = 1;
					continue;
				}
				goto IL_0171;
			case 12:
				if (((PbpFieldMetaInfo)(this)).IsSkipDataMagic)
				{
					num = 23;
					continue;
				}
				goto IL_0097;
			case 23:
				num2 = ExprUtility.Add((num2), (2));
				goto IL_0097;
			case 1:
				num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PbpFieldMetaInfo)(this)).PbpOptNum))));
				goto IL_0171;
			case 16:
				{
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PbpFieldMetaInfo)(this)).FieldLen))))));
					goto IL_00f4;
				}
				IL_0097:
				num = 10;
				continue;
				IL_03e1:
				num = 6;
				continue;
				IL_0171:
				num = 11;
				continue;
				IL_024e:
				num = 0;
				continue;
				IL_029f:
				num = 14;
				continue;
				IL_037a:
				num = 9;
				continue;
				IL_00e9:
				num = 12;
				continue;
				IL_03ec:
				num = 21;
				continue;
				IL_0243:
				num = 18;
				continue;
				IL_0166:
				num = 2;
				continue;
				IL_00f4:
				num = 8;
				continue;
			}
			break;
		}
		return num2;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PbpFieldMetaInfo other)
	{
		if (other == null)
		{
			return;
		}
				goto __obf_state_1_default;
		__obf_state_1_19:
			((PbpFieldMetaInfo)(this)).IsEmbeddedMeta = ((((PbpFieldMetaInfo)(other)).IsEmbeddedMeta ? ((byte)1) : ((byte)0))) != 0;
			goto IL_01f3;
		__obf_state_1_17:
			if (((PbpFieldMetaInfo)(other)).FieldLen != 0)
			{
				goto __obf_state_1_15;
			}
			goto IL_0165;
		__obf_state_1_8:
			((PbpFieldMetaInfo)(this)).PbpOptLen = (((PbpFieldMetaInfo)(other)).PbpOptLen);
			goto IL_0143;
		__obf_state_1_7:
			((PbpFieldMetaInfo)(this)).IsRepeated = ((((PbpFieldMetaInfo)(other)).IsRepeated ? ((byte)1) : ((byte)0))) != 0;
			goto IL_031c;
		__obf_state_1_16:
			if (((PbpFieldMetaInfo)(other)).MsgName.Length != 0)
			{
				goto __obf_state_1_12;
			}
			goto IL_02c2;
		__obf_state_1_11:
			((PbpFieldMetaInfo)(this)).IsFixed = ((((PbpFieldMetaInfo)(other)).IsFixed ? ((byte)1) : ((byte)0))) != 0;
			goto IL_0105;
		__obf_state_1_12:
			((PbpFieldMetaInfo)(this)).MsgName = (string)(((PbpFieldMetaInfo)(other)).MsgName);
			goto IL_02c2;
		__obf_state_1_9:
			if (((PbpFieldMetaInfo)(other)).FieldOffset != 0)
			{
				goto __obf_state_1_14;
			}
			goto IL_01a4;
		__obf_state_1_22:
			if (((PbpFieldMetaInfo)(other)).PbpOptLen != 0)
			{
				goto __obf_state_1_8;
			}
			goto IL_0143;
		__obf_state_1_15:
			((PbpFieldMetaInfo)(this)).FieldLen = (((PbpFieldMetaInfo)(other)).FieldLen);
			goto IL_0165;
		__obf_state_1_6:
			if (((PbpFieldMetaInfo)(other)).IsEmbeddedMeta)
			{
				goto __obf_state_1_19;
			}
			goto IL_01f3;
		__obf_state_1_1:
			if (((PbpFieldMetaInfo)(other)).PbpOptNum != 0)
			{
				goto __obf_state_1_4;
			}
			goto IL_024d;
		__obf_state_1_3:
			((PbpFieldMetaInfo)(this)).FieldNum = (((PbpFieldMetaInfo)(other)).FieldNum);
			goto IL_0270;
		__obf_state_1_0:
			((PbpFieldMetaInfo)(this)).FieldType = (((PbpFieldMetaInfo)(other)).FieldType);
			goto IL_021f;
		__obf_state_1_18:
			if (((PbpFieldMetaInfo)(other)).IsSkipDataMagic)
			{
				goto __obf_state_1_13;
			}
			goto IL_0170;
		__obf_state_1_13:
			((PbpFieldMetaInfo)(this)).IsSkipDataMagic = ((((PbpFieldMetaInfo)(other)).IsSkipDataMagic ? ((byte)1) : ((byte)0))) != 0;
			goto IL_0170;
		__obf_state_1_default:
			if (((PbpFieldMetaInfo)(other)).FieldNum != 0)
			{
				goto __obf_state_1_3;
			}
			goto IL_0270;
		__obf_state_1_5:
			if (((PbpFieldMetaInfo)(other)).IsFixed)
			{
				goto __obf_state_1_11;
			}
			goto IL_0105;
		__obf_state_1_2:
			if (((PbpFieldMetaInfo)(other)).IsRepeated)
			{
				goto __obf_state_1_7;
			}
			goto IL_031c;
		__obf_state_1_21:
			if (((PbpFieldMetaInfo)(other)).FieldType != 0)
			{
				goto __obf_state_1_0;
			}
			goto IL_021f;
		__obf_state_1_14:
			((PbpFieldMetaInfo)(this)).FieldOffset = (((PbpFieldMetaInfo)(other)).FieldOffset);
			goto IL_01a4;
		__obf_state_1_4:
			((PbpFieldMetaInfo)(this)).PbpOptNum = (((PbpFieldMetaInfo)(other)).PbpOptNum);
			goto IL_024d;
		__obf_state_1_10:
			{
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
				return;
			}
		IL_02c2:
			goto __obf_state_1_2;
		IL_031c:
			goto __obf_state_1_5;
		IL_0170:
			goto __obf_state_1_10;
		IL_021f:
			goto __obf_state_1_9;
		IL_0270:
			goto __obf_state_1_21;
		IL_0143:
			goto __obf_state_1_1;
		IL_024d:
			goto __obf_state_1_16;
		IL_01f3:
			goto __obf_state_1_18;
		IL_0165:
			goto __obf_state_1_22;
		IL_01a4:
			goto __obf_state_1_17;
		IL_0105:
			goto __obf_state_1_6;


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
			int num = 26;
			while (true)
			{
				switch (num)
				{
				case 15:
					((PbpFieldMetaInfo)(this)).FieldType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
					break;
				case 23:
					((PbpFieldMetaInfo)(this)).FieldLen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
					break;
				case 4:
					num = ((num2 <= (uint)16) ? 6 : 13);
					continue;
				case 20:
					num = ((num2 > (uint)64) ? 3 : 19);
					continue;
				case 5:
					((PbpFieldMetaInfo)(this)).PbpOptLen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
					break;
				case 6:
					num = ((num2 == (uint)8) ? 17 : 24);
					continue;
				case 17:
					((PbpFieldMetaInfo)(this)).FieldNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
					break;
				case 3:
					num = ((num2 != (uint)72) ? 1 : 14);
					continue;
				default:
					num = ((num2 > (uint)ExprUtility.Add((878968331), (-878968291))) ? 20 : 4);
					continue;
				case 0:
					if (num2 != (uint)(88))
					{
						goto IL_0400;
					}
					num = 9;
					continue;
				case 19:
					num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 18 : 11);
					continue;
				case 16:
					((PbpFieldMetaInfo)(this)).FieldOffset = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
					break;
				case 18:
					((PbpFieldMetaInfo)(this)).PbpOptNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
					break;
				case 10:
					num = ((num2 == (uint)32) ? 23 : 12);
					continue;
				case 2:
					((PbpFieldMetaInfo)(this)).IsRepeated = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					break;
				case 1:
					num = ((num2 == (uint)80) ? 8 : 0);
					continue;
				case 12:
					if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
					{
						goto IL_0400;
					}
					num = 5;
					continue;
				case 22:
					((PbpFieldMetaInfo)(this)).MsgName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
					break;
				case 8:
					((PbpFieldMetaInfo)(this)).IsEmbeddedMeta = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					break;
				case 11:
					num = ((num2 == (uint)(58)) ? 22 : 25);
					continue;
				case 7:
					_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
					break;
				case 14:
					((PbpFieldMetaInfo)(this)).IsFixed = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					break;
				case 25:
					if (num2 == (uint)64)
					{
						num = 2;
						continue;
					}
					goto IL_0400;
				case 9:
					((PbpFieldMetaInfo)(this)).IsSkipDataMagic = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					break;
				case 24:
					if (num2 != (uint)16)
					{
						goto IL_0400;
					}
					num = 15;
					continue;
				case 13:
					num = ((num2 == (uint)(24)) ? 16 : 10);
					continue;
				case 26:
					{
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 21;
							continue;
						}
						return;
					}
					IL_0400:
					num = 7;
					continue;
				}
				break;
			}
		}
	}
}

public sealed class PbpMsgMetaInfo : IMessage<PbpMsgMetaInfo>, IMessage, IEquatable<PbpMsgMetaInfo>, IDeepCloneable<PbpMsgMetaInfo>, IBufferMessage
{
	private static readonly MessageParser<PbpMsgMetaInfo> _parser = new MessageParser<PbpMsgMetaInfo>(() => new PbpMsgMetaInfo());

	private UnknownFieldSet _unknownFields;

	public const int HashCodeFieldNumber = 1;

	private string hashCode_ = "";

	public const int MsgNameFieldNumber = 2;

	private string msgName_ = "";

	public const int FieldNumListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_fieldNumList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((2138361805), (-2138361779))));

	private readonly RepeatedField<int> fieldNumList_ = new RepeatedField<int>();

	public const int FieldMetaMapFieldNumber = 4;

	private static readonly MapField<int, PbpFieldMetaInfo>.Codec _map_fieldMetaMap_codec = new MapField<int, PbpFieldMetaInfo>.Codec(FieldCodec.ForInt32(((uint)8), (0)), FieldCodec.ForMessage(((uint)18), (MessageParser<PbpFieldMetaInfo>)(PbpFieldMetaInfo.Parser)), (uint)34);

	private readonly MapField<int, PbpFieldMetaInfo> fieldMetaMap_ = new MapField<int, PbpFieldMetaInfo>();

	public const int TotalFieldSizeFieldNumber = 5;

	private int totalFieldSize_;

	public const int IsEmbeddedMetaFieldNumber = 6;

	private bool isEmbeddedMeta_;

	public const int IsSkipMetaMagicFieldNumber = 7;

	private bool isSkipMetaMagic_;

	public const int IsOneofMsgFieldNumber = 8;

	private bool isOneofMsg_;

	[DebuggerNonUserCode]
	public static MessageParser<PbpMsgMetaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ((FileDescriptor)(PbpOptionsReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => PbpMsgMetaInfo.Descriptor;

	[DebuggerNonUserCode]
	public string HashCode
	{
		get
		{
			return hashCode_;
		}
		set
		{
			hashCode_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
	public RepeatedField<int> FieldNumList => fieldNumList_;

	[DebuggerNonUserCode]
	public MapField<int, PbpFieldMetaInfo> FieldMetaMap => fieldMetaMap_;

	[DebuggerNonUserCode]
	public int TotalFieldSize
	{
		get
		{
			return totalFieldSize_;
		}
		set
		{
			totalFieldSize_ = value;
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
	public bool IsSkipMetaMagic
	{
		get
		{
			return isSkipMetaMagic_;
		}
		set
		{
			isSkipMetaMagic_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOneofMsg
	{
		get
		{
			return isOneofMsg_;
		}
		set
		{
			isOneofMsg_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PbpMsgMetaInfo()
	{
	}

	[DebuggerNonUserCode]
	public PbpMsgMetaInfo(PbpMsgMetaInfo other)
		: this()
	{
		hashCode_ = other.hashCode_;
		msgName_ = other.msgName_;
		fieldNumList_ = ((RepeatedField<int>)(other.fieldNumList_)).Clone();
		fieldMetaMap_ = ((MapField<int, PbpFieldMetaInfo>)(other.fieldMetaMap_)).Clone();
		totalFieldSize_ = other.totalFieldSize_;
		isEmbeddedMeta_ = other.isEmbeddedMeta_;
		isSkipMetaMagic_ = other.isSkipMetaMagic_;
		isOneofMsg_ = other.isOneofMsg_;
		_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
	}

	[DebuggerNonUserCode]
	public PbpMsgMetaInfo Clone()
	{
		return new PbpMsgMetaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return ((PbpMsgMetaInfo)(this)).Equals((PbpMsgMetaInfo)(other as PbpMsgMetaInfo));
	}

	[DebuggerNonUserCode]
	public bool Equals(PbpMsgMetaInfo other)
	{
		int num = ((other != null) ? 0 : 7);
		while (true)
		{
			switch (num)
			{
			case 0:
				num = ((other == this) ? 15 : 13);
				break;
			case 16:
				num = ((((PbpMsgMetaInfo)(this)).TotalFieldSize != ((PbpMsgMetaInfo)(other)).TotalFieldSize) ? 11 : 9);
				break;
			case 2:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 13:
				num = ((((PbpMsgMetaInfo)(this)).HashCode != ((PbpMsgMetaInfo)(other)).HashCode) ? 1 : 19);
				break;
			case 1:
				return (byte)(0) != 0;
			case 15:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			case 9:
				num = ((((PbpMsgMetaInfo)(this)).IsEmbeddedMeta == ((PbpMsgMetaInfo)(other)).IsEmbeddedMeta) ? 18 : 12);
				break;
			case 19:
				num = ((((PbpMsgMetaInfo)(this)).MsgName != ((PbpMsgMetaInfo)(other)).MsgName) ? 14 : 6);
				break;
			case 17:
				return (byte)(0) != 0;
			case 12:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 5:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 11:
				return (byte)(0) != 0;
			case 10:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 4:
				num = (((MapField<int, PbpFieldMetaInfo>)(((PbpMsgMetaInfo)(this)).FieldMetaMap)).Equals((MapField<int, PbpFieldMetaInfo>)(((PbpMsgMetaInfo)(other)).FieldMetaMap)) ? 16 : 17);
				break;
			case 6:
				num = (((RepeatedField<int>)(fieldNumList_)).Equals((RepeatedField<int>)(other.fieldNumList_)) ? 4 : 5);
				break;
			case 14:
				return (byte)(0) != 0;
			default:
				return (byte)(0) != 0;
			case 18:
				num = ((((PbpMsgMetaInfo)(this)).IsSkipMetaMagic == ((PbpMsgMetaInfo)(other)).IsSkipMetaMagic) ? 3 : 10);
				break;
			case 3:
				num = ((((PbpMsgMetaInfo)(this)).IsOneofMsg != ((PbpMsgMetaInfo)(other)).IsOneofMsg) ? 2 : 8);
				break;
			case 8:
				return object.Equals(_unknownFields, other._unknownFields);
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 13;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				if (((PbpMsgMetaInfo)(this)).IsEmbeddedMeta)
				{
					num = 5;
					continue;
				}
				goto IL_00dd;
			case 9:
				num2 ^= ((PbpMsgMetaInfo)(this)).MsgName.GetHashCode();
				goto IL_0154;
			case 11:
				if (((PbpMsgMetaInfo)(this)).IsSkipMetaMagic)
				{
					num = 12;
					continue;
				}
				goto IL_01f5;
			case 1:
				num2 ^= ((PbpMsgMetaInfo)(this)).HashCode.GetHashCode();
				goto IL_0192;
			case 10:
				if (((PbpMsgMetaInfo)(this)).IsOneofMsg)
				{
					num = 2;
					continue;
				}
				goto IL_019d;
			case 3:
				if (_unknownFields != null)
				{
					num = 8;
					continue;
				}
				break;
			case 12:
				num2 ^= ((PbpMsgMetaInfo)(this)).IsSkipMetaMagic.GetHashCode();
				goto IL_01f5;
			case 5:
				num2 ^= ((PbpMsgMetaInfo)(this)).IsEmbeddedMeta.GetHashCode();
				goto IL_00dd;
			default:
				num2 = 1;
				if (((PbpMsgMetaInfo)(this)).HashCode.Length != 0)
				{
					num = 1;
					continue;
				}
				goto IL_0192;
			case 7:
				num2 ^= fieldNumList_.GetHashCode();
				num2 ^= ((PbpMsgMetaInfo)(this)).FieldMetaMap.GetHashCode();
				if (((PbpMsgMetaInfo)(this)).TotalFieldSize != 0)
				{
					num = 4;
					continue;
				}
				goto IL_01d4;
			case 6:
				if (((PbpMsgMetaInfo)(this)).MsgName.Length != 0)
				{
					num = 9;
					continue;
				}
				goto IL_0154;
			case 2:
				num2 ^= ((PbpMsgMetaInfo)(this)).IsOneofMsg.GetHashCode();
				goto IL_019d;
			case 8:
				num2 ^= _unknownFields.GetHashCode();
				break;
			case 4:
				{
					num2 = ExprUtility.Xor((num2), (((PbpMsgMetaInfo)(this)).TotalFieldSize.GetHashCode()));
					goto IL_01d4;
				}
				IL_00dd:
				num = 11;
				continue;
				IL_01f5:
				num = 10;
				continue;
				IL_01d4:
				num = 0;
				continue;
				IL_0154:
				num = 7;
				continue;
				IL_019d:
				num = 3;
				continue;
				IL_0192:
				num = 6;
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
				goto __obf_state_2_default;
		__obf_state_2_0:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PbpMsgMetaInfo)(this)).TotalFieldSize));
			goto IL_0253;
		__obf_state_2_3:
			((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
			return;
		__obf_state_2_7:
			if (((PbpMsgMetaInfo)(this)).IsOneofMsg)
			{
				goto __obf_state_2_10;
			}
			goto IL_01e2;
		__obf_state_2_6:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PbpMsgMetaInfo)(this)).IsEmbeddedMeta ? ((byte)1) : ((byte)0))) != 0);
			goto IL_00af;
		__obf_state_2_1:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((PbpMsgMetaInfo)(this)).HashCode));
			goto IL_0099;
		__obf_state_2_13:
			if (((PbpMsgMetaInfo)(this)).IsEmbeddedMeta)
			{
				goto __obf_state_2_6;
			}
			goto IL_00af;
		__obf_state_2_12:
			if (((PbpMsgMetaInfo)(this)).IsSkipMetaMagic)
			{
				goto __obf_state_2_9;
			}
			goto IL_00cf;
		__obf_state_2_11:
			((RepeatedField<int>)(fieldNumList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_fieldNumList_codec));
			((MapField<int, PbpFieldMetaInfo>)(fieldMetaMap_)).WriteTo(ref output, (MapField<int, PbpFieldMetaInfo>.Codec)(_map_fieldMetaMap_codec));
			if (((PbpMsgMetaInfo)(this)).TotalFieldSize != 0)
			{
				goto __obf_state_2_0;
			}
			goto IL_0253;
		__obf_state_2_10:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PbpMsgMetaInfo)(this)).IsOneofMsg ? ((byte)1) : ((byte)0))) != 0);
			goto IL_01e2;
		__obf_state_2_9:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PbpMsgMetaInfo)(this)).IsSkipMetaMagic ? ((byte)1) : ((byte)0))) != 0);
			goto IL_00cf;
		__obf_state_2_default:
			if (((PbpMsgMetaInfo)(this)).HashCode.Length != 0)
			{
				goto __obf_state_2_1;
			}
			goto IL_0099;
		__obf_state_2_4:
			if (_unknownFields != null)
			{
				goto __obf_state_2_3;
			}
			return;
		__obf_state_2_2:
			if (((PbpMsgMetaInfo)(this)).MsgName.Length != 0)
			{
				goto __obf_state_2_8;
			}
			goto IL_0273;
		__obf_state_2_8:
			{
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((PbpMsgMetaInfo)(this)).MsgName));
				goto IL_0273;
			}
		IL_00af:
			goto __obf_state_2_12;
		IL_0273:
			goto __obf_state_2_11;
		IL_0253:
			goto __obf_state_2_13;
		IL_01e2:
			goto __obf_state_2_4;
		IL_00cf:
			goto __obf_state_2_7;
		IL_0099:
			goto __obf_state_2_2;


	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 7;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 3:
				num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((PbpMsgMetaInfo)(this)).MsgName))));
				goto IL_0150;
			case 9:
				if (((PbpMsgMetaInfo)(this)).IsOneofMsg)
				{
					num = 12;
					continue;
				}
				goto IL_01e3;
			case 8:
				if (_unknownFields != null)
				{
					num = 6;
					continue;
				}
				break;
			case 4:
				num2 += 2;
				goto IL_0234;
			case 6:
				num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
				break;
			case 13:
				if (((PbpMsgMetaInfo)(this)).IsEmbeddedMeta)
				{
					num = 0;
					continue;
				}
				goto IL_0197;
			case 0:
				num2 += 2;
				goto IL_0197;
			case 11:
				num2 += ((RepeatedField<int>)(fieldNumList_)).CalculateSize((FieldCodec<int>)(_repeated_fieldNumList_codec));
				num2 += ((MapField<int, PbpFieldMetaInfo>)(fieldMetaMap_)).CalculateSize((MapField<int, PbpFieldMetaInfo>.Codec)(_map_fieldMetaMap_codec));
				if (((PbpMsgMetaInfo)(this)).TotalFieldSize != 0)
				{
					num = 10;
					continue;
				}
				goto IL_018c;
			case 1:
				num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((PbpMsgMetaInfo)(this)).HashCode));
				goto IL_01a2;
			default:
				num2 = 0;
				if (((PbpMsgMetaInfo)(this)).HashCode.Length != 0)
				{
					num = 1;
					continue;
				}
				goto IL_01a2;
			case 2:
				if (((PbpMsgMetaInfo)(this)).MsgName.Length != 0)
				{
					num = 3;
					continue;
				}
				goto IL_0150;
			case 12:
				num2 += 2;
				goto IL_01e3;
			case 5:
				if (((PbpMsgMetaInfo)(this)).IsSkipMetaMagic)
				{
					num = 4;
					continue;
				}
				goto IL_0234;
			case 10:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PbpMsgMetaInfo)(this)).TotalFieldSize));
					goto IL_018c;
				}
				IL_01a2:
				num = 2;
				continue;
				IL_0150:
				num = 11;
				continue;
				IL_018c:
				num = 13;
				continue;
				IL_01e3:
				num = 8;
				continue;
				IL_0197:
				num = 5;
				continue;
				IL_0234:
				num = 9;
				continue;
			}
			break;
		}
		return num2;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PbpMsgMetaInfo other)
	{
		if (other == null)
		{
			return;
		}
				goto __obf_state_3_default;
		__obf_state_3_8:
			((PbpMsgMetaInfo)(this)).IsEmbeddedMeta = ((((PbpMsgMetaInfo)(other)).IsEmbeddedMeta ? ((byte)1) : ((byte)0))) != 0;
			goto IL_0082;
		__obf_state_3_6:
			if (((PbpMsgMetaInfo)(other)).IsSkipMetaMagic)
			{
				goto __obf_state_3_4;
			}
			goto IL_00c1;
		__obf_state_3_5:
			if (((PbpMsgMetaInfo)(other)).IsOneofMsg)
			{
				goto __obf_state_3_10;
			}
			goto IL_0099;
		__obf_state_3_11:
			((PbpMsgMetaInfo)(this)).MsgName = (string)(((PbpMsgMetaInfo)(other)).MsgName);
			goto IL_007a;
		__obf_state_3_10:
			((PbpMsgMetaInfo)(this)).IsOneofMsg = ((((PbpMsgMetaInfo)(other)).IsOneofMsg ? ((byte)1) : ((byte)0))) != 0;
			goto IL_0099;
		__obf_state_3_12:
			((PbpMsgMetaInfo)(this)).HashCode = (string)(((PbpMsgMetaInfo)(other)).HashCode);
			goto IL_01cf;
		__obf_state_3_3:
			((RepeatedField<int>)(fieldNumList_)).Add((IEnumerable<int>)(other.fieldNumList_));
			((MapField<int, PbpFieldMetaInfo>)(fieldMetaMap_)).Add((IDictionary<int, PbpFieldMetaInfo>)(other.fieldMetaMap_));
			if (((PbpMsgMetaInfo)(other)).TotalFieldSize != 0)
			{
				goto __obf_state_3_0;
			}
			goto IL_004a;
		__obf_state_3_0:
			((PbpMsgMetaInfo)(this)).TotalFieldSize = (((PbpMsgMetaInfo)(other)).TotalFieldSize);
			goto IL_004a;
		__obf_state_3_1:
			if (((PbpMsgMetaInfo)(other)).MsgName.Length != 0)
			{
				goto __obf_state_3_11;
			}
			goto IL_007a;
		__obf_state_3_2:
			if (((PbpMsgMetaInfo)(other)).IsEmbeddedMeta)
			{
				goto __obf_state_3_8;
			}
			goto IL_0082;
		__obf_state_3_4:
			((PbpMsgMetaInfo)(this)).IsSkipMetaMagic = ((((PbpMsgMetaInfo)(other)).IsSkipMetaMagic ? ((byte)1) : ((byte)0))) != 0;
			goto IL_00c1;
		__obf_state_3_default:
			if (((PbpMsgMetaInfo)(other)).HashCode.Length != 0)
			{
				goto __obf_state_3_12;
			}
			goto IL_01cf;
		__obf_state_3_9:
			{
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
				return;
			}
		IL_0099:
			goto __obf_state_3_9;
		IL_0082:
			goto __obf_state_3_6;
		IL_00c1:
			goto __obf_state_3_5;
		IL_004a:
			goto __obf_state_3_2;
		IL_01cf:
			goto __obf_state_3_1;
		IL_007a:
			goto __obf_state_3_3;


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
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 > (uint)18) ? 2 : 14);
					continue;
				default:
					num = ((num2 <= (uint)(26)) ? 0 : 6);
					continue;
				case 12:
					if (num2 != (uint)64)
					{
						goto IL_008d;
					}
					num = 9;
					continue;
				case 16:
					((PbpMsgMetaInfo)(this)).IsEmbeddedMeta = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					break;
				case 14:
					num = ((num2 == (uint)(10)) ? 11 : 3);
					continue;
				case 11:
					((PbpMsgMetaInfo)(this)).HashCode = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
					break;
				case 21:
					num = ((num2 == (uint)56) ? 15 : 12);
					continue;
				case 2:
					if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 19;
						continue;
					}
					goto IL_0073;
				case 5:
					((PbpMsgMetaInfo)(this)).TotalFieldSize = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
					break;
				case 13:
					((MapField<int, PbpFieldMetaInfo>)(fieldMetaMap_)).AddEntriesFrom(ref input, (MapField<int, PbpFieldMetaInfo>.Codec)(_map_fieldMetaMap_codec));
					break;
				case 7:
					if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
					{
						num = 18;
						continue;
					}
					return;
				case 8:
					num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 16 : 21);
					continue;
				case 1:
					((PbpMsgMetaInfo)(this)).MsgName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
					break;
				case 20:
					_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
					break;
				case 3:
					if (num2 != (uint)18)
					{
						goto IL_008d;
					}
					num = 1;
					continue;
				case 4:
					num = ((num2 != (uint)34) ? 17 : 13);
					continue;
				case 9:
					((PbpMsgMetaInfo)(this)).IsOneofMsg = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					break;
				case 6:
					num = ((num2 <= (uint)(40)) ? 4 : 8);
					continue;
				case 10:
					((RepeatedField<int>)(fieldNumList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_fieldNumList_codec));
					break;
				case 15:
					((PbpMsgMetaInfo)(this)).IsSkipMetaMagic = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					break;
				case 17:
					if (num2 != (uint)(40))
					{
						goto IL_008d;
					}
					num = 5;
					continue;
				case 19:
					{
						if (num2 == (uint)(26))
						{
							goto IL_0073;
						}
						goto IL_008d;
					}
					IL_0073:
					num = 10;
					continue;
					IL_008d:
					num = 20;
					continue;
				}
				break;
			}
		}
	}
}

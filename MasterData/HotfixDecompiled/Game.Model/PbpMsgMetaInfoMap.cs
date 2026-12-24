public sealed class PbpMsgMetaInfoMap : IMessage<PbpMsgMetaInfoMap>, IMessage, IEquatable<PbpMsgMetaInfoMap>, IDeepCloneable<PbpMsgMetaInfoMap>, IBufferMessage
{
	private static readonly MessageParser<PbpMsgMetaInfoMap> _parser = new MessageParser<PbpMsgMetaInfoMap>(() => new PbpMsgMetaInfoMap());

	private UnknownFieldSet _unknownFields;

	public const int MsgNameFieldNumber = 1;

	private string msgName_ = "";

	public const int MsgMetaMapFieldNumber = 2;

	private static readonly MapField<string, PbpMsgMetaInfo>.Codec _map_msgMetaMap_codec = new MapField<string, PbpMsgMetaInfo>.Codec(FieldCodec.ForString(((uint)(10)), (string)("")), FieldCodec.ForMessage(((uint)18), (MessageParser<PbpMsgMetaInfo>)(PbpMsgMetaInfo.Parser)), (uint)18);

	private readonly MapField<string, PbpMsgMetaInfo> msgMetaMap_ = new MapField<string, PbpMsgMetaInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<PbpMsgMetaInfoMap> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ((FileDescriptor)(PbpOptionsReflection.Descriptor)).MessageTypes[2];

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => PbpMsgMetaInfoMap.Descriptor;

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
	public MapField<string, PbpMsgMetaInfo> MsgMetaMap => msgMetaMap_;

	[DebuggerNonUserCode]
	public PbpMsgMetaInfoMap()
	{
	}

	[DebuggerNonUserCode]
	public PbpMsgMetaInfoMap(PbpMsgMetaInfoMap other)
		: this()
	{
		msgName_ = other.msgName_;
		msgMetaMap_ = ((MapField<string, PbpMsgMetaInfo>)(other.msgMetaMap_)).Clone();
		_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
	}

	[DebuggerNonUserCode]
	public PbpMsgMetaInfoMap Clone()
	{
		return new PbpMsgMetaInfoMap(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return ((PbpMsgMetaInfoMap)(this)).Equals((PbpMsgMetaInfoMap)(other as PbpMsgMetaInfoMap));
	}

	[DebuggerNonUserCode]
	public bool Equals(PbpMsgMetaInfoMap other)
	{
		int num = ((other == null) ? 1 : 5);
		while (true)
		{
			switch (num)
			{
			case 4:
				num = (((MapField<string, PbpMsgMetaInfo>)(((PbpMsgMetaInfoMap)(this)).MsgMetaMap)).Equals((MapField<string, PbpMsgMetaInfo>)(((PbpMsgMetaInfoMap)(other)).MsgMetaMap)) ? 3 : 2);
				break;
			case 6:
				num = ((!(((PbpMsgMetaInfoMap)(this)).MsgName != ((PbpMsgMetaInfoMap)(other)).MsgName)) ? 4 : 0);
				break;
			default:
				return (byte)(0) != 0;
			case 2:
				return (byte)(0) != 0;
			case 5:
				num = ((other == this) ? 7 : 6);
				break;
			case 7:
				return (byte)(1) != 0;
			case 0:
				return (byte)(0) != 0;
			case 3:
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
			case 2:
				num2 = ExprUtility.Xor((num2), (((PbpMsgMetaInfoMap)(this)).MsgName.GetHashCode()));
				goto IL_0042;
			case 3:
				num2 ^= ((PbpMsgMetaInfoMap)(this)).MsgMetaMap.GetHashCode();
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				break;
			default:
				{
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PbpMsgMetaInfoMap)(this)).MsgName.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0042;
				}
				IL_0042:
				num = 3;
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
				goto __obf_state_4_default;
		__obf_state_4_0:
			((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
			return;
		__obf_state_4_2:
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
			((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((PbpMsgMetaInfoMap)(this)).MsgName));
			goto IL_0037;
		__obf_state_4_3:
			((MapField<string, PbpMsgMetaInfo>)(msgMetaMap_)).WriteTo(ref output, (MapField<string, PbpMsgMetaInfo>.Codec)(_map_msgMetaMap_codec));
			if (_unknownFields != null)
			{
				goto __obf_state_4_0;
			}
			return;
		__obf_state_4_default:
			{
				if (((PbpMsgMetaInfoMap)(this)).MsgName.Length != 0)
				{
					goto __obf_state_4_2;
				}
				goto IL_0037;
			}
		IL_0037:
			goto __obf_state_4_3;


	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 2;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
				break;
			default:
				num2 = 0;
				if (((PbpMsgMetaInfoMap)(this)).MsgName.Length != 0)
				{
					num = 0;
					continue;
				}
				goto IL_00a6;
			case 0:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((PbpMsgMetaInfoMap)(this)).MsgName))));
				goto IL_00a6;
			case 3:
				{
					num2 = ExprUtility.Add((num2), (((MapField<string, PbpMsgMetaInfo>)(msgMetaMap_)).CalculateSize((MapField<string, PbpMsgMetaInfo>.Codec)(_map_msgMetaMap_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				}
				IL_00a6:
				num = 3;
				continue;
			}
			break;
		}
		return num2;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PbpMsgMetaInfoMap other)
	{
		if (other == null)
		{
			return;
		}
				goto __obf_state_5_default;
		__obf_state_5_1:
			((PbpMsgMetaInfoMap)(this)).MsgName = (string)(((PbpMsgMetaInfoMap)(other)).MsgName);
			goto IL_001c;
		__obf_state_5_default:
			if (((PbpMsgMetaInfoMap)(other)).MsgName.Length != 0)
			{
				goto __obf_state_5_1;
			}
			goto IL_001c;
		__obf_state_5_2:
			{
				((MapField<string, PbpMsgMetaInfo>)(msgMetaMap_)).Add((IDictionary<string, PbpMsgMetaInfo>)(other.msgMetaMap_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
				return;
			}
		IL_001c:
			goto __obf_state_5_2;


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
				case 2:
					((MapField<string, PbpMsgMetaInfo>)(msgMetaMap_)).AddEntriesFrom(ref input, (MapField<string, PbpMsgMetaInfo>.Codec)(_map_msgMetaMap_codec));
					break;
				case 4:
					((PbpMsgMetaInfoMap)(this)).MsgName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
					break;
				case 5:
					_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
					break;
				case 0:
					num = ((num2 != (uint)18) ? 5 : 2);
					continue;
				default:
					num = ((num2 == (uint)(10)) ? 4 : 0);
					continue;
				case 1:
					if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
		}
	}
}

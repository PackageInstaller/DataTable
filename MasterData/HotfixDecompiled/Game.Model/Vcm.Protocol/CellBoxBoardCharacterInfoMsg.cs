namespace Vcm.Protocol
{
	public sealed class CellBoxBoardCharacterInfoMsg : IMessage<CellBoxBoardCharacterInfoMsg>, IMessage, IEquatable<CellBoxBoardCharacterInfoMsg>, IDeepCloneable<CellBoxBoardCharacterInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxBoardCharacterInfoMsg> _parser = new MessageParser<CellBoxBoardCharacterInfoMsg>(() => new CellBoxBoardCharacterInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int SelectVtypeIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_selectVtypeIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> selectVtypeIdList_ = new RepeatedField<int>();

		public const int VtypeListFieldNumber = 12;

		private static readonly FieldCodec<CellBoxBoardCharacterVtypeInfoMsg> _repeated_vtypeList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<CellBoxBoardCharacterVtypeInfoMsg>)(CellBoxBoardCharacterVtypeInfoMsg.Parser));

		private readonly RepeatedField<CellBoxBoardCharacterVtypeInfoMsg> vtypeList_ = new RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxBoardCharacterInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[102];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxBoardCharacterInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> SelectVtypeIdList => selectVtypeIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<CellBoxBoardCharacterVtypeInfoMsg> VtypeList => vtypeList_;

		[DebuggerNonUserCode]
		public CellBoxBoardCharacterInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxBoardCharacterInfoMsg(CellBoxBoardCharacterInfoMsg other)
			: this()
		{
			ipId_ = other.ipId_;
			selectVtypeIdList_ = ((RepeatedField<int>)(other.selectVtypeIdList_)).Clone();
			vtypeList_ = ((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(other.vtypeList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxBoardCharacterInfoMsg Clone()
		{
			return new CellBoxBoardCharacterInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxBoardCharacterInfoMsg)(this)).Equals((CellBoxBoardCharacterInfoMsg)(other as CellBoxBoardCharacterInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxBoardCharacterInfoMsg other)
		{
			int num = ((other != null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 8 : 7);
					break;
				case 0:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((((CellBoxBoardCharacterInfoMsg)(this)).IpId == ((CellBoxBoardCharacterInfoMsg)(other)).IpId) ? 3 : 2);
					break;
				case 9:
					num = (((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(vtypeList_)).Equals((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(other.vtypeList_)) ? 1 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!((RepeatedField<int>)(selectVtypeIdList_)).Equals((RepeatedField<int>)(other.selectVtypeIdList_))) ? 0 : 9);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (selectVtypeIdList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (vtypeList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((CellBoxBoardCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0081;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((CellBoxBoardCharacterInfoMsg)(this)).IpId.GetHashCode()));
						goto IL_0081;
					}
					IL_0081:
					num = 2;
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
						goto __obf_state_205_default;
			__obf_state_205_0:
				((RepeatedField<int>)(selectVtypeIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_selectVtypeIdList_codec));
				((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(vtypeList_)).WriteTo(ref output, (FieldCodec<CellBoxBoardCharacterVtypeInfoMsg>)(_repeated_vtypeList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_205_3;
				}
				return;
			__obf_state_205_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_205_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardCharacterInfoMsg)(this)).IpId));
				goto IL_0054;
			__obf_state_205_default:
				{
					if (((CellBoxBoardCharacterInfoMsg)(this)).IpId != 0)
					{
						goto __obf_state_205_1;
					}
					goto IL_0054;
				}
			IL_0054:
				goto __obf_state_205_0;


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
				case 0:
					num2 += ((RepeatedField<int>)(selectVtypeIdList_)).CalculateSize((FieldCodec<int>)(_repeated_selectVtypeIdList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(vtypeList_)).CalculateSize((FieldCodec<CellBoxBoardCharacterVtypeInfoMsg>)(_repeated_vtypeList_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CellBoxBoardCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b9;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CellBoxBoardCharacterInfoMsg)(this)).IpId))));
					goto IL_00b9;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00b9:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxBoardCharacterInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_206_default;
			__obf_state_206_0:
				((CellBoxBoardCharacterInfoMsg)(this)).IpId = (((CellBoxBoardCharacterInfoMsg)(other)).IpId);
				goto IL_002a;
			__obf_state_206_default:
				if (((CellBoxBoardCharacterInfoMsg)(other)).IpId != 0)
				{
					goto __obf_state_206_0;
				}
				goto IL_002a;
			__obf_state_206_2:
				{
					((RepeatedField<int>)(selectVtypeIdList_)).Add((IEnumerable<int>)(other.selectVtypeIdList_));
					((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(vtypeList_)).Add((IEnumerable<CellBoxBoardCharacterVtypeInfoMsg>)(other.vtypeList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002a:
				goto __obf_state_206_2;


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
					case 7:
						if (num2 != (uint)(88))
						{
							goto IL_0099;
						}
						goto IL_0138;
					default:
						num = ((num2 > (uint)(88)) ? 3 : 9);
						continue;
					case 1:
						((CellBoxBoardCharacterInfoMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((RepeatedField<int>)(selectVtypeIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_selectVtypeIdList_codec));
						break;
					case 0:
						if (num2 != (uint)98)
						{
							goto IL_0099;
						}
						num = 4;
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if (num2 != (uint)90)
						{
							num = 0;
							continue;
						}
						goto IL_0138;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 9:
						num = ((num2 == (uint)8) ? 1 : 7);
						continue;
					case 4:
						{
							((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(vtypeList_)).AddEntriesFrom(ref input, (FieldCodec<CellBoxBoardCharacterVtypeInfoMsg>)(_repeated_vtypeList_codec));
							break;
						}
						IL_0099:
						num = 6;
						continue;
						IL_0138:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

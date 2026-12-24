namespace Vcm.Protocol
{
	public sealed class CellBoxCharacterInfoMsg : IMessage<CellBoxCharacterInfoMsg>, IMessage, IEquatable<CellBoxCharacterInfoMsg>, IDeepCloneable<CellBoxCharacterInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxCharacterInfoMsg> _parser = new MessageParser<CellBoxCharacterInfoMsg>(() => new CellBoxCharacterInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int VtypeIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_vtypeIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> vtypeIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxCharacterInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[108];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxCharacterInfoMsg.Descriptor;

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
		public RepeatedField<int> VtypeIdList => vtypeIdList_;

		[DebuggerNonUserCode]
		public CellBoxCharacterInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxCharacterInfoMsg(CellBoxCharacterInfoMsg other)
			: this()
		{
			ipId_ = other.ipId_;
			vtypeIdList_ = ((RepeatedField<int>)(other.vtypeIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxCharacterInfoMsg Clone()
		{
			return new CellBoxCharacterInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxCharacterInfoMsg)(this)).Equals((CellBoxCharacterInfoMsg)(other as CellBoxCharacterInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxCharacterInfoMsg other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((RepeatedField<int>)(vtypeIdList_)).Equals((RepeatedField<int>)(other.vtypeIdList_))) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other == this) ? 6 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((((CellBoxCharacterInfoMsg)(this)).IpId != ((CellBoxCharacterInfoMsg)(other)).IpId) ? 7 : 5);
					break;
				case 2:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((CellBoxCharacterInfoMsg)(this)).IpId.GetHashCode();
					goto IL_007a;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CellBoxCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_007a;
				case 2:
					{
						num2 ^= vtypeIdList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_007a:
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
						goto __obf_state_217_default;
			__obf_state_217_1:
				((RepeatedField<int>)(vtypeIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_vtypeIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_217_2;
				}
				return;
			__obf_state_217_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxCharacterInfoMsg)(this)).IpId));
				goto IL_007d;
			__obf_state_217_default:
				if (((CellBoxCharacterInfoMsg)(this)).IpId != 0)
				{
					goto __obf_state_217_3;
				}
				goto IL_007d;
			__obf_state_217_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_007d:
				goto __obf_state_217_1;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CellBoxCharacterInfoMsg)(this)).IpId));
					goto IL_00ba;
				default:
					num2 = 0;
					if (((CellBoxCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ba;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(vtypeIdList_)).CalculateSize((FieldCodec<int>)(_repeated_vtypeIdList_codec))));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00ba:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxCharacterInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_218_default;
			__obf_state_218_default:
				if (((CellBoxCharacterInfoMsg)(other)).IpId != 0)
				{
					goto __obf_state_218_1;
				}
				goto IL_0049;
			__obf_state_218_1:
				((CellBoxCharacterInfoMsg)(this)).IpId = (((CellBoxCharacterInfoMsg)(other)).IpId);
				goto IL_0049;
			__obf_state_218_0:
				{
					((RepeatedField<int>)(vtypeIdList_)).Add((IEnumerable<int>)(other.vtypeIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_218_0;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						((RepeatedField<int>)(vtypeIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_vtypeIdList_codec));
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 != (uint)8) ? 6 : 1);
						continue;
					case 1:
						((CellBoxCharacterInfoMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)90)
						{
							num = 5;
							continue;
						}
						goto IL_002f;
					case 6:
						{
							if (num2 != (uint)(88))
							{
								num = 2;
								continue;
							}
							goto IL_002f;
						}
						IL_002f:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}

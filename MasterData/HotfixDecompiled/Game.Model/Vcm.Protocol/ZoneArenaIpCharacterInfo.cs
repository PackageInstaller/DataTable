namespace Vcm.Protocol
{
	public sealed class ZoneArenaIpCharacterInfo : IMessage<ZoneArenaIpCharacterInfo>, IMessage, IEquatable<ZoneArenaIpCharacterInfo>, IDeepCloneable<ZoneArenaIpCharacterInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaIpCharacterInfo> _parser = new MessageParser<ZoneArenaIpCharacterInfo>(() => new ZoneArenaIpCharacterInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int SelectVtypeIdFieldNumber = 2;

		private int selectVtypeId_;

		public const int VtypeListFieldNumber = 11;

		private static readonly FieldCodec<ZoneArenaIpCharacterVtypeInfo> _repeated_vtypeList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneArenaIpCharacterVtypeInfo>)(ZoneArenaIpCharacterVtypeInfo.Parser));

		private readonly RepeatedField<ZoneArenaIpCharacterVtypeInfo> vtypeList_ = new RepeatedField<ZoneArenaIpCharacterVtypeInfo>();

		public const int AttrListFieldNumber = 12;

		private static readonly FieldCodec<IntKV> _repeated_attrList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> attrList_ = new RepeatedField<IntKV>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaIpCharacterInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaIpCharacterInfo.Descriptor;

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
		public int SelectVtypeId
		{
			get
			{
				return selectVtypeId_;
			}
			set
			{
				selectVtypeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneArenaIpCharacterVtypeInfo> VtypeList => vtypeList_;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> AttrList => attrList_;

		[DebuggerNonUserCode]
		public ZoneArenaIpCharacterInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaIpCharacterInfo(ZoneArenaIpCharacterInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			selectVtypeId_ = other.selectVtypeId_;
			vtypeList_ = ((RepeatedField<ZoneArenaIpCharacterVtypeInfo>)(other.vtypeList_)).Clone();
			attrList_ = ((RepeatedField<IntKV>)(other.attrList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaIpCharacterInfo Clone()
		{
			return new ZoneArenaIpCharacterInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaIpCharacterInfo)(this)).Equals((ZoneArenaIpCharacterInfo)(other as ZoneArenaIpCharacterInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaIpCharacterInfo other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 11 : 7);
					break;
				case 0:
					return (byte)(0) != 0;
				case 11:
					return (byte)(1) != 0;
				case 1:
					num = ((((ZoneArenaIpCharacterInfo)(this)).SelectVtypeId != ((ZoneArenaIpCharacterInfo)(other)).SelectVtypeId) ? 10 : 2);
					break;
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<ZoneArenaIpCharacterVtypeInfo>)(vtypeList_)).Equals((RepeatedField<ZoneArenaIpCharacterVtypeInfo>)(other.vtypeList_))) ? 6 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((ZoneArenaIpCharacterInfo)(this)).IpId != ((ZoneArenaIpCharacterInfo)(other)).IpId) ? 9 : 1);
					break;
				case 3:
					num = ((!((RepeatedField<IntKV>)(attrList_)).Equals((RepeatedField<IntKV>)(other.attrList_))) ? 0 : 8);
					break;
				case 8:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaIpCharacterInfo)(this)).SelectVtypeId.GetHashCode()));
					goto IL_00d9;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneArenaIpCharacterInfo)(this)).IpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 2:
					num2 ^= ((ZoneArenaIpCharacterInfo)(this)).IpId.GetHashCode();
					goto IL_0071;
				case 4:
					num2 ^= vtypeList_.GetHashCode();
					num2 ^= attrList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					if (((ZoneArenaIpCharacterInfo)(this)).SelectVtypeId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d9;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0071:
					num = 5;
					continue;
					IL_00d9:
					num = 4;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaIpCharacterInfo)(this)).IpId));
					goto IL_0051;
				case 0:
					((RepeatedField<ZoneArenaIpCharacterVtypeInfo>)(vtypeList_)).WriteTo(ref output, (FieldCodec<ZoneArenaIpCharacterVtypeInfo>)(_repeated_vtypeList_codec));
					((RepeatedField<IntKV>)(attrList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_attrList_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaIpCharacterInfo)(this)).SelectVtypeId));
					break;
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					if (((ZoneArenaIpCharacterInfo)(this)).SelectVtypeId != 0)
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						if (((ZoneArenaIpCharacterInfo)(this)).IpId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0051;
					}
					IL_0051:
					num = 2;
					continue;
				}
				num = 0;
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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaIpCharacterInfo)(this)).SelectVtypeId))));
					goto IL_0143;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((ZoneArenaIpCharacterInfo)(this)).SelectVtypeId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0143;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaIpCharacterInfo)(this)).IpId));
					goto IL_0029;
				default:
					num2 = 0;
					if (((ZoneArenaIpCharacterInfo)(this)).IpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0029;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneArenaIpCharacterVtypeInfo>)(vtypeList_)).CalculateSize((FieldCodec<ZoneArenaIpCharacterVtypeInfo>)(_repeated_vtypeList_codec))));
						num2 += ((RepeatedField<IntKV>)(attrList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_attrList_codec));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0029:
					num = 5;
					continue;
					IL_0143:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaIpCharacterInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_406_default;
			__obf_state_406_3:
				((ZoneArenaIpCharacterInfo)(this)).SelectVtypeId = (((ZoneArenaIpCharacterInfo)(other)).SelectVtypeId);
				goto IL_008c;
			__obf_state_406_default:
				if (((ZoneArenaIpCharacterInfo)(other)).IpId != 0)
				{
					goto __obf_state_406_0;
				}
				goto IL_0081;
			__obf_state_406_0:
				((ZoneArenaIpCharacterInfo)(this)).IpId = (((ZoneArenaIpCharacterInfo)(other)).IpId);
				goto IL_0081;
			__obf_state_406_4:
				if (((ZoneArenaIpCharacterInfo)(other)).SelectVtypeId != 0)
				{
					goto __obf_state_406_3;
				}
				goto IL_008c;
			__obf_state_406_2:
				{
					((RepeatedField<ZoneArenaIpCharacterVtypeInfo>)(vtypeList_)).Add((IEnumerable<ZoneArenaIpCharacterVtypeInfo>)(other.vtypeList_));
					((RepeatedField<IntKV>)(attrList_)).Add((IEnumerable<IntKV>)(other.attrList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008c:
				goto __obf_state_406_2;
			IL_0081:
				goto __obf_state_406_4;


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
					case 1:
						((RepeatedField<ZoneArenaIpCharacterVtypeInfo>)(vtypeList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneArenaIpCharacterVtypeInfo>)(_repeated_vtypeList_codec));
						break;
					case 10:
						((RepeatedField<IntKV>)(attrList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_attrList_codec));
						break;
					case 2:
						if (num2 != (uint)16)
						{
							goto IL_0170;
						}
						num = 8;
						continue;
					case 8:
						((ZoneArenaIpCharacterInfo)(this)).SelectVtypeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)98)
						{
							goto IL_0170;
						}
						num = 10;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						num = ((num2 != (uint)90) ? 9 : 1);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 3:
						((ZoneArenaIpCharacterInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					default:
						{
							num = ((num2 <= (uint)16) ? 5 : 6);
							continue;
						}
						IL_0170:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}

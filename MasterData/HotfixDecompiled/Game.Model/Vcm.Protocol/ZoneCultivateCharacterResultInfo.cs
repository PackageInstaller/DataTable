namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCharacterResultInfo : IMessage<ZoneCultivateCharacterResultInfo>, IMessage, IEquatable<ZoneCultivateCharacterResultInfo>, IDeepCloneable<ZoneCultivateCharacterResultInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCharacterResultInfo> _parser = new MessageParser<ZoneCultivateCharacterResultInfo>(() => new ZoneCultivateCharacterResultInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int OriginPressureFieldNumber = 2;

		private int originPressure_;

		public const int StepChangeInfoListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCultivateCharacterChangeInfo> _repeated_stepChangeInfoList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCultivateCharacterChangeInfo>)(ZoneCultivateCharacterChangeInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterChangeInfo> stepChangeInfoList_ = new RepeatedField<ZoneCultivateCharacterChangeInfo>();

		public const int OriginAttrListFieldNumber = 12;

		private static readonly FieldCodec<IntKV> _repeated_originAttrList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> originAttrList_ = new RepeatedField<IntKV>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCharacterResultInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCharacterResultInfo.Descriptor;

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
		public int OriginPressure
		{
			get
			{
				return originPressure_;
			}
			set
			{
				originPressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterChangeInfo> StepChangeInfoList => stepChangeInfoList_;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> OriginAttrList => originAttrList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterResultInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterResultInfo(ZoneCultivateCharacterResultInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			originPressure_ = other.originPressure_;
			stepChangeInfoList_ = ((RepeatedField<ZoneCultivateCharacterChangeInfo>)(other.stepChangeInfoList_)).Clone();
			originAttrList_ = ((RepeatedField<IntKV>)(other.originAttrList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterResultInfo Clone()
		{
			return new ZoneCultivateCharacterResultInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCharacterResultInfo)(this)).Equals((ZoneCultivateCharacterResultInfo)(other as ZoneCultivateCharacterResultInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCharacterResultInfo other)
		{
			int num = ((other != null) ? 9 : 7);
			while (true)
			{
				switch (num)
				{
				case 11:
					num = (((RepeatedField<IntKV>)(originAttrList_)).Equals((RepeatedField<IntKV>)(other.originAttrList_)) ? 10 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivateCharacterResultInfo)(this)).OriginPressure == ((ZoneCultivateCharacterResultInfo)(other)).OriginPressure) ? 2 : 8);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ZoneCultivateCharacterResultInfo)(this)).IpId == ((ZoneCultivateCharacterResultInfo)(other)).IpId) ? 1 : 4);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 5 : 6);
					break;
				case 2:
					num = ((!((RepeatedField<ZoneCultivateCharacterChangeInfo>)(stepChangeInfoList_)).Equals((RepeatedField<ZoneCultivateCharacterChangeInfo>)(other.stepChangeInfoList_))) ? 3 : 11);
					break;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= stepChangeInfoList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (originAttrList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterResultInfo)(this)).IpId.GetHashCode()));
					goto IL_00ea;
				case 3:
					num2 ^= ((ZoneCultivateCharacterResultInfo)(this)).OriginPressure.GetHashCode();
					goto IL_009d;
				case 2:
					if (((ZoneCultivateCharacterResultInfo)(this)).OriginPressure != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009d;
				default:
					{
						num2 = 1;
						if (((ZoneCultivateCharacterResultInfo)(this)).IpId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00ea;
					}
					IL_009d:
					num = 5;
					continue;
					IL_00ea:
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
						goto __obf_state_663_default;
			__obf_state_663_5:
				if (((ZoneCultivateCharacterResultInfo)(this)).OriginPressure != 0)
				{
					goto __obf_state_663_3;
				}
				goto IL_00fc;
			__obf_state_663_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterResultInfo)(this)).IpId));
				goto IL_011d;
			__obf_state_663_4:
				((RepeatedField<ZoneCultivateCharacterChangeInfo>)(stepChangeInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterChangeInfo>)(_repeated_stepChangeInfoList_codec));
				((RepeatedField<IntKV>)(originAttrList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_originAttrList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_663_0;
				}
				return;
			__obf_state_663_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_663_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterResultInfo)(this)).OriginPressure));
				goto IL_00fc;
			__obf_state_663_default:
				{
					if (((ZoneCultivateCharacterResultInfo)(this)).IpId != 0)
					{
						goto __obf_state_663_1;
					}
					goto IL_011d;
				}
			IL_00fc:
				goto __obf_state_663_4;
			IL_011d:
				goto __obf_state_663_5;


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
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterResultInfo)(this)).IpId))));
					goto IL_007f;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateCharacterResultInfo)(this)).IpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007f;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterResultInfo)(this)).OriginPressure))));
					goto IL_0152;
				case 4:
					if (((ZoneCultivateCharacterResultInfo)(this)).OriginPressure != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0152;
				case 2:
					{
						num2 += ((RepeatedField<ZoneCultivateCharacterChangeInfo>)(stepChangeInfoList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterChangeInfo>)(_repeated_stepChangeInfoList_codec));
						num2 += ((RepeatedField<IntKV>)(originAttrList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_originAttrList_codec));
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0152:
					num = 2;
					continue;
					IL_007f:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCharacterResultInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_664_default;
			__obf_state_664_4:
				if (((ZoneCultivateCharacterResultInfo)(other)).OriginPressure != 0)
				{
					goto __obf_state_664_1;
				}
				goto IL_0085;
			__obf_state_664_2:
				((ZoneCultivateCharacterResultInfo)(this)).IpId = (((ZoneCultivateCharacterResultInfo)(other)).IpId);
				goto IL_00a1;
			__obf_state_664_1:
				((ZoneCultivateCharacterResultInfo)(this)).OriginPressure = (((ZoneCultivateCharacterResultInfo)(other)).OriginPressure);
				goto IL_0085;
			__obf_state_664_default:
				if (((ZoneCultivateCharacterResultInfo)(other)).IpId != 0)
				{
					goto __obf_state_664_2;
				}
				goto IL_00a1;
			__obf_state_664_3:
				{
					((RepeatedField<ZoneCultivateCharacterChangeInfo>)(stepChangeInfoList_)).Add((IEnumerable<ZoneCultivateCharacterChangeInfo>)(other.stepChangeInfoList_));
					((RepeatedField<IntKV>)(originAttrList_)).Add((IEnumerable<IntKV>)(other.originAttrList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0085:
				goto __obf_state_664_3;
			IL_00a1:
				goto __obf_state_664_4;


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
					default:
						num = ((num2 <= (uint)16) ? 2 : 6);
						continue;
					case 5:
						((ZoneCultivateCharacterResultInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_003f;
						}
						num = 1;
						continue;
					case 2:
						num = ((num2 == (uint)8) ? 5 : 9);
						continue;
					case 1:
						((ZoneCultivateCharacterResultInfo)(this)).OriginPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 != (uint)98)
						{
							goto IL_003f;
						}
						num = 0;
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 3:
						((RepeatedField<ZoneCultivateCharacterChangeInfo>)(stepChangeInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterChangeInfo>)(_repeated_stepChangeInfoList_codec));
						break;
					case 6:
						num = ((num2 == (uint)90) ? 3 : 10);
						continue;
					case 0:
						((RepeatedField<IntKV>)(originAttrList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_originAttrList_codec));
						break;
					case 8:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_003f:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}

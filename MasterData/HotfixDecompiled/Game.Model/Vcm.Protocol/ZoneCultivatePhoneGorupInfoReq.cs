namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePhoneGorupInfoReq : IMessage<ZoneCultivatePhoneGorupInfoReq>, IMessage, IEquatable<ZoneCultivatePhoneGorupInfoReq>, IDeepCloneable<ZoneCultivatePhoneGorupInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePhoneGorupInfoReq> _parser = new MessageParser<ZoneCultivatePhoneGorupInfoReq>(() => new ZoneCultivatePhoneGorupInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int IsModifyFieldNumber = 1;

		private bool isModify_;

		public const int GroupInfoListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivatePhoneGorupInfo> _repeated_groupInfoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivatePhoneGorupInfo>)(ZoneCultivatePhoneGorupInfo.Parser));

		private readonly RepeatedField<ZoneCultivatePhoneGorupInfo> groupInfoList_ = new RepeatedField<ZoneCultivatePhoneGorupInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePhoneGorupInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[170];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePhoneGorupInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public bool IsModify
		{
			get
			{
				return isModify_;
			}
			set
			{
				isModify_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivatePhoneGorupInfo> GroupInfoList => groupInfoList_;

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupInfoReq(ZoneCultivatePhoneGorupInfoReq other)
			: this()
		{
			isModify_ = other.isModify_;
			groupInfoList_ = ((RepeatedField<ZoneCultivatePhoneGorupInfo>)(other.groupInfoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupInfoReq Clone()
		{
			return new ZoneCultivatePhoneGorupInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePhoneGorupInfoReq)(this)).Equals((ZoneCultivatePhoneGorupInfoReq)(other as ZoneCultivatePhoneGorupInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePhoneGorupInfoReq other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ZoneCultivatePhoneGorupInfoReq)(this)).IsModify == ((ZoneCultivatePhoneGorupInfoReq)(other)).IsModify) ? 7 : 0);
					break;
				case 3:
					num = ((other == this) ? 4 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = (((RepeatedField<ZoneCultivatePhoneGorupInfo>)(groupInfoList_)).Equals((RepeatedField<ZoneCultivatePhoneGorupInfo>)(other.groupInfoList_)) ? 2 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((ZoneCultivatePhoneGorupInfoReq)(this)).IsModify.GetHashCode();
					goto IL_008a;
				case 0:
					num2 ^= groupInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivatePhoneGorupInfoReq)(this)).IsModify)
					{
						num = 2;
						continue;
					}
					goto IL_008a;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_008a:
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
						goto __obf_state_868_default;
			__obf_state_868_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivatePhoneGorupInfoReq)(this)).IsModify ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0046;
			__obf_state_868_2:
				((RepeatedField<ZoneCultivatePhoneGorupInfo>)(groupInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivatePhoneGorupInfo>)(_repeated_groupInfoList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_868_1;
				}
				return;
			__obf_state_868_default:
				if (((ZoneCultivatePhoneGorupInfoReq)(this)).IsModify)
				{
					goto __obf_state_868_0;
				}
				goto IL_0046;
			__obf_state_868_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0046:
				goto __obf_state_868_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ((RepeatedField<ZoneCultivatePhoneGorupInfo>)(groupInfoList_)).CalculateSize((FieldCodec<ZoneCultivatePhoneGorupInfo>)(_repeated_groupInfoList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneCultivatePhoneGorupInfoReq)(this)).IsModify)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 0:
					{
						num2 += 2;
						goto IL_0026;
					}
					IL_0026:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePhoneGorupInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_869_default;
			__obf_state_869_0:
				((ZoneCultivatePhoneGorupInfoReq)(this)).IsModify = ((((ZoneCultivatePhoneGorupInfoReq)(other)).IsModify ? ((byte)1) : ((byte)0))) != 0;
				goto IL_002c;
			__obf_state_869_default:
				if (((ZoneCultivatePhoneGorupInfoReq)(other)).IsModify)
				{
					goto __obf_state_869_0;
				}
				goto IL_002c;
			__obf_state_869_1:
				{
					((RepeatedField<ZoneCultivatePhoneGorupInfo>)(groupInfoList_)).Add((IEnumerable<ZoneCultivatePhoneGorupInfo>)(other.groupInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_869_1;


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
					case 2:
						num = ((num2 == (uint)18) ? 3 : 5);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					case 0:
						((ZoneCultivatePhoneGorupInfoReq)(this)).IsModify = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<ZoneCultivatePhoneGorupInfo>)(groupInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivatePhoneGorupInfo>)(_repeated_groupInfoList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

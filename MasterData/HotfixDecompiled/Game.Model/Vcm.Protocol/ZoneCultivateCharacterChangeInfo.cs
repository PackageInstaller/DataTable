namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCharacterChangeInfo : IMessage<ZoneCultivateCharacterChangeInfo>, IMessage, IEquatable<ZoneCultivateCharacterChangeInfo>, IDeepCloneable<ZoneCultivateCharacterChangeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCharacterChangeInfo> _parser = new MessageParser<ZoneCultivateCharacterChangeInfo>(() => new ZoneCultivateCharacterChangeInfo());

		private UnknownFieldSet _unknownFields;

		public const int ChangedTypeFieldNumber = 1;

		private int changedType_;

		public const int SettleIdFieldNumber = 2;

		private int settleId_;

		public const int PressureFieldNumber = 3;

		private int pressure_;

		public const int IsSuccessFieldNumber = 4;

		private int isSuccess_;

		public const int AttrListFieldNumber = 11;

		private static readonly FieldCodec<IntKV> _repeated_attrList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> attrList_ = new RepeatedField<IntKV>();

		public const int AttrExtraListFieldNumber = 12;

		private static readonly FieldCodec<IntKV> _repeated_attrExtraList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> attrExtraList_ = new RepeatedField<IntKV>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCharacterChangeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[31];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCharacterChangeInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ChangedType
		{
			get
			{
				return changedType_;
			}
			set
			{
				changedType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SettleId
		{
			get
			{
				return settleId_;
			}
			set
			{
				settleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Pressure
		{
			get
			{
				return pressure_;
			}
			set
			{
				pressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsSuccess
		{
			get
			{
				return isSuccess_;
			}
			set
			{
				isSuccess_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> AttrList => attrList_;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> AttrExtraList => attrExtraList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterChangeInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterChangeInfo(ZoneCultivateCharacterChangeInfo other)
			: this()
		{
			changedType_ = other.changedType_;
			settleId_ = other.settleId_;
			pressure_ = other.pressure_;
			isSuccess_ = other.isSuccess_;
			attrList_ = ((RepeatedField<IntKV>)(other.attrList_)).Clone();
			attrExtraList_ = ((RepeatedField<IntKV>)(other.attrExtraList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterChangeInfo Clone()
		{
			return new ZoneCultivateCharacterChangeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCharacterChangeInfo)(this)).Equals((ZoneCultivateCharacterChangeInfo)(other as ZoneCultivateCharacterChangeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCharacterChangeInfo other)
		{
			int num = ((other == null) ? 7 : 14);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneCultivateCharacterChangeInfo)(this)).ChangedType != ((ZoneCultivateCharacterChangeInfo)(other)).ChangedType) ? 9 : 11);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivateCharacterChangeInfo)(this)).IsSuccess == ((ZoneCultivateCharacterChangeInfo)(other)).IsSuccess) ? 13 : 3);
					break;
				case 10:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<IntKV>)(attrExtraList_)).Equals((RepeatedField<IntKV>)(other.attrExtraList_))) ? 5 : 8);
					break;
				case 13:
					num = (((RepeatedField<IntKV>)(attrList_)).Equals((RepeatedField<IntKV>)(other.attrList_)) ? 2 : 15);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((ZoneCultivateCharacterChangeInfo)(this)).SettleId != ((ZoneCultivateCharacterChangeInfo)(other)).SettleId) ? 10 : 12);
					break;
				case 12:
					num = ((((ZoneCultivateCharacterChangeInfo)(this)).Pressure != ((ZoneCultivateCharacterChangeInfo)(other)).Pressure) ? 4 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
				case 15:
					return (byte)(0) != 0;
				case 14:
					num = ((other != this) ? 6 : 0);
					break;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterChangeInfo)(this)).SettleId.GetHashCode()));
					goto IL_00e3;
				case 1:
					num2 ^= ((ZoneCultivateCharacterChangeInfo)(this)).IsSuccess.GetHashCode();
					goto IL_007a;
				default:
					num2 = 1;
					if (((ZoneCultivateCharacterChangeInfo)(this)).ChangedType != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0129;
				case 5:
					num2 ^= ((ZoneCultivateCharacterChangeInfo)(this)).Pressure.GetHashCode();
					goto IL_00d8;
				case 4:
					num2 ^= attrList_.GetHashCode();
					num2 ^= attrExtraList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					if (((ZoneCultivateCharacterChangeInfo)(this)).IsSuccess != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007a;
				case 6:
					if (((ZoneCultivateCharacterChangeInfo)(this)).SettleId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e3;
				case 3:
					if (((ZoneCultivateCharacterChangeInfo)(this)).Pressure != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00d8;
				case 8:
					{
						num2 ^= ((ZoneCultivateCharacterChangeInfo)(this)).ChangedType.GetHashCode();
						goto IL_0129;
					}
					IL_007a:
					num = 4;
					continue;
					IL_00e3:
					num = 3;
					continue;
					IL_00d8:
					num = 2;
					continue;
					IL_0129:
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
						goto __obf_state_661_default;
			__obf_state_661_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterChangeInfo)(this)).ChangedType));
				goto IL_0121;
			__obf_state_661_1:
				if (((ZoneCultivateCharacterChangeInfo)(this)).Pressure != 0)
				{
					goto __obf_state_661_3;
				}
				goto IL_007e;
			__obf_state_661_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterChangeInfo)(this)).SettleId));
				goto IL_00b9;
			__obf_state_661_8:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_661_6:
				((RepeatedField<IntKV>)(attrList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_attrList_codec));
				((RepeatedField<IntKV>)(attrExtraList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_attrExtraList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_661_8;
				}
				return;
			__obf_state_661_default:
				if (((ZoneCultivateCharacterChangeInfo)(this)).ChangedType != 0)
				{
					goto __obf_state_661_5;
				}
				goto IL_0121;
			__obf_state_661_9:
				if (((ZoneCultivateCharacterChangeInfo)(this)).SettleId != 0)
				{
					goto __obf_state_661_0;
				}
				goto IL_00b9;
			__obf_state_661_2:
				if (((ZoneCultivateCharacterChangeInfo)(this)).IsSuccess != 0)
				{
					goto __obf_state_661_4;
				}
				goto IL_016e;
			__obf_state_661_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterChangeInfo)(this)).Pressure));
				goto IL_007e;
			__obf_state_661_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterChangeInfo)(this)).IsSuccess));
					goto IL_016e;
				}
			IL_016e:
				goto __obf_state_661_6;
			IL_0121:
				goto __obf_state_661_9;
			IL_007e:
				goto __obf_state_661_2;
			IL_00b9:
				goto __obf_state_661_1;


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
				case 9:
					num2 += ((RepeatedField<IntKV>)(attrList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_attrList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<IntKV>)(attrExtraList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_attrExtraList_codec))));
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					if (((ZoneCultivateCharacterChangeInfo)(this)).SettleId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0128;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterChangeInfo)(this)).IsSuccess))));
					goto IL_0189;
				case 8:
					if (((ZoneCultivateCharacterChangeInfo)(this)).Pressure != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0173;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterChangeInfo)(this)).SettleId));
					goto IL_0128;
				case 5:
					if (((ZoneCultivateCharacterChangeInfo)(this)).IsSuccess != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0189;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterChangeInfo)(this)).ChangedType));
					goto IL_00e4;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateCharacterChangeInfo)(this)).ChangedType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e4;
				case 6:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterChangeInfo)(this)).Pressure))))));
						goto IL_0173;
					}
					IL_00e4:
					num = 2;
					continue;
					IL_0128:
					num = 8;
					continue;
					IL_0173:
					num = 5;
					continue;
					IL_0189:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCharacterChangeInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_662_default;
			__obf_state_662_3:
				if (((ZoneCultivateCharacterChangeInfo)(other)).IsSuccess != 0)
				{
					goto __obf_state_662_0;
				}
				goto IL_005e;
			__obf_state_662_2:
				((ZoneCultivateCharacterChangeInfo)(this)).SettleId = (((ZoneCultivateCharacterChangeInfo)(other)).SettleId);
				goto IL_00d4;
			__obf_state_662_6:
				if (((ZoneCultivateCharacterChangeInfo)(other)).Pressure != 0)
				{
					goto __obf_state_662_1;
				}
				goto IL_0090;
			__obf_state_662_8:
				if (((ZoneCultivateCharacterChangeInfo)(other)).SettleId != 0)
				{
					goto __obf_state_662_2;
				}
				goto IL_00d4;
			__obf_state_662_default:
				if (((ZoneCultivateCharacterChangeInfo)(other)).ChangedType != 0)
				{
					goto __obf_state_662_4;
				}
				goto IL_00c4;
			__obf_state_662_1:
				((ZoneCultivateCharacterChangeInfo)(this)).Pressure = (((ZoneCultivateCharacterChangeInfo)(other)).Pressure);
				goto IL_0090;
			__obf_state_662_4:
				((ZoneCultivateCharacterChangeInfo)(this)).ChangedType = (((ZoneCultivateCharacterChangeInfo)(other)).ChangedType);
				goto IL_00c4;
			__obf_state_662_0:
				((ZoneCultivateCharacterChangeInfo)(this)).IsSuccess = (((ZoneCultivateCharacterChangeInfo)(other)).IsSuccess);
				goto IL_005e;
			__obf_state_662_5:
				{
					((RepeatedField<IntKV>)(attrList_)).Add((IEnumerable<IntKV>)(other.attrList_));
					((RepeatedField<IntKV>)(attrExtraList_)).Add((IEnumerable<IntKV>)(other.attrExtraList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d4:
				goto __obf_state_662_6;
			IL_00c4:
				goto __obf_state_662_8;
			IL_005e:
				goto __obf_state_662_5;
			IL_0090:
				goto __obf_state_662_3;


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
					case 1:
						if (num2 != (uint)98)
						{
							goto IL_01d2;
						}
						num = 3;
						continue;
					case 7:
						((ZoneCultivateCharacterChangeInfo)(this)).ChangedType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 != (uint)16) ? 0 : 9);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 3:
						((RepeatedField<IntKV>)(attrExtraList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_attrExtraList_codec));
						break;
					case 8:
						num = ((num2 == (uint)8) ? 7 : 14);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 12:
						num = ((num2 == (uint)32) ? 11 : 13);
						continue;
					case 4:
						((ZoneCultivateCharacterChangeInfo)(this)).Pressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((ZoneCultivateCharacterChangeInfo)(this)).IsSuccess = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 != (uint)90) ? 1 : 10);
						continue;
					case 9:
						((ZoneCultivateCharacterChangeInfo)(this)).SettleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 == (uint)(24))
						{
							num = 4;
							continue;
						}
						goto IL_01d2;
					default:
						num = ((num2 <= (uint)(24)) ? 8 : 12);
						continue;
					case 10:
						{
							((RepeatedField<IntKV>)(attrList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_attrList_codec));
							break;
						}
						IL_01d2:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

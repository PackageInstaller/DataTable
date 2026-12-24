namespace Vcm.Protocol
{
	public sealed class ZoneCultivateDaySettleStageCharacterInfo : IMessage<ZoneCultivateDaySettleStageCharacterInfo>, IMessage, IEquatable<ZoneCultivateDaySettleStageCharacterInfo>, IDeepCloneable<ZoneCultivateDaySettleStageCharacterInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateDaySettleStageCharacterInfo> _parser = new MessageParser<ZoneCultivateDaySettleStageCharacterInfo>(() => new ZoneCultivateDaySettleStageCharacterInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int PressureFieldNumber = 2;

		private int pressure_;

		public const int LiveExtraRewardFieldNumber = 3;

		private int liveExtraReward_;

		public const int TrainExtraRewardFieldNumber = 4;

		private int trainExtraReward_;

		public const int AttrListFieldNumber = 11;

		private static readonly FieldCodec<IntKV> _repeated_attrList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> attrList_ = new RepeatedField<IntKV>();

		public const int StatusListFieldNumber = 12;

		private static readonly FieldCodec<ZoneCultivateCharacterStatusInfo> _repeated_statusList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<ZoneCultivateCharacterStatusInfo>)(ZoneCultivateCharacterStatusInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterStatusInfo> statusList_ = new RepeatedField<ZoneCultivateCharacterStatusInfo>();

		public const int SpecialListFieldNumber = 13;

		private static readonly FieldCodec<IntKV> _repeated_specialList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> specialList_ = new RepeatedField<IntKV>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateDaySettleStageCharacterInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1468429859), (1466438143))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateDaySettleStageCharacterInfo.Descriptor;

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
		public int LiveExtraReward
		{
			get
			{
				return liveExtraReward_;
			}
			set
			{
				liveExtraReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TrainExtraReward
		{
			get
			{
				return trainExtraReward_;
			}
			set
			{
				trainExtraReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> AttrList => attrList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterStatusInfo> StatusList => statusList_;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> SpecialList => specialList_;

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageCharacterInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageCharacterInfo(ZoneCultivateDaySettleStageCharacterInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			pressure_ = other.pressure_;
			liveExtraReward_ = other.liveExtraReward_;
			trainExtraReward_ = other.trainExtraReward_;
			attrList_ = ((RepeatedField<IntKV>)(other.attrList_)).Clone();
			statusList_ = ((RepeatedField<ZoneCultivateCharacterStatusInfo>)(other.statusList_)).Clone();
			specialList_ = ((RepeatedField<IntKV>)(other.specialList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageCharacterInfo Clone()
		{
			return new ZoneCultivateDaySettleStageCharacterInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateDaySettleStageCharacterInfo)(this)).Equals((ZoneCultivateDaySettleStageCharacterInfo)(other as ZoneCultivateDaySettleStageCharacterInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateDaySettleStageCharacterInfo other)
		{
			int num = ((other == null) ? 0 : 11);
			while (true)
			{
				switch (num)
				{
				case 17:
					num = ((((ZoneCultivateDaySettleStageCharacterInfo)(this)).TrainExtraReward == ((ZoneCultivateDaySettleStageCharacterInfo)(other)).TrainExtraReward) ? 5 : 15);
					break;
				case 10:
					num = ((((ZoneCultivateDaySettleStageCharacterInfo)(this)).Pressure != ((ZoneCultivateDaySettleStageCharacterInfo)(other)).Pressure) ? 12 : 3);
					break;
				case 16:
					num = ((!((RepeatedField<IntKV>)(specialList_)).Equals((RepeatedField<IntKV>)(other.specialList_))) ? 1 : 9);
					break;
				case 11:
					num = ((other == this) ? 14 : 2);
					break;
				case 5:
					num = ((!((RepeatedField<IntKV>)(attrList_)).Equals((RepeatedField<IntKV>)(other.attrList_))) ? 6 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((ZoneCultivateDaySettleStageCharacterInfo)(this)).LiveExtraReward == ((ZoneCultivateDaySettleStageCharacterInfo)(other)).LiveExtraReward) ? 17 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = (((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).Equals((RepeatedField<ZoneCultivateCharacterStatusInfo>)(other.statusList_)) ? 16 : 8);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((ZoneCultivateDaySettleStageCharacterInfo)(this)).IpId == ((ZoneCultivateDaySettleStageCharacterInfo)(other)).IpId) ? 10 : 13);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).LiveExtraReward != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0060;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateDaySettleStageCharacterInfo)(this)).Pressure.GetHashCode()));
					goto IL_0120;
				case 8:
					if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).TrainExtraReward != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0048;
				case 5:
					num2 ^= attrList_.GetHashCode();
					num2 ^= statusList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (specialList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateDaySettleStageCharacterInfo)(this)).IpId.GetHashCode()));
					goto IL_012b;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).Pressure != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0120;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateDaySettleStageCharacterInfo)(this)).LiveExtraReward.GetHashCode()));
					goto IL_0060;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateDaySettleStageCharacterInfo)(this)).TrainExtraReward.GetHashCode()));
					goto IL_0048;
				default:
					{
						num2 = 1;
						if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).IpId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_012b;
					}
					IL_0120:
					num = 0;
					continue;
					IL_012b:
					num = 3;
					continue;
					IL_0060:
					num = 8;
					continue;
					IL_0048:
					num = 5;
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
						goto __obf_state_668_default;
			__obf_state_668_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDaySettleStageCharacterInfo)(this)).IpId));
				goto IL_0069;
			__obf_state_668_3:
				if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).TrainExtraReward != 0)
				{
					goto __obf_state_668_1;
				}
				goto IL_013a;
			__obf_state_668_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDaySettleStageCharacterInfo)(this)).Pressure));
				goto IL_0145;
			__obf_state_668_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_668_6:
				((RepeatedField<IntKV>)(attrList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_attrList_codec));
				((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterStatusInfo>)(_repeated_statusList_codec));
				((RepeatedField<IntKV>)(specialList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_specialList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_668_7;
				}
				return;
			__obf_state_668_default:
				if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).IpId != 0)
				{
					goto __obf_state_668_2;
				}
				goto IL_0069;
			__obf_state_668_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDaySettleStageCharacterInfo)(this)).TrainExtraReward));
				goto IL_013a;
			__obf_state_668_5:
				if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).Pressure != 0)
				{
					goto __obf_state_668_9;
				}
				goto IL_0145;
			__obf_state_668_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDaySettleStageCharacterInfo)(this)).LiveExtraReward));
				goto IL_01df;
			__obf_state_668_4:
				{
					if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).LiveExtraReward != 0)
					{
						goto __obf_state_668_8;
					}
					goto IL_01df;
				}
			IL_01df:
				goto __obf_state_668_3;
			IL_0069:
				goto __obf_state_668_5;
			IL_013a:
				goto __obf_state_668_6;
			IL_0145:
				goto __obf_state_668_4;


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
				case 8:
					if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).Pressure != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0229;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateDaySettleStageCharacterInfo)(this)).Pressure));
					goto IL_0229;
				default:
					num2 = 0;
					if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).IpId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0046;
				case 3:
					num2 += ((RepeatedField<IntKV>)(attrList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_attrList_codec));
					num2 += ((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterStatusInfo>)(_repeated_statusList_codec));
					num2 += ((RepeatedField<IntKV>)(specialList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_specialList_codec));
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateDaySettleStageCharacterInfo)(this)).IpId))));
					goto IL_0046;
				case 1:
					if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).TrainExtraReward != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0118;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateDaySettleStageCharacterInfo)(this)).LiveExtraReward))))));
					goto IL_0060;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateDaySettleStageCharacterInfo)(this)).TrainExtraReward));
					goto IL_0118;
				case 5:
					{
						if (((ZoneCultivateDaySettleStageCharacterInfo)(this)).LiveExtraReward != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0060;
					}
					IL_0046:
					num = 8;
					continue;
					IL_0060:
					num = 1;
					continue;
					IL_0118:
					num = 3;
					continue;
					IL_0229:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateDaySettleStageCharacterInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_669_default;
			__obf_state_669_8:
				((ZoneCultivateDaySettleStageCharacterInfo)(this)).TrainExtraReward = (((ZoneCultivateDaySettleStageCharacterInfo)(other)).TrainExtraReward);
				goto IL_0105;
			__obf_state_669_1:
				if (((ZoneCultivateDaySettleStageCharacterInfo)(other)).Pressure != 0)
				{
					goto __obf_state_669_6;
				}
				goto IL_00e4;
			__obf_state_669_6:
				((ZoneCultivateDaySettleStageCharacterInfo)(this)).Pressure = (((ZoneCultivateDaySettleStageCharacterInfo)(other)).Pressure);
				goto IL_00e4;
			__obf_state_669_2:
				if (((ZoneCultivateDaySettleStageCharacterInfo)(other)).TrainExtraReward != 0)
				{
					goto __obf_state_669_8;
				}
				goto IL_0105;
			__obf_state_669_3:
				((ZoneCultivateDaySettleStageCharacterInfo)(this)).IpId = (((ZoneCultivateDaySettleStageCharacterInfo)(other)).IpId);
				goto IL_00bf;
			__obf_state_669_7:
				if (((ZoneCultivateDaySettleStageCharacterInfo)(other)).LiveExtraReward != 0)
				{
					goto __obf_state_669_4;
				}
				goto IL_0055;
			__obf_state_669_default:
				if (((ZoneCultivateDaySettleStageCharacterInfo)(other)).IpId != 0)
				{
					goto __obf_state_669_3;
				}
				goto IL_00bf;
			__obf_state_669_4:
				((ZoneCultivateDaySettleStageCharacterInfo)(this)).LiveExtraReward = (((ZoneCultivateDaySettleStageCharacterInfo)(other)).LiveExtraReward);
				goto IL_0055;
			__obf_state_669_0:
				{
					((RepeatedField<IntKV>)(attrList_)).Add((IEnumerable<IntKV>)(other.attrList_));
					((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).Add((IEnumerable<ZoneCultivateCharacterStatusInfo>)(other.statusList_));
					((RepeatedField<IntKV>)(specialList_)).Add((IEnumerable<IntKV>)(other.specialList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0105:
				goto __obf_state_669_0;
			IL_00e4:
				goto __obf_state_669_7;
			IL_0055:
				goto __obf_state_669_2;
			IL_00bf:
				goto __obf_state_669_1;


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
					default:
						num = ((num2 > (uint)(24)) ? 7 : 14);
						continue;
					case 5:
						((ZoneCultivateDaySettleStageCharacterInfo)(this)).TrainExtraReward = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)98) ? 10 : 8);
						continue;
					case 10:
						((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterStatusInfo>)(_repeated_statusList_codec));
						break;
					case 3:
						if (num2 == (uint)90)
						{
							num = 4;
							continue;
						}
						goto IL_009c;
					case 13:
						((ZoneCultivateDaySettleStageCharacterInfo)(this)).Pressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 17:
						num = ((num2 == (uint)16) ? 13 : 12);
						continue;
					case 16:
						((ZoneCultivateDaySettleStageCharacterInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if (num2 == (uint)106)
						{
							num = 11;
							continue;
						}
						goto IL_009c;
					case 1:
						((ZoneCultivateDaySettleStageCharacterInfo)(this)).LiveExtraReward = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 == (uint)(24))
						{
							num = 1;
							continue;
						}
						goto IL_009c;
					case 14:
						num = ((num2 == (uint)8) ? 16 : 17);
						continue;
					case 15:
						num = ((num2 != (uint)32) ? 3 : 5);
						continue;
					case 11:
						((RepeatedField<IntKV>)(specialList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_specialList_codec));
						break;
					case 4:
						((RepeatedField<IntKV>)(attrList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_attrList_codec));
						break;
					case 7:
						{
							num = ((num2 > (uint)90) ? 9 : 15);
							continue;
						}
						IL_009c:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

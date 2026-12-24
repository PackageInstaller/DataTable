namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCharacterStatusInfo : IMessage<ZoneCultivateCharacterStatusInfo>, IMessage, IEquatable<ZoneCultivateCharacterStatusInfo>, IDeepCloneable<ZoneCultivateCharacterStatusInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCharacterStatusInfo> _parser = new MessageParser<ZoneCultivateCharacterStatusInfo>(() => new ZoneCultivateCharacterStatusInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int ScheduleIdFieldNumber = 2;

		private int scheduleId_;

		public const int RemainScheduleFieldNumber = 3;

		private int remainSchedule_;

		public const int StageFieldNumber = 4;

		private int stage_;

		public const int TimeStampFieldNumber = 5;

		private int timeStamp_;

		public const int InvisibleFieldNumber = 6;

		private int invisible_;

		public const int InvisibleRemainFieldNumber = 7;

		private int invisibleRemain_;

		public const int StatusBuffTypeFieldNumber = 8;

		private int statusBuffType_;

		public const int EffectListFieldNumber = 11;

		private static readonly FieldCodec<CCultivationEffectInfo> _repeated_effectList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<CCultivationEffectInfo>)(CCultivationEffectInfo.Parser));

		private readonly RepeatedField<CCultivationEffectInfo> effectList_ = new RepeatedField<CCultivationEffectInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCharacterStatusInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCharacterStatusInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleId
		{
			get
			{
				return scheduleId_;
			}
			set
			{
				scheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainSchedule
		{
			get
			{
				return remainSchedule_;
			}
			set
			{
				remainSchedule_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Stage
		{
			get
			{
				return stage_;
			}
			set
			{
				stage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TimeStamp
		{
			get
			{
				return timeStamp_;
			}
			set
			{
				timeStamp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Invisible
		{
			get
			{
				return invisible_;
			}
			set
			{
				invisible_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InvisibleRemain
		{
			get
			{
				return invisibleRemain_;
			}
			set
			{
				invisibleRemain_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StatusBuffType
		{
			get
			{
				return statusBuffType_;
			}
			set
			{
				statusBuffType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationEffectInfo> EffectList => effectList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterStatusInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterStatusInfo(ZoneCultivateCharacterStatusInfo other)
			: this()
		{
			id_ = other.id_;
			scheduleId_ = other.scheduleId_;
			remainSchedule_ = other.remainSchedule_;
			stage_ = other.stage_;
			timeStamp_ = other.timeStamp_;
			invisible_ = other.invisible_;
			invisibleRemain_ = other.invisibleRemain_;
			statusBuffType_ = other.statusBuffType_;
			effectList_ = ((RepeatedField<CCultivationEffectInfo>)(other.effectList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterStatusInfo Clone()
		{
			return new ZoneCultivateCharacterStatusInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCharacterStatusInfo)(this)).Equals((ZoneCultivateCharacterStatusInfo)(other as ZoneCultivateCharacterStatusInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCharacterStatusInfo other)
		{
			int num = ((other != null) ? 13 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((ZoneCultivateCharacterStatusInfo)(this)).TimeStamp != ((ZoneCultivateCharacterStatusInfo)(other)).TimeStamp) ? 10 : 1);
					break;
				case 14:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = (((RepeatedField<CCultivationEffectInfo>)(effectList_)).Equals((RepeatedField<CCultivationEffectInfo>)(other.effectList_)) ? 8 : 9);
					break;
				case 11:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneCultivateCharacterStatusInfo)(this)).InvisibleRemain == ((ZoneCultivateCharacterStatusInfo)(other)).InvisibleRemain) ? 21 : 19);
					break;
				case 1:
					num = ((((ZoneCultivateCharacterStatusInfo)(this)).Invisible != ((ZoneCultivateCharacterStatusInfo)(other)).Invisible) ? 18 : 6);
					break;
				case 19:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneCultivateCharacterStatusInfo)(this)).ScheduleId != ((ZoneCultivateCharacterStatusInfo)(other)).ScheduleId) ? 11 : 17);
					break;
				case 20:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneCultivateCharacterStatusInfo)(this)).Id != ((ZoneCultivateCharacterStatusInfo)(other)).Id) ? 2 : 0);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((ZoneCultivateCharacterStatusInfo)(this)).RemainSchedule == ((ZoneCultivateCharacterStatusInfo)(other)).RemainSchedule) ? 16 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((other == this) ? 15 : 7);
					break;
				case 5:
					return (byte)(0) != 0;
				case 15:
					return (byte)(1) != 0;
				case 21:
					num = ((((ZoneCultivateCharacterStatusInfo)(this)).StatusBuffType == ((ZoneCultivateCharacterStatusInfo)(other)).StatusBuffType) ? 12 : 20);
					break;
				case 16:
					num = ((((ZoneCultivateCharacterStatusInfo)(this)).Stage != ((ZoneCultivateCharacterStatusInfo)(other)).Stage) ? 14 : 3);
					break;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterStatusInfo)(this)).InvisibleRemain.GetHashCode()));
					goto IL_02a2;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterStatusInfo)(this)).Invisible.GetHashCode()));
					goto IL_00f5;
				case 11:
					if (((ZoneCultivateCharacterStatusInfo)(this)).ScheduleId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0186;
				case 17:
					if (((ZoneCultivateCharacterStatusInfo)(this)).Invisible != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00f5;
				case 13:
					if (((ZoneCultivateCharacterStatusInfo)(this)).StatusBuffType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_026e;
				case 12:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 15:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterStatusInfo)(this)).Id.GetHashCode()));
					goto IL_020d;
				case 0:
					if (((ZoneCultivateCharacterStatusInfo)(this)).RemainSchedule != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0127;
				case 6:
					num2 ^= effectList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 10:
					num2 ^= ((ZoneCultivateCharacterStatusInfo)(this)).TimeStamp.GetHashCode();
					goto IL_01c6;
				case 5:
					if (((ZoneCultivateCharacterStatusInfo)(this)).InvisibleRemain != 0)
					{
						num = 16;
						continue;
					}
					goto IL_02a2;
				case 2:
					num2 ^= ((ZoneCultivateCharacterStatusInfo)(this)).RemainSchedule.GetHashCode();
					goto IL_0127;
				case 3:
					num2 ^= ((ZoneCultivateCharacterStatusInfo)(this)).StatusBuffType.GetHashCode();
					goto IL_026e;
				case 14:
					num2 ^= ((ZoneCultivateCharacterStatusInfo)(this)).ScheduleId.GetHashCode();
					goto IL_0186;
				case 7:
					num2 ^= ((ZoneCultivateCharacterStatusInfo)(this)).Stage.GetHashCode();
					goto IL_0297;
				default:
					num2 = 1;
					if (((ZoneCultivateCharacterStatusInfo)(this)).Id != 0)
					{
						num = 15;
						continue;
					}
					goto IL_020d;
				case 4:
					if (((ZoneCultivateCharacterStatusInfo)(this)).Stage != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0297;
				case 9:
					{
						if (((ZoneCultivateCharacterStatusInfo)(this)).TimeStamp != 0)
						{
							num = 10;
							continue;
						}
						goto IL_01c6;
					}
					IL_0297:
					num = 9;
					continue;
					IL_02a2:
					num = 13;
					continue;
					IL_01c6:
					num = 17;
					continue;
					IL_0186:
					num = 0;
					continue;
					IL_0127:
					num = 4;
					continue;
					IL_020d:
					num = 11;
					continue;
					IL_00f5:
					num = 5;
					continue;
					IL_026e:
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
						goto __obf_state_610_default;
			__obf_state_610_0:
				if (((ZoneCultivateCharacterStatusInfo)(this)).RemainSchedule != 0)
				{
					goto __obf_state_610_2;
				}
				goto IL_021e;
			__obf_state_610_default:
				if (((ZoneCultivateCharacterStatusInfo)(this)).Id != 0)
				{
					goto __obf_state_610_15;
				}
				goto IL_00b2;
			__obf_state_610_1:
				if (((ZoneCultivateCharacterStatusInfo)(this)).StatusBuffType != 0)
				{
					goto __obf_state_610_13;
				}
				goto IL_02cf;
			__obf_state_610_14:
				((RepeatedField<CCultivationEffectInfo>)(effectList_)).WriteTo(ref output, (FieldCodec<CCultivationEffectInfo>)(_repeated_effectList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_610_10;
				}
				return;
			__obf_state_610_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterStatusInfo)(this)).TimeStamp));
				goto IL_007b;
			__obf_state_610_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterStatusInfo)(this)).ScheduleId));
				goto IL_0251;
			__obf_state_610_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_610_9:
				if (((ZoneCultivateCharacterStatusInfo)(this)).TimeStamp != 0)
				{
					goto __obf_state_610_3;
				}
				goto IL_007b;
			__obf_state_610_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterStatusInfo)(this)).StatusBuffType));
				goto IL_02cf;
			__obf_state_610_11:
				if (((ZoneCultivateCharacterStatusInfo)(this)).ScheduleId != 0)
				{
					goto __obf_state_610_12;
				}
				goto IL_0251;
			__obf_state_610_4:
				if (((ZoneCultivateCharacterStatusInfo)(this)).InvisibleRemain != 0)
				{
					goto __obf_state_610_8;
				}
				goto IL_02c4;
			__obf_state_610_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterStatusInfo)(this)).Stage));
				goto IL_0114;
			__obf_state_610_17:
				if (((ZoneCultivateCharacterStatusInfo)(this)).Stage != 0)
				{
					goto __obf_state_610_7;
				}
				goto IL_0114;
			__obf_state_610_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterStatusInfo)(this)).RemainSchedule));
				goto IL_021e;
			__obf_state_610_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterStatusInfo)(this)).Invisible));
				goto IL_0073;
			__obf_state_610_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterStatusInfo)(this)).InvisibleRemain));
				goto IL_02c4;
			__obf_state_610_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterStatusInfo)(this)).Id));
				goto IL_00b2;
			__obf_state_610_5:
				{
					if (((ZoneCultivateCharacterStatusInfo)(this)).Invisible != 0)
					{
						goto __obf_state_610_16;
					}
					goto IL_0073;
				}
			IL_0073:
				goto __obf_state_610_4;
			IL_0114:
				goto __obf_state_610_9;
			IL_02cf:
				goto __obf_state_610_14;
			IL_02c4:
				goto __obf_state_610_1;
			IL_021e:
				goto __obf_state_610_17;
			IL_0251:
				goto __obf_state_610_0;
			IL_007b:
				goto __obf_state_610_5;
			IL_00b2:
				goto __obf_state_610_11;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (((ZoneCultivateCharacterStatusInfo)(this)).TimeStamp != 0)
					{
						num = 16;
						continue;
					}
					goto IL_02e7;
				case 3:
					if (((ZoneCultivateCharacterStatusInfo)(this)).InvisibleRemain != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02f2;
				case 0:
					if (((ZoneCultivateCharacterStatusInfo)(this)).RemainSchedule != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01c0;
				case 11:
					if (((ZoneCultivateCharacterStatusInfo)(this)).Stage != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0229;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterStatusInfo)(this)).RemainSchedule))));
					goto IL_01c0;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterStatusInfo)(this)).StatusBuffType));
					goto IL_01e1;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterStatusInfo)(this)).Id));
					goto IL_0338;
				case 9:
					if (((ZoneCultivateCharacterStatusInfo)(this)).Invisible != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0343;
				case 10:
					if (((ZoneCultivateCharacterStatusInfo)(this)).ScheduleId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0273;
				case 2:
					if (((ZoneCultivateCharacterStatusInfo)(this)).StatusBuffType != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01e1;
				case 16:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterStatusInfo)(this)).TimeStamp))));
					goto IL_02e7;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterStatusInfo)(this)).InvisibleRemain));
					goto IL_02f2;
				case 6:
					num2 += ((RepeatedField<CCultivationEffectInfo>)(effectList_)).CalculateSize((FieldCodec<CCultivationEffectInfo>)(_repeated_effectList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterStatusInfo)(this)).Invisible))))));
					goto IL_0343;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterStatusInfo)(this)).ScheduleId))));
					goto IL_0273;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterStatusInfo)(this)).Stage))));
					goto IL_0229;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneCultivateCharacterStatusInfo)(this)).Id != 0)
						{
							num = 13;
							continue;
						}
						goto IL_0338;
					}
					IL_01c0:
					num = 11;
					continue;
					IL_0273:
					num = 0;
					continue;
					IL_02e7:
					num = 9;
					continue;
					IL_0343:
					num = 3;
					continue;
					IL_0338:
					num = 10;
					continue;
					IL_01e1:
					num = 6;
					continue;
					IL_02f2:
					num = 2;
					continue;
					IL_0229:
					num = 14;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCharacterStatusInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_611_default;
			__obf_state_611_8:
				((ZoneCultivateCharacterStatusInfo)(this)).ScheduleId = (((ZoneCultivateCharacterStatusInfo)(other)).ScheduleId);
				goto IL_0214;
			__obf_state_611_3:
				((ZoneCultivateCharacterStatusInfo)(this)).StatusBuffType = (((ZoneCultivateCharacterStatusInfo)(other)).StatusBuffType);
				goto IL_01e9;
			__obf_state_611_13:
				((ZoneCultivateCharacterStatusInfo)(this)).TimeStamp = (((ZoneCultivateCharacterStatusInfo)(other)).TimeStamp);
				goto IL_014f;
			__obf_state_611_14:
				if (((ZoneCultivateCharacterStatusInfo)(other)).Invisible != 0)
				{
					goto __obf_state_611_11;
				}
				goto IL_0180;
			__obf_state_611_10:
				((ZoneCultivateCharacterStatusInfo)(this)).Stage = (((ZoneCultivateCharacterStatusInfo)(other)).Stage);
				goto IL_01f4;
			__obf_state_611_4:
				if (((ZoneCultivateCharacterStatusInfo)(other)).TimeStamp != 0)
				{
					goto __obf_state_611_13;
				}
				goto IL_014f;
			__obf_state_611_1:
				((ZoneCultivateCharacterStatusInfo)(this)).Id = (((ZoneCultivateCharacterStatusInfo)(other)).Id);
				goto IL_00b3;
			__obf_state_611_16:
				if (((ZoneCultivateCharacterStatusInfo)(other)).InvisibleRemain != 0)
				{
					goto __obf_state_611_12;
				}
				goto IL_00be;
			__obf_state_611_12:
				((ZoneCultivateCharacterStatusInfo)(this)).InvisibleRemain = (((ZoneCultivateCharacterStatusInfo)(other)).InvisibleRemain);
				goto IL_00be;
			__obf_state_611_6:
				if (((ZoneCultivateCharacterStatusInfo)(other)).ScheduleId != 0)
				{
					goto __obf_state_611_8;
				}
				goto IL_0214;
			__obf_state_611_15:
				if (((ZoneCultivateCharacterStatusInfo)(other)).StatusBuffType != 0)
				{
					goto __obf_state_611_3;
				}
				goto IL_01e9;
			__obf_state_611_11:
				((ZoneCultivateCharacterStatusInfo)(this)).Invisible = (((ZoneCultivateCharacterStatusInfo)(other)).Invisible);
				goto IL_0180;
			__obf_state_611_0:
				if (((ZoneCultivateCharacterStatusInfo)(other)).Stage != 0)
				{
					goto __obf_state_611_10;
				}
				goto IL_01f4;
			__obf_state_611_default:
				if (((ZoneCultivateCharacterStatusInfo)(other)).Id != 0)
				{
					goto __obf_state_611_1;
				}
				goto IL_00b3;
			__obf_state_611_5:
				((ZoneCultivateCharacterStatusInfo)(this)).RemainSchedule = (((ZoneCultivateCharacterStatusInfo)(other)).RemainSchedule);
				goto IL_0235;
			__obf_state_611_9:
				if (((ZoneCultivateCharacterStatusInfo)(other)).RemainSchedule != 0)
				{
					goto __obf_state_611_5;
				}
				goto IL_0235;
			__obf_state_611_2:
				{
					((RepeatedField<CCultivationEffectInfo>)(effectList_)).Add((IEnumerable<CCultivationEffectInfo>)(other.effectList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0214:
				goto __obf_state_611_9;
			IL_0235:
				goto __obf_state_611_0;
			IL_0180:
				goto __obf_state_611_16;
			IL_014f:
				goto __obf_state_611_14;
			IL_01e9:
				goto __obf_state_611_2;
			IL_00be:
				goto __obf_state_611_15;
			IL_00b3:
				goto __obf_state_611_6;
			IL_01f4:
				goto __obf_state_611_4;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 22:
						num = ((num2 == (uint)(40)) ? 11 : 3);
						continue;
					case 5:
						((ZoneCultivateCharacterStatusInfo)(this)).RemainSchedule = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)64) ? 4 : 2);
						continue;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 18:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 20:
						num = ((num2 == (uint)56) ? 15 : 0);
						continue;
					case 3:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_011a;
						}
						num = 7;
						continue;
					case 19:
						num = ((num2 != (uint)8) ? 12 : 13);
						continue;
					case 16:
						((ZoneCultivateCharacterStatusInfo)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((RepeatedField<CCultivationEffectInfo>)(effectList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationEffectInfo>)(_repeated_effectList_codec));
						break;
					case 21:
						((ZoneCultivateCharacterStatusInfo)(this)).Stage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 <= (uint)16) ? 19 : 6);
						continue;
					case 13:
						((ZoneCultivateCharacterStatusInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 22 : 20);
						continue;
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 14 : 5);
						continue;
					case 2:
						((ZoneCultivateCharacterStatusInfo)(this)).StatusBuffType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ZoneCultivateCharacterStatusInfo)(this)).Invisible = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						if (num2 != (uint)32)
						{
							goto IL_011a;
						}
						num = 21;
						continue;
					case 11:
						((ZoneCultivateCharacterStatusInfo)(this)).TimeStamp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 != (uint)16)
						{
							goto IL_011a;
						}
						num = 16;
						continue;
					case 15:
						((ZoneCultivateCharacterStatusInfo)(this)).InvisibleRemain = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)32) ? 9 : 1);
						continue;
					case 4:
						{
							if (num2 == (uint)90)
							{
								num = 17;
								continue;
							}
							goto IL_011a;
						}
						IL_011a:
						num = 18;
						continue;
					}
					break;
				}
			}
		}
	}
}

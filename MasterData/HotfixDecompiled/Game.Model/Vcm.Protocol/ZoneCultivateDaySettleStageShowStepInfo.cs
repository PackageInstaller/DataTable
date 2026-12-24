namespace Vcm.Protocol
{
	public sealed class ZoneCultivateDaySettleStageShowStepInfo : IMessage<ZoneCultivateDaySettleStageShowStepInfo>, IMessage, IEquatable<ZoneCultivateDaySettleStageShowStepInfo>, IDeepCloneable<ZoneCultivateDaySettleStageShowStepInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateDaySettleStageShowStepInfo> _parser = new MessageParser<ZoneCultivateDaySettleStageShowStepInfo>(() => new ZoneCultivateDaySettleStageShowStepInfo());

		private UnknownFieldSet _unknownFields;

		public const int StepTypeFieldNumber = 1;

		private int stepType_;

		public const int FansFieldNumber = 2;

		private int fans_;

		public const int PointsFieldNumber = 3;

		private int points_;

		public const int CharacterListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCultivateDaySettleStageCharacterInfo> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCultivateDaySettleStageCharacterInfo>)(ZoneCultivateDaySettleStageCharacterInfo.Parser));

		private readonly RepeatedField<ZoneCultivateDaySettleStageCharacterInfo> characterList_ = new RepeatedField<ZoneCultivateDaySettleStageCharacterInfo>();

		public const int RewardCardListFieldNumber = 12;

		private static readonly FieldCodec<PlayerCultivateChessCardSimpleInfoMsg> _repeated_rewardCardList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<PlayerCultivateChessCardSimpleInfoMsg>)(PlayerCultivateChessCardSimpleInfoMsg.Parser));

		private readonly RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> rewardCardList_ = new RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateDaySettleStageShowStepInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[36];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateDaySettleStageShowStepInfo.Descriptor;

		[DebuggerNonUserCode]
		public int StepType
		{
			get
			{
				return stepType_;
			}
			set
			{
				stepType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Fans
		{
			get
			{
				return fans_;
			}
			set
			{
				fans_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Points
		{
			get
			{
				return points_;
			}
			set
			{
				points_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateDaySettleStageCharacterInfo> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> RewardCardList => rewardCardList_;

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageShowStepInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageShowStepInfo(ZoneCultivateDaySettleStageShowStepInfo other)
			: this()
		{
			stepType_ = other.stepType_;
			fans_ = other.fans_;
			points_ = other.points_;
			characterList_ = ((RepeatedField<ZoneCultivateDaySettleStageCharacterInfo>)(other.characterList_)).Clone();
			rewardCardList_ = ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.rewardCardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageShowStepInfo Clone()
		{
			return new ZoneCultivateDaySettleStageShowStepInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateDaySettleStageShowStepInfo)(this)).Equals((ZoneCultivateDaySettleStageShowStepInfo)(other as ZoneCultivateDaySettleStageShowStepInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateDaySettleStageShowStepInfo other)
		{
			int num = ((other == null) ? 4 : 11);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((other != this) ? 8 : 10);
					break;
				case 2:
					num = ((((ZoneCultivateDaySettleStageShowStepInfo)(this)).Points != ((ZoneCultivateDaySettleStageShowStepInfo)(other)).Points) ? 0 : 3);
					break;
				case 10:
					return (byte)(1) != 0;
				case 6:
					num = ((!((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(rewardCardList_)).Equals((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.rewardCardList_))) ? 1 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 8:
					num = ((((ZoneCultivateDaySettleStageShowStepInfo)(this)).StepType == ((ZoneCultivateDaySettleStageShowStepInfo)(other)).StepType) ? 13 : 12);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((ZoneCultivateDaySettleStageShowStepInfo)(this)).Fans == ((ZoneCultivateDaySettleStageShowStepInfo)(other)).Fans) ? 2 : 5);
					break;
				case 3:
					num = ((!((RepeatedField<ZoneCultivateDaySettleStageCharacterInfo>)(characterList_)).Equals((RepeatedField<ZoneCultivateDaySettleStageCharacterInfo>)(other.characterList_))) ? 9 : 6);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (characterList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (rewardCardList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					if (((ZoneCultivateDaySettleStageShowStepInfo)(this)).Fans != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0140;
				case 4:
					num2 ^= ((ZoneCultivateDaySettleStageShowStepInfo)(this)).Points.GetHashCode();
					goto IL_0055;
				case 6:
					if (((ZoneCultivateDaySettleStageShowStepInfo)(this)).Points != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0055;
				default:
					num2 = 1;
					if (((ZoneCultivateDaySettleStageShowStepInfo)(this)).StepType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_014b;
				case 7:
					num2 ^= ((ZoneCultivateDaySettleStageShowStepInfo)(this)).StepType.GetHashCode();
					goto IL_014b;
				case 1:
					{
						num2 ^= ((ZoneCultivateDaySettleStageShowStepInfo)(this)).Fans.GetHashCode();
						goto IL_0140;
					}
					IL_0140:
					num = 6;
					continue;
					IL_014b:
					num = 0;
					continue;
					IL_0055:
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
						goto __obf_state_670_default;
			__obf_state_670_0:
				if (((ZoneCultivateDaySettleStageShowStepInfo)(this)).Points != 0)
				{
					goto __obf_state_670_1;
				}
				goto IL_017f;
			__obf_state_670_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_670_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDaySettleStageShowStepInfo)(this)).Points));
				goto IL_017f;
			__obf_state_670_5:
				if (((ZoneCultivateDaySettleStageShowStepInfo)(this)).Fans != 0)
				{
					goto __obf_state_670_2;
				}
				goto IL_00a3;
			__obf_state_670_default:
				if (((ZoneCultivateDaySettleStageShowStepInfo)(this)).StepType != 0)
				{
					goto __obf_state_670_7;
				}
				goto IL_00bd;
			__obf_state_670_6:
				((RepeatedField<ZoneCultivateDaySettleStageCharacterInfo>)(characterList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateDaySettleStageCharacterInfo>)(_repeated_characterList_codec));
				((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(rewardCardList_)).WriteTo(ref output, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_rewardCardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_670_3;
				}
				return;
			__obf_state_670_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDaySettleStageShowStepInfo)(this)).StepType));
				goto IL_00bd;
			__obf_state_670_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDaySettleStageShowStepInfo)(this)).Fans));
					goto IL_00a3;
				}
			IL_00bd:
				goto __obf_state_670_5;
			IL_017f:
				goto __obf_state_670_6;
			IL_00a3:
				goto __obf_state_670_0;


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
				case 0:
					if (((ZoneCultivateDaySettleStageShowStepInfo)(this)).Fans != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01b8;
				case 2:
					if (((ZoneCultivateDaySettleStageShowStepInfo)(this)).Points != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 1:
					num2 += ((RepeatedField<ZoneCultivateDaySettleStageCharacterInfo>)(characterList_)).CalculateSize((FieldCodec<ZoneCultivateDaySettleStageCharacterInfo>)(_repeated_characterList_codec));
					num2 += ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(rewardCardList_)).CalculateSize((FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_rewardCardList_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateDaySettleStageShowStepInfo)(this)).Points))))));
					goto IL_0039;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateDaySettleStageShowStepInfo)(this)).StepType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005e;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateDaySettleStageShowStepInfo)(this)).StepType));
					goto IL_005e;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateDaySettleStageShowStepInfo)(this)).Fans))))));
					goto IL_01b8;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0039:
					num = 1;
					continue;
					IL_005e:
					num = 0;
					continue;
					IL_01b8:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateDaySettleStageShowStepInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_671_default;
			__obf_state_671_default:
				if (((ZoneCultivateDaySettleStageShowStepInfo)(other)).StepType != 0)
				{
					goto __obf_state_671_3;
				}
				goto IL_0082;
			__obf_state_671_5:
				if (((ZoneCultivateDaySettleStageShowStepInfo)(other)).Points != 0)
				{
					goto __obf_state_671_6;
				}
				goto IL_00da;
			__obf_state_671_3:
				((ZoneCultivateDaySettleStageShowStepInfo)(this)).StepType = (((ZoneCultivateDaySettleStageShowStepInfo)(other)).StepType);
				goto IL_0082;
			__obf_state_671_2:
				if (((ZoneCultivateDaySettleStageShowStepInfo)(other)).Fans != 0)
				{
					goto __obf_state_671_0;
				}
				goto IL_002c;
			__obf_state_671_6:
				((ZoneCultivateDaySettleStageShowStepInfo)(this)).Points = (((ZoneCultivateDaySettleStageShowStepInfo)(other)).Points);
				goto IL_00da;
			__obf_state_671_0:
				((ZoneCultivateDaySettleStageShowStepInfo)(this)).Fans = (((ZoneCultivateDaySettleStageShowStepInfo)(other)).Fans);
				goto IL_002c;
			__obf_state_671_1:
				{
					((RepeatedField<ZoneCultivateDaySettleStageCharacterInfo>)(characterList_)).Add((IEnumerable<ZoneCultivateDaySettleStageCharacterInfo>)(other.characterList_));
					((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(rewardCardList_)).Add((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(other.rewardCardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_671_5;
			IL_0082:
				goto __obf_state_671_2;
			IL_00da:
				goto __obf_state_671_1;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num2 != (uint)8) ? 7 : 5);
						continue;
					case 11:
						if (num2 != (uint)98)
						{
							goto IL_0073;
						}
						num = 9;
						continue;
					case 9:
						((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(rewardCardList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_rewardCardList_codec));
						break;
					case 6:
						num = ((num2 != (uint)90) ? 11 : 12);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 0:
						num = ((num2 == (uint)(24)) ? 10 : 6);
						continue;
					case 10:
						((ZoneCultivateDaySettleStageShowStepInfo)(this)).Points = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 0 : 4);
						continue;
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_0073;
						}
						num = 1;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 12:
						((RepeatedField<ZoneCultivateDaySettleStageCharacterInfo>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateDaySettleStageCharacterInfo>)(_repeated_characterList_codec));
						break;
					case 5:
						((ZoneCultivateDaySettleStageShowStepInfo)(this)).StepType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						{
							((ZoneCultivateDaySettleStageShowStepInfo)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0073:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneCultivateTeamChangeResultInfo : IMessage<ZoneCultivateTeamChangeResultInfo>, IMessage, IEquatable<ZoneCultivateTeamChangeResultInfo>, IDeepCloneable<ZoneCultivateTeamChangeResultInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateTeamChangeResultInfo> _parser = new MessageParser<ZoneCultivateTeamChangeResultInfo>(() => new ZoneCultivateTeamChangeResultInfo());

		private UnknownFieldSet _unknownFields;

		public const int FansFieldNumber = 1;

		private int fans_;

		public const int PointsFieldNumber = 2;

		private int points_;

		public const int FansExtraFieldNumber = 3;

		private int fansExtra_;

		public const int PointsExtraFieldNumber = 4;

		private int pointsExtra_;

		public const int OriginFansFieldNumber = 5;

		private int originFans_;

		public const int OriginPointsFieldNumber = 6;

		private int originPoints_;

		public const int ChessCardListFieldNumber = 11;

		private static readonly FieldCodec<PlayerCultivateChessCardSimpleInfoMsg> _repeated_chessCardList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PlayerCultivateChessCardSimpleInfoMsg>)(PlayerCultivateChessCardSimpleInfoMsg.Parser));

		private readonly RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> chessCardList_ = new RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>();

		public const int ExtraChessCardListFieldNumber = 12;

		private static readonly FieldCodec<PlayerCultivateChessCardSimpleInfoMsg> _repeated_extraChessCardList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<PlayerCultivateChessCardSimpleInfoMsg>)(PlayerCultivateChessCardSimpleInfoMsg.Parser));

		private readonly RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> extraChessCardList_ = new RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>();

		public const int EffectLiveChessCardListFieldNumber = 13;

		private static readonly FieldCodec<PlayerCultivateChessCardSimpleInfoMsg> _repeated_effectLiveChessCardList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<PlayerCultivateChessCardSimpleInfoMsg>)(PlayerCultivateChessCardSimpleInfoMsg.Parser));

		private readonly RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> effectLiveChessCardList_ = new RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>();

		public const int EffectTrainChessCardListFieldNumber = 14;

		private static readonly FieldCodec<PlayerCultivateChessCardSimpleInfoMsg> _repeated_effectTrainChessCardList_codec = FieldCodec.ForMessage(((uint)(114)), (MessageParser<PlayerCultivateChessCardSimpleInfoMsg>)(PlayerCultivateChessCardSimpleInfoMsg.Parser));

		private readonly RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> effectTrainChessCardList_ = new RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateTeamChangeResultInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[33];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateTeamChangeResultInfo.Descriptor;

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
		public int FansExtra
		{
			get
			{
				return fansExtra_;
			}
			set
			{
				fansExtra_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PointsExtra
		{
			get
			{
				return pointsExtra_;
			}
			set
			{
				pointsExtra_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OriginFans
		{
			get
			{
				return originFans_;
			}
			set
			{
				originFans_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OriginPoints
		{
			get
			{
				return originPoints_;
			}
			set
			{
				originPoints_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> ChessCardList => chessCardList_;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> ExtraChessCardList => extraChessCardList_;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> EffectLiveChessCardList => effectLiveChessCardList_;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> EffectTrainChessCardList => effectTrainChessCardList_;

		[DebuggerNonUserCode]
		public ZoneCultivateTeamChangeResultInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateTeamChangeResultInfo(ZoneCultivateTeamChangeResultInfo other)
			: this()
		{
			fans_ = other.fans_;
			points_ = other.points_;
			fansExtra_ = other.fansExtra_;
			pointsExtra_ = other.pointsExtra_;
			originFans_ = other.originFans_;
			originPoints_ = other.originPoints_;
			chessCardList_ = ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.chessCardList_)).Clone();
			extraChessCardList_ = ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.extraChessCardList_)).Clone();
			effectLiveChessCardList_ = ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.effectLiveChessCardList_)).Clone();
			effectTrainChessCardList_ = ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.effectTrainChessCardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateTeamChangeResultInfo Clone()
		{
			return new ZoneCultivateTeamChangeResultInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateTeamChangeResultInfo)(this)).Equals((ZoneCultivateTeamChangeResultInfo)(other as ZoneCultivateTeamChangeResultInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateTeamChangeResultInfo other)
		{
			int num = ((other == null) ? 5 : 18);
			while (true)
			{
				switch (num)
				{
				case 21:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 22:
					num = ((((ZoneCultivateTeamChangeResultInfo)(this)).FansExtra == ((ZoneCultivateTeamChangeResultInfo)(other)).FansExtra) ? 19 : 20);
					break;
				case 11:
					num = ((((ZoneCultivateTeamChangeResultInfo)(this)).OriginFans != ((ZoneCultivateTeamChangeResultInfo)(other)).OriginFans) ? 14 : 1);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((ZoneCultivateTeamChangeResultInfo)(this)).Points == ((ZoneCultivateTeamChangeResultInfo)(other)).Points) ? 22 : 2);
					break;
				case 8:
					return (byte)(0) != 0;
				case 10:
					num = (((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(effectTrainChessCardList_)).Equals((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.effectTrainChessCardList_)) ? 12 : 7);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 20:
					return (byte)(0) != 0;
				case 23:
					num = ((!((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(effectLiveChessCardList_)).Equals((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.effectLiveChessCardList_))) ? 9 : 10);
					break;
				case 6:
					num = ((((ZoneCultivateTeamChangeResultInfo)(this)).Fans != ((ZoneCultivateTeamChangeResultInfo)(other)).Fans) ? 8 : 13);
					break;
				case 4:
					num = ((!((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(extraChessCardList_)).Equals((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.extraChessCardList_))) ? 15 : 23);
					break;
				case 16:
					num = (((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(chessCardList_)).Equals((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.chessCardList_)) ? 4 : 17);
					break;
				case 19:
					num = ((((ZoneCultivateTeamChangeResultInfo)(this)).PointsExtra != ((ZoneCultivateTeamChangeResultInfo)(other)).PointsExtra) ? 21 : 11);
					break;
				case 15:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivateTeamChangeResultInfo)(this)).OriginPoints == ((ZoneCultivateTeamChangeResultInfo)(other)).OriginPoints) ? 16 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 9:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 18:
					num = ((other != this) ? 6 : 0);
					break;
				case 12:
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
				case 4:
					if (((ZoneCultivateTeamChangeResultInfo)(this)).OriginPoints != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0078;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateTeamChangeResultInfo)(this)).Points.GetHashCode()));
					goto IL_0061;
				case 0:
					if (((ZoneCultivateTeamChangeResultInfo)(this)).Points != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0061;
				case 13:
					num2 ^= ((ZoneCultivateTeamChangeResultInfo)(this)).Fans.GetHashCode();
					goto IL_01e8;
				case 9:
					if (((ZoneCultivateTeamChangeResultInfo)(this)).FansExtra != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01b0;
				case 2:
					num2 ^= ((ZoneCultivateTeamChangeResultInfo)(this)).OriginFans.GetHashCode();
					goto IL_0051;
				default:
					num2 = 1;
					if (((ZoneCultivateTeamChangeResultInfo)(this)).Fans != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01e8;
				case 10:
					num2 ^= chessCardList_.GetHashCode();
					num2 ^= extraChessCardList_.GetHashCode();
					num2 ^= effectLiveChessCardList_.GetHashCode();
					num2 ^= effectTrainChessCardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					if (((ZoneCultivateTeamChangeResultInfo)(this)).OriginFans != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0051;
				case 12:
					if (((ZoneCultivateTeamChangeResultInfo)(this)).PointsExtra != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00bb;
				case 7:
					num2 ^= ((ZoneCultivateTeamChangeResultInfo)(this)).OriginPoints.GetHashCode();
					goto IL_0078;
				case 11:
					num2 ^= ((ZoneCultivateTeamChangeResultInfo)(this)).PointsExtra.GetHashCode();
					goto IL_00bb;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateTeamChangeResultInfo)(this)).FansExtra.GetHashCode()));
						goto IL_01b0;
					}
					IL_00bb:
					num = 1;
					continue;
					IL_0078:
					num = 10;
					continue;
					IL_0061:
					num = 9;
					continue;
					IL_0051:
					num = 4;
					continue;
					IL_01b0:
					num = 12;
					continue;
					IL_01e8:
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
						goto __obf_state_665_default;
			__obf_state_665_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTeamChangeResultInfo)(this)).OriginPoints));
				goto IL_00a7;
			__obf_state_665_6:
				if (((ZoneCultivateTeamChangeResultInfo)(this)).OriginFans != 0)
				{
					goto __obf_state_665_13;
				}
				goto IL_0220;
			__obf_state_665_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTeamChangeResultInfo)(this)).Fans));
				goto IL_01c3;
			__obf_state_665_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTeamChangeResultInfo)(this)).Points));
				goto IL_0110;
			__obf_state_665_8:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_665_5:
				((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(chessCardList_)).WriteTo(ref output, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_chessCardList_codec));
				((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(extraChessCardList_)).WriteTo(ref output, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_extraChessCardList_codec));
				((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(effectLiveChessCardList_)).WriteTo(ref output, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_effectLiveChessCardList_codec));
				((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(effectTrainChessCardList_)).WriteTo(ref output, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_effectTrainChessCardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_665_8;
				}
				return;
			__obf_state_665_9:
				if (((ZoneCultivateTeamChangeResultInfo)(this)).FansExtra != 0)
				{
					goto __obf_state_665_2;
				}
				goto IL_0291;
			__obf_state_665_4:
				if (((ZoneCultivateTeamChangeResultInfo)(this)).Points != 0)
				{
					goto __obf_state_665_11;
				}
				goto IL_0110;
			__obf_state_665_12:
				if (((ZoneCultivateTeamChangeResultInfo)(this)).OriginPoints != 0)
				{
					goto __obf_state_665_1;
				}
				goto IL_00a7;
			__obf_state_665_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTeamChangeResultInfo)(this)).OriginFans));
				goto IL_0220;
			__obf_state_665_0:
				if (((ZoneCultivateTeamChangeResultInfo)(this)).PointsExtra != 0)
				{
					goto __obf_state_665_7;
				}
				goto IL_022b;
			__obf_state_665_default:
				if (((ZoneCultivateTeamChangeResultInfo)(this)).Fans != 0)
				{
					goto __obf_state_665_10;
				}
				goto IL_01c3;
			__obf_state_665_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTeamChangeResultInfo)(this)).PointsExtra));
				goto IL_022b;
			__obf_state_665_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTeamChangeResultInfo)(this)).FansExtra));
					goto IL_0291;
				}
			IL_01c3:
				goto __obf_state_665_4;
			IL_022b:
				goto __obf_state_665_6;
			IL_00a7:
				goto __obf_state_665_5;
			IL_0220:
				goto __obf_state_665_12;
			IL_0291:
				goto __obf_state_665_0;
			IL_0110:
				goto __obf_state_665_9;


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
				case 13:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateTeamChangeResultInfo)(this)).PointsExtra));
					goto IL_00f0;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateTeamChangeResultInfo)(this)).Fans))));
					goto IL_01a5;
				case 6:
					if (((ZoneCultivateTeamChangeResultInfo)(this)).Points != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00fb;
				case 8:
					if (((ZoneCultivateTeamChangeResultInfo)(this)).OriginPoints != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0222;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateTeamChangeResultInfo)(this)).FansExtra));
					goto IL_0051;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateTeamChangeResultInfo)(this)).OriginPoints))));
					goto IL_0222;
				case 0:
					if (((ZoneCultivateTeamChangeResultInfo)(this)).PointsExtra != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00f0;
				case 2:
					if (((ZoneCultivateTeamChangeResultInfo)(this)).FansExtra != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0051;
				default:
					num2 = 0;
					if (((ZoneCultivateTeamChangeResultInfo)(this)).Fans != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01a5;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateTeamChangeResultInfo)(this)).Points));
					goto IL_00fb;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateTeamChangeResultInfo)(this)).OriginFans));
					goto IL_01b0;
				case 10:
					num2 += ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(chessCardList_)).CalculateSize((FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_chessCardList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(extraChessCardList_)).CalculateSize((FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_extraChessCardList_codec))));
					num2 += ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(effectLiveChessCardList_)).CalculateSize((FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_effectLiveChessCardList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(effectTrainChessCardList_)).CalculateSize((FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_effectTrainChessCardList_codec))));
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 9:
					{
						if (((ZoneCultivateTeamChangeResultInfo)(this)).OriginFans != 0)
						{
							num = 4;
							continue;
						}
						goto IL_01b0;
					}
					IL_00fb:
					num = 2;
					continue;
					IL_01b0:
					num = 8;
					continue;
					IL_01a5:
					num = 6;
					continue;
					IL_0051:
					num = 0;
					continue;
					IL_00f0:
					num = 9;
					continue;
					IL_0222:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateTeamChangeResultInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_666_default;
			__obf_state_666_12:
				if (((ZoneCultivateTeamChangeResultInfo)(other)).FansExtra != 0)
				{
					goto __obf_state_666_6;
				}
				goto IL_0170;
			__obf_state_666_default:
				if (((ZoneCultivateTeamChangeResultInfo)(other)).Fans != 0)
				{
					goto __obf_state_666_4;
				}
				goto IL_0165;
			__obf_state_666_2:
				((ZoneCultivateTeamChangeResultInfo)(this)).PointsExtra = (((ZoneCultivateTeamChangeResultInfo)(other)).PointsExtra);
				goto IL_0130;
			__obf_state_666_7:
				((ZoneCultivateTeamChangeResultInfo)(this)).Points = (((ZoneCultivateTeamChangeResultInfo)(other)).Points);
				goto IL_017b;
			__obf_state_666_5:
				if (((ZoneCultivateTeamChangeResultInfo)(other)).OriginFans != 0)
				{
					goto __obf_state_666_1;
				}
				goto IL_01a9;
			__obf_state_666_0:
				if (((ZoneCultivateTeamChangeResultInfo)(other)).PointsExtra != 0)
				{
					goto __obf_state_666_2;
				}
				goto IL_0130;
			__obf_state_666_8:
				((ZoneCultivateTeamChangeResultInfo)(this)).OriginPoints = (((ZoneCultivateTeamChangeResultInfo)(other)).OriginPoints);
				goto IL_00f3;
			__obf_state_666_1:
				((ZoneCultivateTeamChangeResultInfo)(this)).OriginFans = (((ZoneCultivateTeamChangeResultInfo)(other)).OriginFans);
				goto IL_01a9;
			__obf_state_666_9:
				if (((ZoneCultivateTeamChangeResultInfo)(other)).OriginPoints != 0)
				{
					goto __obf_state_666_8;
				}
				goto IL_00f3;
			__obf_state_666_6:
				((ZoneCultivateTeamChangeResultInfo)(this)).FansExtra = (((ZoneCultivateTeamChangeResultInfo)(other)).FansExtra);
				goto IL_0170;
			__obf_state_666_3:
				if (((ZoneCultivateTeamChangeResultInfo)(other)).Points != 0)
				{
					goto __obf_state_666_7;
				}
				goto IL_017b;
			__obf_state_666_4:
				((ZoneCultivateTeamChangeResultInfo)(this)).Fans = (((ZoneCultivateTeamChangeResultInfo)(other)).Fans);
				goto IL_0165;
			__obf_state_666_10:
				{
					((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(chessCardList_)).Add((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(other.chessCardList_));
					((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(extraChessCardList_)).Add((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(other.extraChessCardList_));
					((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(effectLiveChessCardList_)).Add((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(other.effectLiveChessCardList_));
					((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(effectTrainChessCardList_)).Add((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(other.effectTrainChessCardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0170:
				goto __obf_state_666_0;
			IL_00f3:
				goto __obf_state_666_10;
			IL_0165:
				goto __obf_state_666_3;
			IL_01a9:
				goto __obf_state_666_9;
			IL_017b:
				goto __obf_state_666_12;
			IL_0130:
				goto __obf_state_666_5;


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
						((ZoneCultivateTeamChangeResultInfo)(this)).Points = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (num2 != (uint)16)
						{
							goto IL_03b0;
						}
						num = 7;
						continue;
					case 16:
						num = ((num2 != (uint)32) ? 5 : 21);
						continue;
					case 15:
						num = ((num2 != (uint)8) ? 11 : 14);
						continue;
					case 1:
						num = ((num2 != (uint)106) ? 19 : 3);
						continue;
					case 14:
						((ZoneCultivateTeamChangeResultInfo)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneCultivateTeamChangeResultInfo)(this)).OriginPoints = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 20 : 16);
						continue;
					case 19:
						if (num2 != (uint)(114))
						{
							goto IL_03b0;
						}
						num = 0;
						continue;
					case 13:
						num = ((num2 == (uint)98) ? 22 : 1);
						continue;
					case 12:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 4 : 9);
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 23:
						num = ((num2 <= (uint)90) ? 12 : 13);
						continue;
					case 8:
						((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(chessCardList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_chessCardList_codec));
						break;
					case 0:
						((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(effectTrainChessCardList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_effectTrainChessCardList_codec));
						break;
					case 21:
						((ZoneCultivateTeamChangeResultInfo)(this)).PointsExtra = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 <= (uint)16) ? 15 : 17);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 18;
						continue;
					case 20:
						((ZoneCultivateTeamChangeResultInfo)(this)).FansExtra = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(extraChessCardList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_extraChessCardList_codec));
						break;
					case 3:
						((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(effectLiveChessCardList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_effectLiveChessCardList_codec));
						break;
					default:
						num = ((num2 > (uint)(40)) ? 23 : 6);
						continue;
					case 9:
						if (num2 == (uint)90)
						{
							num = 8;
							continue;
						}
						goto IL_03b0;
					case 24:
						((ZoneCultivateTeamChangeResultInfo)(this)).OriginFans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						{
							if (num2 == (uint)(40))
							{
								num = 24;
								continue;
							}
							goto IL_03b0;
						}
						IL_03b0:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Matchrule
{
	public sealed class CMatchRule : IMessage<CMatchRule>, IMessage, IEquatable<CMatchRule>, IDeepCloneable<CMatchRule>, IBufferMessage
	{
		private static readonly MessageParser<CMatchRule> _parser = new MessageParser<CMatchRule>(() => new CMatchRule());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int DungeonIdFieldNumber = 2;

		private int dungeonId_;

		public const int MatchTimeListFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_matchTimeList_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> matchTimeList_ = new RepeatedField<int>();

		public const int MatchScoreListFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_matchScoreList_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> matchScoreList_ = new RepeatedField<int>();

		public const int RobotScoreListFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_robotScoreList_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> robotScoreList_ = new RepeatedField<int>();

		public const int RobotIdListFieldNumber = 6;

		private static readonly FieldCodec<int> _repeated_robotIdList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Multiply((204414885), (71198922))));

		private readonly RepeatedField<int> robotIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CMatchRule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMatchruleReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CMatchRule.Descriptor;

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> MatchTimeList => matchTimeList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> MatchScoreList => matchScoreList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> RobotScoreList => robotScoreList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> RobotIdList => robotIdList_;

		[DebuggerNonUserCode]
		public CMatchRule()
		{
		}

		[DebuggerNonUserCode]
		public CMatchRule(CMatchRule other)
			: this()
		{
			type_ = other.type_;
			dungeonId_ = other.dungeonId_;
			matchTimeList_ = ((RepeatedField<int>)(other.matchTimeList_)).Clone();
			matchScoreList_ = ((RepeatedField<int>)(other.matchScoreList_)).Clone();
			robotScoreList_ = ((RepeatedField<int>)(other.robotScoreList_)).Clone();
			robotIdList_ = ((RepeatedField<int>)(other.robotIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CMatchRule Clone()
		{
			return new CMatchRule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CMatchRule)(this)).Equals((CMatchRule)(other as CMatchRule));
		}

		[DebuggerNonUserCode]
		public bool Equals(CMatchRule other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<int>)(robotIdList_)).Equals((RepeatedField<int>)(other.robotIdList_)) ? 8 : 9);
					break;
				case 1:
					num = ((other == this) ? 6 : 10);
					break;
				case 15:
					num = ((!((RepeatedField<int>)(robotScoreList_)).Equals((RepeatedField<int>)(other.robotScoreList_))) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!((RepeatedField<int>)(matchScoreList_)).Equals((RepeatedField<int>)(other.matchScoreList_))) ? 2 : 15);
					break;
				case 11:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 14:
					num = ((!((RepeatedField<int>)(matchTimeList_)).Equals((RepeatedField<int>)(other.matchTimeList_))) ? 4 : 7);
					break;
				case 6:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 10:
					num = ((((CMatchRule)(this)).Type != ((CMatchRule)(other)).Type) ? 13 : 12);
					break;
				case 9:
					return (byte)(0) != 0;
				case 12:
					num = ((((CMatchRule)(this)).DungeonId != ((CMatchRule)(other)).DungeonId) ? 11 : 14);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (((CMatchRule)(this)).DungeonId.GetHashCode()));
					goto IL_010a;
				case 5:
					num2 ^= matchTimeList_.GetHashCode();
					num2 ^= matchScoreList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (robotScoreList_.GetHashCode()));
					num2 ^= robotIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((CMatchRule)(this)).Type != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0029;
				case 1:
					num2 = ExprUtility.Xor((num2), (((CMatchRule)(this)).Type.GetHashCode()));
					goto IL_0029;
				case 0:
					if (((CMatchRule)(this)).DungeonId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_010a;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_010a:
					num = 5;
					continue;
					IL_0029:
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
						goto __obf_state_718_default;
			__obf_state_718_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMatchRule)(this)).DungeonId));
				goto IL_013e;
			__obf_state_718_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMatchRule)(this)).Type));
				goto IL_0133;
			__obf_state_718_5:
				((RepeatedField<int>)(matchTimeList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_matchTimeList_codec));
				((RepeatedField<int>)(matchScoreList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_matchScoreList_codec));
				((RepeatedField<int>)(robotScoreList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_robotScoreList_codec));
				((RepeatedField<int>)(robotIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_robotIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_718_2;
				}
				return;
			__obf_state_718_default:
				if (((CMatchRule)(this)).Type != 0)
				{
					goto __obf_state_718_1;
				}
				goto IL_0133;
			__obf_state_718_0:
				if (((CMatchRule)(this)).DungeonId != 0)
				{
					goto __obf_state_718_3;
				}
				goto IL_013e;
			__obf_state_718_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0133:
				goto __obf_state_718_0;
			IL_013e:
				goto __obf_state_718_5;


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
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CMatchRule)(this)).Type));
					goto IL_00aa;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CMatchRule)(this)).DungeonId));
					goto IL_00c4;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (((CMatchRule)(this)).DungeonId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c4;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CMatchRule)(this)).Type != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00aa;
				case 5:
					{
						num2 += ((RepeatedField<int>)(matchTimeList_)).CalculateSize((FieldCodec<int>)(_repeated_matchTimeList_codec));
						num2 += ((RepeatedField<int>)(matchScoreList_)).CalculateSize((FieldCodec<int>)(_repeated_matchScoreList_codec));
						num2 += ((RepeatedField<int>)(robotScoreList_)).CalculateSize((FieldCodec<int>)(_repeated_robotScoreList_codec));
						num2 += ((RepeatedField<int>)(robotIdList_)).CalculateSize((FieldCodec<int>)(_repeated_robotIdList_codec));
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00c4:
					num = 5;
					continue;
					IL_00aa:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CMatchRule other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_719_default;
			__obf_state_719_0:
				((CMatchRule)(this)).DungeonId = (((CMatchRule)(other)).DungeonId);
				goto IL_0096;
			__obf_state_719_3:
				if (((CMatchRule)(other)).DungeonId != 0)
				{
					goto __obf_state_719_0;
				}
				goto IL_0096;
			__obf_state_719_default:
				if (((CMatchRule)(other)).Type != 0)
				{
					goto __obf_state_719_1;
				}
				goto IL_004e;
			__obf_state_719_1:
				((CMatchRule)(this)).Type = (((CMatchRule)(other)).Type);
				goto IL_004e;
			__obf_state_719_2:
				{
					((RepeatedField<int>)(matchTimeList_)).Add((IEnumerable<int>)(other.matchTimeList_));
					((RepeatedField<int>)(matchScoreList_)).Add((IEnumerable<int>)(other.matchScoreList_));
					((RepeatedField<int>)(robotScoreList_)).Add((IEnumerable<int>)(other.robotScoreList_));
					((RepeatedField<int>)(robotIdList_)).Add((IEnumerable<int>)(other.robotIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004e:
				goto __obf_state_719_3;
			IL_0096:
				goto __obf_state_719_2;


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
					case 20:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 12:
						if (num2 != (uint)(42))
						{
							num = 15;
							continue;
						}
						goto IL_02fc;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 5:
						num = ((num2 != (uint)8) ? 10 : 11);
						continue;
					case 17:
						if (num2 != (uint)(24))
						{
							num = 19;
							continue;
						}
						goto IL_0096;
					case 1:
						((RepeatedField<int>)(robotIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_robotIdList_codec));
						break;
					default:
						num = ((num2 > (uint)32) ? 18 : 16);
						continue;
					case 13:
						((RepeatedField<int>)(robotScoreList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_robotScoreList_codec));
						break;
					case 14:
						((RepeatedField<int>)(matchTimeList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_matchTimeList_codec));
						break;
					case 18:
						num = ((num2 <= (uint)(40)) ? 0 : 12);
						continue;
					case 16:
						num = ((num2 > (uint)16) ? 17 : 5);
						continue;
					case 11:
						((CMatchRule)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 == (uint)16)
						{
							num = 9;
							continue;
						}
						goto IL_028d;
					case 0:
						if (num2 != (uint)34)
						{
							num = 8;
							continue;
						}
						goto IL_011f;
					case 19:
						if (num2 != (uint)(26))
						{
							num = 7;
							continue;
						}
						goto IL_0096;
					case 4:
						if (num2 == (uint)(50))
						{
							goto IL_012a;
						}
						goto IL_028d;
					case 15:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 4;
							continue;
						}
						goto IL_012a;
					case 7:
						if (num2 == (uint)32)
						{
							goto IL_011f;
						}
						goto IL_028d;
					case 9:
						((CMatchRule)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((RepeatedField<int>)(matchScoreList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_matchScoreList_codec));
						break;
					case 8:
						{
							if (num2 != (uint)(40))
							{
								goto IL_028d;
							}
							goto IL_02fc;
						}
						IL_012a:
						num = 1;
						continue;
						IL_011f:
						num = 6;
						continue;
						IL_028d:
						num = 20;
						continue;
						IL_02fc:
						num = 13;
						continue;
						IL_0096:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}

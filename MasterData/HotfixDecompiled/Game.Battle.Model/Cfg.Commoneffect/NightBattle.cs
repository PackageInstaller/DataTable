namespace Cfg.Commoneffect
{
	public sealed class NightBattle : IMessage<NightBattle>, IMessage, IEquatable<NightBattle>, IDeepCloneable<NightBattle>, IBufferMessage
	{
		private static readonly MessageParser<NightBattle> _parser = new MessageParser<NightBattle>(() => new NightBattle());

		private UnknownFieldSet _unknownFields;

		public const int NightKeyFieldNumber = 1;

		private int nightKey_;

		public const int DungeonFromWeekFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_dungeonFromWeek_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> dungeonFromWeek_ = new RepeatedField<int>();

		public const int RewardPointsFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_rewardPoints_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> rewardPoints_ = new RepeatedField<int>();

		public const int RewardFansFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_rewardFans_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> rewardFans_ = new RepeatedField<int>();

		public const int PressureMVPFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_pressureMVP_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> pressureMVP_ = new RepeatedField<int>();

		public const int PressureAppearFieldNumber = 6;

		private static readonly FieldCodec<int> _repeated_pressureAppear_codec = FieldCodec.ForInt32(((uint)(50)));

		private readonly RepeatedField<int> pressureAppear_ = new RepeatedField<int>();

		public const int PressureAllFieldNumber = 7;

		private static readonly FieldCodec<int> _repeated_pressureAll_codec = FieldCodec.ForInt32(((uint)(58)));

		private readonly RepeatedField<int> pressureAll_ = new RepeatedField<int>();

		public const int ShowTitleIdFieldNumber = 8;

		private int showTitleId_;

		public const int ShowTxtIdFieldNumber = 9;

		private int showTxtId_;

		[DebuggerNonUserCode]
		public static MessageParser<NightBattle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[73];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.NightBattle.Descriptor;

		[DebuggerNonUserCode]
		public int NightKey
		{
			get
			{
				return nightKey_;
			}
			set
			{
				nightKey_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> DungeonFromWeek => dungeonFromWeek_;

		[DebuggerNonUserCode]
		public RepeatedField<int> RewardPoints => rewardPoints_;

		[DebuggerNonUserCode]
		public RepeatedField<int> RewardFans => rewardFans_;

		[DebuggerNonUserCode]
		public RepeatedField<int> PressureMVP => pressureMVP_;

		[DebuggerNonUserCode]
		public RepeatedField<int> PressureAppear => pressureAppear_;

		[DebuggerNonUserCode]
		public RepeatedField<int> PressureAll => pressureAll_;

		[DebuggerNonUserCode]
		public int ShowTitleId
		{
			get
			{
				return showTitleId_;
			}
			set
			{
				showTitleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShowTxtId
		{
			get
			{
				return showTxtId_;
			}
			set
			{
				showTxtId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public NightBattle()
		{
		}

		[DebuggerNonUserCode]
		public NightBattle(NightBattle other)
			: this()
		{
			nightKey_ = other.nightKey_;
			dungeonFromWeek_ = ((RepeatedField<int>)(other.dungeonFromWeek_)).Clone();
			rewardPoints_ = ((RepeatedField<int>)(other.rewardPoints_)).Clone();
			rewardFans_ = ((RepeatedField<int>)(other.rewardFans_)).Clone();
			pressureMVP_ = ((RepeatedField<int>)(other.pressureMVP_)).Clone();
			pressureAppear_ = ((RepeatedField<int>)(other.pressureAppear_)).Clone();
			pressureAll_ = ((RepeatedField<int>)(other.pressureAll_)).Clone();
			showTitleId_ = other.showTitleId_;
			showTxtId_ = other.showTxtId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public NightBattle Clone()
		{
			return new NightBattle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.NightBattle)(this)).Equals((Cfg.Commoneffect.NightBattle)(other as NightBattle));
		}

		[DebuggerNonUserCode]
		public bool Equals(NightBattle other)
		{
			int num = ((other != null) ? 12 : 11);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((RepeatedField<int>)(pressureAll_)).Equals((RepeatedField<int>)(other.pressureAll_)) ? 9 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Commoneffect.NightBattle)(this)).ShowTitleId != ((Cfg.Commoneffect.NightBattle)(other)).ShowTitleId) ? 3 : 18);
					break;
				case 13:
					num = (((RepeatedField<int>)(pressureMVP_)).Equals((RepeatedField<int>)(other.pressureMVP_)) ? 6 : 15);
					break;
				case 14:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 21:
					num = ((!((RepeatedField<int>)(dungeonFromWeek_)).Equals((RepeatedField<int>)(other.dungeonFromWeek_))) ? 19 : 20);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((other != this) ? 17 : 0);
					break;
				case 18:
					num = ((((Cfg.Commoneffect.NightBattle)(this)).ShowTxtId == ((Cfg.Commoneffect.NightBattle)(other)).ShowTxtId) ? 7 : 14);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 20:
					num = ((!((RepeatedField<int>)(rewardPoints_)).Equals((RepeatedField<int>)(other.rewardPoints_))) ? 5 : 8);
					break;
				case 8:
					num = ((!((RepeatedField<int>)(rewardFans_)).Equals((RepeatedField<int>)(other.rewardFans_))) ? 10 : 13);
					break;
				case 6:
					num = ((!((RepeatedField<int>)(pressureAppear_)).Equals((RepeatedField<int>)(other.pressureAppear_))) ? 16 : 1);
					break;
				case 17:
					num = ((((Cfg.Commoneffect.NightBattle)(this)).NightKey == ((Cfg.Commoneffect.NightBattle)(other)).NightKey) ? 21 : 2);
					break;
				case 10:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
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
				case 6:
					num2 ^= ((Cfg.Commoneffect.NightBattle)(this)).ShowTxtId.GetHashCode();
					goto IL_0098;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Commoneffect.NightBattle)(this)).ShowTitleId.GetHashCode();
					goto IL_00dd;
				case 7:
					if (((Cfg.Commoneffect.NightBattle)(this)).ShowTxtId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0098;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.NightBattle)(this)).NightKey != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d2;
				case 4:
					num2 ^= ((Cfg.Commoneffect.NightBattle)(this)).NightKey.GetHashCode();
					goto IL_00d2;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= dungeonFromWeek_.GetHashCode();
						num2 ^= rewardPoints_.GetHashCode();
						num2 ^= rewardFans_.GetHashCode();
						num2 ^= pressureMVP_.GetHashCode();
						num2 ^= pressureAppear_.GetHashCode();
						num2 ^= pressureAll_.GetHashCode();
						if (((Cfg.Commoneffect.NightBattle)(this)).ShowTitleId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00dd;
					}
					IL_0098:
					num = 1;
					continue;
					IL_00d2:
					num = 0;
					continue;
					IL_00dd:
					num = 7;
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
						goto __obf_state_1161_default;
			__obf_state_1161_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.NightBattle)(this)).ShowTitleId));
				goto IL_00f2;
			__obf_state_1161_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.NightBattle)(this)).ShowTxtId));
				goto IL_0084;
			__obf_state_1161_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.NightBattle)(this)).NightKey));
				goto IL_0113;
			__obf_state_1161_default:
				if (((Cfg.Commoneffect.NightBattle)(this)).NightKey != 0)
				{
					goto __obf_state_1161_5;
				}
				goto IL_0113;
			__obf_state_1161_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1161_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1161_3;
				}
				return;
			__obf_state_1161_7:
				if (((Cfg.Commoneffect.NightBattle)(this)).ShowTxtId != 0)
				{
					goto __obf_state_1161_0;
				}
				goto IL_0084;
			__obf_state_1161_2:
				{
					((RepeatedField<int>)(dungeonFromWeek_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_dungeonFromWeek_codec));
					((RepeatedField<int>)(rewardPoints_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_rewardPoints_codec));
					((RepeatedField<int>)(rewardFans_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_rewardFans_codec));
					((RepeatedField<int>)(pressureMVP_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_pressureMVP_codec));
					((RepeatedField<int>)(pressureAppear_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_pressureAppear_codec));
					((RepeatedField<int>)(pressureAll_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_pressureAll_codec));
					if (((Cfg.Commoneffect.NightBattle)(this)).ShowTitleId != 0)
					{
						goto __obf_state_1161_1;
					}
					goto IL_00f2;
				}
			IL_0084:
				goto __obf_state_1161_4;
			IL_00f2:
				goto __obf_state_1161_7;
			IL_0113:
				goto __obf_state_1161_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ((RepeatedField<int>)(dungeonFromWeek_)).CalculateSize((FieldCodec<int>)(_repeated_dungeonFromWeek_codec));
					num2 += ((RepeatedField<int>)(rewardPoints_)).CalculateSize((FieldCodec<int>)(_repeated_rewardPoints_codec));
					num2 += ((RepeatedField<int>)(rewardFans_)).CalculateSize((FieldCodec<int>)(_repeated_rewardFans_codec));
					num2 += ((RepeatedField<int>)(pressureMVP_)).CalculateSize((FieldCodec<int>)(_repeated_pressureMVP_codec));
					num2 += ((RepeatedField<int>)(pressureAppear_)).CalculateSize((FieldCodec<int>)(_repeated_pressureAppear_codec));
					num2 += ((RepeatedField<int>)(pressureAll_)).CalculateSize((FieldCodec<int>)(_repeated_pressureAll_codec));
					if (((Cfg.Commoneffect.NightBattle)(this)).ShowTitleId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01d6;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.NightBattle)(this)).ShowTxtId))));
					goto IL_0116;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.NightBattle)(this)).NightKey != 0)
					{
						num = 0;
						continue;
					}
					goto IL_019c;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.NightBattle)(this)).ShowTitleId));
					goto IL_01d6;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.NightBattle)(this)).NightKey))));
					goto IL_019c;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					{
						if (((Cfg.Commoneffect.NightBattle)(this)).ShowTxtId != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0116;
					}
					IL_0116:
					num = 5;
					continue;
					IL_01d6:
					num = 3;
					continue;
					IL_019c:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(NightBattle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1162_default;
			__obf_state_1162_3:
				if (((Cfg.Commoneffect.NightBattle)(other)).ShowTxtId != 0)
				{
					goto __obf_state_1162_6;
				}
				goto IL_0093;
			__obf_state_1162_default:
				if (((Cfg.Commoneffect.NightBattle)(other)).NightKey != 0)
				{
					goto __obf_state_1162_0;
				}
				goto IL_0052;
			__obf_state_1162_0:
				((Cfg.Commoneffect.NightBattle)(this)).NightKey = (((Cfg.Commoneffect.NightBattle)(other)).NightKey);
				goto IL_0052;
			__obf_state_1162_1:
				((RepeatedField<int>)(dungeonFromWeek_)).Add((IEnumerable<int>)(other.dungeonFromWeek_));
				((RepeatedField<int>)(rewardPoints_)).Add((IEnumerable<int>)(other.rewardPoints_));
				((RepeatedField<int>)(rewardFans_)).Add((IEnumerable<int>)(other.rewardFans_));
				((RepeatedField<int>)(pressureMVP_)).Add((IEnumerable<int>)(other.pressureMVP_));
				((RepeatedField<int>)(pressureAppear_)).Add((IEnumerable<int>)(other.pressureAppear_));
				((RepeatedField<int>)(pressureAll_)).Add((IEnumerable<int>)(other.pressureAll_));
				if (((Cfg.Commoneffect.NightBattle)(other)).ShowTitleId != 0)
				{
					goto __obf_state_1162_4;
				}
				goto IL_005b;
			__obf_state_1162_6:
				((Cfg.Commoneffect.NightBattle)(this)).ShowTxtId = (((Cfg.Commoneffect.NightBattle)(other)).ShowTxtId);
				goto IL_0093;
			__obf_state_1162_4:
				((Cfg.Commoneffect.NightBattle)(this)).ShowTitleId = (((Cfg.Commoneffect.NightBattle)(other)).ShowTitleId);
				goto IL_005b;
			__obf_state_1162_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005b:
				goto __obf_state_1162_3;
			IL_0093:
				goto __obf_state_1162_2;
			IL_0052:
				goto __obf_state_1162_1;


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
				int num = 19;
				while (true)
				{
					switch (num)
					{
					case 15:
						if (num2 != (uint)72)
						{
							goto IL_03f1;
						}
						num = 16;
						continue;
					case 26:
						num = ((num2 <= (uint)(58)) ? 0 : 8);
						continue;
					case 7:
						((Cfg.Commoneffect.NightBattle)(this)).NightKey = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((RepeatedField<int>)(dungeonFromWeek_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_dungeonFromWeek_codec));
						break;
					default:
						num = ((num2 > (uint)34) ? 29 : 11);
						continue;
					case 19:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 25;
						continue;
					case 31:
						if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							goto IL_03f1;
						}
						goto IL_04ac;
					case 30:
						((RepeatedField<int>)(rewardFans_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_rewardFans_codec));
						break;
					case 11:
						num = ((num2 <= (uint)18) ? 2 : 22);
						continue;
					case 3:
						num = ((num2 <= (uint)(42)) ? 24 : 21);
						continue;
					case 17:
						((RepeatedField<int>)(pressureAll_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_pressureAll_codec));
						break;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (num2 == (uint)(58))
						{
							goto IL_0147;
						}
						goto IL_03f1;
					case 0:
						if (num2 != (uint)56)
						{
							num = 5;
							continue;
						}
						goto IL_0147;
					case 6:
						((RepeatedField<int>)(pressureMVP_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_pressureMVP_codec));
						break;
					case 12:
						if (num2 == (uint)(50))
						{
							goto IL_03a0;
						}
						goto IL_03f1;
					case 28:
						if (num2 != (uint)32)
						{
							num = 13;
							continue;
						}
						goto IL_013c;
					case 9:
						if (num2 != (uint)16)
						{
							num = 4;
							continue;
						}
						goto IL_00c1;
					case 8:
						num = ((num2 != (uint)64) ? 15 : 27);
						continue;
					case 13:
						if (num2 == (uint)34)
						{
							goto IL_013c;
						}
						goto IL_03f1;
					case 23:
						((RepeatedField<int>)(pressureAppear_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_pressureAppear_codec));
						break;
					case 29:
						num = ((num2 > (uint)ExprUtility.Multiply((204414885), (71198922))) ? 26 : 3);
						continue;
					case 4:
						if (num2 == (uint)18)
						{
							goto IL_00c1;
						}
						goto IL_03f1;
					case 22:
						num = ((num2 <= (uint)(26)) ? 10 : 28);
						continue;
					case 10:
						if (num2 != (uint)(24))
						{
							num = 20;
							continue;
						}
						goto IL_0273;
					case 1:
						((RepeatedField<int>)(rewardPoints_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_rewardPoints_codec));
						break;
					case 21:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 12;
							continue;
						}
						goto IL_03a0;
					case 16:
						((Cfg.Commoneffect.NightBattle)(this)).ShowTxtId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						if (num2 == (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							goto IL_0273;
						}
						goto IL_03f1;
					case 27:
						((Cfg.Commoneffect.NightBattle)(this)).ShowTitleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						if (num2 != (uint)(40))
						{
							num = 31;
							continue;
						}
						goto IL_04ac;
					case 2:
						{
							num = ((num2 == (uint)8) ? 7 : 9);
							continue;
						}
						IL_03f1:
						num = 14;
						continue;
						IL_0273:
						num = 1;
						continue;
						IL_04ac:
						num = 6;
						continue;
						IL_00c1:
						num = 18;
						continue;
						IL_013c:
						num = 30;
						continue;
						IL_03a0:
						num = 23;
						continue;
						IL_0147:
						num = 17;
						continue;
					}
					break;
				}
			}
		}
	}
}

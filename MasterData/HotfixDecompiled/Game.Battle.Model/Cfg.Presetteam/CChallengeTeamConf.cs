namespace Cfg.Presetteam
{
	public sealed class CChallengeTeamConf : IMessage<CChallengeTeamConf>, IMessage, IEquatable<CChallengeTeamConf>, IDeepCloneable<CChallengeTeamConf>, IBufferMessage
	{
		private static readonly MessageParser<CChallengeTeamConf> _parser = new MessageParser<CChallengeTeamConf>(() => new CChallengeTeamConf());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int BoardFileFieldNumber = 3;

		private string boardFile_ = "";

		public const int TeamNameFieldNumber = 4;

		private string teamName_ = "";

		public const int FanNumFieldNumber = 5;

		private int fanNum_;

		public const int WinRateFieldNumber = 6;

		private long winRate_;

		public const int TeamNameIdFieldNumber = 7;

		private int teamNameId_;

		public const int GloryTeamIDFieldNumber = 8;

		private global::Cfg.Teamname.TeamID gloryTeamID_;

		public const int TacticFieldNumber = 9;

		private static readonly FieldCodec<CSelectTacticConf> _repeated_tactic_codec = FieldCodec.ForMessage(((uint)(0x21E7AF9D ^ 568831959)), (MessageParser<Cfg.Presetteam.CSelectTacticConf>)(Cfg.Presetteam.CSelectTacticConf.Parser));

		private readonly RepeatedField<CSelectTacticConf> tactic_ = new RepeatedField<CSelectTacticConf>();

		[DebuggerNonUserCode]
		public static MessageParser<CChallengeTeamConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.CChallengeTeamConf.Descriptor;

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
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string BoardFile
		{
			get
			{
				return boardFile_;
			}
			set
			{
				boardFile_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TeamName
		{
			get
			{
				return teamName_;
			}
			set
			{
				teamName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int FanNum
		{
			get
			{
				return fanNum_;
			}
			set
			{
				fanNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long WinRate
		{
			get
			{
				return winRate_;
			}
			set
			{
				winRate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamNameId
		{
			get
			{
				return teamNameId_;
			}
			set
			{
				teamNameId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Teamname.TeamID GloryTeamID
		{
			get
			{
				return gloryTeamID_;
			}
			set
			{
				gloryTeamID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CSelectTacticConf> Tactic => tactic_;

		[DebuggerNonUserCode]
		public CChallengeTeamConf()
		{
		}

		[DebuggerNonUserCode]
		public CChallengeTeamConf(CChallengeTeamConf other)
			: this()
		{
			id_ = other.id_;
			name_ = other.name_;
			boardFile_ = other.boardFile_;
			teamName_ = other.teamName_;
			fanNum_ = other.fanNum_;
			winRate_ = other.winRate_;
			teamNameId_ = other.teamNameId_;
			gloryTeamID_ = other.gloryTeamID_;
			tactic_ = ((RepeatedField<Cfg.Presetteam.CSelectTacticConf>)(other.tactic_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChallengeTeamConf Clone()
		{
			return new CChallengeTeamConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.CChallengeTeamConf)(this)).Equals((Cfg.Presetteam.CChallengeTeamConf)(other as CChallengeTeamConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChallengeTeamConf other)
		{
			int num = ((other == null) ? 17 : 14);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					num = ((((Cfg.Presetteam.CChallengeTeamConf)(this)).WinRate == ((Cfg.Presetteam.CChallengeTeamConf)(other)).WinRate) ? 3 : 12);
					break;
				case 3:
					num = ((((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamNameId == ((Cfg.Presetteam.CChallengeTeamConf)(other)).TeamNameId) ? 9 : 2);
					break;
				case 16:
					num = ((((Cfg.Presetteam.CChallengeTeamConf)(this)).FanNum != ((Cfg.Presetteam.CChallengeTeamConf)(other)).FanNum) ? 8 : 19);
					break;
				case 12:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Presetteam.CChallengeTeamConf)(this)).Id == ((Cfg.Presetteam.CChallengeTeamConf)(other)).Id) ? 1 : 21);
					break;
				case 5:
					num = ((!(((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamName != ((Cfg.Presetteam.CChallengeTeamConf)(other)).TeamName)) ? 16 : 10);
					break;
				case 9:
					num = ((((Cfg.Presetteam.CChallengeTeamConf)(this)).GloryTeamID != ((Cfg.Presetteam.CChallengeTeamConf)(other)).GloryTeamID) ? 20 : 4);
					break;
				case 11:
					num = ((!(((Cfg.Presetteam.CChallengeTeamConf)(this)).BoardFile != ((Cfg.Presetteam.CChallengeTeamConf)(other)).BoardFile)) ? 5 : 0);
					break;
				case 13:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<Cfg.Presetteam.CSelectTacticConf>)(tactic_)).Equals((RepeatedField<Cfg.Presetteam.CSelectTacticConf>)(other.tactic_)) ? 6 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!(((Cfg.Presetteam.CChallengeTeamConf)(this)).Name != ((Cfg.Presetteam.CChallengeTeamConf)(other)).Name)) ? 11 : 13);
					break;
				case 18:
					return (byte)(1) != 0;
				case 14:
					num = ((other != this) ? 15 : 18);
					break;
				case 6:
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
				case 17:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CChallengeTeamConf)(this)).BoardFile.GetHashCode()));
					goto IL_008b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0097;
				case 3:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).WinRate != 0L)
					{
						num = 11;
						continue;
					}
					goto IL_0076;
				case 2:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).GloryTeamID != global::Cfg.Teamname.TeamID.None)
					{
						num = 7;
						continue;
					}
					goto IL_0263;
				case 16:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamName.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_02cc;
				case 6:
					num2 = ExprUtility.Xor((num2), (tactic_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamNameId.GetHashCode();
					goto IL_01a4;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CChallengeTeamConf)(this)).Name.GetHashCode()));
					goto IL_026f;
				case 13:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).FanNum != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01b0;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CChallengeTeamConf)(this)).FanNum.GetHashCode()));
					goto IL_01b0;
				case 5:
					num2 ^= ((Cfg.Presetteam.CChallengeTeamConf)(this)).Id.GetHashCode();
					goto IL_0097;
				case 11:
					num2 ^= ((Cfg.Presetteam.CChallengeTeamConf)(this)).WinRate.GetHashCode();
					goto IL_0076;
				case 10:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).BoardFile.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_008b;
				case 14:
					num2 ^= ((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamName.GetHashCode();
					goto IL_02cc;
				case 12:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_026f;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= ((Cfg.Presetteam.CChallengeTeamConf)(this)).GloryTeamID.GetHashCode();
					goto IL_0263;
				case 15:
					{
						if (((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamNameId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_01a4;
					}
					IL_0263:
					num = 6;
					continue;
					IL_0076:
					num = 15;
					continue;
					IL_01b0:
					num = 3;
					continue;
					IL_026f:
					num = 10;
					continue;
					IL_01a4:
					num = 2;
					continue;
					IL_008b:
					num = 16;
					continue;
					IL_02cc:
					num = 13;
					continue;
					IL_0097:
					num = 12;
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
			__obf_state_610_2:
				if (((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamName.Length != 0)
				{
					goto __obf_state_610_10;
				}
				goto IL_01ba;
			__obf_state_610_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Presetteam.CChallengeTeamConf)(this)).GloryTeamID));
				goto IL_0061;
			__obf_state_610_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_610_6:
				if (((Cfg.Presetteam.CChallengeTeamConf)(this)).WinRate != 0L)
				{
					goto __obf_state_610_0;
				}
				goto IL_0059;
			__obf_state_610_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.CChallengeTeamConf)(this)).FanNum));
				goto IL_030d;
			__obf_state_610_9:
				((RepeatedField<Cfg.Presetteam.CSelectTacticConf>)(tactic_)).WriteTo(ref output, (FieldCodec<Cfg.Presetteam.CSelectTacticConf>)(_repeated_tactic_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_610_1;
				}
				return;
			__obf_state_610_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Presetteam.CChallengeTeamConf)(this)).Name));
				goto IL_034e;
			__obf_state_610_15:
				if (((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamNameId != 0)
				{
					goto __obf_state_610_17;
				}
				goto IL_0088;
			__obf_state_610_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1701099547), (-457783901)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Presetteam.CChallengeTeamConf)(this)).WinRate));
				goto IL_0059;
			__obf_state_610_4:
				if (((Cfg.Presetteam.CChallengeTeamConf)(this)).GloryTeamID != global::Cfg.Teamname.TeamID.None)
				{
					goto __obf_state_610_8;
				}
				goto IL_0061;
			__obf_state_610_7:
				if (((Cfg.Presetteam.CChallengeTeamConf)(this)).Name.Length != 0)
				{
					goto __obf_state_610_11;
				}
				goto IL_034e;
			__obf_state_610_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Presetteam.CChallengeTeamConf)(this)).BoardFile));
				goto IL_0136;
			__obf_state_610_13:
				if (((Cfg.Presetteam.CChallengeTeamConf)(this)).BoardFile.Length != 0)
				{
					goto __obf_state_610_5;
				}
				goto IL_0136;
			__obf_state_610_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.CChallengeTeamConf)(this)).Id));
				goto IL_0069;
			__obf_state_610_default:
				if (((Cfg.Presetteam.CChallengeTeamConf)(this)).Id != 0)
				{
					goto __obf_state_610_16;
				}
				goto IL_0069;
			__obf_state_610_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamNameId));
				goto IL_0088;
			__obf_state_610_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamName));
				goto IL_01ba;
			__obf_state_610_12:
				{
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).FanNum != 0)
					{
						goto __obf_state_610_14;
					}
					goto IL_030d;
				}
			IL_01ba:
				goto __obf_state_610_12;
			IL_0069:
				goto __obf_state_610_7;
			IL_0059:
				goto __obf_state_610_15;
			IL_0136:
				goto __obf_state_610_2;
			IL_0061:
				goto __obf_state_610_9;
			IL_0088:
				goto __obf_state_610_4;
			IL_034e:
				goto __obf_state_610_13;
			IL_030d:
				goto __obf_state_610_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamNameId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_014f;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.CChallengeTeamConf)(this)).Id))));
					goto IL_02f7;
				case 5:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).GloryTeamID != global::Cfg.Teamname.TeamID.None)
					{
						num = 16;
						continue;
					}
					goto IL_00e4;
				case 15:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).FanNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c3;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Presetteam.CSelectTacticConf>)(tactic_)).CalculateSize((FieldCodec<Cfg.Presetteam.CSelectTacticConf>)(_repeated_tactic_codec))));
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Presetteam.CChallengeTeamConf)(this)).BoardFile));
					goto IL_0086;
				case 1:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02cf;
				case 12:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).BoardFile.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0086;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Presetteam.CChallengeTeamConf)(this)).GloryTeamID));
					goto IL_00e4;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Presetteam.CChallengeTeamConf)(this)).Name))));
					goto IL_02cf;
				case 10:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamName.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0113;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamNameId))));
					goto IL_014f;
				case 17:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamName));
					goto IL_0113;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((Cfg.Presetteam.CChallengeTeamConf)(this)).WinRate != 0L)
					{
						num = 11;
						continue;
					}
					goto IL_02da;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.CChallengeTeamConf)(this)).FanNum))));
					goto IL_00c3;
				case 11:
					num2 = ExprUtility.Add((num2), (9));
					goto IL_02da;
				default:
					{
						num2 = 0;
						if (((Cfg.Presetteam.CChallengeTeamConf)(this)).Id != 0)
						{
							num = 14;
							continue;
						}
						goto IL_02f7;
					}
					IL_00c3:
					num = 7;
					continue;
					IL_02da:
					num = 6;
					continue;
					IL_014f:
					num = 5;
					continue;
					IL_0113:
					num = 15;
					continue;
					IL_00e4:
					num = 3;
					continue;
					IL_02cf:
					num = 12;
					continue;
					IL_0086:
					num = 10;
					continue;
					IL_02f7:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChallengeTeamConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_611_default;
			__obf_state_611_5:
				((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamNameId = (((Cfg.Presetteam.CChallengeTeamConf)(other)).TeamNameId);
				goto IL_0063;
			__obf_state_611_12:
				((Cfg.Presetteam.CChallengeTeamConf)(this)).Id = (((Cfg.Presetteam.CChallengeTeamConf)(other)).Id);
				goto IL_0245;
			__obf_state_611_1:
				if (((Cfg.Presetteam.CChallengeTeamConf)(other)).Name.Length != 0)
				{
					goto __obf_state_611_3;
				}
				goto IL_005a;
			__obf_state_611_15:
				((Cfg.Presetteam.CChallengeTeamConf)(this)).FanNum = (((Cfg.Presetteam.CChallengeTeamConf)(other)).FanNum);
				goto IL_01f9;
			__obf_state_611_4:
				((Cfg.Presetteam.CChallengeTeamConf)(this)).GloryTeamID = (Cfg.Teamname.TeamID)((int)((Cfg.Presetteam.CChallengeTeamConf)(other)).GloryTeamID);
				goto IL_0111;
			__obf_state_611_default:
				if (((Cfg.Presetteam.CChallengeTeamConf)(other)).Id != 0)
				{
					goto __obf_state_611_12;
				}
				goto IL_0245;
			__obf_state_611_9:
				if (((Cfg.Presetteam.CChallengeTeamConf)(other)).TeamNameId != 0)
				{
					goto __obf_state_611_5;
				}
				goto IL_0063;
			__obf_state_611_6:
				if (((Cfg.Presetteam.CChallengeTeamConf)(other)).WinRate != 0L)
				{
					goto __obf_state_611_0;
				}
				goto IL_0250;
			__obf_state_611_7:
				((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamName = (string)(((Cfg.Presetteam.CChallengeTeamConf)(other)).TeamName);
				goto IL_019a;
			__obf_state_611_13:
				if (((Cfg.Presetteam.CChallengeTeamConf)(other)).TeamName.Length != 0)
				{
					goto __obf_state_611_7;
				}
				goto IL_019a;
			__obf_state_611_16:
				if (((Cfg.Presetteam.CChallengeTeamConf)(other)).GloryTeamID != global::Cfg.Teamname.TeamID.None)
				{
					goto __obf_state_611_4;
				}
				goto IL_0111;
			__obf_state_611_2:
				if (((Cfg.Presetteam.CChallengeTeamConf)(other)).FanNum != 0)
				{
					goto __obf_state_611_15;
				}
				goto IL_01f9;
			__obf_state_611_11:
				if (((Cfg.Presetteam.CChallengeTeamConf)(other)).BoardFile.Length != 0)
				{
					goto __obf_state_611_14;
				}
				goto IL_00d3;
			__obf_state_611_14:
				((Cfg.Presetteam.CChallengeTeamConf)(this)).BoardFile = (string)(((Cfg.Presetteam.CChallengeTeamConf)(other)).BoardFile);
				goto IL_00d3;
			__obf_state_611_3:
				((Cfg.Presetteam.CChallengeTeamConf)(this)).Name = (string)(((Cfg.Presetteam.CChallengeTeamConf)(other)).Name);
				goto IL_005a;
			__obf_state_611_0:
				((Cfg.Presetteam.CChallengeTeamConf)(this)).WinRate = (((Cfg.Presetteam.CChallengeTeamConf)(other)).WinRate);
				goto IL_0250;
			__obf_state_611_8:
				{
					((RepeatedField<Cfg.Presetteam.CSelectTacticConf>)(tactic_)).Add((IEnumerable<Cfg.Presetteam.CSelectTacticConf>)(other.tactic_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01f9:
				goto __obf_state_611_6;
			IL_00d3:
				goto __obf_state_611_13;
			IL_0063:
				goto __obf_state_611_16;
			IL_005a:
				goto __obf_state_611_11;
			IL_019a:
				goto __obf_state_611_2;
			IL_0250:
				goto __obf_state_611_9;
			IL_0245:
				goto __obf_state_611_1;
			IL_0111:
				goto __obf_state_611_8;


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
				int num = 17;
				while (true)
				{
					switch (num)
					{
					case 20:
						((Cfg.Presetteam.CChallengeTeamConf)(this)).GloryTeamID = (Cfg.Teamname.TeamID)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						((RepeatedField<Cfg.Presetteam.CSelectTacticConf>)(tactic_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Presetteam.CSelectTacticConf>)(_repeated_tactic_codec));
						break;
					case 1:
						num = ((num2 != (uint)(40)) ? 4 : 19);
						continue;
					case 0:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 6 : 22);
						continue;
					case 22:
						((Cfg.Presetteam.CChallengeTeamConf)(this)).BoardFile = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						num = ((num2 <= (uint)(49)) ? 1 : 15);
						continue;
					case 2:
						num = ((num2 <= (uint)18) ? 16 : 0);
						continue;
					case 8:
						((Cfg.Presetteam.CChallengeTeamConf)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						if (num2 != (uint)34)
						{
							goto IL_0184;
						}
						num = 12;
						continue;
					case 16:
						num = ((num2 != (uint)8) ? 5 : 14);
						continue;
					case 4:
						if (num2 == (uint)(49))
						{
							num = 9;
							continue;
						}
						goto IL_0184;
					case 14:
						((Cfg.Presetteam.CChallengeTeamConf)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 10:
						if (num2 == (uint)(0x21E7AF9D ^ 568831959))
						{
							num = 3;
							continue;
						}
						goto IL_0184;
					case 9:
						((Cfg.Presetteam.CChallengeTeamConf)(this)).WinRate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 15:
						num = ((num2 != (uint)56) ? 18 : 21);
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 21:
						((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamNameId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((Cfg.Presetteam.CChallengeTeamConf)(this)).FanNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((Cfg.Presetteam.CChallengeTeamConf)(this)).TeamName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 <= (uint)34) ? 2 : 11);
						continue;
					case 18:
						num = ((num2 != (uint)64) ? 10 : 20);
						continue;
					case 5:
						{
							if (num2 == (uint)18)
							{
								num = 8;
								continue;
							}
							goto IL_0184;
						}
						IL_0184:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Presetteam
{
	public sealed class CPlayerTeamConf : IMessage<CPlayerTeamConf>, IMessage, IEquatable<CPlayerTeamConf>, IDeepCloneable<CPlayerTeamConf>, IBufferMessage
	{
		private static readonly MessageParser<CPlayerTeamConf> _parser = new MessageParser<CPlayerTeamConf>(() => new CPlayerTeamConf());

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

		public const int DefaultLabelsFieldNumber = 7;

		private static readonly FieldCodec<string> _repeated_defaultLabels_codec = FieldCodec.ForString(((uint)ExprUtility.Multiply((1449687789), (-2044524574))));

		private readonly RepeatedField<string> defaultLabels_ = new RepeatedField<string>();

		[DebuggerNonUserCode]
		public static MessageParser<CPlayerTeamConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.CPlayerTeamConf.Descriptor;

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
		public RepeatedField<string> DefaultLabels => defaultLabels_;

		[DebuggerNonUserCode]
		public CPlayerTeamConf()
		{
		}

		[DebuggerNonUserCode]
		public CPlayerTeamConf(CPlayerTeamConf other)
			: this()
		{
			id_ = other.id_;
			name_ = other.name_;
			boardFile_ = other.boardFile_;
			teamName_ = other.teamName_;
			fanNum_ = other.fanNum_;
			winRate_ = other.winRate_;
			defaultLabels_ = ((RepeatedField<string>)(other.defaultLabels_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CPlayerTeamConf Clone()
		{
			return new CPlayerTeamConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.CPlayerTeamConf)(this)).Equals((Cfg.Presetteam.CPlayerTeamConf)(other as CPlayerTeamConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPlayerTeamConf other)
		{
			int num = ((other == null) ? 11 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 10 : 15);
					break;
				case 8:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Presetteam.CPlayerTeamConf)(this)).WinRate != ((Cfg.Presetteam.CPlayerTeamConf)(other)).WinRate) ? 9 : 3);
					break;
				case 13:
					num = ((((Cfg.Presetteam.CPlayerTeamConf)(this)).FanNum == ((Cfg.Presetteam.CPlayerTeamConf)(other)).FanNum) ? 5 : 16);
					break;
				case 0:
					num = ((!(((Cfg.Presetteam.CPlayerTeamConf)(this)).TeamName != ((Cfg.Presetteam.CPlayerTeamConf)(other)).TeamName)) ? 13 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Presetteam.CPlayerTeamConf)(this)).BoardFile != ((Cfg.Presetteam.CPlayerTeamConf)(other)).BoardFile) ? 12 : 0);
					break;
				case 12:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<string>)(defaultLabels_)).Equals((RepeatedField<string>)(other.defaultLabels_))) ? 17 : 1);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!(((Cfg.Presetteam.CPlayerTeamConf)(this)).Name != ((Cfg.Presetteam.CPlayerTeamConf)(other)).Name)) ? 6 : 2);
					break;
				case 16:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Presetteam.CPlayerTeamConf)(this)).Id != ((Cfg.Presetteam.CPlayerTeamConf)(other)).Id) ? 14 : 7);
					break;
				case 1:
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
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).WinRate != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_014a;
				default:
					num2 = 1;
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).Id != 0)
					{
						num = 0;
						continue;
					}
					goto IL_020a;
				case 11:
					num2 ^= ((Cfg.Presetteam.CPlayerTeamConf)(this)).Name.GetHashCode();
					goto IL_01a3;
				case 4:
					num2 ^= defaultLabels_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CPlayerTeamConf)(this)).TeamName.GetHashCode()));
					goto IL_0198;
				case 0:
					num2 ^= ((Cfg.Presetteam.CPlayerTeamConf)(this)).Id.GetHashCode();
					goto IL_020a;
				case 9:
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).Name.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01a3;
				case 12:
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).TeamName.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0198;
				case 1:
					num2 ^= ((Cfg.Presetteam.CPlayerTeamConf)(this)).FanNum.GetHashCode();
					goto IL_0119;
				case 10:
					num2 ^= ((Cfg.Presetteam.CPlayerTeamConf)(this)).BoardFile.GetHashCode();
					goto IL_00c7;
				case 6:
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).FanNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0119;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CPlayerTeamConf)(this)).WinRate.GetHashCode()));
					goto IL_014a;
				case 3:
					{
						if (((Cfg.Presetteam.CPlayerTeamConf)(this)).BoardFile.Length != 0)
						{
							num = 10;
							continue;
						}
						goto IL_00c7;
					}
					IL_014a:
					num = 4;
					continue;
					IL_00c7:
					num = 12;
					continue;
					IL_0119:
					num = 2;
					continue;
					IL_020a:
					num = 9;
					continue;
					IL_0198:
					num = 6;
					continue;
					IL_01a3:
					num = 3;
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
						goto __obf_state_608_default;
			__obf_state_608_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Presetteam.CPlayerTeamConf)(this)).BoardFile));
				goto IL_029e;
			__obf_state_608_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.CPlayerTeamConf)(this)).FanNum));
				goto IL_0131;
			__obf_state_608_5:
				if (((Cfg.Presetteam.CPlayerTeamConf)(this)).WinRate != 0L)
				{
					goto __obf_state_608_11;
				}
				goto IL_01f4;
			__obf_state_608_7:
				((RepeatedField<string>)(defaultLabels_)).WriteTo(ref output, (FieldCodec<string>)(_repeated_defaultLabels_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_608_0;
				}
				return;
			__obf_state_608_1:
				if (((Cfg.Presetteam.CPlayerTeamConf)(this)).Name.Length != 0)
				{
					goto __obf_state_608_2;
				}
				goto IL_0252;
			__obf_state_608_3:
				if (((Cfg.Presetteam.CPlayerTeamConf)(this)).TeamName.Length != 0)
				{
					goto __obf_state_608_8;
				}
				goto IL_00ab;
			__obf_state_608_default:
				if (((Cfg.Presetteam.CPlayerTeamConf)(this)).Id != 0)
				{
					goto __obf_state_608_10;
				}
				goto IL_00f9;
			__obf_state_608_9:
				if (((Cfg.Presetteam.CPlayerTeamConf)(this)).BoardFile.Length != 0)
				{
					goto __obf_state_608_13;
				}
				goto IL_029e;
			__obf_state_608_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_608_12:
				if (((Cfg.Presetteam.CPlayerTeamConf)(this)).FanNum != 0)
				{
					goto __obf_state_608_6;
				}
				goto IL_0131;
			__obf_state_608_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1701099547), (-457783901)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Presetteam.CPlayerTeamConf)(this)).WinRate));
				goto IL_01f4;
			__obf_state_608_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Presetteam.CPlayerTeamConf)(this)).Name));
				goto IL_0252;
			__obf_state_608_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.CPlayerTeamConf)(this)).Id));
				goto IL_00f9;
			__obf_state_608_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Presetteam.CPlayerTeamConf)(this)).TeamName));
					goto IL_00ab;
				}
			IL_029e:
				goto __obf_state_608_3;
			IL_01f4:
				goto __obf_state_608_7;
			IL_00f9:
				goto __obf_state_608_1;
			IL_00ab:
				goto __obf_state_608_12;
			IL_0131:
				goto __obf_state_608_5;
			IL_0252:
				goto __obf_state_608_9;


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
				default:
					num2 = 0;
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).Id != 0)
					{
						num = 10;
						continue;
					}
					goto IL_026d;
				case 5:
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).WinRate != 0L)
					{
						num = 12;
						continue;
					}
					goto IL_01fc;
				case 11:
					num2 += ((RepeatedField<string>)(defaultLabels_)).CalculateSize((FieldCodec<string>)(_repeated_defaultLabels_codec));
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Presetteam.CPlayerTeamConf)(this)).BoardFile));
					goto IL_01f1;
				case 2:
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).FanNum != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0278;
				case 1:
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).TeamName.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00e8;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Presetteam.CPlayerTeamConf)(this)).TeamName));
					goto IL_00e8;
				case 12:
					num2 += 9;
					goto IL_01fc;
				case 9:
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).Name.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0067;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.CPlayerTeamConf)(this)).Id));
					goto IL_026d;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Presetteam.CPlayerTeamConf)(this)).Name))));
					goto IL_0067;
				case 13:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (((Cfg.Presetteam.CPlayerTeamConf)(this)).BoardFile.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01f1;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.CPlayerTeamConf)(this)).FanNum));
						goto IL_0278;
					}
					IL_0067:
					num = 0;
					continue;
					IL_026d:
					num = 9;
					continue;
					IL_00e8:
					num = 2;
					continue;
					IL_01fc:
					num = 11;
					continue;
					IL_0278:
					num = 5;
					continue;
					IL_01f1:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPlayerTeamConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_609_default;
			__obf_state_609_3:
				if (((Cfg.Presetteam.CPlayerTeamConf)(other)).FanNum != 0)
				{
					goto __obf_state_609_10;
				}
				goto IL_01ab;
			__obf_state_609_9:
				((Cfg.Presetteam.CPlayerTeamConf)(this)).Name = (string)(((Cfg.Presetteam.CPlayerTeamConf)(other)).Name);
				goto IL_0092;
			__obf_state_609_1:
				if (((Cfg.Presetteam.CPlayerTeamConf)(other)).BoardFile.Length != 0)
				{
					goto __obf_state_609_6;
				}
				goto IL_00ed;
			__obf_state_609_0:
				if (((Cfg.Presetteam.CPlayerTeamConf)(other)).WinRate != 0L)
				{
					goto __obf_state_609_4;
				}
				goto IL_00e2;
			__obf_state_609_12:
				if (((Cfg.Presetteam.CPlayerTeamConf)(other)).TeamName.Length != 0)
				{
					goto __obf_state_609_11;
				}
				goto IL_0103;
			__obf_state_609_4:
				((Cfg.Presetteam.CPlayerTeamConf)(this)).WinRate = (((Cfg.Presetteam.CPlayerTeamConf)(other)).WinRate);
				goto IL_00e2;
			__obf_state_609_6:
				((Cfg.Presetteam.CPlayerTeamConf)(this)).BoardFile = (string)(((Cfg.Presetteam.CPlayerTeamConf)(other)).BoardFile);
				goto IL_00ed;
			__obf_state_609_11:
				((Cfg.Presetteam.CPlayerTeamConf)(this)).TeamName = (string)(((Cfg.Presetteam.CPlayerTeamConf)(other)).TeamName);
				goto IL_0103;
			__obf_state_609_10:
				((Cfg.Presetteam.CPlayerTeamConf)(this)).FanNum = (((Cfg.Presetteam.CPlayerTeamConf)(other)).FanNum);
				goto IL_01ab;
			__obf_state_609_5:
				((Cfg.Presetteam.CPlayerTeamConf)(this)).Id = (((Cfg.Presetteam.CPlayerTeamConf)(other)).Id);
				goto IL_00f8;
			__obf_state_609_default:
				if (((Cfg.Presetteam.CPlayerTeamConf)(other)).Id != 0)
				{
					goto __obf_state_609_5;
				}
				goto IL_00f8;
			__obf_state_609_2:
				if (((Cfg.Presetteam.CPlayerTeamConf)(other)).Name.Length != 0)
				{
					goto __obf_state_609_9;
				}
				goto IL_0092;
			__obf_state_609_8:
				{
					((RepeatedField<string>)(defaultLabels_)).Add((IEnumerable<string>)(other.defaultLabels_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ed:
				goto __obf_state_609_12;
			IL_00f8:
				goto __obf_state_609_2;
			IL_0092:
				goto __obf_state_609_1;
			IL_0103:
				goto __obf_state_609_3;
			IL_00e2:
				goto __obf_state_609_8;
			IL_01ab:
				goto __obf_state_609_0;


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
				int num = 16;
				while (true)
				{
					switch (num)
					{
					case 10:
						if (num2 != (uint)(58))
						{
							goto IL_015a;
						}
						num = 8;
						continue;
					case 12:
						num = ((num2 == (uint)18) ? 1 : 6);
						continue;
					case 11:
						if (num2 != (uint)(40))
						{
							goto IL_015a;
						}
						num = 9;
						continue;
					case 1:
						((Cfg.Presetteam.CPlayerTeamConf)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 13:
						((Cfg.Presetteam.CPlayerTeamConf)(this)).TeamName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						num = ((num2 != (uint)34) ? 11 : 13);
						continue;
					case 2:
						((Cfg.Presetteam.CPlayerTeamConf)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((RepeatedField<string>)(defaultLabels_)).AddEntriesFrom(ref input, (FieldCodec<string>)(_repeated_defaultLabels_codec));
						break;
					case 9:
						((Cfg.Presetteam.CPlayerTeamConf)(this)).FanNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 6:
						if (num2 != (uint)(26))
						{
							goto IL_015a;
						}
						num = 17;
						continue;
					case 4:
						((Cfg.Presetteam.CPlayerTeamConf)(this)).WinRate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 15:
						num = ((num2 != (uint)8) ? 12 : 2);
						continue;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 > (uint)(40)) ? 0 : 5);
						continue;
					case 0:
						num = ((num2 == (uint)ExprUtility.Multiply((1701099547), (-457783901))) ? 4 : 10);
						continue;
					case 17:
						((Cfg.Presetteam.CPlayerTeamConf)(this)).BoardFile = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						{
							num = ((num2 <= (uint)(26)) ? 15 : 3);
							continue;
						}
						IL_015a:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Presetteam
{
	public sealed class CTeamsNameConf : IMessage<CTeamsNameConf>, IMessage, IEquatable<CTeamsNameConf>, IDeepCloneable<CTeamsNameConf>, IBufferMessage
	{
		private static readonly MessageParser<CTeamsNameConf> _parser = new MessageParser<CTeamsNameConf>(() => new CTeamsNameConf());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private global::Cfg.Teamname.TeamID id_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int TeamMemberFieldNumber = 3;

		private static readonly FieldCodec<global::Cfg.IpCharacter.IPCharacterEnum> _repeated_teamMember_codec = FieldCodec.ForEnum(((uint)(24)), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<global::Cfg.IpCharacter.IPCharacterEnum, int>)((global::Cfg.IpCharacter.IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, global::Cfg.IpCharacter.IPCharacterEnum>)((int x) => (global::Cfg.IpCharacter.IPCharacterEnum)x)));

		private readonly RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> teamMember_ = new RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum>();

		public const int BAllowExtraFieldNumber = 4;

		private bool bAllowExtra_;

		public const int SelfTeamCheckTypeFieldNumber = 5;

		private global::Cfg.Action.CheckTeamType selfTeamCheckType_;

		public const int VisibleThisVersionFieldNumber = 6;

		private bool visibleThisVersion_;

		public const int IconFieldNumber = 7;

		private string icon_ = "";

		public const int IconSmallFieldNumber = 8;

		private string iconSmall_ = "";

		public const int NarrateOnlyFieldNumber = 9;

		private bool narrateOnly_;

		public const int IsStoryScriptOnlyFieldNumber = 10;

		private int isStoryScriptOnly_;

		public const int DescriptionTextIDFieldNumber = 11;

		private int descriptionTextID_;

		[DebuggerNonUserCode]
		public static MessageParser<CTeamsNameConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.CTeamsNameConf.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Teamname.TeamID Id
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
		public RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> TeamMember => teamMember_;

		[DebuggerNonUserCode]
		public bool BAllowExtra
		{
			get
			{
				return bAllowExtra_;
			}
			set
			{
				bAllowExtra_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Action.CheckTeamType SelfTeamCheckType
		{
			get
			{
				return selfTeamCheckType_;
			}
			set
			{
				selfTeamCheckType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool VisibleThisVersion
		{
			get
			{
				return visibleThisVersion_;
			}
			set
			{
				visibleThisVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string IconSmall
		{
			get
			{
				return iconSmall_;
			}
			set
			{
				iconSmall_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public bool NarrateOnly
		{
			get
			{
				return narrateOnly_;
			}
			set
			{
				narrateOnly_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsStoryScriptOnly
		{
			get
			{
				return isStoryScriptOnly_;
			}
			set
			{
				isStoryScriptOnly_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DescriptionTextID
		{
			get
			{
				return descriptionTextID_;
			}
			set
			{
				descriptionTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CTeamsNameConf()
		{
		}

		[DebuggerNonUserCode]
		public CTeamsNameConf(CTeamsNameConf other)
			: this()
		{
			id_ = other.id_;
			name_ = other.name_;
			teamMember_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.teamMember_)).Clone();
			bAllowExtra_ = other.bAllowExtra_;
			selfTeamCheckType_ = other.selfTeamCheckType_;
			visibleThisVersion_ = other.visibleThisVersion_;
			icon_ = other.icon_;
			iconSmall_ = other.iconSmall_;
			narrateOnly_ = other.narrateOnly_;
			isStoryScriptOnly_ = other.isStoryScriptOnly_;
			descriptionTextID_ = other.descriptionTextID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CTeamsNameConf Clone()
		{
			return new CTeamsNameConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.CTeamsNameConf)(this)).Equals((Cfg.Presetteam.CTeamsNameConf)(other as CTeamsNameConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CTeamsNameConf other)
		{
			int num = ((other != null) ? 18 : 2);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((Cfg.Presetteam.CTeamsNameConf)(this)).NarrateOnly != ((Cfg.Presetteam.CTeamsNameConf)(other)).NarrateOnly) ? 9 : 0);
					break;
				case 15:
					num = ((((Cfg.Presetteam.CTeamsNameConf)(this)).DescriptionTextID == ((Cfg.Presetteam.CTeamsNameConf)(other)).DescriptionTextID) ? 12 : 13);
					break;
				case 10:
					num = ((((Cfg.Presetteam.CTeamsNameConf)(this)).BAllowExtra == ((Cfg.Presetteam.CTeamsNameConf)(other)).BAllowExtra) ? 16 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 21:
					num = (((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(teamMember_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.teamMember_)) ? 10 : 23);
					break;
				case 22:
					num = ((((Cfg.Presetteam.CTeamsNameConf)(this)).Id == ((Cfg.Presetteam.CTeamsNameConf)(other)).Id) ? 4 : 7);
					break;
				case 13:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 18:
					num = ((other == this) ? 1 : 22);
					break;
				case 19:
					num = ((((Cfg.Presetteam.CTeamsNameConf)(this)).VisibleThisVersion == ((Cfg.Presetteam.CTeamsNameConf)(other)).VisibleThisVersion) ? 8 : 14);
					break;
				case 20:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 16:
					num = ((((Cfg.Presetteam.CTeamsNameConf)(this)).SelfTeamCheckType == ((Cfg.Presetteam.CTeamsNameConf)(other)).SelfTeamCheckType) ? 19 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 25:
					num = ((!(((Cfg.Presetteam.CTeamsNameConf)(this)).IconSmall != ((Cfg.Presetteam.CTeamsNameConf)(other)).IconSmall)) ? 17 : 20);
					break;
				case 7:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Presetteam.CTeamsNameConf)(this)).Icon != ((Cfg.Presetteam.CTeamsNameConf)(other)).Icon) ? 24 : 25);
					break;
				case 4:
					num = ((!(((Cfg.Presetteam.CTeamsNameConf)(this)).Name != ((Cfg.Presetteam.CTeamsNameConf)(other)).Name)) ? 21 : 11);
					break;
				case 24:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Presetteam.CTeamsNameConf)(this)).IsStoryScriptOnly != ((Cfg.Presetteam.CTeamsNameConf)(other)).IsStoryScriptOnly) ? 6 : 15);
					break;
				case 23:
					return (byte)(0) != 0;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 20;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((Cfg.Presetteam.CTeamsNameConf)(this)).NarrateOnly.GetHashCode();
					goto IL_00f6;
				case 1:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CTeamsNameConf)(this)).VisibleThisVersion.GetHashCode()));
					goto IL_00ea;
				case 6:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).DescriptionTextID != 0)
					{
						num = 18;
						continue;
					}
					goto IL_00de;
				case 4:
					num2 ^= ((Cfg.Presetteam.CTeamsNameConf)(this)).Name.GetHashCode();
					goto IL_0227;
				case 11:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).IconSmall.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_02e3;
				case 14:
					num2 ^= ((Cfg.Presetteam.CTeamsNameConf)(this)).IconSmall.GetHashCode();
					goto IL_02e3;
				case 9:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0227;
				case 7:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).SelfTeamCheckType != global::Cfg.Action.CheckTeamType.FixedLeader)
					{
						num = 15;
						continue;
					}
					goto IL_02bf;
				case 17:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).NarrateOnly)
					{
						num = 5;
						continue;
					}
					goto IL_00f6;
				case 18:
					num2 ^= ((Cfg.Presetteam.CTeamsNameConf)(this)).DescriptionTextID.GetHashCode();
					goto IL_00de;
				case 3:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).Icon.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0346;
				default:
					num2 = 1;
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).Id != global::Cfg.Teamname.TeamID.None)
					{
						num = 8;
						continue;
					}
					goto IL_037c;
				case 10:
					num2 ^= ((Cfg.Presetteam.CTeamsNameConf)(this)).BAllowExtra.GetHashCode();
					goto IL_029b;
				case 12:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CTeamsNameConf)(this)).Id.GetHashCode()));
					goto IL_037c;
				case 13:
					num2 ^= teamMember_.GetHashCode();
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).BAllowExtra)
					{
						num = 10;
						continue;
					}
					goto IL_029b;
				case 21:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).IsStoryScriptOnly != 0)
					{
						num = 19;
						continue;
					}
					goto IL_032e;
				case 16:
					num2 ^= ((Cfg.Presetteam.CTeamsNameConf)(this)).Icon.GetHashCode();
					goto IL_0346;
				case 0:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).VisibleThisVersion)
					{
						num = 2;
						continue;
					}
					goto IL_00ea;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CTeamsNameConf)(this)).SelfTeamCheckType.GetHashCode()));
					goto IL_02bf;
				case 19:
					{
						num2 ^= ((Cfg.Presetteam.CTeamsNameConf)(this)).IsStoryScriptOnly.GetHashCode();
						goto IL_032e;
					}
					IL_0227:
					num = 13;
					continue;
					IL_032e:
					num = 6;
					continue;
					IL_029b:
					num = 7;
					continue;
					IL_037c:
					num = 9;
					continue;
					IL_00de:
					num = 1;
					continue;
					IL_0346:
					num = 11;
					continue;
					IL_00ea:
					num = 3;
					continue;
					IL_02bf:
					num = 0;
					continue;
					IL_00f6:
					num = 21;
					continue;
					IL_02e3:
					num = 17;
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
						goto __obf_state_622_default;
			__obf_state_622_14:
				if (((Cfg.Presetteam.CTeamsNameConf)(this)).VisibleThisVersion)
				{
					goto __obf_state_622_0;
				}
				goto IL_032c;
			__obf_state_622_21:
				if (((Cfg.Presetteam.CTeamsNameConf)(this)).IconSmall.Length != 0)
				{
					goto __obf_state_622_19;
				}
				goto IL_0300;
			__obf_state_622_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Presetteam.CTeamsNameConf)(this)).Id));
				goto IL_0199;
			__obf_state_622_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Presetteam.CTeamsNameConf)(this)).BAllowExtra ? ((byte)1) : ((byte)0))) != 0);
				goto IL_017c;
			__obf_state_622_9:
				if (((Cfg.Presetteam.CTeamsNameConf)(this)).Name.Length != 0)
				{
					goto __obf_state_622_3;
				}
				goto IL_0342;
			__obf_state_622_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.CTeamsNameConf)(this)).DescriptionTextID));
				goto IL_00ab;
			__obf_state_622_6:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(teamMember_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_teamMember_codec));
				if (((Cfg.Presetteam.CTeamsNameConf)(this)).BAllowExtra)
				{
					goto __obf_state_622_20;
				}
				goto IL_017c;
			__obf_state_622_default:
				if (((Cfg.Presetteam.CTeamsNameConf)(this)).Id != global::Cfg.Teamname.TeamID.None)
				{
					goto __obf_state_622_2;
				}
				goto IL_0199;
			__obf_state_622_15:
				if (((Cfg.Presetteam.CTeamsNameConf)(this)).IsStoryScriptOnly != 0)
				{
					goto __obf_state_622_12;
				}
				goto IL_02af;
			__obf_state_622_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Presetteam.CTeamsNameConf)(this)).VisibleThisVersion ? ((byte)1) : ((byte)0))) != 0);
				goto IL_032c;
			__obf_state_622_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Presetteam.CTeamsNameConf)(this)).IconSmall));
				goto IL_0300;
			__obf_state_622_17:
				if (((Cfg.Presetteam.CTeamsNameConf)(this)).Icon.Length != 0)
				{
					goto __obf_state_622_1;
				}
				goto IL_03be;
			__obf_state_622_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Presetteam.CTeamsNameConf)(this)).NarrateOnly ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0321;
			__obf_state_622_7:
				if (((Cfg.Presetteam.CTeamsNameConf)(this)).SelfTeamCheckType != global::Cfg.Action.CheckTeamType.FixedLeader)
				{
					goto __obf_state_622_16;
				}
				goto IL_0417;
			__obf_state_622_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Presetteam.CTeamsNameConf)(this)).SelfTeamCheckType));
				goto IL_0417;
			__obf_state_622_18:
				if (((Cfg.Presetteam.CTeamsNameConf)(this)).DescriptionTextID != 0)
				{
					goto __obf_state_622_8;
				}
				goto IL_00ab;
			__obf_state_622_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Presetteam.CTeamsNameConf)(this)).Icon));
				goto IL_03be;
			__obf_state_622_5:
				if (((Cfg.Presetteam.CTeamsNameConf)(this)).NarrateOnly)
				{
					goto __obf_state_622_11;
				}
				goto IL_0321;
			__obf_state_622_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Presetteam.CTeamsNameConf)(this)).Name));
				goto IL_0342;
			__obf_state_622_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.CTeamsNameConf)(this)).IsStoryScriptOnly));
				goto IL_02af;
			__obf_state_622_10:
				if (_unknownFields != null)
				{
					goto __obf_state_622_4;
				}
				return;
			__obf_state_622_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0342:
				goto __obf_state_622_6;
			IL_017c:
				goto __obf_state_622_7;
			IL_0417:
				goto __obf_state_622_14;
			IL_0321:
				goto __obf_state_622_15;
			IL_0199:
				goto __obf_state_622_9;
			IL_03be:
				goto __obf_state_622_21;
			IL_02af:
				goto __obf_state_622_18;
			IL_032c:
				goto __obf_state_622_17;
			IL_0300:
				goto __obf_state_622_5;
			IL_00ab:
				goto __obf_state_622_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 18;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 += 2;
					goto IL_021f;
				case 6:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).NarrateOnly)
					{
						num = 4;
						continue;
					}
					goto IL_0360;
				case 19:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Presetteam.CTeamsNameConf)(this)).IconSmall));
					goto IL_0069;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Presetteam.CTeamsNameConf)(this)).Name))));
					goto IL_011a;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).Id != global::Cfg.Teamname.TeamID.None)
					{
						num = 14;
						continue;
					}
					goto IL_030a;
				case 17:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).IsStoryScriptOnly != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0320;
				case 10:
					num2 += 2;
					goto IL_0381;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Presetteam.CTeamsNameConf)(this)).Id));
					goto IL_030a;
				case 4:
					num2 += 2;
					goto IL_0360;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Presetteam.CTeamsNameConf)(this)).SelfTeamCheckType));
					goto IL_02ff;
				case 16:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).IconSmall.Length != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0069;
				case 8:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).SelfTeamCheckType != global::Cfg.Action.CheckTeamType.FixedLeader)
					{
						num = 5;
						continue;
					}
					goto IL_02ff;
				case 21:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).VisibleThisVersion)
					{
						num = 7;
						continue;
					}
					goto IL_021f;
				case 9:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.CTeamsNameConf)(this)).IsStoryScriptOnly));
					goto IL_0320;
				case 2:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).Icon.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0315;
				case 12:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).DescriptionTextID != 0)
					{
						num = 20;
						continue;
					}
					goto IL_007e;
				case 20:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.CTeamsNameConf)(this)).DescriptionTextID))));
					goto IL_007e;
				case 3:
					num2 += ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(teamMember_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_teamMember_codec));
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).BAllowExtra)
					{
						num = 10;
						continue;
					}
					goto IL_0381;
				case 13:
					if (((Cfg.Presetteam.CTeamsNameConf)(this)).Name.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_011a;
				case 11:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Presetteam.CTeamsNameConf)(this)).Icon));
						goto IL_0315;
					}
					IL_030a:
					num = 13;
					continue;
					IL_007e:
					num = 9;
					continue;
					IL_011a:
					num = 3;
					continue;
					IL_0315:
					num = 16;
					continue;
					IL_0069:
					num = 6;
					continue;
					IL_021f:
					num = 2;
					continue;
					IL_02ff:
					num = 21;
					continue;
					IL_0381:
					num = 8;
					continue;
					IL_0360:
					num = 17;
					continue;
					IL_0320:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CTeamsNameConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_623_default;
			__obf_state_623_13:
				((Cfg.Presetteam.CTeamsNameConf)(this)).BAllowExtra = ((((Cfg.Presetteam.CTeamsNameConf)(other)).BAllowExtra ? ((byte)1) : ((byte)0))) != 0;
				goto IL_008a;
			__obf_state_623_3:
				if (((Cfg.Presetteam.CTeamsNameConf)(other)).DescriptionTextID != 0)
				{
					goto __obf_state_623_15;
				}
				goto IL_029f;
			__obf_state_623_14:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(teamMember_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.teamMember_));
				if (((Cfg.Presetteam.CTeamsNameConf)(other)).BAllowExtra)
				{
					goto __obf_state_623_13;
				}
				goto IL_008a;
			__obf_state_623_2:
				((Cfg.Presetteam.CTeamsNameConf)(this)).Id = (Cfg.Teamname.TeamID)((int)((Cfg.Presetteam.CTeamsNameConf)(other)).Id);
				goto IL_01ee;
			__obf_state_623_default:
				if (((Cfg.Presetteam.CTeamsNameConf)(other)).Id != global::Cfg.Teamname.TeamID.None)
				{
					goto __obf_state_623_2;
				}
				goto IL_01ee;
			__obf_state_623_10:
				((Cfg.Presetteam.CTeamsNameConf)(this)).IsStoryScriptOnly = (((Cfg.Presetteam.CTeamsNameConf)(other)).IsStoryScriptOnly);
				goto IL_02e5;
			__obf_state_623_5:
				if (((Cfg.Presetteam.CTeamsNameConf)(other)).IconSmall.Length != 0)
				{
					goto __obf_state_623_1;
				}
				goto IL_032d;
			__obf_state_623_11:
				if (((Cfg.Presetteam.CTeamsNameConf)(other)).VisibleThisVersion)
				{
					goto __obf_state_623_6;
				}
				goto IL_0169;
			__obf_state_623_17:
				((Cfg.Presetteam.CTeamsNameConf)(this)).SelfTeamCheckType = (Cfg.Action.CheckTeamType)((int)((Cfg.Presetteam.CTeamsNameConf)(other)).SelfTeamCheckType);
				goto IL_01f9;
			__obf_state_623_12:
				if (((Cfg.Presetteam.CTeamsNameConf)(other)).SelfTeamCheckType != global::Cfg.Action.CheckTeamType.FixedLeader)
				{
					goto __obf_state_623_17;
				}
				goto IL_01f9;
			__obf_state_623_15:
				((Cfg.Presetteam.CTeamsNameConf)(this)).DescriptionTextID = (((Cfg.Presetteam.CTeamsNameConf)(other)).DescriptionTextID);
				goto IL_029f;
			__obf_state_623_7:
				((Cfg.Presetteam.CTeamsNameConf)(this)).NarrateOnly = ((((Cfg.Presetteam.CTeamsNameConf)(other)).NarrateOnly ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00c0;
			__obf_state_623_19:
				if (((Cfg.Presetteam.CTeamsNameConf)(other)).NarrateOnly)
				{
					goto __obf_state_623_7;
				}
				goto IL_00c0;
			__obf_state_623_1:
				((Cfg.Presetteam.CTeamsNameConf)(this)).IconSmall = (string)(((Cfg.Presetteam.CTeamsNameConf)(other)).IconSmall);
				goto IL_032d;
			__obf_state_623_4:
				((Cfg.Presetteam.CTeamsNameConf)(this)).Name = (string)(((Cfg.Presetteam.CTeamsNameConf)(other)).Name);
				goto IL_0174;
			__obf_state_623_18:
				if (((Cfg.Presetteam.CTeamsNameConf)(other)).Name.Length != 0)
				{
					goto __obf_state_623_4;
				}
				goto IL_0174;
			__obf_state_623_6:
				((Cfg.Presetteam.CTeamsNameConf)(this)).VisibleThisVersion = ((((Cfg.Presetteam.CTeamsNameConf)(other)).VisibleThisVersion ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0169;
			__obf_state_623_9:
				if (((Cfg.Presetteam.CTeamsNameConf)(other)).IsStoryScriptOnly != 0)
				{
					goto __obf_state_623_10;
				}
				goto IL_02e5;
			__obf_state_623_16:
				if (((Cfg.Presetteam.CTeamsNameConf)(other)).Icon.Length != 0)
				{
					goto __obf_state_623_8;
				}
				goto IL_0082;
			__obf_state_623_8:
				((Cfg.Presetteam.CTeamsNameConf)(this)).Icon = (string)(((Cfg.Presetteam.CTeamsNameConf)(other)).Icon);
				goto IL_0082;
			__obf_state_623_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_029f:
				goto __obf_state_623_0;
			IL_0082:
				goto __obf_state_623_5;
			IL_01ee:
				goto __obf_state_623_18;
			IL_0174:
				goto __obf_state_623_14;
			IL_00c0:
				goto __obf_state_623_9;
			IL_01f9:
				goto __obf_state_623_11;
			IL_0169:
				goto __obf_state_623_16;
			IL_008a:
				goto __obf_state_623_12;
			IL_032d:
				goto __obf_state_623_19;
			IL_02e5:
				goto __obf_state_623_3;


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
				int num = 15;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 == (uint)8) ? 23 : 11);
						continue;
					case 12:
						if (num2 != (uint)(24))
						{
							goto IL_0315;
						}
						goto IL_03d8;
					case 19:
						((Cfg.Presetteam.CTeamsNameConf)(this)).SelfTeamCheckType = (Cfg.Action.CheckTeamType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 20:
						if (num2 != (uint)(88))
						{
							goto IL_0315;
						}
						num = 16;
						continue;
					case 25:
						if (num2 != (uint)(40))
						{
							goto IL_0315;
						}
						num = 19;
						continue;
					case 22:
						((Cfg.Presetteam.CTeamsNameConf)(this)).BAllowExtra = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 16:
						((Cfg.Presetteam.CTeamsNameConf)(this)).DescriptionTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((Cfg.Presetteam.CTeamsNameConf)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 27:
						num = ((num2 > (uint)66) ? 14 : 18);
						continue;
					case 6:
						((Cfg.Presetteam.CTeamsNameConf)(this)).VisibleThisVersion = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						num = ((num2 == (uint)(58)) ? 13 : 4);
						continue;
					case 4:
						if (num2 != (uint)66)
						{
							goto IL_0315;
						}
						num = 8;
						continue;
					case 2:
						num = ((num2 != (uint)80) ? 20 : 17);
						continue;
					case 13:
						((Cfg.Presetteam.CTeamsNameConf)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						num = ((num2 == (uint)18) ? 24 : 12);
						continue;
					case 14:
						num = ((num2 != (uint)72) ? 2 : 5);
						continue;
					case 26:
						num = ((num2 == (uint)32) ? 22 : 25);
						continue;
					case 3:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(teamMember_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_teamMember_codec));
						break;
					case 23:
						((Cfg.Presetteam.CTeamsNameConf)(this)).Id = (Cfg.Teamname.TeamID)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 21:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 18:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 0 : 6);
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((878968331), (-878968291))) ? 7 : 27);
						continue;
					case 7:
						num = ((num2 > (uint)(24)) ? 9 : 1);
						continue;
					case 17:
						((Cfg.Presetteam.CTeamsNameConf)(this)).IsStoryScriptOnly = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 9:
						if (num2 != (uint)(26))
						{
							num = 26;
							continue;
						}
						goto IL_03d8;
					case 8:
						((Cfg.Presetteam.CTeamsNameConf)(this)).IconSmall = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						{
							((Cfg.Presetteam.CTeamsNameConf)(this)).NarrateOnly = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
							break;
						}
						IL_03d8:
						num = 3;
						continue;
						IL_0315:
						num = 21;
						continue;
					}
					break;
				}
			}
		}
	}
}

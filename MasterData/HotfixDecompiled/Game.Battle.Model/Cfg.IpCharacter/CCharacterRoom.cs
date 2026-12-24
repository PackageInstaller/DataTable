namespace Cfg.IpCharacter
{
	public sealed class CCharacterRoom : IMessage<CCharacterRoom>, IMessage, IEquatable<CCharacterRoom>, IDeepCloneable<CCharacterRoom>, IBufferMessage
	{
		private static readonly MessageParser<CCharacterRoom> _parser = new MessageParser<CCharacterRoom>(() => new CCharacterRoom());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private IPCharacterEnum id_;

		public const int BilibiliRoomIDFieldNumber = 2;

		private int bilibiliRoomID_;

		public const int LoadingPicFieldNumber = 3;

		private string loadingPic_ = "";

		public const int RoomIconNameFieldNumber = 4;

		private string roomIconName_ = "";

		public const int RoomIconOutlineNameFieldNumber = 5;

		private string roomIconOutlineName_ = "";

		public const int CharacterDetailFieldNumber = 6;

		private string characterDetail_ = "";

		public const int RoomSceneFieldNumber = 7;

		private static readonly FieldCodec<global::Cfg.Maininterface.CSceneTimePeriod> _repeated_roomScene_codec = FieldCodec.ForMessage(((uint)(58)), (MessageParser<Cfg.Maininterface.CSceneTimePeriod>)(Cfg.Maininterface.CSceneTimePeriod.Parser));

		private readonly RepeatedField<global::Cfg.Maininterface.CSceneTimePeriod> roomScene_ = new RepeatedField<global::Cfg.Maininterface.CSceneTimePeriod>();

		public const int RoomPerformanceListFieldNumber = 8;

		private static readonly FieldCodec<RoomPerformance> _repeated_roomPerformanceList_codec = FieldCodec.ForMessage(((uint)66), (MessageParser<Cfg.IpCharacter.RoomPerformance>)(Cfg.IpCharacter.RoomPerformance.Parser));

		private readonly RepeatedField<RoomPerformance> roomPerformanceList_ = new RepeatedField<RoomPerformance>();

		public const int LiveStationTemplateIDFieldNumber = 9;

		private int liveStationTemplateID_;

		public const int AStationTemplateIDFieldNumber = 10;

		private int aStationTemplateID_;

		public const int ALobbyShowStationTemplateIDFieldNumber = 11;

		private int aLobbyShowStationTemplateID_;

		public const int AVisitShowStationTemplateIDFieldNumber = 12;

		private int aVisitShowStationTemplateID_;

		public const int BStationTemplateIDFieldNumber = 13;

		private int bStationTemplateID_;

		public const int EmptyStationTemplateIDFieldNumber = 14;

		private int emptyStationTemplateID_;

		public const int EmptyCamIDFieldNumber = 15;

		private int emptyCamID_;

		[DebuggerNonUserCode]
		public static MessageParser<CCharacterRoom> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CCharacterRoom.Descriptor;

		[DebuggerNonUserCode]
		public IPCharacterEnum Id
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
		public int BilibiliRoomID
		{
			get
			{
				return bilibiliRoomID_;
			}
			set
			{
				bilibiliRoomID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string LoadingPic
		{
			get
			{
				return loadingPic_;
			}
			set
			{
				loadingPic_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string RoomIconName
		{
			get
			{
				return roomIconName_;
			}
			set
			{
				roomIconName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string RoomIconOutlineName
		{
			get
			{
				return roomIconOutlineName_;
			}
			set
			{
				roomIconOutlineName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string CharacterDetail
		{
			get
			{
				return characterDetail_;
			}
			set
			{
				characterDetail_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Maininterface.CSceneTimePeriod> RoomScene => roomScene_;

		[DebuggerNonUserCode]
		public RepeatedField<RoomPerformance> RoomPerformanceList => roomPerformanceList_;

		[DebuggerNonUserCode]
		public int LiveStationTemplateID
		{
			get
			{
				return liveStationTemplateID_;
			}
			set
			{
				liveStationTemplateID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AStationTemplateID
		{
			get
			{
				return aStationTemplateID_;
			}
			set
			{
				aStationTemplateID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ALobbyShowStationTemplateID
		{
			get
			{
				return aLobbyShowStationTemplateID_;
			}
			set
			{
				aLobbyShowStationTemplateID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AVisitShowStationTemplateID
		{
			get
			{
				return aVisitShowStationTemplateID_;
			}
			set
			{
				aVisitShowStationTemplateID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BStationTemplateID
		{
			get
			{
				return bStationTemplateID_;
			}
			set
			{
				bStationTemplateID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EmptyStationTemplateID
		{
			get
			{
				return emptyStationTemplateID_;
			}
			set
			{
				emptyStationTemplateID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EmptyCamID
		{
			get
			{
				return emptyCamID_;
			}
			set
			{
				emptyCamID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCharacterRoom()
		{
		}

		[DebuggerNonUserCode]
		public CCharacterRoom(CCharacterRoom other)
			: this()
		{
			id_ = other.id_;
			bilibiliRoomID_ = other.bilibiliRoomID_;
			loadingPic_ = other.loadingPic_;
			roomIconName_ = other.roomIconName_;
			roomIconOutlineName_ = other.roomIconOutlineName_;
			characterDetail_ = other.characterDetail_;
			roomScene_ = ((RepeatedField<Cfg.Maininterface.CSceneTimePeriod>)(other.roomScene_)).Clone();
			roomPerformanceList_ = ((RepeatedField<Cfg.IpCharacter.RoomPerformance>)(other.roomPerformanceList_)).Clone();
			liveStationTemplateID_ = other.liveStationTemplateID_;
			aStationTemplateID_ = other.aStationTemplateID_;
			aLobbyShowStationTemplateID_ = other.aLobbyShowStationTemplateID_;
			aVisitShowStationTemplateID_ = other.aVisitShowStationTemplateID_;
			bStationTemplateID_ = other.bStationTemplateID_;
			emptyStationTemplateID_ = other.emptyStationTemplateID_;
			emptyCamID_ = other.emptyCamID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCharacterRoom Clone()
		{
			return new CCharacterRoom(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CCharacterRoom)(this)).Equals((Cfg.IpCharacter.CCharacterRoom)(other as CCharacterRoom));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacterRoom other)
		{
			int num = ((other != null) ? 30 : 31);
			while (true)
			{
				switch (num)
				{
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					return (byte)(0) != 0;
				case 17:
					num = ((((Cfg.IpCharacter.CCharacterRoom)(this)).LiveStationTemplateID != ((Cfg.IpCharacter.CCharacterRoom)(other)).LiveStationTemplateID) ? 32 : 16);
					break;
				case 16:
					num = ((((Cfg.IpCharacter.CCharacterRoom)(this)).AStationTemplateID == ((Cfg.IpCharacter.CCharacterRoom)(other)).AStationTemplateID) ? 19 : 25);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 33:
					num = ((!(((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconOutlineName != ((Cfg.IpCharacter.CCharacterRoom)(other)).RoomIconOutlineName)) ? 22 : 21);
					break;
				case 1:
					num = ((((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyStationTemplateID != ((Cfg.IpCharacter.CCharacterRoom)(other)).EmptyStationTemplateID) ? 6 : 7);
					break;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					return (byte)(1) != 0;
				case 10:
					num = ((((Cfg.IpCharacter.CCharacterRoom)(this)).Id == ((Cfg.IpCharacter.CCharacterRoom)(other)).Id) ? 9 : 28);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					num = ((!(((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconName != ((Cfg.IpCharacter.CCharacterRoom)(other)).RoomIconName)) ? 33 : 0);
					break;
				case 29:
					num = ((!((RepeatedField<Cfg.IpCharacter.RoomPerformance>)(roomPerformanceList_)).Equals((RepeatedField<Cfg.IpCharacter.RoomPerformance>)(other.roomPerformanceList_))) ? 26 : 17);
					break;
				case 26:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyCamID == ((Cfg.IpCharacter.CCharacterRoom)(other)).EmptyCamID) ? 18 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 24:
					num = (((RepeatedField<Cfg.Maininterface.CSceneTimePeriod>)(roomScene_)).Equals((RepeatedField<Cfg.Maininterface.CSceneTimePeriod>)(other.roomScene_)) ? 29 : 13);
					break;
				case 9:
					num = ((((Cfg.IpCharacter.CCharacterRoom)(this)).BilibiliRoomID != ((Cfg.IpCharacter.CCharacterRoom)(other)).BilibiliRoomID) ? 14 : 12);
					break;
				case 30:
					num = ((other == this) ? 20 : 10);
					break;
				case 3:
					num = ((((Cfg.IpCharacter.CCharacterRoom)(this)).BStationTemplateID == ((Cfg.IpCharacter.CCharacterRoom)(other)).BStationTemplateID) ? 1 : 15);
					break;
				case 15:
					return (byte)(0) != 0;
				case 22:
					num = ((((Cfg.IpCharacter.CCharacterRoom)(this)).CharacterDetail != ((Cfg.IpCharacter.CCharacterRoom)(other)).CharacterDetail) ? 23 : 24);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 32:
					return (byte)(0) != 0;
				case 12:
					num = ((!(((Cfg.IpCharacter.CCharacterRoom)(this)).LoadingPic != ((Cfg.IpCharacter.CCharacterRoom)(other)).LoadingPic)) ? 27 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.IpCharacter.CCharacterRoom)(this)).AVisitShowStationTemplateID != ((Cfg.IpCharacter.CCharacterRoom)(other)).AVisitShowStationTemplateID) ? 11 : 3);
					break;
				case 23:
					return (byte)(0) != 0;
				case 19:
					num = ((((Cfg.IpCharacter.CCharacterRoom)(this)).ALobbyShowStationTemplateID == ((Cfg.IpCharacter.CCharacterRoom)(other)).ALobbyShowStationTemplateID) ? 2 : 8);
					break;
				case 14:
					return (byte)(0) != 0;
				case 18:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 18;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterRoom)(this)).CharacterDetail.GetHashCode()));
					goto IL_0109;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterRoom)(this)).LoadingPic.GetHashCode()));
					goto IL_0165;
				case 3:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).BilibiliRoomID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00f3;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterRoom)(this)).BilibiliRoomID.GetHashCode()));
					goto IL_00f3;
				case 2:
					num2 ^= ((Cfg.IpCharacter.CCharacterRoom)(this)).AVisitShowStationTemplateID.GetHashCode();
					goto IL_0081;
				case 21:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).BStationTemplateID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0221;
				case 23:
					num2 ^= ((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyCamID.GetHashCode();
					goto IL_01dc;
				case 16:
					num2 ^= ((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconName.GetHashCode();
					goto IL_01e7;
				case 26:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).AStationTemplateID != 0)
					{
						num = 25;
						continue;
					}
					goto IL_019d;
				case 13:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).LoadingPic.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0165;
				case 9:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyCamID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_01dc;
				case 27:
					num2 ^= ((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconOutlineName.GetHashCode();
					goto IL_0285;
				case 4:
					num2 ^= ((Cfg.IpCharacter.CCharacterRoom)(this)).Id.GetHashCode();
					goto IL_02f5;
				case 5:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconOutlineName.Length != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0285;
				case 10:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).Id != IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_02f5;
				case 8:
					num2 ^= ((Cfg.IpCharacter.CCharacterRoom)(this)).BStationTemplateID.GetHashCode();
					goto IL_0221;
				case 14:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).AVisitShowStationTemplateID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0081;
				case 17:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconName.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01e7;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterRoom)(this)).ALobbyShowStationTemplateID.GetHashCode()));
					goto IL_026f;
				case 20:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 25:
					num2 ^= ((Cfg.IpCharacter.CCharacterRoom)(this)).AStationTemplateID.GetHashCode();
					goto IL_019d;
				case 7:
					num2 ^= ((Cfg.IpCharacter.CCharacterRoom)(this)).LiveStationTemplateID.GetHashCode();
					goto IL_00aa;
				case 11:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyStationTemplateID != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0473;
				case 12:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).ALobbyShowStationTemplateID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_026f;
				case 1:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).CharacterDetail.Length != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0109;
				case 22:
					num2 ^= roomScene_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (roomPerformanceList_.GetHashCode()));
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).LiveStationTemplateID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00aa;
				case 24:
					{
						num2 ^= ((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyStationTemplateID.GetHashCode();
						goto IL_0473;
					}
					IL_01dc:
					num = 20;
					continue;
					IL_0221:
					num = 11;
					continue;
					IL_0473:
					num = 9;
					continue;
					IL_00aa:
					num = 26;
					continue;
					IL_026f:
					num = 14;
					continue;
					IL_0081:
					num = 21;
					continue;
					IL_0109:
					num = 22;
					continue;
					IL_02f5:
					num = 3;
					continue;
					IL_0285:
					num = 1;
					continue;
					IL_00f3:
					num = 13;
					continue;
					IL_0165:
					num = 17;
					continue;
					IL_019d:
					num = 12;
					continue;
					IL_01e7:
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
						goto __obf_state_815_default;
			__obf_state_815_24:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_815_17:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).BilibiliRoomID != 0)
				{
					goto __obf_state_815_11;
				}
				goto IL_0358;
			__obf_state_815_15:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyCamID != 0)
				{
					goto __obf_state_815_7;
				}
				goto IL_050e;
			__obf_state_815_19:
				if (_unknownFields != null)
				{
					goto __obf_state_815_24;
				}
				return;
			__obf_state_815_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CCharacterRoom)(this)).Id));
				goto IL_0260;
			__obf_state_815_3:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).ALobbyShowStationTemplateID != 0)
				{
					goto __obf_state_815_5;
				}
				goto IL_0567;
			__obf_state_815_9:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).CharacterDetail.Length != 0)
				{
					goto __obf_state_815_10;
				}
				goto IL_0229;
			__obf_state_815_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterRoom)(this)).CharacterDetail));
				goto IL_0229;
			__obf_state_815_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterRoom)(this)).AVisitShowStationTemplateID));
				goto IL_0445;
			__obf_state_815_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterRoom)(this)).BStationTemplateID));
				goto IL_0342;
			__obf_state_815_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconOutlineName));
				goto IL_0081;
			__obf_state_815_13:
				((RepeatedField<Cfg.Maininterface.CSceneTimePeriod>)(roomScene_)).WriteTo(ref output, (FieldCodec<Cfg.Maininterface.CSceneTimePeriod>)(_repeated_roomScene_codec));
				((RepeatedField<Cfg.IpCharacter.RoomPerformance>)(roomPerformanceList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.RoomPerformance>)(_repeated_roomPerformanceList_codec));
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).LiveStationTemplateID != 0)
				{
					goto __obf_state_815_18;
				}
				goto IL_0572;
			__obf_state_815_12:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconOutlineName.Length != 0)
				{
					goto __obf_state_815_4;
				}
				goto IL_0081;
			__obf_state_815_21:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).BStationTemplateID != 0)
				{
					goto __obf_state_815_25;
				}
				goto IL_0342;
			__obf_state_815_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconName));
				goto IL_0255;
			__obf_state_815_20:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).LoadingPic.Length != 0)
				{
					goto __obf_state_815_27;
				}
				goto IL_023f;
			__obf_state_815_1:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).AVisitShowStationTemplateID != 0)
				{
					goto __obf_state_815_22;
				}
				goto IL_0445;
			__obf_state_815_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-171522565), (171522685)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyCamID));
				goto IL_050e;
			__obf_state_815_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterRoom)(this)).AStationTemplateID));
				goto IL_057d;
			__obf_state_815_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyStationTemplateID));
				goto IL_0186;
			__obf_state_815_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterRoom)(this)).LiveStationTemplateID));
				goto IL_0572;
			__obf_state_815_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterRoom)(this)).LoadingPic));
				goto IL_023f;
			__obf_state_815_16:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconName.Length != 0)
				{
					goto __obf_state_815_23;
				}
				goto IL_0255;
			__obf_state_815_6:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).AStationTemplateID != 0)
				{
					goto __obf_state_815_14;
				}
				goto IL_057d;
			__obf_state_815_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterRoom)(this)).BilibiliRoomID));
				goto IL_0358;
			__obf_state_815_26:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyStationTemplateID != 0)
				{
					goto __obf_state_815_0;
				}
				goto IL_0186;
			__obf_state_815_default:
				if (((Cfg.IpCharacter.CCharacterRoom)(this)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_815_2;
				}
				goto IL_0260;
			__obf_state_815_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterRoom)(this)).ALobbyShowStationTemplateID));
					goto IL_0567;
				}
			IL_0567:
				goto __obf_state_815_1;
			IL_0186:
				goto __obf_state_815_15;
			IL_057d:
				goto __obf_state_815_3;
			IL_0260:
				goto __obf_state_815_17;
			IL_023f:
				goto __obf_state_815_16;
			IL_0255:
				goto __obf_state_815_12;
			IL_0358:
				goto __obf_state_815_20;
			IL_0572:
				goto __obf_state_815_6;
			IL_0081:
				goto __obf_state_815_9;
			IL_0342:
				goto __obf_state_815_26;
			IL_0445:
				goto __obf_state_815_21;
			IL_050e:
				goto __obf_state_815_19;
			IL_0229:
				goto __obf_state_815_13;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 16;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconOutlineName));
					goto IL_0265;
				case 25:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterRoom)(this)).ALobbyShowStationTemplateID))));
					goto IL_01b5;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyCamID))))));
					goto IL_0290;
				case 10:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterRoom)(this)).BStationTemplateID))));
					goto IL_05e1;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CCharacterRoom)(this)).Id))));
					goto IL_0168;
				case 0:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).LoadingPic.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0194;
				case 20:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyCamID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0290;
				case 3:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).AVisitShowStationTemplateID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_03e0;
				case 6:
					num2 += ((RepeatedField<Cfg.Maininterface.CSceneTimePeriod>)(roomScene_)).CalculateSize((FieldCodec<Cfg.Maininterface.CSceneTimePeriod>)(_repeated_roomScene_codec));
					num2 += ((RepeatedField<Cfg.IpCharacter.RoomPerformance>)(roomPerformanceList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.RoomPerformance>)(_repeated_roomPerformanceList_codec));
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).LiveStationTemplateID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01aa;
				case 8:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterRoom)(this)).LiveStationTemplateID))));
					goto IL_01aa;
				case 4:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).BStationTemplateID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_05e1;
				case 17:
					if (_unknownFields != null)
					{
						num = 20;
						continue;
					}
					break;
				case 13:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconOutlineName.Length != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0265;
				case 23:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterRoom)(this)).AVisitShowStationTemplateID));
					goto IL_03e0;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).Id != IPCharacterEnum.None)
					{
						num = 15;
						continue;
					}
					goto IL_0168;
				case 22:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyStationTemplateID));
					goto IL_033b;
				case 7:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).ALobbyShowStationTemplateID != 0)
					{
						num = 25;
						continue;
					}
					goto IL_01b5;
				case 14:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterRoom)(this)).BilibiliRoomID))))));
					goto IL_0206;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterRoom)(this)).AStationTemplateID));
					goto IL_03b4;
				case 24:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconName))));
					goto IL_036c;
				case 9:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyStationTemplateID != 0)
					{
						num = 22;
						continue;
					}
					goto IL_033b;
				case 26:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).AStationTemplateID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_03b4;
				case 21:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).CharacterDetail.Length != 0)
					{
						num = 19;
						continue;
					}
					goto IL_00aa;
				case 19:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterRoom)(this)).CharacterDetail))))));
					goto IL_00aa;
				case 18:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).BilibiliRoomID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0206;
				case 2:
					if (((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconName.Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_036c;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterRoom)(this)).LoadingPic))))));
						goto IL_0194;
					}
					IL_0265:
					num = 21;
					continue;
					IL_00aa:
					num = 6;
					continue;
					IL_0194:
					num = 2;
					continue;
					IL_036c:
					num = 13;
					continue;
					IL_03b4:
					num = 7;
					continue;
					IL_0206:
					num = 0;
					continue;
					IL_0168:
					num = 18;
					continue;
					IL_033b:
					num = 5;
					continue;
					IL_05e1:
					num = 9;
					continue;
					IL_0290:
					num = 17;
					continue;
					IL_01aa:
					num = 26;
					continue;
					IL_01b5:
					num = 3;
					continue;
					IL_03e0:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacterRoom other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_816_default;
			__obf_state_816_9:
				((Cfg.IpCharacter.CCharacterRoom)(this)).AStationTemplateID = (((Cfg.IpCharacter.CCharacterRoom)(other)).AStationTemplateID);
				goto IL_00f6;
			__obf_state_816_12:
				((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyCamID = (((Cfg.IpCharacter.CCharacterRoom)(other)).EmptyCamID);
				goto IL_0159;
			__obf_state_816_15:
				((Cfg.IpCharacter.CCharacterRoom)(this)).LiveStationTemplateID = (((Cfg.IpCharacter.CCharacterRoom)(other)).LiveStationTemplateID);
				goto IL_03a9;
			__obf_state_816_10:
				((Cfg.IpCharacter.CCharacterRoom)(this)).LoadingPic = (string)(((Cfg.IpCharacter.CCharacterRoom)(other)).LoadingPic);
				goto IL_02bf;
			__obf_state_816_16:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).BStationTemplateID != 0)
				{
					goto __obf_state_816_20;
				}
				goto IL_02b4;
			__obf_state_816_6:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).ALobbyShowStationTemplateID != 0)
				{
					goto __obf_state_816_4;
				}
				goto IL_02e1;
			__obf_state_816_4:
				((Cfg.IpCharacter.CCharacterRoom)(this)).ALobbyShowStationTemplateID = (((Cfg.IpCharacter.CCharacterRoom)(other)).ALobbyShowStationTemplateID);
				goto IL_02e1;
			__obf_state_816_14:
				((Cfg.IpCharacter.CCharacterRoom)(this)).CharacterDetail = (string)(((Cfg.IpCharacter.CCharacterRoom)(other)).CharacterDetail);
				goto IL_0203;
			__obf_state_816_19:
				((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconName = (string)(((Cfg.IpCharacter.CCharacterRoom)(other)).RoomIconName);
				goto IL_019f;
			__obf_state_816_2:
				((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyStationTemplateID = (((Cfg.IpCharacter.CCharacterRoom)(other)).EmptyStationTemplateID);
				goto IL_020e;
			__obf_state_816_11:
				((Cfg.IpCharacter.CCharacterRoom)(this)).BilibiliRoomID = (((Cfg.IpCharacter.CCharacterRoom)(other)).BilibiliRoomID);
				goto IL_0438;
			__obf_state_816_20:
				((Cfg.IpCharacter.CCharacterRoom)(this)).BStationTemplateID = (((Cfg.IpCharacter.CCharacterRoom)(other)).BStationTemplateID);
				goto IL_02b4;
			__obf_state_816_7:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).RoomIconName.Length != 0)
				{
					goto __obf_state_816_19;
				}
				goto IL_019f;
			__obf_state_816_13:
				((RepeatedField<Cfg.Maininterface.CSceneTimePeriod>)(roomScene_)).Add((IEnumerable<Cfg.Maininterface.CSceneTimePeriod>)(other.roomScene_));
				((RepeatedField<Cfg.IpCharacter.RoomPerformance>)(roomPerformanceList_)).Add((IEnumerable<Cfg.IpCharacter.RoomPerformance>)(other.roomPerformanceList_));
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).LiveStationTemplateID != 0)
				{
					goto __obf_state_816_15;
				}
				goto IL_03a9;
			__obf_state_816_23:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).AVisitShowStationTemplateID != 0)
				{
					goto __obf_state_816_5;
				}
				goto IL_0164;
			__obf_state_816_25:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).LoadingPic.Length != 0)
				{
					goto __obf_state_816_10;
				}
				goto IL_02bf;
			__obf_state_816_17:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).RoomIconOutlineName.Length != 0)
				{
					goto __obf_state_816_1;
				}
				goto IL_0302;
			__obf_state_816_8:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).CharacterDetail.Length != 0)
				{
					goto __obf_state_816_14;
				}
				goto IL_0203;
			__obf_state_816_24:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).BilibiliRoomID != 0)
				{
					goto __obf_state_816_11;
				}
				goto IL_0438;
			__obf_state_816_3:
				((Cfg.IpCharacter.CCharacterRoom)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.IpCharacter.CCharacterRoom)(other)).Id);
				goto IL_0351;
			__obf_state_816_default:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_816_3;
				}
				goto IL_0351;
			__obf_state_816_21:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).AStationTemplateID != 0)
				{
					goto __obf_state_816_9;
				}
				goto IL_00f6;
			__obf_state_816_5:
				((Cfg.IpCharacter.CCharacterRoom)(this)).AVisitShowStationTemplateID = (((Cfg.IpCharacter.CCharacterRoom)(other)).AVisitShowStationTemplateID);
				goto IL_0164;
			__obf_state_816_1:
				((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconOutlineName = (string)(((Cfg.IpCharacter.CCharacterRoom)(other)).RoomIconOutlineName);
				goto IL_0302;
			__obf_state_816_22:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).EmptyCamID != 0)
				{
					goto __obf_state_816_12;
				}
				goto IL_0159;
			__obf_state_816_18:
				if (((Cfg.IpCharacter.CCharacterRoom)(other)).EmptyStationTemplateID != 0)
				{
					goto __obf_state_816_2;
				}
				goto IL_020e;
			__obf_state_816_26:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02e1:
				goto __obf_state_816_23;
			IL_00f6:
				goto __obf_state_816_6;
			IL_0351:
				goto __obf_state_816_24;
			IL_02b4:
				goto __obf_state_816_18;
			IL_02bf:
				goto __obf_state_816_7;
			IL_0302:
				goto __obf_state_816_8;
			IL_03a9:
				goto __obf_state_816_21;
			IL_0164:
				goto __obf_state_816_16;
			IL_0159:
				goto __obf_state_816_26;
			IL_0438:
				goto __obf_state_816_25;
			IL_020e:
				goto __obf_state_816_22;
			IL_019f:
				goto __obf_state_816_17;
			IL_0203:
				goto __obf_state_816_13;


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
					case 35:
						((RepeatedField<Cfg.IpCharacter.RoomPerformance>)(roomPerformanceList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.RoomPerformance>)(_repeated_roomPerformanceList_codec));
						break;
					case 29:
						num = ((num2 > (uint)104) ? 1 : 4);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 37;
						continue;
					case 11:
						if (num2 != (uint)72)
						{
							goto IL_0297;
						}
						num = 25;
						continue;
					case 36:
						num = ((num2 != (uint)80) ? 7 : 30);
						continue;
					case 28:
						((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyCamID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.IpCharacter.CCharacterRoom)(this)).LoadingPic = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 16:
						if (num2 != (uint)(58))
						{
							goto IL_0297;
						}
						num = 34;
						continue;
					default:
						num = ((num2 <= (uint)(58)) ? 23 : 0);
						continue;
					case 1:
						num = ((num2 != (uint)(112)) ? 32 : 5);
						continue;
					case 23:
						num = ((num2 <= (uint)(26)) ? 22 : 3);
						continue;
					case 22:
						num = ((num2 != (uint)8) ? 8 : 12);
						continue;
					case 34:
						((RepeatedField<Cfg.Maininterface.CSceneTimePeriod>)(roomScene_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Maininterface.CSceneTimePeriod>)(_repeated_roomScene_codec));
						break;
					case 3:
						num = ((num2 > (uint)(42)) ? 31 : 15);
						continue;
					case 20:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 18:
						((Cfg.IpCharacter.CCharacterRoom)(this)).ALobbyShowStationTemplateID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)(88))
						{
							goto IL_0297;
						}
						num = 18;
						continue;
					case 26:
						((Cfg.IpCharacter.CCharacterRoom)(this)).BilibiliRoomID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						if (num2 == (uint)104)
						{
							num = 13;
							continue;
						}
						goto IL_0297;
					case 5:
						((Cfg.IpCharacter.CCharacterRoom)(this)).EmptyStationTemplateID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((Cfg.IpCharacter.CCharacterRoom)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 19:
						((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconOutlineName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 33:
						if (num2 != (uint)(26))
						{
							goto IL_0297;
						}
						num = 9;
						continue;
					case 31:
						num = ((num2 == (uint)(50)) ? 17 : 16);
						continue;
					case 10:
						if (num2 != (uint)(42))
						{
							goto IL_0297;
						}
						num = 19;
						continue;
					case 4:
						num = ((num2 != (uint)ExprUtility.Xor((537900291), (537900387))) ? 27 : 21);
						continue;
					case 32:
						if (num2 == (uint)ExprUtility.Add((-171522565), (171522685)))
						{
							num = 28;
							continue;
						}
						goto IL_0297;
					case 8:
						num = ((num2 != (uint)16) ? 33 : 26);
						continue;
					case 0:
						num = ((num2 > (uint)(88)) ? 29 : 6);
						continue;
					case 25:
						((Cfg.IpCharacter.CCharacterRoom)(this)).LiveStationTemplateID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						((Cfg.IpCharacter.CCharacterRoom)(this)).AVisitShowStationTemplateID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 30:
						((Cfg.IpCharacter.CCharacterRoom)(this)).AStationTemplateID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((Cfg.IpCharacter.CCharacterRoom)(this)).CharacterDetail = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 24:
						((Cfg.IpCharacter.CCharacterRoom)(this)).RoomIconName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						num = ((num2 > (uint)72) ? 36 : 14);
						continue;
					case 13:
						((Cfg.IpCharacter.CCharacterRoom)(this)).BStationTemplateID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 == (uint)66) ? 35 : 11);
						continue;
					case 15:
						{
							num = ((num2 == (uint)34) ? 24 : 10);
							continue;
						}
						IL_0297:
						num = 20;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneAct2VtuberBrief : IMessage<ZoneAct2VtuberBrief>, IMessage, IEquatable<ZoneAct2VtuberBrief>, IDeepCloneable<ZoneAct2VtuberBrief>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct2VtuberBrief> _parser = new MessageParser<ZoneAct2VtuberBrief>(() => new ZoneAct2VtuberBrief());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int StatusFieldNumber = 2;

		private EnumAct2VtuberStatus status_;

		public const int LevelNameFieldNumber = 3;

		private string levelName_;

		public const int TrashTalkFieldNumber = 4;

		private string trashTalk_;

		public const int ChessBoardIdFieldNumber = 5;

		private int chessBoardId_;

		public const int GloryMemoryFieldNumber = 6;

		private CVtuberGloryMemory gloryMemory_;

		public const int LastUsedGloryTeamIdFieldNumber = 7;

		private int lastUsedGloryTeamId_;

		public const int LastUsedGlorySlotIdFieldNumber = 8;

		private int lastUsedGlorySlotId_;

		public const int PassCntFieldNumber = 9;

		private int passCnt_;

		public const int RedPointFieldNumber = 10;

		private bool redPoint_;

		public const int EntryListFieldNumber = 22;

		private static readonly FieldCodec<ZoneAct2VtuberEntryInfo> _repeated_entryList_codec = FieldCodec.ForMessage(((uint)(178)), (MessageParser<ZoneAct2VtuberEntryInfo>)(ZoneAct2VtuberEntryInfo.Parser));

		private readonly RepeatedField<ZoneAct2VtuberEntryInfo> entryList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct2VtuberBrief> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct2VtuberBrief.Descriptor;

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EnumAct2VtuberStatus Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string LevelName
		{
			get
			{
				return levelName_;
			}
			set
			{
				levelName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TrashTalk
		{
			get
			{
				return trashTalk_;
			}
			set
			{
				trashTalk_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int ChessBoardId
		{
			get
			{
				return chessBoardId_;
			}
			set
			{
				chessBoardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CVtuberGloryMemory GloryMemory
		{
			get
			{
				return gloryMemory_;
			}
			set
			{
				gloryMemory_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LastUsedGloryTeamId
		{
			get
			{
				return lastUsedGloryTeamId_;
			}
			set
			{
				lastUsedGloryTeamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LastUsedGlorySlotId
		{
			get
			{
				return lastUsedGlorySlotId_;
			}
			set
			{
				lastUsedGlorySlotId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PassCnt
		{
			get
			{
				return passCnt_;
			}
			set
			{
				passCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool RedPoint
		{
			get
			{
				return redPoint_;
			}
			set
			{
				redPoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneAct2VtuberEntryInfo> EntryList => entryList_;

		[DebuggerNonUserCode]
		public ZoneAct2VtuberBrief()
		{
			levelName_ = "";
			trashTalk_ = "";
			entryList_ = new RepeatedField<ZoneAct2VtuberEntryInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneAct2VtuberBrief(ZoneAct2VtuberBrief other)
		{
			int num = 1;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief3 = default;
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			object obj = default;
			while (true)
			{
				ZoneAct2VtuberBrief zoneAct2VtuberBrief2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneAct2VtuberBrief2 = zoneAct2VtuberBrief3;
					obj2 = null;
					goto IL_00a5;
				case 0:
					zoneAct2VtuberBrief2 = zoneAct2VtuberBrief3;
					obj2 = ((CVtuberGloryMemory)(other.gloryMemory_)).Clone();
					goto IL_00a5;
				case 2:
					{
						zoneAct2VtuberBrief.gloryMemory_ = (CVtuberGloryMemory)obj;
						lastUsedGloryTeamId_ = other.lastUsedGloryTeamId_;
						lastUsedGlorySlotId_ = other.lastUsedGlorySlotId_;
						passCnt_ = other.passCnt_;
						redPoint_ = other.redPoint_;
						entryList_ = ((RepeatedField<ZoneAct2VtuberEntryInfo>)(other.entryList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a5:
					obj = obj2;
					zoneAct2VtuberBrief = zoneAct2VtuberBrief2;
					num = 2;
					continue;
				}
				this..ctor();
				vtuberIpId_ = other.vtuberIpId_;
				status_ = other.status_;
				levelName_ = other.levelName_;
				trashTalk_ = other.trashTalk_;
				chessBoardId_ = other.chessBoardId_;
				if (other.gloryMemory_ == null)
				{
					zoneAct2VtuberBrief3 = this;
					num = 3;
				}
				else
				{
					zoneAct2VtuberBrief3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct2VtuberBrief Clone()
		{
			return new ZoneAct2VtuberBrief(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct2VtuberBrief)(this)).Equals((ZoneAct2VtuberBrief)(other as ZoneAct2VtuberBrief));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct2VtuberBrief other)
		{
			int num = ((other != null) ? 9 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((ZoneAct2VtuberBrief)(this)).VtuberIpId != ((ZoneAct2VtuberBrief)(other)).VtuberIpId) ? 11 : 8);
					break;
				case 23:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 10:
					num = ((!(((ZoneAct2VtuberBrief)(this)).LevelName != ((ZoneAct2VtuberBrief)(other)).LevelName)) ? 25 : 16);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((ZoneAct2VtuberBrief)(this)).PassCnt != ((ZoneAct2VtuberBrief)(other)).PassCnt) ? 20 : 18);
					break;
				case 4:
					return (byte)(0) != 0;
				case 15:
					num = ((!((RepeatedField<ZoneAct2VtuberEntryInfo>)(entryList_)).Equals((RepeatedField<ZoneAct2VtuberEntryInfo>)(other.entryList_))) ? 4 : 21);
					break;
				case 11:
					return (byte)(0) != 0;
				case 19:
					num = ((((ZoneAct2VtuberBrief)(this)).ChessBoardId == ((ZoneAct2VtuberBrief)(other)).ChessBoardId) ? 14 : 12);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneAct2VtuberBrief)(this)).LastUsedGlorySlotId != ((ZoneAct2VtuberBrief)(other)).LastUsedGlorySlotId) ? 22 : 17);
					break;
				case 9:
					num = ((other != this) ? 5 : 7);
					break;
				case 25:
					num = ((!(((ZoneAct2VtuberBrief)(this)).TrashTalk != ((ZoneAct2VtuberBrief)(other)).TrashTalk)) ? 19 : 6);
					break;
				case 16:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 8:
					num = ((((ZoneAct2VtuberBrief)(this)).Status == ((ZoneAct2VtuberBrief)(other)).Status) ? 10 : 0);
					break;
				case 24:
					num = ((((ZoneAct2VtuberBrief)(this)).LastUsedGloryTeamId == ((ZoneAct2VtuberBrief)(other)).LastUsedGloryTeamId) ? 2 : 3);
					break;
				case 14:
					num = ((!object.Equals(((ZoneAct2VtuberBrief)(this)).GloryMemory, ((ZoneAct2VtuberBrief)(other)).GloryMemory)) ? 23 : 24);
					break;
				case 12:
					return (byte)(0) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = ((((ZoneAct2VtuberBrief)(this)).RedPoint == ((ZoneAct2VtuberBrief)(other)).RedPoint) ? 15 : 13);
					break;
				case 21:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num2 = ExprUtility.Xor((num2), (((ZoneAct2VtuberBrief)(this)).TrashTalk.GetHashCode()));
					goto IL_0074;
				case 4:
					if (((ZoneAct2VtuberBrief)(this)).TrashTalk.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0074;
				case 11:
					num2 ^= ((ZoneAct2VtuberBrief)(this)).Status.GetHashCode();
					goto IL_028d;
				case 10:
					num2 ^= ((ZoneAct2VtuberBrief)(this)).LastUsedGlorySlotId.GetHashCode();
					goto IL_02e1;
				case 2:
					num2 ^= ((ZoneAct2VtuberBrief)(this)).ChessBoardId.GetHashCode();
					goto IL_023f;
				case 14:
					if (((ZoneAct2VtuberBrief)(this)).Status != EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit)
					{
						num = 11;
						continue;
					}
					goto IL_028d;
				case 8:
					if (((ZoneAct2VtuberBrief)(this)).PassCnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_018d;
				case 19:
					num2 ^= ((ZoneAct2VtuberBrief)(this)).LastUsedGloryTeamId.GetHashCode();
					goto IL_0299;
				case 17:
					if (((ZoneAct2VtuberBrief)(this)).LevelName.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0175;
				case 5:
					num2 ^= ((ZoneAct2VtuberBrief)(this)).PassCnt.GetHashCode();
					goto IL_018d;
				case 13:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((ZoneAct2VtuberBrief)(this)).LevelName.GetHashCode();
					goto IL_0175;
				case 3:
					if (gloryMemory_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_02a5;
				case 21:
					if (((ZoneAct2VtuberBrief)(this)).LastUsedGloryTeamId != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0299;
				case 7:
					num2 = ExprUtility.Xor((num2), (entryList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 18:
					num2 ^= ((ZoneAct2VtuberBrief)(this)).VtuberIpId.GetHashCode();
					goto IL_006b;
				case 6:
					num2 ^= ((ZoneAct2VtuberBrief)(this)).RedPoint.GetHashCode();
					goto IL_00dc;
				case 0:
					if (((ZoneAct2VtuberBrief)(this)).RedPoint)
					{
						num = 6;
						continue;
					}
					goto IL_00dc;
				case 9:
					if (((ZoneAct2VtuberBrief)(this)).ChessBoardId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_023f;
				default:
					num2 = 1;
					if (((ZoneAct2VtuberBrief)(this)).VtuberIpId != 0)
					{
						num = 18;
						continue;
					}
					goto IL_006b;
				case 20:
					if (((ZoneAct2VtuberBrief)(this)).LastUsedGlorySlotId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_02e1;
				case 15:
					{
						num2 ^= ((ZoneAct2VtuberBrief)(this)).GloryMemory.GetHashCode();
						goto IL_02a5;
					}
					IL_023f:
					num = 3;
					continue;
					IL_00dc:
					num = 7;
					continue;
					IL_006b:
					num = 14;
					continue;
					IL_02e1:
					num = 8;
					continue;
					IL_028d:
					num = 17;
					continue;
					IL_02a5:
					num = 21;
					continue;
					IL_0175:
					num = 4;
					continue;
					IL_0299:
					num = 20;
					continue;
					IL_0074:
					num = 9;
					continue;
					IL_018d:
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
						goto __obf_state_360_default;
			__obf_state_360_7:
				if (((ZoneAct2VtuberBrief)(this)).LastUsedGlorySlotId != 0)
				{
					goto __obf_state_360_11;
				}
				goto IL_00eb;
			__obf_state_360_15:
				if (((ZoneAct2VtuberBrief)(this)).RedPoint)
				{
					goto __obf_state_360_3;
				}
				goto IL_010c;
			__obf_state_360_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneAct2VtuberBrief)(this)).TrashTalk));
				goto IL_016b;
			__obf_state_360_20:
				if (((ZoneAct2VtuberBrief)(this)).PassCnt != 0)
				{
					goto __obf_state_360_8;
				}
				goto IL_00e0;
			__obf_state_360_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2VtuberBrief)(this)).LastUsedGlorySlotId));
				goto IL_00eb;
			__obf_state_360_21:
				if (((ZoneAct2VtuberBrief)(this)).TrashTalk.Length != 0)
				{
					goto __obf_state_360_16;
				}
				goto IL_016b;
			__obf_state_360_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2VtuberBrief)(this)).LastUsedGloryTeamId));
				goto IL_01b5;
			__obf_state_360_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2VtuberBrief)(this)).ChessBoardId));
				goto IL_028e;
			__obf_state_360_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneAct2VtuberBrief)(this)).LevelName));
				goto IL_02fa;
			__obf_state_360_17:
				if (((ZoneAct2VtuberBrief)(this)).LevelName.Length != 0)
				{
					goto __obf_state_360_6;
				}
				goto IL_02fa;
			__obf_state_360_2:
				if (gloryMemory_ != null)
				{
					goto __obf_state_360_18;
				}
				goto IL_0299;
			__obf_state_360_10:
				((RepeatedField<ZoneAct2VtuberEntryInfo>)(entryList_)).WriteTo(ref output, (FieldCodec<ZoneAct2VtuberEntryInfo>)(_repeated_entryList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_360_12;
				}
				return;
			__obf_state_360_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneAct2VtuberBrief)(this)).RedPoint ? ((byte)1) : ((byte)0))) != 0);
				goto IL_010c;
			__obf_state_360_default:
				if (((ZoneAct2VtuberBrief)(this)).VtuberIpId != 0)
				{
					goto __obf_state_360_0;
				}
				goto IL_0090;
			__obf_state_360_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct2VtuberBrief)(this)).GloryMemory));
				goto IL_0299;
			__obf_state_360_13:
				if (((ZoneAct2VtuberBrief)(this)).Status != EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit)
				{
					goto __obf_state_360_4;
				}
				goto IL_02e4;
			__obf_state_360_12:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_360_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2VtuberBrief)(this)).VtuberIpId));
				goto IL_0090;
			__obf_state_360_9:
				if (((ZoneAct2VtuberBrief)(this)).ChessBoardId != 0)
				{
					goto __obf_state_360_19;
				}
				goto IL_028e;
			__obf_state_360_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2VtuberBrief)(this)).PassCnt));
				goto IL_00e0;
			__obf_state_360_1:
				if (((ZoneAct2VtuberBrief)(this)).LastUsedGloryTeamId != 0)
				{
					goto __obf_state_360_14;
				}
				goto IL_01b5;
			__obf_state_360_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((ZoneAct2VtuberBrief)(this)).Status));
					goto IL_02e4;
				}
			IL_00e0:
				goto __obf_state_360_15;
			IL_02e4:
				goto __obf_state_360_17;
			IL_0090:
				goto __obf_state_360_13;
			IL_016b:
				goto __obf_state_360_9;
			IL_0299:
				goto __obf_state_360_1;
			IL_00eb:
				goto __obf_state_360_20;
			IL_02fa:
				goto __obf_state_360_21;
			IL_028e:
				goto __obf_state_360_2;
			IL_01b5:
				goto __obf_state_360_7;
			IL_010c:
				goto __obf_state_360_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 21;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 12:
					if (((ZoneAct2VtuberBrief)(this)).PassCnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_039e;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneAct2VtuberBrief)(this)).ChessBoardId));
					goto IL_02cd;
				case 3:
					if (((ZoneAct2VtuberBrief)(this)).LastUsedGlorySlotId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0069;
				case 13:
					if (((ZoneAct2VtuberBrief)(this)).LastUsedGloryTeamId != 0)
					{
						num = 19;
						continue;
					}
					goto IL_00d0;
				case 16:
					num2 += ((RepeatedField<ZoneAct2VtuberEntryInfo>)(entryList_)).CalculateSize((FieldCodec<ZoneAct2VtuberEntryInfo>)(_repeated_entryList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 18:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct2VtuberBrief)(this)).VtuberIpId));
					goto IL_0320;
				case 19:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneAct2VtuberBrief)(this)).LastUsedGloryTeamId))));
					goto IL_00d0;
				case 9:
					if (((ZoneAct2VtuberBrief)(this)).ChessBoardId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_02cd;
				case 8:
					if (((ZoneAct2VtuberBrief)(this)).RedPoint)
					{
						num = 5;
						continue;
					}
					goto IL_01a2;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct2VtuberBrief)(this)).GloryMemory));
					goto IL_02d8;
				case 7:
					if (((ZoneAct2VtuberBrief)(this)).TrashTalk.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0127;
				case 20:
					if (((ZoneAct2VtuberBrief)(this)).Status != EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit)
					{
						num = 11;
						continue;
					}
					goto IL_02e3;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAct2VtuberBrief)(this)).PassCnt))));
					goto IL_039e;
				case 5:
					num2 += 2;
					goto IL_01a2;
				case 15:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((ZoneAct2VtuberBrief)(this)).TrashTalk))));
					goto IL_0127;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneAct2VtuberBrief)(this)).VtuberIpId != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0320;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneAct2VtuberBrief)(this)).LastUsedGlorySlotId))));
					goto IL_0069;
				case 4:
					if (((ZoneAct2VtuberBrief)(this)).LevelName.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0287;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneAct2VtuberBrief)(this)).LevelName));
					goto IL_0287;
				case 17:
					if (gloryMemory_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_02d8;
				case 11:
					{
						num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((ZoneAct2VtuberBrief)(this)).Status));
						goto IL_02e3;
					}
					IL_00d0:
					num = 3;
					continue;
					IL_0287:
					num = 7;
					continue;
					IL_039e:
					num = 8;
					continue;
					IL_02e3:
					num = 4;
					continue;
					IL_0069:
					num = 12;
					continue;
					IL_0127:
					num = 9;
					continue;
					IL_02d8:
					num = 13;
					continue;
					IL_01a2:
					num = 16;
					continue;
					IL_02cd:
					num = 17;
					continue;
					IL_0320:
					num = 20;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct2VtuberBrief other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_361_default;
			__obf_state_361_15:
				if (((ZoneAct2VtuberBrief)(other)).RedPoint)
				{
					goto __obf_state_361_5;
				}
				goto IL_00bf;
			__obf_state_361_11:
				((ZoneAct2VtuberBrief)(this)).GloryMemory = (CVtuberGloryMemory)(new CVtuberGloryMemory());
				goto IL_02a3;
			__obf_state_361_2:
				if (((ZoneAct2VtuberBrief)(other)).LevelName.Length != 0)
				{
					goto __obf_state_361_20;
				}
				goto IL_019f;
			__obf_state_361_22:
				if (other.gloryMemory_ != null)
				{
					goto __obf_state_361_1;
				}
				goto IL_0234;
			__obf_state_361_21:
				if (((ZoneAct2VtuberBrief)(other)).Status != EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit)
				{
					goto __obf_state_361_3;
				}
				goto IL_0194;
			__obf_state_361_default:
				if (((ZoneAct2VtuberBrief)(other)).VtuberIpId != 0)
				{
					goto __obf_state_361_4;
				}
				goto IL_01b5;
			__obf_state_361_20:
				((ZoneAct2VtuberBrief)(this)).LevelName = (string)(((ZoneAct2VtuberBrief)(other)).LevelName);
				goto IL_019f;
			__obf_state_361_12:
				((ZoneAct2VtuberBrief)(this)).PassCnt = (((ZoneAct2VtuberBrief)(other)).PassCnt);
				goto IL_02df;
			__obf_state_361_8:
				if (((ZoneAct2VtuberBrief)(other)).PassCnt != 0)
				{
					goto __obf_state_361_12;
				}
				goto IL_02df;
			__obf_state_361_18:
				if (((ZoneAct2VtuberBrief)(other)).LastUsedGlorySlotId != 0)
				{
					goto __obf_state_361_19;
				}
				goto IL_02d4;
			__obf_state_361_4:
				((ZoneAct2VtuberBrief)(this)).VtuberIpId = (((ZoneAct2VtuberBrief)(other)).VtuberIpId);
				goto IL_01b5;
			__obf_state_361_3:
				((ZoneAct2VtuberBrief)(this)).Status = (EnumAct2VtuberStatus)((int)((ZoneAct2VtuberBrief)(other)).Status);
				goto IL_0194;
			__obf_state_361_0:
				((ZoneAct2VtuberBrief)(this)).ChessBoardId = (((ZoneAct2VtuberBrief)(other)).ChessBoardId);
				goto IL_015f;
			__obf_state_361_7:
				if (((ZoneAct2VtuberBrief)(other)).LastUsedGloryTeamId != 0)
				{
					goto __obf_state_361_14;
				}
				goto IL_0325;
			__obf_state_361_14:
				((ZoneAct2VtuberBrief)(this)).LastUsedGloryTeamId = (((ZoneAct2VtuberBrief)(other)).LastUsedGloryTeamId);
				goto IL_0325;
			__obf_state_361_16:
				((ZoneAct2VtuberBrief)(this)).TrashTalk = (string)(((ZoneAct2VtuberBrief)(other)).TrashTalk);
				goto IL_01cb;
			__obf_state_361_19:
				((ZoneAct2VtuberBrief)(this)).LastUsedGlorySlotId = (((ZoneAct2VtuberBrief)(other)).LastUsedGlorySlotId);
				goto IL_02d4;
			__obf_state_361_5:
				((ZoneAct2VtuberBrief)(this)).RedPoint = ((((ZoneAct2VtuberBrief)(other)).RedPoint ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00bf;
			__obf_state_361_9:
				((CVtuberGloryMemory)(((ZoneAct2VtuberBrief)(this)).GloryMemory)).MergeFrom((CVtuberGloryMemory)(((ZoneAct2VtuberBrief)(other)).GloryMemory));
				goto IL_0234;
			__obf_state_361_1:
				if (gloryMemory_ == null)
				{
					goto __obf_state_361_11;
				}
				goto IL_02a3;
			__obf_state_361_6:
				if (((ZoneAct2VtuberBrief)(other)).ChessBoardId != 0)
				{
					goto __obf_state_361_0;
				}
				goto IL_015f;
			__obf_state_361_10:
				if (((ZoneAct2VtuberBrief)(other)).TrashTalk.Length != 0)
				{
					goto __obf_state_361_16;
				}
				goto IL_01cb;
			__obf_state_361_13:
				{
					((RepeatedField<ZoneAct2VtuberEntryInfo>)(entryList_)).Add((IEnumerable<ZoneAct2VtuberEntryInfo>)(other.entryList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0234:
				goto __obf_state_361_7;
			IL_01cb:
				goto __obf_state_361_6;
			IL_0325:
				goto __obf_state_361_18;
			IL_015f:
				goto __obf_state_361_22;
			IL_00bf:
				goto __obf_state_361_13;
			IL_02d4:
				goto __obf_state_361_8;
			IL_019f:
				goto __obf_state_361_10;
			IL_02df:
				goto __obf_state_361_15;
			IL_01b5:
				goto __obf_state_361_21;
			IL_02a3:
				goto __obf_state_361_9;
			IL_0194:
				goto __obf_state_361_2;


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
				int num = 26;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 > (uint)(40)) ? 19 : 4);
						continue;
					case 13:
						((ZoneAct2VtuberBrief)(this)).LevelName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 20:
						if (num2 != (uint)16)
						{
							goto IL_0160;
						}
						num = 18;
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct2VtuberBrief)(this)).GloryMemory));
						break;
					case 7:
						((ZoneAct2VtuberBrief)(this)).LastUsedGlorySlotId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((ZoneAct2VtuberBrief)(this)).LastUsedGloryTeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((ZoneAct2VtuberBrief)(this)).Status = (EnumAct2VtuberStatus)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 25:
						((ZoneAct2VtuberBrief)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 != (uint)(50)) ? 28 : 1);
						continue;
					case 23:
						num = ((num2 == (uint)8) ? 25 : 20);
						continue;
					case 17:
						num = ((num2 == (uint)80) ? 16 : 5);
						continue;
					case 2:
						if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 24;
							continue;
						}
						goto IL_0160;
					case 15:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 22 : 13);
						continue;
					case 19:
						num = ((num2 <= (uint)64) ? 14 : 27);
						continue;
					case 3:
						((RepeatedField<ZoneAct2VtuberEntryInfo>)(entryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneAct2VtuberEntryInfo>)(_repeated_entryList_codec));
						break;
					case 28:
						num = ((num2 != (uint)56) ? 8 : 10);
						continue;
					case 26:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 <= (uint)16) ? 23 : 15);
						continue;
					case 6:
						((ZoneAct2VtuberBrief)(this)).GloryMemory = (CVtuberGloryMemory)(new CVtuberGloryMemory());
						goto IL_030e;
					case 16:
						((ZoneAct2VtuberBrief)(this)).RedPoint = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 22:
						num = ((num2 == (uint)34) ? 21 : 2);
						continue;
					case 1:
						if (gloryMemory_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_030e;
					case 11:
						((ZoneAct2VtuberBrief)(this)).PassCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((ZoneAct2VtuberBrief)(this)).ChessBoardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 != (uint)64)
						{
							goto IL_0160;
						}
						num = 7;
						continue;
					case 27:
						num = ((num2 != (uint)72) ? 17 : 11);
						continue;
					case 21:
						((ZoneAct2VtuberBrief)(this)).TrashTalk = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						{
							if (num2 == (uint)ExprUtility.Add((-1325544667), (1325544845)))
							{
								num = 3;
								continue;
							}
							goto IL_0160;
						}
						IL_030e:
						num = 0;
						continue;
						IL_0160:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}

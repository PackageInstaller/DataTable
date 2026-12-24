namespace Vcm.Protocol
{
	public sealed class ZoneFightPveGameBeginNotify : IMessage<ZoneFightPveGameBeginNotify>, IMessage, IEquatable<ZoneFightPveGameBeginNotify>, IDeepCloneable<ZoneFightPveGameBeginNotify>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPveGameBeginNotify> _parser = new MessageParser<ZoneFightPveGameBeginNotify>(() => new ZoneFightPveGameBeginNotify());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int SettingFieldNumber = 2;

		private PvpGameSetting setting_;

		public const int MonsterPackFieldNumber = 3;

		private ClientMonsterPack monsterPack_;

		public const int PlayersFieldNumber = 4;

		private static readonly FieldCodec<FightPlayer> _repeated_players_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<FightPlayer>)(FightPlayer.Parser));

		private readonly RepeatedField<FightPlayer> players_;

		public const int ReserveFieldNumber = 5;

		private ByteString reserve_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveGameBeginNotify> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveGameBeginNotify.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PvpGameSetting Setting
		{
			get
			{
				return setting_;
			}
			set
			{
				setting_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientMonsterPack MonsterPack
		{
			get
			{
				return monsterPack_;
			}
			set
			{
				monsterPack_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<FightPlayer> Players => players_;

		[DebuggerNonUserCode]
		public ByteString Reserve
		{
			get
			{
				return reserve_;
			}
			set
			{
				reserve_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveGameBeginNotify()
		{
			players_ = new RepeatedField<FightPlayer>();
			reserve_ = ByteString.Empty;
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneFightPveGameBeginNotify(ZoneFightPveGameBeginNotify other)
		{
			int num = 4;
			ZoneFightPveGameBeginNotify zoneFightPveGameBeginNotify9 = default;
			ZoneFightPveGameBeginNotify zoneFightPveGameBeginNotify6 = default;
			object obj4 = default;
			ZoneFightPveGameBeginNotify zoneFightPveGameBeginNotify3 = default;
			ZoneFightPveGameBeginNotify zoneFightPveGameBeginNotify8 = default;
			object obj6 = default;
			ZoneFightPveGameBeginNotify zoneFightPveGameBeginNotify4 = default;
			ZoneFightPveGameBeginNotify zoneFightPveGameBeginNotify = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveGameBeginNotify zoneFightPveGameBeginNotify5;
				object obj3;
				ZoneFightPveGameBeginNotify zoneFightPveGameBeginNotify7;
				object obj5;
				ZoneFightPveGameBeginNotify zoneFightPveGameBeginNotify2;
				object obj2;
				switch (num)
				{
				case 9:
					zoneFightPveGameBeginNotify5 = zoneFightPveGameBeginNotify9;
					obj3 = ((ClientMonsterPack)(other.monsterPack_)).Clone();
					goto IL_013e;
				case 1:
					zoneFightPveGameBeginNotify6.retInfo_ = (RetInfo)obj4;
					if (other.setting_ == null)
					{
						zoneFightPveGameBeginNotify3 = this;
						num = 6;
					}
					else
					{
						zoneFightPveGameBeginNotify3 = this;
						num = 8;
					}
					break;
				case 0:
					zoneFightPveGameBeginNotify8.setting_ = (PvpGameSetting)obj6;
					if (other.monsterPack_ == null)
					{
						zoneFightPveGameBeginNotify9 = this;
						num = 3;
					}
					else
					{
						zoneFightPveGameBeginNotify9 = this;
						num = 9;
					}
					break;
				case 2:
					zoneFightPveGameBeginNotify7 = zoneFightPveGameBeginNotify4;
					obj5 = null;
					goto IL_00ee;
				case 3:
					zoneFightPveGameBeginNotify5 = zoneFightPveGameBeginNotify9;
					obj3 = null;
					goto IL_013e;
				case 8:
					zoneFightPveGameBeginNotify2 = zoneFightPveGameBeginNotify3;
					obj2 = ((PvpGameSetting)(other.setting_)).Clone();
					goto IL_0115;
				case 5:
					zoneFightPveGameBeginNotify7 = zoneFightPveGameBeginNotify4;
					obj5 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00ee;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPveGameBeginNotify4 = this;
						num = 2;
					}
					else
					{
						zoneFightPveGameBeginNotify4 = this;
						num = 5;
					}
					break;
				case 6:
					zoneFightPveGameBeginNotify2 = zoneFightPveGameBeginNotify3;
					obj2 = null;
					goto IL_0115;
				case 7:
					{
						zoneFightPveGameBeginNotify.monsterPack_ = (ClientMonsterPack)obj;
						players_ = ((RepeatedField<FightPlayer>)(other.players_)).Clone();
						reserve_ = other.reserve_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_013e:
					obj = obj3;
					zoneFightPveGameBeginNotify = zoneFightPveGameBeginNotify5;
					num = 7;
					break;
					IL_0115:
					obj6 = obj2;
					zoneFightPveGameBeginNotify8 = zoneFightPveGameBeginNotify2;
					num = 0;
					break;
					IL_00ee:
					obj4 = obj5;
					zoneFightPveGameBeginNotify6 = zoneFightPveGameBeginNotify7;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveGameBeginNotify Clone()
		{
			return new ZoneFightPveGameBeginNotify(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveGameBeginNotify)(this)).Equals((ZoneFightPveGameBeginNotify)(other as ZoneFightPveGameBeginNotify));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveGameBeginNotify other)
		{
			int num = ((other != null) ? 10 : 3);
			while (true)
			{
				switch (num)
				{
				case 12:
					return (byte)(0) != 0;
				case 7:
					num = ((ByteString)(((ZoneFightPveGameBeginNotify)(this)).Reserve) != (ByteString)(((ZoneFightPveGameBeginNotify)(other)).Reserve) ? 4 : 13);
					break;
				case 10:
					num = ((other == this) ? 8 : 11);
					break;
				case 1:
					return (byte)(0) != 0;
				case 11:
					num = ((!object.Equals(((ZoneFightPveGameBeginNotify)(this)).RetInfo, ((ZoneFightPveGameBeginNotify)(other)).RetInfo)) ? 9 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<FightPlayer>)(players_)).Equals((RepeatedField<FightPlayer>)(other.players_)) ? 7 : 12);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneFightPveGameBeginNotify)(this)).Setting, ((ZoneFightPveGameBeginNotify)(other)).Setting) ? 5 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((ZoneFightPveGameBeginNotify)(this)).MonsterPack, ((ZoneFightPveGameBeginNotify)(other)).MonsterPack) ? 0 : 6);
					break;
				case 8:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 13:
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
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPveGameBeginNotify)(this)).Reserve.GetHashCode()));
					goto IL_0036;
				case 6:
					if (setting_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_00cd;
				case 4:
					if (monsterPack_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0120;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPveGameBeginNotify)(this)).RetInfo.GetHashCode()));
					goto IL_0120;
				case 3:
					num2 ^= players_.GetHashCode();
					if (((ByteString)(((ZoneFightPveGameBeginNotify)(this)).Reserve)).Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0036;
				case 0:
					num2 ^= ((ZoneFightPveGameBeginNotify)(this)).MonsterPack.GetHashCode();
					goto IL_0046;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					{
						num2 ^= ((ZoneFightPveGameBeginNotify)(this)).Setting.GetHashCode();
						goto IL_00cd;
					}
					IL_00cd:
					num = 4;
					continue;
					IL_0120:
					num = 6;
					continue;
					IL_0036:
					num = 7;
					continue;
					IL_0046:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((ZoneFightPveGameBeginNotify)(this)).Reserve));
					goto IL_0067;
				case 6:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveGameBeginNotify)(this)).Setting));
					goto IL_0148;
				case 8:
					((RepeatedField<FightPlayer>)(players_)).WriteTo(ref output, (FieldCodec<FightPlayer>)(_repeated_players_codec));
					if (((ByteString)(((ZoneFightPveGameBeginNotify)(this)).Reserve)).Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0067;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveGameBeginNotify)(this)).RetInfo));
					goto IL_016a;
				case 3:
					if (setting_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0148;
				case 1:
					if (monsterPack_ != null)
					{
						num = 9;
						continue;
					}
					break;
				default:
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_016a;
				case 9:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveGameBeginNotify)(this)).MonsterPack));
						break;
					}
					IL_0148:
					num = 1;
					continue;
					IL_0067:
					num = 6;
					continue;
					IL_016a:
					num = 3;
					continue;
				}
				num = 8;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveGameBeginNotify)(this)).RetInfo))));
					goto IL_0124;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<FightPlayer>)(players_)).CalculateSize((FieldCodec<FightPlayer>)(_repeated_players_codec))));
					if (((ByteString)(((ZoneFightPveGameBeginNotify)(this)).Reserve)).Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00d5;
				case 5:
					if (setting_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0039;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveGameBeginNotify)(this)).MonsterPack));
					goto IL_0061;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (monsterPack_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0061;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeBytesSize((ByteString)(((ZoneFightPveGameBeginNotify)(this)).Reserve));
					goto IL_00d5;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0124;
				case 4:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveGameBeginNotify)(this)).Setting))));
						goto IL_0039;
					}
					IL_00d5:
					num = 0;
					continue;
					IL_0061:
					num = 2;
					continue;
					IL_0124:
					num = 5;
					continue;
					IL_0039:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveGameBeginNotify other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1025_default;
			__obf_state_1025_5:
				if (other.monsterPack_ != null)
				{
					goto __obf_state_1025_2;
				}
				goto IL_00a1;
			__obf_state_1025_11:
				if (other.setting_ != null)
				{
					goto __obf_state_1025_1;
				}
				goto IL_0187;
			__obf_state_1025_2:
				if (monsterPack_ == null)
				{
					goto __obf_state_1025_10;
				}
				goto IL_0144;
			__obf_state_1025_1:
				if (setting_ == null)
				{
					goto __obf_state_1025_4;
				}
				goto IL_01b3;
			__obf_state_1025_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1025_0;
				}
				goto IL_0192;
			__obf_state_1025_0:
				if (retInfo_ == null)
				{
					goto __obf_state_1025_6;
				}
				goto IL_00cd;
			__obf_state_1025_12:
				((PvpGameSetting)(((ZoneFightPveGameBeginNotify)(this)).Setting)).MergeFrom((PvpGameSetting)(((ZoneFightPveGameBeginNotify)(other)).Setting));
				goto IL_0187;
			__obf_state_1025_7:
				((RepeatedField<FightPlayer>)(players_)).Add((IEnumerable<FightPlayer>)(other.players_));
				if (((ByteString)(((ZoneFightPveGameBeginNotify)(other)).Reserve)).Length != 0)
				{
					goto __obf_state_1025_13;
				}
				goto IL_004f;
			__obf_state_1025_8:
				((RetInfo)(((ZoneFightPveGameBeginNotify)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPveGameBeginNotify)(other)).RetInfo));
				goto IL_0192;
			__obf_state_1025_4:
				((ZoneFightPveGameBeginNotify)(this)).Setting = (PvpGameSetting)(new PvpGameSetting());
				goto IL_01b3;
			__obf_state_1025_6:
				((ZoneFightPveGameBeginNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00cd;
			__obf_state_1025_10:
				((ZoneFightPveGameBeginNotify)(this)).MonsterPack = (ClientMonsterPack)(new ClientMonsterPack());
				goto IL_0144;
			__obf_state_1025_13:
				((ZoneFightPveGameBeginNotify)(this)).Reserve = (ByteString)(((ZoneFightPveGameBeginNotify)(other)).Reserve);
				goto IL_004f;
			__obf_state_1025_14:
				((ClientMonsterPack)(((ZoneFightPveGameBeginNotify)(this)).MonsterPack)).MergeFrom((ClientMonsterPack)(((ZoneFightPveGameBeginNotify)(other)).MonsterPack));
				goto IL_00a1;
			__obf_state_1025_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0144:
				goto __obf_state_1025_14;
			IL_004f:
				goto __obf_state_1025_9;
			IL_00cd:
				goto __obf_state_1025_8;
			IL_00a1:
				goto __obf_state_1025_7;
			IL_0192:
				goto __obf_state_1025_11;
			IL_0187:
				goto __obf_state_1025_5;
			IL_01b3:
				goto __obf_state_1025_12;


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
					case 8:
						((ZoneFightPveGameBeginNotify)(this)).Reserve = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveGameBeginNotify)(this)).MonsterPack));
						break;
					case 1:
						((ZoneFightPveGameBeginNotify)(this)).MonsterPack = (ClientMonsterPack)(new ClientMonsterPack());
						goto IL_029f;
					case 5:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_01a3;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveGameBeginNotify)(this)).RetInfo));
						break;
					default:
						num = ((num2 > (uint)18) ? 17 : 15);
						continue;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveGameBeginNotify)(this)).Setting));
						break;
					case 15:
						num = ((num2 != (uint)(10)) ? 6 : 5);
						continue;
					case 13:
						if (setting_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_0062;
					case 10:
						if (num2 != (uint)(42))
						{
							goto IL_0198;
						}
						num = 8;
						continue;
					case 6:
						if (num2 != (uint)18)
						{
							goto IL_0198;
						}
						num = 13;
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 9:
						((RepeatedField<FightPlayer>)(players_)).AddEntriesFrom(ref input, (FieldCodec<FightPlayer>)(_repeated_players_codec));
						break;
					case 11:
						((ZoneFightPveGameBeginNotify)(this)).Setting = (PvpGameSetting)(new PvpGameSetting());
						goto IL_0062;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 18:
						num = ((num2 == (uint)34) ? 9 : 10);
						continue;
					case 4:
						((ZoneFightPveGameBeginNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01a3;
					case 17:
						num = ((num2 != (uint)(26)) ? 18 : 7);
						continue;
					case 7:
						{
							if (monsterPack_ == null)
							{
								num = 1;
								continue;
							}
							goto IL_029f;
						}
						IL_01a3:
						num = 0;
						continue;
						IL_029f:
						num = 12;
						continue;
						IL_0198:
						num = 16;
						continue;
						IL_0062:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}

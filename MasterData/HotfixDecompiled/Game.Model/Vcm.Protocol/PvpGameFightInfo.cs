namespace Vcm.Protocol
{
	public sealed class PvpGameFightInfo : IMessage<PvpGameFightInfo>, IMessage, IEquatable<PvpGameFightInfo>, IDeepCloneable<PvpGameFightInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PvpGameFightInfo> _parser = new MessageParser<PvpGameFightInfo>(() => new PvpGameFightInfo());

		private UnknownFieldSet _unknownFields;

		public const int PlayerSetFieldNumber = 1;

		private static readonly FieldCodec<FightPlayer> _repeated_playerSet_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<FightPlayer>)(FightPlayer.Parser));

		private readonly RepeatedField<FightPlayer> playerSet_;

		public const int SettingFieldNumber = 2;

		private PvpGameSetting setting_;

		[DebuggerNonUserCode]
		public static MessageParser<PvpGameFightInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[37];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PvpGameFightInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<FightPlayer> PlayerSet => playerSet_;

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
		public PvpGameFightInfo()
		{
			playerSet_ = new RepeatedField<FightPlayer>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public PvpGameFightInfo(PvpGameFightInfo other)
		{
			int num = 2;
			PvpGameFightInfo pvpGameFightInfo3 = default;
			PvpGameFightInfo pvpGameFightInfo = default;
			object obj = default;
			while (true)
			{
				PvpGameFightInfo pvpGameFightInfo2;
				object obj2;
				switch (num)
				{
				case 3:
					pvpGameFightInfo2 = pvpGameFightInfo3;
					obj2 = ((PvpGameSetting)(other.setting_)).Clone();
					goto IL_0076;
				case 1:
					pvpGameFightInfo2 = pvpGameFightInfo3;
					obj2 = null;
					goto IL_0076;
				case 0:
					{
						pvpGameFightInfo.setting_ = (PvpGameSetting)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0076:
					obj = obj2;
					pvpGameFightInfo = pvpGameFightInfo2;
					num = 0;
					continue;
				}
				this..ctor();
				playerSet_ = ((RepeatedField<FightPlayer>)(other.playerSet_)).Clone();
				if (other.setting_ == null)
				{
					pvpGameFightInfo3 = this;
					num = 1;
				}
				else
				{
					pvpGameFightInfo3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public PvpGameFightInfo Clone()
		{
			return new PvpGameFightInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PvpGameFightInfo)(this)).Equals((PvpGameFightInfo)(other as PvpGameFightInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PvpGameFightInfo other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other != this) ? 5 : 7);
					break;
				case 5:
					num = (((RepeatedField<FightPlayer>)(playerSet_)).Equals((RepeatedField<FightPlayer>)(other.playerSet_)) ? 4 : 1);
					break;
				case 4:
					num = (object.Equals(((PvpGameFightInfo)(this)).Setting, ((PvpGameFightInfo)(other)).Setting) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (playerSet_.GetHashCode()));
					if (setting_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_007d;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((PvpGameFightInfo)(this)).Setting.GetHashCode()));
						goto IL_007d;
					}
					IL_007d:
					num = 1;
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
						goto __obf_state_96_default;
			__obf_state_96_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_96_default:
				((RepeatedField<FightPlayer>)(playerSet_)).WriteTo(ref output, (FieldCodec<FightPlayer>)(_repeated_playerSet_codec));
				if (setting_ != null)
				{
					goto __obf_state_96_2;
				}
				goto IL_002e;
			__obf_state_96_0:
				if (_unknownFields != null)
				{
					goto __obf_state_96_1;
				}
				return;
			__obf_state_96_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PvpGameFightInfo)(this)).Setting));
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_96_0;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<FightPlayer>)(playerSet_)).CalculateSize((FieldCodec<FightPlayer>)(_repeated_playerSet_codec))));
					if (setting_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0066;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((PvpGameFightInfo)(this)).Setting));
					goto IL_0066;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0066:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PvpGameFightInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_97_default;
			__obf_state_97_0:
				((PvpGameSetting)(((PvpGameFightInfo)(this)).Setting)).MergeFrom((PvpGameSetting)(((PvpGameFightInfo)(other)).Setting));
				goto IL_0080;
			__obf_state_97_1:
				if (setting_ == null)
				{
					goto __obf_state_97_4;
				}
				goto IL_0031;
			__obf_state_97_4:
				((PvpGameFightInfo)(this)).Setting = (PvpGameSetting)(new PvpGameSetting());
				goto IL_0031;
			__obf_state_97_default:
				((RepeatedField<FightPlayer>)(playerSet_)).Add((IEnumerable<FightPlayer>)(other.playerSet_));
				if (other.setting_ != null)
				{
					goto __obf_state_97_1;
				}
				goto IL_0080;
			__obf_state_97_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_97_2;
			IL_0031:
				goto __obf_state_97_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						((PvpGameFightInfo)(this)).Setting = (PvpGameSetting)(new PvpGameSetting());
						goto IL_00ee;
					case 5:
						((RepeatedField<FightPlayer>)(playerSet_)).AddEntriesFrom(ref input, (FieldCodec<FightPlayer>)(_repeated_playerSet_codec));
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PvpGameFightInfo)(this)).Setting));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 4 : 5);
						continue;
					case 4:
						num = ((num2 == (uint)18) ? 1 : 6);
						continue;
					case 1:
						{
							if (setting_ == null)
							{
								num = 2;
								continue;
							}
							goto IL_00ee;
						}
						IL_00ee:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}

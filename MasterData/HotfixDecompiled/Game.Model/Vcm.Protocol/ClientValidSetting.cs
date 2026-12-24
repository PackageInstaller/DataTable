namespace Vcm.Protocol
{
	public sealed class ClientValidSetting : IMessage<ClientValidSetting>, IMessage, IEquatable<ClientValidSetting>, IDeepCloneable<ClientValidSetting>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ClientValidSetting> _parser = new MessageParser<ClientValidSetting>(() => new ClientValidSetting());

		private UnknownFieldSet _unknownFields;

		public const int GameIdFieldNumber = 1;

		private uint gameId_;

		public const int GameStartTimeFieldNumber = 2;

		private long gameStartTime_;

		public const int CurRoundFieldNumber = 3;

		private int curRound_;

		public const int RandSeedFieldNumber = 4;

		private int randSeed_;

		public const int VerifyFrameDataNodeIdFieldNumber = 5;

		private ulong verifyFrameDataNodeId_;

		public const int ClientVersionFieldNumber = 6;

		private ulong clientVersion_;

		public const int GameFileNameFieldNumber = 8;

		private string gameFileName_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ClientValidSetting> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientValidSetting.Descriptor;

		[DebuggerNonUserCode]
		public uint GameId
		{
			get
			{
				return gameId_;
			}
			set
			{
				gameId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long GameStartTime
		{
			get
			{
				return gameStartTime_;
			}
			set
			{
				gameStartTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurRound
		{
			get
			{
				return curRound_;
			}
			set
			{
				curRound_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RandSeed
		{
			get
			{
				return randSeed_;
			}
			set
			{
				randSeed_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong VerifyFrameDataNodeId
		{
			get
			{
				return verifyFrameDataNodeId_;
			}
			set
			{
				verifyFrameDataNodeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong ClientVersion
		{
			get
			{
				return clientVersion_;
			}
			set
			{
				clientVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string GameFileName
		{
			get
			{
				return gameFileName_;
			}
			set
			{
				gameFileName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ClientValidSetting()
		{
		}

		[DebuggerNonUserCode]
		public ClientValidSetting(ClientValidSetting other)
			: this()
		{
			gameId_ = other.gameId_;
			gameStartTime_ = other.gameStartTime_;
			curRound_ = other.curRound_;
			randSeed_ = other.randSeed_;
			verifyFrameDataNodeId_ = other.verifyFrameDataNodeId_;
			clientVersion_ = other.clientVersion_;
			gameFileName_ = other.gameFileName_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ClientValidSetting Clone()
		{
			return new ClientValidSetting(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientValidSetting)(this)).Equals((ClientValidSetting)(other as ClientValidSetting));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientValidSetting other)
		{
			int num = ((other == null) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				case 15:
					return (byte)(0) != 0;
				case 12:
					num = ((((ClientValidSetting)(this)).GameStartTime == ((ClientValidSetting)(other)).GameStartTime) ? 1 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 16:
					num = ((((ClientValidSetting)(this)).ClientVersion != ((ClientValidSetting)(other)).ClientVersion) ? 9 : 3);
					break;
				case 2:
					num = ((other != this) ? 14 : 8);
					break;
				case 1:
					num = ((((ClientValidSetting)(this)).CurRound != ((ClientValidSetting)(other)).CurRound) ? 7 : 5);
					break;
				case 14:
					num = ((((ClientValidSetting)(this)).GameId == ((ClientValidSetting)(other)).GameId) ? 12 : 15);
					break;
				case 3:
					num = ((((ClientValidSetting)(this)).GameFileName != ((ClientValidSetting)(other)).GameFileName) ? 0 : 11);
					break;
				case 5:
					num = ((((ClientValidSetting)(this)).RandSeed == ((ClientValidSetting)(other)).RandSeed) ? 17 : 13);
					break;
				case 17:
					num = ((((ClientValidSetting)(this)).VerifyFrameDataNodeId == ((ClientValidSetting)(other)).VerifyFrameDataNodeId) ? 16 : 10);
					break;
				case 10:
					return (byte)(0) != 0;
				case 8:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((ClientValidSetting)(this)).GameStartTime != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_0090;
				case 14:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 4:
					num2 ^= ((ClientValidSetting)(this)).GameFileName.GetHashCode();
					goto IL_0072;
				case 8:
					if (((ClientValidSetting)(this)).ClientVersion != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_023e;
				case 11:
					num2 ^= ((ClientValidSetting)(this)).CurRound.GetHashCode();
					goto IL_0220;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ClientValidSetting)(this)).VerifyFrameDataNodeId.GetHashCode()));
					goto IL_00bd;
				case 7:
					if (((ClientValidSetting)(this)).VerifyFrameDataNodeId != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_00bd;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((ClientValidSetting)(this)).GameId.GetHashCode();
					goto IL_012d;
				case 10:
					if (((ClientValidSetting)(this)).CurRound != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0220;
				case 12:
					if (((ClientValidSetting)(this)).GameFileName.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0072;
				case 1:
					num2 ^= ((ClientValidSetting)(this)).RandSeed.GetHashCode();
					goto IL_026f;
				default:
					num2 = 1;
					if (((ClientValidSetting)(this)).GameId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_012d;
				case 5:
					num2 ^= ((ClientValidSetting)(this)).GameStartTime.GetHashCode();
					goto IL_0090;
				case 2:
					if (((ClientValidSetting)(this)).RandSeed != 0)
					{
						num = 1;
						continue;
					}
					goto IL_026f;
				case 3:
					{
						num2 ^= ((ClientValidSetting)(this)).ClientVersion.GetHashCode();
						goto IL_023e;
					}
					IL_023e:
					num = 12;
					continue;
					IL_026f:
					num = 7;
					continue;
					IL_0072:
					num = 14;
					continue;
					IL_012d:
					num = 9;
					continue;
					IL_0090:
					num = 10;
					continue;
					IL_00bd:
					num = 8;
					continue;
					IL_0220:
					num = 2;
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
						goto __obf_state_11_default;
			__obf_state_11_3:
				if (((ClientValidSetting)(this)).GameFileName.Length != 0)
				{
					goto __obf_state_11_12;
				}
				goto IL_02ac;
			__obf_state_11_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidSetting)(this)).RandSeed));
				goto IL_02cc;
			__obf_state_11_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidSetting)(this)).CurRound));
				goto IL_009e;
			__obf_state_11_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ClientValidSetting)(this)).ClientVersion));
				goto IL_01f8;
			__obf_state_11_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ClientValidSetting)(this)).GameFileName));
				goto IL_02ac;
			__obf_state_11_7:
				if (((ClientValidSetting)(this)).CurRound != 0)
				{
					goto __obf_state_11_5;
				}
				goto IL_009e;
			__obf_state_11_default:
				if (((ClientValidSetting)(this)).GameId != 0)
				{
					goto __obf_state_11_14;
				}
				goto IL_00a9;
			__obf_state_11_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((ClientValidSetting)(this)).GameId));
				goto IL_00a9;
			__obf_state_11_6:
				if (((ClientValidSetting)(this)).RandSeed != 0)
				{
					goto __obf_state_11_1;
				}
				goto IL_02cc;
			__obf_state_11_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ClientValidSetting)(this)).VerifyFrameDataNodeId));
				goto IL_015d;
			__obf_state_11_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ClientValidSetting)(this)).GameStartTime));
				goto IL_018f;
			__obf_state_11_8:
				if (((ClientValidSetting)(this)).ClientVersion != 0L)
				{
					goto __obf_state_11_10;
				}
				goto IL_01f8;
			__obf_state_11_4:
				if (((ClientValidSetting)(this)).GameStartTime != 0L)
				{
					goto __obf_state_11_13;
				}
				goto IL_018f;
			__obf_state_11_11:
				if (_unknownFields != null)
				{
					goto __obf_state_11_2;
				}
				return;
			__obf_state_11_9:
				if (((ClientValidSetting)(this)).VerifyFrameDataNodeId != 0L)
				{
					goto __obf_state_11_0;
				}
				goto IL_015d;
			__obf_state_11_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_01f8:
				goto __obf_state_11_3;
			IL_009e:
				goto __obf_state_11_6;
			IL_018f:
				goto __obf_state_11_7;
			IL_015d:
				goto __obf_state_11_8;
			IL_02cc:
				goto __obf_state_11_9;
			IL_00a9:
				goto __obf_state_11_4;
			IL_02ac:
				goto __obf_state_11_11;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((ClientValidSetting)(this)).VerifyFrameDataNodeId != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_02d4;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeUInt64Size((((ClientValidSetting)(this)).VerifyFrameDataNodeId))))));
					goto IL_02d4;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ClientValidSetting)(this)).RandSeed))))));
					goto IL_00ac;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ClientValidSetting)(this)).CurRound))));
					goto IL_010e;
				case 8:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((ClientValidSetting)(this)).GameStartTime));
					goto IL_0124;
				case 6:
					if (((ClientValidSetting)(this)).ClientVersion != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_0174;
				case 9:
					if (((ClientValidSetting)(this)).RandSeed != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ac;
				case 0:
					if (((ClientValidSetting)(this)).GameStartTime != 0L)
					{
						num = 10;
						continue;
					}
					goto IL_0124;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ClientValidSetting)(this)).GameFileName));
					goto IL_01ca;
				case 15:
					if (((ClientValidSetting)(this)).GameFileName.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01ca;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((ClientValidSetting)(this)).CurRound != 0)
					{
						num = 11;
						continue;
					}
					goto IL_010e;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((ClientValidSetting)(this)).GameId));
					goto IL_0308;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ClientValidSetting)(this)).GameId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0308;
				case 13:
					{
						num2 += (1) + CodedOutputStream.ComputeUInt64Size((((ClientValidSetting)(this)).ClientVersion));
						goto IL_0174;
					}
					IL_0308:
					num = 0;
					continue;
					IL_010e:
					num = 9;
					continue;
					IL_01ca:
					num = 8;
					continue;
					IL_00ac:
					num = 4;
					continue;
					IL_0174:
					num = 15;
					continue;
					IL_0124:
					num = 2;
					continue;
					IL_02d4:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientValidSetting other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_12_default;
			__obf_state_12_13:
				((ClientValidSetting)(this)).GameId = (((ClientValidSetting)(other)).GameId);
				goto IL_00dd;
			__obf_state_12_default:
				if (((ClientValidSetting)(other)).GameId != 0)
				{
					goto __obf_state_12_13;
				}
				goto IL_00dd;
			__obf_state_12_6:
				((ClientValidSetting)(this)).ClientVersion = (((ClientValidSetting)(other)).ClientVersion);
				goto IL_01c1;
			__obf_state_12_11:
				if (((ClientValidSetting)(other)).VerifyFrameDataNodeId != 0L)
				{
					goto __obf_state_12_0;
				}
				goto IL_0229;
			__obf_state_12_8:
				((ClientValidSetting)(this)).GameFileName = (string)(((ClientValidSetting)(other)).GameFileName);
				goto IL_012b;
			__obf_state_12_10:
				if (((ClientValidSetting)(other)).ClientVersion != 0L)
				{
					goto __obf_state_12_6;
				}
				goto IL_01c1;
			__obf_state_12_0:
				((ClientValidSetting)(this)).VerifyFrameDataNodeId = (((ClientValidSetting)(other)).VerifyFrameDataNodeId);
				goto IL_0229;
			__obf_state_12_12:
				if (((ClientValidSetting)(other)).GameFileName.Length != 0)
				{
					goto __obf_state_12_8;
				}
				goto IL_012b;
			__obf_state_12_1:
				((ClientValidSetting)(this)).RandSeed = (((ClientValidSetting)(other)).RandSeed);
				goto IL_00a7;
			__obf_state_12_7:
				((ClientValidSetting)(this)).GameStartTime = (((ClientValidSetting)(other)).GameStartTime);
				goto IL_01a4;
			__obf_state_12_9:
				if (((ClientValidSetting)(other)).CurRound != 0)
				{
					goto __obf_state_12_5;
				}
				goto IL_01cc;
			__obf_state_12_14:
				if (((ClientValidSetting)(other)).GameStartTime != 0L)
				{
					goto __obf_state_12_7;
				}
				goto IL_01a4;
			__obf_state_12_5:
				((ClientValidSetting)(this)).CurRound = (((ClientValidSetting)(other)).CurRound);
				goto IL_01cc;
			__obf_state_12_4:
				if (((ClientValidSetting)(other)).RandSeed != 0)
				{
					goto __obf_state_12_1;
				}
				goto IL_00a7;
			__obf_state_12_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0229:
				goto __obf_state_12_10;
			IL_01c1:
				goto __obf_state_12_12;
			IL_01cc:
				goto __obf_state_12_4;
			IL_01a4:
				goto __obf_state_12_9;
			IL_00a7:
				goto __obf_state_12_11;
			IL_00dd:
				goto __obf_state_12_14;
			IL_012b:
				goto __obf_state_12_2;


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
					case 11:
						if (num2 != (uint)66)
						{
							goto IL_0258;
						}
						num = 13;
						continue;
					case 8:
						((ClientValidSetting)(this)).GameStartTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 1:
						num = ((num2 == (uint)16) ? 8 : 9);
						continue;
					case 7:
						if (num2 == (uint)(40))
						{
							num = 16;
							continue;
						}
						goto IL_0258;
					case 13:
						((ClientValidSetting)(this)).GameFileName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						((ClientValidSetting)(this)).GameId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 15:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 6 : 11);
						continue;
					case 14:
						num = ((num2 == (uint)8) ? 4 : 1);
						continue;
					case 5:
						((ClientValidSetting)(this)).RandSeed = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((ClientValidSetting)(this)).CurRound = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 10 : 14);
						continue;
					case 2:
						num = ((num2 == (uint)32) ? 5 : 7);
						continue;
					case 10:
						num = ((num2 <= (uint)ExprUtility.Add((878968331), (-878968291))) ? 2 : 15);
						continue;
					case 16:
						((ClientValidSetting)(this)).VerifyFrameDataNodeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 9:
						if (num2 == (uint)(24))
						{
							num = 17;
							continue;
						}
						goto IL_0258;
					case 6:
						{
							((ClientValidSetting)(this)).ClientVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
							break;
						}
						IL_0258:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}

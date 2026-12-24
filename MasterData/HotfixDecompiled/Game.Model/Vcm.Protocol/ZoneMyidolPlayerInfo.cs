namespace Vcm.Protocol
{
	public sealed class ZoneMyidolPlayerInfo : IMessage<ZoneMyidolPlayerInfo>, IMessage, IEquatable<ZoneMyidolPlayerInfo>, IDeepCloneable<ZoneMyidolPlayerInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMyidolPlayerInfo> _parser = new MessageParser<ZoneMyidolPlayerInfo>(() => new ZoneMyidolPlayerInfo());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int ExpFieldNumber = 2;

		private int exp_;

		public const int LetterExpFieldNumber = 3;

		private int letterExp_;

		public const int CurLevelExpFieldNumber = 4;

		private int curLevelExp_;

		public const int CurLevelMaxExpFieldNumber = 5;

		private int curLevelMaxExp_;

		public const int FollowListFieldNumber = 11;

		private static readonly FieldCodec<PlayerMyidolFollowInfo> _repeated_followList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PlayerMyidolFollowInfo>)(PlayerMyidolFollowInfo.Parser));

		private readonly RepeatedField<PlayerMyidolFollowInfo> followList_ = new RepeatedField<PlayerMyidolFollowInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolPlayerInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolPlayerInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Exp
		{
			get
			{
				return exp_;
			}
			set
			{
				exp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LetterExp
		{
			get
			{
				return letterExp_;
			}
			set
			{
				letterExp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurLevelExp
		{
			get
			{
				return curLevelExp_;
			}
			set
			{
				curLevelExp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurLevelMaxExp
		{
			get
			{
				return curLevelMaxExp_;
			}
			set
			{
				curLevelMaxExp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PlayerMyidolFollowInfo> FollowList => followList_;

		[DebuggerNonUserCode]
		public ZoneMyidolPlayerInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMyidolPlayerInfo(ZoneMyidolPlayerInfo other)
			: this()
		{
			level_ = other.level_;
			exp_ = other.exp_;
			letterExp_ = other.letterExp_;
			curLevelExp_ = other.curLevelExp_;
			curLevelMaxExp_ = other.curLevelMaxExp_;
			followList_ = ((RepeatedField<PlayerMyidolFollowInfo>)(other.followList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMyidolPlayerInfo Clone()
		{
			return new ZoneMyidolPlayerInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolPlayerInfo)(this)).Equals((ZoneMyidolPlayerInfo)(other as ZoneMyidolPlayerInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolPlayerInfo other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 15 : 13);
					break;
				case 0:
					return (byte)(0) != 0;
				case 13:
					num = ((((ZoneMyidolPlayerInfo)(this)).Level == ((ZoneMyidolPlayerInfo)(other)).Level) ? 6 : 0);
					break;
				case 15:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((((ZoneMyidolPlayerInfo)(this)).LetterExp == ((ZoneMyidolPlayerInfo)(other)).LetterExp) ? 8 : 14);
					break;
				case 11:
					num = (((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).Equals((RepeatedField<PlayerMyidolFollowInfo>)(other.followList_)) ? 12 : 1);
					break;
				case 14:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneMyidolPlayerInfo)(this)).CurLevelMaxExp != ((ZoneMyidolPlayerInfo)(other)).CurLevelMaxExp) ? 9 : 11);
					break;
				case 7:
					return (byte)(0) != 0;
				case 8:
					num = ((((ZoneMyidolPlayerInfo)(this)).CurLevelExp == ((ZoneMyidolPlayerInfo)(other)).CurLevelExp) ? 4 : 7);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneMyidolPlayerInfo)(this)).Exp == ((ZoneMyidolPlayerInfo)(other)).Exp) ? 3 : 10);
					break;
				case 10:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((ZoneMyidolPlayerInfo)(this)).CurLevelExp != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01b8;
				case 10:
					if (((ZoneMyidolPlayerInfo)(this)).LetterExp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0126;
				case 1:
					num2 ^= ((ZoneMyidolPlayerInfo)(this)).LetterExp.GetHashCode();
					goto IL_0126;
				case 11:
					if (((ZoneMyidolPlayerInfo)(this)).Exp != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0076;
				case 9:
					num2 = ExprUtility.Xor((num2), (followList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneMyidolPlayerInfo)(this)).Level != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0041;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneMyidolPlayerInfo)(this)).Exp.GetHashCode()));
					goto IL_0076;
				case 8:
					num2 ^= ((ZoneMyidolPlayerInfo)(this)).Level.GetHashCode();
					goto IL_0041;
				case 2:
					num2 ^= ((ZoneMyidolPlayerInfo)(this)).CurLevelMaxExp.GetHashCode();
					goto IL_01e4;
				case 5:
					if (((ZoneMyidolPlayerInfo)(this)).CurLevelMaxExp != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01e4;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneMyidolPlayerInfo)(this)).CurLevelExp.GetHashCode()));
						goto IL_01b8;
					}
					IL_01e4:
					num = 9;
					continue;
					IL_01b8:
					num = 5;
					continue;
					IL_0041:
					num = 11;
					continue;
					IL_0126:
					num = 3;
					continue;
					IL_0076:
					num = 10;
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
						goto __obf_state_998_default;
			__obf_state_998_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolPlayerInfo)(this)).CurLevelMaxExp));
				goto IL_00ab;
			__obf_state_998_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolPlayerInfo)(this)).CurLevelExp));
				goto IL_019b;
			__obf_state_998_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_998_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolPlayerInfo)(this)).Exp));
				goto IL_021d;
			__obf_state_998_default:
				if (((ZoneMyidolPlayerInfo)(this)).Level != 0)
				{
					goto __obf_state_998_1;
				}
				goto IL_0228;
			__obf_state_998_9:
				if (((ZoneMyidolPlayerInfo)(this)).LetterExp != 0)
				{
					goto __obf_state_998_8;
				}
				goto IL_0233;
			__obf_state_998_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolPlayerInfo)(this)).LetterExp));
				goto IL_0233;
			__obf_state_998_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolPlayerInfo)(this)).Level));
				goto IL_0228;
			__obf_state_998_0:
				if (((ZoneMyidolPlayerInfo)(this)).Exp != 0)
				{
					goto __obf_state_998_7;
				}
				goto IL_021d;
			__obf_state_998_10:
				if (((ZoneMyidolPlayerInfo)(this)).CurLevelMaxExp != 0)
				{
					goto __obf_state_998_2;
				}
				goto IL_00ab;
			__obf_state_998_11:
				if (((ZoneMyidolPlayerInfo)(this)).CurLevelExp != 0)
				{
					goto __obf_state_998_6;
				}
				goto IL_019b;
			__obf_state_998_5:
				{
					((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).WriteTo(ref output, (FieldCodec<PlayerMyidolFollowInfo>)(_repeated_followList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_998_4;
					}
					return;
				}
			IL_021d:
				goto __obf_state_998_9;
			IL_019b:
				goto __obf_state_998_10;
			IL_0233:
				goto __obf_state_998_11;
			IL_00ab:
				goto __obf_state_998_5;
			IL_0228:
				goto __obf_state_998_0;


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
				case 11:
					if (((ZoneMyidolPlayerInfo)(this)).CurLevelExp != 0)
					{
						num = 8;
						continue;
					}
					goto IL_023c;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).CalculateSize((FieldCodec<PlayerMyidolFollowInfo>)(_repeated_followList_codec))));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 9:
					if (((ZoneMyidolPlayerInfo)(this)).Exp != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01fd;
				case 2:
					if (((ZoneMyidolPlayerInfo)(this)).LetterExp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009f;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolPlayerInfo)(this)).Level));
					goto IL_0208;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolPlayerInfo)(this)).Exp))));
					goto IL_01fd;
				case 7:
					if (((ZoneMyidolPlayerInfo)(this)).CurLevelMaxExp != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e4;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolPlayerInfo)(this)).LetterExp));
					goto IL_009f;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolPlayerInfo)(this)).CurLevelExp));
					goto IL_023c;
				default:
					num2 = 0;
					if (((ZoneMyidolPlayerInfo)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0208;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolPlayerInfo)(this)).CurLevelMaxExp));
						goto IL_00e4;
					}
					IL_023c:
					num = 7;
					continue;
					IL_00e4:
					num = 4;
					continue;
					IL_0208:
					num = 9;
					continue;
					IL_009f:
					num = 11;
					continue;
					IL_01fd:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMyidolPlayerInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_999_default;
			__obf_state_999_1:
				((ZoneMyidolPlayerInfo)(this)).CurLevelMaxExp = (((ZoneMyidolPlayerInfo)(other)).CurLevelMaxExp);
				goto IL_017f;
			__obf_state_999_9:
				((ZoneMyidolPlayerInfo)(this)).Level = (((ZoneMyidolPlayerInfo)(other)).Level);
				goto IL_013c;
			__obf_state_999_8:
				if (((ZoneMyidolPlayerInfo)(other)).CurLevelExp != 0)
				{
					goto __obf_state_999_0;
				}
				goto IL_0174;
			__obf_state_999_0:
				((ZoneMyidolPlayerInfo)(this)).CurLevelExp = (((ZoneMyidolPlayerInfo)(other)).CurLevelExp);
				goto IL_0174;
			__obf_state_999_7:
				((ZoneMyidolPlayerInfo)(this)).LetterExp = (((ZoneMyidolPlayerInfo)(other)).LetterExp);
				goto IL_00b8;
			__obf_state_999_default:
				if (((ZoneMyidolPlayerInfo)(other)).Level != 0)
				{
					goto __obf_state_999_9;
				}
				goto IL_013c;
			__obf_state_999_6:
				if (((ZoneMyidolPlayerInfo)(other)).CurLevelMaxExp != 0)
				{
					goto __obf_state_999_1;
				}
				goto IL_017f;
			__obf_state_999_2:
				((ZoneMyidolPlayerInfo)(this)).Exp = (((ZoneMyidolPlayerInfo)(other)).Exp);
				goto IL_00ad;
			__obf_state_999_4:
				if (((ZoneMyidolPlayerInfo)(other)).Exp != 0)
				{
					goto __obf_state_999_2;
				}
				goto IL_00ad;
			__obf_state_999_5:
				if (((ZoneMyidolPlayerInfo)(other)).LetterExp != 0)
				{
					goto __obf_state_999_7;
				}
				goto IL_00b8;
			__obf_state_999_3:
				{
					((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).Add((IEnumerable<PlayerMyidolFollowInfo>)(other.followList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0174:
				goto __obf_state_999_6;
			IL_00ad:
				goto __obf_state_999_5;
			IL_013c:
				goto __obf_state_999_4;
			IL_00b8:
				goto __obf_state_999_8;
			IL_017f:
				goto __obf_state_999_3;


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
				int num = 14;
				while (true)
				{
					switch (num)
					{
					case 2:
						((ZoneMyidolPlayerInfo)(this)).CurLevelExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerMyidolFollowInfo>)(_repeated_followList_codec));
						break;
					case 5:
						if (num2 != (uint)90)
						{
							goto IL_01e3;
						}
						num = 8;
						continue;
					case 6:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_01e3;
						}
						num = 4;
						continue;
					case 4:
						((ZoneMyidolPlayerInfo)(this)).LetterExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneMyidolPlayerInfo)(this)).Exp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((ZoneMyidolPlayerInfo)(this)).CurLevelMaxExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 9 : 10);
						continue;
					case 7:
						((ZoneMyidolPlayerInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)(40)) ? 5 : 13);
						continue;
					case 9:
						num = ((num2 != (uint)32) ? 3 : 2);
						continue;
					case 10:
						num = ((num2 != (uint)8) ? 12 : 7);
						continue;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 11;
							continue;
						}
						return;
					case 12:
						{
							num = ((num2 == (uint)16) ? 0 : 6);
							continue;
						}
						IL_01e3:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}

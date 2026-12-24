namespace Vcm.Protocol
{
	public sealed class PlayerMyidolInfo : IMessage<PlayerMyidolInfo>, IMessage, IEquatable<PlayerMyidolInfo>, IDeepCloneable<PlayerMyidolInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerMyidolInfo> _parser = new MessageParser<PlayerMyidolInfo>(() => new PlayerMyidolInfo());

		private UnknownFieldSet _unknownFields;

		public const int LetterExpFieldNumber = 1;

		private int letterExp_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int ExpFieldNumber = 3;

		private int exp_;

		public const int CurLevelExpFieldNumber = 4;

		private int curLevelExp_;

		public const int CurLevelMaxExpFieldNumber = 5;

		private int curLevelMaxExp_;

		public const int FollowListFieldNumber = 11;

		private static readonly FieldCodec<PlayerMyidolFollowInfo> _repeated_followList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PlayerMyidolFollowInfo>)(PlayerMyidolFollowInfo.Parser));

		private readonly RepeatedField<PlayerMyidolFollowInfo> followList_ = new RepeatedField<PlayerMyidolFollowInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<PlayerMyidolInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[139];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerMyidolInfo.Descriptor;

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
		public PlayerMyidolInfo()
		{
		}

		[DebuggerNonUserCode]
		public PlayerMyidolInfo(PlayerMyidolInfo other)
			: this()
		{
			letterExp_ = other.letterExp_;
			level_ = other.level_;
			exp_ = other.exp_;
			curLevelExp_ = other.curLevelExp_;
			curLevelMaxExp_ = other.curLevelMaxExp_;
			followList_ = ((RepeatedField<PlayerMyidolFollowInfo>)(other.followList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerMyidolInfo Clone()
		{
			return new PlayerMyidolInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerMyidolInfo)(this)).Equals((PlayerMyidolInfo)(other as PlayerMyidolInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerMyidolInfo other)
		{
			int num = ((other == null) ? 11 : 6);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 0:
					num = ((((PlayerMyidolInfo)(this)).LetterExp == ((PlayerMyidolInfo)(other)).LetterExp) ? 10 : 14);
					break;
				case 9:
					num = (((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).Equals((RepeatedField<PlayerMyidolFollowInfo>)(other.followList_)) ? 3 : 1);
					break;
				case 12:
					num = ((((PlayerMyidolInfo)(this)).Exp != ((PlayerMyidolInfo)(other)).Exp) ? 7 : 15);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 2:
					num = ((((PlayerMyidolInfo)(this)).CurLevelMaxExp == ((PlayerMyidolInfo)(other)).CurLevelMaxExp) ? 9 : 13);
					break;
				case 10:
					num = ((((PlayerMyidolInfo)(this)).Level != ((PlayerMyidolInfo)(other)).Level) ? 4 : 12);
					break;
				case 1:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 0 : 5);
					break;
				case 14:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 15:
					num = ((((PlayerMyidolInfo)(this)).CurLevelExp != ((PlayerMyidolInfo)(other)).CurLevelExp) ? 8 : 2);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((PlayerMyidolInfo)(this)).Level.GetHashCode();
					goto IL_0140;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (followList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 9:
					if (((PlayerMyidolInfo)(this)).CurLevelMaxExp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01ab;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PlayerMyidolInfo)(this)).LetterExp != 0)
					{
						num = 7;
						continue;
					}
					goto IL_006f;
				case 1:
					num2 ^= ((PlayerMyidolInfo)(this)).CurLevelMaxExp.GetHashCode();
					goto IL_01ab;
				case 8:
					num2 ^= ((PlayerMyidolInfo)(this)).CurLevelExp.GetHashCode();
					goto IL_014b;
				case 4:
					if (((PlayerMyidolInfo)(this)).Level != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0140;
				case 2:
					if (((PlayerMyidolInfo)(this)).CurLevelExp != 0)
					{
						num = 8;
						continue;
					}
					goto IL_014b;
				case 10:
					num2 ^= ((PlayerMyidolInfo)(this)).Exp.GetHashCode();
					goto IL_009e;
				case 3:
					if (((PlayerMyidolInfo)(this)).Exp != 0)
					{
						num = 10;
						continue;
					}
					goto IL_009e;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (((PlayerMyidolInfo)(this)).LetterExp.GetHashCode()));
						goto IL_006f;
					}
					IL_01ab:
					num = 6;
					continue;
					IL_009e:
					num = 2;
					continue;
					IL_0140:
					num = 3;
					continue;
					IL_014b:
					num = 9;
					continue;
					IL_006f:
					num = 4;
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
						goto __obf_state_269_default;
			__obf_state_269_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_269_default:
				if (((PlayerMyidolInfo)(this)).LetterExp != 0)
				{
					goto __obf_state_269_10;
				}
				goto IL_00af;
			__obf_state_269_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerMyidolInfo)(this)).CurLevelMaxExp));
				goto IL_0207;
			__obf_state_269_3:
				if (((PlayerMyidolInfo)(this)).CurLevelExp != 0)
				{
					goto __obf_state_269_1;
				}
				goto IL_0122;
			__obf_state_269_6:
				if (((PlayerMyidolInfo)(this)).Level != 0)
				{
					goto __obf_state_269_8;
				}
				goto IL_0054;
			__obf_state_269_7:
				((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).WriteTo(ref output, (FieldCodec<PlayerMyidolFollowInfo>)(_repeated_followList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_269_0;
				}
				return;
			__obf_state_269_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerMyidolInfo)(this)).Level));
				goto IL_0054;
			__obf_state_269_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerMyidolInfo)(this)).Exp));
				goto IL_00ba;
			__obf_state_269_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerMyidolInfo)(this)).LetterExp));
				goto IL_00af;
			__obf_state_269_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerMyidolInfo)(this)).CurLevelExp));
				goto IL_0122;
			__obf_state_269_9:
				if (((PlayerMyidolInfo)(this)).Exp != 0)
				{
					goto __obf_state_269_5;
				}
				goto IL_00ba;
			__obf_state_269_11:
				{
					if (((PlayerMyidolInfo)(this)).CurLevelMaxExp != 0)
					{
						goto __obf_state_269_4;
					}
					goto IL_0207;
				}
			IL_0207:
				goto __obf_state_269_7;
			IL_00ba:
				goto __obf_state_269_3;
			IL_0054:
				goto __obf_state_269_9;
			IL_00af:
				goto __obf_state_269_6;
			IL_0122:
				goto __obf_state_269_11;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((PlayerMyidolInfo)(this)).Exp != 0)
					{
						num = 7;
						continue;
					}
					goto IL_019a;
				case 0:
					num2 += ((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).CalculateSize((FieldCodec<PlayerMyidolFollowInfo>)(_repeated_followList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerMyidolInfo)(this)).LetterExp));
					goto IL_00b4;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerMyidolInfo)(this)).Exp))));
					goto IL_019a;
				case 9:
					if (((PlayerMyidolInfo)(this)).Level != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0142;
				default:
					num2 = 0;
					if (((PlayerMyidolInfo)(this)).LetterExp != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00b4;
				case 6:
					if (((PlayerMyidolInfo)(this)).CurLevelExp != 0)
					{
						num = 4;
						continue;
					}
					goto IL_023d;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerMyidolInfo)(this)).CurLevelMaxExp))));
					goto IL_01b0;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerMyidolInfo)(this)).CurLevelExp));
					goto IL_023d;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerMyidolInfo)(this)).Level))))));
					goto IL_0142;
				case 1:
					{
						if (((PlayerMyidolInfo)(this)).CurLevelMaxExp != 0)
						{
							num = 3;
							continue;
						}
						goto IL_01b0;
					}
					IL_00b4:
					num = 9;
					continue;
					IL_01b0:
					num = 0;
					continue;
					IL_023d:
					num = 1;
					continue;
					IL_019a:
					num = 6;
					continue;
					IL_0142:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerMyidolInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_270_default;
			__obf_state_270_10:
				((PlayerMyidolInfo)(this)).CurLevelExp = (((PlayerMyidolInfo)(other)).CurLevelExp);
				goto IL_00e4;
			__obf_state_270_5:
				((PlayerMyidolInfo)(this)).Level = (((PlayerMyidolInfo)(other)).Level);
				goto IL_005b;
			__obf_state_270_6:
				((PlayerMyidolInfo)(this)).CurLevelMaxExp = (((PlayerMyidolInfo)(other)).CurLevelMaxExp);
				goto IL_007b;
			__obf_state_270_default:
				if (((PlayerMyidolInfo)(other)).LetterExp != 0)
				{
					goto __obf_state_270_3;
				}
				goto IL_00ef;
			__obf_state_270_0:
				if (((PlayerMyidolInfo)(other)).CurLevelMaxExp != 0)
				{
					goto __obf_state_270_6;
				}
				goto IL_007b;
			__obf_state_270_3:
				((PlayerMyidolInfo)(this)).LetterExp = (((PlayerMyidolInfo)(other)).LetterExp);
				goto IL_00ef;
			__obf_state_270_7:
				if (((PlayerMyidolInfo)(other)).Exp != 0)
				{
					goto __obf_state_270_4;
				}
				goto IL_0159;
			__obf_state_270_2:
				if (((PlayerMyidolInfo)(other)).CurLevelExp != 0)
				{
					goto __obf_state_270_10;
				}
				goto IL_00e4;
			__obf_state_270_4:
				((PlayerMyidolInfo)(this)).Exp = (((PlayerMyidolInfo)(other)).Exp);
				goto IL_0159;
			__obf_state_270_9:
				if (((PlayerMyidolInfo)(other)).Level != 0)
				{
					goto __obf_state_270_5;
				}
				goto IL_005b;
			__obf_state_270_8:
				{
					((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).Add((IEnumerable<PlayerMyidolFollowInfo>)(other.followList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007b:
				goto __obf_state_270_8;
			IL_005b:
				goto __obf_state_270_7;
			IL_0159:
				goto __obf_state_270_2;
			IL_00e4:
				goto __obf_state_270_0;
			IL_00ef:
				goto __obf_state_270_9;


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
				int num = 13;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 == (uint)8) ? 14 : 12);
						continue;
					case 4:
						num = ((num2 != (uint)32) ? 3 : 9);
						continue;
					default:
						num = ((num2 > (uint)(24)) ? 4 : 5);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((PlayerMyidolInfo)(this)).CurLevelMaxExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 3:
						num = ((num2 == (uint)(40)) ? 0 : 1);
						continue;
					case 7:
						((PlayerMyidolInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((PlayerMyidolInfo)(this)).CurLevelExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((PlayerMyidolInfo)(this)).LetterExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((PlayerMyidolInfo)(this)).Exp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerMyidolFollowInfo>)(_repeated_followList_codec));
						break;
					case 1:
						if (num2 == (uint)90)
						{
							num = 2;
							continue;
						}
						goto IL_004f;
					case 12:
						num = ((num2 != (uint)16) ? 8 : 7);
						continue;
					case 8:
						{
							if (num2 != (uint)(24))
							{
								goto IL_004f;
							}
							num = 11;
							continue;
						}
						IL_004f:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

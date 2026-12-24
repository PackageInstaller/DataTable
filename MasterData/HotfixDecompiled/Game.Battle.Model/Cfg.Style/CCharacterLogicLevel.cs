namespace Cfg.Style
{
	public sealed class CCharacterLogicLevel : IMessage<CCharacterLogicLevel>, IMessage, IEquatable<CCharacterLogicLevel>, IDeepCloneable<CCharacterLogicLevel>, IBufferMessage
	{
		private static readonly MessageParser<CCharacterLogicLevel> _parser = new MessageParser<CCharacterLogicLevel>(() => new CCharacterLogicLevel());

		private UnknownFieldSet _unknownFields;

		public const int ConfigIDFieldNumber = 1;

		private int configID_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int LogicFieldNumber = 3;

		private int logic_;

		public const int NumGroupFieldNumber = 4;

		private global::Cfg.Board.ChessNumGroup numGroup_;

		public const int DescFieldNumber = 5;

		private string desc_;

		[DebuggerNonUserCode]
		public static MessageParser<CCharacterLogicLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStyleReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCharacterLogicLevel.Descriptor;

		[DebuggerNonUserCode]
		public int ConfigID
		{
			get
			{
				return configID_;
			}
			set
			{
				configID_ = value;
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
		public int Logic
		{
			get
			{
				return logic_;
			}
			set
			{
				logic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Board.ChessNumGroup NumGroup
		{
			get
			{
				return numGroup_;
			}
			set
			{
				numGroup_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CCharacterLogicLevel()
		{
			desc_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public CCharacterLogicLevel(CCharacterLogicLevel other)
		{
			int num = 3;
			CCharacterLogicLevel cCharacterLogicLevel3 = default;
			CCharacterLogicLevel cCharacterLogicLevel = default;
			object obj = default;
			while (true)
			{
				CCharacterLogicLevel cCharacterLogicLevel2;
				object obj2;
				switch (num)
				{
				case 2:
					cCharacterLogicLevel2 = cCharacterLogicLevel3;
					obj2 = ((Cfg.Board.ChessNumGroup)(other.numGroup_)).Clone();
					goto IL_0084;
				case 1:
					cCharacterLogicLevel2 = cCharacterLogicLevel3;
					obj2 = null;
					goto IL_0084;
				case 0:
					{
						cCharacterLogicLevel.numGroup_ = (global::Cfg.Board.ChessNumGroup)obj;
						desc_ = other.desc_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0084:
					obj = obj2;
					cCharacterLogicLevel = cCharacterLogicLevel2;
					num = 0;
					continue;
				}
				this..ctor();
				configID_ = other.configID_;
				level_ = other.level_;
				logic_ = other.logic_;
				if (other.numGroup_ == null)
				{
					cCharacterLogicLevel3 = this;
					num = 1;
				}
				else
				{
					cCharacterLogicLevel3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public CCharacterLogicLevel Clone()
		{
			return new CCharacterLogicLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCharacterLogicLevel)(this)).Equals((CCharacterLogicLevel)(other as CCharacterLogicLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacterLogicLevel other)
		{
			int num = ((other == null) ? 13 : 9);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((CCharacterLogicLevel)(this)).NumGroup, ((CCharacterLogicLevel)(other)).NumGroup) ? 8 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((((CCharacterLogicLevel)(this)).Logic == ((CCharacterLogicLevel)(other)).Logic) ? 3 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((other == this) ? 11 : 10);
					break;
				case 10:
					num = ((((CCharacterLogicLevel)(this)).ConfigID == ((CCharacterLogicLevel)(other)).ConfigID) ? 2 : 5);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((CCharacterLogicLevel)(this)).Level != ((CCharacterLogicLevel)(other)).Level) ? 7 : 0);
					break;
				case 8:
					num = ((((CCharacterLogicLevel)(this)).Desc != ((CCharacterLogicLevel)(other)).Desc) ? 4 : 12);
					break;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 ^= ((CCharacterLogicLevel)(this)).Desc.GetHashCode();
					goto IL_0115;
				case 0:
					num2 ^= ((CCharacterLogicLevel)(this)).NumGroup.GetHashCode();
					goto IL_00ba;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((CCharacterLogicLevel)(this)).Level.GetHashCode()));
					goto IL_00c5;
				case 6:
					num2 ^= ((CCharacterLogicLevel)(this)).ConfigID.GetHashCode();
					goto IL_0061;
				case 1:
					if (numGroup_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00ba;
				case 10:
					if (((CCharacterLogicLevel)(this)).Level != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00c5;
				case 9:
					if (((CCharacterLogicLevel)(this)).Desc.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0115;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCharacterLogicLevel)(this)).ConfigID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0061;
				case 11:
					if (((CCharacterLogicLevel)(this)).Logic != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0134;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					{
						num2 ^= ((CCharacterLogicLevel)(this)).Logic.GetHashCode();
						goto IL_0134;
					}
					IL_00c5:
					num = 11;
					continue;
					IL_0134:
					num = 1;
					continue;
					IL_00ba:
					num = 9;
					continue;
					IL_0115:
					num = 3;
					continue;
					IL_0061:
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
						goto __obf_state_399_default;
			__obf_state_399_10:
				if (((CCharacterLogicLevel)(this)).Desc.Length != 0)
				{
					goto __obf_state_399_0;
				}
				goto IL_0041;
			__obf_state_399_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCharacterLogicLevel)(this)).ConfigID));
				goto IL_0098;
			__obf_state_399_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCharacterLogicLevel)(this)).Logic));
				goto IL_020c;
			__obf_state_399_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CCharacterLogicLevel)(this)).NumGroup));
				goto IL_0172;
			__obf_state_399_4:
				if (_unknownFields != null)
				{
					goto __obf_state_399_9;
				}
				return;
			__obf_state_399_11:
				if (((CCharacterLogicLevel)(this)).Logic != 0)
				{
					goto __obf_state_399_7;
				}
				goto IL_020c;
			__obf_state_399_3:
				if (((CCharacterLogicLevel)(this)).Level != 0)
				{
					goto __obf_state_399_6;
				}
				goto IL_0049;
			__obf_state_399_default:
				if (((CCharacterLogicLevel)(this)).ConfigID != 0)
				{
					goto __obf_state_399_5;
				}
				goto IL_0098;
			__obf_state_399_1:
				if (numGroup_ != null)
				{
					goto __obf_state_399_2;
				}
				goto IL_0172;
			__obf_state_399_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCharacterLogicLevel)(this)).Level));
				goto IL_0049;
			__obf_state_399_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCharacterLogicLevel)(this)).Desc));
				goto IL_0041;
			__obf_state_399_9:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_020c:
				goto __obf_state_399_1;
			IL_0098:
				goto __obf_state_399_3;
			IL_0049:
				goto __obf_state_399_11;
			IL_0041:
				goto __obf_state_399_4;
			IL_0172:
				goto __obf_state_399_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((CCharacterLogicLevel)(this)).Desc))));
					goto IL_0186;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((CCharacterLogicLevel)(this)).NumGroup));
					goto IL_00bf;
				case 2:
					if (numGroup_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_00bf;
				case 3:
					if (((CCharacterLogicLevel)(this)).Level != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0201;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCharacterLogicLevel)(this)).ConfigID));
					goto IL_017b;
				default:
					num2 = 0;
					if (((CCharacterLogicLevel)(this)).ConfigID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_017b;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCharacterLogicLevel)(this)).Level));
					goto IL_0201;
				case 11:
					if (((CCharacterLogicLevel)(this)).Desc.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0186;
				case 10:
					if (((CCharacterLogicLevel)(this)).Logic != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0073;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CCharacterLogicLevel)(this)).Logic))));
					goto IL_0073;
				case 6:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 9:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0186:
					num = 6;
					continue;
					IL_0073:
					num = 2;
					continue;
					IL_00bf:
					num = 11;
					continue;
					IL_017b:
					num = 3;
					continue;
					IL_0201:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacterLogicLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_400_default;
			__obf_state_400_12:
				((CCharacterLogicLevel)(this)).ConfigID = (((CCharacterLogicLevel)(other)).ConfigID);
				goto IL_010f;
			__obf_state_400_6:
				if (other.numGroup_ != null)
				{
					goto __obf_state_400_0;
				}
				goto IL_01b3;
			__obf_state_400_3:
				if (((CCharacterLogicLevel)(other)).Desc.Length != 0)
				{
					goto __obf_state_400_5;
				}
				goto IL_0147;
			__obf_state_400_2:
				if (((CCharacterLogicLevel)(other)).Logic != 0)
				{
					goto __obf_state_400_4;
				}
				goto IL_0104;
			__obf_state_400_7:
				if (((CCharacterLogicLevel)(other)).Level != 0)
				{
					goto __obf_state_400_9;
				}
				goto IL_011a;
			__obf_state_400_4:
				((CCharacterLogicLevel)(this)).Logic = (((CCharacterLogicLevel)(other)).Logic);
				goto IL_0104;
			__obf_state_400_8:
				((Cfg.Board.ChessNumGroup)(((CCharacterLogicLevel)(this)).NumGroup)).MergeFrom((Cfg.Board.ChessNumGroup)(((CCharacterLogicLevel)(other)).NumGroup));
				goto IL_01b3;
			__obf_state_400_default:
				if (((CCharacterLogicLevel)(other)).ConfigID != 0)
				{
					goto __obf_state_400_12;
				}
				goto IL_010f;
			__obf_state_400_9:
				((CCharacterLogicLevel)(this)).Level = (((CCharacterLogicLevel)(other)).Level);
				goto IL_011a;
			__obf_state_400_10:
				((CCharacterLogicLevel)(this)).NumGroup = (Cfg.Board.ChessNumGroup)(new global::Cfg.Board.ChessNumGroup());
				goto IL_01be;
			__obf_state_400_0:
				if (numGroup_ == null)
				{
					goto __obf_state_400_10;
				}
				goto IL_01be;
			__obf_state_400_5:
				((CCharacterLogicLevel)(this)).Desc = (string)(((CCharacterLogicLevel)(other)).Desc);
				goto IL_0147;
			__obf_state_400_11:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0147:
				goto __obf_state_400_11;
			IL_01be:
				goto __obf_state_400_8;
			IL_010f:
				goto __obf_state_400_7;
			IL_011a:
				goto __obf_state_400_2;
			IL_01b3:
				goto __obf_state_400_3;
			IL_0104:
				goto __obf_state_400_6;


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
					case 7:
						((CCharacterLogicLevel)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 1:
						((CCharacterLogicLevel)(this)).ConfigID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if (num2 != (uint)16)
						{
							goto IL_016c;
						}
						num = 8;
						continue;
					default:
						num = ((num2 > (uint)16) ? 14 : 10);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 6:
						((CCharacterLogicLevel)(this)).NumGroup = (Cfg.Board.ChessNumGroup)(new global::Cfg.Board.ChessNumGroup());
						goto IL_00dc;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CCharacterLogicLevel)(this)).NumGroup));
						break;
					case 8:
						((CCharacterLogicLevel)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (numGroup_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_00dc;
					case 14:
						num = ((num2 == (uint)(24)) ? 4 : 12);
						continue;
					case 5:
						if (num2 == (uint)(42))
						{
							num = 7;
							continue;
						}
						goto IL_016c;
					case 12:
						num = ((num2 != (uint)34) ? 5 : 11);
						continue;
					case 4:
						{
							((CCharacterLogicLevel)(this)).Logic = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_016c:
						num = 3;
						continue;
						IL_00dc:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}

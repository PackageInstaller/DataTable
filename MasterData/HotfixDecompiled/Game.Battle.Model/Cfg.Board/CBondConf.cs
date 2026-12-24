namespace Cfg.Board
{
	public sealed class CBondConf : IMessage<CBondConf>, IMessage, IEquatable<CBondConf>, IDeepCloneable<CBondConf>, IBufferMessage
	{
		private static readonly MessageParser<CBondConf> _parser = new MessageParser<CBondConf>(() => new CBondConf());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int QualityFieldNumber = 5;

		private int quality_;

		public const int BGlobalFieldNumber = 6;

		private bool bGlobal_;

		public const int ConditionFieldNumber = 7;

		private static readonly FieldCodec<CChessTagNum> _repeated_condition_codec = FieldCodec.ForMessage(((uint)(58)), (MessageParser<Cfg.Board.CChessTagNum>)(Cfg.Board.CChessTagNum.Parser));

		private readonly RepeatedField<CChessTagNum> condition_ = new RepeatedField<CChessTagNum>();

		public const int PSkillIDFieldNumber = 8;

		private int pSkillID_;

		public const int PSkillLevelFieldNumber = 9;

		private int pSkillLevel_;

		[DebuggerNonUserCode]
		public static MessageParser<CBondConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CBondConf.Descriptor;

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
		public int Quality
		{
			get
			{
				return quality_;
			}
			set
			{
				quality_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool BGlobal
		{
			get
			{
				return bGlobal_;
			}
			set
			{
				bGlobal_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CChessTagNum> Condition => condition_;

		[DebuggerNonUserCode]
		public int PSkillID
		{
			get
			{
				return pSkillID_;
			}
			set
			{
				pSkillID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PSkillLevel
		{
			get
			{
				return pSkillLevel_;
			}
			set
			{
				pSkillLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CBondConf()
		{
		}

		[DebuggerNonUserCode]
		public CBondConf(CBondConf other)
			: this()
		{
			id_ = other.id_;
			quality_ = other.quality_;
			bGlobal_ = other.bGlobal_;
			condition_ = ((RepeatedField<Cfg.Board.CChessTagNum>)(other.condition_)).Clone();
			pSkillID_ = other.pSkillID_;
			pSkillLevel_ = other.pSkillLevel_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBondConf Clone()
		{
			return new CBondConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CBondConf)(this)).Equals((Cfg.Board.CBondConf)(other as CBondConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBondConf other)
		{
			int num = ((other == null) ? 7 : 13);
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((((Cfg.Board.CBondConf)(this)).BGlobal == ((Cfg.Board.CBondConf)(other)).BGlobal) ? 3 : 0);
					break;
				case 3:
					num = ((!((RepeatedField<Cfg.Board.CChessTagNum>)(condition_)).Equals((RepeatedField<Cfg.Board.CChessTagNum>)(other.condition_))) ? 8 : 5);
					break;
				case 4:
					num = ((((Cfg.Board.CBondConf)(this)).Id == ((Cfg.Board.CBondConf)(other)).Id) ? 11 : 15);
					break;
				case 10:
					num = ((((Cfg.Board.CBondConf)(this)).PSkillLevel == ((Cfg.Board.CBondConf)(other)).PSkillLevel) ? 9 : 2);
					break;
				case 8:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Board.CBondConf)(this)).PSkillID != ((Cfg.Board.CBondConf)(other)).PSkillID) ? 14 : 10);
					break;
				case 1:
					return (byte)(0) != 0;
				case 13:
					num = ((other == this) ? 6 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Board.CBondConf)(this)).Quality == ((Cfg.Board.CBondConf)(other)).Quality) ? 12 : 1);
					break;
				case 9:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 11:
					num2 ^= ((Cfg.Board.CBondConf)(this)).Quality.GetHashCode();
					goto IL_017b;
				case 3:
					num2 ^= ((Cfg.Board.CBondConf)(this)).PSkillLevel.GetHashCode();
					goto IL_0186;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					if (((Cfg.Board.CBondConf)(this)).BGlobal)
					{
						num = 1;
						continue;
					}
					goto IL_01b7;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CBondConf)(this)).PSkillID.GetHashCode()));
					goto IL_0170;
				case 7:
					if (((Cfg.Board.CBondConf)(this)).Quality != 0)
					{
						num = 11;
						continue;
					}
					goto IL_017b;
				default:
					num2 = 1;
					if (((Cfg.Board.CBondConf)(this)).Id != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0074;
				case 2:
					num2 ^= condition_.GetHashCode();
					if (((Cfg.Board.CBondConf)(this)).PSkillID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0170;
				case 0:
					if (((Cfg.Board.CBondConf)(this)).PSkillLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0186;
				case 9:
					num2 ^= ((Cfg.Board.CBondConf)(this)).Id.GetHashCode();
					goto IL_0074;
				case 1:
					{
						num2 ^= ((Cfg.Board.CBondConf)(this)).BGlobal.GetHashCode();
						goto IL_01b7;
					}
					IL_0186:
					num = 5;
					continue;
					IL_0074:
					num = 7;
					continue;
					IL_017b:
					num = 10;
					continue;
					IL_0170:
					num = 0;
					continue;
					IL_01b7:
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
						goto __obf_state_1395_default;
			__obf_state_1395_default:
				if (((Cfg.Board.CBondConf)(this)).Id != 0)
				{
					goto __obf_state_1395_4;
				}
				goto IL_0132;
			__obf_state_1395_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CBondConf)(this)).Quality));
				goto IL_0148;
			__obf_state_1395_3:
				if (((Cfg.Board.CBondConf)(this)).BGlobal)
				{
					goto __obf_state_1395_2;
				}
				goto IL_003e;
			__obf_state_1395_7:
				if (((Cfg.Board.CBondConf)(this)).Quality != 0)
				{
					goto __obf_state_1395_9;
				}
				goto IL_0148;
			__obf_state_1395_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CBondConf)(this)).Id));
				goto IL_0132;
			__obf_state_1395_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1395_0:
				if (((Cfg.Board.CBondConf)(this)).PSkillLevel != 0)
				{
					goto __obf_state_1395_8;
				}
				goto IL_0115;
			__obf_state_1395_5:
				((RepeatedField<Cfg.Board.CChessTagNum>)(condition_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CChessTagNum>)(_repeated_condition_codec));
				if (((Cfg.Board.CBondConf)(this)).PSkillID != 0)
				{
					goto __obf_state_1395_11;
				}
				goto IL_00f4;
			__obf_state_1395_10:
				if (_unknownFields != null)
				{
					goto __obf_state_1395_1;
				}
				return;
			__obf_state_1395_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CBondConf)(this)).PSkillID));
				goto IL_00f4;
			__obf_state_1395_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Board.CBondConf)(this)).BGlobal ? ((byte)1) : ((byte)0))) != 0);
				goto IL_003e;
			__obf_state_1395_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CBondConf)(this)).PSkillLevel));
					goto IL_0115;
				}
			IL_003e:
				goto __obf_state_1395_5;
			IL_00f4:
				goto __obf_state_1395_0;
			IL_0148:
				goto __obf_state_1395_3;
			IL_0115:
				goto __obf_state_1395_10;
			IL_0132:
				goto __obf_state_1395_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CBondConf)(this)).Id));
					goto IL_016d;
				case 5:
					if (((Cfg.Board.CBondConf)(this)).Quality != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0041;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Board.CBondConf)(this)).PSkillID))));
					goto IL_0178;
				case 2:
					if (((Cfg.Board.CBondConf)(this)).PSkillLevel != 0)
					{
						num = 9;
						continue;
					}
					goto IL_018e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Board.CBondConf)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_016d;
				case 8:
					num2 += 2;
					goto IL_0134;
				case 7:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Board.CChessTagNum>)(condition_)).CalculateSize((FieldCodec<Cfg.Board.CChessTagNum>)(_repeated_condition_codec))));
					if (((Cfg.Board.CBondConf)(this)).PSkillID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0178;
				case 10:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 6:
					if (((Cfg.Board.CBondConf)(this)).BGlobal)
					{
						num = 8;
						continue;
					}
					goto IL_0134;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CBondConf)(this)).PSkillLevel));
					goto IL_018e;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CBondConf)(this)).Quality));
						goto IL_0041;
					}
					IL_0178:
					num = 2;
					continue;
					IL_016d:
					num = 5;
					continue;
					IL_0134:
					num = 7;
					continue;
					IL_0041:
					num = 6;
					continue;
					IL_018e:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBondConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1396_default;
			__obf_state_1396_default:
				if (((Cfg.Board.CBondConf)(other)).Id != 0)
				{
					goto __obf_state_1396_1;
				}
				goto IL_003f;
			__obf_state_1396_7:
				((Cfg.Board.CBondConf)(this)).Quality = (((Cfg.Board.CBondConf)(other)).Quality);
				goto IL_0181;
			__obf_state_1396_10:
				((RepeatedField<Cfg.Board.CChessTagNum>)(condition_)).Add((IEnumerable<Cfg.Board.CChessTagNum>)(other.condition_));
				if (((Cfg.Board.CBondConf)(other)).PSkillID != 0)
				{
					goto __obf_state_1396_9;
				}
				goto IL_00c7;
			__obf_state_1396_2:
				if (((Cfg.Board.CBondConf)(other)).PSkillLevel != 0)
				{
					goto __obf_state_1396_0;
				}
				goto IL_00b3;
			__obf_state_1396_1:
				((Cfg.Board.CBondConf)(this)).Id = (((Cfg.Board.CBondConf)(other)).Id);
				goto IL_003f;
			__obf_state_1396_6:
				if (((Cfg.Board.CBondConf)(other)).Quality != 0)
				{
					goto __obf_state_1396_7;
				}
				goto IL_0181;
			__obf_state_1396_0:
				((Cfg.Board.CBondConf)(this)).PSkillLevel = (((Cfg.Board.CBondConf)(other)).PSkillLevel);
				goto IL_00b3;
			__obf_state_1396_8:
				((Cfg.Board.CBondConf)(this)).BGlobal = ((((Cfg.Board.CBondConf)(other)).BGlobal ? ((byte)1) : ((byte)0))) != 0;
				goto IL_012d;
			__obf_state_1396_9:
				((Cfg.Board.CBondConf)(this)).PSkillID = (((Cfg.Board.CBondConf)(other)).PSkillID);
				goto IL_00c7;
			__obf_state_1396_3:
				if (((Cfg.Board.CBondConf)(other)).BGlobal)
				{
					goto __obf_state_1396_8;
				}
				goto IL_012d;
			__obf_state_1396_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_012d:
				goto __obf_state_1396_10;
			IL_0181:
				goto __obf_state_1396_3;
			IL_00b3:
				goto __obf_state_1396_4;
			IL_003f:
				goto __obf_state_1396_6;
			IL_00c7:
				goto __obf_state_1396_2;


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
					case 3:
						if (num2 != (uint)72)
						{
							goto IL_0082;
						}
						num = 14;
						continue;
					case 0:
						((Cfg.Board.CBondConf)(this)).BGlobal = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 13:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 1:
						num = ((num2 != (uint)8) ? 5 : 6);
						continue;
					case 10:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 0;
							continue;
						}
						goto IL_0082;
					case 4:
						num = ((num2 != (uint)(58)) ? 7 : 9);
						continue;
					case 8:
						((Cfg.Board.CBondConf)(this)).PSkillID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((Cfg.Board.CBondConf)(this)).PSkillLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)(40)) ? 2 : 10);
						continue;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Board.CBondConf)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)64) ? 8 : 3);
						continue;
					default:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 4 : 1);
						continue;
					case 2:
						((Cfg.Board.CBondConf)(this)).Quality = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						{
							((RepeatedField<Cfg.Board.CChessTagNum>)(condition_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CChessTagNum>)(_repeated_condition_codec));
							break;
						}
						IL_0082:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}

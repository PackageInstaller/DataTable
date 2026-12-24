namespace Cfg.Commoncondition
{
	public sealed class CompleteDifficultyScript : IMessage<CompleteDifficultyScript>, IMessage, IEquatable<CompleteDifficultyScript>, IDeepCloneable<CompleteDifficultyScript>, IBufferMessage
	{
		private static readonly MessageParser<CompleteDifficultyScript> _parser = new MessageParser<CompleteDifficultyScript>(() => new CompleteDifficultyScript());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int FinishNumFieldNumber = 2;

		private int finishNum_;

		public const int DifficultyFieldNumber = 3;

		private int difficulty_;

		[DebuggerNonUserCode]
		public static MessageParser<CompleteDifficultyScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CompleteDifficultyScript.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinishNum
		{
			get
			{
				return finishNum_;
			}
			set
			{
				finishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CompleteDifficultyScript()
		{
		}

		[DebuggerNonUserCode]
		public CompleteDifficultyScript(CompleteDifficultyScript other)
			: this()
		{
			scriptID_ = other.scriptID_;
			finishNum_ = other.finishNum_;
			difficulty_ = other.difficulty_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CompleteDifficultyScript Clone()
		{
			return new CompleteDifficultyScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CompleteDifficultyScript)(this)).Equals((Cfg.Commoncondition.CompleteDifficultyScript)(other as CompleteDifficultyScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(CompleteDifficultyScript other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 3 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Commoncondition.CompleteDifficultyScript)(this)).FinishNum == ((Cfg.Commoncondition.CompleteDifficultyScript)(other)).FinishNum) ? 8 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.CompleteDifficultyScript)(this)).ScriptID == ((Cfg.Commoncondition.CompleteDifficultyScript)(other)).ScriptID) ? 9 : 6);
					break;
				case 8:
					num = ((((Cfg.Commoncondition.CompleteDifficultyScript)(this)).Difficulty != ((Cfg.Commoncondition.CompleteDifficultyScript)(other)).Difficulty) ? 1 : 4);
					break;
				case 3:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).Difficulty.GetHashCode()));
					goto IL_002e;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).ScriptID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00ba;
				case 7:
					num2 ^= ((Cfg.Commoncondition.CompleteDifficultyScript)(this)).ScriptID.GetHashCode();
					goto IL_00ba;
				case 4:
					if (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).Difficulty != 0)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 2:
					if (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).FinishNum != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00c5;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).FinishNum.GetHashCode()));
					goto IL_00c5;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00ba:
					num = 2;
					continue;
					IL_00c5:
					num = 4;
					continue;
					IL_002e:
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
						goto __obf_state_1231_default;
			__obf_state_1231_0:
				if (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).Difficulty != 0)
				{
					goto __obf_state_1231_2;
				}
				goto IL_0132;
			__obf_state_1231_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteDifficultyScript)(this)).FinishNum));
				goto IL_0091;
			__obf_state_1231_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1231_3;
				}
				return;
			__obf_state_1231_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteDifficultyScript)(this)).ScriptID));
				goto IL_00a7;
			__obf_state_1231_5:
				if (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).FinishNum != 0)
				{
					goto __obf_state_1231_1;
				}
				goto IL_0091;
			__obf_state_1231_default:
				if (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).ScriptID != 0)
				{
					goto __obf_state_1231_7;
				}
				goto IL_00a7;
			__obf_state_1231_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteDifficultyScript)(this)).Difficulty));
				goto IL_0132;
			__obf_state_1231_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0091:
				goto __obf_state_1231_0;
			IL_00a7:
				goto __obf_state_1231_5;
			IL_0132:
				goto __obf_state_1231_4;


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
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteDifficultyScript)(this)).FinishNum));
					goto IL_00bd;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0036;
				case 2:
					if (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).FinishNum != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00bd;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Commoncondition.CompleteDifficultyScript)(this)).Difficulty != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0088;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteDifficultyScript)(this)).ScriptID))));
					goto IL_0036;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteDifficultyScript)(this)).Difficulty))));
					goto IL_0088;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00bd:
					num = 5;
					continue;
					IL_0088:
					num = 1;
					continue;
					IL_0036:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CompleteDifficultyScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1232_default;
			__obf_state_1232_3:
				((Cfg.Commoncondition.CompleteDifficultyScript)(this)).FinishNum = (((Cfg.Commoncondition.CompleteDifficultyScript)(other)).FinishNum);
				goto IL_00af;
			__obf_state_1232_default:
				if (((Cfg.Commoncondition.CompleteDifficultyScript)(other)).ScriptID != 0)
				{
					goto __obf_state_1232_2;
				}
				goto IL_00a4;
			__obf_state_1232_2:
				((Cfg.Commoncondition.CompleteDifficultyScript)(this)).ScriptID = (((Cfg.Commoncondition.CompleteDifficultyScript)(other)).ScriptID);
				goto IL_00a4;
			__obf_state_1232_1:
				((Cfg.Commoncondition.CompleteDifficultyScript)(this)).Difficulty = (((Cfg.Commoncondition.CompleteDifficultyScript)(other)).Difficulty);
				goto IL_0047;
			__obf_state_1232_6:
				if (((Cfg.Commoncondition.CompleteDifficultyScript)(other)).FinishNum != 0)
				{
					goto __obf_state_1232_3;
				}
				goto IL_00af;
			__obf_state_1232_4:
				if (((Cfg.Commoncondition.CompleteDifficultyScript)(other)).Difficulty != 0)
				{
					goto __obf_state_1232_1;
				}
				goto IL_0047;
			__obf_state_1232_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a4:
				goto __obf_state_1232_6;
			IL_0047:
				goto __obf_state_1232_0;
			IL_00af:
				goto __obf_state_1232_4;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 5:
						((Cfg.Commoncondition.CompleteDifficultyScript)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Commoncondition.CompleteDifficultyScript)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Commoncondition.CompleteDifficultyScript)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)(24)) ? 1 : 0);
						continue;
					case 3:
						num = ((num2 != (uint)16) ? 2 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}

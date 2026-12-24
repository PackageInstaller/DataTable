namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CompleteDifficultyScript : IMessage<TaskCondition_CompleteDifficultyScript>, IMessage, IEquatable<TaskCondition_CompleteDifficultyScript>, IDeepCloneable<TaskCondition_CompleteDifficultyScript>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CompleteDifficultyScript> _parser = new MessageParser<TaskCondition_CompleteDifficultyScript>(() => new TaskCondition_CompleteDifficultyScript());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int FinishNumFieldNumber = 2;

		private int finishNum_;

		public const int DifficultyFieldNumber = 3;

		private int difficulty_;

		public const int ResultFieldNumber = 4;

		private int result_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CompleteDifficultyScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[68];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CompleteDifficultyScript.Descriptor;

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
		public int Result
		{
			get
			{
				return result_;
			}
			set
			{
				result_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteDifficultyScript()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteDifficultyScript(TaskCondition_CompleteDifficultyScript other)
			: this()
		{
			scriptID_ = other.scriptID_;
			finishNum_ = other.finishNum_;
			difficulty_ = other.difficulty_;
			result_ = other.result_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteDifficultyScript Clone()
		{
			return new TaskCondition_CompleteDifficultyScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CompleteDifficultyScript)(this)).Equals((TaskCondition_CompleteDifficultyScript)(other as TaskCondition_CompleteDifficultyScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CompleteDifficultyScript other)
		{
			int num = ((other != null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((TaskCondition_CompleteDifficultyScript)(this)).Difficulty == ((TaskCondition_CompleteDifficultyScript)(other)).Difficulty) ? 3 : 11);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((TaskCondition_CompleteDifficultyScript)(this)).FinishNum != ((TaskCondition_CompleteDifficultyScript)(other)).FinishNum) ? 10 : 1);
					break;
				case 7:
					num = ((other != this) ? 8 : 9);
					break;
				case 11:
					return (byte)(0) != 0;
				case 3:
					num = ((((TaskCondition_CompleteDifficultyScript)(this)).Result != ((TaskCondition_CompleteDifficultyScript)(other)).Result) ? 6 : 4);
					break;
				case 8:
					num = ((((TaskCondition_CompleteDifficultyScript)(this)).ScriptID != ((TaskCondition_CompleteDifficultyScript)(other)).ScriptID) ? 0 : 5);
					break;
				case 9:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((TaskCondition_CompleteDifficultyScript)(this)).Difficulty.GetHashCode();
					goto IL_0071;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					if (((TaskCondition_CompleteDifficultyScript)(this)).Result != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00d9;
				case 4:
					if (((TaskCondition_CompleteDifficultyScript)(this)).FinishNum != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00ce;
				case 9:
					num2 ^= ((TaskCondition_CompleteDifficultyScript)(this)).Result.GetHashCode();
					goto IL_00d9;
				case 5:
					if (((TaskCondition_CompleteDifficultyScript)(this)).Difficulty != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0071;
				case 6:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_CompleteDifficultyScript)(this)).ScriptID.GetHashCode()));
					goto IL_00c3;
				default:
					num2 = 1;
					if (((TaskCondition_CompleteDifficultyScript)(this)).ScriptID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00c3;
				case 7:
					{
						num2 ^= ((TaskCondition_CompleteDifficultyScript)(this)).FinishNum.GetHashCode();
						goto IL_00ce;
					}
					IL_00c3:
					num = 4;
					continue;
					IL_0071:
					num = 8;
					continue;
					IL_00ce:
					num = 5;
					continue;
					IL_00d9:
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
						goto __obf_state_165_default;
			__obf_state_165_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteDifficultyScript)(this)).Result));
				goto IL_0188;
			__obf_state_165_6:
				if (((TaskCondition_CompleteDifficultyScript)(this)).Difficulty != 0)
				{
					goto __obf_state_165_3;
				}
				goto IL_0069;
			__obf_state_165_4:
				if (((TaskCondition_CompleteDifficultyScript)(this)).FinishNum != 0)
				{
					goto __obf_state_165_7;
				}
				goto IL_0071;
			__obf_state_165_default:
				if (((TaskCondition_CompleteDifficultyScript)(this)).ScriptID != 0)
				{
					goto __obf_state_165_1;
				}
				goto IL_0061;
			__obf_state_165_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteDifficultyScript)(this)).FinishNum));
				goto IL_0071;
			__obf_state_165_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteDifficultyScript)(this)).Difficulty));
				goto IL_0069;
			__obf_state_165_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_165_5:
				if (((TaskCondition_CompleteDifficultyScript)(this)).Result != 0)
				{
					goto __obf_state_165_9;
				}
				goto IL_0188;
			__obf_state_165_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteDifficultyScript)(this)).ScriptID));
				goto IL_0061;
			__obf_state_165_8:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_165_0;
					}
					return;
				}
			IL_0188:
				goto __obf_state_165_8;
			IL_0069:
				goto __obf_state_165_5;
			IL_0061:
				goto __obf_state_165_4;
			IL_0071:
				goto __obf_state_165_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteDifficultyScript)(this)).ScriptID));
					goto IL_0160;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteDifficultyScript)(this)).Difficulty));
					goto IL_0120;
				case 6:
					if (((TaskCondition_CompleteDifficultyScript)(this)).FinishNum != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01a3;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 8:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteDifficultyScript)(this)).Result))));
					goto IL_00ad;
				default:
					num2 = 0;
					if (((TaskCondition_CompleteDifficultyScript)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0160;
				case 5:
					if (((TaskCondition_CompleteDifficultyScript)(this)).Difficulty != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0120;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteDifficultyScript)(this)).FinishNum));
					goto IL_01a3;
				case 3:
					{
						if (((TaskCondition_CompleteDifficultyScript)(this)).Result != 0)
						{
							num = 8;
							continue;
						}
						goto IL_00ad;
					}
					IL_01a3:
					num = 5;
					continue;
					IL_0120:
					num = 3;
					continue;
					IL_00ad:
					num = 7;
					continue;
					IL_0160:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CompleteDifficultyScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_166_default;
			__obf_state_166_default:
				if (((TaskCondition_CompleteDifficultyScript)(other)).ScriptID != 0)
				{
					goto __obf_state_166_1;
				}
				goto IL_00ef;
			__obf_state_166_1:
				((TaskCondition_CompleteDifficultyScript)(this)).ScriptID = (((TaskCondition_CompleteDifficultyScript)(other)).ScriptID);
				goto IL_00ef;
			__obf_state_166_3:
				((TaskCondition_CompleteDifficultyScript)(this)).FinishNum = (((TaskCondition_CompleteDifficultyScript)(other)).FinishNum);
				goto IL_0054;
			__obf_state_166_0:
				if (((TaskCondition_CompleteDifficultyScript)(other)).FinishNum != 0)
				{
					goto __obf_state_166_3;
				}
				goto IL_0054;
			__obf_state_166_7:
				if (((TaskCondition_CompleteDifficultyScript)(other)).Result != 0)
				{
					goto __obf_state_166_8;
				}
				goto IL_0137;
			__obf_state_166_2:
				((TaskCondition_CompleteDifficultyScript)(this)).Difficulty = (((TaskCondition_CompleteDifficultyScript)(other)).Difficulty);
				goto IL_0037;
			__obf_state_166_4:
				if (((TaskCondition_CompleteDifficultyScript)(other)).Difficulty != 0)
				{
					goto __obf_state_166_2;
				}
				goto IL_0037;
			__obf_state_166_8:
				((TaskCondition_CompleteDifficultyScript)(this)).Result = (((TaskCondition_CompleteDifficultyScript)(other)).Result);
				goto IL_0137;
			__obf_state_166_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0037:
				goto __obf_state_166_7;
			IL_0137:
				goto __obf_state_166_5;
			IL_00ef:
				goto __obf_state_166_0;
			IL_0054:
				goto __obf_state_166_4;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 6:
						num = ((num2 != (uint)8) ? 7 : 8);
						continue;
					case 3:
						((TaskCondition_CompleteDifficultyScript)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)16) ? 0 : 6);
						continue;
					case 8:
						((TaskCondition_CompleteDifficultyScript)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((TaskCondition_CompleteDifficultyScript)(this)).Result = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 1:
						((TaskCondition_CompleteDifficultyScript)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)(24)) ? 3 : 10);
						continue;
					case 10:
						if (num2 == (uint)32)
						{
							num = 2;
							continue;
						}
						goto IL_017f;
					case 7:
						{
							if (num2 != (uint)16)
							{
								goto IL_017f;
							}
							num = 1;
							continue;
						}
						IL_017f:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

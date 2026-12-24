namespace Cfg.Taskconf
{
	public sealed class TaskCondition_SettleScript : IMessage<TaskCondition_SettleScript>, IMessage, IEquatable<TaskCondition_SettleScript>, IDeepCloneable<TaskCondition_SettleScript>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_SettleScript> _parser = new MessageParser<TaskCondition_SettleScript>(() => new TaskCondition_SettleScript());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int ScriptIDFieldNumber = 2;

		private int scriptID_;

		public const int DifficultyFieldNumber = 3;

		private int difficulty_;

		public const int ScriptTypeFieldNumber = 4;

		private int scriptType_;

		public const int MustPassFieldNumber = 5;

		private int mustPass_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_SettleScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[85];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_SettleScript.Descriptor;

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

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
		public int ScriptType
		{
			get
			{
				return scriptType_;
			}
			set
			{
				scriptType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MustPass
		{
			get
			{
				return mustPass_;
			}
			set
			{
				mustPass_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_SettleScript()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_SettleScript(TaskCondition_SettleScript other)
			: this()
		{
			cnt_ = other.cnt_;
			scriptID_ = other.scriptID_;
			difficulty_ = other.difficulty_;
			scriptType_ = other.scriptType_;
			mustPass_ = other.mustPass_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_SettleScript Clone()
		{
			return new TaskCondition_SettleScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_SettleScript)(this)).Equals((TaskCondition_SettleScript)(other as TaskCondition_SettleScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_SettleScript other)
		{
			int num = ((other == null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other == this) ? 9 : 13);
					break;
				case 2:
					return (byte)(0) != 0;
				case 13:
					num = ((((TaskCondition_SettleScript)(this)).Cnt == ((TaskCondition_SettleScript)(other)).Cnt) ? 8 : 2);
					break;
				case 12:
					num = ((((TaskCondition_SettleScript)(this)).Difficulty != ((TaskCondition_SettleScript)(other)).Difficulty) ? 10 : 11);
					break;
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((TaskCondition_SettleScript)(this)).ScriptType == ((TaskCondition_SettleScript)(other)).ScriptType) ? 3 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((TaskCondition_SettleScript)(this)).MustPass == ((TaskCondition_SettleScript)(other)).MustPass) ? 5 : 1);
					break;
				case 8:
					num = ((((TaskCondition_SettleScript)(this)).ScriptID == ((TaskCondition_SettleScript)(other)).ScriptID) ? 12 : 0);
					break;
				case 9:
					return (byte)(1) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_SettleScript)(this)).ScriptID.GetHashCode()));
					goto IL_00f1;
				case 9:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_SettleScript)(this)).Cnt.GetHashCode()));
					goto IL_00b6;
				case 6:
					if (((TaskCondition_SettleScript)(this)).Difficulty != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ab;
				case 7:
					if (((TaskCondition_SettleScript)(this)).ScriptID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00f1;
				default:
					num2 = 1;
					if (((TaskCondition_SettleScript)(this)).Cnt != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00b6;
				case 8:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 3:
					if (((TaskCondition_SettleScript)(this)).ScriptType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0166;
				case 5:
					num2 ^= ((TaskCondition_SettleScript)(this)).ScriptType.GetHashCode();
					goto IL_0166;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					if (((TaskCondition_SettleScript)(this)).MustPass != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e6;
				case 1:
					num2 ^= ((TaskCondition_SettleScript)(this)).Difficulty.GetHashCode();
					goto IL_00ab;
				case 4:
					{
						num2 ^= ((TaskCondition_SettleScript)(this)).MustPass.GetHashCode();
						goto IL_00e6;
					}
					IL_00f1:
					num = 6;
					continue;
					IL_00e6:
					num = 8;
					continue;
					IL_00ab:
					num = 3;
					continue;
					IL_0166:
					num = 10;
					continue;
					IL_00b6:
					num = 7;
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
						goto __obf_state_196_default;
			__obf_state_196_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_SettleScript)(this)).MustPass));
				goto IL_00de;
			__obf_state_196_5:
				if (((TaskCondition_SettleScript)(this)).Difficulty != 0)
				{
					goto __obf_state_196_9;
				}
				goto IL_009d;
			__obf_state_196_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_SettleScript)(this)).ScriptID));
				goto IL_018e;
			__obf_state_196_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_SettleScript)(this)).ScriptType));
				goto IL_0078;
			__obf_state_196_6:
				if (((TaskCondition_SettleScript)(this)).MustPass != 0)
				{
					goto __obf_state_196_3;
				}
				goto IL_00de;
			__obf_state_196_0:
				if (_unknownFields != null)
				{
					goto __obf_state_196_2;
				}
				return;
			__obf_state_196_10:
				if (((TaskCondition_SettleScript)(this)).ScriptType != 0)
				{
					goto __obf_state_196_11;
				}
				goto IL_0078;
			__obf_state_196_default:
				if (((TaskCondition_SettleScript)(this)).Cnt != 0)
				{
					goto __obf_state_196_4;
				}
				goto IL_014c;
			__obf_state_196_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_196_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_SettleScript)(this)).Cnt));
				goto IL_014c;
			__obf_state_196_7:
				if (((TaskCondition_SettleScript)(this)).ScriptID != 0)
				{
					goto __obf_state_196_8;
				}
				goto IL_018e;
			__obf_state_196_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_SettleScript)(this)).Difficulty));
					goto IL_009d;
				}
			IL_018e:
				goto __obf_state_196_5;
			IL_014c:
				goto __obf_state_196_7;
			IL_00de:
				goto __obf_state_196_0;
			IL_009d:
				goto __obf_state_196_10;
			IL_0078:
				goto __obf_state_196_6;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_SettleScript)(this)).Cnt != 0)
					{
						num = 9;
						continue;
					}
					goto IL_020a;
				case 7:
					if (((TaskCondition_SettleScript)(this)).ScriptType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0078;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_SettleScript)(this)).Cnt))));
					goto IL_020a;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_SettleScript)(this)).ScriptType))));
					goto IL_0078;
				case 2:
					if (((TaskCondition_SettleScript)(this)).MustPass != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0111;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_SettleScript)(this)).MustPass));
					goto IL_0111;
				case 5:
					if (((TaskCondition_SettleScript)(this)).ScriptID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0165;
				case 4:
					if (((TaskCondition_SettleScript)(this)).Difficulty != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0080;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_SettleScript)(this)).Difficulty))));
					goto IL_0080;
				case 11:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_SettleScript)(this)).ScriptID));
						goto IL_0165;
					}
					IL_0080:
					num = 7;
					continue;
					IL_020a:
					num = 5;
					continue;
					IL_0165:
					num = 4;
					continue;
					IL_0078:
					num = 2;
					continue;
					IL_0111:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_SettleScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_197_default;
			__obf_state_197_2:
				((TaskCondition_SettleScript)(this)).ScriptType = (((TaskCondition_SettleScript)(other)).ScriptType);
				goto IL_00b6;
			__obf_state_197_10:
				((TaskCondition_SettleScript)(this)).Cnt = (((TaskCondition_SettleScript)(other)).Cnt);
				goto IL_012b;
			__obf_state_197_8:
				if (((TaskCondition_SettleScript)(other)).MustPass != 0)
				{
					goto __obf_state_197_7;
				}
				goto IL_003f;
			__obf_state_197_default:
				if (((TaskCondition_SettleScript)(other)).Cnt != 0)
				{
					goto __obf_state_197_10;
				}
				goto IL_012b;
			__obf_state_197_3:
				((TaskCondition_SettleScript)(this)).Difficulty = (((TaskCondition_SettleScript)(other)).Difficulty);
				goto IL_0141;
			__obf_state_197_6:
				if (((TaskCondition_SettleScript)(other)).ScriptType != 0)
				{
					goto __obf_state_197_2;
				}
				goto IL_00b6;
			__obf_state_197_5:
				if (((TaskCondition_SettleScript)(other)).ScriptID != 0)
				{
					goto __obf_state_197_9;
				}
				goto IL_0047;
			__obf_state_197_7:
				((TaskCondition_SettleScript)(this)).MustPass = (((TaskCondition_SettleScript)(other)).MustPass);
				goto IL_003f;
			__obf_state_197_4:
				if (((TaskCondition_SettleScript)(other)).Difficulty != 0)
				{
					goto __obf_state_197_3;
				}
				goto IL_0141;
			__obf_state_197_9:
				((TaskCondition_SettleScript)(this)).ScriptID = (((TaskCondition_SettleScript)(other)).ScriptID);
				goto IL_0047;
			__obf_state_197_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003f:
				goto __obf_state_197_1;
			IL_0047:
				goto __obf_state_197_4;
			IL_012b:
				goto __obf_state_197_5;
			IL_0141:
				goto __obf_state_197_6;
			IL_00b6:
				goto __obf_state_197_8;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 != (uint)32) ? 12 : 1);
						continue;
					case 7:
						num = ((num2 != (uint)(24)) ? 3 : 0);
						continue;
					case 0:
						((TaskCondition_SettleScript)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((TaskCondition_SettleScript)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 == (uint)(40))
						{
							num = 8;
							continue;
						}
						goto IL_0106;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 5:
						num = ((num2 == (uint)8) ? 4 : 9);
						continue;
					case 8:
						((TaskCondition_SettleScript)(this)).MustPass = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_0106;
						}
						num = 11;
						continue;
					default:
						num = ((num2 > (uint)16) ? 7 : 5);
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((TaskCondition_SettleScript)(this)).ScriptType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						{
							((TaskCondition_SettleScript)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0106:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}

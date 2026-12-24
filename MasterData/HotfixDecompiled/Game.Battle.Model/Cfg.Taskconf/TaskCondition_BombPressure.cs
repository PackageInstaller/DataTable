namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BombPressure : IMessage<TaskCondition_BombPressure>, IMessage, IEquatable<TaskCondition_BombPressure>, IDeepCloneable<TaskCondition_BombPressure>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BombPressure> _parser = new MessageParser<TaskCondition_BombPressure>(() => new TaskCondition_BombPressure());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int FinishTypeFieldNumber = 2;

		private int finishType_;

		public const int FinishNumFieldNumber = 3;

		private int finishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BombPressure> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[70];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_BombPressure.Descriptor;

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
		public int FinishType
		{
			get
			{
				return finishType_;
			}
			set
			{
				finishType_ = value;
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
		public TaskCondition_BombPressure()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BombPressure(TaskCondition_BombPressure other)
			: this()
		{
			scriptID_ = other.scriptID_;
			finishType_ = other.finishType_;
			finishNum_ = other.finishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BombPressure Clone()
		{
			return new TaskCondition_BombPressure(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_BombPressure)(this)).Equals((TaskCondition_BombPressure)(other as TaskCondition_BombPressure));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BombPressure other)
		{
			int num = ((other != null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 3 : 7);
					break;
				case 8:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((TaskCondition_BombPressure)(this)).ScriptID == ((TaskCondition_BombPressure)(other)).ScriptID) ? 0 : 8);
					break;
				case 0:
					num = ((((TaskCondition_BombPressure)(this)).FinishType != ((TaskCondition_BombPressure)(other)).FinishType) ? 9 : 4);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((((TaskCondition_BombPressure)(this)).FinishNum != ((TaskCondition_BombPressure)(other)).FinishNum) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 2:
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
				case 3:
					num2 ^= ((TaskCondition_BombPressure)(this)).FinishType.GetHashCode();
					goto IL_00d6;
				default:
					num2 = 1;
					if (((TaskCondition_BombPressure)(this)).ScriptID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0119;
				case 4:
					num2 ^= ((TaskCondition_BombPressure)(this)).FinishNum.GetHashCode();
					goto IL_00f3;
				case 6:
					num2 ^= ((TaskCondition_BombPressure)(this)).ScriptID.GetHashCode();
					goto IL_0119;
				case 2:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					if (((TaskCondition_BombPressure)(this)).FinishNum != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00f3;
				case 1:
					if (((TaskCondition_BombPressure)(this)).FinishType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d6;
				case 7:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00d6:
					num = 0;
					continue;
					IL_0119:
					num = 1;
					continue;
					IL_00f3:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BombPressure)(this)).ScriptID));
					break;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BombPressure)(this)).FinishNum));
					goto IL_0059;
				case 4:
					if (((TaskCondition_BombPressure)(this)).FinishType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0039;
				default:
					if (((TaskCondition_BombPressure)(this)).ScriptID != 0)
					{
						num = 6;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BombPressure)(this)).FinishType));
					goto IL_0039;
				case 7:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 5:
					{
						if (((TaskCondition_BombPressure)(this)).FinishNum != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0059;
					}
					IL_0059:
					num = 2;
					continue;
					IL_0039:
					num = 5;
					continue;
				}
				num = 4;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_BombPressure)(this)).FinishType));
					goto IL_015a;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_BombPressure)(this)).FinishNum));
					goto IL_007a;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_BombPressure)(this)).ScriptID));
					goto IL_00ce;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((TaskCondition_BombPressure)(this)).FinishType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_015a;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_BombPressure)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ce;
				case 6:
					{
						if (((TaskCondition_BombPressure)(this)).FinishNum != 0)
						{
							num = 0;
							continue;
						}
						goto IL_007a;
					}
					IL_007a:
					num = 1;
					continue;
					IL_015a:
					num = 6;
					continue;
					IL_00ce:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BombPressure other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_169_default;
			__obf_state_169_6:
				((TaskCondition_BombPressure)(this)).FinishNum = (((TaskCondition_BombPressure)(other)).FinishNum);
				goto IL_0074;
			__obf_state_169_0:
				if (((TaskCondition_BombPressure)(other)).FinishType != 0)
				{
					goto __obf_state_169_2;
				}
				goto IL_0048;
			__obf_state_169_3:
				if (((TaskCondition_BombPressure)(other)).FinishNum != 0)
				{
					goto __obf_state_169_6;
				}
				goto IL_0074;
			__obf_state_169_1:
				((TaskCondition_BombPressure)(this)).ScriptID = (((TaskCondition_BombPressure)(other)).ScriptID);
				goto IL_00c8;
			__obf_state_169_default:
				if (((TaskCondition_BombPressure)(other)).ScriptID != 0)
				{
					goto __obf_state_169_1;
				}
				goto IL_00c8;
			__obf_state_169_2:
				((TaskCondition_BombPressure)(this)).FinishType = (((TaskCondition_BombPressure)(other)).FinishType);
				goto IL_0048;
			__obf_state_169_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0048:
				goto __obf_state_169_3;
			IL_00c8:
				goto __obf_state_169_0;
			IL_0074:
				goto __obf_state_169_5;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 6 : 2);
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 7 : 5);
						continue;
					case 7:
						((TaskCondition_BombPressure)(this)).FinishType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)(24)) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 6:
						((TaskCondition_BombPressure)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((TaskCondition_BombPressure)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

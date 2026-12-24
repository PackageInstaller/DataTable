namespace Cfg.Commoncondition
{
	public sealed class CompleteCumulativeCultivate : IMessage<CompleteCumulativeCultivate>, IMessage, IEquatable<CompleteCumulativeCultivate>, IDeepCloneable<CompleteCumulativeCultivate>, IBufferMessage
	{
		private static readonly MessageParser<CompleteCumulativeCultivate> _parser = new MessageParser<CompleteCumulativeCultivate>(() => new CompleteCumulativeCultivate());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ScheduleTypeFieldNumber = 2;

		private int scheduleType_;

		public const int ScheduleSubIDFieldNumber = 3;

		private int scheduleSubID_;

		public const int FinishNumFieldNumber = 4;

		private int finishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CompleteCumulativeCultivate> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CompleteCumulativeCultivate.Descriptor;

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
		public int ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleSubID
		{
			get
			{
				return scheduleSubID_;
			}
			set
			{
				scheduleSubID_ = value;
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
		public CompleteCumulativeCultivate()
		{
		}

		[DebuggerNonUserCode]
		public CompleteCumulativeCultivate(CompleteCumulativeCultivate other)
			: this()
		{
			scriptID_ = other.scriptID_;
			scheduleType_ = other.scheduleType_;
			scheduleSubID_ = other.scheduleSubID_;
			finishNum_ = other.finishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CompleteCumulativeCultivate Clone()
		{
			return new CompleteCumulativeCultivate(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).Equals((Cfg.Commoncondition.CompleteCumulativeCultivate)(other as CompleteCumulativeCultivate));
		}

		[DebuggerNonUserCode]
		public bool Equals(CompleteCumulativeCultivate other)
		{
			int num = ((other == null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((other == this) ? 4 : 6);
					break;
				case 1:
					num = ((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleSubID == ((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).ScheduleSubID) ? 0 : 8);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleType != ((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).ScheduleType) ? 3 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).FinishNum == ((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).FinishNum) ? 9 : 10);
					break;
				case 10:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScriptID == ((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).ScriptID) ? 2 : 5);
					break;
				case 9:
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
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScriptID.GetHashCode()));
					goto IL_007c;
				case 0:
					if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).FinishNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0110;
				case 7:
					num2 ^= ((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleType.GetHashCode();
					goto IL_0041;
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleSubID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_011b;
				case 1:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).FinishNum.GetHashCode()));
					goto IL_0110;
				case 6:
					num2 ^= ((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleSubID.GetHashCode();
					goto IL_011b;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScriptID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_007c;
				case 3:
					{
						if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleType != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0041;
					}
					IL_007c:
					num = 3;
					continue;
					IL_0110:
					num = 1;
					continue;
					IL_011b:
					num = 0;
					continue;
					IL_0041:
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
						goto __obf_state_1208_default;
			__obf_state_1208_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1208_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScriptID));
				goto IL_0041;
			__obf_state_1208_0:
				if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleSubID != 0)
				{
					goto __obf_state_1208_8;
				}
				goto IL_00b1;
			__obf_state_1208_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1208_9;
				}
				return;
			__obf_state_1208_6:
				if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).FinishNum != 0)
				{
					goto __obf_state_1208_1;
				}
				goto IL_0039;
			__obf_state_1208_default:
				if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScriptID != 0)
				{
					goto __obf_state_1208_2;
				}
				goto IL_0041;
			__obf_state_1208_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).FinishNum));
				goto IL_0039;
			__obf_state_1208_3:
				if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleType != 0)
				{
					goto __obf_state_1208_7;
				}
				goto IL_0051;
			__obf_state_1208_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleType));
				goto IL_0051;
			__obf_state_1208_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleSubID));
					goto IL_00b1;
				}
			IL_0051:
				goto __obf_state_1208_0;
			IL_00b1:
				goto __obf_state_1208_6;
			IL_0039:
				goto __obf_state_1208_4;
			IL_0041:
				goto __obf_state_1208_3;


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
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScriptID))));
					goto IL_00d4;
				case 0:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d4;
				case 6:
					if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0106;
				case 3:
					if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).FinishNum != 0)
					{
						num = 7;
						continue;
					}
					goto IL_019d;
				case 5:
					if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleSubID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0095;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleSubID))));
					goto IL_0095;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).FinishNum))));
					goto IL_019d;
				case 9:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleType))))));
						goto IL_0106;
					}
					IL_0095:
					num = 3;
					continue;
					IL_019d:
					num = 0;
					continue;
					IL_0106:
					num = 5;
					continue;
					IL_00d4:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CompleteCumulativeCultivate other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1209_default;
			__obf_state_1209_0:
				if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).ScheduleType != 0)
				{
					goto __obf_state_1209_6;
				}
				goto IL_00a4;
			__obf_state_1209_1:
				if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).FinishNum != 0)
				{
					goto __obf_state_1209_8;
				}
				goto IL_013a;
			__obf_state_1209_5:
				((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScriptID = (((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).ScriptID);
				goto IL_00ba;
			__obf_state_1209_7:
				((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleSubID = (((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).ScheduleSubID);
				goto IL_00ed;
			__obf_state_1209_8:
				((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).FinishNum = (((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).FinishNum);
				goto IL_013a;
			__obf_state_1209_4:
				if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).ScheduleSubID != 0)
				{
					goto __obf_state_1209_7;
				}
				goto IL_00ed;
			__obf_state_1209_6:
				((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleType = (((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).ScheduleType);
				goto IL_00a4;
			__obf_state_1209_default:
				if (((Cfg.Commoncondition.CompleteCumulativeCultivate)(other)).ScriptID != 0)
				{
					goto __obf_state_1209_5;
				}
				goto IL_00ba;
			__obf_state_1209_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_013a:
				goto __obf_state_1209_2;
			IL_00ed:
				goto __obf_state_1209_1;
			IL_00ba:
				goto __obf_state_1209_0;
			IL_00a4:
				goto __obf_state_1209_4;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 2:
						((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 0 : 3);
						continue;
					case 3:
						num = ((num2 != (uint)8) ? 7 : 6);
						continue;
					case 6:
						((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleSubID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 != (uint)32)
						{
							goto IL_00d4;
						}
						num = 2;
						continue;
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_00d4;
						}
						num = 4;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)(24)) ? 1 : 10);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 4:
						{
							((Cfg.Commoncondition.CompleteCumulativeCultivate)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00d4:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Cultivation
{
	public sealed class ScriptUnlockTask : IMessage<ScriptUnlockTask>, IMessage, IEquatable<ScriptUnlockTask>, IDeepCloneable<ScriptUnlockTask>, IBufferMessage
	{
		private static readonly MessageParser<ScriptUnlockTask> _parser = new MessageParser<ScriptUnlockTask>(() => new ScriptUnlockTask());

		private UnknownFieldSet _unknownFields;

		public const int TaskIDFieldNumber = 1;

		private int taskID_;

		public const int TaskConditionFieldNumber = 2;

		private global::Cfg.Commoncondition.CultivationConditionBase taskCondition_;

		public const int TextIDFieldNumber = 3;

		private int textID_;

		[DebuggerNonUserCode]
		public static MessageParser<ScriptUnlockTask> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.ScriptUnlockTask.Descriptor;

		[DebuggerNonUserCode]
		public int TaskID
		{
			get
			{
				return taskID_;
			}
			set
			{
				taskID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Commoncondition.CultivationConditionBase TaskCondition
		{
			get
			{
				return taskCondition_;
			}
			set
			{
				taskCondition_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TextID
		{
			get
			{
				return textID_;
			}
			set
			{
				textID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScriptUnlockTask()
		{
		}

		[DebuggerNonUserCode]
		public ScriptUnlockTask(ScriptUnlockTask other)
		{
			int num = 1;
			ScriptUnlockTask scriptUnlockTask3 = default;
			ScriptUnlockTask scriptUnlockTask = default;
			object obj = default;
			while (true)
			{
				ScriptUnlockTask scriptUnlockTask2;
				object obj2;
				switch (num)
				{
				case 2:
					scriptUnlockTask2 = scriptUnlockTask3;
					obj2 = null;
					goto IL_006c;
				case 0:
					scriptUnlockTask2 = scriptUnlockTask3;
					obj2 = ((Cfg.Commoncondition.CultivationConditionBase)(other.taskCondition_)).Clone();
					goto IL_006c;
				case 3:
					{
						scriptUnlockTask.taskCondition_ = (global::Cfg.Commoncondition.CultivationConditionBase)obj;
						textID_ = other.textID_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					scriptUnlockTask = scriptUnlockTask2;
					num = 3;
					continue;
				}
				this..ctor();
				taskID_ = other.taskID_;
				if (other.taskCondition_ == null)
				{
					scriptUnlockTask3 = this;
					num = 2;
				}
				else
				{
					scriptUnlockTask3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ScriptUnlockTask Clone()
		{
			return new ScriptUnlockTask(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.ScriptUnlockTask)(this)).Equals((Cfg.Cultivation.ScriptUnlockTask)(other as ScriptUnlockTask));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScriptUnlockTask other)
		{
			int num = ((other != null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 7 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((Cfg.Cultivation.ScriptUnlockTask)(this)).TextID != ((Cfg.Cultivation.ScriptUnlockTask)(other)).TextID) ? 6 : 4);
					break;
				case 9:
					num = ((!object.Equals(((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition, ((Cfg.Cultivation.ScriptUnlockTask)(other)).TaskCondition)) ? 1 : 8);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskID != ((Cfg.Cultivation.ScriptUnlockTask)(other)).TaskID) ? 0 : 9);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskID.GetHashCode();
					goto IL_006c;
				case 5:
					num2 ^= ((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition.GetHashCode();
					goto IL_005c;
				case 4:
					if (taskCondition_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_005c;
				case 3:
					if (((Cfg.Cultivation.ScriptUnlockTask)(this)).TextID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_009b;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006c;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.ScriptUnlockTask)(this)).TextID.GetHashCode()));
						goto IL_009b;
					}
					IL_005c:
					num = 3;
					continue;
					IL_006c:
					num = 4;
					continue;
					IL_009b:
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
						goto __obf_state_977_default;
			__obf_state_977_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_977_4:
				if (((Cfg.Cultivation.ScriptUnlockTask)(this)).TextID != 0)
				{
					goto __obf_state_977_6;
				}
				goto IL_00ec;
			__obf_state_977_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition));
				goto IL_011f;
			__obf_state_977_default:
				if (((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskID != 0)
				{
					goto __obf_state_977_5;
				}
				goto IL_00c6;
			__obf_state_977_3:
				if (taskCondition_ != null)
				{
					goto __obf_state_977_1;
				}
				goto IL_011f;
			__obf_state_977_7:
				if (_unknownFields != null)
				{
					goto __obf_state_977_0;
				}
				return;
			__obf_state_977_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskID));
				goto IL_00c6;
			__obf_state_977_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptUnlockTask)(this)).TextID));
					goto IL_00ec;
				}
			IL_00ec:
				goto __obf_state_977_7;
			IL_00c6:
				goto __obf_state_977_3;
			IL_011f:
				goto __obf_state_977_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskID));
					goto IL_0138;
				case 7:
					if (taskCondition_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_008e;
				case 1:
					if (((Cfg.Cultivation.ScriptUnlockTask)(this)).TextID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_006c;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptUnlockTask)(this)).TextID))));
					goto IL_006c;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition))))));
					goto IL_008e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0138;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0138:
					num = 7;
					continue;
					IL_008e:
					num = 1;
					continue;
					IL_006c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScriptUnlockTask other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_978_default;
			__obf_state_978_5:
				if (other.taskCondition_ != null)
				{
					goto __obf_state_978_8;
				}
				goto IL_0092;
			__obf_state_978_0:
				((Cfg.Cultivation.ScriptUnlockTask)(this)).TextID = (((Cfg.Cultivation.ScriptUnlockTask)(other)).TextID);
				goto IL_009d;
			__obf_state_978_8:
				if (taskCondition_ == null)
				{
					goto __obf_state_978_2;
				}
				goto IL_0087;
			__obf_state_978_2:
				((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition = (Cfg.Commoncondition.CultivationConditionBase)(new global::Cfg.Commoncondition.CultivationConditionBase());
				goto IL_0087;
			__obf_state_978_default:
				if (((Cfg.Cultivation.ScriptUnlockTask)(other)).TaskID != 0)
				{
					goto __obf_state_978_4;
				}
				goto IL_004a;
			__obf_state_978_7:
				if (((Cfg.Cultivation.ScriptUnlockTask)(other)).TextID != 0)
				{
					goto __obf_state_978_0;
				}
				goto IL_009d;
			__obf_state_978_1:
				((Cfg.Commoncondition.CultivationConditionBase)(((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition)).MergeFrom((Cfg.Commoncondition.CultivationConditionBase)(((Cfg.Cultivation.ScriptUnlockTask)(other)).TaskCondition));
				goto IL_0092;
			__obf_state_978_4:
				((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskID = (((Cfg.Cultivation.ScriptUnlockTask)(other)).TaskID);
				goto IL_004a;
			__obf_state_978_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009d:
				goto __obf_state_978_3;
			IL_004a:
				goto __obf_state_978_5;
			IL_0092:
				goto __obf_state_978_7;
			IL_0087:
				goto __obf_state_978_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 6:
						((Cfg.Cultivation.ScriptUnlockTask)(this)).TextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition = (Cfg.Commoncondition.CultivationConditionBase)(new global::Cfg.Commoncondition.CultivationConditionBase());
						goto IL_0148;
					case 4:
						if (taskCondition_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0148;
					case 7:
						num = ((num2 == (uint)18) ? 4 : 8);
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 7);
						continue;
					case 8:
						{
							num = ((num2 == (uint)(24)) ? 6 : 3);
							continue;
						}
						IL_0148:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

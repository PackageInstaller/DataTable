namespace Cfg.Cultivation
{
	public sealed class ParticipationRequirementsTask : IMessage<ParticipationRequirementsTask>, IMessage, IEquatable<ParticipationRequirementsTask>, IDeepCloneable<ParticipationRequirementsTask>, IBufferMessage
	{
		private static readonly MessageParser<ParticipationRequirementsTask> _parser = new MessageParser<ParticipationRequirementsTask>(() => new ParticipationRequirementsTask());

		private UnknownFieldSet _unknownFields;

		public const int TaskIDFieldNumber = 1;

		private int taskID_;

		public const int TaskDescriptionFieldNumber = 2;

		private string taskDescription_;

		public const int TaskConditionFieldNumber = 3;

		private global::Cfg.Commoncondition.CultivationConditionBase taskCondition_;

		[DebuggerNonUserCode]
		public static MessageParser<ParticipationRequirementsTask> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.ParticipationRequirementsTask.Descriptor;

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
		public string TaskDescription
		{
			get
			{
				return taskDescription_;
			}
			set
			{
				taskDescription_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public ParticipationRequirementsTask()
		{
			taskDescription_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ParticipationRequirementsTask(ParticipationRequirementsTask other)
		{
			int num = 3;
			ParticipationRequirementsTask participationRequirementsTask3 = default;
			ParticipationRequirementsTask participationRequirementsTask = default;
			object obj = default;
			while (true)
			{
				ParticipationRequirementsTask participationRequirementsTask2;
				object obj2;
				switch (num)
				{
				case 1:
					participationRequirementsTask2 = participationRequirementsTask3;
					obj2 = ((Cfg.Commoncondition.CultivationConditionBase)(other.taskCondition_)).Clone();
					goto IL_0078;
				case 2:
					participationRequirementsTask2 = participationRequirementsTask3;
					obj2 = null;
					goto IL_0078;
				case 0:
					{
						participationRequirementsTask.taskCondition_ = (global::Cfg.Commoncondition.CultivationConditionBase)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0078:
					obj = obj2;
					participationRequirementsTask = participationRequirementsTask2;
					num = 0;
					continue;
				}
				this..ctor();
				taskID_ = other.taskID_;
				taskDescription_ = other.taskDescription_;
				if (other.taskCondition_ == null)
				{
					participationRequirementsTask3 = this;
					num = 2;
				}
				else
				{
					participationRequirementsTask3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ParticipationRequirementsTask Clone()
		{
			return new ParticipationRequirementsTask(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.ParticipationRequirementsTask)(this)).Equals((Cfg.Cultivation.ParticipationRequirementsTask)(other as ParticipationRequirementsTask));
		}

		[DebuggerNonUserCode]
		public bool Equals(ParticipationRequirementsTask other)
		{
			int num = ((other != null) ? 6 : 9);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID == ((Cfg.Cultivation.ParticipationRequirementsTask)(other)).TaskID) ? 3 : 1);
					break;
				case 6:
					num = ((other != this) ? 5 : 8);
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition, ((Cfg.Cultivation.ParticipationRequirementsTask)(other)).TaskCondition) ? 2 : 7);
					break;
				case 8:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription != ((Cfg.Cultivation.ParticipationRequirementsTask)(other)).TaskDescription) ? 0 : 4);
					break;
				case 2:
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
				case 5:
					num2 ^= ((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription.GetHashCode();
					goto IL_00f8;
				case 2:
					if (((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00f8;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ed;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					if (taskCondition_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0096;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition.GetHashCode()));
					goto IL_0096;
				case 0:
					num2 ^= ((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID.GetHashCode();
					goto IL_00ed;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_00f8:
					num = 7;
					continue;
					IL_0096:
					num = 3;
					continue;
					IL_00ed:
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
						goto __obf_state_969_default;
			__obf_state_969_default:
				if (((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID != 0)
				{
					goto __obf_state_969_0;
				}
				goto IL_00db;
			__obf_state_969_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition));
				goto IL_007e;
			__obf_state_969_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_969_7:
				if (taskCondition_ != null)
				{
					goto __obf_state_969_5;
				}
				goto IL_007e;
			__obf_state_969_6:
				if (((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription.Length != 0)
				{
					goto __obf_state_969_4;
				}
				goto IL_0076;
			__obf_state_969_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription));
				goto IL_0076;
			__obf_state_969_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID));
				goto IL_00db;
			__obf_state_969_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_969_1;
					}
					return;
				}
			IL_007e:
				goto __obf_state_969_2;
			IL_0076:
				goto __obf_state_969_7;
			IL_00db:
				goto __obf_state_969_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID))));
					goto IL_0095;
				case 1:
					if (((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0103;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription))));
					goto IL_0103;
				case 2:
					if (taskCondition_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_007f;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition))));
					goto IL_007f;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0095;
					}
					IL_0095:
					num = 1;
					continue;
					IL_0103:
					num = 2;
					continue;
					IL_007f:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ParticipationRequirementsTask other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_970_default;
			__obf_state_970_1:
				((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription = (string)(((Cfg.Cultivation.ParticipationRequirementsTask)(other)).TaskDescription);
				goto IL_00aa;
			__obf_state_970_5:
				((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID = (((Cfg.Cultivation.ParticipationRequirementsTask)(other)).TaskID);
				goto IL_0136;
			__obf_state_970_8:
				((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition = (Cfg.Commoncondition.CultivationConditionBase)(new global::Cfg.Commoncondition.CultivationConditionBase());
				goto IL_006a;
			__obf_state_970_0:
				if (other.taskCondition_ != null)
				{
					goto __obf_state_970_7;
				}
				goto IL_012b;
			__obf_state_970_4:
				if (((Cfg.Cultivation.ParticipationRequirementsTask)(other)).TaskDescription.Length != 0)
				{
					goto __obf_state_970_1;
				}
				goto IL_00aa;
			__obf_state_970_default:
				if (((Cfg.Cultivation.ParticipationRequirementsTask)(other)).TaskID != 0)
				{
					goto __obf_state_970_5;
				}
				goto IL_0136;
			__obf_state_970_6:
				((Cfg.Commoncondition.CultivationConditionBase)(((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition)).MergeFrom((Cfg.Commoncondition.CultivationConditionBase)(((Cfg.Cultivation.ParticipationRequirementsTask)(other)).TaskCondition));
				goto IL_012b;
			__obf_state_970_7:
				if (taskCondition_ == null)
				{
					goto __obf_state_970_8;
				}
				goto IL_006a;
			__obf_state_970_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0136:
				goto __obf_state_970_4;
			IL_00aa:
				goto __obf_state_970_0;
			IL_012b:
				goto __obf_state_970_2;
			IL_006a:
				goto __obf_state_970_6;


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
					case 6:
						if (taskCondition_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_0148;
					case 3:
						num = ((num2 != (uint)18) ? 2 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 1);
						continue;
					case 8:
						((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition = (Cfg.Commoncondition.CultivationConditionBase)(new global::Cfg.Commoncondition.CultivationConditionBase());
						goto IL_0148;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition));
						break;
					case 1:
						((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 6 : 5);
						continue;
					case 7:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
							{
								return;
							}
							num = 4;
							continue;
						}
						IL_0148:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}

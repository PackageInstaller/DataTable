namespace Cfg.Taskconf
{
	public sealed class TaskCondition_UpgradeAssistCardStar : IMessage<TaskCondition_UpgradeAssistCardStar>, IMessage, IEquatable<TaskCondition_UpgradeAssistCardStar>, IDeepCloneable<TaskCondition_UpgradeAssistCardStar>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UpgradeAssistCardStar> _parser = new MessageParser<TaskCondition_UpgradeAssistCardStar>(() => new TaskCondition_UpgradeAssistCardStar());

		private UnknownFieldSet _unknownFields;

		public const int StarFieldNumber = 1;

		private int star_;

		public const int AssistCardIdFieldNumber = 2;

		private int assistCardId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UpgradeAssistCardStar> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar.Descriptor;

		[DebuggerNonUserCode]
		public int Star
		{
			get
			{
				return star_;
			}
			set
			{
				star_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AssistCardId
		{
			get
			{
				return assistCardId_;
			}
			set
			{
				assistCardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UpgradeAssistCardStar()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UpgradeAssistCardStar(TaskCondition_UpgradeAssistCardStar other)
			: this()
		{
			star_ = other.star_;
			assistCardId_ = other.assistCardId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UpgradeAssistCardStar Clone()
		{
			return new TaskCondition_UpgradeAssistCardStar(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).Equals((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(other as TaskCondition_UpgradeAssistCardStar));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UpgradeAssistCardStar other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 7 : 1);
					break;
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).Star != ((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(other)).Star) ? 4 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(1) != 0;
				case 0:
					num = ((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId == ((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(other)).AssistCardId) ? 3 : 6);
					break;
				case 3:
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
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).Star.GetHashCode();
					goto IL_00dd;
				case 3:
					num2 ^= ((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId.GetHashCode();
					goto IL_00c7;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c7;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).Star != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00dd;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00c7:
					num = 2;
					continue;
					IL_00dd:
					num = 5;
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId));
					break;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId != 0)
					{
						num = 3;
						continue;
					}
					break;
				default:
					if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).Star != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0036;
				case 2:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).Star));
						goto IL_0036;
					}
					IL_0036:
					num = 5;
					continue;
				}
				num = 0;
			}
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
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).Star != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId))));
					goto IL_0104;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0104;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).Star));
						goto IL_0026;
					}
					IL_0026:
					num = 4;
					continue;
					IL_0104:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_UpgradeAssistCardStar other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_95_default;
			__obf_state_95_default:
				if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(other)).Star != 0)
				{
					goto __obf_state_95_1;
				}
				goto IL_0069;
			__obf_state_95_0:
				((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId = (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(other)).AssistCardId);
				goto IL_0061;
			__obf_state_95_1:
				((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).Star = (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(other)).Star);
				goto IL_0069;
			__obf_state_95_2:
				if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(other)).AssistCardId != 0)
				{
					goto __obf_state_95_0;
				}
				goto IL_0061;
			__obf_state_95_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0069:
				goto __obf_state_95_2;
			IL_0061:
				goto __obf_state_95_3;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 == (uint)16) ? 4 : 1);
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).Star = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 5 : 2);
						continue;
					case 4:
						((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

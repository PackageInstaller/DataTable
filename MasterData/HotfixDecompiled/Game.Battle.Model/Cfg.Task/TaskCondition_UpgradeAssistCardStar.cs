namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_UpgradeAssistCardStar.Descriptor;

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
			return ((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).Equals((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(other as TaskCondition_UpgradeAssistCardStar));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UpgradeAssistCardStar other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId != ((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(other)).AssistCardId) ? 6 : 3);
					break;
				case 0:
					num = ((other != this) ? 5 : 1);
					break;
				case 5:
					num = ((((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).Star == ((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(other)).Star) ? 2 : 4);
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b9;
				case 3:
					num2 ^= ((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId.GetHashCode();
					goto IL_00b9;
				case 1:
					num2 ^= ((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).Star.GetHashCode();
					goto IL_0088;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).Star != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0088;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00b9:
					num = 0;
					continue;
					IL_0088:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId));
					goto IL_005e;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					if (((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_005e;
				default:
					if (((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).Star != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).Star));
						break;
					}
					IL_005e:
					num = 3;
					continue;
				}
				num = 1;
			}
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
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).Star))));
					goto IL_00fe;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId));
					goto IL_00d9;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).Star != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00fe;
				case 1:
					{
						if (((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00d9;
					}
					IL_00d9:
					num = 5;
					continue;
					IL_00fe:
					num = 1;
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
						goto __obf_state_299_default;
			__obf_state_299_default:
				if (((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(other)).Star != 0)
				{
					goto __obf_state_299_2;
				}
				goto IL_0090;
			__obf_state_299_2:
				((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).Star = (((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(other)).Star);
				goto IL_0090;
			__obf_state_299_1:
				((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId = (((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(other)).AssistCardId);
				goto IL_009b;
			__obf_state_299_4:
				if (((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(other)).AssistCardId != 0)
				{
					goto __obf_state_299_1;
				}
				goto IL_009b;
			__obf_state_299_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0090:
				goto __obf_state_299_4;
			IL_009b:
				goto __obf_state_299_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 1:
						((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).Star = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 0 : 3);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(this)).AssistCardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

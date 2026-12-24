namespace Cfg.Taskconf
{
	public sealed class TaskCondition_ClientActionGuide : IMessage<TaskCondition_ClientActionGuide>, IMessage, IEquatable<TaskCondition_ClientActionGuide>, IDeepCloneable<TaskCondition_ClientActionGuide>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ClientActionGuide> _parser = new MessageParser<TaskCondition_ClientActionGuide>(() => new TaskCondition_ClientActionGuide());

		private UnknownFieldSet _unknownFields;

		public const int GuideIDFieldNumber = 1;

		private int guideID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ClientActionGuide> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[51];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_ClientActionGuide.Descriptor;

		[DebuggerNonUserCode]
		public int GuideID
		{
			get
			{
				return guideID_;
			}
			set
			{
				guideID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionGuide()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionGuide(TaskCondition_ClientActionGuide other)
			: this()
		{
			guideID_ = other.guideID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionGuide Clone()
		{
			return new TaskCondition_ClientActionGuide(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_ClientActionGuide)(this)).Equals((TaskCondition_ClientActionGuide)(other as TaskCondition_ClientActionGuide));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ClientActionGuide other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((((TaskCondition_ClientActionGuide)(this)).GuideID == ((TaskCondition_ClientActionGuide)(other)).GuideID) ? 2 : 0);
					break;
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
				case 2:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((TaskCondition_ClientActionGuide)(this)).GuideID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006c;
				case 2:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_ClientActionGuide)(this)).GuideID.GetHashCode()));
					goto IL_006c;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_006c:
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
						goto __obf_state_136_default;
			__obf_state_136_default:
				if (((TaskCondition_ClientActionGuide)(this)).GuideID != 0)
				{
					goto __obf_state_136_1;
				}
				goto IL_005a;
			__obf_state_136_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_136_0:
				if (_unknownFields != null)
				{
					goto __obf_state_136_3;
				}
				return;
			__obf_state_136_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ClientActionGuide)(this)).GuideID));
					goto IL_005a;
				}
			IL_005a:
				goto __obf_state_136_0;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_ClientActionGuide)(this)).GuideID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_ClientActionGuide)(this)).GuideID));
						goto IL_0026;
					}
					IL_0026:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ClientActionGuide other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_137_default;
			__obf_state_137_1:
				((TaskCondition_ClientActionGuide)(this)).GuideID = (((TaskCondition_ClientActionGuide)(other)).GuideID);
				goto IL_0044;
			__obf_state_137_default:
				if (((TaskCondition_ClientActionGuide)(other)).GuideID != 0)
				{
					goto __obf_state_137_1;
				}
				goto IL_0044;
			__obf_state_137_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_137_0;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((TaskCondition_ClientActionGuide)(this)).GuideID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}

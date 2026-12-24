namespace Cfg.Taskconf
{
	public sealed class TaskCondition_DefeatStreamer : IMessage<TaskCondition_DefeatStreamer>, IMessage, IEquatable<TaskCondition_DefeatStreamer>, IDeepCloneable<TaskCondition_DefeatStreamer>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_DefeatStreamer> _parser = new MessageParser<TaskCondition_DefeatStreamer>(() => new TaskCondition_DefeatStreamer());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int IpidFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipid_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_DefeatStreamer> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[46];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_DefeatStreamer.Descriptor;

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
		public global::Cfg.IpCharacter.IPCharacterEnum Ipid
		{
			get
			{
				return ipid_;
			}
			set
			{
				ipid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_DefeatStreamer()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_DefeatStreamer(TaskCondition_DefeatStreamer other)
			: this()
		{
			cnt_ = other.cnt_;
			ipid_ = other.ipid_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_DefeatStreamer Clone()
		{
			return new TaskCondition_DefeatStreamer(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Equals((Cfg.Taskconf.TaskCondition_DefeatStreamer)(other as TaskCondition_DefeatStreamer));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_DefeatStreamer other)
		{
			int num = ((other != null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Ipid != ((Cfg.Taskconf.TaskCondition_DefeatStreamer)(other)).Ipid) ? 2 : 7);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_DefeatStreamer)(other)).Cnt) ? 0 : 4);
					break;
				case 6:
					num = ((other != this) ? 3 : 1);
					break;
				case 7:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0073;
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Ipid.GetHashCode();
					goto IL_0073;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Cnt.GetHashCode();
						goto IL_002e;
					}
					IL_002e:
					num = 3;
					continue;
					IL_0073:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Ipid));
					break;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					break;
				default:
					if (((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0029;
				case 5:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Cnt));
						goto IL_0029;
					}
					IL_0029:
					num = 4;
					continue;
				}
				num = 3;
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
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0095;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Ipid));
					goto IL_003b;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_003b;
				case 5:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Cnt));
						goto IL_0095;
					}
					IL_0095:
					num = 3;
					continue;
					IL_003b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_DefeatStreamer other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_129_default;
			__obf_state_129_3:
				((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Taskconf.TaskCondition_DefeatStreamer)(other)).Ipid);
				goto IL_0024;
			__obf_state_129_1:
				if (((Cfg.Taskconf.TaskCondition_DefeatStreamer)(other)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_129_3;
				}
				goto IL_0024;
			__obf_state_129_0:
				((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_DefeatStreamer)(other)).Cnt);
				goto IL_0088;
			__obf_state_129_default:
				if (((Cfg.Taskconf.TaskCondition_DefeatStreamer)(other)).Cnt != 0)
				{
					goto __obf_state_129_0;
				}
				goto IL_0088;
			__obf_state_129_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0088:
				goto __obf_state_129_1;
			IL_0024:
				goto __obf_state_129_2;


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
					case 0:
						num = ((num2 == (uint)16) ? 5 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)8) ? 4 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Taskconf.TaskCondition_DefeatStreamer)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}

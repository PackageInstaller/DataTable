namespace Cfg.Task
{
	public sealed class TaskCondition_GloryMemoryTower : IMessage<TaskCondition_GloryMemoryTower>, IMessage, IEquatable<TaskCondition_GloryMemoryTower>, IDeepCloneable<TaskCondition_GloryMemoryTower>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryTower> _parser = new MessageParser<TaskCondition_GloryMemoryTower>(() => new TaskCondition_GloryMemoryTower());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int IpIdFieldNumber = 2;

		private int ipId_;

		public const int TeamIdFieldNumber = 3;

		private int teamId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryTower> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[55];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GloryMemoryTower.Descriptor;

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryTower()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryTower(TaskCondition_GloryMemoryTower other)
			: this()
		{
			level_ = other.level_;
			ipId_ = other.ipId_;
			teamId_ = other.teamId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryTower Clone()
		{
			return new TaskCondition_GloryMemoryTower(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).Equals((Cfg.Task.TaskCondition_GloryMemoryTower)(other as TaskCondition_GloryMemoryTower));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryTower other)
		{
			int num = ((other != null) ? 3 : 9);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).IpId == ((Cfg.Task.TaskCondition_GloryMemoryTower)(other)).IpId) ? 1 : 0);
					break;
				case 8:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).Level != ((Cfg.Task.TaskCondition_GloryMemoryTower)(other)).Level) ? 2 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).TeamId == ((Cfg.Task.TaskCondition_GloryMemoryTower)(other)).TeamId) ? 7 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 8 : 6);
					break;
				case 7:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).TeamId.GetHashCode();
					goto IL_005c;
				case 1:
					num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).Level.GetHashCode();
					goto IL_0093;
				case 2:
					if (((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).IpId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0103;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).IpId.GetHashCode();
					goto IL_0103;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0093;
				case 6:
					{
						if (((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).TeamId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_005c;
					}
					IL_0093:
					num = 2;
					continue;
					IL_005c:
					num = 4;
					continue;
					IL_0103:
					num = 6;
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
						goto __obf_state_348_default;
			__obf_state_348_2:
				if (_unknownFields != null)
				{
					goto __obf_state_348_3;
				}
				return;
			__obf_state_348_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).TeamId));
				goto IL_0031;
			__obf_state_348_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).Level));
				goto IL_0129;
			__obf_state_348_1:
				if (((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).IpId != 0)
				{
					goto __obf_state_348_7;
				}
				goto IL_0134;
			__obf_state_348_default:
				if (((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).Level != 0)
				{
					goto __obf_state_348_6;
				}
				goto IL_0129;
			__obf_state_348_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).IpId));
				goto IL_0134;
			__obf_state_348_0:
				if (((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).TeamId != 0)
				{
					goto __obf_state_348_4;
				}
				goto IL_0031;
			__obf_state_348_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0031:
				goto __obf_state_348_2;
			IL_0134:
				goto __obf_state_348_0;
			IL_0129:
				goto __obf_state_348_1;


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
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ba;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).IpId));
					goto IL_00ba;
				case 0:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).Level));
					goto IL_015d;
				case 2:
					if (((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).TeamId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0097;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).Level != 0)
					{
						num = 4;
						continue;
					}
					goto IL_015d;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).TeamId));
						goto IL_0097;
					}
					IL_0097:
					num = 0;
					continue;
					IL_015d:
					num = 1;
					continue;
					IL_00ba:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GloryMemoryTower other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_349_default;
			__obf_state_349_default:
				if (((Cfg.Task.TaskCondition_GloryMemoryTower)(other)).Level != 0)
				{
					goto __obf_state_349_2;
				}
				goto IL_0065;
			__obf_state_349_4:
				if (((Cfg.Task.TaskCondition_GloryMemoryTower)(other)).TeamId != 0)
				{
					goto __obf_state_349_1;
				}
				goto IL_009c;
			__obf_state_349_2:
				((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).Level = (((Cfg.Task.TaskCondition_GloryMemoryTower)(other)).Level);
				goto IL_0065;
			__obf_state_349_3:
				if (((Cfg.Task.TaskCondition_GloryMemoryTower)(other)).IpId != 0)
				{
					goto __obf_state_349_6;
				}
				goto IL_00bf;
			__obf_state_349_1:
				((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).TeamId = (((Cfg.Task.TaskCondition_GloryMemoryTower)(other)).TeamId);
				goto IL_009c;
			__obf_state_349_6:
				((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).IpId = (((Cfg.Task.TaskCondition_GloryMemoryTower)(other)).IpId);
				goto IL_00bf;
			__obf_state_349_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00bf:
				goto __obf_state_349_4;
			IL_0065:
				goto __obf_state_349_3;
			IL_009c:
				goto __obf_state_349_5;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 7:
						num = ((num2 != (uint)16) ? 6 : 2);
						continue;
					case 2:
						((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 7);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Task.TaskCondition_GloryMemoryTower)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 1);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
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

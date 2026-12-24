namespace Cfg.Taskconf
{
	public sealed class TaskCondition_GloryMemoryTower : IMessage<TaskCondition_GloryMemoryTower>, IMessage, IEquatable<TaskCondition_GloryMemoryTower>, IDeepCloneable<TaskCondition_GloryMemoryTower>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryTower> _parser = new MessageParser<TaskCondition_GloryMemoryTower>(() => new TaskCondition_GloryMemoryTower());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int IpIdFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int TeamIdFieldNumber = 3;

		private int teamId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryTower> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[55];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GloryMemoryTower.Descriptor;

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
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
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
			return ((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).Equals((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(other as TaskCondition_GloryMemoryTower));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryTower other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).Level == ((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(other)).Level) ? 8 : 6);
					break;
				case 8:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).IpId != ((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(other)).IpId) ? 9 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).TeamId != ((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(other)).TeamId) ? 3 : 4);
					break;
				case 7:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 7 : 5);
					break;
				case 4:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).Level.GetHashCode();
					goto IL_010a;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).TeamId.GetHashCode();
					goto IL_007f;
				case 7:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).IpId.GetHashCode();
					goto IL_0122;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_010a;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).TeamId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_007f;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 7;
						continue;
					}
					goto IL_0122;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_007f:
					num = 1;
					continue;
					IL_010a:
					num = 5;
					continue;
					IL_0122:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				default:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0063;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).IpId));
					break;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).TeamId));
					goto IL_00f9;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).TeamId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00f9;
				case 6:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).Level));
						goto IL_0063;
					}
					IL_0063:
					num = 6;
					continue;
					IL_00f9:
					num = 0;
					continue;
				}
				num = 5;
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
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0036;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).Level))));
					goto IL_0036;
				case 6:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_013b;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).TeamId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0175;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).IpId))));
					goto IL_013b;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).TeamId));
						goto IL_0175;
					}
					IL_0175:
					num = 4;
					continue;
					IL_0036:
					num = 6;
					continue;
					IL_013b:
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
						goto __obf_state_142_default;
			__obf_state_142_1:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(other)).TeamId != 0)
				{
					goto __obf_state_142_6;
				}
				goto IL_0099;
			__obf_state_142_5:
				((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).Level = (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(other)).Level);
				goto IL_00d3;
			__obf_state_142_0:
				((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(other)).IpId);
				goto IL_00e9;
			__obf_state_142_6:
				((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).TeamId = (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(other)).TeamId);
				goto IL_0099;
			__obf_state_142_default:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(other)).Level != 0)
				{
					goto __obf_state_142_5;
				}
				goto IL_00d3;
			__obf_state_142_2:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_142_0;
				}
				goto IL_00e9;
			__obf_state_142_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0099:
				goto __obf_state_142_4;
			IL_00e9:
				goto __obf_state_142_1;
			IL_00d3:
				goto __obf_state_142_2;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 7 : 2);
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						num = ((num2 == (uint)16) ? 1 : 6);
						continue;
					case 6:
						num = ((num2 == (uint)(24)) ? 0 : 3);
						continue;
					case 0:
						((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

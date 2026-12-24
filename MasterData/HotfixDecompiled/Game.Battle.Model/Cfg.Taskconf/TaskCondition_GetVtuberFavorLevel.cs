namespace Cfg.Taskconf
{
	public sealed class TaskCondition_GetVtuberFavorLevel : IMessage<TaskCondition_GetVtuberFavorLevel>, IMessage, IEquatable<TaskCondition_GetVtuberFavorLevel>, IDeepCloneable<TaskCondition_GetVtuberFavorLevel>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GetVtuberFavorLevel> _parser = new MessageParser<TaskCondition_GetVtuberFavorLevel>(() => new TaskCondition_GetVtuberFavorLevel());

		private UnknownFieldSet _unknownFields;

		public const int FavorLevelFieldNumber = 1;

		private int favorLevel_;

		public const int IpIdFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GetVtuberFavorLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel.Descriptor;

		[DebuggerNonUserCode]
		public int FavorLevel
		{
			get
			{
				return favorLevel_;
			}
			set
			{
				favorLevel_ = value;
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
		public TaskCondition_GetVtuberFavorLevel()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetVtuberFavorLevel(TaskCondition_GetVtuberFavorLevel other)
			: this()
		{
			favorLevel_ = other.favorLevel_;
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetVtuberFavorLevel Clone()
		{
			return new TaskCondition_GetVtuberFavorLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).Equals((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(other as TaskCondition_GetVtuberFavorLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetVtuberFavorLevel other)
		{
			int num = ((other != null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel == ((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(other)).FavorLevel) ? 2 : 5);
					break;
				case 7:
					num = ((other == this) ? 4 : 1);
					break;
				case 4:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).IpId != ((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(other)).IpId) ? 6 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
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
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).IpId.GetHashCode()));
					goto IL_005d;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel.GetHashCode();
					goto IL_0098;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_005d;
				default:
					{
						num2 = 1;
						if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0098;
					}
					IL_005d:
					num = 0;
					continue;
					IL_0098:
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
						goto __obf_state_57_default;
			__obf_state_57_4:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_57_1;
				}
				goto IL_00df;
			__obf_state_57_0:
				if (_unknownFields != null)
				{
					goto __obf_state_57_5;
				}
				return;
			__obf_state_57_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_57_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).IpId));
				goto IL_00df;
			__obf_state_57_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel));
				goto IL_0096;
			__obf_state_57_default:
				{
					if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel != 0)
					{
						goto __obf_state_57_2;
					}
					goto IL_0096;
				}
			IL_0096:
				goto __obf_state_57_4;
			IL_00df:
				goto __obf_state_57_0;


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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).IpId))));
					goto IL_00d1;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00dc;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel));
					goto IL_00dc;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_00d1;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00dc:
					num = 1;
					continue;
					IL_00d1:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GetVtuberFavorLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_58_default;
			__obf_state_58_default:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(other)).FavorLevel != 0)
				{
					goto __obf_state_58_4;
				}
				goto IL_0058;
			__obf_state_58_0:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_58_2;
				}
				goto IL_0024;
			__obf_state_58_4:
				((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel = (((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(other)).FavorLevel);
				goto IL_0058;
			__obf_state_58_2:
				((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(other)).IpId);
				goto IL_0024;
			__obf_state_58_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_58_0;
			IL_0024:
				goto __obf_state_58_3;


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
					case 0:
						((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}

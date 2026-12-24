namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GetVtuberFavorLevel.Descriptor;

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
			return ((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).Equals((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(other as TaskCondition_GetVtuberFavorLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetVtuberFavorLevel other)
		{
			int num = ((other == null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).IpId != ((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(other)).IpId) ? 1 : 7);
					break;
				case 3:
					num = ((((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel != ((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(other)).FavorLevel) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 3 : 5);
					break;
				case 7:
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
					num2 ^= ((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel.GetHashCode();
					goto IL_0026;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).IpId.GetHashCode()));
					goto IL_0036;
				case 2:
					{
						if (((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 1;
							continue;
						}
						goto IL_0036;
					}
					IL_0026:
					num = 2;
					continue;
					IL_0036:
					num = 3;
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
						goto __obf_state_267_default;
			__obf_state_267_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).IpId));
				goto IL_007b;
			__obf_state_267_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_267_0:
				if (_unknownFields != null)
				{
					goto __obf_state_267_4;
				}
				return;
			__obf_state_267_default:
				if (((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel != 0)
				{
					goto __obf_state_267_5;
				}
				goto IL_009d;
			__obf_state_267_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel));
				goto IL_009d;
			__obf_state_267_2:
				{
					if (((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						goto __obf_state_267_1;
					}
					goto IL_007b;
				}
			IL_009d:
				goto __obf_state_267_2;
			IL_007b:
				goto __obf_state_267_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a1;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel))));
					goto IL_00a1;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).IpId))));
					goto IL_0041;
				case 2:
					if (((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0041;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00a1:
					num = 2;
					continue;
					IL_0041:
					num = 0;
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
						goto __obf_state_268_default;
			__obf_state_268_default:
				if (((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(other)).FavorLevel != 0)
				{
					goto __obf_state_268_2;
				}
				goto IL_0098;
			__obf_state_268_0:
				if (((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_268_4;
				}
				goto IL_0078;
			__obf_state_268_2:
				((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel = (((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(other)).FavorLevel);
				goto IL_0098;
			__obf_state_268_4:
				((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(other)).IpId);
				goto IL_0078;
			__obf_state_268_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_268_0;
			IL_0078:
				goto __obf_state_268_3;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).FavorLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 5 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}

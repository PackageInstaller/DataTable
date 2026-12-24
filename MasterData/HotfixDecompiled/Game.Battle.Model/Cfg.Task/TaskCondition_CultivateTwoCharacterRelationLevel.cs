namespace Cfg.Task
{
	public sealed class TaskCondition_CultivateTwoCharacterRelationLevel : IMessage<TaskCondition_CultivateTwoCharacterRelationLevel>, IMessage, IEquatable<TaskCondition_CultivateTwoCharacterRelationLevel>, IDeepCloneable<TaskCondition_CultivateTwoCharacterRelationLevel>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateTwoCharacterRelationLevel> _parser = new MessageParser<TaskCondition_CultivateTwoCharacterRelationLevel>(() => new TaskCondition_CultivateTwoCharacterRelationLevel());

		private UnknownFieldSet _unknownFields;

		public const int RelationLevelFieldNumber = 1;

		private int relationLevel_;

		public const int IpIdAFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipIdA_;

		public const int IpIdBFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum ipIdB_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateTwoCharacterRelationLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[37];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel.Descriptor;

		[DebuggerNonUserCode]
		public int RelationLevel
		{
			get
			{
				return relationLevel_;
			}
			set
			{
				relationLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpIdA
		{
			get
			{
				return ipIdA_;
			}
			set
			{
				ipIdA_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpIdB
		{
			get
			{
				return ipIdB_;
			}
			set
			{
				ipIdB_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateTwoCharacterRelationLevel()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateTwoCharacterRelationLevel(TaskCondition_CultivateTwoCharacterRelationLevel other)
			: this()
		{
			relationLevel_ = other.relationLevel_;
			ipIdA_ = other.ipIdA_;
			ipIdB_ = other.ipIdB_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateTwoCharacterRelationLevel Clone()
		{
			return new TaskCondition_CultivateTwoCharacterRelationLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).Equals((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(other as TaskCondition_CultivateTwoCharacterRelationLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateTwoCharacterRelationLevel other)
		{
			int num = ((other != null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB != ((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdB) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA != ((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdA) ? 5 : 2);
					break;
				case 8:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 8 : 9);
					break;
				case 9:
					num = ((((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel == ((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).RelationLevel) ? 3 : 6);
					break;
				case 0:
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
					num2 ^= ((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB.GetHashCode();
					goto IL_0075;
				case 6:
					num2 ^= ((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA.GetHashCode();
					goto IL_00ba;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0075;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_006d;
				case 3:
					if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_00ba;
				case 5:
					{
						num2 ^= ((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel.GetHashCode();
						goto IL_006d;
					}
					IL_00ba:
					num = 4;
					continue;
					IL_006d:
					num = 3;
					continue;
					IL_0075:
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
						goto __obf_state_314_default;
			__obf_state_314_default:
				if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel != 0)
				{
					goto __obf_state_314_0;
				}
				goto IL_00cd;
			__obf_state_314_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_314_2:
				if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_314_5;
				}
				goto IL_011e;
			__obf_state_314_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA));
				goto IL_00a8;
			__obf_state_314_6:
				if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_314_1;
				}
				goto IL_00a8;
			__obf_state_314_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB));
				goto IL_011e;
			__obf_state_314_7:
				if (_unknownFields != null)
				{
					goto __obf_state_314_3;
				}
				return;
			__obf_state_314_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel));
					goto IL_00cd;
				}
			IL_00a8:
				goto __obf_state_314_2;
			IL_00cd:
				goto __obf_state_314_6;
			IL_011e:
				goto __obf_state_314_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB))));
					goto IL_00b1;
				case 7:
					if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_00cb;
				case 2:
					if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_00b1;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel != 0)
					{
						num = 0;
						continue;
					}
					goto IL_009b;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel));
					goto IL_009b;
				case 6:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA));
						goto IL_00cb;
					}
					IL_00b1:
					num = 5;
					continue;
					IL_009b:
					num = 7;
					continue;
					IL_00cb:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateTwoCharacterRelationLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_315_default;
			__obf_state_315_0:
				if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdB != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_315_1;
				}
				goto IL_0065;
			__obf_state_315_6:
				if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdA != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_315_4;
				}
				goto IL_008d;
			__obf_state_315_default:
				if (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).RelationLevel != 0)
				{
					goto __obf_state_315_3;
				}
				goto IL_0082;
			__obf_state_315_4:
				((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdA);
				goto IL_008d;
			__obf_state_315_1:
				((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdB);
				goto IL_0065;
			__obf_state_315_3:
				((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel = (((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).RelationLevel);
				goto IL_0082;
			__obf_state_315_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0082:
				goto __obf_state_315_6;
			IL_0065:
				goto __obf_state_315_5;
			IL_008d:
				goto __obf_state_315_0;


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
						num = 4;
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 7:
						((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)16) ? 2 : 6);
						continue;
					case 6:
						num = ((num2 != (uint)(24)) ? 0 : 7);
						continue;
					}
					break;
				}
			}
		}
	}
}

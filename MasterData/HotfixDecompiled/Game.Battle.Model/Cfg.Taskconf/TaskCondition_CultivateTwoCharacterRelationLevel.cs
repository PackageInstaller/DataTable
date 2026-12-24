namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((-1712765078), (1712765111))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).Equals((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(other as TaskCondition_CultivateTwoCharacterRelationLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateTwoCharacterRelationLevel other)
		{
			int num = ((other == null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel == ((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).RelationLevel) ? 9 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((other != this) ? 7 : 5);
					break;
				case 9:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA == ((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdA) ? 8 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB == ((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdB) ? 3 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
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
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel != 0)
					{
						num = 0;
						continue;
					}
					goto IL_009e;
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel.GetHashCode();
					goto IL_009e;
				case 5:
					num2 ^= ((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA.GetHashCode();
					goto IL_00d9;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_00a9;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_00d9;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB.GetHashCode()));
						goto IL_00a9;
					}
					IL_009e:
					num = 3;
					continue;
					IL_00a9:
					num = 7;
					continue;
					IL_00d9:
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
						goto __obf_state_104_default;
			__obf_state_104_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel != 0)
				{
					goto __obf_state_104_5;
				}
				goto IL_0121;
			__obf_state_104_7:
				if (_unknownFields != null)
				{
					goto __obf_state_104_6;
				}
				return;
			__obf_state_104_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_104_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA));
				goto IL_00ba;
			__obf_state_104_2:
				if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_104_0;
				}
				goto IL_00af;
			__obf_state_104_3:
				if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_104_1;
				}
				goto IL_00ba;
			__obf_state_104_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel));
				goto IL_0121;
			__obf_state_104_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB));
					goto IL_00af;
				}
			IL_0121:
				goto __obf_state_104_3;
			IL_00af:
				goto __obf_state_104_7;
			IL_00ba:
				goto __obf_state_104_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_0157;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel))));
					goto IL_0036;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0036;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA));
					goto IL_0157;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB))));
					goto IL_002e;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_002e;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0036:
					num = 7;
					continue;
					IL_002e:
					num = 0;
					continue;
					IL_0157:
					num = 1;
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
						goto __obf_state_105_default;
			__obf_state_105_1:
				if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdB != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_105_0;
				}
				goto IL_008c;
			__obf_state_105_3:
				((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdA);
				goto IL_0043;
			__obf_state_105_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).RelationLevel != 0)
				{
					goto __obf_state_105_2;
				}
				goto IL_0081;
			__obf_state_105_2:
				((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel = (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).RelationLevel);
				goto IL_0081;
			__obf_state_105_6:
				if (((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdA != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_105_3;
				}
				goto IL_0043;
			__obf_state_105_0:
				((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(other)).IpIdB);
				goto IL_008c;
			__obf_state_105_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008c:
				goto __obf_state_105_5;
			IL_0081:
				goto __obf_state_105_6;
			IL_0043:
				goto __obf_state_105_1;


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
					case 7:
						((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdB = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 6);
						continue;
					case 6:
						num = ((num2 == (uint)16) ? 5 : 2);
						continue;
					case 5:
						((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).IpIdA = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(this)).RelationLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 0 : 7);
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Taskconf
{
	public sealed class TaskCondition_StatusCharacterPressure : IMessage<TaskCondition_StatusCharacterPressure>, IMessage, IEquatable<TaskCondition_StatusCharacterPressure>, IDeepCloneable<TaskCondition_StatusCharacterPressure>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_StatusCharacterPressure> _parser = new MessageParser<TaskCondition_StatusCharacterPressure>(() => new TaskCondition_StatusCharacterPressure());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int PressurePercentFieldNumber = 2;

		private int pressurePercent_;

		public const int ScriptIDFieldNumber = 3;

		private int scriptID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_StatusCharacterPressure> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[73];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_StatusCharacterPressure.Descriptor;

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
		public int PressurePercent
		{
			get
			{
				return pressurePercent_;
			}
			set
			{
				pressurePercent_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_StatusCharacterPressure()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_StatusCharacterPressure(TaskCondition_StatusCharacterPressure other)
			: this()
		{
			ipId_ = other.ipId_;
			pressurePercent_ = other.pressurePercent_;
			scriptID_ = other.scriptID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_StatusCharacterPressure Clone()
		{
			return new TaskCondition_StatusCharacterPressure(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_StatusCharacterPressure)(this)).Equals((TaskCondition_StatusCharacterPressure)(other as TaskCondition_StatusCharacterPressure));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_StatusCharacterPressure other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 0 : 9);
					break;
				case 0:
					num = ((((TaskCondition_StatusCharacterPressure)(this)).IpId != ((TaskCondition_StatusCharacterPressure)(other)).IpId) ? 7 : 6);
					break;
				case 6:
					num = ((((TaskCondition_StatusCharacterPressure)(this)).PressurePercent != ((TaskCondition_StatusCharacterPressure)(other)).PressurePercent) ? 5 : 4);
					break;
				case 4:
					num = ((((TaskCondition_StatusCharacterPressure)(this)).ScriptID != ((TaskCondition_StatusCharacterPressure)(other)).ScriptID) ? 8 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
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
				case 5:
					num2 ^= ((TaskCondition_StatusCharacterPressure)(this)).IpId.GetHashCode();
					goto IL_002e;
				case 6:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_StatusCharacterPressure)(this)).ScriptID.GetHashCode()));
					goto IL_00f3;
				case 4:
					if (((TaskCondition_StatusCharacterPressure)(this)).ScriptID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00f3;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((TaskCondition_StatusCharacterPressure)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 2:
					num2 ^= ((TaskCondition_StatusCharacterPressure)(this)).PressurePercent.GetHashCode();
					goto IL_009c;
				case 7:
					if (((TaskCondition_StatusCharacterPressure)(this)).PressurePercent != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009c;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_009c:
					num = 4;
					continue;
					IL_00f3:
					num = 0;
					continue;
					IL_002e:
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
						goto __obf_state_174_default;
			__obf_state_174_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_StatusCharacterPressure)(this)).PressurePercent));
				goto IL_00c7;
			__obf_state_174_7:
				if (((TaskCondition_StatusCharacterPressure)(this)).PressurePercent != 0)
				{
					goto __obf_state_174_6;
				}
				goto IL_00c7;
			__obf_state_174_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((TaskCondition_StatusCharacterPressure)(this)).IpId));
				goto IL_0059;
			__obf_state_174_0:
				if (((TaskCondition_StatusCharacterPressure)(this)).ScriptID != 0)
				{
					goto __obf_state_174_2;
				}
				goto IL_0061;
			__obf_state_174_5:
				if (_unknownFields != null)
				{
					goto __obf_state_174_3;
				}
				return;
			__obf_state_174_default:
				if (((TaskCondition_StatusCharacterPressure)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_174_4;
				}
				goto IL_0059;
			__obf_state_174_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_StatusCharacterPressure)(this)).ScriptID));
				goto IL_0061;
			__obf_state_174_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00c7:
				goto __obf_state_174_0;
			IL_0061:
				goto __obf_state_174_5;
			IL_0059:
				goto __obf_state_174_7;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_StatusCharacterPressure)(this)).ScriptID));
					goto IL_0031;
				case 6:
					if (((TaskCondition_StatusCharacterPressure)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 3:
					if (((TaskCondition_StatusCharacterPressure)(this)).PressurePercent != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005f;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((TaskCondition_StatusCharacterPressure)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_00a0;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_StatusCharacterPressure)(this)).PressurePercent))));
					goto IL_005f;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((TaskCondition_StatusCharacterPressure)(this)).IpId))));
						goto IL_00a0;
					}
					IL_00a0:
					num = 3;
					continue;
					IL_0031:
					num = 7;
					continue;
					IL_005f:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_StatusCharacterPressure other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_175_default;
			__obf_state_175_3:
				if (((TaskCondition_StatusCharacterPressure)(other)).ScriptID != 0)
				{
					goto __obf_state_175_2;
				}
				goto IL_0085;
			__obf_state_175_default:
				if (((TaskCondition_StatusCharacterPressure)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_175_5;
				}
				goto IL_003e;
			__obf_state_175_2:
				((TaskCondition_StatusCharacterPressure)(this)).ScriptID = (((TaskCondition_StatusCharacterPressure)(other)).ScriptID);
				goto IL_0085;
			__obf_state_175_1:
				((TaskCondition_StatusCharacterPressure)(this)).PressurePercent = (((TaskCondition_StatusCharacterPressure)(other)).PressurePercent);
				goto IL_007d;
			__obf_state_175_4:
				if (((TaskCondition_StatusCharacterPressure)(other)).PressurePercent != 0)
				{
					goto __obf_state_175_1;
				}
				goto IL_007d;
			__obf_state_175_5:
				((TaskCondition_StatusCharacterPressure)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((TaskCondition_StatusCharacterPressure)(other)).IpId);
				goto IL_003e;
			__obf_state_175_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007d:
				goto __obf_state_175_3;
			IL_0085:
				goto __obf_state_175_0;
			IL_003e:
				goto __obf_state_175_4;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 7:
						num = ((num2 != (uint)(24)) ? 5 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 0:
						((TaskCondition_StatusCharacterPressure)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((TaskCondition_StatusCharacterPressure)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						num = ((num2 == (uint)16) ? 6 : 7);
						continue;
					case 6:
						((TaskCondition_StatusCharacterPressure)(this)).PressurePercent = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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

namespace Cfg.Commoneffect
{
	public sealed class StoryVariablePair : IMessage<StoryVariablePair>, IMessage, IEquatable<StoryVariablePair>, IDeepCloneable<StoryVariablePair>, IBufferMessage
	{
		private static readonly MessageParser<StoryVariablePair> _parser = new MessageParser<StoryVariablePair>(() => new StoryVariablePair());

		private UnknownFieldSet _unknownFields;

		public const int StoryVarNameFieldNumber = 1;

		private global::Cfg.Dialogue.GlobalStoryFieldType storyVarName_;

		public const int ValueFieldNumber = 2;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryVariablePair> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Add((211491680), (-211491641))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.StoryVariablePair.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Dialogue.GlobalStoryFieldType StoryVarName
		{
			get
			{
				return storyVarName_;
			}
			set
			{
				storyVarName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StoryVariablePair()
		{
		}

		[DebuggerNonUserCode]
		public StoryVariablePair(StoryVariablePair other)
			: this()
		{
			storyVarName_ = other.storyVarName_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryVariablePair Clone()
		{
			return new StoryVariablePair(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.StoryVariablePair)(this)).Equals((Cfg.Commoneffect.StoryVariablePair)(other as StoryVariablePair));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryVariablePair other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Commoneffect.StoryVariablePair)(this)).StoryVarName == ((Cfg.Commoneffect.StoryVariablePair)(other)).StoryVarName) ? 7 : 3);
					break;
				case 7:
					num = ((((Cfg.Commoneffect.StoryVariablePair)(this)).Value == ((Cfg.Commoneffect.StoryVariablePair)(other)).Value) ? 0 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 1 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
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
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.StoryVariablePair)(this)).StoryVarName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_005a;
				case 0:
					if (((Cfg.Commoneffect.StoryVariablePair)(this)).Value != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009f;
				case 3:
					num2 ^= ((Cfg.Commoneffect.StoryVariablePair)(this)).StoryVarName.GetHashCode();
					goto IL_005a;
				case 1:
					num2 ^= ((Cfg.Commoneffect.StoryVariablePair)(this)).Value.GetHashCode();
					goto IL_009f;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_005a:
					num = 0;
					continue;
					IL_009f:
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
						goto __obf_state_1105_default;
			__obf_state_1105_0:
				if (((Cfg.Commoneffect.StoryVariablePair)(this)).Value != 0)
				{
					goto __obf_state_1105_1;
				}
				goto IL_0056;
			__obf_state_1105_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1105_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.StoryVariablePair)(this)).StoryVarName));
				goto IL_00cf;
			__obf_state_1105_default:
				if (((Cfg.Commoneffect.StoryVariablePair)(this)).StoryVarName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
				{
					goto __obf_state_1105_3;
				}
				goto IL_00cf;
			__obf_state_1105_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.StoryVariablePair)(this)).Value));
				goto IL_0056;
			__obf_state_1105_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1105_2;
					}
					return;
				}
			IL_0056:
				goto __obf_state_1105_5;
			IL_00cf:
				goto __obf_state_1105_0;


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
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.StoryVariablePair)(this)).Value));
					goto IL_004f;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.StoryVariablePair)(this)).StoryVarName))));
					goto IL_005f;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.StoryVariablePair)(this)).StoryVarName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_005f;
				case 0:
					{
						if (((Cfg.Commoneffect.StoryVariablePair)(this)).Value != 0)
						{
							num = 1;
							continue;
						}
						goto IL_004f;
					}
					IL_004f:
					num = 3;
					continue;
					IL_005f:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryVariablePair other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1106_default;
			__obf_state_1106_2:
				if (((Cfg.Commoneffect.StoryVariablePair)(other)).Value != 0)
				{
					goto __obf_state_1106_4;
				}
				goto IL_0038;
			__obf_state_1106_default:
				if (((Cfg.Commoneffect.StoryVariablePair)(other)).StoryVarName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
				{
					goto __obf_state_1106_3;
				}
				goto IL_0028;
			__obf_state_1106_4:
				((Cfg.Commoneffect.StoryVariablePair)(this)).Value = (((Cfg.Commoneffect.StoryVariablePair)(other)).Value);
				goto IL_0038;
			__obf_state_1106_3:
				((Cfg.Commoneffect.StoryVariablePair)(this)).StoryVarName = (Cfg.Dialogue.GlobalStoryFieldType)((int)((Cfg.Commoneffect.StoryVariablePair)(other)).StoryVarName);
				goto IL_0028;
			__obf_state_1106_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_1106_0;
			IL_0028:
				goto __obf_state_1106_2;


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
						num = 4;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 != (uint)16) ? 1 : 0);
						continue;
					case 0:
						((Cfg.Commoneffect.StoryVariablePair)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Commoneffect.StoryVariablePair)(this)).StoryVarName = (Cfg.Dialogue.GlobalStoryFieldType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}

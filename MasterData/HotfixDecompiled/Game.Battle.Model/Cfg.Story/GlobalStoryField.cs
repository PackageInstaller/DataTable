namespace Cfg.Story
{
	public sealed class GlobalStoryField : IMessage<GlobalStoryField>, IMessage, IEquatable<GlobalStoryField>, IDeepCloneable<GlobalStoryField>, IBufferMessage
	{
		private static readonly MessageParser<GlobalStoryField> _parser = new MessageParser<GlobalStoryField>(() => new GlobalStoryField());

		private UnknownFieldSet _unknownFields;

		public const int GlobalStoryVarNameFieldNumber = 1;

		private global::Cfg.Dialogue.GlobalStoryFieldType globalStoryVarName_;

		public const int DefaultValueFieldNumber = 2;

		private int defaultValue_;

		public const int MemoFieldNumber = 3;

		private string memo_ = "";

		public const int VariableTypeFieldNumber = 4;

		private global::Cfg.Dialogue.EVariableType variableType_;

		[DebuggerNonUserCode]
		public static MessageParser<GlobalStoryField> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.GlobalStoryField.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Dialogue.GlobalStoryFieldType GlobalStoryVarName
		{
			get
			{
				return globalStoryVarName_;
			}
			set
			{
				globalStoryVarName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultValue
		{
			get
			{
				return defaultValue_;
			}
			set
			{
				defaultValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Memo
		{
			get
			{
				return memo_;
			}
			set
			{
				memo_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Dialogue.EVariableType VariableType
		{
			get
			{
				return variableType_;
			}
			set
			{
				variableType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public GlobalStoryField()
		{
		}

		[DebuggerNonUserCode]
		public GlobalStoryField(GlobalStoryField other)
			: this()
		{
			globalStoryVarName_ = other.globalStoryVarName_;
			defaultValue_ = other.defaultValue_;
			memo_ = other.memo_;
			variableType_ = other.variableType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GlobalStoryField Clone()
		{
			return new GlobalStoryField(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.GlobalStoryField)(this)).Equals((Cfg.Story.GlobalStoryField)(other as GlobalStoryField));
		}

		[DebuggerNonUserCode]
		public bool Equals(GlobalStoryField other)
		{
			int num = ((other != null) ? 8 : 10);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 8:
					num = ((other != this) ? 0 : 7);
					break;
				case 9:
					num = ((((Cfg.Story.GlobalStoryField)(this)).DefaultValue != ((Cfg.Story.GlobalStoryField)(other)).DefaultValue) ? 4 : 11);
					break;
				case 0:
					num = ((((Cfg.Story.GlobalStoryField)(this)).GlobalStoryVarName != ((Cfg.Story.GlobalStoryField)(other)).GlobalStoryVarName) ? 2 : 9);
					break;
				case 1:
					num = ((((Cfg.Story.GlobalStoryField)(this)).VariableType != ((Cfg.Story.GlobalStoryField)(other)).VariableType) ? 5 : 6);
					break;
				case 5:
					return (byte)(0) != 0;
				case 11:
					num = ((!(((Cfg.Story.GlobalStoryField)(this)).Memo != ((Cfg.Story.GlobalStoryField)(other)).Memo)) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 6:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= ((Cfg.Story.GlobalStoryField)(this)).DefaultValue.GetHashCode();
					goto IL_0173;
				case 6:
					if (((Cfg.Story.GlobalStoryField)(this)).VariableType != global::Cfg.Dialogue.EVariableType.Global)
					{
						num = 1;
						continue;
					}
					goto IL_0093;
				case 8:
					if (((Cfg.Story.GlobalStoryField)(this)).Memo.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ab;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Story.GlobalStoryField)(this)).Memo.GetHashCode()));
					goto IL_00ab;
				default:
					num2 = 1;
					if (((Cfg.Story.GlobalStoryField)(this)).GlobalStoryVarName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
					{
						num = 9;
						continue;
					}
					goto IL_003b;
				case 1:
					num2 ^= ((Cfg.Story.GlobalStoryField)(this)).VariableType.GetHashCode();
					goto IL_0093;
				case 5:
					if (((Cfg.Story.GlobalStoryField)(this)).DefaultValue != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0173;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Story.GlobalStoryField)(this)).GlobalStoryVarName.GetHashCode()));
					goto IL_003b;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0093:
					num = 3;
					continue;
					IL_003b:
					num = 5;
					continue;
					IL_0173:
					num = 8;
					continue;
					IL_00ab:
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
						goto __obf_state_432_default;
			__obf_state_432_5:
				if (((Cfg.Story.GlobalStoryField)(this)).VariableType != global::Cfg.Dialogue.EVariableType.Global)
				{
					goto __obf_state_432_1;
				}
				goto IL_0098;
			__obf_state_432_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Story.GlobalStoryField)(this)).VariableType));
				goto IL_0098;
			__obf_state_432_8:
				if (_unknownFields != null)
				{
					goto __obf_state_432_7;
				}
				return;
			__obf_state_432_6:
				if (((Cfg.Story.GlobalStoryField)(this)).DefaultValue != 0)
				{
					goto __obf_state_432_9;
				}
				goto IL_008d;
			__obf_state_432_default:
				if (((Cfg.Story.GlobalStoryField)(this)).GlobalStoryVarName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
				{
					goto __obf_state_432_4;
				}
				goto IL_00e8;
			__obf_state_432_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Story.GlobalStoryField)(this)).Memo));
				goto IL_0075;
			__obf_state_432_2:
				if (((Cfg.Story.GlobalStoryField)(this)).Memo.Length != 0)
				{
					goto __obf_state_432_3;
				}
				goto IL_0075;
			__obf_state_432_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Story.GlobalStoryField)(this)).GlobalStoryVarName));
				goto IL_00e8;
			__obf_state_432_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_432_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.GlobalStoryField)(this)).DefaultValue));
					goto IL_008d;
				}
			IL_0098:
				goto __obf_state_432_8;
			IL_0075:
				goto __obf_state_432_5;
			IL_00e8:
				goto __obf_state_432_6;
			IL_008d:
				goto __obf_state_432_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Story.GlobalStoryField)(this)).Memo))))));
					goto IL_00da;
				case 5:
					if (((Cfg.Story.GlobalStoryField)(this)).Memo.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00da;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Story.GlobalStoryField)(this)).VariableType))));
					goto IL_01a8;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Story.GlobalStoryField)(this)).GlobalStoryVarName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
					{
						num = 1;
						continue;
					}
					goto IL_0147;
				case 3:
					if (((Cfg.Story.GlobalStoryField)(this)).DefaultValue != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c4;
				case 2:
					if (((Cfg.Story.GlobalStoryField)(this)).VariableType != global::Cfg.Dialogue.EVariableType.Global)
					{
						num = 9;
						continue;
					}
					goto IL_01a8;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Story.GlobalStoryField)(this)).GlobalStoryVarName))));
					goto IL_0147;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Story.GlobalStoryField)(this)).DefaultValue))));
					goto IL_00c4;
				case 6:
					{
						if (_unknownFields != null)
						{
							num = 7;
							continue;
						}
						break;
					}
					IL_00da:
					num = 2;
					continue;
					IL_00c4:
					num = 5;
					continue;
					IL_0147:
					num = 3;
					continue;
					IL_01a8:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GlobalStoryField other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_433_default;
			__obf_state_433_8:
				((Cfg.Story.GlobalStoryField)(this)).VariableType = (Cfg.Dialogue.EVariableType)((int)((Cfg.Story.GlobalStoryField)(other)).VariableType);
				goto IL_010b;
			__obf_state_433_1:
				((Cfg.Story.GlobalStoryField)(this)).DefaultValue = (((Cfg.Story.GlobalStoryField)(other)).DefaultValue);
				goto IL_0128;
			__obf_state_433_4:
				if (((Cfg.Story.GlobalStoryField)(other)).Memo.Length != 0)
				{
					goto __obf_state_433_0;
				}
				goto IL_0080;
			__obf_state_433_5:
				((Cfg.Story.GlobalStoryField)(this)).GlobalStoryVarName = (Cfg.Dialogue.GlobalStoryFieldType)((int)((Cfg.Story.GlobalStoryField)(other)).GlobalStoryVarName);
				goto IL_013e;
			__obf_state_433_default:
				if (((Cfg.Story.GlobalStoryField)(other)).GlobalStoryVarName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
				{
					goto __obf_state_433_5;
				}
				goto IL_013e;
			__obf_state_433_6:
				if (((Cfg.Story.GlobalStoryField)(other)).DefaultValue != 0)
				{
					goto __obf_state_433_1;
				}
				goto IL_0128;
			__obf_state_433_0:
				((Cfg.Story.GlobalStoryField)(this)).Memo = (string)(((Cfg.Story.GlobalStoryField)(other)).Memo);
				goto IL_0080;
			__obf_state_433_3:
				if (((Cfg.Story.GlobalStoryField)(other)).VariableType != global::Cfg.Dialogue.EVariableType.Global)
				{
					goto __obf_state_433_8;
				}
				goto IL_010b;
			__obf_state_433_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0128:
				goto __obf_state_433_4;
			IL_013e:
				goto __obf_state_433_6;
			IL_010b:
				goto __obf_state_433_7;
			IL_0080:
				goto __obf_state_433_3;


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
					case 8:
						((Cfg.Story.GlobalStoryField)(this)).VariableType = (Cfg.Dialogue.EVariableType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						num = ((num2 != (uint)8) ? 7 : 4);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_007d;
						}
						num = 2;
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Story.GlobalStoryField)(this)).GlobalStoryVarName = (Cfg.Dialogue.GlobalStoryFieldType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						((Cfg.Story.GlobalStoryField)(this)).Memo = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						((Cfg.Story.GlobalStoryField)(this)).DefaultValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)(26)) ? 9 : 1);
						continue;
					default:
						num = ((num2 > (uint)16) ? 0 : 3);
						continue;
					case 9:
						{
							if (num2 == (uint)32)
							{
								num = 8;
								continue;
							}
							goto IL_007d;
						}
						IL_007d:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}

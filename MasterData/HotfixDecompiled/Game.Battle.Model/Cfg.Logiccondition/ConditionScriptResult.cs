namespace Cfg.Logiccondition
{
	public sealed class ConditionScriptResult : IMessage<ConditionScriptResult>, IMessage, IEquatable<ConditionScriptResult>, IDeepCloneable<ConditionScriptResult>, IBufferMessage
	{
		private static readonly MessageParser<ConditionScriptResult> _parser = new MessageParser<ConditionScriptResult>(() => new ConditionScriptResult());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int JudgeResultTypeFieldNumber = 2;

		private int judgeResultType_;

		public const int ScriptEndTypeFieldNumber = 3;

		private int scriptEndType_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionScriptResult> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionScriptResult.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int JudgeResultType
		{
			get
			{
				return judgeResultType_;
			}
			set
			{
				judgeResultType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptEndType
		{
			get
			{
				return scriptEndType_;
			}
			set
			{
				scriptEndType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionScriptResult()
		{
		}

		[DebuggerNonUserCode]
		public ConditionScriptResult(ConditionScriptResult other)
			: this()
		{
			scriptId_ = other.scriptId_;
			judgeResultType_ = other.judgeResultType_;
			scriptEndType_ = other.scriptEndType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionScriptResult Clone()
		{
			return new ConditionScriptResult(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionScriptResult)(this)).Equals((Cfg.Logiccondition.ConditionScriptResult)(other as ConditionScriptResult));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionScriptResult other)
		{
			int num = ((other == null) ? 8 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 9 : 3);
					break;
				case 2:
					num = ((((Cfg.Logiccondition.ConditionScriptResult)(this)).JudgeResultType != ((Cfg.Logiccondition.ConditionScriptResult)(other)).JudgeResultType) ? 0 : 6);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptId == ((Cfg.Logiccondition.ConditionScriptResult)(other)).ScriptId) ? 2 : 4);
					break;
				case 6:
					num = ((((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptEndType == ((Cfg.Logiccondition.ConditionScriptResult)(other)).ScriptEndType) ? 7 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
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
				case 6:
					if (((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptEndType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0062;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005a;
				case 5:
					num2 ^= ((Cfg.Logiccondition.ConditionScriptResult)(this)).JudgeResultType.GetHashCode();
					goto IL_002e;
				case 1:
					num2 ^= ((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptEndType.GetHashCode();
					goto IL_0062;
				case 7:
					if (((Cfg.Logiccondition.ConditionScriptResult)(this)).JudgeResultType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptId.GetHashCode()));
					goto IL_005a;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0062:
					num = 2;
					continue;
					IL_002e:
					num = 6;
					continue;
					IL_005a:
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
						goto __obf_state_736_default;
			__obf_state_736_7:
				if (((Cfg.Logiccondition.ConditionScriptResult)(this)).JudgeResultType != 0)
				{
					goto __obf_state_736_6;
				}
				goto IL_0040;
			__obf_state_736_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionScriptResult)(this)).JudgeResultType));
				goto IL_0040;
			__obf_state_736_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptEndType));
				goto IL_010b;
			__obf_state_736_4:
				if (((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptEndType != 0)
				{
					goto __obf_state_736_2;
				}
				goto IL_010b;
			__obf_state_736_0:
				if (_unknownFields != null)
				{
					goto __obf_state_736_3;
				}
				return;
			__obf_state_736_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptId));
				goto IL_00a6;
			__obf_state_736_default:
				if (((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptId != 0)
				{
					goto __obf_state_736_5;
				}
				goto IL_00a6;
			__obf_state_736_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00a6:
				goto __obf_state_736_7;
			IL_0040:
				goto __obf_state_736_4;
			IL_010b:
				goto __obf_state_736_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionScriptResult)(this)).JudgeResultType));
					goto IL_005d;
				case 0:
					if (((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptEndType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0074;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009a;
				case 3:
					if (((Cfg.Logiccondition.ConditionScriptResult)(this)).JudgeResultType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_005d;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptEndType));
					goto IL_0074;
				case 2:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptId))));
						goto IL_009a;
					}
					IL_005d:
					num = 0;
					continue;
					IL_0074:
					num = 7;
					continue;
					IL_009a:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionScriptResult other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_737_default;
			__obf_state_737_3:
				((Cfg.Logiccondition.ConditionScriptResult)(this)).JudgeResultType = (((Cfg.Logiccondition.ConditionScriptResult)(other)).JudgeResultType);
				goto IL_0073;
			__obf_state_737_0:
				if (((Cfg.Logiccondition.ConditionScriptResult)(other)).ScriptEndType != 0)
				{
					goto __obf_state_737_2;
				}
				goto IL_0093;
			__obf_state_737_default:
				if (((Cfg.Logiccondition.ConditionScriptResult)(other)).ScriptId != 0)
				{
					goto __obf_state_737_4;
				}
				goto IL_0053;
			__obf_state_737_1:
				if (((Cfg.Logiccondition.ConditionScriptResult)(other)).JudgeResultType != 0)
				{
					goto __obf_state_737_3;
				}
				goto IL_0073;
			__obf_state_737_2:
				((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptEndType = (((Cfg.Logiccondition.ConditionScriptResult)(other)).ScriptEndType);
				goto IL_0093;
			__obf_state_737_4:
				((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptId = (((Cfg.Logiccondition.ConditionScriptResult)(other)).ScriptId);
				goto IL_0053;
			__obf_state_737_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0093:
				goto __obf_state_737_6;
			IL_0053:
				goto __obf_state_737_1;
			IL_0073:
				goto __obf_state_737_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 2:
						((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)16) ? 5 : 7);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 5:
						((Cfg.Logiccondition.ConditionScriptResult)(this)).JudgeResultType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 != (uint)(24)) ? 6 : 4);
						continue;
					case 4:
						((Cfg.Logiccondition.ConditionScriptResult)(this)).ScriptEndType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

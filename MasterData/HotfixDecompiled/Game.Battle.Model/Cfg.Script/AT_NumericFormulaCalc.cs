namespace Cfg.Script
{
	public sealed class AT_NumericFormulaCalc : IMessage<AT_NumericFormulaCalc>, IMessage, IEquatable<AT_NumericFormulaCalc>, IDeepCloneable<AT_NumericFormulaCalc>, IBufferMessage
	{
		private static readonly MessageParser<AT_NumericFormulaCalc> _parser = new MessageParser<AT_NumericFormulaCalc>(() => new AT_NumericFormulaCalc());

		private UnknownFieldSet _unknownFields;

		public const int SrcFieldNumber = 1;

		private string src_ = "";

		public const int FormulaFieldNumber = 2;

		private string formula_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<AT_NumericFormulaCalc> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_NumericFormulaCalc.Descriptor;

		[DebuggerNonUserCode]
		public string Src
		{
			get
			{
				return src_;
			}
			set
			{
				src_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Formula
		{
			get
			{
				return formula_;
			}
			set
			{
				formula_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public AT_NumericFormulaCalc()
		{
		}

		[DebuggerNonUserCode]
		public AT_NumericFormulaCalc(AT_NumericFormulaCalc other)
			: this()
		{
			src_ = other.src_;
			formula_ = other.formula_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_NumericFormulaCalc Clone()
		{
			return new AT_NumericFormulaCalc(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_NumericFormulaCalc)(this)).Equals((Cfg.Script.AT_NumericFormulaCalc)(other as AT_NumericFormulaCalc));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_NumericFormulaCalc other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 5 : 3);
					break;
				case 5:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Script.AT_NumericFormulaCalc)(this)).Src != ((Cfg.Script.AT_NumericFormulaCalc)(other)).Src) ? 6 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 1:
					num = ((!(((Cfg.Script.AT_NumericFormulaCalc)(this)).Formula != ((Cfg.Script.AT_NumericFormulaCalc)(other)).Formula)) ? 7 : 4);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Script.AT_NumericFormulaCalc)(this)).Src.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c7;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (((Cfg.Script.AT_NumericFormulaCalc)(this)).Formula.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0087;
				case 1:
					num2 ^= ((Cfg.Script.AT_NumericFormulaCalc)(this)).Formula.GetHashCode();
					goto IL_0087;
				case 4:
					{
						num2 ^= ((Cfg.Script.AT_NumericFormulaCalc)(this)).Src.GetHashCode();
						goto IL_00c7;
					}
					IL_0087:
					num = 5;
					continue;
					IL_00c7:
					num = 0;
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
						goto __obf_state_455_default;
			__obf_state_455_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Script.AT_NumericFormulaCalc)(this)).Src));
				goto IL_0071;
			__obf_state_455_default:
				if (((Cfg.Script.AT_NumericFormulaCalc)(this)).Src.Length != 0)
				{
					goto __obf_state_455_4;
				}
				goto IL_0071;
			__obf_state_455_0:
				if (((Cfg.Script.AT_NumericFormulaCalc)(this)).Formula.Length != 0)
				{
					goto __obf_state_455_1;
				}
				goto IL_0079;
			__obf_state_455_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_455_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Script.AT_NumericFormulaCalc)(this)).Formula));
				goto IL_0079;
			__obf_state_455_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_455_3;
					}
					return;
				}
			IL_0071:
				goto __obf_state_455_0;
			IL_0079:
				goto __obf_state_455_5;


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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Script.AT_NumericFormulaCalc)(this)).Formula.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0053;
				default:
					num2 = 0;
					if (((Cfg.Script.AT_NumericFormulaCalc)(this)).Src.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_003e;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Script.AT_NumericFormulaCalc)(this)).Src));
					goto IL_003e;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Script.AT_NumericFormulaCalc)(this)).Formula));
						goto IL_0053;
					}
					IL_003e:
					num = 2;
					continue;
					IL_0053:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_NumericFormulaCalc other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_456_default;
			__obf_state_456_default:
				if (((Cfg.Script.AT_NumericFormulaCalc)(other)).Src.Length != 0)
				{
					goto __obf_state_456_2;
				}
				goto IL_0039;
			__obf_state_456_0:
				if (((Cfg.Script.AT_NumericFormulaCalc)(other)).Formula.Length != 0)
				{
					goto __obf_state_456_3;
				}
				goto IL_008d;
			__obf_state_456_2:
				((Cfg.Script.AT_NumericFormulaCalc)(this)).Src = (string)(((Cfg.Script.AT_NumericFormulaCalc)(other)).Src);
				goto IL_0039;
			__obf_state_456_3:
				((Cfg.Script.AT_NumericFormulaCalc)(this)).Formula = (string)(((Cfg.Script.AT_NumericFormulaCalc)(other)).Formula);
				goto IL_008d;
			__obf_state_456_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_456_0;
			IL_008d:
				goto __obf_state_456_4;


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
					case 1:
						((Cfg.Script.AT_NumericFormulaCalc)(this)).Formula = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						num = ((num2 != (uint)18) ? 0 : 1);
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 5 : 4);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 5:
						((Cfg.Script.AT_NumericFormulaCalc)(this)).Src = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}

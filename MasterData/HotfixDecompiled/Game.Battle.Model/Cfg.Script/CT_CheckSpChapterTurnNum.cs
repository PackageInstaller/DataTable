namespace Cfg.Script
{
	public sealed class CT_CheckSpChapterTurnNum : IMessage<CT_CheckSpChapterTurnNum>, IMessage, IEquatable<CT_CheckSpChapterTurnNum>, IDeepCloneable<CT_CheckSpChapterTurnNum>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckSpChapterTurnNum> _parser = new MessageParser<CT_CheckSpChapterTurnNum>(() => new CT_CheckSpChapterTurnNum());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int NumFieldNumber = 2;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckSpChapterTurnNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[41];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckSpChapterTurnNum.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckSpChapterTurnNum()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckSpChapterTurnNum(CT_CheckSpChapterTurnNum other)
			: this()
		{
			invert_ = other.invert_;
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckSpChapterTurnNum Clone()
		{
			return new CT_CheckSpChapterTurnNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Equals((Cfg.Script.CT_CheckSpChapterTurnNum)(other as CT_CheckSpChapterTurnNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckSpChapterTurnNum other)
		{
			int num = ((other != null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Invert != ((Cfg.Script.CT_CheckSpChapterTurnNum)(other)).Invert) ? 0 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Num == ((Cfg.Script.CT_CheckSpChapterTurnNum)(other)).Num) ? 3 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((other != this) ? 7 : 1);
					break;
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
				case 4:
					if (((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006f;
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Invert.GetHashCode();
					goto IL_0055;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_0055;
				case 0:
					{
						num2 ^= ((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Num.GetHashCode();
						goto IL_006f;
					}
					IL_006f:
					num = 3;
					continue;
					IL_0055:
					num = 4;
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
						goto __obf_state_532_default;
			__obf_state_532_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_532_default:
				if (((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Invert)
				{
					goto __obf_state_532_0;
				}
				goto IL_00bd;
			__obf_state_532_3:
				if (((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Num != 0)
				{
					goto __obf_state_532_1;
				}
				goto IL_0092;
			__obf_state_532_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Num));
				goto IL_0092;
			__obf_state_532_2:
				if (_unknownFields != null)
				{
					goto __obf_state_532_5;
				}
				return;
			__obf_state_532_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00bd;
				}
			IL_00bd:
				goto __obf_state_532_3;
			IL_0092:
				goto __obf_state_532_2;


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
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_0059;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Num));
					goto IL_00aa;
				case 3:
					if (((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Num != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00aa;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 += 2;
						goto IL_0059;
					}
					IL_0059:
					num = 3;
					continue;
					IL_00aa:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckSpChapterTurnNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_533_default;
			__obf_state_533_4:
				if (((Cfg.Script.CT_CheckSpChapterTurnNum)(other)).Num != 0)
				{
					goto __obf_state_533_3;
				}
				goto IL_0053;
			__obf_state_533_2:
				((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Invert = ((((Cfg.Script.CT_CheckSpChapterTurnNum)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_008f;
			__obf_state_533_default:
				if (((Cfg.Script.CT_CheckSpChapterTurnNum)(other)).Invert)
				{
					goto __obf_state_533_2;
				}
				goto IL_008f;
			__obf_state_533_3:
				((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Num = (((Cfg.Script.CT_CheckSpChapterTurnNum)(other)).Num);
				goto IL_0053;
			__obf_state_533_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0053:
				goto __obf_state_533_0;
			IL_008f:
				goto __obf_state_533_4;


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
					case 5:
						((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					case 0:
						((Cfg.Script.CT_CheckSpChapterTurnNum)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}

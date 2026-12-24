namespace Cfg.Script
{
	public sealed class CT_CheckRoundFirstTurn : IMessage<CT_CheckRoundFirstTurn>, IMessage, IEquatable<CT_CheckRoundFirstTurn>, IDeepCloneable<CT_CheckRoundFirstTurn>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckRoundFirstTurn> _parser = new MessageParser<CT_CheckRoundFirstTurn>(() => new CT_CheckRoundFirstTurn());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckRoundFirstTurn> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckRoundFirstTurn.Descriptor;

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
		public CT_CheckRoundFirstTurn()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckRoundFirstTurn(CT_CheckRoundFirstTurn other)
			: this()
		{
			invert_ = other.invert_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckRoundFirstTurn Clone()
		{
			return new CT_CheckRoundFirstTurn(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckRoundFirstTurn)(this)).Equals((Cfg.Script.CT_CheckRoundFirstTurn)(other as CT_CheckRoundFirstTurn));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckRoundFirstTurn other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Script.CT_CheckRoundFirstTurn)(this)).Invert == ((Cfg.Script.CT_CheckRoundFirstTurn)(other)).Invert) ? 5 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 4 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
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
					num2 ^= ((Cfg.Script.CT_CheckRoundFirstTurn)(this)).Invert.GetHashCode();
					goto IL_0062;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CheckRoundFirstTurn)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_0062;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0062:
					num = 1;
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
						goto __obf_state_526_default;
			__obf_state_526_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckRoundFirstTurn)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_001e;
			__obf_state_526_2:
				if (_unknownFields != null)
				{
					goto __obf_state_526_1;
				}
				return;
			__obf_state_526_default:
				if (((Cfg.Script.CT_CheckRoundFirstTurn)(this)).Invert)
				{
					goto __obf_state_526_0;
				}
				goto IL_001e;
			__obf_state_526_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_526_2;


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
					if (((Cfg.Script.CT_CheckRoundFirstTurn)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (2));
						goto IL_002e;
					}
					IL_002e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckRoundFirstTurn other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_527_default;
			__obf_state_527_default:
				if (((Cfg.Script.CT_CheckRoundFirstTurn)(other)).Invert)
				{
					goto __obf_state_527_1;
				}
				goto IL_0059;
			__obf_state_527_1:
				((Cfg.Script.CT_CheckRoundFirstTurn)(this)).Invert = ((((Cfg.Script.CT_CheckRoundFirstTurn)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0059;
			__obf_state_527_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_527_0;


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
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Script.CT_CheckRoundFirstTurn)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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

namespace Cfg.Script
{
	public sealed class CT_CheckBattleEnd : IMessage<CT_CheckBattleEnd>, IMessage, IEquatable<CT_CheckBattleEnd>, IDeepCloneable<CT_CheckBattleEnd>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckBattleEnd> _parser = new MessageParser<CT_CheckBattleEnd>(() => new CT_CheckBattleEnd());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckBattleEnd> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[55];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckBattleEnd.Descriptor;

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
		public CT_CheckBattleEnd()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckBattleEnd(CT_CheckBattleEnd other)
			: this()
		{
			invert_ = other.invert_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckBattleEnd Clone()
		{
			return new CT_CheckBattleEnd(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckBattleEnd)(this)).Equals((Cfg.Script.CT_CheckBattleEnd)(other as CT_CheckBattleEnd));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckBattleEnd other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Script.CT_CheckBattleEnd)(this)).Invert != ((Cfg.Script.CT_CheckBattleEnd)(other)).Invert) ? 3 : 0);
					break;
				case 2:
					return (byte)(1) != 0;
				case 0:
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
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckBattleEnd)(this)).Invert.GetHashCode()));
					goto IL_0059;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckBattleEnd)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_0059;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0059:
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
						goto __obf_state_557_default;
			__obf_state_557_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckBattleEnd)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0060;
			__obf_state_557_1:
				if (_unknownFields != null)
				{
					goto __obf_state_557_2;
				}
				return;
			__obf_state_557_default:
				if (((Cfg.Script.CT_CheckBattleEnd)(this)).Invert)
				{
					goto __obf_state_557_0;
				}
				goto IL_0060;
			__obf_state_557_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0060:
				goto __obf_state_557_1;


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
					if (((Cfg.Script.CT_CheckBattleEnd)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_0049;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (2));
						goto IL_0049;
					}
					IL_0049:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckBattleEnd other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_558_default;
			__obf_state_558_default:
				if (((Cfg.Script.CT_CheckBattleEnd)(other)).Invert)
				{
					goto __obf_state_558_0;
				}
				goto IL_001c;
			__obf_state_558_0:
				((Cfg.Script.CT_CheckBattleEnd)(this)).Invert = ((((Cfg.Script.CT_CheckBattleEnd)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_001c;
			__obf_state_558_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_558_1;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 2:
						((Cfg.Script.CT_CheckBattleEnd)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}

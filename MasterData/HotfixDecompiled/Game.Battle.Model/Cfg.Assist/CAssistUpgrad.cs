namespace Cfg.Assist
{
	public sealed class CAssistUpgrad : IMessage<CAssistUpgrad>, IMessage, IEquatable<CAssistUpgrad>, IDeepCloneable<CAssistUpgrad>, IBufferMessage
	{
		private static readonly MessageParser<CAssistUpgrad> _parser = new MessageParser<CAssistUpgrad>(() => new CAssistUpgrad());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int ExpFieldNumber = 2;

		private int exp_;

		[DebuggerNonUserCode]
		public static MessageParser<CAssistUpgrad> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Assist.CAssistUpgrad.Descriptor;

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Exp
		{
			get
			{
				return exp_;
			}
			set
			{
				exp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CAssistUpgrad()
		{
		}

		[DebuggerNonUserCode]
		public CAssistUpgrad(CAssistUpgrad other)
			: this()
		{
			level_ = other.level_;
			exp_ = other.exp_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAssistUpgrad Clone()
		{
			return new CAssistUpgrad(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Assist.CAssistUpgrad)(this)).Equals((Cfg.Assist.CAssistUpgrad)(other as CAssistUpgrad));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAssistUpgrad other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Assist.CAssistUpgrad)(this)).Level != ((Cfg.Assist.CAssistUpgrad)(other)).Level) ? 3 : 6);
					break;
				case 6:
					num = ((((Cfg.Assist.CAssistUpgrad)(this)).Exp != ((Cfg.Assist.CAssistUpgrad)(other)).Exp) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 7);
					break;
				case 4:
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
					if (((Cfg.Assist.CAssistUpgrad)(this)).Exp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0040;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Assist.CAssistUpgrad)(this)).Exp.GetHashCode()));
					goto IL_0040;
				case 5:
					num2 ^= ((Cfg.Assist.CAssistUpgrad)(this)).Level.GetHashCode();
					goto IL_007e;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Assist.CAssistUpgrad)(this)).Level != 0)
						{
							num = 5;
							continue;
						}
						goto IL_007e;
					}
					IL_007e:
					num = 0;
					continue;
					IL_0040:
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
						goto __obf_state_1437_default;
			__obf_state_1437_default:
				if (((Cfg.Assist.CAssistUpgrad)(this)).Level != 0)
				{
					goto __obf_state_1437_0;
				}
				goto IL_00b6;
			__obf_state_1437_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistUpgrad)(this)).Level));
				goto IL_00b6;
			__obf_state_1437_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistUpgrad)(this)).Exp));
				goto IL_00ab;
			__obf_state_1437_2:
				if (((Cfg.Assist.CAssistUpgrad)(this)).Exp != 0)
				{
					goto __obf_state_1437_1;
				}
				goto IL_00ab;
			__obf_state_1437_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1437_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1437_5;
					}
					return;
				}
			IL_00b6:
				goto __obf_state_1437_2;
			IL_00ab:
				goto __obf_state_1437_3;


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
					if (((Cfg.Assist.CAssistUpgrad)(this)).Level != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00bd;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistUpgrad)(this)).Exp))));
					goto IL_0100;
				case 2:
					if (((Cfg.Assist.CAssistUpgrad)(this)).Exp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0100;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistUpgrad)(this)).Level))));
					goto IL_00bd;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_00bd:
					num = 2;
					continue;
					IL_0100:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAssistUpgrad other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1438_default;
			__obf_state_1438_2:
				((Cfg.Assist.CAssistUpgrad)(this)).Level = (((Cfg.Assist.CAssistUpgrad)(other)).Level);
				goto IL_0090;
			__obf_state_1438_1:
				if (((Cfg.Assist.CAssistUpgrad)(other)).Exp != 0)
				{
					goto __obf_state_1438_0;
				}
				goto IL_0049;
			__obf_state_1438_default:
				if (((Cfg.Assist.CAssistUpgrad)(other)).Level != 0)
				{
					goto __obf_state_1438_2;
				}
				goto IL_0090;
			__obf_state_1438_0:
				((Cfg.Assist.CAssistUpgrad)(this)).Exp = (((Cfg.Assist.CAssistUpgrad)(other)).Exp);
				goto IL_0049;
			__obf_state_1438_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0090:
				goto __obf_state_1438_1;
			IL_0049:
				goto __obf_state_1438_3;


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
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						((Cfg.Assist.CAssistUpgrad)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)16) ? 4 : 5);
						continue;
					case 5:
						((Cfg.Assist.CAssistUpgrad)(this)).Exp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

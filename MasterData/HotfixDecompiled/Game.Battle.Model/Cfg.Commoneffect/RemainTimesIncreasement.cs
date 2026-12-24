namespace Cfg.Commoneffect
{
	public sealed class RemainTimesIncreasement : IMessage<RemainTimesIncreasement>, IMessage, IEquatable<RemainTimesIncreasement>, IDeepCloneable<RemainTimesIncreasement>, IBufferMessage
	{
		private static readonly MessageParser<RemainTimesIncreasement> _parser = new MessageParser<RemainTimesIncreasement>(() => new RemainTimesIncreasement());

		private UnknownFieldSet _unknownFields;

		public const int CountFieldNumber = 1;

		private int count_;

		[DebuggerNonUserCode]
		public static MessageParser<RemainTimesIncreasement> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[56];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.RemainTimesIncreasement.Descriptor;

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RemainTimesIncreasement()
		{
		}

		[DebuggerNonUserCode]
		public RemainTimesIncreasement(RemainTimesIncreasement other)
			: this()
		{
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RemainTimesIncreasement Clone()
		{
			return new RemainTimesIncreasement(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.RemainTimesIncreasement)(this)).Equals((Cfg.Commoneffect.RemainTimesIncreasement)(other as RemainTimesIncreasement));
		}

		[DebuggerNonUserCode]
		public bool Equals(RemainTimesIncreasement other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				case 3:
					num = ((((Cfg.Commoneffect.RemainTimesIncreasement)(this)).Count != ((Cfg.Commoneffect.RemainTimesIncreasement)(other)).Count) ? 2 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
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
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.RemainTimesIncreasement)(this)).Count != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 ^= ((Cfg.Commoneffect.RemainTimesIncreasement)(this)).Count.GetHashCode();
					goto IL_001e;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_001e:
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
						goto __obf_state_1133_default;
			__obf_state_1133_default:
				if (((Cfg.Commoneffect.RemainTimesIncreasement)(this)).Count != 0)
				{
					goto __obf_state_1133_0;
				}
				goto IL_001e;
			__obf_state_1133_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1133_1;
				}
				return;
			__obf_state_1133_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.RemainTimesIncreasement)(this)).Count));
				goto IL_001e;
			__obf_state_1133_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1133_2;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.RemainTimesIncreasement)(this)).Count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0042;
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
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.RemainTimesIncreasement)(this)).Count));
						goto IL_0042;
					}
					IL_0042:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RemainTimesIncreasement other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1134_default;
			__obf_state_1134_0:
				((Cfg.Commoneffect.RemainTimesIncreasement)(this)).Count = (((Cfg.Commoneffect.RemainTimesIncreasement)(other)).Count);
				goto IL_001c;
			__obf_state_1134_default:
				if (((Cfg.Commoneffect.RemainTimesIncreasement)(other)).Count != 0)
				{
					goto __obf_state_1134_0;
				}
				goto IL_001c;
			__obf_state_1134_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1134_2;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 0:
						((Cfg.Commoneffect.RemainTimesIncreasement)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

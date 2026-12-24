namespace Cfg.Numeric
{
	public sealed class CNumericCodeMap : IMessage<CNumericCodeMap>, IMessage, IEquatable<CNumericCodeMap>, IDeepCloneable<CNumericCodeMap>, IBufferMessage
	{
		private static readonly MessageParser<CNumericCodeMap> _parser = new MessageParser<CNumericCodeMap>(() => new CNumericCodeMap());

		private UnknownFieldSet _unknownFields;

		public const int SwordPlayProbFieldNumber = 1;

		private ENumericId swordPlayProb_;

		[DebuggerNonUserCode]
		public static MessageParser<CNumericCodeMap> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNumericReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Numeric.CNumericCodeMap.Descriptor;

		[DebuggerNonUserCode]
		public ENumericId SwordPlayProb
		{
			get
			{
				return swordPlayProb_;
			}
			set
			{
				swordPlayProb_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CNumericCodeMap()
		{
		}

		[DebuggerNonUserCode]
		public CNumericCodeMap(CNumericCodeMap other)
			: this()
		{
			swordPlayProb_ = other.swordPlayProb_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CNumericCodeMap Clone()
		{
			return new CNumericCodeMap(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Numeric.CNumericCodeMap)(this)).Equals((Cfg.Numeric.CNumericCodeMap)(other as CNumericCodeMap));
		}

		[DebuggerNonUserCode]
		public bool Equals(CNumericCodeMap other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 3 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.Numeric.CNumericCodeMap)(this)).SwordPlayProb != ((Cfg.Numeric.CNumericCodeMap)(other)).SwordPlayProb) ? 2 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 4:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Numeric.CNumericCodeMap)(this)).SwordPlayProb.GetHashCode();
					goto IL_005c;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Numeric.CNumericCodeMap)(this)).SwordPlayProb != ENumericId.None)
						{
							num = 2;
							continue;
						}
						goto IL_005c;
					}
					IL_005c:
					num = 3;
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
						goto __obf_state_669_default;
			__obf_state_669_3:
				if (_unknownFields != null)
				{
					goto __obf_state_669_1;
				}
				return;
			__obf_state_669_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Numeric.CNumericCodeMap)(this)).SwordPlayProb));
				goto IL_0058;
			__obf_state_669_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_669_default:
				{
					if (((Cfg.Numeric.CNumericCodeMap)(this)).SwordPlayProb != ENumericId.None)
					{
						goto __obf_state_669_0;
					}
					goto IL_0058;
				}
			IL_0058:
				goto __obf_state_669_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Numeric.CNumericCodeMap)(this)).SwordPlayProb != ENumericId.None)
					{
						num = 0;
						continue;
					}
					goto IL_0081;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Numeric.CNumericCodeMap)(this)).SwordPlayProb))))));
					goto IL_0081;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0081:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CNumericCodeMap other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_670_default;
			__obf_state_670_0:
				((Cfg.Numeric.CNumericCodeMap)(this)).SwordPlayProb = (Cfg.Numeric.ENumericId)((int)((Cfg.Numeric.CNumericCodeMap)(other)).SwordPlayProb);
				goto IL_0034;
			__obf_state_670_default:
				if (((Cfg.Numeric.CNumericCodeMap)(other)).SwordPlayProb != ENumericId.None)
				{
					goto __obf_state_670_0;
				}
				goto IL_0034;
			__obf_state_670_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_670_2;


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
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Numeric.CNumericCodeMap)(this)).SwordPlayProb = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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

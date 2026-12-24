namespace Cfg.Commoneffect
{
	public sealed class MemoryCardAura : IMessage<MemoryCardAura>, IMessage, IEquatable<MemoryCardAura>, IDeepCloneable<MemoryCardAura>, IBufferMessage
	{
		private static readonly MessageParser<MemoryCardAura> _parser = new MessageParser<MemoryCardAura>(() => new MemoryCardAura());

		private UnknownFieldSet _unknownFields;

		public const int AttrTypeFieldNumber = 1;

		private global::Cfg.Memorycard.StateEffectType attrType_;

		public const int ValueFieldNumber = 2;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<MemoryCardAura> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[37];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.MemoryCardAura.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Memorycard.StateEffectType AttrType
		{
			get
			{
				return attrType_;
			}
			set
			{
				attrType_ = value;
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
		public MemoryCardAura()
		{
		}

		[DebuggerNonUserCode]
		public MemoryCardAura(MemoryCardAura other)
			: this()
		{
			attrType_ = other.attrType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MemoryCardAura Clone()
		{
			return new MemoryCardAura(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.MemoryCardAura)(this)).Equals((Cfg.Commoneffect.MemoryCardAura)(other as MemoryCardAura));
		}

		[DebuggerNonUserCode]
		public bool Equals(MemoryCardAura other)
		{
			int num = ((other == null) ? 2 : 7);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Commoneffect.MemoryCardAura)(this)).AttrType != ((Cfg.Commoneffect.MemoryCardAura)(other)).AttrType) ? 6 : 4);
					break;
				case 5:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 5 : 1);
					break;
				case 4:
					num = ((((Cfg.Commoneffect.MemoryCardAura)(this)).Value == ((Cfg.Commoneffect.MemoryCardAura)(other)).Value) ? 3 : 0);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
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
				case 0:
					num2 ^= ((Cfg.Commoneffect.MemoryCardAura)(this)).Value.GetHashCode();
					goto IL_0041;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.MemoryCardAura)(this)).AttrType.GetHashCode()));
					goto IL_0049;
				case 3:
					if (((Cfg.Commoneffect.MemoryCardAura)(this)).Value != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0041;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.MemoryCardAura)(this)).AttrType != global::Cfg.Memorycard.StateEffectType.None)
					{
						num = 2;
						continue;
					}
					goto IL_0049;
				case 5:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0041:
					num = 1;
					continue;
					IL_0049:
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					return;
				default:
					if (((Cfg.Commoneffect.MemoryCardAura)(this)).AttrType != global::Cfg.Memorycard.StateEffectType.None)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.MemoryCardAura)(this)).Value));
					goto IL_0026;
				case 5:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					if (((Cfg.Commoneffect.MemoryCardAura)(this)).Value != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 0:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.MemoryCardAura)(this)).AttrType));
						break;
					}
					IL_0026:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.MemoryCardAura)(this)).AttrType))));
					goto IL_0096;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.MemoryCardAura)(this)).AttrType != global::Cfg.Memorycard.StateEffectType.None)
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				case 3:
					if (((Cfg.Commoneffect.MemoryCardAura)(this)).Value != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0069;
				case 5:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.MemoryCardAura)(this)).Value))));
						goto IL_0069;
					}
					IL_0096:
					num = 3;
					continue;
					IL_0069:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MemoryCardAura other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1104_default;
			__obf_state_1104_default:
				if (((Cfg.Commoneffect.MemoryCardAura)(other)).AttrType != global::Cfg.Memorycard.StateEffectType.None)
				{
					goto __obf_state_1104_3;
				}
				goto IL_0081;
			__obf_state_1104_3:
				((Cfg.Commoneffect.MemoryCardAura)(this)).AttrType = (Cfg.Memorycard.StateEffectType)((int)((Cfg.Commoneffect.MemoryCardAura)(other)).AttrType);
				goto IL_0081;
			__obf_state_1104_0:
				((Cfg.Commoneffect.MemoryCardAura)(this)).Value = (((Cfg.Commoneffect.MemoryCardAura)(other)).Value);
				goto IL_008c;
			__obf_state_1104_2:
				if (((Cfg.Commoneffect.MemoryCardAura)(other)).Value != 0)
				{
					goto __obf_state_1104_0;
				}
				goto IL_008c;
			__obf_state_1104_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0081:
				goto __obf_state_1104_2;
			IL_008c:
				goto __obf_state_1104_4;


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
						((Cfg.Commoneffect.MemoryCardAura)(this)).AttrType = (Cfg.Memorycard.StateEffectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)16) ? 5 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 1:
						((Cfg.Commoneffect.MemoryCardAura)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Commoneffect
{
	public sealed class MemoryCardInit : IMessage<MemoryCardInit>, IMessage, IEquatable<MemoryCardInit>, IDeepCloneable<MemoryCardInit>, IBufferMessage
	{
		private static readonly MessageParser<MemoryCardInit> _parser = new MessageParser<MemoryCardInit>(() => new MemoryCardInit());

		private UnknownFieldSet _unknownFields;

		public const int AttrTypeFieldNumber = 1;

		private global::Cfg.Memorycard.StateEffectType attrType_;

		public const int ValueFieldNumber = 2;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<MemoryCardInit> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[36];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.MemoryCardInit.Descriptor;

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
		public MemoryCardInit()
		{
		}

		[DebuggerNonUserCode]
		public MemoryCardInit(MemoryCardInit other)
			: this()
		{
			attrType_ = other.attrType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MemoryCardInit Clone()
		{
			return new MemoryCardInit(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.MemoryCardInit)(this)).Equals((Cfg.Commoneffect.MemoryCardInit)(other as MemoryCardInit));
		}

		[DebuggerNonUserCode]
		public bool Equals(MemoryCardInit other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 2 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.Commoneffect.MemoryCardInit)(this)).AttrType != ((Cfg.Commoneffect.MemoryCardInit)(other)).AttrType) ? 6 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.MemoryCardInit)(this)).Value != ((Cfg.Commoneffect.MemoryCardInit)(other)).Value) ? 5 : 7);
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Commoneffect.MemoryCardInit)(this)).Value != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.MemoryCardInit)(this)).AttrType != global::Cfg.Memorycard.StateEffectType.None)
					{
						num = 4;
						continue;
					}
					goto IL_0049;
				case 1:
					num2 ^= ((Cfg.Commoneffect.MemoryCardInit)(this)).Value.GetHashCode();
					goto IL_002e;
				case 4:
					{
						num2 ^= ((Cfg.Commoneffect.MemoryCardInit)(this)).AttrType.GetHashCode();
						goto IL_0049;
					}
					IL_0049:
					num = 0;
					continue;
					IL_002e:
					num = 5;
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
						goto __obf_state_1102_default;
			__obf_state_1102_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.MemoryCardInit)(this)).AttrType));
				goto IL_00c8;
			__obf_state_1102_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1102_0;
				}
				return;
			__obf_state_1102_default:
				if (((Cfg.Commoneffect.MemoryCardInit)(this)).AttrType != global::Cfg.Memorycard.StateEffectType.None)
				{
					goto __obf_state_1102_4;
				}
				goto IL_00c8;
			__obf_state_1102_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1102_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.MemoryCardInit)(this)).Value));
				goto IL_0063;
			__obf_state_1102_2:
				{
					if (((Cfg.Commoneffect.MemoryCardInit)(this)).Value != 0)
					{
						goto __obf_state_1102_1;
					}
					goto IL_0063;
				}
			IL_00c8:
				goto __obf_state_1102_2;
			IL_0063:
				goto __obf_state_1102_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.MemoryCardInit)(this)).AttrType != global::Cfg.Memorycard.StateEffectType.None)
					{
						num = 3;
						continue;
					}
					goto IL_00a5;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.MemoryCardInit)(this)).Value));
					goto IL_00e5;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.MemoryCardInit)(this)).AttrType));
					goto IL_00a5;
				case 5:
					{
						if (((Cfg.Commoneffect.MemoryCardInit)(this)).Value != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00e5;
					}
					IL_00e5:
					num = 2;
					continue;
					IL_00a5:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MemoryCardInit other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1103_default;
			__obf_state_1103_default:
				if (((Cfg.Commoneffect.MemoryCardInit)(other)).AttrType != global::Cfg.Memorycard.StateEffectType.None)
				{
					goto __obf_state_1103_2;
				}
				goto IL_004c;
			__obf_state_1103_2:
				((Cfg.Commoneffect.MemoryCardInit)(this)).AttrType = (Cfg.Memorycard.StateEffectType)((int)((Cfg.Commoneffect.MemoryCardInit)(other)).AttrType);
				goto IL_004c;
			__obf_state_1103_4:
				((Cfg.Commoneffect.MemoryCardInit)(this)).Value = (((Cfg.Commoneffect.MemoryCardInit)(other)).Value);
				goto IL_003c;
			__obf_state_1103_0:
				if (((Cfg.Commoneffect.MemoryCardInit)(other)).Value != 0)
				{
					goto __obf_state_1103_4;
				}
				goto IL_003c;
			__obf_state_1103_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004c:
				goto __obf_state_1103_0;
			IL_003c:
				goto __obf_state_1103_3;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						num = ((num2 != (uint)16) ? 0 : 3);
						continue;
					case 3:
						((Cfg.Commoneffect.MemoryCardInit)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Commoneffect.MemoryCardInit)(this)).AttrType = (Cfg.Memorycard.StateEffectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}

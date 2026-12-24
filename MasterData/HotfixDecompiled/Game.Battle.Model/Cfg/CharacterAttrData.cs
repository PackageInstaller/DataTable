namespace Cfg
{
	public sealed class CharacterAttrData : IMessage<CharacterAttrData>, IMessage, IEquatable<CharacterAttrData>, IDeepCloneable<CharacterAttrData>, IBufferMessage
	{
		private static readonly MessageParser<CharacterAttrData> _parser = new MessageParser<CharacterAttrData>(() => new CharacterAttrData());

		private UnknownFieldSet _unknownFields;

		public const int AttrFieldNumber = 1;

		private int attr_;

		public const int ValueFieldNumber = 2;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterAttrData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(TeamExtraBuildDataReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.CharacterAttrData.Descriptor;

		[DebuggerNonUserCode]
		public int Attr
		{
			get
			{
				return attr_;
			}
			set
			{
				attr_ = value;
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
		public CharacterAttrData()
		{
		}

		[DebuggerNonUserCode]
		public CharacterAttrData(CharacterAttrData other)
			: this()
		{
			attr_ = other.attr_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterAttrData Clone()
		{
			return new CharacterAttrData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.CharacterAttrData)(this)).Equals((Cfg.CharacterAttrData)(other as CharacterAttrData));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterAttrData other)
		{
			int num = ((other != null) ? 6 : 7);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.CharacterAttrData)(this)).Attr != ((Cfg.CharacterAttrData)(other)).Attr) ? 3 : 0);
					break;
				case 0:
					num = ((((Cfg.CharacterAttrData)(this)).Value == ((Cfg.CharacterAttrData)(other)).Value) ? 4 : 5);
					break;
				case 1:
					return (byte)(1) != 0;
				case 6:
					num = ((other == this) ? 1 : 2);
					break;
				case 4:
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
				case 1:
					num2 ^= ((Cfg.CharacterAttrData)(this)).Value.GetHashCode();
					goto IL_0053;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.CharacterAttrData)(this)).Attr.GetHashCode();
					goto IL_0026;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.CharacterAttrData)(this)).Attr != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 4:
					if (((Cfg.CharacterAttrData)(this)).Value != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0053;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0053:
					num = 3;
					continue;
					IL_0026:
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
						goto __obf_state_8_default;
			__obf_state_8_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.CharacterAttrData)(this)).Attr));
				goto IL_004e;
			__obf_state_8_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_8_default:
				if (((Cfg.CharacterAttrData)(this)).Attr != 0)
				{
					goto __obf_state_8_0;
				}
				goto IL_004e;
			__obf_state_8_1:
				if (_unknownFields != null)
				{
					goto __obf_state_8_5;
				}
				return;
			__obf_state_8_3:
				if (((Cfg.CharacterAttrData)(this)).Value != 0)
				{
					goto __obf_state_8_4;
				}
				goto IL_0056;
			__obf_state_8_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.CharacterAttrData)(this)).Value));
					goto IL_0056;
				}
			IL_0056:
				goto __obf_state_8_1;
			IL_004e:
				goto __obf_state_8_3;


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
				case 3:
					if (((Cfg.CharacterAttrData)(this)).Value != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00de;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.CharacterAttrData)(this)).Attr != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.CharacterAttrData)(this)).Attr))));
					goto IL_0061;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.CharacterAttrData)(this)).Value));
						goto IL_00de;
					}
					IL_00de:
					num = 1;
					continue;
					IL_0061:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterAttrData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_9_default;
			__obf_state_9_3:
				if (((Cfg.CharacterAttrData)(other)).Value != 0)
				{
					goto __obf_state_9_2;
				}
				goto IL_008e;
			__obf_state_9_default:
				if (((Cfg.CharacterAttrData)(other)).Attr != 0)
				{
					goto __obf_state_9_4;
				}
				goto IL_006e;
			__obf_state_9_4:
				((Cfg.CharacterAttrData)(this)).Attr = (((Cfg.CharacterAttrData)(other)).Attr);
				goto IL_006e;
			__obf_state_9_2:
				((Cfg.CharacterAttrData)(this)).Value = (((Cfg.CharacterAttrData)(other)).Value);
				goto IL_008e;
			__obf_state_9_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008e:
				goto __obf_state_9_1;
			IL_006e:
				goto __obf_state_9_3;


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
					case 0:
						num = ((num2 != (uint)16) ? 5 : 2);
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 1:
						((Cfg.CharacterAttrData)(this)).Attr = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.CharacterAttrData)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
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

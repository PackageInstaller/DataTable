namespace Cfg.Commoncondition
{
	public sealed class Attribute : IMessage<Attribute>, IMessage, IEquatable<Attribute>, IDeepCloneable<Attribute>, IBufferMessage
	{
		private static readonly MessageParser<Attribute> _parser = new MessageParser<Attribute>(() => new Attribute());

		private UnknownFieldSet _unknownFields;

		public const int CharacterCountFieldNumber = 1;

		private int characterCount_;

		public const int AttrTypeFieldNumber = 2;

		private int attrType_;

		public const int AttrValueFieldNumber = 3;

		private int attrValue_;

		[DebuggerNonUserCode]
		public static MessageParser<Attribute> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.Attribute.Descriptor;

		[DebuggerNonUserCode]
		public int CharacterCount
		{
			get
			{
				return characterCount_;
			}
			set
			{
				characterCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AttrType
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
		public int AttrValue
		{
			get
			{
				return attrValue_;
			}
			set
			{
				attrValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public Attribute()
		{
		}

		[DebuggerNonUserCode]
		public Attribute(Attribute other)
			: this()
		{
			characterCount_ = other.characterCount_;
			attrType_ = other.attrType_;
			attrValue_ = other.attrValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Attribute Clone()
		{
			return new Attribute(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.Attribute)(this)).Equals((Cfg.Commoncondition.Attribute)(other as Attribute));
		}

		[DebuggerNonUserCode]
		public bool Equals(Attribute other)
		{
			int num = ((other == null) ? 7 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Commoncondition.Attribute)(this)).AttrValue != ((Cfg.Commoncondition.Attribute)(other)).AttrValue) ? 0 : 6);
					break;
				case 5:
					num = ((((Cfg.Commoncondition.Attribute)(this)).CharacterCount != ((Cfg.Commoncondition.Attribute)(other)).CharacterCount) ? 9 : 8);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((Cfg.Commoncondition.Attribute)(this)).AttrType != ((Cfg.Commoncondition.Attribute)(other)).AttrType) ? 2 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 5 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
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
				case 7:
					if (((Cfg.Commoncondition.Attribute)(this)).AttrType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0045;
				case 6:
					if (((Cfg.Commoncondition.Attribute)(this)).AttrValue != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0055;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.Attribute)(this)).CharacterCount != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00d3;
				case 0:
					num2 ^= ((Cfg.Commoncondition.Attribute)(this)).CharacterCount.GetHashCode();
					goto IL_00d3;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Commoncondition.Attribute)(this)).AttrValue.GetHashCode();
					goto IL_0055;
				case 4:
					num2 ^= ((Cfg.Commoncondition.Attribute)(this)).AttrType.GetHashCode();
					goto IL_0045;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0055:
					num = 2;
					continue;
					IL_00d3:
					num = 7;
					continue;
					IL_0045:
					num = 6;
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
						goto __obf_state_1184_default;
			__obf_state_1184_7:
				if (((Cfg.Commoncondition.Attribute)(this)).AttrType != 0)
				{
					goto __obf_state_1184_2;
				}
				goto IL_00e1;
			__obf_state_1184_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.Attribute)(this)).CharacterCount));
				goto IL_011f;
			__obf_state_1184_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1184_4;
				}
				return;
			__obf_state_1184_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.Attribute)(this)).AttrValue));
				goto IL_013c;
			__obf_state_1184_default:
				if (((Cfg.Commoncondition.Attribute)(this)).CharacterCount != 0)
				{
					goto __obf_state_1184_0;
				}
				goto IL_011f;
			__obf_state_1184_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.Attribute)(this)).AttrType));
				goto IL_00e1;
			__obf_state_1184_3:
				if (((Cfg.Commoncondition.Attribute)(this)).AttrValue != 0)
				{
					goto __obf_state_1184_5;
				}
				goto IL_013c;
			__obf_state_1184_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_011f:
				goto __obf_state_1184_7;
			IL_013c:
				goto __obf_state_1184_1;
			IL_00e1:
				goto __obf_state_1184_3;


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
				case 1:
					if (((Cfg.Commoncondition.Attribute)(this)).AttrValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00f3;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.Attribute)(this)).CharacterCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00d9;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.Attribute)(this)).AttrType))));
					goto IL_00fe;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.Attribute)(this)).AttrValue));
					goto IL_00f3;
				case 3:
					if (((Cfg.Commoncondition.Attribute)(this)).AttrType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00fe;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.Attribute)(this)).CharacterCount));
						goto IL_00d9;
					}
					IL_00fe:
					num = 1;
					continue;
					IL_00f3:
					num = 7;
					continue;
					IL_00d9:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Attribute other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1185_default;
			__obf_state_1185_2:
				if (((Cfg.Commoncondition.Attribute)(other)).AttrValue != 0)
				{
					goto __obf_state_1185_5;
				}
				goto IL_002c;
			__obf_state_1185_default:
				if (((Cfg.Commoncondition.Attribute)(other)).CharacterCount != 0)
				{
					goto __obf_state_1185_4;
				}
				goto IL_00e0;
			__obf_state_1185_4:
				((Cfg.Commoncondition.Attribute)(this)).CharacterCount = (((Cfg.Commoncondition.Attribute)(other)).CharacterCount);
				goto IL_00e0;
			__obf_state_1185_5:
				((Cfg.Commoncondition.Attribute)(this)).AttrValue = (((Cfg.Commoncondition.Attribute)(other)).AttrValue);
				goto IL_002c;
			__obf_state_1185_1:
				((Cfg.Commoncondition.Attribute)(this)).AttrType = (((Cfg.Commoncondition.Attribute)(other)).AttrType);
				goto IL_00c9;
			__obf_state_1185_3:
				if (((Cfg.Commoncondition.Attribute)(other)).AttrType != 0)
				{
					goto __obf_state_1185_1;
				}
				goto IL_00c9;
			__obf_state_1185_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c9:
				goto __obf_state_1185_2;
			IL_002c:
				goto __obf_state_1185_6;
			IL_00e0:
				goto __obf_state_1185_3;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((Cfg.Commoncondition.Attribute)(this)).AttrValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Commoncondition.Attribute)(this)).AttrType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					case 4:
						((Cfg.Commoncondition.Attribute)(this)).CharacterCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)(24)) ? 0 : 3);
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 7 : 5);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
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

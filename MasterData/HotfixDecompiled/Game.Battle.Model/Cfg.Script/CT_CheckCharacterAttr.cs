namespace Cfg.Script
{
	public sealed class CT_CheckCharacterAttr : IMessage<CT_CheckCharacterAttr>, IMessage, IEquatable<CT_CheckCharacterAttr>, IDeepCloneable<CT_CheckCharacterAttr>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckCharacterAttr> _parser = new MessageParser<CT_CheckCharacterAttr>(() => new CT_CheckCharacterAttr());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int IpidFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipid_;

		public const int BuffTypeFieldNumber = 3;

		private global::Cfg.Board.ECellBuff buffType_;

		public const int AttributeFieldNumber = 4;

		private global::Cfg.Cultivation.EAttributeType attribute_;

		public const int CmpTypeFieldNumber = 5;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 6;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckCharacterAttr> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[60];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckCharacterAttr.Descriptor;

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
		public global::Cfg.IpCharacter.IPCharacterEnum Ipid
		{
			get
			{
				return ipid_;
			}
			set
			{
				ipid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Board.ECellBuff BuffType
		{
			get
			{
				return buffType_;
			}
			set
			{
				buffType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EAttributeType Attribute
		{
			get
			{
				return attribute_;
			}
			set
			{
				attribute_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ENumericCmpType CmpType
		{
			get
			{
				return cmpType_;
			}
			set
			{
				cmpType_ = value;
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
		public CT_CheckCharacterAttr()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterAttr(CT_CheckCharacterAttr other)
			: this()
		{
			invert_ = other.invert_;
			ipid_ = other.ipid_;
			buffType_ = other.buffType_;
			attribute_ = other.attribute_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterAttr Clone()
		{
			return new CT_CheckCharacterAttr(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckCharacterAttr)(this)).Equals((Cfg.Script.CT_CheckCharacterAttr)(other as CT_CheckCharacterAttr));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckCharacterAttr other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Script.CT_CheckCharacterAttr)(this)).CmpType == ((Cfg.Script.CT_CheckCharacterAttr)(other)).CmpType) ? 11 : 9);
					break;
				case 7:
					num = ((other == this) ? 8 : 0);
					break;
				case 8:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CheckCharacterAttr)(this)).Attribute != ((Cfg.Script.CT_CheckCharacterAttr)(other)).Attribute) ? 4 : 3);
					break;
				case 11:
					num = ((((Cfg.Script.CT_CheckCharacterAttr)(this)).Value == ((Cfg.Script.CT_CheckCharacterAttr)(other)).Value) ? 12 : 14);
					break;
				case 1:
					num = ((((Cfg.Script.CT_CheckCharacterAttr)(this)).BuffType != ((Cfg.Script.CT_CheckCharacterAttr)(other)).BuffType) ? 10 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Script.CT_CheckCharacterAttr)(this)).Invert != ((Cfg.Script.CT_CheckCharacterAttr)(other)).Invert) ? 13 : 15);
					break;
				case 15:
					num = ((((Cfg.Script.CT_CheckCharacterAttr)(this)).Ipid == ((Cfg.Script.CT_CheckCharacterAttr)(other)).Ipid) ? 1 : 5);
					break;
				case 9:
					return (byte)(0) != 0;
				case 12:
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
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckCharacterAttr)(this)).CmpType.GetHashCode();
					goto IL_01bb;
				case 8:
					num2 ^= ((Cfg.Script.CT_CheckCharacterAttr)(this)).BuffType.GetHashCode();
					goto IL_01c7;
				case 12:
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 13;
						continue;
					}
					goto IL_004b;
				case 10:
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 11;
						continue;
					}
					goto IL_023f;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Value != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b2;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterAttr)(this)).Value.GetHashCode()));
					goto IL_00b2;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_005d;
				case 13:
					num2 ^= ((Cfg.Script.CT_CheckCharacterAttr)(this)).Attribute.GetHashCode();
					goto IL_004b;
				case 9:
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 5;
						continue;
					}
					goto IL_01bb;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckCharacterAttr)(this)).Invert.GetHashCode();
					goto IL_005d;
				case 1:
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 8;
						continue;
					}
					goto IL_01c7;
				case 11:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterAttr)(this)).Ipid.GetHashCode()));
						goto IL_023f;
					}
					IL_01bb:
					num = 0;
					continue;
					IL_004b:
					num = 9;
					continue;
					IL_005d:
					num = 10;
					continue;
					IL_01c7:
					num = 12;
					continue;
					IL_00b2:
					num = 6;
					continue;
					IL_023f:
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
						goto __obf_state_567_default;
			__obf_state_567_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterAttr)(this)).CmpType));
				goto IL_0049;
			__obf_state_567_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterAttr)(this)).BuffType));
				goto IL_0087;
			__obf_state_567_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckCharacterAttr)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01bf;
			__obf_state_567_5:
				if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_567_11;
				}
				goto IL_0253;
			__obf_state_567_4:
				if (_unknownFields != null)
				{
					goto __obf_state_567_13;
				}
				return;
			__obf_state_567_13:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_567_9:
				if (((Cfg.Script.CT_CheckCharacterAttr)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_567_7;
				}
				goto IL_0049;
			__obf_state_567_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterAttr)(this)).Ipid));
				goto IL_01ca;
			__obf_state_567_default:
				if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Invert)
				{
					goto __obf_state_567_12;
				}
				goto IL_01bf;
			__obf_state_567_0:
				if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Value != 0)
				{
					goto __obf_state_567_8;
				}
				goto IL_01d5;
			__obf_state_567_2:
				if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_567_1;
				}
				goto IL_01ca;
			__obf_state_567_10:
				if (((Cfg.Script.CT_CheckCharacterAttr)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_567_6;
				}
				goto IL_0087;
			__obf_state_567_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckCharacterAttr)(this)).Value));
				goto IL_01d5;
			__obf_state_567_11:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterAttr)(this)).Attribute));
					goto IL_0253;
				}
			IL_0253:
				goto __obf_state_567_9;
			IL_01bf:
				goto __obf_state_567_2;
			IL_01d5:
				goto __obf_state_567_4;
			IL_01ca:
				goto __obf_state_567_10;
			IL_0087:
				goto __obf_state_567_5;
			IL_0049:
				goto __obf_state_567_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterAttr)(this)).BuffType))))));
					goto IL_0134;
				case 2:
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 7;
						continue;
					}
					goto IL_0278;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterAttr)(this)).Ipid));
					goto IL_0278;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckCharacterAttr)(this)).Value))))));
					goto IL_021c;
				case 12:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 3;
						continue;
					}
					goto IL_00cd;
				case 11:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_00d8;
				case 6:
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 13;
						continue;
					}
					goto IL_01ff;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterAttr)(this)).Attribute))));
					goto IL_01ff;
				case 1:
					if (((Cfg.Script.CT_CheckCharacterAttr)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 4;
						continue;
					}
					goto IL_0134;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterAttr)(this)).CmpType));
					goto IL_00cd;
				case 0:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_00d8;
				case 9:
					{
						if (((Cfg.Script.CT_CheckCharacterAttr)(this)).Value != 0)
						{
							num = 5;
							continue;
						}
						goto IL_021c;
					}
					IL_021c:
					num = 11;
					continue;
					IL_01ff:
					num = 8;
					continue;
					IL_0134:
					num = 6;
					continue;
					IL_00d8:
					num = 2;
					continue;
					IL_0278:
					num = 1;
					continue;
					IL_00cd:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckCharacterAttr other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_568_default;
			__obf_state_568_4:
				((Cfg.Script.CT_CheckCharacterAttr)(this)).BuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Script.CT_CheckCharacterAttr)(other)).BuffType);
				goto IL_004a;
			__obf_state_568_7:
				if (((Cfg.Script.CT_CheckCharacterAttr)(other)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_568_4;
				}
				goto IL_004a;
			__obf_state_568_12:
				((Cfg.Script.CT_CheckCharacterAttr)(this)).Value = (((Cfg.Script.CT_CheckCharacterAttr)(other)).Value);
				goto IL_0138;
			__obf_state_568_10:
				if (((Cfg.Script.CT_CheckCharacterAttr)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_568_6;
				}
				goto IL_0196;
			__obf_state_568_6:
				((Cfg.Script.CT_CheckCharacterAttr)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckCharacterAttr)(other)).CmpType);
				goto IL_0196;
			__obf_state_568_2:
				if (((Cfg.Script.CT_CheckCharacterAttr)(other)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_568_11;
				}
				goto IL_007a;
			__obf_state_568_11:
				((Cfg.Script.CT_CheckCharacterAttr)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Script.CT_CheckCharacterAttr)(other)).Ipid);
				goto IL_007a;
			__obf_state_568_5:
				((Cfg.Script.CT_CheckCharacterAttr)(this)).Invert = ((((Cfg.Script.CT_CheckCharacterAttr)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0082;
			__obf_state_568_9:
				((Cfg.Script.CT_CheckCharacterAttr)(this)).Attribute = (Cfg.Cultivation.EAttributeType)((int)((Cfg.Script.CT_CheckCharacterAttr)(other)).Attribute);
				goto IL_01a1;
			__obf_state_568_default:
				if (((Cfg.Script.CT_CheckCharacterAttr)(other)).Invert)
				{
					goto __obf_state_568_5;
				}
				goto IL_0082;
			__obf_state_568_1:
				if (((Cfg.Script.CT_CheckCharacterAttr)(other)).Value != 0)
				{
					goto __obf_state_568_12;
				}
				goto IL_0138;
			__obf_state_568_3:
				if (((Cfg.Script.CT_CheckCharacterAttr)(other)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_568_9;
				}
				goto IL_01a1;
			__obf_state_568_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0138:
				goto __obf_state_568_0;
			IL_01a1:
				goto __obf_state_568_10;
			IL_0082:
				goto __obf_state_568_2;
			IL_004a:
				goto __obf_state_568_3;
			IL_007a:
				goto __obf_state_568_7;
			IL_0196:
				goto __obf_state_568_1;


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
					case 11:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0059;
						}
						num = 7;
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 13);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Script.CT_CheckCharacterAttr)(this)).BuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						((Cfg.Script.CT_CheckCharacterAttr)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 7:
						((Cfg.Script.CT_CheckCharacterAttr)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						if (num2 == (uint)(24))
						{
							num = 3;
							continue;
						}
						goto IL_0059;
					case 6:
						((Cfg.Script.CT_CheckCharacterAttr)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						num = ((num2 == (uint)(40)) ? 8 : 11);
						continue;
					case 12:
						((Cfg.Script.CT_CheckCharacterAttr)(this)).Attribute = (Cfg.Cultivation.EAttributeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						num = ((num2 == (uint)16) ? 6 : 14);
						continue;
					case 13:
						num = ((num2 == (uint)32) ? 12 : 10);
						continue;
					case 8:
						((Cfg.Script.CT_CheckCharacterAttr)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						{
							num = ((num2 != (uint)8) ? 9 : 2);
							continue;
						}
						IL_0059:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}

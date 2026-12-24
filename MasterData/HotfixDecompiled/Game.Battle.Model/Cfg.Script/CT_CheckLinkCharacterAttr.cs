namespace Cfg.Script
{
	public sealed class CT_CheckLinkCharacterAttr : IMessage<CT_CheckLinkCharacterAttr>, IMessage, IEquatable<CT_CheckLinkCharacterAttr>, IDeepCloneable<CT_CheckLinkCharacterAttr>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckLinkCharacterAttr> _parser = new MessageParser<CT_CheckLinkCharacterAttr>(() => new CT_CheckLinkCharacterAttr());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int AttributeFieldNumber = 2;

		private global::Cfg.Cultivation.EAttributeType attribute_;

		public const int ThresholdFieldNumber = 3;

		private int threshold_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckLinkCharacterAttr> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckLinkCharacterAttr.Descriptor;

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
		public int Threshold
		{
			get
			{
				return threshold_;
			}
			set
			{
				threshold_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckLinkCharacterAttr()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckLinkCharacterAttr(CT_CheckLinkCharacterAttr other)
			: this()
		{
			invert_ = other.invert_;
			attribute_ = other.attribute_;
			threshold_ = other.threshold_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckLinkCharacterAttr Clone()
		{
			return new CT_CheckLinkCharacterAttr(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Equals((Cfg.Script.CT_CheckLinkCharacterAttr)(other as CT_CheckLinkCharacterAttr));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckLinkCharacterAttr other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Threshold != ((Cfg.Script.CT_CheckLinkCharacterAttr)(other)).Threshold) ? 7 : 2);
					break;
				case 6:
					num = ((((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Invert == ((Cfg.Script.CT_CheckLinkCharacterAttr)(other)).Invert) ? 0 : 9);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 6 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Attribute != ((Cfg.Script.CT_CheckLinkCharacterAttr)(other)).Attribute) ? 8 : 3);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Invert)
					{
						num = 6;
						continue;
					}
					goto IL_0052;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Threshold != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0122;
				case 5:
					if (((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 1;
						continue;
					}
					goto IL_00d7;
				case 1:
					num2 ^= ((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Attribute.GetHashCode();
					goto IL_00d7;
				case 6:
					num2 ^= ((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Invert.GetHashCode();
					goto IL_0052;
				case 7:
					{
						num2 ^= ((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Threshold.GetHashCode();
						goto IL_0122;
					}
					IL_00d7:
					num = 4;
					continue;
					IL_0052:
					num = 5;
					continue;
					IL_0122:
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
						goto __obf_state_484_default;
			__obf_state_484_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0080;
			__obf_state_484_0:
				if (_unknownFields != null)
				{
					goto __obf_state_484_4;
				}
				return;
			__obf_state_484_5:
				if (((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Threshold != 0)
				{
					goto __obf_state_484_7;
				}
				goto IL_0137;
			__obf_state_484_default:
				if (((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Invert)
				{
					goto __obf_state_484_3;
				}
				goto IL_0080;
			__obf_state_484_2:
				if (((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_484_1;
				}
				goto IL_008b;
			__obf_state_484_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Threshold));
				goto IL_0137;
			__obf_state_484_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Attribute));
				goto IL_008b;
			__obf_state_484_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008b:
				goto __obf_state_484_5;
			IL_0080:
				goto __obf_state_484_2;
			IL_0137:
				goto __obf_state_484_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Invert)
					{
						num = 7;
						continue;
					}
					goto IL_00ab;
				case 0:
					if (((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Threshold != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0119;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 2;
						continue;
					}
					goto IL_00b6;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Attribute));
					goto IL_00b6;
				case 7:
					num2 += 2;
					goto IL_00ab;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Threshold));
						goto IL_0119;
					}
					IL_00b6:
					num = 0;
					continue;
					IL_00ab:
					num = 5;
					continue;
					IL_0119:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckLinkCharacterAttr other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_485_default;
			__obf_state_485_1:
				if (((Cfg.Script.CT_CheckLinkCharacterAttr)(other)).Threshold != 0)
				{
					goto __obf_state_485_6;
				}
				goto IL_0083;
			__obf_state_485_default:
				if (((Cfg.Script.CT_CheckLinkCharacterAttr)(other)).Invert)
				{
					goto __obf_state_485_5;
				}
				goto IL_0063;
			__obf_state_485_2:
				((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Attribute = (Cfg.Cultivation.EAttributeType)((int)((Cfg.Script.CT_CheckLinkCharacterAttr)(other)).Attribute);
				goto IL_002c;
			__obf_state_485_0:
				if (((Cfg.Script.CT_CheckLinkCharacterAttr)(other)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_485_2;
				}
				goto IL_002c;
			__obf_state_485_6:
				((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Threshold = (((Cfg.Script.CT_CheckLinkCharacterAttr)(other)).Threshold);
				goto IL_0083;
			__obf_state_485_5:
				((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Invert = ((((Cfg.Script.CT_CheckLinkCharacterAttr)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0063;
			__obf_state_485_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_485_1;
			IL_0083:
				goto __obf_state_485_4;
			IL_0063:
				goto __obf_state_485_0;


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
					case 4:
						((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Attribute = (Cfg.Cultivation.EAttributeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 1 : 4);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 5:
						((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Threshold = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)(24)) ? 7 : 5);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Script.CT_CheckLinkCharacterAttr)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}

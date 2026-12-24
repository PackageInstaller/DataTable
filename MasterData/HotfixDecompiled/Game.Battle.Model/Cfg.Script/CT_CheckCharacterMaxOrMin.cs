namespace Cfg.Script
{
	public sealed class CT_CheckCharacterMaxOrMin : IMessage<CT_CheckCharacterMaxOrMin>, IMessage, IEquatable<CT_CheckCharacterMaxOrMin>, IDeepCloneable<CT_CheckCharacterMaxOrMin>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckCharacterMaxOrMin> _parser = new MessageParser<CT_CheckCharacterMaxOrMin>(() => new CT_CheckCharacterMaxOrMin());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int IpidFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipid_;

		public const int BuffTypeFieldNumber = 3;

		private global::Cfg.Board.ECellBuff buffType_;

		public const int AttributeFieldNumber = 4;

		private global::Cfg.Cultivation.EAttributeType attribute_;

		public const int BMaxFieldNumber = 5;

		private bool bMax_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckCharacterMaxOrMin> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[61];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckCharacterMaxOrMin.Descriptor;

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
		public bool BMax
		{
			get
			{
				return bMax_;
			}
			set
			{
				bMax_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterMaxOrMin()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterMaxOrMin(CT_CheckCharacterMaxOrMin other)
			: this()
		{
			invert_ = other.invert_;
			ipid_ = other.ipid_;
			buffType_ = other.buffType_;
			attribute_ = other.attribute_;
			bMax_ = other.bMax_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterMaxOrMin Clone()
		{
			return new CT_CheckCharacterMaxOrMin(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Equals((Cfg.Script.CT_CheckCharacterMaxOrMin)(other as CT_CheckCharacterMaxOrMin));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckCharacterMaxOrMin other)
		{
			int num = ((other != null) ? 11 : 10);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BuffType != ((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).BuffType) ? 7 : 6);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Attribute == ((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).Attribute) ? 5 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 11:
					num = ((other == this) ? 3 : 0);
					break;
				case 5:
					num = ((((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BMax == ((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).BMax) ? 2 : 9);
					break;
				case 3:
					return (byte)(1) != 0;
				case 8:
					num = ((((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Ipid == ((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).Ipid) ? 13 : 12);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Invert == ((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).Invert) ? 8 : 4);
					break;
				case 2:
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
					num2 ^= ((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BMax.GetHashCode();
					goto IL_01e4;
				case 1:
					num2 ^= ((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BuffType.GetHashCode();
					goto IL_00eb;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_0094;
				case 10:
					num2 ^= ((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Ipid.GetHashCode();
					goto IL_0040;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BMax)
					{
						num = 0;
						continue;
					}
					goto IL_01e4;
				case 11:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Invert.GetHashCode()));
					goto IL_0094;
				case 6:
					if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 2;
						continue;
					}
					goto IL_00df;
				case 3:
					if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 1;
						continue;
					}
					goto IL_00eb;
				case 8:
					if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 10;
						continue;
					}
					goto IL_0040;
				case 2:
					{
						num2 ^= ((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Attribute.GetHashCode();
						goto IL_00df;
					}
					IL_01e4:
					num = 11;
					continue;
					IL_0094:
					num = 8;
					continue;
					IL_00df:
					num = 9;
					continue;
					IL_00eb:
					num = 6;
					continue;
					IL_0040:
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
						goto __obf_state_569_default;
			__obf_state_569_3:
				if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_569_6;
				}
				goto IL_016c;
			__obf_state_569_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_569_5:
				if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_569_2;
				}
				goto IL_00c9;
			__obf_state_569_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Attribute));
				goto IL_00c9;
			__obf_state_569_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BMax ? ((byte)1) : ((byte)0))) != 0);
				goto IL_020b;
			__obf_state_569_11:
				if (_unknownFields != null)
				{
					goto __obf_state_569_0;
				}
				return;
			__obf_state_569_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BuffType));
				goto IL_016c;
			__obf_state_569_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0041;
			__obf_state_569_10:
				if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_569_7;
				}
				goto IL_01d8;
			__obf_state_569_9:
				if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BMax)
				{
					goto __obf_state_569_8;
				}
				goto IL_020b;
			__obf_state_569_default:
				if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Invert)
				{
					goto __obf_state_569_1;
				}
				goto IL_0041;
			__obf_state_569_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Ipid));
					goto IL_01d8;
				}
			IL_016c:
				goto __obf_state_569_5;
			IL_00c9:
				goto __obf_state_569_9;
			IL_01d8:
				goto __obf_state_569_3;
			IL_0041:
				goto __obf_state_569_10;
			IL_020b:
				goto __obf_state_569_11;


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
				case 6:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Ipid));
					goto IL_00b7;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Attribute))));
					goto IL_01dd;
				case 8:
					if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 4;
						continue;
					}
					goto IL_00c2;
				case 5:
					num2 += 2;
					goto IL_011d;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_011d;
				case 2:
					num2 += 2;
					goto IL_0184;
				case 0:
					if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_00b7;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BuffType));
					goto IL_00c2;
				case 1:
					if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BMax)
					{
						num = 2;
						continue;
					}
					goto IL_0184;
				case 11:
					if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 7;
						continue;
					}
					goto IL_01dd;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					{
						if (_unknownFields != null)
						{
							num = 10;
							continue;
						}
						break;
					}
					IL_00b7:
					num = 8;
					continue;
					IL_00c2:
					num = 11;
					continue;
					IL_01dd:
					num = 1;
					continue;
					IL_0184:
					num = 9;
					continue;
					IL_011d:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckCharacterMaxOrMin other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_570_default;
			__obf_state_570_8:
				((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).BuffType);
				goto IL_0134;
			__obf_state_570_4:
				if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).BMax)
				{
					goto __obf_state_570_0;
				}
				goto IL_00c8;
			__obf_state_570_1:
				((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Invert = ((((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00bd;
			__obf_state_570_3:
				if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_570_8;
				}
				goto IL_0134;
			__obf_state_570_6:
				if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_570_7;
				}
				goto IL_00a3;
			__obf_state_570_10:
				if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_570_9;
				}
				goto IL_005d;
			__obf_state_570_9:
				((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Attribute = (Cfg.Cultivation.EAttributeType)((int)((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).Attribute);
				goto IL_005d;
			__obf_state_570_default:
				if (((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).Invert)
				{
					goto __obf_state_570_1;
				}
				goto IL_00bd;
			__obf_state_570_7:
				((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).Ipid);
				goto IL_00a3;
			__obf_state_570_0:
				((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BMax = ((((Cfg.Script.CT_CheckCharacterMaxOrMin)(other)).BMax ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00c8;
			__obf_state_570_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0134:
				goto __obf_state_570_10;
			IL_005d:
				goto __obf_state_570_4;
			IL_00c8:
				goto __obf_state_570_5;
			IL_00a3:
				goto __obf_state_570_3;
			IL_00bd:
				goto __obf_state_570_6;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num2 != (uint)(24)) ? 12 : 3);
						continue;
					case 3:
						((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						if (num2 == (uint)16)
						{
							num = 1;
							continue;
						}
						goto IL_0057;
					case 11:
						((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).BMax = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 12:
						num = ((num2 == (uint)32) ? 2 : 9);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 9:
						if (num2 != (uint)(40))
						{
							goto IL_0057;
						}
						num = 11;
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Attribute = (Cfg.Cultivation.EAttributeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						num = ((num2 != (uint)8) ? 6 : 5);
						continue;
					case 1:
						((Cfg.Script.CT_CheckCharacterMaxOrMin)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						{
							num = ((num2 <= (uint)16) ? 0 : 4);
							continue;
						}
						IL_0057:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}

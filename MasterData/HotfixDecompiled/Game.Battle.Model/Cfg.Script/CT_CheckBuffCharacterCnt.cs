namespace Cfg.Script
{
	public sealed class CT_CheckBuffCharacterCnt : IMessage<CT_CheckBuffCharacterCnt>, IMessage, IEquatable<CT_CheckBuffCharacterCnt>, IDeepCloneable<CT_CheckBuffCharacterCnt>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckBuffCharacterCnt> _parser = new MessageParser<CT_CheckBuffCharacterCnt>(() => new CT_CheckBuffCharacterCnt());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int BuffTypeFieldNumber = 2;

		private global::Cfg.Board.ECellBuff buffType_;

		public const int IpidFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum ipid_;

		public const int CmpTypeFieldNumber = 4;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 5;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckBuffCharacterCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[58];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckBuffCharacterCnt.Descriptor;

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
		public CT_CheckBuffCharacterCnt()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckBuffCharacterCnt(CT_CheckBuffCharacterCnt other)
			: this()
		{
			invert_ = other.invert_;
			buffType_ = other.buffType_;
			ipid_ = other.ipid_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckBuffCharacterCnt Clone()
		{
			return new CT_CheckBuffCharacterCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Equals((Cfg.Script.CT_CheckBuffCharacterCnt)(other as CT_CheckBuffCharacterCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckBuffCharacterCnt other)
		{
			int num = ((other != null) ? 3 : 10);
			while (true)
			{
				switch (num)
				{
				case 12:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Invert != ((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).Invert) ? 8 : 6);
					break;
				case 4:
					num = ((((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Ipid == ((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).Ipid) ? 2 : 5);
					break;
				case 13:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).CmpType == ((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).CmpType) ? 0 : 11);
					break;
				case 11:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 13 : 9);
					break;
				case 0:
					num = ((((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Value != ((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).Value) ? 1 : 7);
					break;
				case 6:
					num = ((((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).BuffType == ((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).BuffType) ? 4 : 12);
					break;
				case 7:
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
				case 10:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Ipid.GetHashCode()));
					goto IL_01a7;
				case 3:
					if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 1;
						continue;
					}
					goto IL_019b;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).CmpType.GetHashCode()));
					goto IL_019b;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Invert.GetHashCode()));
					goto IL_0123;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Invert)
					{
						num = 9;
						continue;
					}
					goto IL_0123;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Value != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0082;
				case 6:
					num2 ^= ((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).BuffType.GetHashCode();
					goto IL_01b3;
				case 11:
					num2 ^= ((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Value.GetHashCode();
					goto IL_0082;
				case 8:
					if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 6;
						continue;
					}
					goto IL_01b3;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					{
						if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 10;
							continue;
						}
						goto IL_01a7;
					}
					IL_01b3:
					num = 7;
					continue;
					IL_01a7:
					num = 3;
					continue;
					IL_0082:
					num = 0;
					continue;
					IL_019b:
					num = 5;
					continue;
					IL_0123:
					num = 8;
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
						goto __obf_state_563_default;
			__obf_state_563_7:
				if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_563_11;
				}
				goto IL_019c;
			__obf_state_563_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_563_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Ipid));
				goto IL_019c;
			__obf_state_563_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0056;
			__obf_state_563_6:
				if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_563_3;
				}
				goto IL_01f9;
			__obf_state_563_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Value));
				goto IL_017f;
			__obf_state_563_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).CmpType));
				goto IL_01b9;
			__obf_state_563_0:
				if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Value != 0)
				{
					goto __obf_state_563_9;
				}
				goto IL_017f;
			__obf_state_563_1:
				if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_563_5;
				}
				goto IL_01b9;
			__obf_state_563_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).BuffType));
				goto IL_01f9;
			__obf_state_563_2:
				if (_unknownFields != null)
				{
					goto __obf_state_563_4;
				}
				return;
			__obf_state_563_default:
				{
					if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Invert)
					{
						goto __obf_state_563_8;
					}
					goto IL_0056;
				}
			IL_0056:
				goto __obf_state_563_6;
			IL_01b9:
				goto __obf_state_563_0;
			IL_017f:
				goto __obf_state_563_2;
			IL_019c:
				goto __obf_state_563_1;
			IL_01f9:
				goto __obf_state_563_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).CmpType));
					goto IL_00a2;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).BuffType))))));
					goto IL_01ea;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Ipid))))));
					goto IL_00ce;
				case 5:
					if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 6;
						continue;
					}
					goto IL_01ea;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Value));
					goto IL_00ad;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_01f5;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 11;
						continue;
					}
					goto IL_00ce;
				case 0:
					num2 += 2;
					goto IL_01f5;
				case 2:
					if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Value != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00ad;
				case 10:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					{
						if (((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).CmpType != ENumericCmpType.Equal)
						{
							num = 8;
							continue;
						}
						goto IL_00a2;
					}
					IL_00ce:
					num = 3;
					continue;
					IL_01ea:
					num = 4;
					continue;
					IL_01f5:
					num = 5;
					continue;
					IL_00ad:
					num = 10;
					continue;
					IL_00a2:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckBuffCharacterCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_564_default;
			__obf_state_564_3:
				((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).BuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).BuffType);
				goto IL_017c;
			__obf_state_564_4:
				((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).CmpType);
				goto IL_0042;
			__obf_state_564_6:
				if (((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_564_3;
				}
				goto IL_017c;
			__obf_state_564_5:
				((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Value = (((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).Value);
				goto IL_00b9;
			__obf_state_564_0:
				if (((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_564_8;
				}
				goto IL_00e7;
			__obf_state_564_default:
				if (((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).Invert)
				{
					goto __obf_state_564_2;
				}
				goto IL_0065;
			__obf_state_564_2:
				((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Invert = ((((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0065;
			__obf_state_564_8:
				((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).Ipid);
				goto IL_00e7;
			__obf_state_564_9:
				if (((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).Value != 0)
				{
					goto __obf_state_564_5;
				}
				goto IL_00b9;
			__obf_state_564_10:
				if (((Cfg.Script.CT_CheckBuffCharacterCnt)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_564_4;
				}
				goto IL_0042;
			__obf_state_564_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_017c:
				goto __obf_state_564_0;
			IL_0042:
				goto __obf_state_564_9;
			IL_0065:
				goto __obf_state_564_6;
			IL_00e7:
				goto __obf_state_564_10;
			IL_00b9:
				goto __obf_state_564_7;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 != (uint)32) ? 8 : 11);
						continue;
					case 5:
						((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 7:
						((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).BuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						if (num2 != (uint)(40))
						{
							goto IL_0199;
						}
						num = 5;
						continue;
					case 2:
						((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 11:
						((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						((Cfg.Script.CT_CheckBuffCharacterCnt)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 1);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 3 : 10);
						continue;
					case 0:
						if (num2 == (uint)16)
						{
							num = 7;
							continue;
						}
						goto IL_0199;
					case 3:
						{
							num = ((num2 != (uint)8) ? 0 : 12);
							continue;
						}
						IL_0199:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}

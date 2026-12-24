namespace Cfg.Script
{
	public sealed class CT_CheckCharacterArea : IMessage<CT_CheckCharacterArea>, IMessage, IEquatable<CT_CheckCharacterArea>, IDeepCloneable<CT_CheckCharacterArea>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckCharacterArea> _parser = new MessageParser<CT_CheckCharacterArea>(() => new CT_CheckCharacterArea());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int IpidFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipid_;

		public const int BuffTypeFieldNumber = 3;

		private global::Cfg.Board.ECellBuff buffType_;

		public const int TypeFieldNumber = 4;

		private EBoardArea type_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckCharacterArea> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[62];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckCharacterArea.Descriptor;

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
		public EBoardArea Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterArea()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterArea(CT_CheckCharacterArea other)
			: this()
		{
			invert_ = other.invert_;
			ipid_ = other.ipid_;
			buffType_ = other.buffType_;
			type_ = other.type_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterArea Clone()
		{
			return new CT_CheckCharacterArea(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckCharacterArea)(this)).Equals((Cfg.Script.CT_CheckCharacterArea)(other as CT_CheckCharacterArea));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckCharacterArea other)
		{
			int num = ((other == null) ? 10 : 6);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(1) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CheckCharacterArea)(this)).Ipid != ((Cfg.Script.CT_CheckCharacterArea)(other)).Ipid) ? 5 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Script.CT_CheckCharacterArea)(this)).BuffType != ((Cfg.Script.CT_CheckCharacterArea)(other)).BuffType) ? 8 : 4);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Script.CT_CheckCharacterArea)(this)).Type != ((Cfg.Script.CT_CheckCharacterArea)(other)).Type) ? 3 : 9);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Script.CT_CheckCharacterArea)(this)).Invert == ((Cfg.Script.CT_CheckCharacterArea)(other)).Invert) ? 2 : 1);
					break;
				case 6:
					num = ((other == this) ? 11 : 7);
					break;
				case 9:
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
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckCharacterArea)(this)).Invert.GetHashCode();
					goto IL_0191;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterArea)(this)).Type.GetHashCode()));
					goto IL_0112;
				case 5:
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0185;
				case 0:
					num2 ^= ((Cfg.Script.CT_CheckCharacterArea)(this)).Ipid.GetHashCode();
					goto IL_0185;
				case 6:
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).Type != EBoardArea.AllBoard)
					{
						num = 1;
						continue;
					}
					goto IL_0112;
				case 3:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_0191;
				case 8:
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 7;
						continue;
					}
					goto IL_003b;
				case 7:
					{
						num2 ^= ((Cfg.Script.CT_CheckCharacterArea)(this)).BuffType.GetHashCode();
						goto IL_003b;
					}
					IL_003b:
					num = 6;
					continue;
					IL_0112:
					num = 3;
					continue;
					IL_0191:
					num = 5;
					continue;
					IL_0185:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					return;
				case 7:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckCharacterArea)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0064;
				case 2:
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).Type != EBoardArea.AllBoard)
					{
						num = 4;
						continue;
					}
					goto IL_00ec;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterArea)(this)).Type));
					goto IL_00ec;
				default:
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).Invert)
					{
						num = 1;
						continue;
					}
					goto IL_0064;
				case 9:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterArea)(this)).BuffType));
					goto IL_009c;
				case 5:
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 9;
						continue;
					}
					goto IL_009c;
				case 6:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterArea)(this)).Ipid));
						break;
					}
					IL_0064:
					num = 5;
					continue;
					IL_009c:
					num = 2;
					continue;
					IL_00ec:
					num = 0;
					continue;
				}
				num = 8;
			}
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
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterArea)(this)).Ipid));
					goto IL_00a0;
				case 9:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_007f;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).Invert)
					{
						num = 9;
						continue;
					}
					goto IL_007f;
				case 5:
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 4;
						continue;
					}
					goto IL_01c1;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterArea)(this)).BuffType))));
					goto IL_01c1;
				case 1:
					if (((Cfg.Script.CT_CheckCharacterArea)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_00a0;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterArea)(this)).Type))));
					goto IL_01a4;
				case 2:
					{
						if (((Cfg.Script.CT_CheckCharacterArea)(this)).Type != EBoardArea.AllBoard)
						{
							num = 8;
							continue;
						}
						goto IL_01a4;
					}
					IL_007f:
					num = 1;
					continue;
					IL_01a4:
					num = 6;
					continue;
					IL_00a0:
					num = 5;
					continue;
					IL_01c1:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckCharacterArea other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_571_default;
			__obf_state_571_6:
				((Cfg.Script.CT_CheckCharacterArea)(this)).Type = (Cfg.Script.EBoardArea)((int)((Cfg.Script.CT_CheckCharacterArea)(other)).Type);
				goto IL_013a;
			__obf_state_571_1:
				((Cfg.Script.CT_CheckCharacterArea)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Script.CT_CheckCharacterArea)(other)).Ipid);
				goto IL_00f1;
			__obf_state_571_3:
				if (((Cfg.Script.CT_CheckCharacterArea)(other)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_571_8;
				}
				goto IL_00fc;
			__obf_state_571_8:
				((Cfg.Script.CT_CheckCharacterArea)(this)).BuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Script.CT_CheckCharacterArea)(other)).BuffType);
				goto IL_00fc;
			__obf_state_571_0:
				if (((Cfg.Script.CT_CheckCharacterArea)(other)).Type != EBoardArea.AllBoard)
				{
					goto __obf_state_571_6;
				}
				goto IL_013a;
			__obf_state_571_5:
				if (((Cfg.Script.CT_CheckCharacterArea)(other)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_571_1;
				}
				goto IL_00f1;
			__obf_state_571_4:
				((Cfg.Script.CT_CheckCharacterArea)(this)).Invert = ((((Cfg.Script.CT_CheckCharacterArea)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00e6;
			__obf_state_571_default:
				if (((Cfg.Script.CT_CheckCharacterArea)(other)).Invert)
				{
					goto __obf_state_571_4;
				}
				goto IL_00e6;
			__obf_state_571_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e6:
				goto __obf_state_571_5;
			IL_00f1:
				goto __obf_state_571_3;
			IL_013a:
				goto __obf_state_571_2;
			IL_00fc:
				goto __obf_state_571_0;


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
					case 5:
						((Cfg.Script.CT_CheckCharacterArea)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 > (uint)16) ? 3 : 4);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 3:
						num = ((num2 != (uint)(24)) ? 0 : 8);
						continue;
					case 0:
						if (num2 == (uint)32)
						{
							num = 7;
							continue;
						}
						goto IL_016b;
					case 8:
						((Cfg.Script.CT_CheckCharacterArea)(this)).BuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						((Cfg.Script.CT_CheckCharacterArea)(this)).Type = (Cfg.Script.EBoardArea)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)8) ? 5 : 2);
						continue;
					case 10:
						((Cfg.Script.CT_CheckCharacterArea)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						{
							if (num2 == (uint)16)
							{
								num = 10;
								continue;
							}
							goto IL_016b;
						}
						IL_016b:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

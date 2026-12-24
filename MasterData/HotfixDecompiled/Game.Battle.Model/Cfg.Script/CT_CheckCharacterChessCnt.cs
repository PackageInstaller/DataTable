namespace Cfg.Script
{
	public sealed class CT_CheckCharacterChessCnt : IMessage<CT_CheckCharacterChessCnt>, IMessage, IEquatable<CT_CheckCharacterChessCnt>, IDeepCloneable<CT_CheckCharacterChessCnt>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckCharacterChessCnt> _parser = new MessageParser<CT_CheckCharacterChessCnt>(() => new CT_CheckCharacterChessCnt());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CheckRangeFieldNumber = 2;

		private EChessCheckRange checkRange_;

		public const int CmpTypeFieldNumber = 3;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 4;

		private int value_;

		public const int IpListFieldNumber = 5;

		private static readonly FieldCodec<global::Cfg.IpCharacter.IPCharacterEnum> _repeated_ipList_codec = FieldCodec.ForEnum(((uint)ExprUtility.Add((878968331), (-878968291))), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<global::Cfg.IpCharacter.IPCharacterEnum, int>)((global::Cfg.IpCharacter.IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, global::Cfg.IpCharacter.IPCharacterEnum>)((int x) => (global::Cfg.IpCharacter.IPCharacterEnum)x)));

		private readonly RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> ipList_ = new RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum>();

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckCharacterChessCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1701099547), (-457783901))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckCharacterChessCnt.Descriptor;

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
		public EChessCheckRange CheckRange
		{
			get
			{
				return checkRange_;
			}
			set
			{
				checkRange_ = value;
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
		public RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> IpList => ipList_;

		[DebuggerNonUserCode]
		public CT_CheckCharacterChessCnt()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterChessCnt(CT_CheckCharacterChessCnt other)
			: this()
		{
			invert_ = other.invert_;
			checkRange_ = other.checkRange_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			ipList_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterChessCnt Clone()
		{
			return new CT_CheckCharacterChessCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Equals((Cfg.Script.CT_CheckCharacterChessCnt)(other as CT_CheckCharacterChessCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckCharacterChessCnt other)
		{
			int num = ((other == null) ? 12 : 13);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CmpType == ((Cfg.Script.CT_CheckCharacterChessCnt)(other)).CmpType) ? 3 : 1);
					break;
				case 7:
					num = ((((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CheckRange != ((Cfg.Script.CT_CheckCharacterChessCnt)(other)).CheckRange) ? 0 : 4);
					break;
				case 10:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					num = (((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipList_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipList_)) ? 11 : 8);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Value != ((Cfg.Script.CT_CheckCharacterChessCnt)(other)).Value) ? 10 : 6);
					break;
				case 5:
					num = ((((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Invert != ((Cfg.Script.CT_CheckCharacterChessCnt)(other)).Invert) ? 2 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 13:
					num = ((other == this) ? 9 : 5);
					break;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= ((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CmpType.GetHashCode();
					goto IL_008c;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CheckRange.GetHashCode();
					goto IL_0126;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ipList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 4;
						continue;
					}
					goto IL_008c;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Invert.GetHashCode()));
					goto IL_003b;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Invert)
					{
						num = 6;
						continue;
					}
					goto IL_003b;
				case 3:
					if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 2;
						continue;
					}
					goto IL_0126;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Value.GetHashCode()));
					goto IL_015c;
				case 1:
					{
						if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Value != 0)
						{
							num = 9;
							continue;
						}
						goto IL_015c;
					}
					IL_015c:
					num = 0;
					continue;
					IL_0126:
					num = 8;
					continue;
					IL_003b:
					num = 3;
					continue;
					IL_008c:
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
						goto __obf_state_547_default;
			__obf_state_547_0:
				if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Value != 0)
				{
					goto __obf_state_547_7;
				}
				goto IL_00bc;
			__obf_state_547_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CheckRange));
				goto IL_01c1;
			__obf_state_547_6:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_547_9;
				}
				return;
			__obf_state_547_3:
				if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_547_4;
				}
				goto IL_00b1;
			__obf_state_547_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CmpType));
				goto IL_00b1;
			__obf_state_547_5:
				if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_547_8;
				}
				goto IL_01c1;
			__obf_state_547_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_011b;
			__obf_state_547_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Value));
				goto IL_00bc;
			__obf_state_547_default:
				if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Invert)
				{
					goto __obf_state_547_1;
				}
				goto IL_011b;
			__obf_state_547_9:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_011b:
				goto __obf_state_547_5;
			IL_01c1:
				goto __obf_state_547_3;
			IL_00b1:
				goto __obf_state_547_0;
			IL_00bc:
				goto __obf_state_547_6;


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
				case 1:
					num2 += ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipList_codec));
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CheckRange))));
					goto IL_01a1;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 9;
						continue;
					}
					goto IL_01a1;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CmpType));
					goto IL_006e;
				case 0:
					if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Value != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0133;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Invert)
					{
						num = 8;
						continue;
					}
					goto IL_018b;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Value));
					goto IL_0133;
				case 5:
					if (((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 4;
						continue;
					}
					goto IL_006e;
				case 8:
					{
						num2 += 2;
						goto IL_018b;
					}
					IL_018b:
					num = 3;
					continue;
					IL_01a1:
					num = 5;
					continue;
					IL_0133:
					num = 1;
					continue;
					IL_006e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckCharacterChessCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_548_default;
			__obf_state_548_6:
				if (((Cfg.Script.CT_CheckCharacterChessCnt)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_548_8;
				}
				goto IL_0061;
			__obf_state_548_2:
				if (((Cfg.Script.CT_CheckCharacterChessCnt)(other)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_548_4;
				}
				goto IL_0042;
			__obf_state_548_5:
				if (((Cfg.Script.CT_CheckCharacterChessCnt)(other)).Value != 0)
				{
					goto __obf_state_548_0;
				}
				goto IL_0071;
			__obf_state_548_0:
				((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Value = (((Cfg.Script.CT_CheckCharacterChessCnt)(other)).Value);
				goto IL_0071;
			__obf_state_548_3:
				((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Invert = ((((Cfg.Script.CT_CheckCharacterChessCnt)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00ba;
			__obf_state_548_default:
				if (((Cfg.Script.CT_CheckCharacterChessCnt)(other)).Invert)
				{
					goto __obf_state_548_3;
				}
				goto IL_00ba;
			__obf_state_548_8:
				((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckCharacterChessCnt)(other)).CmpType);
				goto IL_0061;
			__obf_state_548_4:
				((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CheckRange = (Cfg.Script.EChessCheckRange)((int)((Cfg.Script.CT_CheckCharacterChessCnt)(other)).CheckRange);
				goto IL_0042;
			__obf_state_548_1:
				{
					((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipList_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.ipList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0042:
				goto __obf_state_548_6;
			IL_00ba:
				goto __obf_state_548_2;
			IL_0071:
				goto __obf_state_548_1;
			IL_0061:
				goto __obf_state_548_5;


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
					case 2:
						((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CheckRange = (Cfg.Script.EChessCheckRange)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						((Cfg.Script.CT_CheckCharacterChessCnt)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 9 : 2);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 11;
							continue;
						}
						return;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if (num2 != (uint)(42))
						{
							goto IL_004e;
						}
						goto IL_00df;
					case 9:
						if (num2 == (uint)(24))
						{
							num = 12;
							continue;
						}
						goto IL_004e;
					case 10:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 8;
							continue;
						}
						goto IL_00df;
					case 6:
						((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipList_codec));
						break;
					case 7:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					default:
						num = ((num2 > (uint)(24)) ? 1 : 7);
						continue;
					case 3:
						((Cfg.Script.CT_CheckCharacterChessCnt)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 1:
						{
							num = ((num2 == (uint)32) ? 6 : 10);
							continue;
						}
						IL_004e:
						num = 13;
						continue;
						IL_00df:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}

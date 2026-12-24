namespace Cfg.IpCharacter
{
	public sealed class CCultivationAttribute : IMessage<CCultivationAttribute>, IMessage, IEquatable<CCultivationAttribute>, IDeepCloneable<CCultivationAttribute>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationAttribute> _parser = new MessageParser<CCultivationAttribute>(() => new CCultivationAttribute());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private IPCharacterEnum id_;

		public const int BasicPressureFieldNumber = 2;

		private int basicPressure_;

		public const int MaxPressureFieldNumber = 3;

		private int maxPressure_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationAttribute> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationAttribute.Descriptor;

		[DebuggerNonUserCode]
		public IPCharacterEnum Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BasicPressure
		{
			get
			{
				return basicPressure_;
			}
			set
			{
				basicPressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxPressure
		{
			get
			{
				return maxPressure_;
			}
			set
			{
				maxPressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationAttribute()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationAttribute(CCultivationAttribute other)
			: this()
		{
			id_ = other.id_;
			basicPressure_ = other.basicPressure_;
			maxPressure_ = other.maxPressure_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationAttribute Clone()
		{
			return new CCultivationAttribute(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationAttribute)(this)).Equals((CCultivationAttribute)(other as CCultivationAttribute));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationAttribute other)
		{
			int num = ((other == null) ? 8 : 9);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((CCultivationAttribute)(this)).BasicPressure != ((CCultivationAttribute)(other)).BasicPressure) ? 6 : 2);
					break;
				case 2:
					num = ((((CCultivationAttribute)(this)).MaxPressure != ((CCultivationAttribute)(other)).MaxPressure) ? 5 : 1);
					break;
				case 9:
					num = ((other == this) ? 3 : 7);
					break;
				case 7:
					num = ((((CCultivationAttribute)(this)).Id == ((CCultivationAttribute)(other)).Id) ? 0 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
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
				case 7:
					num2 = ExprUtility.Xor((num2), (((CCultivationAttribute)(this)).Id.GetHashCode()));
					goto IL_00c5;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CCultivationAttribute)(this)).MaxPressure.GetHashCode()));
					goto IL_00ef;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCultivationAttribute)(this)).Id != IPCharacterEnum.None)
					{
						num = 7;
						continue;
					}
					goto IL_00c5;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((CCultivationAttribute)(this)).MaxPressure != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ef;
				case 1:
					num2 = ExprUtility.Xor((num2), (((CCultivationAttribute)(this)).BasicPressure.GetHashCode()));
					goto IL_0135;
				case 2:
					{
						if (((CCultivationAttribute)(this)).BasicPressure != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0135;
					}
					IL_0135:
					num = 6;
					continue;
					IL_00ef:
					num = 0;
					continue;
					IL_00c5:
					num = 2;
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
						goto __obf_state_832_default;
			__obf_state_832_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationAttribute)(this)).BasicPressure));
				goto IL_0092;
			__obf_state_832_5:
				if (((CCultivationAttribute)(this)).MaxPressure != 0)
				{
					goto __obf_state_832_3;
				}
				goto IL_007b;
			__obf_state_832_0:
				if (((CCultivationAttribute)(this)).BasicPressure != 0)
				{
					goto __obf_state_832_1;
				}
				goto IL_0092;
			__obf_state_832_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_832_default:
				if (((CCultivationAttribute)(this)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_832_7;
				}
				goto IL_00ea;
			__obf_state_832_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationAttribute)(this)).Id));
				goto IL_00ea;
			__obf_state_832_6:
				if (_unknownFields != null)
				{
					goto __obf_state_832_4;
				}
				return;
			__obf_state_832_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationAttribute)(this)).MaxPressure));
					goto IL_007b;
				}
			IL_0092:
				goto __obf_state_832_5;
			IL_007b:
				goto __obf_state_832_6;
			IL_00ea:
				goto __obf_state_832_0;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((CCultivationAttribute)(this)).MaxPressure != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0036;
				default:
					num2 = 0;
					if (((CCultivationAttribute)(this)).Id != IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_00a1;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationAttribute)(this)).BasicPressure));
					goto IL_008b;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationAttribute)(this)).MaxPressure))));
					goto IL_0036;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((CCultivationAttribute)(this)).Id))));
					goto IL_00a1;
				case 4:
					{
						if (((CCultivationAttribute)(this)).BasicPressure != 0)
						{
							num = 2;
							continue;
						}
						goto IL_008b;
					}
					IL_008b:
					num = 5;
					continue;
					IL_0036:
					num = 3;
					continue;
					IL_00a1:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationAttribute other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_833_default;
			__obf_state_833_4:
				((CCultivationAttribute)(this)).MaxPressure = (((CCultivationAttribute)(other)).MaxPressure);
				goto IL_0052;
			__obf_state_833_6:
				((CCultivationAttribute)(this)).BasicPressure = (((CCultivationAttribute)(other)).BasicPressure);
				goto IL_005b;
			__obf_state_833_0:
				((CCultivationAttribute)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)((int)((CCultivationAttribute)(other)).Id);
				goto IL_006b;
			__obf_state_833_5:
				if (((CCultivationAttribute)(other)).BasicPressure != 0)
				{
					goto __obf_state_833_6;
				}
				goto IL_005b;
			__obf_state_833_default:
				if (((CCultivationAttribute)(other)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_833_0;
				}
				goto IL_006b;
			__obf_state_833_2:
				if (((CCultivationAttribute)(other)).MaxPressure != 0)
				{
					goto __obf_state_833_4;
				}
				goto IL_0052;
			__obf_state_833_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005b:
				goto __obf_state_833_2;
			IL_0052:
				goto __obf_state_833_3;
			IL_006b:
				goto __obf_state_833_5;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 5:
						((CCultivationAttribute)(this)).MaxPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 5);
						continue;
					case 6:
						((CCultivationAttribute)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 6);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((CCultivationAttribute)(this)).BasicPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 0 : 3);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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

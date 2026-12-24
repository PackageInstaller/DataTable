namespace Cfg.Style
{
	public sealed class CCharacterStyle : IMessage<CCharacterStyle>, IMessage, IEquatable<CCharacterStyle>, IDeepCloneable<CCharacterStyle>, IBufferMessage
	{
		private static readonly MessageParser<CCharacterStyle> _parser = new MessageParser<CCharacterStyle>(() => new CCharacterStyle());

		private UnknownFieldSet _unknownFields;

		public const int ConfigIDFieldNumber = 1;

		private int configID_;

		public const int StyleIDFieldNumber = 2;

		private int styleID_;

		public const int NameFieldNumber = 3;

		private string name_ = "";

		public const int IconFieldNumber = 4;

		private string icon_ = "";

		public const int DefaultPSkillIDFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_defaultPSkillID_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((-890109571), (890109613))));

		private readonly RepeatedField<int> defaultPSkillID_ = new RepeatedField<int>();

		public const int ChangeTypeFieldNumber = 6;

		private EStyleChangeType changeType_;

		public const int DescFieldNumber = 7;

		private string desc_ = "";

		public const int StyleTokenFieldNumber = 8;

		private static readonly FieldCodec<global::Cfg.Token.ETokenType> _repeated_styleToken_codec = FieldCodec.ForEnum(((uint)64), (Func<Cfg.Token.ETokenType, int>)((Func<global::Cfg.Token.ETokenType, int>)((global::Cfg.Token.ETokenType x) => (int)x)), (Func<int, Cfg.Token.ETokenType>)((Func<int, global::Cfg.Token.ETokenType>)((int x) => (global::Cfg.Token.ETokenType)x)));

		private readonly RepeatedField<global::Cfg.Token.ETokenType> styleToken_ = new RepeatedField<global::Cfg.Token.ETokenType>();

		public const int VideoPathFieldNumber = 9;

		private string videoPath_ = "";

		public const int WWiseIDFieldNumber = 10;

		private int wWiseID_;

		public const int SkillIDsFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_skillIDs_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> skillIDs_ = new RepeatedField<int>();

		public const int TagFieldNumber = 12;

		private EStyleTag tag_;

		[DebuggerNonUserCode]
		public static MessageParser<CCharacterStyle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStyleReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Style.CCharacterStyle.Descriptor;

		[DebuggerNonUserCode]
		public int ConfigID
		{
			get
			{
				return configID_;
			}
			set
			{
				configID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StyleID
		{
			get
			{
				return styleID_;
			}
			set
			{
				styleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> DefaultPSkillID => defaultPSkillID_;

		[DebuggerNonUserCode]
		public EStyleChangeType ChangeType
		{
			get
			{
				return changeType_;
			}
			set
			{
				changeType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Token.ETokenType> StyleToken => styleToken_;

		[DebuggerNonUserCode]
		public string VideoPath
		{
			get
			{
				return videoPath_;
			}
			set
			{
				videoPath_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int WWiseID
		{
			get
			{
				return wWiseID_;
			}
			set
			{
				wWiseID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> SkillIDs => skillIDs_;

		[DebuggerNonUserCode]
		public EStyleTag Tag
		{
			get
			{
				return tag_;
			}
			set
			{
				tag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCharacterStyle()
		{
		}

		[DebuggerNonUserCode]
		public CCharacterStyle(CCharacterStyle other)
			: this()
		{
			configID_ = other.configID_;
			styleID_ = other.styleID_;
			name_ = other.name_;
			icon_ = other.icon_;
			defaultPSkillID_ = ((RepeatedField<int>)(other.defaultPSkillID_)).Clone();
			changeType_ = other.changeType_;
			desc_ = other.desc_;
			styleToken_ = ((RepeatedField<Cfg.Token.ETokenType>)(other.styleToken_)).Clone();
			videoPath_ = other.videoPath_;
			wWiseID_ = other.wWiseID_;
			skillIDs_ = ((RepeatedField<int>)(other.skillIDs_)).Clone();
			tag_ = other.tag_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCharacterStyle Clone()
		{
			return new CCharacterStyle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Style.CCharacterStyle)(this)).Equals((Cfg.Style.CCharacterStyle)(other as CCharacterStyle));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacterStyle other)
		{
			int num = ((other == null) ? 3 : 23);
			while (true)
			{
				switch (num)
				{
				case 25:
					num = (((RepeatedField<int>)(skillIDs_)).Equals((RepeatedField<int>)(other.skillIDs_)) ? 26 : 17);
					break;
				case 7:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.Token.ETokenType>)(styleToken_)).Equals((RepeatedField<Cfg.Token.ETokenType>)(other.styleToken_))) ? 11 : 27);
					break;
				case 21:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Style.CCharacterStyle)(this)).Desc != ((Cfg.Style.CCharacterStyle)(other)).Desc) ? 7 : 1);
					break;
				case 18:
					num = ((((Cfg.Style.CCharacterStyle)(this)).WWiseID == ((Cfg.Style.CCharacterStyle)(other)).WWiseID) ? 25 : 24);
					break;
				case 14:
					num = ((!(((Cfg.Style.CCharacterStyle)(this)).Icon != ((Cfg.Style.CCharacterStyle)(other)).Icon)) ? 15 : 16);
					break;
				case 4:
					num = ((!(((Cfg.Style.CCharacterStyle)(this)).Name != ((Cfg.Style.CCharacterStyle)(other)).Name)) ? 14 : 22);
					break;
				case 26:
					num = ((((Cfg.Style.CCharacterStyle)(this)).Tag != ((Cfg.Style.CCharacterStyle)(other)).Tag) ? 0 : 20);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					num = ((!(((Cfg.Style.CCharacterStyle)(this)).VideoPath != ((Cfg.Style.CCharacterStyle)(other)).VideoPath)) ? 18 : 21);
					break;
				case 6:
					num = ((((Cfg.Style.CCharacterStyle)(this)).ChangeType != ((Cfg.Style.CCharacterStyle)(other)).ChangeType) ? 2 : 8);
					break;
				case 9:
					num = ((((Cfg.Style.CCharacterStyle)(this)).ConfigID == ((Cfg.Style.CCharacterStyle)(other)).ConfigID) ? 19 : 5);
					break;
				case 19:
					num = ((((Cfg.Style.CCharacterStyle)(this)).StyleID != ((Cfg.Style.CCharacterStyle)(other)).StyleID) ? 13 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 22:
					return (byte)(0) != 0;
				case 24:
					return (byte)(0) != 0;
				case 23:
					num = ((other != this) ? 9 : 10);
					break;
				case 15:
					num = (((RepeatedField<int>)(defaultPSkillID_)).Equals((RepeatedField<int>)(other.defaultPSkillID_)) ? 6 : 12);
					break;
				case 5:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 18;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 ^= skillIDs_.GetHashCode();
					if (((Cfg.Style.CCharacterStyle)(this)).Tag != EStyleTag.Tank)
					{
						num = 7;
						continue;
					}
					goto IL_01c0;
				case 14:
					num2 = ExprUtility.Xor((num2), (((Cfg.Style.CCharacterStyle)(this)).Icon.GetHashCode()));
					goto IL_0224;
				case 10:
					num2 = ExprUtility.Xor((num2), (defaultPSkillID_.GetHashCode()));
					if (((Cfg.Style.CCharacterStyle)(this)).ChangeType != EStyleChangeType.Nan)
					{
						num = 8;
						continue;
					}
					goto IL_00e8;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.Style.CCharacterStyle)(this)).VideoPath.GetHashCode()));
					goto IL_02cd;
				case 2:
					num2 ^= ((Cfg.Style.CCharacterStyle)(this)).WWiseID.GetHashCode();
					goto IL_0296;
				case 5:
					num2 ^= ((Cfg.Style.CCharacterStyle)(this)).Name.GetHashCode();
					goto IL_033c;
				case 1:
					num2 ^= styleToken_.GetHashCode();
					if (((Cfg.Style.CCharacterStyle)(this)).VideoPath.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_02cd;
				case 7:
					num2 ^= ((Cfg.Style.CCharacterStyle)(this)).Tag.GetHashCode();
					goto IL_01c0;
				case 15:
					if (((Cfg.Style.CCharacterStyle)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_033c;
				case 19:
					num2 ^= ((Cfg.Style.CCharacterStyle)(this)).StyleID.GetHashCode();
					goto IL_01e4;
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 16:
					num2 = ExprUtility.Xor((num2), (((Cfg.Style.CCharacterStyle)(this)).Desc.GetHashCode()));
					goto IL_0130;
				default:
					num2 = 1;
					if (((Cfg.Style.CCharacterStyle)(this)).ConfigID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_030c;
				case 8:
					num2 ^= ((Cfg.Style.CCharacterStyle)(this)).ChangeType.GetHashCode();
					goto IL_00e8;
				case 6:
					if (((Cfg.Style.CCharacterStyle)(this)).WWiseID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0296;
				case 11:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Style.CCharacterStyle)(this)).StyleID != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01e4;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Style.CCharacterStyle)(this)).ConfigID.GetHashCode()));
					goto IL_030c;
				case 4:
					if (((Cfg.Style.CCharacterStyle)(this)).Desc.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0130;
				case 17:
					{
						if (((Cfg.Style.CCharacterStyle)(this)).Icon.Length != 0)
						{
							num = 14;
							continue;
						}
						goto IL_0224;
					}
					IL_02cd:
					num = 6;
					continue;
					IL_01c0:
					num = 11;
					continue;
					IL_00e8:
					num = 4;
					continue;
					IL_030c:
					num = 3;
					continue;
					IL_0130:
					num = 1;
					continue;
					IL_01e4:
					num = 15;
					continue;
					IL_0224:
					num = 10;
					continue;
					IL_033c:
					num = 17;
					continue;
					IL_0296:
					num = 12;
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
						goto __obf_state_403_default;
			__obf_state_403_2:
				((RepeatedField<Cfg.Token.ETokenType>)(styleToken_)).WriteTo(ref output, (FieldCodec<Cfg.Token.ETokenType>)(_repeated_styleToken_codec));
				if (((Cfg.Style.CCharacterStyle)(this)).VideoPath.Length != 0)
				{
					goto __obf_state_403_4;
				}
				goto IL_0186;
			__obf_state_403_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Style.CCharacterStyle)(this)).WWiseID));
				goto IL_0191;
			__obf_state_403_3:
				if (((Cfg.Style.CCharacterStyle)(this)).StyleID != 0)
				{
					goto __obf_state_403_19;
				}
				goto IL_0061;
			__obf_state_403_15:
				if (((Cfg.Style.CCharacterStyle)(this)).Name.Length != 0)
				{
					goto __obf_state_403_8;
				}
				goto IL_0239;
			__obf_state_403_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Style.CCharacterStyle)(this)).Desc));
				goto IL_00e1;
			__obf_state_403_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Style.CCharacterStyle)(this)).Name));
				goto IL_0239;
			__obf_state_403_0:
				((RepeatedField<int>)(defaultPSkillID_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_defaultPSkillID_codec));
				if (((Cfg.Style.CCharacterStyle)(this)).ChangeType != EStyleChangeType.Nan)
				{
					goto __obf_state_403_1;
				}
				goto IL_03b0;
			__obf_state_403_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Style.CCharacterStyle)(this)).StyleID));
				goto IL_0061;
			__obf_state_403_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Style.CCharacterStyle)(this)).Tag));
				goto IL_00d6;
			__obf_state_403_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Style.CCharacterStyle)(this)).ConfigID));
				goto IL_017b;
			__obf_state_403_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Style.CCharacterStyle)(this)).Icon));
				goto IL_0106;
			__obf_state_403_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Style.CCharacterStyle)(this)).VideoPath));
				goto IL_0186;
			__obf_state_403_7:
				if (((Cfg.Style.CCharacterStyle)(this)).Icon.Length != 0)
				{
					goto __obf_state_403_16;
				}
				goto IL_0106;
			__obf_state_403_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_403_13:
				((RepeatedField<int>)(skillIDs_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_skillIDs_codec));
				if (((Cfg.Style.CCharacterStyle)(this)).Tag != EStyleTag.Tank)
				{
					goto __obf_state_403_6;
				}
				goto IL_00d6;
			__obf_state_403_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Style.CCharacterStyle)(this)).ChangeType));
				goto IL_03b0;
			__obf_state_403_18:
				if (((Cfg.Style.CCharacterStyle)(this)).WWiseID != 0)
				{
					goto __obf_state_403_10;
				}
				goto IL_0191;
			__obf_state_403_14:
				if (((Cfg.Style.CCharacterStyle)(this)).Desc.Length != 0)
				{
					goto __obf_state_403_12;
				}
				goto IL_00e1;
			__obf_state_403_default:
				if (((Cfg.Style.CCharacterStyle)(this)).ConfigID != 0)
				{
					goto __obf_state_403_5;
				}
				goto IL_017b;
			__obf_state_403_17:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_403_9;
					}
					return;
				}
			IL_0239:
				goto __obf_state_403_7;
			IL_0186:
				goto __obf_state_403_18;
			IL_0061:
				goto __obf_state_403_15;
			IL_0106:
				goto __obf_state_403_0;
			IL_017b:
				goto __obf_state_403_3;
			IL_00d6:
				goto __obf_state_403_17;
			IL_0191:
				goto __obf_state_403_13;
			IL_03b0:
				goto __obf_state_403_14;
			IL_00e1:
				goto __obf_state_403_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Style.CCharacterStyle)(this)).Desc))));
					goto IL_03b2;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Style.CCharacterStyle)(this)).ChangeType));
					goto IL_00e3;
				case 5:
					if (((Cfg.Style.CCharacterStyle)(this)).Icon.Length != 0)
					{
						num = 19;
						continue;
					}
					goto IL_00a9;
				case 11:
					if (((Cfg.Style.CCharacterStyle)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_033f;
				case 4:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 13:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Style.CCharacterStyle)(this)).Name));
					goto IL_033f;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Style.CCharacterStyle)(this)).ConfigID));
					goto IL_0329;
				case 19:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Style.CCharacterStyle)(this)).Icon))));
					goto IL_00a9;
				case 8:
					num2 += ((RepeatedField<Cfg.Token.ETokenType>)(styleToken_)).CalculateSize((FieldCodec<Cfg.Token.ETokenType>)(_repeated_styleToken_codec));
					if (((Cfg.Style.CCharacterStyle)(this)).VideoPath.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_039c;
				default:
					num2 = 0;
					if (((Cfg.Style.CCharacterStyle)(this)).ConfigID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0329;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Style.CCharacterStyle)(this)).StyleID))))));
					goto IL_0217;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Style.CCharacterStyle)(this)).VideoPath))));
					goto IL_039c;
				case 17:
					if (((Cfg.Style.CCharacterStyle)(this)).WWiseID != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0093;
				case 18:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Style.CCharacterStyle)(this)).WWiseID));
					goto IL_0093;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Style.CCharacterStyle)(this)).Tag));
					goto IL_009e;
				case 14:
					if (((Cfg.Style.CCharacterStyle)(this)).StyleID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0217;
				case 6:
					if (((Cfg.Style.CCharacterStyle)(this)).Desc.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_03b2;
				case 15:
					num2 += ((RepeatedField<int>)(defaultPSkillID_)).CalculateSize((FieldCodec<int>)(_repeated_defaultPSkillID_codec));
					if (((Cfg.Style.CCharacterStyle)(this)).ChangeType != EStyleChangeType.Nan)
					{
						num = 10;
						continue;
					}
					goto IL_00e3;
				case 16:
					{
						num2 += ((RepeatedField<int>)(skillIDs_)).CalculateSize((FieldCodec<int>)(_repeated_skillIDs_codec));
						if (((Cfg.Style.CCharacterStyle)(this)).Tag != EStyleTag.Tank)
						{
							num = 7;
							continue;
						}
						goto IL_009e;
					}
					IL_033f:
					num = 5;
					continue;
					IL_009e:
					num = 4;
					continue;
					IL_03b2:
					num = 8;
					continue;
					IL_0093:
					num = 16;
					continue;
					IL_0217:
					num = 11;
					continue;
					IL_00a9:
					num = 15;
					continue;
					IL_039c:
					num = 17;
					continue;
					IL_0329:
					num = 14;
					continue;
					IL_00e3:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacterStyle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_404_default;
			__obf_state_404_5:
				((Cfg.Style.CCharacterStyle)(this)).VideoPath = (string)(((Cfg.Style.CCharacterStyle)(other)).VideoPath);
				goto IL_01db;
			__obf_state_404_3:
				if (((Cfg.Style.CCharacterStyle)(other)).WWiseID != 0)
				{
					goto __obf_state_404_17;
				}
				goto IL_022b;
			__obf_state_404_8:
				((Cfg.Style.CCharacterStyle)(this)).StyleID = (((Cfg.Style.CCharacterStyle)(other)).StyleID);
				goto IL_0134;
			__obf_state_404_9:
				((RepeatedField<Cfg.Token.ETokenType>)(styleToken_)).Add((IEnumerable<Cfg.Token.ETokenType>)(other.styleToken_));
				if (((Cfg.Style.CCharacterStyle)(other)).VideoPath.Length != 0)
				{
					goto __obf_state_404_5;
				}
				goto IL_01db;
			__obf_state_404_14:
				((Cfg.Style.CCharacterStyle)(this)).Icon = (string)(((Cfg.Style.CCharacterStyle)(other)).Icon);
				goto IL_0062;
			__obf_state_404_16:
				if (((Cfg.Style.CCharacterStyle)(other)).Desc.Length != 0)
				{
					goto __obf_state_404_6;
				}
				goto IL_0189;
			__obf_state_404_6:
				((Cfg.Style.CCharacterStyle)(this)).Desc = (string)(((Cfg.Style.CCharacterStyle)(other)).Desc);
				goto IL_0189;
			__obf_state_404_7:
				((Cfg.Style.CCharacterStyle)(this)).Tag = (Cfg.Style.EStyleTag)((int)((Cfg.Style.CCharacterStyle)(other)).Tag);
				goto IL_00c8;
			__obf_state_404_1:
				if (((Cfg.Style.CCharacterStyle)(other)).Icon.Length != 0)
				{
					goto __obf_state_404_14;
				}
				goto IL_0062;
			__obf_state_404_11:
				((Cfg.Style.CCharacterStyle)(this)).ChangeType = (Cfg.Style.EStyleChangeType)((int)((Cfg.Style.CCharacterStyle)(other)).ChangeType);
				goto IL_0220;
			__obf_state_404_default:
				if (((Cfg.Style.CCharacterStyle)(other)).ConfigID != 0)
				{
					goto __obf_state_404_18;
				}
				goto IL_027a;
			__obf_state_404_10:
				if (((Cfg.Style.CCharacterStyle)(other)).Name.Length != 0)
				{
					goto __obf_state_404_2;
				}
				goto IL_0264;
			__obf_state_404_17:
				((Cfg.Style.CCharacterStyle)(this)).WWiseID = (((Cfg.Style.CCharacterStyle)(other)).WWiseID);
				goto IL_022b;
			__obf_state_404_18:
				((Cfg.Style.CCharacterStyle)(this)).ConfigID = (((Cfg.Style.CCharacterStyle)(other)).ConfigID);
				goto IL_027a;
			__obf_state_404_4:
				((RepeatedField<int>)(skillIDs_)).Add((IEnumerable<int>)(other.skillIDs_));
				if (((Cfg.Style.CCharacterStyle)(other)).Tag != EStyleTag.Tank)
				{
					goto __obf_state_404_7;
				}
				goto IL_00c8;
			__obf_state_404_15:
				((RepeatedField<int>)(defaultPSkillID_)).Add((IEnumerable<int>)(other.defaultPSkillID_));
				if (((Cfg.Style.CCharacterStyle)(other)).ChangeType != EStyleChangeType.Nan)
				{
					goto __obf_state_404_11;
				}
				goto IL_0220;
			__obf_state_404_13:
				if (((Cfg.Style.CCharacterStyle)(other)).StyleID != 0)
				{
					goto __obf_state_404_8;
				}
				goto IL_0134;
			__obf_state_404_2:
				((Cfg.Style.CCharacterStyle)(this)).Name = (string)(((Cfg.Style.CCharacterStyle)(other)).Name);
				goto IL_0264;
			__obf_state_404_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0134:
				goto __obf_state_404_10;
			IL_0264:
				goto __obf_state_404_1;
			IL_027a:
				goto __obf_state_404_13;
			IL_0220:
				goto __obf_state_404_16;
			IL_01db:
				goto __obf_state_404_3;
			IL_00c8:
				goto __obf_state_404_0;
			IL_022b:
				goto __obf_state_404_4;
			IL_0189:
				goto __obf_state_404_9;
			IL_0062:
				goto __obf_state_404_15;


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
				int num = 22;
				while (true)
				{
					switch (num)
					{
					case 21:
						num = ((num2 > (uint)(88)) ? 27 : 25);
						continue;
					case 12:
						((Cfg.Style.CCharacterStyle)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						((Cfg.Style.CCharacterStyle)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 28:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_01a5;
						}
						num = 23;
						continue;
					case 14:
						((Cfg.Style.CCharacterStyle)(this)).WWiseID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						if (num2 != (uint)66)
						{
							num = 28;
							continue;
						}
						goto IL_0253;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 20:
						num = ((num2 <= (uint)(26)) ? 3 : 17);
						continue;
					case 3:
						num = ((num2 == (uint)8) ? 8 : 15);
						continue;
					case 29:
						((RepeatedField<int>)(skillIDs_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_skillIDs_codec));
						break;
					case 33:
						if (num2 != (uint)64)
						{
							goto IL_01a5;
						}
						goto IL_0253;
					case 16:
						num = ((num2 <= (uint)ExprUtility.Xor((568831901), (568831959))) ? 31 : 21);
						continue;
					case 5:
						num = ((num2 != (uint)34) ? 24 : 12);
						continue;
					case 25:
						num = ((num2 != (uint)80) ? 2 : 14);
						continue;
					case 0:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_01a5;
						}
						num = 30;
						continue;
					case 2:
						if (num2 != (uint)(88))
						{
							goto IL_01a5;
						}
						goto IL_035c;
					case 26:
						((Cfg.Style.CCharacterStyle)(this)).Tag = (Cfg.Style.EStyleTag)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						((Cfg.Style.CCharacterStyle)(this)).ConfigID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 16 : 20);
						continue;
					case 23:
						((Cfg.Style.CCharacterStyle)(this)).VideoPath = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 7:
						if (num2 != (uint)(42))
						{
							num = 0;
							continue;
						}
						goto IL_025e;
					case 34:
						((Cfg.Style.CCharacterStyle)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 22:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 13:
						((Cfg.Style.CCharacterStyle)(this)).StyleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						((RepeatedField<Cfg.Token.ETokenType>)(styleToken_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Token.ETokenType>)(_repeated_styleToken_codec));
						break;
					case 30:
						((Cfg.Style.CCharacterStyle)(this)).ChangeType = (Cfg.Style.EStyleChangeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 24:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_01a5;
						}
						goto IL_025e;
					case 18:
						if (num2 == (uint)(537900291 ^ 0x200FB563))
						{
							num = 26;
							continue;
						}
						goto IL_01a5;
					case 15:
						num = ((num2 == (uint)16) ? 13 : 11);
						continue;
					case 31:
						num = ((num2 <= (uint)64) ? 4 : 19);
						continue;
					case 6:
						((RepeatedField<int>)(defaultPSkillID_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_defaultPSkillID_codec));
						break;
					case 11:
						if (num2 == (uint)(26))
						{
							num = 10;
							continue;
						}
						goto IL_01a5;
					case 4:
						num = ((num2 != (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 33 : 34);
						continue;
					case 17:
						num = ((num2 > (uint)(40)) ? 7 : 5);
						continue;
					case 27:
						{
							if (num2 != (uint)90)
							{
								num = 18;
								continue;
							}
							goto IL_035c;
						}
						IL_0253:
						num = 32;
						continue;
						IL_025e:
						num = 6;
						continue;
						IL_01a5:
						num = 9;
						continue;
						IL_035c:
						num = 29;
						continue;
					}
					break;
				}
			}
		}
	}
}

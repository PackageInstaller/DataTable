namespace Cfg.Cultivation
{
	public sealed class CCultivationRelationGrade : IMessage<CCultivationRelationGrade>, IMessage, IEquatable<CCultivationRelationGrade>, IDeepCloneable<CCultivationRelationGrade>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationRelationGrade> _parser = new MessageParser<CCultivationRelationGrade>(() => new CCultivationRelationGrade());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private ERelationGradeType iD_;

		public const int LimitFieldNumber = 2;

		private int limit_;

		public const int LimitMaxFieldNumber = 3;

		private int limitMax_;

		public const int TextBgColorFieldNumber = 4;

		private string textBgColor_ = "";

		public const int TextIDFieldNumber = 5;

		private int textID_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationRelationGrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[0x23965891 ^ 597055631];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationRelationGrade.Descriptor;

		[DebuggerNonUserCode]
		public ERelationGradeType ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Limit
		{
			get
			{
				return limit_;
			}
			set
			{
				limit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LimitMax
		{
			get
			{
				return limitMax_;
			}
			set
			{
				limitMax_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string TextBgColor
		{
			get
			{
				return textBgColor_;
			}
			set
			{
				textBgColor_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int TextID
		{
			get
			{
				return textID_;
			}
			set
			{
				textID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationRelationGrade()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationRelationGrade(CCultivationRelationGrade other)
			: this()
		{
			iD_ = other.iD_;
			limit_ = other.limit_;
			limitMax_ = other.limitMax_;
			textBgColor_ = other.textBgColor_;
			textID_ = other.textID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationRelationGrade Clone()
		{
			return new CCultivationRelationGrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationRelationGrade)(this)).Equals((Cfg.Cultivation.CCultivationRelationGrade)(other as CCultivationRelationGrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationRelationGrade other)
		{
			int num = ((other == null) ? 0 : 9);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!(((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor != ((Cfg.Cultivation.CCultivationRelationGrade)(other)).TextBgColor)) ? 4 : 10);
					break;
				case 4:
					num = ((((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextID != ((Cfg.Cultivation.CCultivationRelationGrade)(other)).TextID) ? 2 : 12);
					break;
				case 11:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Cultivation.CCultivationRelationGrade)(this)).Limit != ((Cfg.Cultivation.CCultivationRelationGrade)(other)).Limit) ? 13 : 5);
					break;
				case 5:
					num = ((((Cfg.Cultivation.CCultivationRelationGrade)(this)).LimitMax == ((Cfg.Cultivation.CCultivationRelationGrade)(other)).LimitMax) ? 1 : 11);
					break;
				case 7:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Cultivation.CCultivationRelationGrade)(this)).ID == ((Cfg.Cultivation.CCultivationRelationGrade)(other)).ID) ? 3 : 7);
					break;
				case 9:
					num = ((other != this) ? 8 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 12:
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
				case 2:
					num2 ^= ((Cfg.Cultivation.CCultivationRelationGrade)(this)).Limit.GetHashCode();
					goto IL_005e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).ID != ERelationGradeType.Rival)
					{
						num = 9;
						continue;
					}
					goto IL_0107;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 10:
					num2 ^= ((Cfg.Cultivation.CCultivationRelationGrade)(this)).LimitMax.GetHashCode();
					goto IL_003e;
				case 6:
					if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00a8;
				case 0:
					if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).Limit != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005e;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextID.GetHashCode()));
					goto IL_00a8;
				case 9:
					num2 ^= ((Cfg.Cultivation.CCultivationRelationGrade)(this)).ID.GetHashCode();
					goto IL_0107;
				case 7:
					if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_009d;
				case 11:
					num2 ^= ((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor.GetHashCode();
					goto IL_009d;
				case 1:
					if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).LimitMax != 0)
					{
						num = 10;
						continue;
					}
					goto IL_003e;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_009d:
					num = 6;
					continue;
					IL_005e:
					num = 1;
					continue;
					IL_0107:
					num = 0;
					continue;
					IL_00a8:
					num = 4;
					continue;
					IL_003e:
					num = 7;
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
						goto __obf_state_961_default;
			__obf_state_961_10:
				if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).Limit != 0)
				{
					goto __obf_state_961_11;
				}
				goto IL_0075;
			__obf_state_961_default:
				if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).ID != ERelationGradeType.Rival)
				{
					goto __obf_state_961_4;
				}
				goto IL_01dc;
			__obf_state_961_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CCultivationRelationGrade)(this)).ID));
				goto IL_01dc;
			__obf_state_961_7:
				if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor.Length != 0)
				{
					goto __obf_state_961_1;
				}
				goto IL_006d;
			__obf_state_961_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationRelationGrade)(this)).LimitMax));
				goto IL_0195;
			__obf_state_961_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextID));
				goto IL_017f;
			__obf_state_961_5:
				if (_unknownFields != null)
				{
					goto __obf_state_961_2;
				}
				return;
			__obf_state_961_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationRelationGrade)(this)).Limit));
				goto IL_0075;
			__obf_state_961_3:
				if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextID != 0)
				{
					goto __obf_state_961_9;
				}
				goto IL_017f;
			__obf_state_961_8:
				if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).LimitMax != 0)
				{
					goto __obf_state_961_0;
				}
				goto IL_0195;
			__obf_state_961_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_961_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor));
					goto IL_006d;
				}
			IL_0075:
				goto __obf_state_961_8;
			IL_01dc:
				goto __obf_state_961_10;
			IL_017f:
				goto __obf_state_961_5;
			IL_0195:
				goto __obf_state_961_7;
			IL_006d:
				goto __obf_state_961_3;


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
					if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00e8;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CCultivationRelationGrade)(this)).ID));
					goto IL_004e;
				case 1:
					if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).LimitMax != 0)
					{
						num = 8;
						continue;
					}
					goto IL_012d;
				case 3:
					if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0046;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).ID != ERelationGradeType.Rival)
					{
						num = 6;
						continue;
					}
					goto IL_004e;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationRelationGrade)(this)).LimitMax));
					goto IL_012d;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor));
					goto IL_0046;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationRelationGrade)(this)).Limit))));
					goto IL_00dd;
				case 7:
					if (((Cfg.Cultivation.CCultivationRelationGrade)(this)).Limit != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00dd;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextID));
						goto IL_00e8;
					}
					IL_012d:
					num = 3;
					continue;
					IL_00dd:
					num = 1;
					continue;
					IL_004e:
					num = 7;
					continue;
					IL_0046:
					num = 4;
					continue;
					IL_00e8:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationRelationGrade other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_962_default;
			__obf_state_962_10:
				if (((Cfg.Cultivation.CCultivationRelationGrade)(other)).TextID != 0)
				{
					goto __obf_state_962_1;
				}
				goto IL_00b6;
			__obf_state_962_2:
				((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor = (string)(((Cfg.Cultivation.CCultivationRelationGrade)(other)).TextBgColor);
				goto IL_00ab;
			__obf_state_962_0:
				if (((Cfg.Cultivation.CCultivationRelationGrade)(other)).TextBgColor.Length != 0)
				{
					goto __obf_state_962_2;
				}
				goto IL_00ab;
			__obf_state_962_4:
				if (((Cfg.Cultivation.CCultivationRelationGrade)(other)).Limit != 0)
				{
					goto __obf_state_962_6;
				}
				goto IL_00c1;
			__obf_state_962_1:
				((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextID = (((Cfg.Cultivation.CCultivationRelationGrade)(other)).TextID);
				goto IL_00b6;
			__obf_state_962_default:
				if (((Cfg.Cultivation.CCultivationRelationGrade)(other)).ID != ERelationGradeType.Rival)
				{
					goto __obf_state_962_3;
				}
				goto IL_0042;
			__obf_state_962_6:
				((Cfg.Cultivation.CCultivationRelationGrade)(this)).Limit = (((Cfg.Cultivation.CCultivationRelationGrade)(other)).Limit);
				goto IL_00c1;
			__obf_state_962_9:
				if (((Cfg.Cultivation.CCultivationRelationGrade)(other)).LimitMax != 0)
				{
					goto __obf_state_962_5;
				}
				goto IL_005d;
			__obf_state_962_5:
				((Cfg.Cultivation.CCultivationRelationGrade)(this)).LimitMax = (((Cfg.Cultivation.CCultivationRelationGrade)(other)).LimitMax);
				goto IL_005d;
			__obf_state_962_3:
				((Cfg.Cultivation.CCultivationRelationGrade)(this)).ID = (Cfg.Cultivation.ERelationGradeType)((int)((Cfg.Cultivation.CCultivationRelationGrade)(other)).ID);
				goto IL_0042;
			__obf_state_962_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005d:
				goto __obf_state_962_0;
			IL_00ab:
				goto __obf_state_962_10;
			IL_0042:
				goto __obf_state_962_4;
			IL_00c1:
				goto __obf_state_962_9;
			IL_00b6:
				goto __obf_state_962_7;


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
					default:
						num = ((num2 <= (uint)16) ? 5 : 10);
						continue;
					case 3:
						num = ((num2 != (uint)34) ? 8 : 4);
						continue;
					case 4:
						((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						num = ((num2 != (uint)8) ? 6 : 7);
						continue;
					case 8:
						if (num2 == (uint)(40))
						{
							num = 9;
							continue;
						}
						goto IL_00a9;
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_00a9;
						}
						num = 2;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 12:
						((Cfg.Cultivation.CCultivationRelationGrade)(this)).LimitMax = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 != (uint)(24)) ? 3 : 12);
						continue;
					case 2:
						((Cfg.Cultivation.CCultivationRelationGrade)(this)).Limit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Cultivation.CCultivationRelationGrade)(this)).TextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						{
							((Cfg.Cultivation.CCultivationRelationGrade)(this)).ID = (Cfg.Cultivation.ERelationGradeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
							break;
						}
						IL_00a9:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}

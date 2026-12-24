namespace Cfg.Errorinfo
{
	public sealed class CErrorInfo : IMessage<CErrorInfo>, IMessage, IEquatable<CErrorInfo>, IDeepCloneable<CErrorInfo>, IBufferMessage
	{
		private static readonly MessageParser<CErrorInfo> _parser = new MessageParser<CErrorInfo>(() => new CErrorInfo());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int TextFieldNumber = 2;

		private string text_ = "";

		public const int DisplayorNotFieldNumber = 3;

		private int displayorNot_;

		public const int EPromptTypeFieldNumber = 4;

		private PromptType ePromptType_;

		[DebuggerNonUserCode]
		public static MessageParser<CErrorInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgErrorinfoReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Errorinfo.CErrorInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ID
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
		public string Text
		{
			get
			{
				return text_;
			}
			set
			{
				text_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int DisplayorNot
		{
			get
			{
				return displayorNot_;
			}
			set
			{
				displayorNot_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PromptType EPromptType
		{
			get
			{
				return ePromptType_;
			}
			set
			{
				ePromptType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CErrorInfo()
		{
		}

		[DebuggerNonUserCode]
		public CErrorInfo(CErrorInfo other)
			: this()
		{
			iD_ = other.iD_;
			text_ = other.text_;
			displayorNot_ = other.displayorNot_;
			ePromptType_ = other.ePromptType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CErrorInfo Clone()
		{
			return new CErrorInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Errorinfo.CErrorInfo)(this)).Equals((Cfg.Errorinfo.CErrorInfo)(other as CErrorInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CErrorInfo other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Errorinfo.CErrorInfo)(this)).EPromptType == ((Cfg.Errorinfo.CErrorInfo)(other)).EPromptType) ? 6 : 2);
					break;
				case 10:
					num = ((((Cfg.Errorinfo.CErrorInfo)(this)).ID == ((Cfg.Errorinfo.CErrorInfo)(other)).ID) ? 9 : 1);
					break;
				case 3:
					num = ((other != this) ? 10 : 0);
					break;
				case 7:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Errorinfo.CErrorInfo)(this)).Text != ((Cfg.Errorinfo.CErrorInfo)(other)).Text) ? 8 : 11);
					break;
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((Cfg.Errorinfo.CErrorInfo)(this)).DisplayorNot != ((Cfg.Errorinfo.CErrorInfo)(other)).DisplayorNot) ? 7 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Errorinfo.CErrorInfo)(this)).EPromptType.GetHashCode()));
					goto IL_0139;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Errorinfo.CErrorInfo)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006a;
				case 0:
					num2 ^= ((Cfg.Errorinfo.CErrorInfo)(this)).DisplayorNot.GetHashCode();
					goto IL_0036;
				case 6:
					if (((Cfg.Errorinfo.CErrorInfo)(this)).Text.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_017d;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Errorinfo.CErrorInfo)(this)).ID.GetHashCode()));
					goto IL_006a;
				case 2:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Errorinfo.CErrorInfo)(this)).EPromptType != PromptType.PopUp)
					{
						num = 7;
						continue;
					}
					goto IL_0139;
				case 4:
					num2 ^= ((Cfg.Errorinfo.CErrorInfo)(this)).Text.GetHashCode();
					goto IL_017d;
				case 5:
					{
						if (((Cfg.Errorinfo.CErrorInfo)(this)).DisplayorNot != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0036;
					}
					IL_006a:
					num = 6;
					continue;
					IL_0139:
					num = 2;
					continue;
					IL_017d:
					num = 5;
					continue;
					IL_0036:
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
						goto __obf_state_882_default;
			__obf_state_882_3:
				if (((Cfg.Errorinfo.CErrorInfo)(this)).DisplayorNot != 0)
				{
					goto __obf_state_882_0;
				}
				goto IL_00ab;
			__obf_state_882_4:
				if (((Cfg.Errorinfo.CErrorInfo)(this)).Text.Length != 0)
				{
					goto __obf_state_882_2;
				}
				goto IL_00c8;
			__obf_state_882_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_882_1:
				if (((Cfg.Errorinfo.CErrorInfo)(this)).EPromptType != PromptType.PopUp)
				{
					goto __obf_state_882_7;
				}
				goto IL_0173;
			__obf_state_882_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Errorinfo.CErrorInfo)(this)).ID));
				goto IL_0041;
			__obf_state_882_default:
				if (((Cfg.Errorinfo.CErrorInfo)(this)).ID != 0)
				{
					goto __obf_state_882_9;
				}
				goto IL_0041;
			__obf_state_882_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Errorinfo.CErrorInfo)(this)).EPromptType));
				goto IL_0173;
			__obf_state_882_5:
				if (_unknownFields != null)
				{
					goto __obf_state_882_6;
				}
				return;
			__obf_state_882_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Errorinfo.CErrorInfo)(this)).Text));
				goto IL_00c8;
			__obf_state_882_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Errorinfo.CErrorInfo)(this)).DisplayorNot));
					goto IL_00ab;
				}
			IL_00ab:
				goto __obf_state_882_1;
			IL_00c8:
				goto __obf_state_882_3;
			IL_0041:
				goto __obf_state_882_4;
			IL_0173:
				goto __obf_state_882_5;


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
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Errorinfo.CErrorInfo)(this)).ID))));
					goto IL_0140;
				case 5:
					if (((Cfg.Errorinfo.CErrorInfo)(this)).DisplayorNot != 0)
					{
						num = 8;
						continue;
					}
					goto IL_006b;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (((Cfg.Errorinfo.CErrorInfo)(this)).Text.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0095;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Errorinfo.CErrorInfo)(this)).Text))));
					goto IL_0095;
				case 0:
					if (((Cfg.Errorinfo.CErrorInfo)(this)).EPromptType != PromptType.PopUp)
					{
						num = 4;
						continue;
					}
					goto IL_01ef;
				case 2:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Errorinfo.CErrorInfo)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0140;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Errorinfo.CErrorInfo)(this)).EPromptType))));
					goto IL_01ef;
				case 8:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Errorinfo.CErrorInfo)(this)).DisplayorNot))));
						goto IL_006b;
					}
					IL_0140:
					num = 3;
					continue;
					IL_006b:
					num = 0;
					continue;
					IL_01ef:
					num = 2;
					continue;
					IL_0095:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CErrorInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_883_default;
			__obf_state_883_5:
				((Cfg.Errorinfo.CErrorInfo)(this)).EPromptType = (Cfg.Errorinfo.PromptType)((int)((Cfg.Errorinfo.CErrorInfo)(other)).EPromptType);
				goto IL_004d;
			__obf_state_883_1:
				if (((Cfg.Errorinfo.CErrorInfo)(other)).EPromptType != PromptType.PopUp)
				{
					goto __obf_state_883_5;
				}
				goto IL_004d;
			__obf_state_883_4:
				if (((Cfg.Errorinfo.CErrorInfo)(other)).Text.Length != 0)
				{
					goto __obf_state_883_7;
				}
				goto IL_0045;
			__obf_state_883_3:
				if (((Cfg.Errorinfo.CErrorInfo)(other)).DisplayorNot != 0)
				{
					goto __obf_state_883_8;
				}
				goto IL_00ec;
			__obf_state_883_default:
				if (((Cfg.Errorinfo.CErrorInfo)(other)).ID != 0)
				{
					goto __obf_state_883_0;
				}
				goto IL_0112;
			__obf_state_883_0:
				((Cfg.Errorinfo.CErrorInfo)(this)).ID = (((Cfg.Errorinfo.CErrorInfo)(other)).ID);
				goto IL_0112;
			__obf_state_883_7:
				((Cfg.Errorinfo.CErrorInfo)(this)).Text = (string)(((Cfg.Errorinfo.CErrorInfo)(other)).Text);
				goto IL_0045;
			__obf_state_883_8:
				((Cfg.Errorinfo.CErrorInfo)(this)).DisplayorNot = (((Cfg.Errorinfo.CErrorInfo)(other)).DisplayorNot);
				goto IL_00ec;
			__obf_state_883_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0112:
				goto __obf_state_883_4;
			IL_004d:
				goto __obf_state_883_2;
			IL_00ec:
				goto __obf_state_883_1;
			IL_0045:
				goto __obf_state_883_3;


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
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					default:
						num = ((num2 > (uint)18) ? 5 : 3);
						continue;
					case 7:
						((Cfg.Errorinfo.CErrorInfo)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Errorinfo.CErrorInfo)(this)).EPromptType = (Cfg.Errorinfo.PromptType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						((Cfg.Errorinfo.CErrorInfo)(this)).DisplayorNot = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)8) ? 10 : 7);
						continue;
					case 9:
						if (num2 != (uint)32)
						{
							goto IL_017c;
						}
						num = 1;
						continue;
					case 4:
						((Cfg.Errorinfo.CErrorInfo)(this)).Text = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						if (num2 != (uint)18)
						{
							goto IL_017c;
						}
						num = 4;
						continue;
					case 5:
						{
							num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 9 : 0);
							continue;
						}
						IL_017c:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}

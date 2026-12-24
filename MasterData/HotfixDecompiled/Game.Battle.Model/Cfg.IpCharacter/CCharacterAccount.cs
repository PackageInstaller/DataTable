namespace Cfg.IpCharacter
{
	public sealed class CCharacterAccount : IMessage<CCharacterAccount>, IMessage, IEquatable<CCharacterAccount>, IDeepCloneable<CCharacterAccount>, IBufferMessage
	{
		private static readonly MessageParser<CCharacterAccount> _parser = new MessageParser<CCharacterAccount>(() => new CCharacterAccount());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private IPCharacterEnum id_;

		public const int BilibiliRoomIDFieldNumber = 2;

		private int bilibiliRoomID_;

		public const int BilibiliUIDFieldNumber = 3;

		private string bilibiliUID_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CCharacterAccount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCharacterAccount.Descriptor;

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
		public int BilibiliRoomID
		{
			get
			{
				return bilibiliRoomID_;
			}
			set
			{
				bilibiliRoomID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string BilibiliUID
		{
			get
			{
				return bilibiliUID_;
			}
			set
			{
				bilibiliUID_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CCharacterAccount()
		{
		}

		[DebuggerNonUserCode]
		public CCharacterAccount(CCharacterAccount other)
			: this()
		{
			id_ = other.id_;
			bilibiliRoomID_ = other.bilibiliRoomID_;
			bilibiliUID_ = other.bilibiliUID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCharacterAccount Clone()
		{
			return new CCharacterAccount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCharacterAccount)(this)).Equals((CCharacterAccount)(other as CCharacterAccount));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacterAccount other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((CCharacterAccount)(this)).BilibiliRoomID != ((CCharacterAccount)(other)).BilibiliRoomID) ? 6 : 7);
					break;
				case 1:
					num = ((other != this) ? 8 : 3);
					break;
				case 8:
					num = ((((CCharacterAccount)(this)).Id != ((CCharacterAccount)(other)).Id) ? 2 : 9);
					break;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((!(((CCharacterAccount)(this)).BilibiliUID != ((CCharacterAccount)(other)).BilibiliUID)) ? 4 : 0);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((CCharacterAccount)(this)).BilibiliRoomID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0078;
				default:
					num2 = 1;
					if (((CCharacterAccount)(this)).Id != IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_0045;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CCharacterAccount)(this)).BilibiliRoomID.GetHashCode()));
					goto IL_0078;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((CCharacterAccount)(this)).BilibiliUID.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00d5;
				case 3:
					num2 = ExprUtility.Xor((num2), (((CCharacterAccount)(this)).Id.GetHashCode()));
					goto IL_0045;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (((CCharacterAccount)(this)).BilibiliUID.GetHashCode()));
						goto IL_00d5;
					}
					IL_0045:
					num = 6;
					continue;
					IL_00d5:
					num = 0;
					continue;
					IL_0078:
					num = 5;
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
						goto __obf_state_804_default;
			__obf_state_804_2:
				if (_unknownFields != null)
				{
					goto __obf_state_804_0;
				}
				return;
			__obf_state_804_4:
				if (((CCharacterAccount)(this)).BilibiliRoomID != 0)
				{
					goto __obf_state_804_6;
				}
				goto IL_0059;
			__obf_state_804_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCharacterAccount)(this)).BilibiliRoomID));
				goto IL_0059;
			__obf_state_804_1:
				if (((CCharacterAccount)(this)).BilibiliUID.Length != 0)
				{
					goto __obf_state_804_7;
				}
				goto IL_0039;
			__obf_state_804_default:
				if (((CCharacterAccount)(this)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_804_3;
				}
				goto IL_0051;
			__obf_state_804_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCharacterAccount)(this)).BilibiliUID));
				goto IL_0039;
			__obf_state_804_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCharacterAccount)(this)).Id));
				goto IL_0051;
			__obf_state_804_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0051:
				goto __obf_state_804_4;
			IL_0059:
				goto __obf_state_804_1;
			IL_0039:
				goto __obf_state_804_2;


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
				case 5:
					if (((CCharacterAccount)(this)).BilibiliUID.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004d;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCharacterAccount)(this)).BilibiliRoomID))));
					goto IL_0055;
				case 2:
					if (((CCharacterAccount)(this)).BilibiliRoomID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0055;
				default:
					num2 = 0;
					if (((CCharacterAccount)(this)).Id != IPCharacterEnum.None)
					{
						num = 7;
						continue;
					}
					goto IL_0165;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((CCharacterAccount)(this)).Id))));
					goto IL_0165;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CCharacterAccount)(this)).BilibiliUID))))));
					goto IL_004d;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 6:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0055:
					num = 5;
					continue;
					IL_0165:
					num = 2;
					continue;
					IL_004d:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacterAccount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_805_default;
			__obf_state_805_0:
				((CCharacterAccount)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)((int)((CCharacterAccount)(other)).Id);
				goto IL_0051;
			__obf_state_805_default:
				if (((CCharacterAccount)(other)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_805_0;
				}
				goto IL_0051;
			__obf_state_805_5:
				if (((CCharacterAccount)(other)).BilibiliUID.Length != 0)
				{
					goto __obf_state_805_4;
				}
				goto IL_0068;
			__obf_state_805_2:
				if (((CCharacterAccount)(other)).BilibiliRoomID != 0)
				{
					goto __obf_state_805_3;
				}
				goto IL_0079;
			__obf_state_805_3:
				((CCharacterAccount)(this)).BilibiliRoomID = (((CCharacterAccount)(other)).BilibiliRoomID);
				goto IL_0079;
			__obf_state_805_4:
				((CCharacterAccount)(this)).BilibiliUID = (string)(((CCharacterAccount)(other)).BilibiliUID);
				goto IL_0068;
			__obf_state_805_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_805_2;
			IL_0079:
				goto __obf_state_805_5;
			IL_0068:
				goto __obf_state_805_6;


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
					case 6:
						num = ((num2 != (uint)16) ? 5 : 0);
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 6);
						continue;
					case 0:
						((CCharacterAccount)(this)).BilibiliRoomID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)(26)) ? 7 : 3);
						continue;
					case 3:
						((CCharacterAccount)(this)).BilibiliUID = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						((CCharacterAccount)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

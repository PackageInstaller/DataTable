namespace Cfg.Myidol
{
	public sealed class CStreamerAccount : IMessage<CStreamerAccount>, IMessage, IEquatable<CStreamerAccount>, IDeepCloneable<CStreamerAccount>, IBufferMessage
	{
		private static readonly MessageParser<CStreamerAccount> _parser = new MessageParser<CStreamerAccount>(() => new CStreamerAccount());

		private UnknownFieldSet _unknownFields;

		public const int OpenIDFieldNumber = 1;

		private string openID_ = "";

		public const int IpIDFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int ShowFieldNumber = 3;

		private int show_;

		public const int AbsStartTimeFieldNumber = 4;

		private long absStartTime_;

		[DebuggerNonUserCode]
		public static MessageParser<CStreamerAccount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CStreamerAccount.Descriptor;

		[DebuggerNonUserCode]
		public string OpenID
		{
			get
			{
				return openID_;
			}
			set
			{
				openID_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Show
		{
			get
			{
				return show_;
			}
			set
			{
				show_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long AbsStartTime
		{
			get
			{
				return absStartTime_;
			}
			set
			{
				absStartTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CStreamerAccount()
		{
		}

		[DebuggerNonUserCode]
		public CStreamerAccount(CStreamerAccount other)
			: this()
		{
			openID_ = other.openID_;
			ipID_ = other.ipID_;
			show_ = other.show_;
			absStartTime_ = other.absStartTime_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CStreamerAccount Clone()
		{
			return new CStreamerAccount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CStreamerAccount)(this)).Equals((CStreamerAccount)(other as CStreamerAccount));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStreamerAccount other)
		{
			int num = ((other != null) ? 1 : 10);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 6:
					num = ((((CStreamerAccount)(this)).IpID == ((CStreamerAccount)(other)).IpID) ? 7 : 8);
					break;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other != this) ? 4 : 11);
					break;
				case 7:
					num = ((((CStreamerAccount)(this)).Show != ((CStreamerAccount)(other)).Show) ? 5 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((((CStreamerAccount)(this)).AbsStartTime == ((CStreamerAccount)(other)).AbsStartTime) ? 2 : 9);
					break;
				case 11:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((((CStreamerAccount)(this)).OpenID != ((CStreamerAccount)(other)).OpenID) ? 0 : 6);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((CStreamerAccount)(this)).IpID.GetHashCode();
					goto IL_0171;
				case 6:
					if (((CStreamerAccount)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0171;
				case 2:
					num2 ^= ((CStreamerAccount)(this)).OpenID.GetHashCode();
					goto IL_003b;
				case 8:
					num2 = ExprUtility.Xor((num2), (((CStreamerAccount)(this)).Show.GetHashCode()));
					goto IL_0133;
				case 5:
					if (((CStreamerAccount)(this)).AbsStartTime != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_008b;
				case 4:
					if (((CStreamerAccount)(this)).Show != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0133;
				default:
					num2 = 1;
					if (((CStreamerAccount)(this)).OpenID.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_003b;
				case 9:
					{
						num2 = ExprUtility.Xor((num2), (((CStreamerAccount)(this)).AbsStartTime.GetHashCode()));
						goto IL_008b;
					}
					IL_0171:
					num = 4;
					continue;
					IL_008b:
					num = 7;
					continue;
					IL_0133:
					num = 5;
					continue;
					IL_003b:
					num = 6;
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
						goto __obf_state_690_default;
			__obf_state_690_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_690_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CStreamerAccount)(this)).Show));
				goto IL_00a0;
			__obf_state_690_4:
				if (_unknownFields != null)
				{
					goto __obf_state_690_9;
				}
				return;
			__obf_state_690_2:
				if (((CStreamerAccount)(this)).Show != 0)
				{
					goto __obf_state_690_7;
				}
				goto IL_00a0;
			__obf_state_690_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CStreamerAccount)(this)).OpenID));
				goto IL_0095;
			__obf_state_690_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CStreamerAccount)(this)).IpID));
				goto IL_017f;
			__obf_state_690_1:
				if (((CStreamerAccount)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_690_0;
				}
				goto IL_017f;
			__obf_state_690_6:
				if (((CStreamerAccount)(this)).AbsStartTime != 0L)
				{
					goto __obf_state_690_3;
				}
				goto IL_01b2;
			__obf_state_690_default:
				if (((CStreamerAccount)(this)).OpenID.Length != 0)
				{
					goto __obf_state_690_8;
				}
				goto IL_0095;
			__obf_state_690_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CStreamerAccount)(this)).AbsStartTime));
					goto IL_01b2;
				}
			IL_01b2:
				goto __obf_state_690_4;
			IL_017f:
				goto __obf_state_690_2;
			IL_0095:
				goto __obf_state_690_1;
			IL_00a0:
				goto __obf_state_690_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((CStreamerAccount)(this)).AbsStartTime))));
					goto IL_00fb;
				case 8:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CStreamerAccount)(this)).IpID));
					goto IL_00a9;
				case 1:
					if (((CStreamerAccount)(this)).Show != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01d0;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CStreamerAccount)(this)).Show));
					goto IL_01d0;
				case 4:
					if (((CStreamerAccount)(this)).AbsStartTime != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_00fb;
				case 6:
					if (((CStreamerAccount)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_00a9;
				default:
					num2 = 0;
					if (((CStreamerAccount)(this)).OpenID.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0196;
				case 7:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((CStreamerAccount)(this)).OpenID))));
						goto IL_0196;
					}
					IL_0196:
					num = 6;
					continue;
					IL_00fb:
					num = 8;
					continue;
					IL_01d0:
					num = 4;
					continue;
					IL_00a9:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CStreamerAccount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_691_default;
			__obf_state_691_0:
				if (((CStreamerAccount)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_691_8;
				}
				goto IL_00cb;
			__obf_state_691_5:
				if (((CStreamerAccount)(other)).AbsStartTime != 0L)
				{
					goto __obf_state_691_3;
				}
				goto IL_011f;
			__obf_state_691_4:
				((CStreamerAccount)(this)).OpenID = (string)(((CStreamerAccount)(other)).OpenID);
				goto IL_0142;
			__obf_state_691_2:
				((CStreamerAccount)(this)).Show = (((CStreamerAccount)(other)).Show);
				goto IL_0099;
			__obf_state_691_default:
				if (((CStreamerAccount)(other)).OpenID.Length != 0)
				{
					goto __obf_state_691_4;
				}
				goto IL_0142;
			__obf_state_691_7:
				if (((CStreamerAccount)(other)).Show != 0)
				{
					goto __obf_state_691_2;
				}
				goto IL_0099;
			__obf_state_691_8:
				((CStreamerAccount)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((CStreamerAccount)(other)).IpID);
				goto IL_00cb;
			__obf_state_691_3:
				((CStreamerAccount)(this)).AbsStartTime = (((CStreamerAccount)(other)).AbsStartTime);
				goto IL_011f;
			__obf_state_691_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_011f:
				goto __obf_state_691_1;
			IL_0099:
				goto __obf_state_691_5;
			IL_0142:
				goto __obf_state_691_0;
			IL_00cb:
				goto __obf_state_691_7;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 10:
						((CStreamerAccount)(this)).AbsStartTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 3:
						num = ((num2 == (uint)(24)) ? 9 : 0);
						continue;
					case 4:
						((CStreamerAccount)(this)).OpenID = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						((CStreamerAccount)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 4);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if (num2 == (uint)32)
						{
							num = 10;
							continue;
						}
						goto IL_005c;
					case 9:
						((CStreamerAccount)(this)).Show = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 3 : 8);
						continue;
					case 1:
						{
							if (num2 != (uint)16)
							{
								goto IL_005c;
							}
							num = 2;
							continue;
						}
						IL_005c:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class DirCSFriendListReq : IMessage<DirCSFriendListReq>, IMessage, IEquatable<DirCSFriendListReq>, IDeepCloneable<DirCSFriendListReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirCSFriendListReq> _parser = new MessageParser<DirCSFriendListReq>(() => new DirCSFriendListReq());

		private UnknownFieldSet _unknownFields;

		public const int SummaryFieldNumber = 1;

		private bool summary_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSFriendListReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSFriendListReq.Descriptor;

		[DebuggerNonUserCode]
		public bool Summary
		{
			get
			{
				return summary_;
			}
			set
			{
				summary_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirCSFriendListReq()
		{
		}

		[DebuggerNonUserCode]
		public DirCSFriendListReq(DirCSFriendListReq other)
			: this()
		{
			summary_ = other.summary_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirCSFriendListReq Clone()
		{
			return new DirCSFriendListReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSFriendListReq)(this)).Equals((DirCSFriendListReq)(other as DirCSFriendListReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSFriendListReq other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 2 : 5);
					break;
				case 5:
					num = ((((DirCSFriendListReq)(this)).Summary != ((DirCSFriendListReq)(other)).Summary) ? 0 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((DirCSFriendListReq)(this)).Summary.GetHashCode();
					goto IL_006c;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((DirCSFriendListReq)(this)).Summary)
					{
						num = 3;
						continue;
					}
					goto IL_006c;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_006c:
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
						goto __obf_state_322_default;
			__obf_state_322_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_322_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((DirCSFriendListReq)(this)).Summary ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0059;
			__obf_state_322_default:
				if (((DirCSFriendListReq)(this)).Summary)
				{
					goto __obf_state_322_3;
				}
				goto IL_0059;
			__obf_state_322_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_322_2;
					}
					return;
				}
			IL_0059:
				goto __obf_state_322_1;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += 2;
					goto IL_007a;
				default:
					{
						num2 = 0;
						if (((DirCSFriendListReq)(this)).Summary)
						{
							num = 3;
							continue;
						}
						goto IL_007a;
					}
					IL_007a:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSFriendListReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_323_default;
			__obf_state_323_default:
				if (((DirCSFriendListReq)(other)).Summary)
				{
					goto __obf_state_323_2;
				}
				goto IL_0044;
			__obf_state_323_2:
				((DirCSFriendListReq)(this)).Summary = ((((DirCSFriendListReq)(other)).Summary ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0044;
			__obf_state_323_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_323_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((DirCSFriendListReq)(this)).Summary = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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

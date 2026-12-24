namespace Vcm.Protocol
{
	public sealed class IpChatacterBiliBiliStatusMsg : IMessage<IpChatacterBiliBiliStatusMsg>, IMessage, IEquatable<IpChatacterBiliBiliStatusMsg>, IDeepCloneable<IpChatacterBiliBiliStatusMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<IpChatacterBiliBiliStatusMsg> _parser = new MessageParser<IpChatacterBiliBiliStatusMsg>(() => new IpChatacterBiliBiliStatusMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int StatusFieldNumber = 2;

		private int status_;

		[DebuggerNonUserCode]
		public static MessageParser<IpChatacterBiliBiliStatusMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => IpChatacterBiliBiliStatusMsg.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public IpChatacterBiliBiliStatusMsg()
		{
		}

		[DebuggerNonUserCode]
		public IpChatacterBiliBiliStatusMsg(IpChatacterBiliBiliStatusMsg other)
			: this()
		{
			ipId_ = other.ipId_;
			status_ = other.status_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public IpChatacterBiliBiliStatusMsg Clone()
		{
			return new IpChatacterBiliBiliStatusMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((IpChatacterBiliBiliStatusMsg)(this)).Equals((IpChatacterBiliBiliStatusMsg)(other as IpChatacterBiliBiliStatusMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(IpChatacterBiliBiliStatusMsg other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((IpChatacterBiliBiliStatusMsg)(this)).Status == ((IpChatacterBiliBiliStatusMsg)(other)).Status) ? 7 : 3);
					break;
				case 6:
					num = ((((IpChatacterBiliBiliStatusMsg)(this)).IpId != ((IpChatacterBiliBiliStatusMsg)(other)).IpId) ? 5 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other != this) ? 6 : 0);
					break;
				case 7:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((IpChatacterBiliBiliStatusMsg)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006f;
				case 3:
					num2 ^= ((IpChatacterBiliBiliStatusMsg)(this)).IpId.GetHashCode();
					goto IL_006f;
				case 2:
					if (((IpChatacterBiliBiliStatusMsg)(this)).Status != 0)
					{
						num = 4;
						continue;
					}
					goto IL_007f;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					{
						num2 ^= ((IpChatacterBiliBiliStatusMsg)(this)).Status.GetHashCode();
						goto IL_007f;
					}
					IL_006f:
					num = 2;
					continue;
					IL_007f:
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
						goto __obf_state_499_default;
			__obf_state_499_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((IpChatacterBiliBiliStatusMsg)(this)).IpId));
				goto IL_0061;
			__obf_state_499_4:
				if (_unknownFields != null)
				{
					goto __obf_state_499_2;
				}
				return;
			__obf_state_499_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_499_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((IpChatacterBiliBiliStatusMsg)(this)).Status));
				goto IL_0073;
			__obf_state_499_0:
				if (((IpChatacterBiliBiliStatusMsg)(this)).Status != 0)
				{
					goto __obf_state_499_1;
				}
				goto IL_0073;
			__obf_state_499_default:
				{
					if (((IpChatacterBiliBiliStatusMsg)(this)).IpId != 0)
					{
						goto __obf_state_499_3;
					}
					goto IL_0061;
				}
			IL_0061:
				goto __obf_state_499_0;
			IL_0073:
				goto __obf_state_499_4;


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
				default:
					num2 = 0;
					if (((IpChatacterBiliBiliStatusMsg)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b6;
				case 1:
					if (((IpChatacterBiliBiliStatusMsg)(this)).Status != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c1;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((IpChatacterBiliBiliStatusMsg)(this)).Status));
					goto IL_00c1;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((IpChatacterBiliBiliStatusMsg)(this)).IpId))));
						goto IL_00b6;
					}
					IL_00b6:
					num = 1;
					continue;
					IL_00c1:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(IpChatacterBiliBiliStatusMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_500_default;
			__obf_state_500_4:
				((IpChatacterBiliBiliStatusMsg)(this)).Status = (((IpChatacterBiliBiliStatusMsg)(other)).Status);
				goto IL_009a;
			__obf_state_500_default:
				if (((IpChatacterBiliBiliStatusMsg)(other)).IpId != 0)
				{
					goto __obf_state_500_2;
				}
				goto IL_005f;
			__obf_state_500_0:
				if (((IpChatacterBiliBiliStatusMsg)(other)).Status != 0)
				{
					goto __obf_state_500_4;
				}
				goto IL_009a;
			__obf_state_500_2:
				((IpChatacterBiliBiliStatusMsg)(this)).IpId = (((IpChatacterBiliBiliStatusMsg)(other)).IpId);
				goto IL_005f;
			__obf_state_500_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009a:
				goto __obf_state_500_3;
			IL_005f:
				goto __obf_state_500_0;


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
					default:
						num = ((num2 != (uint)8) ? 5 : 3);
						continue;
					case 0:
						((IpChatacterBiliBiliStatusMsg)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						((IpChatacterBiliBiliStatusMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}

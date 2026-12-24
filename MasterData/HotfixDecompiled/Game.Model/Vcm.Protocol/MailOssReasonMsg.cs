namespace Vcm.Protocol
{
	public sealed class MailOssReasonMsg : IMessage<MailOssReasonMsg>, IMessage, IEquatable<MailOssReasonMsg>, IDeepCloneable<MailOssReasonMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MailOssReasonMsg> _parser = new MessageParser<MailOssReasonMsg>(() => new MailOssReasonMsg());

		private UnknownFieldSet _unknownFields;

		public const int ReasonFieldNumber = 1;

		private int reason_;

		public const int SubReason1FieldNumber = 2;

		private int subReason1_;

		public const int SubReason2FieldNumber = 3;

		private int subReason2_;

		public const int SubReason3FieldNumber = 4;

		private int subReason3_;

		[DebuggerNonUserCode]
		public static MessageParser<MailOssReasonMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[21];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MailOssReasonMsg.Descriptor;

		[DebuggerNonUserCode]
		public int Reason
		{
			get
			{
				return reason_;
			}
			set
			{
				reason_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SubReason1
		{
			get
			{
				return subReason1_;
			}
			set
			{
				subReason1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SubReason2
		{
			get
			{
				return subReason2_;
			}
			set
			{
				subReason2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SubReason3
		{
			get
			{
				return subReason3_;
			}
			set
			{
				subReason3_ = value;
			}
		}

		[DebuggerNonUserCode]
		public MailOssReasonMsg()
		{
		}

		[DebuggerNonUserCode]
		public MailOssReasonMsg(MailOssReasonMsg other)
			: this()
		{
			reason_ = other.reason_;
			subReason1_ = other.subReason1_;
			subReason2_ = other.subReason2_;
			subReason3_ = other.subReason3_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MailOssReasonMsg Clone()
		{
			return new MailOssReasonMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MailOssReasonMsg)(this)).Equals((MailOssReasonMsg)(other as MailOssReasonMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(MailOssReasonMsg other)
		{
			int num = ((other != null) ? 0 : 8);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((MailOssReasonMsg)(this)).SubReason2 != ((MailOssReasonMsg)(other)).SubReason2) ? 7 : 9);
					break;
				case 9:
					num = ((((MailOssReasonMsg)(this)).SubReason3 != ((MailOssReasonMsg)(other)).SubReason3) ? 3 : 2);
					break;
				case 7:
					return (byte)(0) != 0;
				case 10:
					num = ((((MailOssReasonMsg)(this)).Reason == ((MailOssReasonMsg)(other)).Reason) ? 11 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 11:
					num = ((((MailOssReasonMsg)(this)).SubReason1 != ((MailOssReasonMsg)(other)).SubReason1) ? 1 : 5);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 6 : 10);
					break;
				case 2:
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
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 8:
					num2 ^= ((MailOssReasonMsg)(this)).Reason.GetHashCode();
					goto IL_0164;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (((MailOssReasonMsg)(this)).SubReason2 != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006c;
				case 4:
					num2 ^= ((MailOssReasonMsg)(this)).SubReason3.GetHashCode();
					goto IL_00a2;
				case 3:
					if (((MailOssReasonMsg)(this)).SubReason1 != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0100;
				case 9:
					num2 = ExprUtility.Xor((num2), (((MailOssReasonMsg)(this)).SubReason1.GetHashCode()));
					goto IL_0100;
				case 1:
					if (((MailOssReasonMsg)(this)).SubReason3 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00a2;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((MailOssReasonMsg)(this)).Reason != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0164;
				case 2:
					{
						num2 ^= ((MailOssReasonMsg)(this)).SubReason2.GetHashCode();
						goto IL_006c;
					}
					IL_0164:
					num = 3;
					continue;
					IL_0100:
					num = 5;
					continue;
					IL_00a2:
					num = 6;
					continue;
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
						goto __obf_state_70_default;
			__obf_state_70_4:
				if (((MailOssReasonMsg)(this)).SubReason3 != 0)
				{
					goto __obf_state_70_1;
				}
				goto IL_005b;
			__obf_state_70_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_70_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailOssReasonMsg)(this)).SubReason1));
				goto IL_0053;
			__obf_state_70_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailOssReasonMsg)(this)).Reason));
				goto IL_019a;
			__obf_state_70_5:
				if (((MailOssReasonMsg)(this)).SubReason1 != 0)
				{
					goto __obf_state_70_7;
				}
				goto IL_0053;
			__obf_state_70_6:
				if (_unknownFields != null)
				{
					goto __obf_state_70_3;
				}
				return;
			__obf_state_70_2:
				if (((MailOssReasonMsg)(this)).SubReason2 != 0)
				{
					goto __obf_state_70_9;
				}
				goto IL_00f7;
			__obf_state_70_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailOssReasonMsg)(this)).SubReason3));
				goto IL_005b;
			__obf_state_70_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailOssReasonMsg)(this)).SubReason2));
				goto IL_00f7;
			__obf_state_70_default:
				{
					if (((MailOssReasonMsg)(this)).Reason != 0)
					{
						goto __obf_state_70_8;
					}
					goto IL_019a;
				}
			IL_0053:
				goto __obf_state_70_2;
			IL_00f7:
				goto __obf_state_70_4;
			IL_005b:
				goto __obf_state_70_6;
			IL_019a:
				goto __obf_state_70_5;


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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((MailOssReasonMsg)(this)).SubReason2));
					goto IL_007f;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((MailOssReasonMsg)(this)).SubReason1))));
					goto IL_01a8;
				default:
					num2 = 0;
					if (((MailOssReasonMsg)(this)).Reason != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01b3;
				case 6:
					if (((MailOssReasonMsg)(this)).SubReason3 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_011f;
				case 5:
					if (((MailOssReasonMsg)(this)).SubReason2 != 0)
					{
						num = 3;
						continue;
					}
					goto IL_007f;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((MailOssReasonMsg)(this)).Reason))));
					goto IL_01b3;
				case 4:
					if (((MailOssReasonMsg)(this)).SubReason1 != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01a8;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((MailOssReasonMsg)(this)).SubReason3))));
					goto IL_011f;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_01a8:
					num = 5;
					continue;
					IL_007f:
					num = 6;
					continue;
					IL_011f:
					num = 2;
					continue;
					IL_01b3:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MailOssReasonMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_71_default;
			__obf_state_71_1:
				if (((MailOssReasonMsg)(other)).SubReason2 != 0)
				{
					goto __obf_state_71_8;
				}
				goto IL_0059;
			__obf_state_71_3:
				if (((MailOssReasonMsg)(other)).SubReason3 != 0)
				{
					goto __obf_state_71_5;
				}
				goto IL_0073;
			__obf_state_71_4:
				((MailOssReasonMsg)(this)).SubReason1 = (((MailOssReasonMsg)(other)).SubReason1);
				goto IL_003a;
			__obf_state_71_0:
				if (((MailOssReasonMsg)(other)).SubReason1 != 0)
				{
					goto __obf_state_71_4;
				}
				goto IL_003a;
			__obf_state_71_5:
				((MailOssReasonMsg)(this)).SubReason3 = (((MailOssReasonMsg)(other)).SubReason3);
				goto IL_0073;
			__obf_state_71_default:
				if (((MailOssReasonMsg)(other)).Reason != 0)
				{
					goto __obf_state_71_2;
				}
				goto IL_00e8;
			__obf_state_71_8:
				((MailOssReasonMsg)(this)).SubReason2 = (((MailOssReasonMsg)(other)).SubReason2);
				goto IL_0059;
			__obf_state_71_2:
				((MailOssReasonMsg)(this)).Reason = (((MailOssReasonMsg)(other)).Reason);
				goto IL_00e8;
			__obf_state_71_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0073:
				goto __obf_state_71_7;
			IL_00e8:
				goto __obf_state_71_0;
			IL_003a:
				goto __obf_state_71_1;
			IL_0059:
				goto __obf_state_71_3;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 2:
						((MailOssReasonMsg)(this)).SubReason1 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						num = ((num2 != (uint)8) ? 7 : 10);
						continue;
					case 6:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 0);
						continue;
					case 0:
						if (num2 == (uint)32)
						{
							num = 5;
							continue;
						}
						goto IL_0089;
					case 5:
						((MailOssReasonMsg)(this)).SubReason3 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((MailOssReasonMsg)(this)).SubReason2 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 == (uint)16)
						{
							num = 2;
							continue;
						}
						goto IL_0089;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 10:
						((MailOssReasonMsg)(this)).Reason = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						{
							num = ((num2 > (uint)16) ? 6 : 8);
							continue;
						}
						IL_0089:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}

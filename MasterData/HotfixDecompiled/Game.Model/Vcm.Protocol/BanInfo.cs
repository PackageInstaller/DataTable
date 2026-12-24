namespace Vcm.Protocol
{
	public sealed class BanInfo : IMessage<BanInfo>, IMessage, IEquatable<BanInfo>, IDeepCloneable<BanInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<BanInfo> _parser = new MessageParser<BanInfo>(() => new BanInfo());

		private UnknownFieldSet _unknownFields;

		public const int BanIdFieldNumber = 1;

		private int banId_;

		public const int EndTimeFieldNumber = 2;

		private long endTime_;

		public const int ReasonIdFieldNumber = 3;

		private int reasonId_;

		public const int ReasonFieldNumber = 4;

		private string reason_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<BanInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => BanInfo.Descriptor;

		[DebuggerNonUserCode]
		public int BanId
		{
			get
			{
				return banId_;
			}
			set
			{
				banId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long EndTime
		{
			get
			{
				return endTime_;
			}
			set
			{
				endTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ReasonId
		{
			get
			{
				return reasonId_;
			}
			set
			{
				reasonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Reason
		{
			get
			{
				return reason_;
			}
			set
			{
				reason_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public BanInfo()
		{
		}

		[DebuggerNonUserCode]
		public BanInfo(BanInfo other)
			: this()
		{
			banId_ = other.banId_;
			endTime_ = other.endTime_;
			reasonId_ = other.reasonId_;
			reason_ = other.reason_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BanInfo Clone()
		{
			return new BanInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((BanInfo)(this)).Equals((BanInfo)(other as BanInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(BanInfo other)
		{
			int num = ((other != null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((BanInfo)(this)).BanId != ((BanInfo)(other)).BanId) ? 5 : 3);
					break;
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 0 : 2);
					break;
				case 8:
					return (byte)(0) != 0;
				case 3:
					num = ((((BanInfo)(this)).EndTime != ((BanInfo)(other)).EndTime) ? 10 : 11);
					break;
				case 1:
					num = ((!(((BanInfo)(this)).Reason != ((BanInfo)(other)).Reason)) ? 9 : 8);
					break;
				case 11:
					num = ((((BanInfo)(this)).ReasonId != ((BanInfo)(other)).ReasonId) ? 7 : 1);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 ^= ((BanInfo)(this)).ReasonId.GetHashCode();
					goto IL_0148;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((BanInfo)(this)).BanId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0061;
				case 6:
					if (((BanInfo)(this)).EndTime != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_00e6;
				case 7:
					num2 ^= ((BanInfo)(this)).EndTime.GetHashCode();
					goto IL_00e6;
				case 8:
					num2 ^= ((BanInfo)(this)).Reason.GetHashCode();
					goto IL_013d;
				case 5:
					if (((BanInfo)(this)).Reason.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_013d;
				case 2:
					if (((BanInfo)(this)).ReasonId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0148;
				case 1:
					num2 ^= ((BanInfo)(this)).BanId.GetHashCode();
					goto IL_0061;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0061:
					num = 6;
					continue;
					IL_013d:
					num = 0;
					continue;
					IL_0148:
					num = 5;
					continue;
					IL_00e6:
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
						goto __obf_state_56_default;
			__obf_state_56_0:
				if (((BanInfo)(this)).Reason.Length != 0)
				{
					goto __obf_state_56_4;
				}
				goto IL_0039;
			__obf_state_56_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BanInfo)(this)).ReasonId));
				goto IL_0059;
			__obf_state_56_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((BanInfo)(this)).EndTime));
				goto IL_0100;
			__obf_state_56_default:
				if (((BanInfo)(this)).BanId != 0)
				{
					goto __obf_state_56_1;
				}
				goto IL_0182;
			__obf_state_56_5:
				if (_unknownFields != null)
				{
					goto __obf_state_56_9;
				}
				return;
			__obf_state_56_3:
				if (((BanInfo)(this)).EndTime != 0L)
				{
					goto __obf_state_56_7;
				}
				goto IL_0100;
			__obf_state_56_6:
				if (((BanInfo)(this)).ReasonId != 0)
				{
					goto __obf_state_56_2;
				}
				goto IL_0059;
			__obf_state_56_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BanInfo)(this)).BanId));
				goto IL_0182;
			__obf_state_56_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((BanInfo)(this)).Reason));
				goto IL_0039;
			__obf_state_56_9:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0059:
				goto __obf_state_56_0;
			IL_0039:
				goto __obf_state_56_5;
			IL_0182:
				goto __obf_state_56_3;
			IL_0100:
				goto __obf_state_56_6;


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
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((BanInfo)(this)).ReasonId));
					goto IL_0116;
				case 2:
					if (((BanInfo)(this)).ReasonId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0116;
				default:
					num2 = 0;
					if (((BanInfo)(this)).BanId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0121;
				case 3:
					if (((BanInfo)(this)).EndTime != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_01b0;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((BanInfo)(this)).BanId));
					goto IL_0121;
				case 0:
					if (((BanInfo)(this)).Reason.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0174;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((BanInfo)(this)).Reason));
					goto IL_0174;
				case 8:
					{
						num2 += (1) + CodedOutputStream.ComputeInt64Size((((BanInfo)(this)).EndTime));
						goto IL_01b0;
					}
					IL_0174:
					num = 4;
					continue;
					IL_0116:
					num = 0;
					continue;
					IL_01b0:
					num = 2;
					continue;
					IL_0121:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BanInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_57_default;
			__obf_state_57_7:
				((BanInfo)(this)).EndTime = (((BanInfo)(other)).EndTime);
				goto IL_0124;
			__obf_state_57_0:
				((BanInfo)(this)).Reason = (string)(((BanInfo)(other)).Reason);
				goto IL_0096;
			__obf_state_57_5:
				if (((BanInfo)(other)).Reason.Length != 0)
				{
					goto __obf_state_57_0;
				}
				goto IL_0096;
			__obf_state_57_default:
				if (((BanInfo)(other)).BanId != 0)
				{
					goto __obf_state_57_6;
				}
				goto IL_007a;
			__obf_state_57_8:
				((BanInfo)(this)).ReasonId = (((BanInfo)(other)).ReasonId);
				goto IL_010e;
			__obf_state_57_6:
				((BanInfo)(this)).BanId = (((BanInfo)(other)).BanId);
				goto IL_007a;
			__obf_state_57_3:
				if (((BanInfo)(other)).ReasonId != 0)
				{
					goto __obf_state_57_8;
				}
				goto IL_010e;
			__obf_state_57_4:
				if (((BanInfo)(other)).EndTime != 0L)
				{
					goto __obf_state_57_7;
				}
				goto IL_0124;
			__obf_state_57_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0096:
				goto __obf_state_57_2;
			IL_010e:
				goto __obf_state_57_5;
			IL_007a:
				goto __obf_state_57_4;
			IL_0124:
				goto __obf_state_57_3;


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
					case 7:
						if (num2 == (uint)16)
						{
							num = 8;
							continue;
						}
						goto IL_0172;
					case 0:
						((BanInfo)(this)).Reason = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						num = ((num2 == (uint)(24)) ? 10 : 1);
						continue;
					case 5:
						((BanInfo)(this)).BanId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 != (uint)34)
						{
							goto IL_0172;
						}
						num = 0;
						continue;
					case 3:
						num = ((num2 == (uint)8) ? 5 : 7);
						continue;
					case 8:
						((BanInfo)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					default:
						num = ((num2 <= (uint)16) ? 3 : 2);
						continue;
					case 10:
						((BanInfo)(this)).ReasonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 6:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0172:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneFcmNotifyLogoutInfo : IMessage<ZoneFcmNotifyLogoutInfo>, IMessage, IEquatable<ZoneFcmNotifyLogoutInfo>, IDeepCloneable<ZoneFcmNotifyLogoutInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFcmNotifyLogoutInfo> _parser = new MessageParser<ZoneFcmNotifyLogoutInfo>(() => new ZoneFcmNotifyLogoutInfo());

		private UnknownFieldSet _unknownFields;

		public const int MsgFieldNumber = 1;

		private string msg_ = "";

		public const int TitleFieldNumber = 2;

		private string title_ = "";

		public const int TraceIdFieldNumber = 3;

		private string traceId_ = "";

		public const int BeginTimeFieldNumber = 4;

		private long beginTime_;

		public const int EndTimeFieldNumber = 5;

		private long endTime_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFcmNotifyLogoutInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFcmNotifyLogoutInfo.Descriptor;

		[DebuggerNonUserCode]
		public string Msg
		{
			get
			{
				return msg_;
			}
			set
			{
				msg_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Title
		{
			get
			{
				return title_;
			}
			set
			{
				title_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TraceId
		{
			get
			{
				return traceId_;
			}
			set
			{
				traceId_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public long BeginTime
		{
			get
			{
				return beginTime_;
			}
			set
			{
				beginTime_ = value;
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
		public ZoneFcmNotifyLogoutInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFcmNotifyLogoutInfo(ZoneFcmNotifyLogoutInfo other)
			: this()
		{
			msg_ = other.msg_;
			title_ = other.title_;
			traceId_ = other.traceId_;
			beginTime_ = other.beginTime_;
			endTime_ = other.endTime_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFcmNotifyLogoutInfo Clone()
		{
			return new ZoneFcmNotifyLogoutInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFcmNotifyLogoutInfo)(this)).Equals((ZoneFcmNotifyLogoutInfo)(other as ZoneFcmNotifyLogoutInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFcmNotifyLogoutInfo other)
		{
			int num = ((other == null) ? 7 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((ZoneFcmNotifyLogoutInfo)(this)).Title != ((ZoneFcmNotifyLogoutInfo)(other)).Title) ? 13 : 8);
					break;
				case 8:
					num = ((((ZoneFcmNotifyLogoutInfo)(this)).TraceId != ((ZoneFcmNotifyLogoutInfo)(other)).TraceId) ? 11 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!(((ZoneFcmNotifyLogoutInfo)(this)).Msg != ((ZoneFcmNotifyLogoutInfo)(other)).Msg)) ? 9 : 12);
					break;
				case 1:
					num = ((other != this) ? 3 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					num = ((((ZoneFcmNotifyLogoutInfo)(this)).EndTime == ((ZoneFcmNotifyLogoutInfo)(other)).EndTime) ? 5 : 4);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((ZoneFcmNotifyLogoutInfo)(this)).BeginTime == ((ZoneFcmNotifyLogoutInfo)(other)).BeginTime) ? 10 : 0);
					break;
				case 11:
					return (byte)(0) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= ((ZoneFcmNotifyLogoutInfo)(this)).BeginTime.GetHashCode();
					goto IL_01c7;
				case 5:
					if (((ZoneFcmNotifyLogoutInfo)(this)).EndTime != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_0149;
				default:
					num2 = 1;
					if (((ZoneFcmNotifyLogoutInfo)(this)).Msg.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00a1;
				case 6:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 11:
					if (((ZoneFcmNotifyLogoutInfo)(this)).BeginTime != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_01c7;
				case 1:
					num2 ^= ((ZoneFcmNotifyLogoutInfo)(this)).TraceId.GetHashCode();
					goto IL_01b1;
				case 3:
					if (((ZoneFcmNotifyLogoutInfo)(this)).TraceId.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01b1;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					num2 ^= ((ZoneFcmNotifyLogoutInfo)(this)).Msg.GetHashCode();
					goto IL_00a1;
				case 10:
					num2 ^= ((ZoneFcmNotifyLogoutInfo)(this)).Title.GetHashCode();
					goto IL_006e;
				case 4:
					num2 ^= ((ZoneFcmNotifyLogoutInfo)(this)).EndTime.GetHashCode();
					goto IL_0149;
				case 0:
					{
						if (((ZoneFcmNotifyLogoutInfo)(this)).Title.Length != 0)
						{
							num = 10;
							continue;
						}
						goto IL_006e;
					}
					IL_00a1:
					num = 0;
					continue;
					IL_006e:
					num = 3;
					continue;
					IL_01b1:
					num = 11;
					continue;
					IL_01c7:
					num = 5;
					continue;
					IL_0149:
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
						goto __obf_state_504_default;
			__obf_state_504_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFcmNotifyLogoutInfo)(this)).TraceId));
				goto IL_021f;
			__obf_state_504_11:
				if (((ZoneFcmNotifyLogoutInfo)(this)).Title.Length != 0)
				{
					goto __obf_state_504_4;
				}
				goto IL_0235;
			__obf_state_504_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneFcmNotifyLogoutInfo)(this)).BeginTime));
				goto IL_00f4;
			__obf_state_504_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_504_2:
				if (((ZoneFcmNotifyLogoutInfo)(this)).TraceId.Length != 0)
				{
					goto __obf_state_504_1;
				}
				goto IL_021f;
			__obf_state_504_8:
				if (_unknownFields != null)
				{
					goto __obf_state_504_10;
				}
				return;
			__obf_state_504_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFcmNotifyLogoutInfo)(this)).Title));
				goto IL_0235;
			__obf_state_504_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneFcmNotifyLogoutInfo)(this)).EndTime));
				goto IL_014d;
			__obf_state_504_6:
				if (((ZoneFcmNotifyLogoutInfo)(this)).EndTime != 0L)
				{
					goto __obf_state_504_3;
				}
				goto IL_014d;
			__obf_state_504_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFcmNotifyLogoutInfo)(this)).Msg));
				goto IL_0117;
			__obf_state_504_0:
				if (((ZoneFcmNotifyLogoutInfo)(this)).BeginTime != 0L)
				{
					goto __obf_state_504_7;
				}
				goto IL_00f4;
			__obf_state_504_default:
				{
					if (((ZoneFcmNotifyLogoutInfo)(this)).Msg.Length != 0)
					{
						goto __obf_state_504_5;
					}
					goto IL_0117;
				}
			IL_00f4:
				goto __obf_state_504_6;
			IL_0117:
				goto __obf_state_504_11;
			IL_021f:
				goto __obf_state_504_0;
			IL_014d:
				goto __obf_state_504_8;
			IL_0235:
				goto __obf_state_504_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneFcmNotifyLogoutInfo)(this)).TraceId));
					goto IL_01fb;
				case 7:
					if (((ZoneFcmNotifyLogoutInfo)(this)).EndTime != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_0260;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((ZoneFcmNotifyLogoutInfo)(this)).EndTime))))));
					goto IL_0260;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((ZoneFcmNotifyLogoutInfo)(this)).BeginTime))));
					goto IL_0147;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneFcmNotifyLogoutInfo)(this)).Title));
					goto IL_00d3;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((ZoneFcmNotifyLogoutInfo)(this)).Msg))));
					goto IL_0152;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneFcmNotifyLogoutInfo)(this)).Msg.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0152;
				case 11:
					if (((ZoneFcmNotifyLogoutInfo)(this)).BeginTime != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0147;
				case 9:
					if (((ZoneFcmNotifyLogoutInfo)(this)).Title.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00d3;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 10:
					{
						if (((ZoneFcmNotifyLogoutInfo)(this)).TraceId.Length != 0)
						{
							num = 1;
							continue;
						}
						goto IL_01fb;
					}
					IL_01fb:
					num = 11;
					continue;
					IL_0260:
					num = 3;
					continue;
					IL_0152:
					num = 9;
					continue;
					IL_00d3:
					num = 10;
					continue;
					IL_0147:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFcmNotifyLogoutInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_505_default;
			__obf_state_505_5:
				if (((ZoneFcmNotifyLogoutInfo)(other)).EndTime != 0L)
				{
					goto __obf_state_505_4;
				}
				goto IL_00b8;
			__obf_state_505_1:
				if (((ZoneFcmNotifyLogoutInfo)(other)).Title.Length != 0)
				{
					goto __obf_state_505_6;
				}
				goto IL_009a;
			__obf_state_505_7:
				if (((ZoneFcmNotifyLogoutInfo)(other)).TraceId.Length != 0)
				{
					goto __obf_state_505_10;
				}
				goto IL_0166;
			__obf_state_505_0:
				((ZoneFcmNotifyLogoutInfo)(this)).BeginTime = (((ZoneFcmNotifyLogoutInfo)(other)).BeginTime);
				goto IL_017c;
			__obf_state_505_6:
				((ZoneFcmNotifyLogoutInfo)(this)).Title = (string)(((ZoneFcmNotifyLogoutInfo)(other)).Title);
				goto IL_009a;
			__obf_state_505_9:
				if (((ZoneFcmNotifyLogoutInfo)(other)).BeginTime != 0L)
				{
					goto __obf_state_505_0;
				}
				goto IL_017c;
			__obf_state_505_3:
				((ZoneFcmNotifyLogoutInfo)(this)).Msg = (string)(((ZoneFcmNotifyLogoutInfo)(other)).Msg);
				goto IL_0110;
			__obf_state_505_default:
				if (((ZoneFcmNotifyLogoutInfo)(other)).Msg.Length != 0)
				{
					goto __obf_state_505_3;
				}
				goto IL_0110;
			__obf_state_505_4:
				((ZoneFcmNotifyLogoutInfo)(this)).EndTime = (((ZoneFcmNotifyLogoutInfo)(other)).EndTime);
				goto IL_00b8;
			__obf_state_505_10:
				((ZoneFcmNotifyLogoutInfo)(this)).TraceId = (string)(((ZoneFcmNotifyLogoutInfo)(other)).TraceId);
				goto IL_0166;
			__obf_state_505_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b8:
				goto __obf_state_505_8;
			IL_0110:
				goto __obf_state_505_1;
			IL_009a:
				goto __obf_state_505_7;
			IL_017c:
				goto __obf_state_505_5;
			IL_0166:
				goto __obf_state_505_9;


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
					case 0:
						((ZoneFcmNotifyLogoutInfo)(this)).BeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 10:
						num = ((num2 == (uint)(10)) ? 11 : 2);
						continue;
					case 3:
						if (num2 != (uint)(40))
						{
							goto IL_00d7;
						}
						num = 9;
						continue;
					case 11:
						((ZoneFcmNotifyLogoutInfo)(this)).Msg = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 12:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 7 : 8);
						continue;
					case 8:
						((ZoneFcmNotifyLogoutInfo)(this)).TraceId = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 7:
						num = ((num2 != (uint)32) ? 3 : 0);
						continue;
					case 2:
						if (num2 != (uint)18)
						{
							goto IL_00d7;
						}
						num = 5;
						continue;
					case 9:
						((ZoneFcmNotifyLogoutInfo)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					default:
						num = ((num2 > (uint)18) ? 12 : 10);
						continue;
					case 5:
						((ZoneFcmNotifyLogoutInfo)(this)).Title = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 4;
								continue;
							}
							return;
						}
						IL_00d7:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneFcmNotifyTipsInfo : IMessage<ZoneFcmNotifyTipsInfo>, IMessage, IEquatable<ZoneFcmNotifyTipsInfo>, IDeepCloneable<ZoneFcmNotifyTipsInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFcmNotifyTipsInfo> _parser = new MessageParser<ZoneFcmNotifyTipsInfo>(() => new ZoneFcmNotifyTipsInfo());

		private UnknownFieldSet _unknownFields;

		public const int MsgFieldNumber = 1;

		private string msg_ = "";

		public const int TitleFieldNumber = 2;

		private string title_ = "";

		public const int TraceIdFieldNumber = 3;

		private string traceId_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFcmNotifyTipsInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFcmNotifyTipsInfo.Descriptor;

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
		public ZoneFcmNotifyTipsInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFcmNotifyTipsInfo(ZoneFcmNotifyTipsInfo other)
			: this()
		{
			msg_ = other.msg_;
			title_ = other.title_;
			traceId_ = other.traceId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFcmNotifyTipsInfo Clone()
		{
			return new ZoneFcmNotifyTipsInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFcmNotifyTipsInfo)(this)).Equals((ZoneFcmNotifyTipsInfo)(other as ZoneFcmNotifyTipsInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFcmNotifyTipsInfo other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!(((ZoneFcmNotifyTipsInfo)(this)).Msg != ((ZoneFcmNotifyTipsInfo)(other)).Msg)) ? 8 : 9);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 6 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneFcmNotifyTipsInfo)(this)).TraceId != ((ZoneFcmNotifyTipsInfo)(other)).TraceId) ? 2 : 1);
					break;
				case 8:
					num = ((((ZoneFcmNotifyTipsInfo)(this)).Title != ((ZoneFcmNotifyTipsInfo)(other)).Title) ? 7 : 3);
					break;
				case 1:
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
				case 7:
					num2 ^= ((ZoneFcmNotifyTipsInfo)(this)).Title.GetHashCode();
					goto IL_0122;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 ^= ((ZoneFcmNotifyTipsInfo)(this)).TraceId.GetHashCode();
					goto IL_00e4;
				case 2:
					num2 ^= ((ZoneFcmNotifyTipsInfo)(this)).Msg.GetHashCode();
					goto IL_00d9;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneFcmNotifyTipsInfo)(this)).Msg.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d9;
				case 4:
					if (((ZoneFcmNotifyTipsInfo)(this)).Title.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0122;
				case 1:
					{
						if (((ZoneFcmNotifyTipsInfo)(this)).TraceId.Length != 0)
						{
							num = 6;
							continue;
						}
						goto IL_00e4;
					}
					IL_00e4:
					num = 0;
					continue;
					IL_0122:
					num = 1;
					continue;
					IL_00d9:
					num = 4;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFcmNotifyTipsInfo)(this)).Title));
					break;
				default:
					if (((ZoneFcmNotifyTipsInfo)(this)).Msg.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b0;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFcmNotifyTipsInfo)(this)).Msg));
					goto IL_00b0;
				case 0:
					if (((ZoneFcmNotifyTipsInfo)(this)).TraceId.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_008f;
				case 1:
					if (((ZoneFcmNotifyTipsInfo)(this)).Title.Length != 0)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFcmNotifyTipsInfo)(this)).TraceId));
						goto IL_008f;
					}
					IL_008f:
					num = 4;
					continue;
					IL_00b0:
					num = 1;
					continue;
				}
				num = 0;
			}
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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneFcmNotifyTipsInfo)(this)).Title));
					goto IL_0132;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((ZoneFcmNotifyTipsInfo)(this)).Msg))));
					goto IL_006a;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneFcmNotifyTipsInfo)(this)).TraceId));
					goto IL_0169;
				case 2:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneFcmNotifyTipsInfo)(this)).Msg.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006a;
				case 6:
					if (((ZoneFcmNotifyTipsInfo)(this)).TraceId.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0169;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						if (((ZoneFcmNotifyTipsInfo)(this)).Title.Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0132;
					}
					IL_006a:
					num = 5;
					continue;
					IL_0132:
					num = 6;
					continue;
					IL_0169:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFcmNotifyTipsInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_503_default;
			__obf_state_503_5:
				((ZoneFcmNotifyTipsInfo)(this)).Title = (string)(((ZoneFcmNotifyTipsInfo)(other)).Title);
				goto IL_00f2;
			__obf_state_503_4:
				if (((ZoneFcmNotifyTipsInfo)(other)).TraceId.Length != 0)
				{
					goto __obf_state_503_6;
				}
				goto IL_00dc;
			__obf_state_503_1:
				if (((ZoneFcmNotifyTipsInfo)(other)).Title.Length != 0)
				{
					goto __obf_state_503_5;
				}
				goto IL_00f2;
			__obf_state_503_2:
				((ZoneFcmNotifyTipsInfo)(this)).Msg = (string)(((ZoneFcmNotifyTipsInfo)(other)).Msg);
				goto IL_004c;
			__obf_state_503_default:
				if (((ZoneFcmNotifyTipsInfo)(other)).Msg.Length != 0)
				{
					goto __obf_state_503_2;
				}
				goto IL_004c;
			__obf_state_503_6:
				((ZoneFcmNotifyTipsInfo)(this)).TraceId = (string)(((ZoneFcmNotifyTipsInfo)(other)).TraceId);
				goto IL_00dc;
			__obf_state_503_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00dc:
				goto __obf_state_503_0;
			IL_004c:
				goto __obf_state_503_1;
			IL_00f2:
				goto __obf_state_503_4;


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
					case 6:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 0 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 != (uint)18) ? 6 : 4);
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 7 : 1);
						continue;
					case 1:
						((ZoneFcmNotifyTipsInfo)(this)).Msg = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						((ZoneFcmNotifyTipsInfo)(this)).Title = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						((ZoneFcmNotifyTipsInfo)(this)).TraceId = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}

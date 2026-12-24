namespace Vcm.Protocol
{
	public sealed class ZoneFcmNotifyOpenUrlInfo : IMessage<ZoneFcmNotifyOpenUrlInfo>, IMessage, IEquatable<ZoneFcmNotifyOpenUrlInfo>, IDeepCloneable<ZoneFcmNotifyOpenUrlInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFcmNotifyOpenUrlInfo> _parser = new MessageParser<ZoneFcmNotifyOpenUrlInfo>(() => new ZoneFcmNotifyOpenUrlInfo());

		private UnknownFieldSet _unknownFields;

		public const int UrlFieldNumber = 1;

		private string url_ = "";

		public const int TraceIdFieldNumber = 2;

		private string traceId_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFcmNotifyOpenUrlInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFcmNotifyOpenUrlInfo.Descriptor;

		[DebuggerNonUserCode]
		public string Url
		{
			get
			{
				return url_;
			}
			set
			{
				url_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public ZoneFcmNotifyOpenUrlInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFcmNotifyOpenUrlInfo(ZoneFcmNotifyOpenUrlInfo other)
			: this()
		{
			url_ = other.url_;
			traceId_ = other.traceId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFcmNotifyOpenUrlInfo Clone()
		{
			return new ZoneFcmNotifyOpenUrlInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFcmNotifyOpenUrlInfo)(this)).Equals((ZoneFcmNotifyOpenUrlInfo)(other as ZoneFcmNotifyOpenUrlInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFcmNotifyOpenUrlInfo other)
		{
			int num = ((other != null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneFcmNotifyOpenUrlInfo)(this)).TraceId != ((ZoneFcmNotifyOpenUrlInfo)(other)).TraceId) ? 5 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneFcmNotifyOpenUrlInfo)(this)).Url != ((ZoneFcmNotifyOpenUrlInfo)(other)).Url) ? 4 : 7);
					break;
				case 3:
					num = ((other == this) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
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
				case 2:
					num2 ^= ((ZoneFcmNotifyOpenUrlInfo)(this)).Url.GetHashCode();
					goto IL_003b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneFcmNotifyOpenUrlInfo)(this)).Url.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_003b;
				case 3:
					if (((ZoneFcmNotifyOpenUrlInfo)(this)).TraceId.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0074;
				case 0:
					num2 ^= ((ZoneFcmNotifyOpenUrlInfo)(this)).TraceId.GetHashCode();
					goto IL_0074;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_003b:
					num = 3;
					continue;
					IL_0074:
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
						goto __obf_state_506_default;
			__obf_state_506_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFcmNotifyOpenUrlInfo)(this)).Url));
				goto IL_0085;
			__obf_state_506_1:
				if (_unknownFields != null)
				{
					goto __obf_state_506_4;
				}
				return;
			__obf_state_506_default:
				if (((ZoneFcmNotifyOpenUrlInfo)(this)).Url.Length != 0)
				{
					goto __obf_state_506_0;
				}
				goto IL_0085;
			__obf_state_506_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFcmNotifyOpenUrlInfo)(this)).TraceId));
				goto IL_0090;
			__obf_state_506_3:
				if (((ZoneFcmNotifyOpenUrlInfo)(this)).TraceId.Length != 0)
				{
					goto __obf_state_506_5;
				}
				goto IL_0090;
			__obf_state_506_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0085:
				goto __obf_state_506_3;
			IL_0090:
				goto __obf_state_506_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((ZoneFcmNotifyOpenUrlInfo)(this)).TraceId.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a9;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneFcmNotifyOpenUrlInfo)(this)).Url.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bf;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((ZoneFcmNotifyOpenUrlInfo)(this)).TraceId))));
					goto IL_00a9;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneFcmNotifyOpenUrlInfo)(this)).Url));
						goto IL_00bf;
					}
					IL_00bf:
					num = 3;
					continue;
					IL_00a9:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFcmNotifyOpenUrlInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_507_default;
			__obf_state_507_2:
				if (((ZoneFcmNotifyOpenUrlInfo)(other)).TraceId.Length != 0)
				{
					goto __obf_state_507_4;
				}
				goto IL_008a;
			__obf_state_507_4:
				((ZoneFcmNotifyOpenUrlInfo)(this)).TraceId = (string)(((ZoneFcmNotifyOpenUrlInfo)(other)).TraceId);
				goto IL_008a;
			__obf_state_507_default:
				if (((ZoneFcmNotifyOpenUrlInfo)(other)).Url.Length != 0)
				{
					goto __obf_state_507_3;
				}
				goto IL_006d;
			__obf_state_507_3:
				((ZoneFcmNotifyOpenUrlInfo)(this)).Url = (string)(((ZoneFcmNotifyOpenUrlInfo)(other)).Url);
				goto IL_006d;
			__obf_state_507_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008a:
				goto __obf_state_507_0;
			IL_006d:
				goto __obf_state_507_2;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						((ZoneFcmNotifyOpenUrlInfo)(this)).Url = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						num = ((num2 == (uint)18) ? 4 : 3);
						continue;
					case 4:
						((ZoneFcmNotifyOpenUrlInfo)(this)).TraceId = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}

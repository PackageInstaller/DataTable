namespace Vcm.Protocol
{
	public sealed class DirCSNoAuthOpenidRefreshReq : IMessage<DirCSNoAuthOpenidRefreshReq>, IMessage, IEquatable<DirCSNoAuthOpenidRefreshReq>, IDeepCloneable<DirCSNoAuthOpenidRefreshReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirCSNoAuthOpenidRefreshReq> _parser = new MessageParser<DirCSNoAuthOpenidRefreshReq>(() => new DirCSNoAuthOpenidRefreshReq());

		private UnknownFieldSet _unknownFields;

		public const int OpenidFieldNumber = 1;

		private string openid_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<DirCSNoAuthOpenidRefreshReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSNoAuthOpenidRefreshReq.Descriptor;

		[DebuggerNonUserCode]
		public string Openid
		{
			get
			{
				return openid_;
			}
			set
			{
				openid_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public DirCSNoAuthOpenidRefreshReq()
		{
		}

		[DebuggerNonUserCode]
		public DirCSNoAuthOpenidRefreshReq(DirCSNoAuthOpenidRefreshReq other)
			: this()
		{
			openid_ = other.openid_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirCSNoAuthOpenidRefreshReq Clone()
		{
			return new DirCSNoAuthOpenidRefreshReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSNoAuthOpenidRefreshReq)(this)).Equals((DirCSNoAuthOpenidRefreshReq)(other as DirCSNoAuthOpenidRefreshReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSNoAuthOpenidRefreshReq other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((other == this) ? 4 : 2);
					break;
				case 2:
					num = ((((DirCSNoAuthOpenidRefreshReq)(this)).Openid != ((DirCSNoAuthOpenidRefreshReq)(other)).Openid) ? 5 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((DirCSNoAuthOpenidRefreshReq)(this)).Openid.GetHashCode();
					goto IL_0026;
				default:
					num2 = 1;
					if (((DirCSNoAuthOpenidRefreshReq)(this)).Openid.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0026:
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
						goto __obf_state_326_default;
			__obf_state_326_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_326_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((DirCSNoAuthOpenidRefreshReq)(this)).Openid));
				goto IL_0039;
			__obf_state_326_default:
				if (((DirCSNoAuthOpenidRefreshReq)(this)).Openid.Length != 0)
				{
					goto __obf_state_326_2;
				}
				goto IL_0039;
			__obf_state_326_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_326_0;
					}
					return;
				}
			IL_0039:
				goto __obf_state_326_3;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((DirCSNoAuthOpenidRefreshReq)(this)).Openid))));
					goto IL_0036;
				default:
					{
						num2 = 0;
						if (((DirCSNoAuthOpenidRefreshReq)(this)).Openid.Length != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0036;
					}
					IL_0036:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSNoAuthOpenidRefreshReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_327_default;
			__obf_state_327_default:
				if (((DirCSNoAuthOpenidRefreshReq)(other)).Openid.Length != 0)
				{
					goto __obf_state_327_0;
				}
				goto IL_0024;
			__obf_state_327_0:
				((DirCSNoAuthOpenidRefreshReq)(this)).Openid = (string)(((DirCSNoAuthOpenidRefreshReq)(other)).Openid);
				goto IL_0024;
			__obf_state_327_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_327_2;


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
						num = ((num2 != (uint)(10)) ? 3 : 0);
						continue;
					case 0:
						((DirCSNoAuthOpenidRefreshReq)(this)).Openid = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

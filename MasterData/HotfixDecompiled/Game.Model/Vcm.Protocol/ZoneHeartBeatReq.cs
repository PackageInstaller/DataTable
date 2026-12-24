namespace Vcm.Protocol
{
	public sealed class ZoneHeartBeatReq : IMessage<ZoneHeartBeatReq>, IMessage, IEquatable<ZoneHeartBeatReq>, IDeepCloneable<ZoneHeartBeatReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneHeartBeatReq> _parser = new MessageParser<ZoneHeartBeatReq>(() => new ZoneHeartBeatReq());

		private UnknownFieldSet _unknownFields;

		public const int ClientVersionFieldNumber = 1;

		private ClientVersionMsg clientVersion_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneHeartBeatReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneHeartBeatReq.Descriptor;

		[DebuggerNonUserCode]
		public ClientVersionMsg ClientVersion
		{
			get
			{
				return clientVersion_;
			}
			set
			{
				clientVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneHeartBeatReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneHeartBeatReq(ZoneHeartBeatReq other)
		{
			int num = 3;
			ZoneHeartBeatReq zoneHeartBeatReq3 = default;
			ZoneHeartBeatReq zoneHeartBeatReq = default;
			object obj = default;
			while (true)
			{
				ZoneHeartBeatReq zoneHeartBeatReq2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneHeartBeatReq2 = zoneHeartBeatReq3;
					obj2 = ((ClientVersionMsg)(other.clientVersion_)).Clone();
					goto IL_0060;
				case 1:
					zoneHeartBeatReq2 = zoneHeartBeatReq3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneHeartBeatReq.clientVersion_ = (ClientVersionMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneHeartBeatReq = zoneHeartBeatReq2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.clientVersion_ == null)
				{
					zoneHeartBeatReq3 = this;
					num = 1;
				}
				else
				{
					zoneHeartBeatReq3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneHeartBeatReq Clone()
		{
			return new ZoneHeartBeatReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneHeartBeatReq)(this)).Equals((ZoneHeartBeatReq)(other as ZoneHeartBeatReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneHeartBeatReq other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((!object.Equals(((ZoneHeartBeatReq)(this)).ClientVersion, ((ZoneHeartBeatReq)(other)).ClientVersion)) ? 2 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 4 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (clientVersion_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_004d;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((ZoneHeartBeatReq)(this)).ClientVersion.GetHashCode();
						goto IL_004d;
					}
					IL_004d:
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
						goto __obf_state_493_default;
			__obf_state_493_default:
				if (clientVersion_ != null)
				{
					goto __obf_state_493_0;
				}
				goto IL_005d;
			__obf_state_493_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_493_2:
				if (_unknownFields != null)
				{
					goto __obf_state_493_1;
				}
				return;
			__obf_state_493_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneHeartBeatReq)(this)).ClientVersion));
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_493_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneHeartBeatReq)(this)).ClientVersion))));
					goto IL_001e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (clientVersion_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneHeartBeatReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_494_default;
			__obf_state_494_1:
				if (clientVersion_ == null)
				{
					goto __obf_state_494_3;
				}
				goto IL_0027;
			__obf_state_494_2:
				((ClientVersionMsg)(((ZoneHeartBeatReq)(this)).ClientVersion)).MergeFrom((ClientVersionMsg)(((ZoneHeartBeatReq)(other)).ClientVersion));
				goto IL_006e;
			__obf_state_494_default:
				if (other.clientVersion_ != null)
				{
					goto __obf_state_494_1;
				}
				goto IL_006e;
			__obf_state_494_3:
				((ZoneHeartBeatReq)(this)).ClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
				goto IL_0027;
			__obf_state_494_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_494_2;
			IL_006e:
				goto __obf_state_494_0;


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
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneHeartBeatReq)(this)).ClientVersion));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneHeartBeatReq)(this)).ClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
						goto IL_0048;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 0);
						continue;
					case 4:
						if (clientVersion_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0048;
					case 1:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 5;
								continue;
							}
							return;
						}
						IL_0048:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}

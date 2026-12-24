namespace Vcm.Protocol
{
	public sealed class RoleLoginMyidolInfoMsg : IMessage<RoleLoginMyidolInfoMsg>, IMessage, IEquatable<RoleLoginMyidolInfoMsg>, IDeepCloneable<RoleLoginMyidolInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginMyidolInfoMsg> _parser = new MessageParser<RoleLoginMyidolInfoMsg>(() => new RoleLoginMyidolInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int MyidolInfoFieldNumber = 11;

		private PlayerMyidolInfo myidolInfo_;

		public const int StreamerInfoFieldNumber = 12;

		private PlayerMyidolStreamerInfo streamerInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginMyidolInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((-185674911), (185675053))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginMyidolInfoMsg.Descriptor;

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
		public PlayerMyidolInfo MyidolInfo
		{
			get
			{
				return myidolInfo_;
			}
			set
			{
				myidolInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerMyidolStreamerInfo StreamerInfo
		{
			get
			{
				return streamerInfo_;
			}
			set
			{
				streamerInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginMyidolInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public RoleLoginMyidolInfoMsg(RoleLoginMyidolInfoMsg other)
		{
			int num = 5;
			RoleLoginMyidolInfoMsg roleLoginMyidolInfoMsg5 = default;
			RoleLoginMyidolInfoMsg roleLoginMyidolInfoMsg3 = default;
			RoleLoginMyidolInfoMsg roleLoginMyidolInfoMsg2 = default;
			object obj2 = default;
			RoleLoginMyidolInfoMsg roleLoginMyidolInfoMsg = default;
			object obj = default;
			while (true)
			{
				RoleLoginMyidolInfoMsg roleLoginMyidolInfoMsg4;
				object obj3;
				RoleLoginMyidolInfoMsg roleLoginMyidolInfoMsg6;
				object obj4;
				switch (num)
				{
				case 2:
					roleLoginMyidolInfoMsg4 = roleLoginMyidolInfoMsg5;
					obj3 = null;
					goto IL_00a9;
				case 0:
					roleLoginMyidolInfoMsg6 = roleLoginMyidolInfoMsg3;
					obj4 = ((PlayerMyidolStreamerInfo)(other.streamerInfo_)).Clone();
					goto IL_00d0;
				case 1:
					roleLoginMyidolInfoMsg6 = roleLoginMyidolInfoMsg3;
					obj4 = null;
					goto IL_00d0;
				case 3:
					roleLoginMyidolInfoMsg4 = roleLoginMyidolInfoMsg5;
					obj3 = ((PlayerMyidolInfo)(other.myidolInfo_)).Clone();
					goto IL_00a9;
				case 4:
					roleLoginMyidolInfoMsg2.myidolInfo_ = (PlayerMyidolInfo)obj2;
					if (other.streamerInfo_ == null)
					{
						roleLoginMyidolInfoMsg3 = this;
						num = 1;
					}
					else
					{
						roleLoginMyidolInfoMsg3 = this;
						num = 0;
					}
					continue;
				case 6:
					{
						roleLoginMyidolInfoMsg.streamerInfo_ = (PlayerMyidolStreamerInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a9:
					obj2 = obj3;
					roleLoginMyidolInfoMsg2 = roleLoginMyidolInfoMsg4;
					num = 4;
					continue;
					IL_00d0:
					obj = obj4;
					roleLoginMyidolInfoMsg = roleLoginMyidolInfoMsg6;
					num = 6;
					continue;
				}
				this..ctor();
				ipId_ = other.ipId_;
				if (other.myidolInfo_ == null)
				{
					roleLoginMyidolInfoMsg5 = this;
					num = 2;
				}
				else
				{
					roleLoginMyidolInfoMsg5 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginMyidolInfoMsg Clone()
		{
			return new RoleLoginMyidolInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginMyidolInfoMsg)(this)).Equals((RoleLoginMyidolInfoMsg)(other as RoleLoginMyidolInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginMyidolInfoMsg other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 3 : 9);
					break;
				case 9:
					num = ((((RoleLoginMyidolInfoMsg)(this)).IpId != ((RoleLoginMyidolInfoMsg)(other)).IpId) ? 6 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 8:
					num = ((!object.Equals(((RoleLoginMyidolInfoMsg)(this)).StreamerInfo, ((RoleLoginMyidolInfoMsg)(other)).StreamerInfo)) ? 7 : 4);
					break;
				case 2:
					num = (object.Equals(((RoleLoginMyidolInfoMsg)(this)).MyidolInfo, ((RoleLoginMyidolInfoMsg)(other)).MyidolInfo) ? 8 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 ^= ((RoleLoginMyidolInfoMsg)(this)).IpId.GetHashCode();
					goto IL_00c0;
				case 6:
					if (streamerInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00a0;
				case 1:
					num2 = ExprUtility.Xor((num2), (((RoleLoginMyidolInfoMsg)(this)).MyidolInfo.GetHashCode()));
					goto IL_0095;
				case 3:
					if (myidolInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0095;
				default:
					num2 = 1;
					if (((RoleLoginMyidolInfoMsg)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c0;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					{
						num2 ^= ((RoleLoginMyidolInfoMsg)(this)).StreamerInfo.GetHashCode();
						goto IL_00a0;
					}
					IL_00a0:
					num = 7;
					continue;
					IL_00c0:
					num = 3;
					continue;
					IL_0095:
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
						goto __obf_state_275_default;
			__obf_state_275_default:
				if (((RoleLoginMyidolInfoMsg)(this)).IpId != 0)
				{
					goto __obf_state_275_4;
				}
				goto IL_0070;
			__obf_state_275_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginMyidolInfoMsg)(this)).IpId));
				goto IL_0070;
			__obf_state_275_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_275_0:
				if (streamerInfo_ != null)
				{
					goto __obf_state_275_5;
				}
				goto IL_00a0;
			__obf_state_275_6:
				if (myidolInfo_ != null)
				{
					goto __obf_state_275_2;
				}
				goto IL_0040;
			__obf_state_275_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoleLoginMyidolInfoMsg)(this)).MyidolInfo));
				goto IL_0040;
			__obf_state_275_7:
				if (_unknownFields != null)
				{
					goto __obf_state_275_3;
				}
				return;
			__obf_state_275_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoleLoginMyidolInfoMsg)(this)).StreamerInfo));
					goto IL_00a0;
				}
			IL_0040:
				goto __obf_state_275_0;
			IL_0070:
				goto __obf_state_275_6;
			IL_00a0:
				goto __obf_state_275_7;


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
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((RoleLoginMyidolInfoMsg)(this)).StreamerInfo))));
					goto IL_0150;
				case 7:
					if (myidolInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0138;
				case 3:
					if (streamerInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0150;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((RoleLoginMyidolInfoMsg)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_009c;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoleLoginMyidolInfoMsg)(this)).IpId));
					goto IL_009c;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((RoleLoginMyidolInfoMsg)(this)).MyidolInfo));
					goto IL_0138;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0150:
					num = 5;
					continue;
					IL_0138:
					num = 3;
					continue;
					IL_009c:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginMyidolInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_276_default;
			__obf_state_276_3:
				((RoleLoginMyidolInfoMsg)(this)).MyidolInfo = (PlayerMyidolInfo)(new PlayerMyidolInfo());
				goto IL_0125;
			__obf_state_276_2:
				((PlayerMyidolStreamerInfo)(((RoleLoginMyidolInfoMsg)(this)).StreamerInfo)).MergeFrom((PlayerMyidolStreamerInfo)(((RoleLoginMyidolInfoMsg)(other)).StreamerInfo));
				goto IL_00cb;
			__obf_state_276_7:
				((PlayerMyidolInfo)(((RoleLoginMyidolInfoMsg)(this)).MyidolInfo)).MergeFrom((PlayerMyidolInfo)(((RoleLoginMyidolInfoMsg)(other)).MyidolInfo));
				goto IL_0161;
			__obf_state_276_8:
				((RoleLoginMyidolInfoMsg)(this)).StreamerInfo = (PlayerMyidolStreamerInfo)(new PlayerMyidolStreamerInfo());
				goto IL_00c0;
			__obf_state_276_1:
				((RoleLoginMyidolInfoMsg)(this)).IpId = (((RoleLoginMyidolInfoMsg)(other)).IpId);
				goto IL_0105;
			__obf_state_276_10:
				if (other.streamerInfo_ != null)
				{
					goto __obf_state_276_0;
				}
				goto IL_00cb;
			__obf_state_276_9:
				if (myidolInfo_ == null)
				{
					goto __obf_state_276_3;
				}
				goto IL_0125;
			__obf_state_276_0:
				if (streamerInfo_ == null)
				{
					goto __obf_state_276_8;
				}
				goto IL_00c0;
			__obf_state_276_default:
				if (((RoleLoginMyidolInfoMsg)(other)).IpId != 0)
				{
					goto __obf_state_276_1;
				}
				goto IL_0105;
			__obf_state_276_5:
				if (other.myidolInfo_ != null)
				{
					goto __obf_state_276_9;
				}
				goto IL_0161;
			__obf_state_276_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0161:
				goto __obf_state_276_10;
			IL_00cb:
				goto __obf_state_276_4;
			IL_0125:
				goto __obf_state_276_7;
			IL_0105:
				goto __obf_state_276_5;
			IL_00c0:
				goto __obf_state_276_2;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 8:
						if (myidolInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00de;
					case 7:
						((RoleLoginMyidolInfoMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((RoleLoginMyidolInfoMsg)(this)).StreamerInfo = (PlayerMyidolStreamerInfo)(new PlayerMyidolStreamerInfo());
						goto IL_00fd;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoleLoginMyidolInfoMsg)(this)).StreamerInfo));
						break;
					default:
						num = ((num2 != (uint)8) ? 9 : 7);
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						num = ((num2 == (uint)98) ? 1 : 3);
						continue;
					case 9:
						num = ((num2 != (uint)90) ? 2 : 8);
						continue;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoleLoginMyidolInfoMsg)(this)).MyidolInfo));
						break;
					case 1:
						if (streamerInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_00fd;
					case 5:
						((RoleLoginMyidolInfoMsg)(this)).MyidolInfo = (PlayerMyidolInfo)(new PlayerMyidolInfo());
						goto IL_00de;
					case 3:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00de:
						num = 10;
						continue;
						IL_00fd:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

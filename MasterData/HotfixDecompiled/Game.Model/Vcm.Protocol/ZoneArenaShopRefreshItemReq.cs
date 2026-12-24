namespace Vcm.Protocol
{
	public sealed class ZoneArenaShopRefreshItemReq : IMessage<ZoneArenaShopRefreshItemReq>, IMessage, IEquatable<ZoneArenaShopRefreshItemReq>, IDeepCloneable<ZoneArenaShopRefreshItemReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaShopRefreshItemReq> _parser = new MessageParser<ZoneArenaShopRefreshItemReq>(() => new ZoneArenaShopRefreshItemReq());

		private UnknownFieldSet _unknownFields;

		public const int InstanceIdFieldNumber = 1;

		private int instanceId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaShopRefreshItemReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaShopRefreshItemReq.Descriptor;

		[DebuggerNonUserCode]
		public int InstanceId
		{
			get
			{
				return instanceId_;
			}
			set
			{
				instanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopRefreshItemReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopRefreshItemReq(ZoneArenaShopRefreshItemReq other)
			: this()
		{
			instanceId_ = other.instanceId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopRefreshItemReq Clone()
		{
			return new ZoneArenaShopRefreshItemReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaShopRefreshItemReq)(this)).Equals((ZoneArenaShopRefreshItemReq)(other as ZoneArenaShopRefreshItemReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaShopRefreshItemReq other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 1 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((ZoneArenaShopRefreshItemReq)(this)).InstanceId != ((ZoneArenaShopRefreshItemReq)(other)).InstanceId) ? 2 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((ZoneArenaShopRefreshItemReq)(this)).InstanceId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008c;
				case 3:
					num2 ^= ((ZoneArenaShopRefreshItemReq)(this)).InstanceId.GetHashCode();
					goto IL_008c;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_008c:
					num = 0;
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
						goto __obf_state_439_default;
			__obf_state_439_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_439_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaShopRefreshItemReq)(this)).InstanceId));
				goto IL_008a;
			__obf_state_439_1:
				if (_unknownFields != null)
				{
					goto __obf_state_439_2;
				}
				return;
			__obf_state_439_default:
				{
					if (((ZoneArenaShopRefreshItemReq)(this)).InstanceId != 0)
					{
						goto __obf_state_439_3;
					}
					goto IL_008a;
				}
			IL_008a:
				goto __obf_state_439_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneArenaShopRefreshItemReq)(this)).InstanceId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_002b;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneArenaShopRefreshItemReq)(this)).InstanceId));
					goto IL_002b;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_002b:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaShopRefreshItemReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_440_default;
			__obf_state_440_default:
				if (((ZoneArenaShopRefreshItemReq)(other)).InstanceId != 0)
				{
					goto __obf_state_440_0;
				}
				goto IL_0059;
			__obf_state_440_0:
				((ZoneArenaShopRefreshItemReq)(this)).InstanceId = (((ZoneArenaShopRefreshItemReq)(other)).InstanceId);
				goto IL_0059;
			__obf_state_440_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_440_1;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 2:
						((ZoneArenaShopRefreshItemReq)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

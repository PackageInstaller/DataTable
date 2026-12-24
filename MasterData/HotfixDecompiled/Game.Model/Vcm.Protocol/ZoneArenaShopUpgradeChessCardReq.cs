namespace Vcm.Protocol
{
	public sealed class ZoneArenaShopUpgradeChessCardReq : IMessage<ZoneArenaShopUpgradeChessCardReq>, IMessage, IEquatable<ZoneArenaShopUpgradeChessCardReq>, IDeepCloneable<ZoneArenaShopUpgradeChessCardReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaShopUpgradeChessCardReq> _parser = new MessageParser<ZoneArenaShopUpgradeChessCardReq>(() => new ZoneArenaShopUpgradeChessCardReq());

		private UnknownFieldSet _unknownFields;

		public const int InstanceIdFieldNumber = 1;

		private int instanceId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaShopUpgradeChessCardReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[0x663CB294 ^ 1715253903];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaShopUpgradeChessCardReq.Descriptor;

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
		public ZoneArenaShopUpgradeChessCardReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopUpgradeChessCardReq(ZoneArenaShopUpgradeChessCardReq other)
			: this()
		{
			instanceId_ = other.instanceId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopUpgradeChessCardReq Clone()
		{
			return new ZoneArenaShopUpgradeChessCardReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaShopUpgradeChessCardReq)(this)).Equals((ZoneArenaShopUpgradeChessCardReq)(other as ZoneArenaShopUpgradeChessCardReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaShopUpgradeChessCardReq other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 2:
					num = ((((ZoneArenaShopUpgradeChessCardReq)(this)).InstanceId == ((ZoneArenaShopUpgradeChessCardReq)(other)).InstanceId) ? 1 : 4);
					break;
				case 3:
					num = ((other == this) ? 5 : 2);
					break;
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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneArenaShopUpgradeChessCardReq)(this)).InstanceId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006b;
				case 1:
					num2 ^= ((ZoneArenaShopUpgradeChessCardReq)(this)).InstanceId.GetHashCode();
					goto IL_006b;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_006b:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				default:
					if (((ZoneArenaShopUpgradeChessCardReq)(this)).InstanceId != 0)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaShopUpgradeChessCardReq)(this)).InstanceId));
					break;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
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
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneArenaShopUpgradeChessCardReq)(this)).InstanceId))));
					goto IL_0067;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((ZoneArenaShopUpgradeChessCardReq)(this)).InstanceId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0067;
					}
					IL_0067:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaShopUpgradeChessCardReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_444_default;
			__obf_state_444_0:
				((ZoneArenaShopUpgradeChessCardReq)(this)).InstanceId = (((ZoneArenaShopUpgradeChessCardReq)(other)).InstanceId);
				goto IL_003c;
			__obf_state_444_default:
				if (((ZoneArenaShopUpgradeChessCardReq)(other)).InstanceId != 0)
				{
					goto __obf_state_444_0;
				}
				goto IL_003c;
			__obf_state_444_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_444_2;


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
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneArenaShopUpgradeChessCardReq)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}

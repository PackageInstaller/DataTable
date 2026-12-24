namespace Vcm.Protocol
{
	public sealed class ZoneCultivateShopRefreshItemReq : IMessage<ZoneCultivateShopRefreshItemReq>, IMessage, IEquatable<ZoneCultivateShopRefreshItemReq>, IDeepCloneable<ZoneCultivateShopRefreshItemReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateShopRefreshItemReq> _parser = new MessageParser<ZoneCultivateShopRefreshItemReq>(() => new ZoneCultivateShopRefreshItemReq());

		private UnknownFieldSet _unknownFields;

		public const int InstanceIdFieldNumber = 1;

		private int instanceId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateShopRefreshItemReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1379296056), (-1379296121))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateShopRefreshItemReq.Descriptor;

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
		public ZoneCultivateShopRefreshItemReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopRefreshItemReq(ZoneCultivateShopRefreshItemReq other)
			: this()
		{
			instanceId_ = other.instanceId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopRefreshItemReq Clone()
		{
			return new ZoneCultivateShopRefreshItemReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateShopRefreshItemReq)(this)).Equals((ZoneCultivateShopRefreshItemReq)(other as ZoneCultivateShopRefreshItemReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateShopRefreshItemReq other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivateShopRefreshItemReq)(this)).InstanceId != ((ZoneCultivateShopRefreshItemReq)(other)).InstanceId) ? 2 : 0);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneCultivateShopRefreshItemReq)(this)).InstanceId.GetHashCode();
					goto IL_008c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateShopRefreshItemReq)(this)).InstanceId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008c;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (((ZoneCultivateShopRefreshItemReq)(this)).InstanceId != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateShopRefreshItemReq)(this)).InstanceId));
					break;
				}
				num = 1;
			}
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
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateShopRefreshItemReq)(this)).InstanceId))));
					goto IL_001e;
				default:
					num2 = 0;
					if (((ZoneCultivateShopRefreshItemReq)(this)).InstanceId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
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
		public void MergeFrom(ZoneCultivateShopRefreshItemReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_726_default;
			__obf_state_726_default:
				if (((ZoneCultivateShopRefreshItemReq)(other)).InstanceId != 0)
				{
					goto __obf_state_726_0;
				}
				goto IL_0059;
			__obf_state_726_0:
				((ZoneCultivateShopRefreshItemReq)(this)).InstanceId = (((ZoneCultivateShopRefreshItemReq)(other)).InstanceId);
				goto IL_0059;
			__obf_state_726_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_726_1;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						((ZoneCultivateShopRefreshItemReq)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}

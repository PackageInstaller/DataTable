namespace Vcm.Protocol
{
	public sealed class ZoneCultivateUpgradeChessCardReq : IMessage<ZoneCultivateUpgradeChessCardReq>, IMessage, IEquatable<ZoneCultivateUpgradeChessCardReq>, IDeepCloneable<ZoneCultivateUpgradeChessCardReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateUpgradeChessCardReq> _parser = new MessageParser<ZoneCultivateUpgradeChessCardReq>(() => new ZoneCultivateUpgradeChessCardReq());

		private UnknownFieldSet _unknownFields;

		public const int InstanceIdFieldNumber = 1;

		private int instanceId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateUpgradeChessCardReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[83];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateUpgradeChessCardReq.Descriptor;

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
		public ZoneCultivateUpgradeChessCardReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateUpgradeChessCardReq(ZoneCultivateUpgradeChessCardReq other)
			: this()
		{
			instanceId_ = other.instanceId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateUpgradeChessCardReq Clone()
		{
			return new ZoneCultivateUpgradeChessCardReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateUpgradeChessCardReq)(this)).Equals((ZoneCultivateUpgradeChessCardReq)(other as ZoneCultivateUpgradeChessCardReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateUpgradeChessCardReq other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 1 : 2);
					break;
				case 2:
					num = ((((ZoneCultivateUpgradeChessCardReq)(this)).InstanceId != ((ZoneCultivateUpgradeChessCardReq)(other)).InstanceId) ? 5 : 3);
					break;
				case 1:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateUpgradeChessCardReq)(this)).InstanceId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005f;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateUpgradeChessCardReq)(this)).InstanceId.GetHashCode()));
						goto IL_005f;
					}
					IL_005f:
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
						goto __obf_state_731_default;
			__obf_state_731_default:
				if (((ZoneCultivateUpgradeChessCardReq)(this)).InstanceId != 0)
				{
					goto __obf_state_731_1;
				}
				goto IL_0082;
			__obf_state_731_0:
				if (_unknownFields != null)
				{
					goto __obf_state_731_3;
				}
				return;
			__obf_state_731_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateUpgradeChessCardReq)(this)).InstanceId));
				goto IL_0082;
			__obf_state_731_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0082:
				goto __obf_state_731_0;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateUpgradeChessCardReq)(this)).InstanceId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0064;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateUpgradeChessCardReq)(this)).InstanceId))));
						goto IL_0064;
					}
					IL_0064:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateUpgradeChessCardReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_732_default;
			__obf_state_732_0:
				((ZoneCultivateUpgradeChessCardReq)(this)).InstanceId = (((ZoneCultivateUpgradeChessCardReq)(other)).InstanceId);
				goto IL_0053;
			__obf_state_732_default:
				if (((ZoneCultivateUpgradeChessCardReq)(other)).InstanceId != 0)
				{
					goto __obf_state_732_0;
				}
				goto IL_0053;
			__obf_state_732_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0053:
				goto __obf_state_732_2;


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
						((ZoneCultivateUpgradeChessCardReq)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

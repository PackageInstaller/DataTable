namespace Vcm.Protocol
{
	public sealed class ZoneVtuberIPCharacterUpgradeReq : IMessage<ZoneVtuberIPCharacterUpgradeReq>, IMessage, IEquatable<ZoneVtuberIPCharacterUpgradeReq>, IDeepCloneable<ZoneVtuberIPCharacterUpgradeReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberIPCharacterUpgradeReq> _parser = new MessageParser<ZoneVtuberIPCharacterUpgradeReq>(() => new ZoneVtuberIPCharacterUpgradeReq());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberIPCharacterUpgradeReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberIPCharacterUpgradeReq.Descriptor;

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUpgradeReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUpgradeReq(ZoneVtuberIPCharacterUpgradeReq other)
			: this()
		{
			vtuberIpId_ = other.vtuberIpId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUpgradeReq Clone()
		{
			return new ZoneVtuberIPCharacterUpgradeReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberIPCharacterUpgradeReq)(this)).Equals((ZoneVtuberIPCharacterUpgradeReq)(other as ZoneVtuberIPCharacterUpgradeReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberIPCharacterUpgradeReq other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneVtuberIPCharacterUpgradeReq)(this)).VtuberIpId != ((ZoneVtuberIPCharacterUpgradeReq)(other)).VtuberIpId) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 2 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((ZoneVtuberIPCharacterUpgradeReq)(this)).VtuberIpId.GetHashCode();
					goto IL_003e;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((ZoneVtuberIPCharacterUpgradeReq)(this)).VtuberIpId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_003e;
					}
					IL_003e:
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
						goto __obf_state_1150_default;
			__obf_state_1150_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1150_1;
				}
				return;
			__obf_state_1150_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1150_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberIPCharacterUpgradeReq)(this)).VtuberIpId));
				goto IL_0026;
			__obf_state_1150_default:
				{
					if (((ZoneVtuberIPCharacterUpgradeReq)(this)).VtuberIpId != 0)
					{
						goto __obf_state_1150_0;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_1150_3;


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
				default:
					num2 = 0;
					if (((ZoneVtuberIPCharacterUpgradeReq)(this)).VtuberIpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0041;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberIPCharacterUpgradeReq)(this)).VtuberIpId));
					goto IL_0041;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0041:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberIPCharacterUpgradeReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1151_default;
			__obf_state_1151_default:
				if (((ZoneVtuberIPCharacterUpgradeReq)(other)).VtuberIpId != 0)
				{
					goto __obf_state_1151_0;
				}
				goto IL_0025;
			__obf_state_1151_0:
				((ZoneVtuberIPCharacterUpgradeReq)(this)).VtuberIpId = (((ZoneVtuberIPCharacterUpgradeReq)(other)).VtuberIpId);
				goto IL_0025;
			__obf_state_1151_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_1151_2;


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
					case 0:
						((ZoneVtuberIPCharacterUpgradeReq)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneVtuberFavorRewardReq : IMessage<ZoneVtuberFavorRewardReq>, IMessage, IEquatable<ZoneVtuberFavorRewardReq>, IDeepCloneable<ZoneVtuberFavorRewardReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberFavorRewardReq> _parser = new MessageParser<ZoneVtuberFavorRewardReq>(() => new ZoneVtuberFavorRewardReq());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberFavorRewardReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-875938825), (1760768908))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberFavorRewardReq.Descriptor;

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
		public ZoneVtuberFavorRewardReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberFavorRewardReq(ZoneVtuberFavorRewardReq other)
			: this()
		{
			vtuberIpId_ = other.vtuberIpId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneVtuberFavorRewardReq Clone()
		{
			return new ZoneVtuberFavorRewardReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberFavorRewardReq)(this)).Equals((ZoneVtuberFavorRewardReq)(other as ZoneVtuberFavorRewardReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberFavorRewardReq other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneVtuberFavorRewardReq)(this)).VtuberIpId == ((ZoneVtuberFavorRewardReq)(other)).VtuberIpId) ? 2 : 4);
					break;
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 2:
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
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberFavorRewardReq)(this)).VtuberIpId.GetHashCode()));
					goto IL_0065;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					{
						num2 = 1;
						if (((ZoneVtuberFavorRewardReq)(this)).VtuberIpId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0065;
					}
					IL_0065:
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
						goto __obf_state_1175_default;
			__obf_state_1175_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1175_1;
				}
				return;
			__obf_state_1175_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberFavorRewardReq)(this)).VtuberIpId));
				goto IL_0067;
			__obf_state_1175_default:
				if (((ZoneVtuberFavorRewardReq)(this)).VtuberIpId != 0)
				{
					goto __obf_state_1175_3;
				}
				goto IL_0067;
			__obf_state_1175_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0067:
				goto __obf_state_1175_2;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberFavorRewardReq)(this)).VtuberIpId));
					goto IL_0099;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneVtuberFavorRewardReq)(this)).VtuberIpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0099;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0099:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberFavorRewardReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1176_default;
			__obf_state_1176_default:
				if (((ZoneVtuberFavorRewardReq)(other)).VtuberIpId != 0)
				{
					goto __obf_state_1176_0;
				}
				goto IL_0059;
			__obf_state_1176_0:
				((ZoneVtuberFavorRewardReq)(this)).VtuberIpId = (((ZoneVtuberFavorRewardReq)(other)).VtuberIpId);
				goto IL_0059;
			__obf_state_1176_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1176_2;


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
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((ZoneVtuberFavorRewardReq)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneGetBasicBannerReq : IMessage<ZoneGetBasicBannerReq>, IMessage, IEquatable<ZoneGetBasicBannerReq>, IDeepCloneable<ZoneGetBasicBannerReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGetBasicBannerReq> _parser = new MessageParser<ZoneGetBasicBannerReq>(() => new ZoneGetBasicBannerReq());

		private UnknownFieldSet _unknownFields;

		public const int BannerTypeFieldNumber = 1;

		private int bannerType_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGetBasicBannerReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[0x7D30D9B4 ^ 2100353423];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGetBasicBannerReq.Descriptor;

		[DebuggerNonUserCode]
		public int BannerType
		{
			get
			{
				return bannerType_;
			}
			set
			{
				bannerType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGetBasicBannerReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGetBasicBannerReq(ZoneGetBasicBannerReq other)
			: this()
		{
			bannerType_ = other.bannerType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGetBasicBannerReq Clone()
		{
			return new ZoneGetBasicBannerReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGetBasicBannerReq)(this)).Equals((ZoneGetBasicBannerReq)(other as ZoneGetBasicBannerReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGetBasicBannerReq other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneGetBasicBannerReq)(this)).BannerType != ((ZoneGetBasicBannerReq)(other)).BannerType) ? 0 : 5);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 1 : 4);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneGetBasicBannerReq)(this)).BannerType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005a;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= ((ZoneGetBasicBannerReq)(this)).BannerType.GetHashCode();
						goto IL_005a;
					}
					IL_005a:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (((ZoneGetBasicBannerReq)(this)).BannerType != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGetBasicBannerReq)(this)).BannerType));
					break;
				}
				num = 0;
			}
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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneGetBasicBannerReq)(this)).BannerType))));
					goto IL_0070;
				default:
					num2 = 0;
					if (((ZoneGetBasicBannerReq)(this)).BannerType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0070;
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
					IL_0070:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGetBasicBannerReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_580_default;
			__obf_state_580_default:
				if (((ZoneGetBasicBannerReq)(other)).BannerType != 0)
				{
					goto __obf_state_580_1;
				}
				goto IL_0059;
			__obf_state_580_1:
				((ZoneGetBasicBannerReq)(this)).BannerType = (((ZoneGetBasicBannerReq)(other)).BannerType);
				goto IL_0059;
			__obf_state_580_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_580_2;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneGetBasicBannerReq)(this)).BannerType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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

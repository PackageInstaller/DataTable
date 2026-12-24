namespace Vcm.Protocol
{
	public sealed class ZoneConnectInfo : IMessage<ZoneConnectInfo>, IMessage, IEquatable<ZoneConnectInfo>, IDeepCloneable<ZoneConnectInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneConnectInfo> _parser = new MessageParser<ZoneConnectInfo>(() => new ZoneConnectInfo());

		private UnknownFieldSet _unknownFields;

		public const int ZoneIdFieldNumber = 1;

		private int zoneId_;

		public const int ConnectInfoFieldNumber = 2;

		private static readonly FieldCodec<TconndConnectInfo> _repeated_connectInfo_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<TconndConnectInfo>)(TconndConnectInfo.Parser));

		private readonly RepeatedField<TconndConnectInfo> connectInfo_ = new RepeatedField<TconndConnectInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneConnectInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[68];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneConnectInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ZoneId
		{
			get
			{
				return zoneId_;
			}
			set
			{
				zoneId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<TconndConnectInfo> ConnectInfo => connectInfo_;

		[DebuggerNonUserCode]
		public ZoneConnectInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneConnectInfo(ZoneConnectInfo other)
			: this()
		{
			zoneId_ = other.zoneId_;
			connectInfo_ = ((RepeatedField<TconndConnectInfo>)(other.connectInfo_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneConnectInfo Clone()
		{
			return new ZoneConnectInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneConnectInfo)(this)).Equals((ZoneConnectInfo)(other as ZoneConnectInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneConnectInfo other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 7 : 6);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((ZoneConnectInfo)(this)).ZoneId != ((ZoneConnectInfo)(other)).ZoneId) ? 3 : 0);
					break;
				case 0:
					num = ((!((RepeatedField<TconndConnectInfo>)(connectInfo_)).Equals((RepeatedField<TconndConnectInfo>)(other.connectInfo_))) ? 2 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(1) != 0;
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
				case 0:
					num2 ^= ((ZoneConnectInfo)(this)).ZoneId.GetHashCode();
					goto IL_0079;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneConnectInfo)(this)).ZoneId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (connectInfo_.GetHashCode()));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0079:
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
						goto __obf_state_150_default;
			__obf_state_150_default:
				if (((ZoneConnectInfo)(this)).ZoneId != 0)
				{
					goto __obf_state_150_0;
				}
				goto IL_0080;
			__obf_state_150_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneConnectInfo)(this)).ZoneId));
				goto IL_0080;
			__obf_state_150_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_150_3:
				{
					((RepeatedField<TconndConnectInfo>)(connectInfo_)).WriteTo(ref output, (FieldCodec<TconndConnectInfo>)(_repeated_connectInfo_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_150_1;
					}
					return;
				}
			IL_0080:
				goto __obf_state_150_3;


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
					num2 += ((RepeatedField<TconndConnectInfo>)(connectInfo_)).CalculateSize((FieldCodec<TconndConnectInfo>)(_repeated_connectInfo_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneConnectInfo)(this)).ZoneId))));
					goto IL_0021;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneConnectInfo)(this)).ZoneId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0021;
					}
					IL_0021:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneConnectInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_151_default;
			__obf_state_151_0:
				((ZoneConnectInfo)(this)).ZoneId = (((ZoneConnectInfo)(other)).ZoneId);
				goto IL_0059;
			__obf_state_151_default:
				if (((ZoneConnectInfo)(other)).ZoneId != 0)
				{
					goto __obf_state_151_0;
				}
				goto IL_0059;
			__obf_state_151_1:
				{
					((RepeatedField<TconndConnectInfo>)(connectInfo_)).Add((IEnumerable<TconndConnectInfo>)(other.connectInfo_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_151_1;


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
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneConnectInfo)(this)).ZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 2:
						((RepeatedField<TconndConnectInfo>)(connectInfo_)).AddEntriesFrom(ref input, (FieldCodec<TconndConnectInfo>)(_repeated_connectInfo_codec));
						break;
					case 0:
						num = ((num2 == (uint)18) ? 2 : 4);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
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

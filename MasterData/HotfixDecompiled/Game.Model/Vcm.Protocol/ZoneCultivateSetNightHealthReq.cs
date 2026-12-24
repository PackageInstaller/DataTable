namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSetNightHealthReq : IMessage<ZoneCultivateSetNightHealthReq>, IMessage, IEquatable<ZoneCultivateSetNightHealthReq>, IDeepCloneable<ZoneCultivateSetNightHealthReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSetNightHealthReq> _parser = new MessageParser<ZoneCultivateSetNightHealthReq>(() => new ZoneCultivateSetNightHealthReq());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSetNightHealthReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[55];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSetNightHealthReq.Descriptor;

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
		public ZoneCultivateSetNightHealthReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSetNightHealthReq(ZoneCultivateSetNightHealthReq other)
			: this()
		{
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSetNightHealthReq Clone()
		{
			return new ZoneCultivateSetNightHealthReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSetNightHealthReq)(this)).Equals((ZoneCultivateSetNightHealthReq)(other as ZoneCultivateSetNightHealthReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSetNightHealthReq other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneCultivateSetNightHealthReq)(this)).IpId != ((ZoneCultivateSetNightHealthReq)(other)).IpId) ? 2 : 5);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((other != this) ? 0 : 3);
					break;
				case 5:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateSetNightHealthReq)(this)).IpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0063;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateSetNightHealthReq)(this)).IpId.GetHashCode()));
						goto IL_0063;
					}
					IL_0063:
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
						goto __obf_state_698_default;
			__obf_state_698_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_698_1:
				if (_unknownFields != null)
				{
					goto __obf_state_698_3;
				}
				return;
			__obf_state_698_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSetNightHealthReq)(this)).IpId));
				goto IL_007a;
			__obf_state_698_default:
				{
					if (((ZoneCultivateSetNightHealthReq)(this)).IpId != 0)
					{
						goto __obf_state_698_2;
					}
					goto IL_007a;
				}
			IL_007a:
				goto __obf_state_698_1;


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
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSetNightHealthReq)(this)).IpId))));
					goto IL_001e;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((ZoneCultivateSetNightHealthReq)(this)).IpId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_001e;
					}
					IL_001e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSetNightHealthReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_699_default;
			__obf_state_699_1:
				((ZoneCultivateSetNightHealthReq)(this)).IpId = (((ZoneCultivateSetNightHealthReq)(other)).IpId);
				goto IL_0054;
			__obf_state_699_default:
				if (((ZoneCultivateSetNightHealthReq)(other)).IpId != 0)
				{
					goto __obf_state_699_1;
				}
				goto IL_0054;
			__obf_state_699_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_699_2;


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
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((ZoneCultivateSetNightHealthReq)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

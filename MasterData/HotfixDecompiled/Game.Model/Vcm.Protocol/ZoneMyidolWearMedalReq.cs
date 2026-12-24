namespace Vcm.Protocol
{
	public sealed class ZoneMyidolWearMedalReq : IMessage<ZoneMyidolWearMedalReq>, IMessage, IEquatable<ZoneMyidolWearMedalReq>, IDeepCloneable<ZoneMyidolWearMedalReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMyidolWearMedalReq> _parser = new MessageParser<ZoneMyidolWearMedalReq>(() => new ZoneMyidolWearMedalReq());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int WearFieldNumber = 2;

		private bool wear_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolWearMedalReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolWearMedalReq.Descriptor;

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
		public bool Wear
		{
			get
			{
				return wear_;
			}
			set
			{
				wear_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolWearMedalReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMyidolWearMedalReq(ZoneMyidolWearMedalReq other)
			: this()
		{
			ipId_ = other.ipId_;
			wear_ = other.wear_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMyidolWearMedalReq Clone()
		{
			return new ZoneMyidolWearMedalReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolWearMedalReq)(this)).Equals((ZoneMyidolWearMedalReq)(other as ZoneMyidolWearMedalReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolWearMedalReq other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneMyidolWearMedalReq)(this)).Wear == ((ZoneMyidolWearMedalReq)(other)).Wear) ? 7 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneMyidolWearMedalReq)(this)).IpId != ((ZoneMyidolWearMedalReq)(other)).IpId) ? 6 : 0);
					break;
				case 2:
					num = ((other == this) ? 4 : 3);
					break;
				case 7:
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
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((ZoneMyidolWearMedalReq)(this)).Wear.GetHashCode();
					goto IL_0080;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					if (((ZoneMyidolWearMedalReq)(this)).Wear)
					{
						num = 2;
						continue;
					}
					goto IL_0080;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneMyidolWearMedalReq)(this)).IpId.GetHashCode()));
					goto IL_008b;
				default:
					{
						num2 = 1;
						if (((ZoneMyidolWearMedalReq)(this)).IpId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_008b;
					}
					IL_008b:
					num = 1;
					continue;
					IL_0080:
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
						goto __obf_state_1011_default;
			__obf_state_1011_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1011_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolWearMedalReq)(this)).IpId));
				goto IL_008f;
			__obf_state_1011_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneMyidolWearMedalReq)(this)).Wear ? ((byte)1) : ((byte)0))) != 0);
				goto IL_004f;
			__obf_state_1011_0:
				if (((ZoneMyidolWearMedalReq)(this)).Wear)
				{
					goto __obf_state_1011_5;
				}
				goto IL_004f;
			__obf_state_1011_default:
				if (((ZoneMyidolWearMedalReq)(this)).IpId != 0)
				{
					goto __obf_state_1011_2;
				}
				goto IL_008f;
			__obf_state_1011_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1011_1;
					}
					return;
				}
			IL_008f:
				goto __obf_state_1011_0;
			IL_004f:
				goto __obf_state_1011_3;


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
				case 2:
					if (((ZoneMyidolWearMedalReq)(this)).Wear)
					{
						num = 1;
						continue;
					}
					goto IL_0045;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneMyidolWearMedalReq)(this)).IpId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneMyidolWearMedalReq)(this)).IpId))));
					goto IL_002e;
				case 1:
					num2 += 2;
					goto IL_0045;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0045:
					num = 4;
					continue;
					IL_002e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMyidolWearMedalReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1012_default;
			__obf_state_1012_3:
				((ZoneMyidolWearMedalReq)(this)).Wear = ((((ZoneMyidolWearMedalReq)(other)).Wear ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0069;
			__obf_state_1012_0:
				if (((ZoneMyidolWearMedalReq)(other)).Wear)
				{
					goto __obf_state_1012_3;
				}
				goto IL_0069;
			__obf_state_1012_default:
				if (((ZoneMyidolWearMedalReq)(other)).IpId != 0)
				{
					goto __obf_state_1012_2;
				}
				goto IL_0045;
			__obf_state_1012_2:
				((ZoneMyidolWearMedalReq)(this)).IpId = (((ZoneMyidolWearMedalReq)(other)).IpId);
				goto IL_0045;
			__obf_state_1012_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0045:
				goto __obf_state_1012_0;
			IL_0069:
				goto __obf_state_1012_1;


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
						((ZoneMyidolWearMedalReq)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 4:
						((ZoneMyidolWearMedalReq)(this)).Wear = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 5 : 4);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

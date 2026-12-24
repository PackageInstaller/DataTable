namespace Vcm.Protocol
{
	public sealed class DirCSGetZoneRoleListReq : IMessage<DirCSGetZoneRoleListReq>, IMessage, IEquatable<DirCSGetZoneRoleListReq>, IDeepCloneable<DirCSGetZoneRoleListReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirCSGetZoneRoleListReq> _parser = new MessageParser<DirCSGetZoneRoleListReq>(() => new DirCSGetZoneRoleListReq());

		private UnknownFieldSet _unknownFields;

		public const int ZoneIdFieldNumber = 1;

		private int zoneId_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSGetZoneRoleListReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSGetZoneRoleListReq.Descriptor;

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
		public DirCSGetZoneRoleListReq()
		{
		}

		[DebuggerNonUserCode]
		public DirCSGetZoneRoleListReq(DirCSGetZoneRoleListReq other)
			: this()
		{
			zoneId_ = other.zoneId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirCSGetZoneRoleListReq Clone()
		{
			return new DirCSGetZoneRoleListReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSGetZoneRoleListReq)(this)).Equals((DirCSGetZoneRoleListReq)(other as DirCSGetZoneRoleListReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSGetZoneRoleListReq other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 0 : 4);
					break;
				case 4:
					num = ((((DirCSGetZoneRoleListReq)(this)).ZoneId == ((DirCSGetZoneRoleListReq)(other)).ZoneId) ? 3 : 5);
					break;
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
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
					if (((DirCSGetZoneRoleListReq)(this)).ZoneId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004b;
				case 1:
					num2 = ExprUtility.Xor((num2), (((DirCSGetZoneRoleListReq)(this)).ZoneId.GetHashCode()));
					goto IL_004b;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_004b:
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
						goto __obf_state_314_default;
			__obf_state_314_default:
				if (((DirCSGetZoneRoleListReq)(this)).ZoneId != 0)
				{
					goto __obf_state_314_2;
				}
				goto IL_0078;
			__obf_state_314_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_314_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirCSGetZoneRoleListReq)(this)).ZoneId));
				goto IL_0078;
			__obf_state_314_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_314_3;
					}
					return;
				}
			IL_0078:
				goto __obf_state_314_1;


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
				default:
					num2 = 0;
					if (((DirCSGetZoneRoleListReq)(this)).ZoneId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((DirCSGetZoneRoleListReq)(this)).ZoneId));
					goto IL_001e;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_001e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSGetZoneRoleListReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_315_default;
			__obf_state_315_default:
				if (((DirCSGetZoneRoleListReq)(other)).ZoneId != 0)
				{
					goto __obf_state_315_0;
				}
				goto IL_0059;
			__obf_state_315_0:
				((DirCSGetZoneRoleListReq)(this)).ZoneId = (((DirCSGetZoneRoleListReq)(other)).ZoneId);
				goto IL_0059;
			__obf_state_315_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_315_1;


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
					case 3:
						((DirCSGetZoneRoleListReq)(this)).ZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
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

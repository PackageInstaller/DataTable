namespace Vcm.Protocol
{
	public sealed class ZoneArenaTacticCardInfo : IMessage<ZoneArenaTacticCardInfo>, IMessage, IEquatable<ZoneArenaTacticCardInfo>, IDeepCloneable<ZoneArenaTacticCardInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaTacticCardInfo> _parser = new MessageParser<ZoneArenaTacticCardInfo>(() => new ZoneArenaTacticCardInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaTacticCardInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaTacticCardInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaTacticCardInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaTacticCardInfo(ZoneArenaTacticCardInfo other)
			: this()
		{
			id_ = other.id_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaTacticCardInfo Clone()
		{
			return new ZoneArenaTacticCardInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaTacticCardInfo)(this)).Equals((ZoneArenaTacticCardInfo)(other as ZoneArenaTacticCardInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaTacticCardInfo other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other != this) ? 3 : 5);
					break;
				case 3:
					num = ((((ZoneArenaTacticCardInfo)(this)).Id == ((ZoneArenaTacticCardInfo)(other)).Id) ? 2 : 4);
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
					num2 ^= ((ZoneArenaTacticCardInfo)(this)).Id.GetHashCode();
					goto IL_0063;
				default:
					num2 = 1;
					if (((ZoneArenaTacticCardInfo)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0063;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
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
						goto __obf_state_407_default;
			__obf_state_407_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaTacticCardInfo)(this)).Id));
				goto IL_0073;
			__obf_state_407_0:
				if (_unknownFields != null)
				{
					goto __obf_state_407_1;
				}
				return;
			__obf_state_407_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_407_default:
				{
					if (((ZoneArenaTacticCardInfo)(this)).Id != 0)
					{
						goto __obf_state_407_3;
					}
					goto IL_0073;
				}
			IL_0073:
				goto __obf_state_407_0;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneArenaTacticCardInfo)(this)).Id));
					goto IL_00b4;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneArenaTacticCardInfo)(this)).Id != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00b4;
					}
					IL_00b4:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaTacticCardInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_408_default;
			__obf_state_408_default:
				if (((ZoneArenaTacticCardInfo)(other)).Id != 0)
				{
					goto __obf_state_408_2;
				}
				goto IL_0058;
			__obf_state_408_2:
				((ZoneArenaTacticCardInfo)(this)).Id = (((ZoneArenaTacticCardInfo)(other)).Id);
				goto IL_0058;
			__obf_state_408_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_408_0;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 1:
						((ZoneArenaTacticCardInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class PlayerPhysicalInfo : IMessage<PlayerPhysicalInfo>, IMessage, IEquatable<PlayerPhysicalInfo>, IDeepCloneable<PlayerPhysicalInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerPhysicalInfo> _parser = new MessageParser<PlayerPhysicalInfo>(() => new PlayerPhysicalInfo());

		private UnknownFieldSet _unknownFields;

		public const int LastPhysicalTimeFieldNumber = 1;

		private long lastPhysicalTime_;

		public const int PhysicalFieldNumber = 2;

		private long physical_;

		public const int MaxPhysicalFieldNumber = 3;

		private int maxPhysical_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerPhysicalInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Vcm.Protocol.PlayerPhysicalInfo.Descriptor;

		[DebuggerNonUserCode]
		public long LastPhysicalTime
		{
			get
			{
				return lastPhysicalTime_;
			}
			set
			{
				lastPhysicalTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long Physical
		{
			get
			{
				return physical_;
			}
			set
			{
				physical_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxPhysical
		{
			get
			{
				return maxPhysical_;
			}
			set
			{
				maxPhysical_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerPhysicalInfo()
		{
		}

		[DebuggerNonUserCode]
		public PlayerPhysicalInfo(PlayerPhysicalInfo other)
			: this()
		{
			lastPhysicalTime_ = other.lastPhysicalTime_;
			physical_ = other.physical_;
			maxPhysical_ = other.maxPhysical_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerPhysicalInfo Clone()
		{
			return new PlayerPhysicalInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Vcm.Protocol.PlayerPhysicalInfo)(this)).Equals((Vcm.Protocol.PlayerPhysicalInfo)(other as PlayerPhysicalInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerPhysicalInfo other)
		{
			int num = ((other == null) ? 7 : 3);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 8:
					num = ((((Vcm.Protocol.PlayerPhysicalInfo)(this)).LastPhysicalTime == ((Vcm.Protocol.PlayerPhysicalInfo)(other)).LastPhysicalTime) ? 5 : 9);
					break;
				case 3:
					num = ((other != this) ? 8 : 1);
					break;
				case 6:
					num = ((((Vcm.Protocol.PlayerPhysicalInfo)(this)).MaxPhysical != ((Vcm.Protocol.PlayerPhysicalInfo)(other)).MaxPhysical) ? 0 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((((Vcm.Protocol.PlayerPhysicalInfo)(this)).Physical != ((Vcm.Protocol.PlayerPhysicalInfo)(other)).Physical) ? 2 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Xor((num2), (((Vcm.Protocol.PlayerPhysicalInfo)(this)).LastPhysicalTime.GetHashCode()));
					goto IL_00ed;
				case 0:
					num2 ^= ((Vcm.Protocol.PlayerPhysicalInfo)(this)).MaxPhysical.GetHashCode();
					goto IL_00d2;
				case 6:
					if (((Vcm.Protocol.PlayerPhysicalInfo)(this)).Physical != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_00f8;
				case 4:
					if (((Vcm.Protocol.PlayerPhysicalInfo)(this)).MaxPhysical != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00d2;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Vcm.Protocol.PlayerPhysicalInfo)(this)).Physical.GetHashCode()));
					goto IL_00f8;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Vcm.Protocol.PlayerPhysicalInfo)(this)).LastPhysicalTime != 0L)
						{
							num = 5;
							continue;
						}
						goto IL_00ed;
					}
					IL_00d2:
					num = 1;
					continue;
					IL_00ed:
					num = 6;
					continue;
					IL_00f8:
					num = 4;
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
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((Vcm.Protocol.PlayerPhysicalInfo)(this)).Physical != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_0031;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					return;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Vcm.Protocol.PlayerPhysicalInfo)(this)).MaxPhysical));
					goto IL_0058;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Vcm.Protocol.PlayerPhysicalInfo)(this)).Physical));
					goto IL_0031;
				case 6:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Vcm.Protocol.PlayerPhysicalInfo)(this)).LastPhysicalTime));
					break;
				case 1:
					if (((Vcm.Protocol.PlayerPhysicalInfo)(this)).MaxPhysical != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0058;
				default:
					{
						if (((Vcm.Protocol.PlayerPhysicalInfo)(this)).LastPhysicalTime != 0L)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0031:
					num = 1;
					continue;
					IL_0058:
					num = 3;
					continue;
				}
				num = 4;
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
				default:
					num2 = 0;
					if (((Vcm.Protocol.PlayerPhysicalInfo)(this)).LastPhysicalTime != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_0121;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Vcm.Protocol.PlayerPhysicalInfo)(this)).MaxPhysical))));
					goto IL_00af;
				case 7:
					if (((Vcm.Protocol.PlayerPhysicalInfo)(this)).MaxPhysical != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00af;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((Vcm.Protocol.PlayerPhysicalInfo)(this)).LastPhysicalTime))));
					goto IL_0121;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((Vcm.Protocol.PlayerPhysicalInfo)(this)).Physical));
					goto IL_015d;
				case 4:
					{
						if (((Vcm.Protocol.PlayerPhysicalInfo)(this)).Physical != 0L)
						{
							num = 2;
							continue;
						}
						goto IL_015d;
					}
					IL_015d:
					num = 7;
					continue;
					IL_0121:
					num = 4;
					continue;
					IL_00af:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerPhysicalInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_47_default;
			__obf_state_47_4:
				if (((Vcm.Protocol.PlayerPhysicalInfo)(other)).MaxPhysical != 0)
				{
					goto __obf_state_47_0;
				}
				goto IL_002f;
			__obf_state_47_0:
				((Vcm.Protocol.PlayerPhysicalInfo)(this)).MaxPhysical = (((Vcm.Protocol.PlayerPhysicalInfo)(other)).MaxPhysical);
				goto IL_002f;
			__obf_state_47_5:
				((Vcm.Protocol.PlayerPhysicalInfo)(this)).Physical = (((Vcm.Protocol.PlayerPhysicalInfo)(other)).Physical);
				goto IL_00d7;
			__obf_state_47_1:
				((Vcm.Protocol.PlayerPhysicalInfo)(this)).LastPhysicalTime = (((Vcm.Protocol.PlayerPhysicalInfo)(other)).LastPhysicalTime);
				goto IL_00c1;
			__obf_state_47_3:
				if (((Vcm.Protocol.PlayerPhysicalInfo)(other)).Physical != 0L)
				{
					goto __obf_state_47_5;
				}
				goto IL_00d7;
			__obf_state_47_default:
				if (((Vcm.Protocol.PlayerPhysicalInfo)(other)).LastPhysicalTime != 0L)
				{
					goto __obf_state_47_1;
				}
				goto IL_00c1;
			__obf_state_47_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_47_6;
			IL_00c1:
				goto __obf_state_47_3;
			IL_00d7:
				goto __obf_state_47_4;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Vcm.Protocol.PlayerPhysicalInfo)(this)).Physical = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 3:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 0);
						continue;
					case 1:
						((Vcm.Protocol.PlayerPhysicalInfo)(this)).LastPhysicalTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 0:
						((Vcm.Protocol.PlayerPhysicalInfo)(this)).MaxPhysical = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 3 : 6);
						continue;
					}
					break;
				}
			}
		}
	}
}

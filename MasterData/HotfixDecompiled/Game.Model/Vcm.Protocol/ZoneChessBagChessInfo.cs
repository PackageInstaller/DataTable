namespace Vcm.Protocol
{
	public sealed class ZoneChessBagChessInfo : IMessage<ZoneChessBagChessInfo>, IMessage, IEquatable<ZoneChessBagChessInfo>, IDeepCloneable<ZoneChessBagChessInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneChessBagChessInfo> _parser = new MessageParser<ZoneChessBagChessInfo>(() => new ZoneChessBagChessInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int LevelFieldNumber = 2;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChessBagChessInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleChessReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChessBagChessInfo.Descriptor;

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
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneChessBagChessInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChessBagChessInfo(ZoneChessBagChessInfo other)
			: this()
		{
			id_ = other.id_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneChessBagChessInfo Clone()
		{
			return new ZoneChessBagChessInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChessBagChessInfo)(this)).Equals((ZoneChessBagChessInfo)(other as ZoneChessBagChessInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChessBagChessInfo other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((other != this) ? 0 : 3);
					break;
				case 6:
					num = ((((ZoneChessBagChessInfo)(this)).Level != ((ZoneChessBagChessInfo)(other)).Level) ? 7 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneChessBagChessInfo)(this)).Id == ((ZoneChessBagChessInfo)(other)).Id) ? 6 : 1);
					break;
				case 1:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneChessBagChessInfo)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0097;
				case 0:
					if (((ZoneChessBagChessInfo)(this)).Level != 0)
					{
						num = 5;
						continue;
					}
					goto IL_008c;
				case 5:
					num2 ^= ((ZoneChessBagChessInfo)(this)).Level.GetHashCode();
					goto IL_008c;
				case 2:
					num2 ^= ((ZoneChessBagChessInfo)(this)).Id.GetHashCode();
					goto IL_0097;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0097:
					num = 0;
					continue;
					IL_008c:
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
						goto __obf_state_587_default;
			__obf_state_587_default:
				if (((ZoneChessBagChessInfo)(this)).Id != 0)
				{
					goto __obf_state_587_2;
				}
				goto IL_00b9;
			__obf_state_587_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_587_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneChessBagChessInfo)(this)).Id));
				goto IL_00b9;
			__obf_state_587_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneChessBagChessInfo)(this)).Level));
				goto IL_00dc;
			__obf_state_587_4:
				if (_unknownFields != null)
				{
					goto __obf_state_587_5;
				}
				return;
			__obf_state_587_0:
				{
					if (((ZoneChessBagChessInfo)(this)).Level != 0)
					{
						goto __obf_state_587_1;
					}
					goto IL_00dc;
				}
			IL_00b9:
				goto __obf_state_587_0;
			IL_00dc:
				goto __obf_state_587_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (((ZoneChessBagChessInfo)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0052;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneChessBagChessInfo)(this)).Level));
					goto IL_0052;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneChessBagChessInfo)(this)).Id));
					goto IL_006a;
				default:
					{
						num2 = 0;
						if (((ZoneChessBagChessInfo)(this)).Id != 0)
						{
							num = 0;
							continue;
						}
						goto IL_006a;
					}
					IL_006a:
					num = 2;
					continue;
					IL_0052:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChessBagChessInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_588_default;
			__obf_state_588_default:
				if (((ZoneChessBagChessInfo)(other)).Id != 0)
				{
					goto __obf_state_588_2;
				}
				goto IL_0040;
			__obf_state_588_1:
				if (((ZoneChessBagChessInfo)(other)).Level != 0)
				{
					goto __obf_state_588_4;
				}
				goto IL_0070;
			__obf_state_588_2:
				((ZoneChessBagChessInfo)(this)).Id = (((ZoneChessBagChessInfo)(other)).Id);
				goto IL_0040;
			__obf_state_588_4:
				((ZoneChessBagChessInfo)(this)).Level = (((ZoneChessBagChessInfo)(other)).Level);
				goto IL_0070;
			__obf_state_588_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0040:
				goto __obf_state_588_1;
			IL_0070:
				goto __obf_state_588_0;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((ZoneChessBagChessInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
						((ZoneChessBagChessInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 0);
						continue;
					case 0:
						num = ((num2 != (uint)16) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}

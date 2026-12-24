namespace Vcm.Protocol
{
	public sealed class ItemChessCardMsg : IMessage<ItemChessCardMsg>, IMessage, IEquatable<ItemChessCardMsg>, IDeepCloneable<ItemChessCardMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ItemChessCardMsg> _parser = new MessageParser<ItemChessCardMsg>(() => new ItemChessCardMsg());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int InstanceIdFieldNumber = 2;

		private int instanceId_;

		[DebuggerNonUserCode]
		public static MessageParser<ItemChessCardMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ItemChessCardMsg.Descriptor;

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
		public int InstanceId
		{
			get
			{
				return instanceId_;
			}
			set
			{
				instanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ItemChessCardMsg()
		{
		}

		[DebuggerNonUserCode]
		public ItemChessCardMsg(ItemChessCardMsg other)
			: this()
		{
			level_ = other.level_;
			instanceId_ = other.instanceId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ItemChessCardMsg Clone()
		{
			return new ItemChessCardMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ItemChessCardMsg)(this)).Equals((ItemChessCardMsg)(other as ItemChessCardMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ItemChessCardMsg other)
		{
			int num = ((other == null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
					num = ((((ItemChessCardMsg)(this)).InstanceId == ((ItemChessCardMsg)(other)).InstanceId) ? 3 : 5);
					break;
				case 4:
					num = ((other != this) ? 7 : 0);
					break;
				case 7:
					num = ((((ItemChessCardMsg)(this)).Level == ((ItemChessCardMsg)(other)).Level) ? 2 : 1);
					break;
				case 3:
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
					if (((ItemChessCardMsg)(this)).InstanceId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0031;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 ^= ((ItemChessCardMsg)(this)).InstanceId.GetHashCode();
					goto IL_0031;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ItemChessCardMsg)(this)).Level.GetHashCode()));
					goto IL_0058;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ItemChessCardMsg)(this)).Level != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0058;
					}
					IL_0058:
					num = 4;
					continue;
					IL_0031:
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
						goto __obf_state_66_default;
			__obf_state_66_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_66_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ItemChessCardMsg)(this)).Level));
				goto IL_00dc;
			__obf_state_66_2:
				if (((ItemChessCardMsg)(this)).InstanceId != 0)
				{
					goto __obf_state_66_1;
				}
				goto IL_0047;
			__obf_state_66_0:
				if (_unknownFields != null)
				{
					goto __obf_state_66_4;
				}
				return;
			__obf_state_66_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ItemChessCardMsg)(this)).InstanceId));
				goto IL_0047;
			__obf_state_66_default:
				{
					if (((ItemChessCardMsg)(this)).Level != 0)
					{
						goto __obf_state_66_5;
					}
					goto IL_00dc;
				}
			IL_00dc:
				goto __obf_state_66_2;
			IL_0047:
				goto __obf_state_66_0;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ItemChessCardMsg)(this)).InstanceId))));
					goto IL_0029;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ItemChessCardMsg)(this)).Level))));
					goto IL_009d;
				case 2:
					if (((ItemChessCardMsg)(this)).InstanceId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0029;
				default:
					{
						num2 = 0;
						if (((ItemChessCardMsg)(this)).Level != 0)
						{
							num = 5;
							continue;
						}
						goto IL_009d;
					}
					IL_009d:
					num = 2;
					continue;
					IL_0029:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ItemChessCardMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_67_default;
			__obf_state_67_0:
				((ItemChessCardMsg)(this)).Level = (((ItemChessCardMsg)(other)).Level);
				goto IL_0024;
			__obf_state_67_default:
				if (((ItemChessCardMsg)(other)).Level != 0)
				{
					goto __obf_state_67_0;
				}
				goto IL_0024;
			__obf_state_67_1:
				if (((ItemChessCardMsg)(other)).InstanceId != 0)
				{
					goto __obf_state_67_4;
				}
				goto IL_0051;
			__obf_state_67_4:
				((ItemChessCardMsg)(this)).InstanceId = (((ItemChessCardMsg)(other)).InstanceId);
				goto IL_0051;
			__obf_state_67_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_67_3;
			IL_0024:
				goto __obf_state_67_1;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 1:
						((ItemChessCardMsg)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)16) ? 4 : 5);
						continue;
					case 5:
						((ItemChessCardMsg)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

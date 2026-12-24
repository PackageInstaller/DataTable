namespace Vcm.Protocol
{
	public sealed class BuffTokenCountInfo : IMessage<BuffTokenCountInfo>, IMessage, IEquatable<BuffTokenCountInfo>, IDeepCloneable<BuffTokenCountInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<BuffTokenCountInfo> _parser = new MessageParser<BuffTokenCountInfo>(() => new BuffTokenCountInfo());

		private UnknownFieldSet _unknownFields;

		public const int BuffIdFieldNumber = 1;

		private int buffId_;

		public const int TriggerCountFieldNumber = 2;

		private int triggerCount_;

		[DebuggerNonUserCode]
		public static MessageParser<BuffTokenCountInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[116];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => BuffTokenCountInfo.Descriptor;

		[DebuggerNonUserCode]
		public int BuffId
		{
			get
			{
				return buffId_;
			}
			set
			{
				buffId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TriggerCount
		{
			get
			{
				return triggerCount_;
			}
			set
			{
				triggerCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BuffTokenCountInfo()
		{
		}

		[DebuggerNonUserCode]
		public BuffTokenCountInfo(BuffTokenCountInfo other)
			: this()
		{
			buffId_ = other.buffId_;
			triggerCount_ = other.triggerCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BuffTokenCountInfo Clone()
		{
			return new BuffTokenCountInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((BuffTokenCountInfo)(this)).Equals((BuffTokenCountInfo)(other as BuffTokenCountInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(BuffTokenCountInfo other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((BuffTokenCountInfo)(this)).TriggerCount != ((BuffTokenCountInfo)(other)).TriggerCount) ? 7 : 1);
					break;
				case 0:
					num = ((other == this) ? 4 : 6);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((BuffTokenCountInfo)(this)).BuffId == ((BuffTokenCountInfo)(other)).BuffId) ? 5 : 3);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((BuffTokenCountInfo)(this)).TriggerCount.GetHashCode()));
					goto IL_00d2;
				case 4:
					num2 ^= ((BuffTokenCountInfo)(this)).BuffId.GetHashCode();
					goto IL_005c;
				case 1:
					if (((BuffTokenCountInfo)(this)).TriggerCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d2;
				default:
					num2 = 1;
					if (((BuffTokenCountInfo)(this)).BuffId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_005c;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00d2:
					num = 2;
					continue;
					IL_005c:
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
						goto __obf_state_231_default;
			__obf_state_231_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_231_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BuffTokenCountInfo)(this)).BuffId));
				goto IL_003f;
			__obf_state_231_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BuffTokenCountInfo)(this)).TriggerCount));
				goto IL_00b8;
			__obf_state_231_0:
				if (((BuffTokenCountInfo)(this)).TriggerCount != 0)
				{
					goto __obf_state_231_4;
				}
				goto IL_00b8;
			__obf_state_231_3:
				if (_unknownFields != null)
				{
					goto __obf_state_231_2;
				}
				return;
			__obf_state_231_default:
				{
					if (((BuffTokenCountInfo)(this)).BuffId != 0)
					{
						goto __obf_state_231_1;
					}
					goto IL_003f;
				}
			IL_003f:
				goto __obf_state_231_0;
			IL_00b8:
				goto __obf_state_231_3;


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
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((BuffTokenCountInfo)(this)).BuffId))));
					goto IL_0082;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((BuffTokenCountInfo)(this)).TriggerCount))));
					goto IL_0107;
				default:
					num2 = 0;
					if (((BuffTokenCountInfo)(this)).BuffId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0082;
				case 5:
					if (((BuffTokenCountInfo)(this)).TriggerCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0107;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0082:
					num = 5;
					continue;
					IL_0107:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BuffTokenCountInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_232_default;
			__obf_state_232_2:
				((BuffTokenCountInfo)(this)).TriggerCount = (((BuffTokenCountInfo)(other)).TriggerCount);
				goto IL_009b;
			__obf_state_232_default:
				if (((BuffTokenCountInfo)(other)).BuffId != 0)
				{
					goto __obf_state_232_1;
				}
				goto IL_0071;
			__obf_state_232_1:
				((BuffTokenCountInfo)(this)).BuffId = (((BuffTokenCountInfo)(other)).BuffId);
				goto IL_0071;
			__obf_state_232_0:
				if (((BuffTokenCountInfo)(other)).TriggerCount != 0)
				{
					goto __obf_state_232_2;
				}
				goto IL_009b;
			__obf_state_232_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_232_4;
			IL_0071:
				goto __obf_state_232_0;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 5:
						((BuffTokenCountInfo)(this)).BuffId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((BuffTokenCountInfo)(this)).TriggerCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

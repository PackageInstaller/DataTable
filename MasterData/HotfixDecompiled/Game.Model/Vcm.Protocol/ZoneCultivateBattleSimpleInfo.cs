namespace Vcm.Protocol
{
	public sealed class ZoneCultivateBattleSimpleInfo : IMessage<ZoneCultivateBattleSimpleInfo>, IMessage, IEquatable<ZoneCultivateBattleSimpleInfo>, IDeepCloneable<ZoneCultivateBattleSimpleInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateBattleSimpleInfo> _parser = new MessageParser<ZoneCultivateBattleSimpleInfo>(() => new ZoneCultivateBattleSimpleInfo());

		private UnknownFieldSet _unknownFields;

		public const int RetryTimesUsedFieldNumber = 1;

		private int retryTimesUsed_;

		public const int RetryTimesLimitFieldNumber = 2;

		private int retryTimesLimit_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateBattleSimpleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[75];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateBattleSimpleInfo.Descriptor;

		[DebuggerNonUserCode]
		public int RetryTimesUsed
		{
			get
			{
				return retryTimesUsed_;
			}
			set
			{
				retryTimesUsed_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RetryTimesLimit
		{
			get
			{
				return retryTimesLimit_;
			}
			set
			{
				retryTimesLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateBattleSimpleInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateBattleSimpleInfo(ZoneCultivateBattleSimpleInfo other)
			: this()
		{
			retryTimesUsed_ = other.retryTimesUsed_;
			retryTimesLimit_ = other.retryTimesLimit_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateBattleSimpleInfo Clone()
		{
			return new ZoneCultivateBattleSimpleInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateBattleSimpleInfo)(this)).Equals((ZoneCultivateBattleSimpleInfo)(other as ZoneCultivateBattleSimpleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateBattleSimpleInfo other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 1:
					num = ((((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesUsed == ((ZoneCultivateBattleSimpleInfo)(other)).RetryTimesUsed) ? 0 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 3 : 1);
					break;
				case 0:
					num = ((((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesLimit == ((ZoneCultivateBattleSimpleInfo)(other)).RetryTimesLimit) ? 6 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesUsed.GetHashCode()));
					goto IL_002e;
				default:
					num2 = 1;
					if (((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesUsed != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 5:
					if (((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesLimit != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00dd;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesLimit.GetHashCode()));
						goto IL_00dd;
					}
					IL_002e:
					num = 5;
					continue;
					IL_00dd:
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
						goto __obf_state_722_default;
			__obf_state_722_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_722_default:
				if (((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesUsed != 0)
				{
					goto __obf_state_722_2;
				}
				goto IL_0054;
			__obf_state_722_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesUsed));
				goto IL_0054;
			__obf_state_722_1:
				if (((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesLimit != 0)
				{
					goto __obf_state_722_4;
				}
				goto IL_00ac;
			__obf_state_722_3:
				if (_unknownFields != null)
				{
					goto __obf_state_722_0;
				}
				return;
			__obf_state_722_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesLimit));
					goto IL_00ac;
				}
			IL_0054:
				goto __obf_state_722_1;
			IL_00ac:
				goto __obf_state_722_3;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesUsed));
					goto IL_0026;
				case 5:
					if (((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesLimit != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006b;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesUsed != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesLimit))));
						goto IL_006b;
					}
					IL_006b:
					num = 2;
					continue;
					IL_0026:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateBattleSimpleInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_723_default;
			__obf_state_723_1:
				((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesUsed = (((ZoneCultivateBattleSimpleInfo)(other)).RetryTimesUsed);
				goto IL_008c;
			__obf_state_723_default:
				if (((ZoneCultivateBattleSimpleInfo)(other)).RetryTimesUsed != 0)
				{
					goto __obf_state_723_1;
				}
				goto IL_008c;
			__obf_state_723_4:
				((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesLimit = (((ZoneCultivateBattleSimpleInfo)(other)).RetryTimesLimit);
				goto IL_0041;
			__obf_state_723_0:
				if (((ZoneCultivateBattleSimpleInfo)(other)).RetryTimesLimit != 0)
				{
					goto __obf_state_723_4;
				}
				goto IL_0041;
			__obf_state_723_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_723_2;
			IL_008c:
				goto __obf_state_723_0;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesUsed = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ZoneCultivateBattleSimpleInfo)(this)).RetryTimesLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)16) ? 1 : 2);
						continue;
					default:
						num = ((num2 == (uint)8) ? 4 : 5);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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

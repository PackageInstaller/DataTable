namespace Vcm.Protocol
{
	public sealed class LadderOpenTimeCfg : IMessage<LadderOpenTimeCfg>, IMessage, IEquatable<LadderOpenTimeCfg>, IDeepCloneable<LadderOpenTimeCfg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<LadderOpenTimeCfg> _parser = new MessageParser<LadderOpenTimeCfg>(() => new LadderOpenTimeCfg());

		private UnknownFieldSet _unknownFields;

		public const int LadderBeginHourFieldNumber = 1;

		private int ladderBeginHour_;

		public const int LadderEndHourFieldNumber = 2;

		private int ladderEndHour_;

		[DebuggerNonUserCode]
		public static MessageParser<LadderOpenTimeCfg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => LadderOpenTimeCfg.Descriptor;

		[DebuggerNonUserCode]
		public int LadderBeginHour
		{
			get
			{
				return ladderBeginHour_;
			}
			set
			{
				ladderBeginHour_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LadderEndHour
		{
			get
			{
				return ladderEndHour_;
			}
			set
			{
				ladderEndHour_ = value;
			}
		}

		[DebuggerNonUserCode]
		public LadderOpenTimeCfg()
		{
		}

		[DebuggerNonUserCode]
		public LadderOpenTimeCfg(LadderOpenTimeCfg other)
			: this()
		{
			ladderBeginHour_ = other.ladderBeginHour_;
			ladderEndHour_ = other.ladderEndHour_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public LadderOpenTimeCfg Clone()
		{
			return new LadderOpenTimeCfg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((LadderOpenTimeCfg)(this)).Equals((LadderOpenTimeCfg)(other as LadderOpenTimeCfg));
		}

		[DebuggerNonUserCode]
		public bool Equals(LadderOpenTimeCfg other)
		{
			int num = ((other == null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((LadderOpenTimeCfg)(this)).LadderEndHour != ((LadderOpenTimeCfg)(other)).LadderEndHour) ? 1 : 3);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((other != this) ? 7 : 5);
					break;
				case 7:
					num = ((((LadderOpenTimeCfg)(this)).LadderBeginHour != ((LadderOpenTimeCfg)(other)).LadderBeginHour) ? 4 : 2);
					break;
				case 3:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((LadderOpenTimeCfg)(this)).LadderBeginHour != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00cf;
				case 3:
					num2 = ExprUtility.Xor((num2), (((LadderOpenTimeCfg)(this)).LadderEndHour.GetHashCode()));
					goto IL_00e9;
				case 4:
					num2 = ExprUtility.Xor((num2), (((LadderOpenTimeCfg)(this)).LadderBeginHour.GetHashCode()));
					goto IL_00cf;
				case 2:
					{
						if (((LadderOpenTimeCfg)(this)).LadderEndHour != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00e9;
					}
					IL_00e9:
					num = 1;
					continue;
					IL_00cf:
					num = 2;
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
						goto __obf_state_487_default;
			__obf_state_487_default:
				if (((LadderOpenTimeCfg)(this)).LadderBeginHour != 0)
				{
					goto __obf_state_487_1;
				}
				goto IL_00f1;
			__obf_state_487_2:
				if (_unknownFields != null)
				{
					goto __obf_state_487_4;
				}
				return;
			__obf_state_487_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((LadderOpenTimeCfg)(this)).LadderEndHour));
				goto IL_0026;
			__obf_state_487_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((LadderOpenTimeCfg)(this)).LadderBeginHour));
				goto IL_00f1;
			__obf_state_487_0:
				if (((LadderOpenTimeCfg)(this)).LadderEndHour != 0)
				{
					goto __obf_state_487_3;
				}
				goto IL_0026;
			__obf_state_487_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0026:
				goto __obf_state_487_2;
			IL_00f1:
				goto __obf_state_487_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((LadderOpenTimeCfg)(this)).LadderEndHour))));
					goto IL_011a;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((LadderOpenTimeCfg)(this)).LadderBeginHour))));
					goto IL_00a4;
				case 0:
					if (((LadderOpenTimeCfg)(this)).LadderEndHour != 0)
					{
						num = 4;
						continue;
					}
					goto IL_011a;
				default:
					num2 = 0;
					if (((LadderOpenTimeCfg)(this)).LadderBeginHour != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a4;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00a4:
					num = 0;
					continue;
					IL_011a:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(LadderOpenTimeCfg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_488_default;
			__obf_state_488_4:
				if (((LadderOpenTimeCfg)(other)).LadderEndHour != 0)
				{
					goto __obf_state_488_3;
				}
				goto IL_0098;
			__obf_state_488_default:
				if (((LadderOpenTimeCfg)(other)).LadderBeginHour != 0)
				{
					goto __obf_state_488_0;
				}
				goto IL_006f;
			__obf_state_488_0:
				((LadderOpenTimeCfg)(this)).LadderBeginHour = (((LadderOpenTimeCfg)(other)).LadderBeginHour);
				goto IL_006f;
			__obf_state_488_3:
				((LadderOpenTimeCfg)(this)).LadderEndHour = (((LadderOpenTimeCfg)(other)).LadderEndHour);
				goto IL_0098;
			__obf_state_488_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_488_2;
			IL_006f:
				goto __obf_state_488_4;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 1:
						((LadderOpenTimeCfg)(this)).LadderEndHour = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 3);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 3:
						num = ((num2 != (uint)16) ? 0 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((LadderOpenTimeCfg)(this)).LadderBeginHour = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

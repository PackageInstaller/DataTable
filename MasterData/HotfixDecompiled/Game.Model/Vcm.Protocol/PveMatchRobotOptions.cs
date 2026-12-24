namespace Vcm.Protocol
{
	public sealed class PveMatchRobotOptions : IMessage<PveMatchRobotOptions>, IMessage, IEquatable<PveMatchRobotOptions>, IDeepCloneable<PveMatchRobotOptions>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PveMatchRobotOptions> _parser = new MessageParser<PveMatchRobotOptions>(() => new PveMatchRobotOptions());

		private UnknownFieldSet _unknownFields;

		public const int TimeFieldNumber = 1;

		private uint time_;

		public const int PlayerNumFieldNumber = 2;

		private uint playerNum_;

		[DebuggerNonUserCode]
		public static MessageParser<PveMatchRobotOptions> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PveMatchRobotOptions.Descriptor;

		[DebuggerNonUserCode]
		public uint Time
		{
			get
			{
				return time_;
			}
			set
			{
				time_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint PlayerNum
		{
			get
			{
				return playerNum_;
			}
			set
			{
				playerNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PveMatchRobotOptions()
		{
		}

		[DebuggerNonUserCode]
		public PveMatchRobotOptions(PveMatchRobotOptions other)
			: this()
		{
			time_ = other.time_;
			playerNum_ = other.playerNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PveMatchRobotOptions Clone()
		{
			return new PveMatchRobotOptions(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PveMatchRobotOptions)(this)).Equals((PveMatchRobotOptions)(other as PveMatchRobotOptions));
		}

		[DebuggerNonUserCode]
		public bool Equals(PveMatchRobotOptions other)
		{
			int num = ((other != null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((PveMatchRobotOptions)(this)).Time != ((PveMatchRobotOptions)(other)).Time) ? 5 : 4);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 0 : 1);
					break;
				case 4:
					num = ((((PveMatchRobotOptions)(this)).PlayerNum != ((PveMatchRobotOptions)(other)).PlayerNum) ? 3 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 ^= ((PveMatchRobotOptions)(this)).Time.GetHashCode();
					goto IL_0081;
				case 5:
					num2 = ExprUtility.Xor((num2), (((PveMatchRobotOptions)(this)).PlayerNum.GetHashCode()));
					goto IL_0051;
				case 2:
					if (((PveMatchRobotOptions)(this)).PlayerNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0051;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((PveMatchRobotOptions)(this)).Time != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0081;
					}
					IL_0051:
					num = 0;
					continue;
					IL_0081:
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
						goto __obf_state_98_default;
			__obf_state_98_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_98_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PveMatchRobotOptions)(this)).Time));
				goto IL_00b5;
			__obf_state_98_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PveMatchRobotOptions)(this)).PlayerNum));
				goto IL_00aa;
			__obf_state_98_default:
				if (((PveMatchRobotOptions)(this)).Time != 0)
				{
					goto __obf_state_98_4;
				}
				goto IL_00b5;
			__obf_state_98_2:
				if (_unknownFields != null)
				{
					goto __obf_state_98_1;
				}
				return;
			__obf_state_98_0:
				{
					if (((PveMatchRobotOptions)(this)).PlayerNum != 0)
					{
						goto __obf_state_98_5;
					}
					goto IL_00aa;
				}
			IL_00b5:
				goto __obf_state_98_0;
			IL_00aa:
				goto __obf_state_98_2;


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
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((PveMatchRobotOptions)(this)).Time));
					goto IL_0026;
				default:
					num2 = 0;
					if (((PveMatchRobotOptions)(this)).Time != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((PveMatchRobotOptions)(this)).PlayerNum));
					goto IL_00d4;
				case 2:
					if (((PveMatchRobotOptions)(this)).PlayerNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d4;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0026:
					num = 2;
					continue;
					IL_00d4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PveMatchRobotOptions other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_99_default;
			__obf_state_99_0:
				((PveMatchRobotOptions)(this)).PlayerNum = (((PveMatchRobotOptions)(other)).PlayerNum);
				goto IL_0069;
			__obf_state_99_default:
				if (((PveMatchRobotOptions)(other)).Time != 0)
				{
					goto __obf_state_99_3;
				}
				goto IL_0044;
			__obf_state_99_3:
				((PveMatchRobotOptions)(this)).Time = (((PveMatchRobotOptions)(other)).Time);
				goto IL_0044;
			__obf_state_99_4:
				if (((PveMatchRobotOptions)(other)).PlayerNum != 0)
				{
					goto __obf_state_99_0;
				}
				goto IL_0069;
			__obf_state_99_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0069:
				goto __obf_state_99_2;
			IL_0044:
				goto __obf_state_99_4;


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
					case 5:
						((PveMatchRobotOptions)(this)).PlayerNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 1 : 5);
						continue;
					case 2:
						((PveMatchRobotOptions)(this)).Time = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

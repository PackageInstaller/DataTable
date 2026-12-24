namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardCardInfo : IMessage<ZoneAssistCardCardInfo>, IMessage, IEquatable<ZoneAssistCardCardInfo>, IDeepCloneable<ZoneAssistCardCardInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardCardInfo> _parser = new MessageParser<ZoneAssistCardCardInfo>(() => new ZoneAssistCardCardInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int ExpFieldNumber = 3;

		private int exp_;

		public const int StarFieldNumber = 4;

		private int star_;

		public const int EnergyCountFieldNumber = 5;

		private int energyCount_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardCardInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardCardInfo.Descriptor;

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
		public int Exp
		{
			get
			{
				return exp_;
			}
			set
			{
				exp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Star
		{
			get
			{
				return star_;
			}
			set
			{
				star_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EnergyCount
		{
			get
			{
				return energyCount_;
			}
			set
			{
				energyCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardCardInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardCardInfo(ZoneAssistCardCardInfo other)
			: this()
		{
			id_ = other.id_;
			level_ = other.level_;
			exp_ = other.exp_;
			star_ = other.star_;
			energyCount_ = other.energyCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardCardInfo Clone()
		{
			return new ZoneAssistCardCardInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardCardInfo)(this)).Equals((ZoneAssistCardCardInfo)(other as ZoneAssistCardCardInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardCardInfo other)
		{
			int num = ((other != null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((ZoneAssistCardCardInfo)(this)).Id != ((ZoneAssistCardCardInfo)(other)).Id) ? 9 : 11);
					break;
				default:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 3 : 5);
					break;
				case 3:
					return (byte)(1) != 0;
				case 10:
					num = ((((ZoneAssistCardCardInfo)(this)).Exp != ((ZoneAssistCardCardInfo)(other)).Exp) ? 12 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((ZoneAssistCardCardInfo)(this)).EnergyCount != ((ZoneAssistCardCardInfo)(other)).EnergyCount) ? 0 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((ZoneAssistCardCardInfo)(this)).Level != ((ZoneAssistCardCardInfo)(other)).Level) ? 1 : 10);
					break;
				case 2:
					num = ((((ZoneAssistCardCardInfo)(this)).Star != ((ZoneAssistCardCardInfo)(other)).Star) ? 8 : 13);
					break;
				case 6:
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
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardCardInfo)(this)).Level.GetHashCode()));
					goto IL_0072;
				case 4:
					if (((ZoneAssistCardCardInfo)(this)).Exp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01ae;
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					num2 ^= ((ZoneAssistCardCardInfo)(this)).Star.GetHashCode();
					goto IL_0115;
				case 8:
					if (((ZoneAssistCardCardInfo)(this)).Star != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0115;
				case 10:
					num2 ^= ((ZoneAssistCardCardInfo)(this)).Id.GetHashCode();
					goto IL_0041;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardCardInfo)(this)).EnergyCount.GetHashCode()));
					goto IL_01a3;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					if (((ZoneAssistCardCardInfo)(this)).Level != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0072;
				case 11:
					if (((ZoneAssistCardCardInfo)(this)).EnergyCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01a3;
				default:
					num2 = 1;
					if (((ZoneAssistCardCardInfo)(this)).Id != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0041;
				case 1:
					{
						num2 ^= ((ZoneAssistCardCardInfo)(this)).Exp.GetHashCode();
						goto IL_01ae;
					}
					IL_0072:
					num = 4;
					continue;
					IL_01a3:
					num = 7;
					continue;
					IL_0041:
					num = 9;
					continue;
					IL_01ae:
					num = 8;
					continue;
					IL_0115:
					num = 11;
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
						goto __obf_state_452_default;
			__obf_state_452_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_452_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardCardInfo)(this)).Level));
				goto IL_0108;
			__obf_state_452_8:
				if (((ZoneAssistCardCardInfo)(this)).Star != 0)
				{
					goto __obf_state_452_6;
				}
				goto IL_01a3;
			__obf_state_452_10:
				if (((ZoneAssistCardCardInfo)(this)).EnergyCount != 0)
				{
					goto __obf_state_452_4;
				}
				goto IL_00fd;
			__obf_state_452_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardCardInfo)(this)).EnergyCount));
				goto IL_00fd;
			__obf_state_452_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardCardInfo)(this)).Star));
				goto IL_01a3;
			__obf_state_452_default:
				if (((ZoneAssistCardCardInfo)(this)).Id != 0)
				{
					goto __obf_state_452_7;
				}
				goto IL_01fd;
			__obf_state_452_5:
				if (_unknownFields != null)
				{
					goto __obf_state_452_2;
				}
				return;
			__obf_state_452_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardCardInfo)(this)).Id));
				goto IL_01fd;
			__obf_state_452_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardCardInfo)(this)).Exp));
				goto IL_00ae;
			__obf_state_452_9:
				if (((ZoneAssistCardCardInfo)(this)).Exp != 0)
				{
					goto __obf_state_452_1;
				}
				goto IL_00ae;
			__obf_state_452_3:
				{
					if (((ZoneAssistCardCardInfo)(this)).Level != 0)
					{
						goto __obf_state_452_0;
					}
					goto IL_0108;
				}
			IL_00ae:
				goto __obf_state_452_8;
			IL_01a3:
				goto __obf_state_452_10;
			IL_01fd:
				goto __obf_state_452_3;
			IL_0108:
				goto __obf_state_452_9;
			IL_00fd:
				goto __obf_state_452_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAssistCardCardInfo)(this)).Level))));
					goto IL_0070;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAssistCardCardInfo)(this)).Star))));
					goto IL_0078;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardCardInfo)(this)).Id));
					goto IL_00a1;
				case 3:
					if (((ZoneAssistCardCardInfo)(this)).EnergyCount != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0193;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneAssistCardCardInfo)(this)).Id != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a1;
				case 4:
					if (((ZoneAssistCardCardInfo)(this)).Exp != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01ee;
				case 8:
					if (((ZoneAssistCardCardInfo)(this)).Star != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0078;
				case 9:
					if (((ZoneAssistCardCardInfo)(this)).Level != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0070;
				case 10:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardCardInfo)(this)).Exp));
					goto IL_01ee;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardCardInfo)(this)).EnergyCount));
						goto IL_0193;
					}
					IL_00a1:
					num = 9;
					continue;
					IL_0078:
					num = 3;
					continue;
					IL_01ee:
					num = 8;
					continue;
					IL_0070:
					num = 4;
					continue;
					IL_0193:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardCardInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_453_default;
			__obf_state_453_9:
				((ZoneAssistCardCardInfo)(this)).Star = (((ZoneAssistCardCardInfo)(other)).Star);
				goto IL_00ec;
			__obf_state_453_8:
				if (((ZoneAssistCardCardInfo)(other)).Level != 0)
				{
					goto __obf_state_453_1;
				}
				goto IL_0084;
			__obf_state_453_1:
				((ZoneAssistCardCardInfo)(this)).Level = (((ZoneAssistCardCardInfo)(other)).Level);
				goto IL_0084;
			__obf_state_453_5:
				if (((ZoneAssistCardCardInfo)(other)).EnergyCount != 0)
				{
					goto __obf_state_453_7;
				}
				goto IL_014e;
			__obf_state_453_2:
				if (((ZoneAssistCardCardInfo)(other)).Exp != 0)
				{
					goto __obf_state_453_3;
				}
				goto IL_008f;
			__obf_state_453_default:
				if (((ZoneAssistCardCardInfo)(other)).Id != 0)
				{
					goto __obf_state_453_4;
				}
				goto IL_0131;
			__obf_state_453_7:
				((ZoneAssistCardCardInfo)(this)).EnergyCount = (((ZoneAssistCardCardInfo)(other)).EnergyCount);
				goto IL_014e;
			__obf_state_453_0:
				if (((ZoneAssistCardCardInfo)(other)).Star != 0)
				{
					goto __obf_state_453_9;
				}
				goto IL_00ec;
			__obf_state_453_4:
				((ZoneAssistCardCardInfo)(this)).Id = (((ZoneAssistCardCardInfo)(other)).Id);
				goto IL_0131;
			__obf_state_453_3:
				((ZoneAssistCardCardInfo)(this)).Exp = (((ZoneAssistCardCardInfo)(other)).Exp);
				goto IL_008f;
			__obf_state_453_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ec:
				goto __obf_state_453_5;
			IL_0131:
				goto __obf_state_453_8;
			IL_0084:
				goto __obf_state_453_2;
			IL_008f:
				goto __obf_state_453_0;
			IL_014e:
				goto __obf_state_453_10;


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
					case 8:
						((ZoneAssistCardCardInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneAssistCardCardInfo)(this)).Exp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 11 : 2);
						continue;
					case 0:
						((ZoneAssistCardCardInfo)(this)).EnergyCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((ZoneAssistCardCardInfo)(this)).Star = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)(24)) ? 3 : 12);
						continue;
					case 10:
						if (num2 == (uint)16)
						{
							num = 4;
							continue;
						}
						goto IL_0131;
					case 12:
						num = ((num2 == (uint)32) ? 6 : 9);
						continue;
					case 9:
						if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 0;
							continue;
						}
						goto IL_0131;
					case 4:
						((ZoneAssistCardCardInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						{
							num = ((num2 == (uint)8) ? 8 : 10);
							continue;
						}
						IL_0131:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}

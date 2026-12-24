namespace Cfg.Commoncondition
{
	public sealed class PressureInRange : IMessage<PressureInRange>, IMessage, IEquatable<PressureInRange>, IDeepCloneable<PressureInRange>, IBufferMessage
	{
		private static readonly MessageParser<PressureInRange> _parser = new MessageParser<PressureInRange>(() => new PressureInRange());

		private UnknownFieldSet _unknownFields;

		public const int MinFieldNumber = 1;

		private int min_;

		public const int MaxFieldNumber = 2;

		private int max_;

		[DebuggerNonUserCode]
		public static MessageParser<PressureInRange> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[37];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.PressureInRange.Descriptor;

		[DebuggerNonUserCode]
		public int Min
		{
			get
			{
				return min_;
			}
			set
			{
				min_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Max
		{
			get
			{
				return max_;
			}
			set
			{
				max_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PressureInRange()
		{
		}

		[DebuggerNonUserCode]
		public PressureInRange(PressureInRange other)
			: this()
		{
			min_ = other.min_;
			max_ = other.max_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PressureInRange Clone()
		{
			return new PressureInRange(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.PressureInRange)(this)).Equals((Cfg.Commoncondition.PressureInRange)(other as PressureInRange));
		}

		[DebuggerNonUserCode]
		public bool Equals(PressureInRange other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Commoncondition.PressureInRange)(this)).Min != ((Cfg.Commoncondition.PressureInRange)(other)).Min) ? 5 : 2);
					break;
				case 1:
					num = ((other == this) ? 4 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Commoncondition.PressureInRange)(this)).Max != ((Cfg.Commoncondition.PressureInRange)(other)).Max) ? 6 : 7);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.PressureInRange)(this)).Max.GetHashCode()));
					goto IL_00ca;
				case 2:
					if (((Cfg.Commoncondition.PressureInRange)(this)).Max != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ca;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.PressureInRange)(this)).Min != 0)
					{
						num = 3;
						continue;
					}
					goto IL_004a;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.PressureInRange)(this)).Min.GetHashCode()));
					goto IL_004a;
				case 0:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00ca:
					num = 5;
					continue;
					IL_004a:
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
						goto __obf_state_1244_default;
			__obf_state_1244_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.PressureInRange)(this)).Max));
				goto IL_009b;
			__obf_state_1244_0:
				if (((Cfg.Commoncondition.PressureInRange)(this)).Max != 0)
				{
					goto __obf_state_1244_1;
				}
				goto IL_009b;
			__obf_state_1244_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1244_2;
				}
				return;
			__obf_state_1244_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1244_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.PressureInRange)(this)).Min));
				goto IL_0060;
			__obf_state_1244_default:
				{
					if (((Cfg.Commoncondition.PressureInRange)(this)).Min != 0)
					{
						goto __obf_state_1244_3;
					}
					goto IL_0060;
				}
			IL_009b:
				goto __obf_state_1244_4;
			IL_0060:
				goto __obf_state_1244_0;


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
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.PressureInRange)(this)).Min != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006a;
				case 0:
					if (((Cfg.Commoncondition.PressureInRange)(this)).Max != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00cd;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.PressureInRange)(this)).Max))));
					goto IL_00cd;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.PressureInRange)(this)).Min));
						goto IL_006a;
					}
					IL_006a:
					num = 0;
					continue;
					IL_00cd:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PressureInRange other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1245_default;
			__obf_state_1245_2:
				if (((Cfg.Commoncondition.PressureInRange)(other)).Max != 0)
				{
					goto __obf_state_1245_3;
				}
				goto IL_0098;
			__obf_state_1245_default:
				if (((Cfg.Commoncondition.PressureInRange)(other)).Min != 0)
				{
					goto __obf_state_1245_4;
				}
				goto IL_0024;
			__obf_state_1245_3:
				((Cfg.Commoncondition.PressureInRange)(this)).Max = (((Cfg.Commoncondition.PressureInRange)(other)).Max);
				goto IL_0098;
			__obf_state_1245_4:
				((Cfg.Commoncondition.PressureInRange)(this)).Min = (((Cfg.Commoncondition.PressureInRange)(other)).Min);
				goto IL_0024;
			__obf_state_1245_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_1245_0;
			IL_0024:
				goto __obf_state_1245_2;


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
					case 0:
						((Cfg.Commoncondition.PressureInRange)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 5 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Commoncondition.PressureInRange)(this)).Min = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 5:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}

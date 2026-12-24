namespace Cfg.Cultivation
{
	public sealed class CCultivationPressureGrade : IMessage<CCultivationPressureGrade>, IMessage, IEquatable<CCultivationPressureGrade>, IDeepCloneable<CCultivationPressureGrade>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationPressureGrade> _parser = new MessageParser<CCultivationPressureGrade>(() => new CCultivationPressureGrade());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private EPressureGradeType iD_;

		public const int LimitFieldNumber = 2;

		private int limit_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationPressureGrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationPressureGrade.Descriptor;

		[DebuggerNonUserCode]
		public EPressureGradeType ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Limit
		{
			get
			{
				return limit_;
			}
			set
			{
				limit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationPressureGrade()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationPressureGrade(CCultivationPressureGrade other)
			: this()
		{
			iD_ = other.iD_;
			limit_ = other.limit_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationPressureGrade Clone()
		{
			return new CCultivationPressureGrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationPressureGrade)(this)).Equals((Cfg.Cultivation.CCultivationPressureGrade)(other as CCultivationPressureGrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationPressureGrade other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Cultivation.CCultivationPressureGrade)(this)).Limit == ((Cfg.Cultivation.CCultivationPressureGrade)(other)).Limit) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 1 : 2);
					break;
				case 1:
					num = ((((Cfg.Cultivation.CCultivationPressureGrade)(this)).ID == ((Cfg.Cultivation.CCultivationPressureGrade)(other)).ID) ? 6 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((Cfg.Cultivation.CCultivationPressureGrade)(this)).Limit != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00eb;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationPressureGrade)(this)).Limit.GetHashCode()));
					goto IL_00eb;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CCultivationPressureGrade)(this)).ID != EPressureGradeType.Low)
					{
						num = 3;
						continue;
					}
					goto IL_004e;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationPressureGrade)(this)).ID.GetHashCode()));
						goto IL_004e;
					}
					IL_004e:
					num = 5;
					continue;
					IL_00eb:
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
						goto __obf_state_949_default;
			__obf_state_949_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationPressureGrade)(this)).Limit));
				goto IL_00cd;
			__obf_state_949_4:
				if (((Cfg.Cultivation.CCultivationPressureGrade)(this)).Limit != 0)
				{
					goto __obf_state_949_1;
				}
				goto IL_00cd;
			__obf_state_949_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_949_default:
				if (((Cfg.Cultivation.CCultivationPressureGrade)(this)).ID != EPressureGradeType.Low)
				{
					goto __obf_state_949_3;
				}
				goto IL_0078;
			__obf_state_949_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CCultivationPressureGrade)(this)).ID));
				goto IL_0078;
			__obf_state_949_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_949_2;
					}
					return;
				}
			IL_00cd:
				goto __obf_state_949_0;
			IL_0078:
				goto __obf_state_949_4;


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
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CCultivationPressureGrade)(this)).ID));
					goto IL_0073;
				case 1:
					if (((Cfg.Cultivation.CCultivationPressureGrade)(this)).Limit != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006b;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CCultivationPressureGrade)(this)).ID != EPressureGradeType.Low)
					{
						num = 4;
						continue;
					}
					goto IL_0073;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationPressureGrade)(this)).Limit));
						goto IL_006b;
					}
					IL_006b:
					num = 5;
					continue;
					IL_0073:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationPressureGrade other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_950_default;
			__obf_state_950_0:
				if (((Cfg.Cultivation.CCultivationPressureGrade)(other)).Limit != 0)
				{
					goto __obf_state_950_2;
				}
				goto IL_002c;
			__obf_state_950_3:
				((Cfg.Cultivation.CCultivationPressureGrade)(this)).ID = (Cfg.Cultivation.EPressureGradeType)((int)((Cfg.Cultivation.CCultivationPressureGrade)(other)).ID);
				goto IL_0045;
			__obf_state_950_2:
				((Cfg.Cultivation.CCultivationPressureGrade)(this)).Limit = (((Cfg.Cultivation.CCultivationPressureGrade)(other)).Limit);
				goto IL_002c;
			__obf_state_950_default:
				if (((Cfg.Cultivation.CCultivationPressureGrade)(other)).ID != EPressureGradeType.Low)
				{
					goto __obf_state_950_3;
				}
				goto IL_0045;
			__obf_state_950_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_950_4;
			IL_0045:
				goto __obf_state_950_0;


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
					case 4:
						num = ((num2 != (uint)16) ? 1 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Cultivation.CCultivationPressureGrade)(this)).Limit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 5);
						continue;
					case 5:
						((Cfg.Cultivation.CCultivationPressureGrade)(this)).ID = (Cfg.Cultivation.EPressureGradeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Story
{
	public sealed class CAfterStoryCommandOpenCultivationSchedule : IMessage<CAfterStoryCommandOpenCultivationSchedule>, IMessage, IEquatable<CAfterStoryCommandOpenCultivationSchedule>, IDeepCloneable<CAfterStoryCommandOpenCultivationSchedule>, IBufferMessage
	{
		private static readonly MessageParser<CAfterStoryCommandOpenCultivationSchedule> _parser = new MessageParser<CAfterStoryCommandOpenCultivationSchedule>(() => new CAfterStoryCommandOpenCultivationSchedule());

		private UnknownFieldSet _unknownFields;

		public const int PositionIDFieldNumber = 1;

		private int positionID_;

		public const int Param2FieldNumber = 2;

		private int param2_;

		public const int Param3FieldNumber = 3;

		private int param3_;

		[DebuggerNonUserCode]
		public static MessageParser<CAfterStoryCommandOpenCultivationSchedule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.CAfterStoryCommandOpenCultivationSchedule.Descriptor;

		[DebuggerNonUserCode]
		public int PositionID
		{
			get
			{
				return positionID_;
			}
			set
			{
				positionID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Param2
		{
			get
			{
				return param2_;
			}
			set
			{
				param2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Param3
		{
			get
			{
				return param3_;
			}
			set
			{
				param3_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CAfterStoryCommandOpenCultivationSchedule()
		{
		}

		[DebuggerNonUserCode]
		public CAfterStoryCommandOpenCultivationSchedule(CAfterStoryCommandOpenCultivationSchedule other)
			: this()
		{
			positionID_ = other.positionID_;
			param2_ = other.param2_;
			param3_ = other.param3_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAfterStoryCommandOpenCultivationSchedule Clone()
		{
			return new CAfterStoryCommandOpenCultivationSchedule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Equals((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(other as CAfterStoryCommandOpenCultivationSchedule));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAfterStoryCommandOpenCultivationSchedule other)
		{
			int num = ((other != null) ? 9 : 5);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(1) != 0;
				case 7:
					num = ((((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID == ((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(other)).PositionID) ? 0 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2 != ((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(other)).Param2) ? 2 : 6);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((other == this) ? 8 : 7);
					break;
				case 6:
					num = ((((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3 == ((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(other)).Param3) ? 4 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				case 7:
					num2 ^= ((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID.GetHashCode();
					goto IL_009e;
				case 3:
					if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3 != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0117;
				default:
					num2 = 1;
					if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_009e;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3.GetHashCode()));
					goto IL_0117;
				case 6:
					if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2 != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00fc;
				case 1:
					num2 ^= ((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2.GetHashCode();
					goto IL_00fc;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_009e:
					num = 6;
					continue;
					IL_00fc:
					num = 3;
					continue;
					IL_0117:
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
						goto __obf_state_445_default;
			__obf_state_445_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3));
				goto IL_0094;
			__obf_state_445_5:
				if (_unknownFields != null)
				{
					goto __obf_state_445_3;
				}
				return;
			__obf_state_445_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID));
				goto IL_00c0;
			__obf_state_445_0:
				if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2 != 0)
				{
					goto __obf_state_445_1;
				}
				goto IL_00aa;
			__obf_state_445_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_445_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2));
				goto IL_00aa;
			__obf_state_445_6:
				if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3 != 0)
				{
					goto __obf_state_445_4;
				}
				goto IL_0094;
			__obf_state_445_default:
				{
					if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID != 0)
					{
						goto __obf_state_445_7;
					}
					goto IL_00c0;
				}
			IL_0094:
				goto __obf_state_445_5;
			IL_00aa:
				goto __obf_state_445_6;
			IL_00c0:
				goto __obf_state_445_0;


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
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2))));
					goto IL_0179;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3));
					goto IL_0116;
				case 5:
					if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0116;
				case 6:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0094;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID))))));
					goto IL_0094;
				case 4:
					{
						if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2 != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0179;
					}
					IL_0116:
					num = 6;
					continue;
					IL_0094:
					num = 4;
					continue;
					IL_0179:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAfterStoryCommandOpenCultivationSchedule other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_446_default;
			__obf_state_446_5:
				if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(other)).Param3 != 0)
				{
					goto __obf_state_446_0;
				}
				goto IL_00e9;
			__obf_state_446_3:
				((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2 = (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(other)).Param2);
				goto IL_0083;
			__obf_state_446_1:
				if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(other)).Param2 != 0)
				{
					goto __obf_state_446_3;
				}
				goto IL_0083;
			__obf_state_446_0:
				((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3 = (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(other)).Param3);
				goto IL_00e9;
			__obf_state_446_4:
				((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID = (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(other)).PositionID);
				goto IL_004c;
			__obf_state_446_default:
				if (((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(other)).PositionID != 0)
				{
					goto __obf_state_446_4;
				}
				goto IL_004c;
			__obf_state_446_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004c:
				goto __obf_state_446_1;
			IL_00e9:
				goto __obf_state_446_2;
			IL_0083:
				goto __obf_state_446_5;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)(24)) ? 6 : 0);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 5);
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}

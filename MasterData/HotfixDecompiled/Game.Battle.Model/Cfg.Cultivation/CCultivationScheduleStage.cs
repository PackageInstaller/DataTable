namespace Cfg.Cultivation
{
	public sealed class CCultivationScheduleStage : IMessage<CCultivationScheduleStage>, IMessage, IEquatable<CCultivationScheduleStage>, IDeepCloneable<CCultivationScheduleStage>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationScheduleStage> _parser = new MessageParser<CCultivationScheduleStage>(() => new CCultivationScheduleStage());

		private UnknownFieldSet _unknownFields;

		public const int StageFieldNumber = 1;

		private EScheduleStageType stage_;

		public const int StoryOnlyFieldNumber = 2;

		private int storyOnly_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationScheduleStage> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[36];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationScheduleStage.Descriptor;

		[DebuggerNonUserCode]
		public EScheduleStageType Stage
		{
			get
			{
				return stage_;
			}
			set
			{
				stage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryOnly
		{
			get
			{
				return storyOnly_;
			}
			set
			{
				storyOnly_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationScheduleStage()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationScheduleStage(CCultivationScheduleStage other)
			: this()
		{
			stage_ = other.stage_;
			storyOnly_ = other.storyOnly_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationScheduleStage Clone()
		{
			return new CCultivationScheduleStage(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationScheduleStage)(this)).Equals((CCultivationScheduleStage)(other as CCultivationScheduleStage));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationScheduleStage other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 2 : 7);
					break;
				case 6:
					num = ((((CCultivationScheduleStage)(this)).StoryOnly != ((CCultivationScheduleStage)(other)).StoryOnly) ? 4 : 3);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((CCultivationScheduleStage)(this)).Stage == ((CCultivationScheduleStage)(other)).Stage) ? 6 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 ^= ((CCultivationScheduleStage)(this)).Stage.GetHashCode();
					goto IL_00c5;
				case 0:
					if (((CCultivationScheduleStage)(this)).StoryOnly != 0)
					{
						num = 4;
						continue;
					}
					goto IL_003e;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CCultivationScheduleStage)(this)).StoryOnly.GetHashCode()));
					goto IL_003e;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((CCultivationScheduleStage)(this)).Stage != EScheduleStageType.EmptyPlaceholder)
						{
							num = 2;
							continue;
						}
						goto IL_00c5;
					}
					IL_00c5:
					num = 0;
					continue;
					IL_003e:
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
						goto __obf_state_973_default;
			__obf_state_973_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_973_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationScheduleStage)(this)).StoryOnly));
				goto IL_007e;
			__obf_state_973_2:
				if (((CCultivationScheduleStage)(this)).StoryOnly != 0)
				{
					goto __obf_state_973_1;
				}
				goto IL_007e;
			__obf_state_973_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationScheduleStage)(this)).Stage));
				goto IL_0076;
			__obf_state_973_default:
				if (((CCultivationScheduleStage)(this)).Stage != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_973_5;
				}
				goto IL_0076;
			__obf_state_973_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_973_4;
					}
					return;
				}
			IL_007e:
				goto __obf_state_973_0;
			IL_0076:
				goto __obf_state_973_2;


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
				default:
					num2 = 0;
					if (((CCultivationScheduleStage)(this)).Stage != EScheduleStageType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_0100;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CCultivationScheduleStage)(this)).Stage));
					goto IL_0100;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationScheduleStage)(this)).StoryOnly))));
					goto IL_0093;
				case 0:
					if (((CCultivationScheduleStage)(this)).StoryOnly != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0093;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0100:
					num = 0;
					continue;
					IL_0093:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationScheduleStage other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_974_default;
			__obf_state_974_2:
				((CCultivationScheduleStage)(this)).Stage = (Cfg.Cultivation.EScheduleStageType)((int)((CCultivationScheduleStage)(other)).Stage);
				goto IL_0086;
			__obf_state_974_1:
				if (((CCultivationScheduleStage)(other)).StoryOnly != 0)
				{
					goto __obf_state_974_4;
				}
				goto IL_0027;
			__obf_state_974_4:
				((CCultivationScheduleStage)(this)).StoryOnly = (((CCultivationScheduleStage)(other)).StoryOnly);
				goto IL_0027;
			__obf_state_974_default:
				if (((CCultivationScheduleStage)(other)).Stage != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_974_2;
				}
				goto IL_0086;
			__obf_state_974_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0086:
				goto __obf_state_974_1;
			IL_0027:
				goto __obf_state_974_0;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 == (uint)16) ? 5 : 1);
						continue;
					case 2:
						((CCultivationScheduleStage)(this)).Stage = (Cfg.Cultivation.EScheduleStageType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 5:
						((CCultivationScheduleStage)(this)).StoryOnly = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

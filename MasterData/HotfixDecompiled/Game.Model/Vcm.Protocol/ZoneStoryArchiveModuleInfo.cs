namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchiveModuleInfo : IMessage<ZoneStoryArchiveModuleInfo>, IMessage, IEquatable<ZoneStoryArchiveModuleInfo>, IDeepCloneable<ZoneStoryArchiveModuleInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchiveModuleInfo> _parser = new MessageParser<ZoneStoryArchiveModuleInfo>(() => new ZoneStoryArchiveModuleInfo());

		private UnknownFieldSet _unknownFields;

		public const int ModuleFieldNumber = 1;

		private int module_;

		public const int Para1FieldNumber = 2;

		private int para1_;

		public const int Para2FieldNumber = 3;

		private int para2_;

		public const int CurProgressFieldNumber = 4;

		private int curProgress_;

		public const int MaxProgressFieldNumber = 5;

		private int maxProgress_;

		public const int TaskStatusListFieldNumber = 11;

		private static readonly FieldCodec<StoryArchivePlotTaskStatus> _repeated_taskStatusList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<StoryArchivePlotTaskStatus>)(StoryArchivePlotTaskStatus.Parser));

		private readonly RepeatedField<StoryArchivePlotTaskStatus> taskStatusList_ = new RepeatedField<StoryArchivePlotTaskStatus>();

		public const int StoryIdStatusListFieldNumber = 12;

		private static readonly FieldCodec<ZoneStoryArchiveStoryIDStatus> _repeated_storyIdStatusList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<ZoneStoryArchiveStoryIDStatus>)(ZoneStoryArchiveStoryIDStatus.Parser));

		private readonly RepeatedField<ZoneStoryArchiveStoryIDStatus> storyIdStatusList_ = new RepeatedField<ZoneStoryArchiveStoryIDStatus>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchiveModuleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[92];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchiveModuleInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Module
		{
			get
			{
				return module_;
			}
			set
			{
				module_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Para1
		{
			get
			{
				return para1_;
			}
			set
			{
				para1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Para2
		{
			get
			{
				return para2_;
			}
			set
			{
				para2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurProgress
		{
			get
			{
				return curProgress_;
			}
			set
			{
				curProgress_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxProgress
		{
			get
			{
				return maxProgress_;
			}
			set
			{
				maxProgress_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<StoryArchivePlotTaskStatus> TaskStatusList => taskStatusList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneStoryArchiveStoryIDStatus> StoryIdStatusList => storyIdStatusList_;

		[DebuggerNonUserCode]
		public ZoneStoryArchiveModuleInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveModuleInfo(ZoneStoryArchiveModuleInfo other)
			: this()
		{
			module_ = other.module_;
			para1_ = other.para1_;
			para2_ = other.para2_;
			curProgress_ = other.curProgress_;
			maxProgress_ = other.maxProgress_;
			taskStatusList_ = ((RepeatedField<StoryArchivePlotTaskStatus>)(other.taskStatusList_)).Clone();
			storyIdStatusList_ = ((RepeatedField<ZoneStoryArchiveStoryIDStatus>)(other.storyIdStatusList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveModuleInfo Clone()
		{
			return new ZoneStoryArchiveModuleInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchiveModuleInfo)(this)).Equals((ZoneStoryArchiveModuleInfo)(other as ZoneStoryArchiveModuleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchiveModuleInfo other)
		{
			int num = ((other != null) ? 10 : 17);
			while (true)
			{
				switch (num)
				{
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!((RepeatedField<StoryArchivePlotTaskStatus>)(taskStatusList_)).Equals((RepeatedField<StoryArchivePlotTaskStatus>)(other.taskStatusList_))) ? 12 : 13);
					break;
				case 2:
					num = ((((ZoneStoryArchiveModuleInfo)(this)).Para2 != ((ZoneStoryArchiveModuleInfo)(other)).Para2) ? 11 : 1);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((ZoneStoryArchiveModuleInfo)(this)).Module == ((ZoneStoryArchiveModuleInfo)(other)).Module) ? 7 : 9);
					break;
				case 12:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 13:
					num = (((RepeatedField<ZoneStoryArchiveStoryIDStatus>)(storyIdStatusList_)).Equals((RepeatedField<ZoneStoryArchiveStoryIDStatus>)(other.storyIdStatusList_)) ? 8 : 5);
					break;
				case 7:
					num = ((((ZoneStoryArchiveModuleInfo)(this)).Para1 != ((ZoneStoryArchiveModuleInfo)(other)).Para1) ? 0 : 2);
					break;
				case 4:
					num = ((((ZoneStoryArchiveModuleInfo)(this)).MaxProgress == ((ZoneStoryArchiveModuleInfo)(other)).MaxProgress) ? 3 : 16);
					break;
				case 11:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 10:
					num = ((other == this) ? 14 : 15);
					break;
				case 9:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneStoryArchiveModuleInfo)(this)).CurProgress != ((ZoneStoryArchiveModuleInfo)(other)).CurProgress) ? 6 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					if (((ZoneStoryArchiveModuleInfo)(this)).Para2 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0041;
				case 8:
					num2 ^= taskStatusList_.GetHashCode();
					num2 ^= storyIdStatusList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 10:
					if (((ZoneStoryArchiveModuleInfo)(this)).Para1 != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0073;
				case 1:
					num2 ^= ((ZoneStoryArchiveModuleInfo)(this)).MaxProgress.GetHashCode();
					goto IL_0138;
				case 11:
					if (((ZoneStoryArchiveModuleInfo)(this)).MaxProgress != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0138;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneStoryArchiveModuleInfo)(this)).Module != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01c7;
				case 4:
					num2 ^= ((ZoneStoryArchiveModuleInfo)(this)).Para2.GetHashCode();
					goto IL_0041;
				case 5:
					if (((ZoneStoryArchiveModuleInfo)(this)).CurProgress != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0189;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneStoryArchiveModuleInfo)(this)).CurProgress.GetHashCode()));
					goto IL_0189;
				case 7:
					num2 ^= ((ZoneStoryArchiveModuleInfo)(this)).Module.GetHashCode();
					goto IL_01c7;
				case 6:
					{
						num2 ^= ((ZoneStoryArchiveModuleInfo)(this)).Para1.GetHashCode();
						goto IL_0073;
					}
					IL_0189:
					num = 11;
					continue;
					IL_0041:
					num = 5;
					continue;
					IL_01c7:
					num = 10;
					continue;
					IL_0138:
					num = 8;
					continue;
					IL_0073:
					num = 9;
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
						goto __obf_state_189_default;
			__obf_state_189_0:
				if (((ZoneStoryArchiveModuleInfo)(this)).Para2 != 0)
				{
					goto __obf_state_189_8;
				}
				goto IL_0041;
			__obf_state_189_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveModuleInfo)(this)).Module));
				goto IL_00ab;
			__obf_state_189_6:
				if (((ZoneStoryArchiveModuleInfo)(this)).CurProgress != 0)
				{
					goto __obf_state_189_1;
				}
				goto IL_00c5;
			__obf_state_189_9:
				if (((ZoneStoryArchiveModuleInfo)(this)).MaxProgress != 0)
				{
					goto __obf_state_189_4;
				}
				goto IL_0049;
			__obf_state_189_10:
				((RepeatedField<StoryArchivePlotTaskStatus>)(taskStatusList_)).WriteTo(ref output, (FieldCodec<StoryArchivePlotTaskStatus>)(_repeated_taskStatusList_codec));
				((RepeatedField<ZoneStoryArchiveStoryIDStatus>)(storyIdStatusList_)).WriteTo(ref output, (FieldCodec<ZoneStoryArchiveStoryIDStatus>)(_repeated_storyIdStatusList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_189_2;
				}
				return;
			__obf_state_189_3:
				if (((ZoneStoryArchiveModuleInfo)(this)).Para1 != 0)
				{
					goto __obf_state_189_5;
				}
				goto IL_0070;
			__obf_state_189_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveModuleInfo)(this)).Para2));
				goto IL_0041;
			__obf_state_189_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveModuleInfo)(this)).MaxProgress));
				goto IL_0049;
			__obf_state_189_default:
				if (((ZoneStoryArchiveModuleInfo)(this)).Module != 0)
				{
					goto __obf_state_189_7;
				}
				goto IL_00ab;
			__obf_state_189_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveModuleInfo)(this)).Para1));
				goto IL_0070;
			__obf_state_189_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_189_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveModuleInfo)(this)).CurProgress));
					goto IL_00c5;
				}
			IL_00c5:
				goto __obf_state_189_9;
			IL_0070:
				goto __obf_state_189_0;
			IL_00ab:
				goto __obf_state_189_3;
			IL_0049:
				goto __obf_state_189_10;
			IL_0041:
				goto __obf_state_189_6;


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
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveModuleInfo)(this)).Module));
					goto IL_0049;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveModuleInfo)(this)).Para2))));
					goto IL_01f6;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					if (((ZoneStoryArchiveModuleInfo)(this)).CurProgress != 0)
					{
						num = 5;
						continue;
					}
					goto IL_015c;
				case 3:
					if (((ZoneStoryArchiveModuleInfo)(this)).Para1 != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00dd;
				case 1:
					if (((ZoneStoryArchiveModuleInfo)(this)).MaxProgress != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01eb;
				case 4:
					if (((ZoneStoryArchiveModuleInfo)(this)).Para2 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01f6;
				default:
					num2 = 0;
					if (((ZoneStoryArchiveModuleInfo)(this)).Module != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0049;
				case 9:
					num2 = ExprUtility.Add((num2), (((RepeatedField<StoryArchivePlotTaskStatus>)(taskStatusList_)).CalculateSize((FieldCodec<StoryArchivePlotTaskStatus>)(_repeated_taskStatusList_codec))));
					num2 += ((RepeatedField<ZoneStoryArchiveStoryIDStatus>)(storyIdStatusList_)).CalculateSize((FieldCodec<ZoneStoryArchiveStoryIDStatus>)(_repeated_storyIdStatusList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveModuleInfo)(this)).Para1))));
					goto IL_00dd;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveModuleInfo)(this)).MaxProgress));
					goto IL_01eb;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveModuleInfo)(this)).CurProgress));
						goto IL_015c;
					}
					IL_015c:
					num = 1;
					continue;
					IL_01f6:
					num = 10;
					continue;
					IL_01eb:
					num = 9;
					continue;
					IL_00dd:
					num = 4;
					continue;
					IL_0049:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchiveModuleInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_190_default;
			__obf_state_190_7:
				if (((ZoneStoryArchiveModuleInfo)(other)).Para2 != 0)
				{
					goto __obf_state_190_5;
				}
				goto IL_016d;
			__obf_state_190_10:
				((ZoneStoryArchiveModuleInfo)(this)).CurProgress = (((ZoneStoryArchiveModuleInfo)(other)).CurProgress);
				goto IL_0097;
			__obf_state_190_1:
				if (((ZoneStoryArchiveModuleInfo)(other)).CurProgress != 0)
				{
					goto __obf_state_190_10;
				}
				goto IL_0097;
			__obf_state_190_9:
				if (((ZoneStoryArchiveModuleInfo)(other)).MaxProgress != 0)
				{
					goto __obf_state_190_8;
				}
				goto IL_0178;
			__obf_state_190_8:
				((ZoneStoryArchiveModuleInfo)(this)).MaxProgress = (((ZoneStoryArchiveModuleInfo)(other)).MaxProgress);
				goto IL_0178;
			__obf_state_190_0:
				if (((ZoneStoryArchiveModuleInfo)(other)).Para1 != 0)
				{
					goto __obf_state_190_2;
				}
				goto IL_004b;
			__obf_state_190_2:
				((ZoneStoryArchiveModuleInfo)(this)).Para1 = (((ZoneStoryArchiveModuleInfo)(other)).Para1);
				goto IL_004b;
			__obf_state_190_5:
				((ZoneStoryArchiveModuleInfo)(this)).Para2 = (((ZoneStoryArchiveModuleInfo)(other)).Para2);
				goto IL_016d;
			__obf_state_190_default:
				if (((ZoneStoryArchiveModuleInfo)(other)).Module != 0)
				{
					goto __obf_state_190_3;
				}
				goto IL_0115;
			__obf_state_190_3:
				((ZoneStoryArchiveModuleInfo)(this)).Module = (((ZoneStoryArchiveModuleInfo)(other)).Module);
				goto IL_0115;
			__obf_state_190_6:
				{
					((RepeatedField<StoryArchivePlotTaskStatus>)(taskStatusList_)).Add((IEnumerable<StoryArchivePlotTaskStatus>)(other.taskStatusList_));
					((RepeatedField<ZoneStoryArchiveStoryIDStatus>)(storyIdStatusList_)).Add((IEnumerable<ZoneStoryArchiveStoryIDStatus>)(other.storyIdStatusList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0115:
				goto __obf_state_190_0;
			IL_0097:
				goto __obf_state_190_9;
			IL_004b:
				goto __obf_state_190_7;
			IL_0178:
				goto __obf_state_190_6;
			IL_016d:
				goto __obf_state_190_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 12:
						num = ((num2 > (uint)(40)) ? 4 : 9);
						continue;
					case 14:
						((ZoneStoryArchiveModuleInfo)(this)).MaxProgress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 12 : 5);
						continue;
					case 5:
						num = ((num2 != (uint)8) ? 17 : 6);
						continue;
					case 7:
						if (num2 != (uint)98)
						{
							goto IL_0119;
						}
						num = 8;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						num = ((num2 != (uint)16) ? 13 : 10);
						continue;
					case 15:
						((ZoneStoryArchiveModuleInfo)(this)).CurProgress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if (num2 != (uint)(24))
						{
							goto IL_0119;
						}
						num = 16;
						continue;
					case 6:
						((ZoneStoryArchiveModuleInfo)(this)).Module = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((RepeatedField<ZoneStoryArchiveStoryIDStatus>)(storyIdStatusList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneStoryArchiveStoryIDStatus>)(_repeated_storyIdStatusList_codec));
						break;
					case 10:
						((ZoneStoryArchiveModuleInfo)(this)).Para1 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						num = ((num2 != (uint)90) ? 7 : 1);
						continue;
					case 11:
						if (num2 == (uint)(40))
						{
							num = 14;
							continue;
						}
						goto IL_0119;
					case 1:
						((RepeatedField<StoryArchivePlotTaskStatus>)(taskStatusList_)).AddEntriesFrom(ref input, (FieldCodec<StoryArchivePlotTaskStatus>)(_repeated_taskStatusList_codec));
						break;
					case 16:
						((ZoneStoryArchiveModuleInfo)(this)).Para2 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						{
							num = ((num2 == (uint)32) ? 15 : 11);
							continue;
						}
						IL_0119:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}

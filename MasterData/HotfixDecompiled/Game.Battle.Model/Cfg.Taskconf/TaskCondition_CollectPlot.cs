namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CollectPlot : IMessage<TaskCondition_CollectPlot>, IMessage, IEquatable<TaskCondition_CollectPlot>, IDeepCloneable<TaskCondition_CollectPlot>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CollectPlot> _parser = new MessageParser<TaskCondition_CollectPlot>(() => new TaskCondition_CollectPlot());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int TagListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_tagList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> tagList_ = new RepeatedField<int>();

		public const int IpidFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum ipid_;

		public const int ScriptIdFieldNumber = 4;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CollectPlot> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[47];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_CollectPlot.Descriptor;

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> TagList => tagList_;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum Ipid
		{
			get
			{
				return ipid_;
			}
			set
			{
				ipid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CollectPlot()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CollectPlot(TaskCondition_CollectPlot other)
			: this()
		{
			cnt_ = other.cnt_;
			tagList_ = ((RepeatedField<int>)(other.tagList_)).Clone();
			ipid_ = other.ipid_;
			scriptId_ = other.scriptId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CollectPlot Clone()
		{
			return new TaskCondition_CollectPlot(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Equals((Cfg.Taskconf.TaskCondition_CollectPlot)(other as TaskCondition_CollectPlot));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CollectPlot other)
		{
			int num = ((other == null) ? 1 : 9);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 6:
					num = (((RepeatedField<int>)(tagList_)).Equals((RepeatedField<int>)(other.tagList_)) ? 5 : 10);
					break;
				case 10:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).ScriptId != ((Cfg.Taskconf.TaskCondition_CollectPlot)(other)).ScriptId) ? 2 : 0);
					break;
				case 11:
					num = ((((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_CollectPlot)(other)).Cnt) ? 6 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Ipid != ((Cfg.Taskconf.TaskCondition_CollectPlot)(other)).Ipid) ? 3 : 8);
					break;
				case 9:
					num = ((other == this) ? 7 : 11);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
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
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Cnt.GetHashCode();
					goto IL_0031;
				case 5:
					num2 ^= tagList_.GetHashCode();
					if (((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 7;
						continue;
					}
					goto IL_006c;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).ScriptId.GetHashCode();
					goto IL_0110;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0110;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 7:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Ipid.GetHashCode();
						goto IL_006c;
					}
					IL_006c:
					num = 1;
					continue;
					IL_0110:
					num = 3;
					continue;
					IL_0031:
					num = 5;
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
						goto __obf_state_130_default;
			__obf_state_130_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_130_5:
				if (((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).ScriptId != 0)
				{
					goto __obf_state_130_6;
				}
				goto IL_00b1;
			__obf_state_130_1:
				if (_unknownFields != null)
				{
					goto __obf_state_130_3;
				}
				return;
			__obf_state_130_2:
				((RepeatedField<int>)(tagList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_tagList_codec));
				if (((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_130_7;
				}
				goto IL_0132;
			__obf_state_130_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Cnt));
				goto IL_004f;
			__obf_state_130_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Ipid));
				goto IL_0132;
			__obf_state_130_default:
				if (((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Cnt != 0)
				{
					goto __obf_state_130_4;
				}
				goto IL_004f;
			__obf_state_130_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).ScriptId));
					goto IL_00b1;
				}
			IL_004f:
				goto __obf_state_130_2;
			IL_0132:
				goto __obf_state_130_5;
			IL_00b1:
				goto __obf_state_130_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Ipid))))));
					goto IL_00c5;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0187;
				case 0:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Cnt));
					goto IL_0187;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).ScriptId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0166;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).ScriptId));
					goto IL_0166;
				case 1:
					{
						num2 += ((RepeatedField<int>)(tagList_)).CalculateSize((FieldCodec<int>)(_repeated_tagList_codec));
						if (((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 4;
							continue;
						}
						goto IL_00c5;
					}
					IL_00c5:
					num = 5;
					continue;
					IL_0187:
					num = 1;
					continue;
					IL_0166:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CollectPlot other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_131_default;
			__obf_state_131_3:
				((RepeatedField<int>)(tagList_)).Add((IEnumerable<int>)(other.tagList_));
				if (((Cfg.Taskconf.TaskCondition_CollectPlot)(other)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_131_2;
				}
				goto IL_00f7;
			__obf_state_131_6:
				((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_CollectPlot)(other)).Cnt);
				goto IL_0084;
			__obf_state_131_1:
				((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).ScriptId = (((Cfg.Taskconf.TaskCondition_CollectPlot)(other)).ScriptId);
				goto IL_002f;
			__obf_state_131_0:
				if (((Cfg.Taskconf.TaskCondition_CollectPlot)(other)).ScriptId != 0)
				{
					goto __obf_state_131_1;
				}
				goto IL_002f;
			__obf_state_131_default:
				if (((Cfg.Taskconf.TaskCondition_CollectPlot)(other)).Cnt != 0)
				{
					goto __obf_state_131_6;
				}
				goto IL_0084;
			__obf_state_131_2:
				((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Taskconf.TaskCondition_CollectPlot)(other)).Ipid);
				goto IL_00f7;
			__obf_state_131_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f7:
				goto __obf_state_131_0;
			IL_002f:
				goto __obf_state_131_5;
			IL_0084:
				goto __obf_state_131_3;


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
					case 3:
						if (num2 != (uint)18)
						{
							num = 10;
							continue;
						}
						goto IL_005b;
					case 6:
						((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 != (uint)(24)) ? 2 : 9);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 7:
						((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Taskconf.TaskCondition_CollectPlot)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 > (uint)16) ? 3 : 1);
						continue;
					case 4:
						((RepeatedField<int>)(tagList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_tagList_codec));
						break;
					case 2:
						if (num2 != (uint)32)
						{
							goto IL_0063;
						}
						num = 6;
						continue;
					case 1:
						num = ((num2 != (uint)8) ? 11 : 7);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						{
							if (num2 == (uint)16)
							{
								goto IL_005b;
							}
							goto IL_0063;
						}
						IL_0063:
						num = 0;
						continue;
						IL_005b:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}

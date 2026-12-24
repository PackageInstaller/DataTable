namespace Cfg.Task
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

		private int ipid_;

		public const int ScriptIdFieldNumber = 4;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CollectPlot> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[51];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_CollectPlot.Descriptor;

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
		public int Ipid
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
			return ((Cfg.Task.TaskCondition_CollectPlot)(this)).Equals((Cfg.Task.TaskCondition_CollectPlot)(other as TaskCondition_CollectPlot));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CollectPlot other)
		{
			int num = ((other != null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Task.TaskCondition_CollectPlot)(this)).Ipid == ((Cfg.Task.TaskCondition_CollectPlot)(other)).Ipid) ? 11 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<int>)(tagList_)).Equals((RepeatedField<int>)(other.tagList_))) ? 3 : 5);
					break;
				case 6:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Task.TaskCondition_CollectPlot)(this)).Cnt == ((Cfg.Task.TaskCondition_CollectPlot)(other)).Cnt) ? 1 : 6);
					break;
				case 8:
					return (byte)(1) != 0;
				case 10:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Task.TaskCondition_CollectPlot)(this)).ScriptId != ((Cfg.Task.TaskCondition_CollectPlot)(other)).ScriptId) ? 10 : 4);
					break;
				case 0:
					num = ((other == this) ? 8 : 9);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= ((Cfg.Task.TaskCondition_CollectPlot)(this)).Ipid.GetHashCode();
					goto IL_0130;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_CollectPlot)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_008a;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Task.TaskCondition_CollectPlot)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006f;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_CollectPlot)(this)).ScriptId.GetHashCode();
					goto IL_006f;
				case 2:
					num2 ^= tagList_.GetHashCode();
					if (((Cfg.Task.TaskCondition_CollectPlot)(this)).Ipid != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0130;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_CollectPlot)(this)).Cnt.GetHashCode()));
					goto IL_008a;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0130:
					num = 5;
					continue;
					IL_008a:
					num = 2;
					continue;
					IL_006f:
					num = 4;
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
						goto __obf_state_342_default;
			__obf_state_342_default:
				if (((Cfg.Task.TaskCondition_CollectPlot)(this)).Cnt != 0)
				{
					goto __obf_state_342_1;
				}
				goto IL_013a;
			__obf_state_342_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CollectPlot)(this)).Ipid));
				goto IL_0162;
			__obf_state_342_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CollectPlot)(this)).Cnt));
				goto IL_013a;
			__obf_state_342_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_342_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CollectPlot)(this)).ScriptId));
				goto IL_0145;
			__obf_state_342_0:
				if (_unknownFields != null)
				{
					goto __obf_state_342_3;
				}
				return;
			__obf_state_342_5:
				((RepeatedField<int>)(tagList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_tagList_codec));
				if (((Cfg.Task.TaskCondition_CollectPlot)(this)).Ipid != 0)
				{
					goto __obf_state_342_7;
				}
				goto IL_0162;
			__obf_state_342_6:
				{
					if (((Cfg.Task.TaskCondition_CollectPlot)(this)).ScriptId != 0)
					{
						goto __obf_state_342_4;
					}
					goto IL_0145;
				}
			IL_0162:
				goto __obf_state_342_6;
			IL_013a:
				goto __obf_state_342_5;
			IL_0145:
				goto __obf_state_342_0;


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
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CollectPlot)(this)).ScriptId))));
					goto IL_0181;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CollectPlot)(this)).Cnt));
					goto IL_0031;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CollectPlot)(this)).Ipid));
					goto IL_0074;
				case 6:
					num2 += ((RepeatedField<int>)(tagList_)).CalculateSize((FieldCodec<int>)(_repeated_tagList_codec));
					if (((Cfg.Task.TaskCondition_CollectPlot)(this)).Ipid != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0074;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_CollectPlot)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0031;
				case 3:
					{
						if (((Cfg.Task.TaskCondition_CollectPlot)(this)).ScriptId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0181;
					}
					IL_0031:
					num = 6;
					continue;
					IL_0074:
					num = 3;
					continue;
					IL_0181:
					num = 5;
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
						goto __obf_state_343_default;
			__obf_state_343_3:
				if (((Cfg.Task.TaskCondition_CollectPlot)(other)).ScriptId != 0)
				{
					goto __obf_state_343_5;
				}
				goto IL_00fd;
			__obf_state_343_2:
				((Cfg.Task.TaskCondition_CollectPlot)(this)).Cnt = (((Cfg.Task.TaskCondition_CollectPlot)(other)).Cnt);
				goto IL_006d;
			__obf_state_343_1:
				((RepeatedField<int>)(tagList_)).Add((IEnumerable<int>)(other.tagList_));
				if (((Cfg.Task.TaskCondition_CollectPlot)(other)).Ipid != 0)
				{
					goto __obf_state_343_0;
				}
				goto IL_0108;
			__obf_state_343_0:
				((Cfg.Task.TaskCondition_CollectPlot)(this)).Ipid = (((Cfg.Task.TaskCondition_CollectPlot)(other)).Ipid);
				goto IL_0108;
			__obf_state_343_default:
				if (((Cfg.Task.TaskCondition_CollectPlot)(other)).Cnt != 0)
				{
					goto __obf_state_343_2;
				}
				goto IL_006d;
			__obf_state_343_5:
				((Cfg.Task.TaskCondition_CollectPlot)(this)).ScriptId = (((Cfg.Task.TaskCondition_CollectPlot)(other)).ScriptId);
				goto IL_00fd;
			__obf_state_343_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00fd:
				goto __obf_state_343_6;
			IL_0108:
				goto __obf_state_343_3;
			IL_006d:
				goto __obf_state_343_1;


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
					case 10:
						((Cfg.Task.TaskCondition_CollectPlot)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						if (num2 == (uint)32)
						{
							num = 7;
							continue;
						}
						goto IL_019a;
					case 7:
						((Cfg.Task.TaskCondition_CollectPlot)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (num2 == (uint)16)
						{
							goto IL_0131;
						}
						goto IL_019a;
					case 5:
						num = ((num2 == (uint)(24)) ? 9 : 4);
						continue;
					case 9:
						((Cfg.Task.TaskCondition_CollectPlot)(this)).Ipid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 3 : 1);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((RepeatedField<int>)(tagList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_tagList_codec));
						break;
					case 1:
						num = ((num2 == (uint)8) ? 10 : 11);
						continue;
					case 3:
						{
							if (num2 != (uint)18)
							{
								num = 5;
								continue;
							}
							goto IL_0131;
						}
						IL_0131:
						num = 8;
						continue;
						IL_019a:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

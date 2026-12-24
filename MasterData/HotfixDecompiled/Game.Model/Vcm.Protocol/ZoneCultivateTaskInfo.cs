namespace Vcm.Protocol
{
	public sealed class ZoneCultivateTaskInfo : IMessage<ZoneCultivateTaskInfo>, IMessage, IEquatable<ZoneCultivateTaskInfo>, IDeepCloneable<ZoneCultivateTaskInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateTaskInfo> _parser = new MessageParser<ZoneCultivateTaskInfo>(() => new ZoneCultivateTaskInfo());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int TaskDataListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateTaskData> _repeated_taskDataList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateTaskData>)(ZoneCultivateTaskData.Parser));

		private readonly RepeatedField<ZoneCultivateTaskData> taskDataList_ = new RepeatedField<ZoneCultivateTaskData>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateTaskInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateTaskInfo.Descriptor;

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
		public RepeatedField<ZoneCultivateTaskData> TaskDataList => taskDataList_;

		[DebuggerNonUserCode]
		public ZoneCultivateTaskInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateTaskInfo(ZoneCultivateTaskInfo other)
			: this()
		{
			scriptId_ = other.scriptId_;
			taskDataList_ = ((RepeatedField<ZoneCultivateTaskData>)(other.taskDataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateTaskInfo Clone()
		{
			return new ZoneCultivateTaskInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateTaskInfo)(this)).Equals((ZoneCultivateTaskInfo)(other as ZoneCultivateTaskInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateTaskInfo other)
		{
			int num = ((other == null) ? 4 : 7);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((((ZoneCultivateTaskInfo)(this)).ScriptId == ((ZoneCultivateTaskInfo)(other)).ScriptId) ? 2 : 0);
					break;
				case 2:
					num = (((RepeatedField<ZoneCultivateTaskData>)(taskDataList_)).Equals((RepeatedField<ZoneCultivateTaskData>)(other.taskDataList_)) ? 3 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other != this) ? 6 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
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
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateTaskInfo)(this)).ScriptId.GetHashCode()));
					goto IL_005f;
				case 0:
					num2 ^= taskDataList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateTaskInfo)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005f;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_005f:
					num = 0;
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
						goto __obf_state_635_default;
			__obf_state_635_default:
				if (((ZoneCultivateTaskInfo)(this)).ScriptId != 0)
				{
					goto __obf_state_635_0;
				}
				goto IL_0055;
			__obf_state_635_1:
				((RepeatedField<ZoneCultivateTaskData>)(taskDataList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateTaskData>)(_repeated_taskDataList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_635_2;
				}
				return;
			__obf_state_635_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTaskInfo)(this)).ScriptId));
				goto IL_0055;
			__obf_state_635_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0055:
				goto __obf_state_635_1;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateTaskInfo)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ((RepeatedField<ZoneCultivateTaskData>)(taskDataList_)).CalculateSize((FieldCodec<ZoneCultivateTaskData>)(_repeated_taskDataList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateTaskInfo)(this)).ScriptId))));
						goto IL_0026;
					}
					IL_0026:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateTaskInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_636_default;
			__obf_state_636_0:
				((ZoneCultivateTaskInfo)(this)).ScriptId = (((ZoneCultivateTaskInfo)(other)).ScriptId);
				goto IL_0044;
			__obf_state_636_default:
				if (((ZoneCultivateTaskInfo)(other)).ScriptId != 0)
				{
					goto __obf_state_636_0;
				}
				goto IL_0044;
			__obf_state_636_1:
				{
					((RepeatedField<ZoneCultivateTaskData>)(taskDataList_)).Add((IEnumerable<ZoneCultivateTaskData>)(other.taskDataList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_636_1;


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
					case 0:
						((ZoneCultivateTaskInfo)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 0 : 4);
						continue;
					case 5:
						((RepeatedField<ZoneCultivateTaskData>)(taskDataList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateTaskData>)(_repeated_taskDataList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)18) ? 5 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}

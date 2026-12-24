namespace Cfg.Storyarchive
{
	public sealed class ProgressTask : IMessage<ProgressTask>, IMessage, IEquatable<ProgressTask>, IDeepCloneable<ProgressTask>, IBufferMessage
	{
		private static readonly MessageParser<ProgressTask> _parser = new MessageParser<ProgressTask>(() => new ProgressTask());

		private UnknownFieldSet _unknownFields;

		public const int ProgressFieldNumber = 1;

		private int progress_;

		public const int TaskIDFieldNumber = 2;

		private int taskID_;

		[DebuggerNonUserCode]
		public static MessageParser<ProgressTask> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.ProgressTask.Descriptor;

		[DebuggerNonUserCode]
		public int Progress
		{
			get
			{
				return progress_;
			}
			set
			{
				progress_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TaskID
		{
			get
			{
				return taskID_;
			}
			set
			{
				taskID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ProgressTask()
		{
		}

		[DebuggerNonUserCode]
		public ProgressTask(ProgressTask other)
			: this()
		{
			progress_ = other.progress_;
			taskID_ = other.taskID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ProgressTask Clone()
		{
			return new ProgressTask(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.ProgressTask)(this)).Equals((Cfg.Storyarchive.ProgressTask)(other as ProgressTask));
		}

		[DebuggerNonUserCode]
		public bool Equals(ProgressTask other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Storyarchive.ProgressTask)(this)).Progress == ((Cfg.Storyarchive.ProgressTask)(other)).Progress) ? 0 : 4);
					break;
				case 0:
					num = ((((Cfg.Storyarchive.ProgressTask)(this)).TaskID == ((Cfg.Storyarchive.ProgressTask)(other)).TaskID) ? 5 : 7);
					break;
				case 3:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 3 : 6);
					break;
				case 4:
					return (byte)(0) != 0;
				case 5:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Storyarchive.ProgressTask)(this)).Progress.GetHashCode();
					goto IL_0026;
				case 5:
					if (((Cfg.Storyarchive.ProgressTask)(this)).TaskID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b3;
				default:
					num2 = 1;
					if (((Cfg.Storyarchive.ProgressTask)(this)).Progress != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 2:
					{
						num2 ^= ((Cfg.Storyarchive.ProgressTask)(this)).TaskID.GetHashCode();
						goto IL_00b3;
					}
					IL_00b3:
					num = 1;
					continue;
					IL_0026:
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (((Cfg.Storyarchive.ProgressTask)(this)).Progress != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005f;
				case 0:
					if (((Cfg.Storyarchive.ProgressTask)(this)).TaskID != 0)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.ProgressTask)(this)).Progress));
					goto IL_005f;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.ProgressTask)(this)).TaskID));
					break;
				case 2:
					{
						((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
						return;
					}
					IL_005f:
					num = 0;
					continue;
				}
				num = 5;
			}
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
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.ProgressTask)(this)).TaskID));
					goto IL_00a9;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Storyarchive.ProgressTask)(this)).Progress != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ff;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.ProgressTask)(this)).Progress));
					goto IL_00ff;
				case 5:
					{
						if (((Cfg.Storyarchive.ProgressTask)(this)).TaskID != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00a9;
					}
					IL_00ff:
					num = 5;
					continue;
					IL_00a9:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ProgressTask other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_431_default;
			__obf_state_431_default:
				if (((Cfg.Storyarchive.ProgressTask)(other)).Progress != 0)
				{
					goto __obf_state_431_2;
				}
				goto IL_009b;
			__obf_state_431_1:
				if (((Cfg.Storyarchive.ProgressTask)(other)).TaskID != 0)
				{
					goto __obf_state_431_4;
				}
				goto IL_0090;
			__obf_state_431_2:
				((Cfg.Storyarchive.ProgressTask)(this)).Progress = (((Cfg.Storyarchive.ProgressTask)(other)).Progress);
				goto IL_009b;
			__obf_state_431_4:
				((Cfg.Storyarchive.ProgressTask)(this)).TaskID = (((Cfg.Storyarchive.ProgressTask)(other)).TaskID);
				goto IL_0090;
			__obf_state_431_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_431_1;
			IL_0090:
				goto __obf_state_431_0;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 1);
						continue;
					case 1:
						num = ((num2 != (uint)16) ? 2 : 4);
						continue;
					case 4:
						((Cfg.Storyarchive.ProgressTask)(this)).TaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Storyarchive.ProgressTask)(this)).Progress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}

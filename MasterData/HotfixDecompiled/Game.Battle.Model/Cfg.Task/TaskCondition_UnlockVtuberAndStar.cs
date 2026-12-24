namespace Cfg.Task
{
	public sealed class TaskCondition_UnlockVtuberAndStar : IMessage<TaskCondition_UnlockVtuberAndStar>, IMessage, IEquatable<TaskCondition_UnlockVtuberAndStar>, IDeepCloneable<TaskCondition_UnlockVtuberAndStar>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UnlockVtuberAndStar> _parser = new MessageParser<TaskCondition_UnlockVtuberAndStar>(() => new TaskCondition_UnlockVtuberAndStar());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int IpIdFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int StarFieldNumber = 3;

		private int star_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UnlockVtuberAndStar> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_UnlockVtuberAndStar.Descriptor;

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
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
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
		public TaskCondition_UnlockVtuberAndStar()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockVtuberAndStar(TaskCondition_UnlockVtuberAndStar other)
			: this()
		{
			cnt_ = other.cnt_;
			ipId_ = other.ipId_;
			star_ = other.star_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockVtuberAndStar Clone()
		{
			return new TaskCondition_UnlockVtuberAndStar(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Equals((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(other as TaskCondition_UnlockVtuberAndStar));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockVtuberAndStar other)
		{
			int num = ((other != null) ? 4 : 9);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Cnt != ((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(other)).Cnt) ? 0 : 8);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Star == ((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(other)).Star) ? 1 : 6);
					break;
				case 8:
					num = ((((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).IpId != ((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(other)).IpId) ? 7 : 5);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 2 : 3);
					break;
				case 1:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).IpId.GetHashCode();
					goto IL_0071;
				case 1:
					if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Star != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 6:
					if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_0071;
				case 7:
					num2 ^= ((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Cnt.GetHashCode();
					goto IL_0079;
				case 2:
					num2 ^= ((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Star.GetHashCode();
					goto IL_0039;
				default:
					{
						num2 = 1;
						if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Cnt != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0079;
					}
					IL_0071:
					num = 1;
					continue;
					IL_0079:
					num = 6;
					continue;
					IL_0039:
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
						goto __obf_state_261_default;
			__obf_state_261_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).IpId));
				goto IL_0039;
			__obf_state_261_0:
				if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Star != 0)
				{
					goto __obf_state_261_4;
				}
				goto IL_0095;
			__obf_state_261_2:
				if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_261_6;
				}
				goto IL_0039;
			__obf_state_261_1:
				if (_unknownFields != null)
				{
					goto __obf_state_261_3;
				}
				return;
			__obf_state_261_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_261_default:
				if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Cnt != 0)
				{
					goto __obf_state_261_7;
				}
				goto IL_00a0;
			__obf_state_261_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Star));
				goto IL_0095;
			__obf_state_261_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Cnt));
					goto IL_00a0;
				}
			IL_0039:
				goto __obf_state_261_0;
			IL_00a0:
				goto __obf_state_261_2;
			IL_0095:
				goto __obf_state_261_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Cnt));
					goto IL_0084;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_013f;
				case 2:
					if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Star != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0155;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Star));
					goto IL_0155;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0084;
				case 1:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).IpId))));
						goto IL_013f;
					}
					IL_0084:
					num = 0;
					continue;
					IL_0155:
					num = 4;
					continue;
					IL_013f:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_UnlockVtuberAndStar other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_262_default;
			__obf_state_262_5:
				((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Star = (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(other)).Star);
				goto IL_0094;
			__obf_state_262_0:
				((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(other)).IpId);
				goto IL_004a;
			__obf_state_262_1:
				if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(other)).Star != 0)
				{
					goto __obf_state_262_5;
				}
				goto IL_0094;
			__obf_state_262_6:
				((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Cnt = (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(other)).Cnt);
				goto IL_0089;
			__obf_state_262_default:
				if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(other)).Cnt != 0)
				{
					goto __obf_state_262_6;
				}
				goto IL_0089;
			__obf_state_262_4:
				if (((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_262_0;
				}
				goto IL_004a;
			__obf_state_262_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004a:
				goto __obf_state_262_1;
			IL_0089:
				goto __obf_state_262_4;
			IL_0094:
				goto __obf_state_262_2;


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
					case 6:
						((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						num = ((num2 == (uint)(24)) ? 2 : 4);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(this)).Star = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 6);
						continue;
					case 3:
						num = ((num2 == (uint)16) ? 0 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}

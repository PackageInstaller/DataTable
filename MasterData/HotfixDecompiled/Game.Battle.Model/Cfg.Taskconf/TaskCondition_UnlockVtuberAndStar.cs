namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Equals((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(other as TaskCondition_UnlockVtuberAndStar));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockVtuberAndStar other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(other)).Cnt) ? 2 : 6);
					break;
				case 6:
					num = ((((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).IpId == ((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(other)).IpId) ? 1 : 3);
					break;
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Star != ((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(other)).Star) ? 0 : 4);
					break;
				case 5:
					num = ((other == this) ? 9 : 8);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0123;
				case 7:
					num2 ^= ((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Cnt.GetHashCode();
					goto IL_009d;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Star != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0118;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Star.GetHashCode();
					goto IL_0118;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Cnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_009d;
				case 2:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).IpId.GetHashCode();
						goto IL_0123;
					}
					IL_0123:
					num = 4;
					continue;
					IL_0118:
					num = 0;
					continue;
					IL_009d:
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
						goto __obf_state_51_default;
			__obf_state_51_2:
				if (_unknownFields != null)
				{
					goto __obf_state_51_3;
				}
				return;
			__obf_state_51_6:
				if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Star != 0)
				{
					goto __obf_state_51_0;
				}
				goto IL_0126;
			__obf_state_51_1:
				if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_51_4;
				}
				goto IL_0060;
			__obf_state_51_default:
				if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Cnt != 0)
				{
					goto __obf_state_51_7;
				}
				goto IL_0144;
			__obf_state_51_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Cnt));
				goto IL_0144;
			__obf_state_51_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).IpId));
				goto IL_0060;
			__obf_state_51_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Star));
				goto IL_0126;
			__obf_state_51_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0144:
				goto __obf_state_51_1;
			IL_0126:
				goto __obf_state_51_2;
			IL_0060:
				goto __obf_state_51_6;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d0;
				case 6:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0156;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).IpId))));
					goto IL_0156;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Star != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0161;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Cnt))));
					goto IL_00d0;
				case 7:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Star));
						goto IL_0161;
					}
					IL_0161:
					num = 6;
					continue;
					IL_0156:
					num = 5;
					continue;
					IL_00d0:
					num = 1;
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
						goto __obf_state_52_default;
			__obf_state_52_default:
				if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(other)).Cnt != 0)
				{
					goto __obf_state_52_4;
				}
				goto IL_00ab;
			__obf_state_52_1:
				if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(other)).Star != 0)
				{
					goto __obf_state_52_6;
				}
				goto IL_005f;
			__obf_state_52_2:
				((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(other)).IpId);
				goto IL_0057;
			__obf_state_52_4:
				((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(other)).Cnt);
				goto IL_00ab;
			__obf_state_52_6:
				((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Star = (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(other)).Star);
				goto IL_005f;
			__obf_state_52_3:
				if (((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_52_2;
				}
				goto IL_0057;
			__obf_state_52_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0057:
				goto __obf_state_52_1;
			IL_00ab:
				goto __obf_state_52_3;
			IL_005f:
				goto __obf_state_52_5;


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
						((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Star = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 5);
						continue;
					case 0:
						((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 0);
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class PlayerVtuberPersonalStoryTaskItem : IMessage<PlayerVtuberPersonalStoryTaskItem>, IMessage, IEquatable<PlayerVtuberPersonalStoryTaskItem>, IDeepCloneable<PlayerVtuberPersonalStoryTaskItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberPersonalStoryTaskItem> _parser = new MessageParser<PlayerVtuberPersonalStoryTaskItem>(() => new PlayerVtuberPersonalStoryTaskItem());

		private UnknownFieldSet _unknownFields;

		public const int TaskIdFieldNumber = 1;

		private int taskId_;

		public const int CompleteFieldNumber = 2;

		private bool complete_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberPersonalStoryTaskItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[87];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberPersonalStoryTaskItem.Descriptor;

		[DebuggerNonUserCode]
		public int TaskId
		{
			get
			{
				return taskId_;
			}
			set
			{
				taskId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool Complete
		{
			get
			{
				return complete_;
			}
			set
			{
				complete_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberPersonalStoryTaskItem()
		{
		}

		[DebuggerNonUserCode]
		public PlayerVtuberPersonalStoryTaskItem(PlayerVtuberPersonalStoryTaskItem other)
			: this()
		{
			taskId_ = other.taskId_;
			complete_ = other.complete_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerVtuberPersonalStoryTaskItem Clone()
		{
			return new PlayerVtuberPersonalStoryTaskItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberPersonalStoryTaskItem)(this)).Equals((PlayerVtuberPersonalStoryTaskItem)(other as PlayerVtuberPersonalStoryTaskItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberPersonalStoryTaskItem other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((PlayerVtuberPersonalStoryTaskItem)(this)).Complete != ((PlayerVtuberPersonalStoryTaskItem)(other)).Complete) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((PlayerVtuberPersonalStoryTaskItem)(this)).TaskId != ((PlayerVtuberPersonalStoryTaskItem)(other)).TaskId) ? 4 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 6 : 7);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((PlayerVtuberPersonalStoryTaskItem)(this)).TaskId.GetHashCode();
					goto IL_0041;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((PlayerVtuberPersonalStoryTaskItem)(this)).Complete)
					{
						num = 5;
						continue;
					}
					goto IL_0083;
				default:
					num2 = 1;
					if (((PlayerVtuberPersonalStoryTaskItem)(this)).TaskId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0041;
				case 5:
					{
						num2 = ExprUtility.Xor((num2), (((PlayerVtuberPersonalStoryTaskItem)(this)).Complete.GetHashCode()));
						goto IL_0083;
					}
					IL_0041:
					num = 3;
					continue;
					IL_0083:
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
						goto __obf_state_181_default;
			__obf_state_181_3:
				if (((PlayerVtuberPersonalStoryTaskItem)(this)).Complete)
				{
					goto __obf_state_181_4;
				}
				goto IL_0045;
			__obf_state_181_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PlayerVtuberPersonalStoryTaskItem)(this)).Complete ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0045;
			__obf_state_181_default:
				if (((PlayerVtuberPersonalStoryTaskItem)(this)).TaskId != 0)
				{
					goto __obf_state_181_5;
				}
				goto IL_0075;
			__obf_state_181_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_181_2:
				if (_unknownFields != null)
				{
					goto __obf_state_181_0;
				}
				return;
			__obf_state_181_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberPersonalStoryTaskItem)(this)).TaskId));
					goto IL_0075;
				}
			IL_0045:
				goto __obf_state_181_2;
			IL_0075:
				goto __obf_state_181_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += 2;
					goto IL_00aa;
				case 3:
					if (((PlayerVtuberPersonalStoryTaskItem)(this)).Complete)
					{
						num = 1;
						continue;
					}
					goto IL_00aa;
				default:
					num2 = 0;
					if (((PlayerVtuberPersonalStoryTaskItem)(this)).TaskId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_007f;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberPersonalStoryTaskItem)(this)).TaskId));
						goto IL_007f;
					}
					IL_00aa:
					num = 0;
					continue;
					IL_007f:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberPersonalStoryTaskItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_182_default;
			__obf_state_182_3:
				((PlayerVtuberPersonalStoryTaskItem)(this)).Complete = ((((PlayerVtuberPersonalStoryTaskItem)(other)).Complete ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0061;
			__obf_state_182_4:
				((PlayerVtuberPersonalStoryTaskItem)(this)).TaskId = (((PlayerVtuberPersonalStoryTaskItem)(other)).TaskId);
				goto IL_0071;
			__obf_state_182_default:
				if (((PlayerVtuberPersonalStoryTaskItem)(other)).TaskId != 0)
				{
					goto __obf_state_182_4;
				}
				goto IL_0071;
			__obf_state_182_2:
				if (((PlayerVtuberPersonalStoryTaskItem)(other)).Complete)
				{
					goto __obf_state_182_3;
				}
				goto IL_0061;
			__obf_state_182_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0061:
				goto __obf_state_182_0;
			IL_0071:
				goto __obf_state_182_2;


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
					case 1:
						((PlayerVtuberPersonalStoryTaskItem)(this)).TaskId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 3 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 0:
						((PlayerVtuberPersonalStoryTaskItem)(this)).Complete = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}

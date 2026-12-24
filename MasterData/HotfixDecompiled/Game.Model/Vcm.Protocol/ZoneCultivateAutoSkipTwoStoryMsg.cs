namespace Vcm.Protocol
{
	public sealed class ZoneCultivateAutoSkipTwoStoryMsg : IMessage<ZoneCultivateAutoSkipTwoStoryMsg>, IMessage, IEquatable<ZoneCultivateAutoSkipTwoStoryMsg>, IDeepCloneable<ZoneCultivateAutoSkipTwoStoryMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateAutoSkipTwoStoryMsg> _parser = new MessageParser<ZoneCultivateAutoSkipTwoStoryMsg>(() => new ZoneCultivateAutoSkipTwoStoryMsg());

		private UnknownFieldSet _unknownFields;

		public const int StoryIdFieldNumber = 1;

		private int storyId_;

		public const int LogicIdFieldNumber = 2;

		private int logicId_;

		public const int InstanceIdFieldNumber = 3;

		private int instanceId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateAutoSkipTwoStoryMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1393431985), (-46309109))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateAutoSkipTwoStoryMsg.Descriptor;

		[DebuggerNonUserCode]
		public int StoryId
		{
			get
			{
				return storyId_;
			}
			set
			{
				storyId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LogicId
		{
			get
			{
				return logicId_;
			}
			set
			{
				logicId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InstanceId
		{
			get
			{
				return instanceId_;
			}
			set
			{
				instanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateAutoSkipTwoStoryMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateAutoSkipTwoStoryMsg(ZoneCultivateAutoSkipTwoStoryMsg other)
			: this()
		{
			storyId_ = other.storyId_;
			logicId_ = other.logicId_;
			instanceId_ = other.instanceId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateAutoSkipTwoStoryMsg Clone()
		{
			return new ZoneCultivateAutoSkipTwoStoryMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateAutoSkipTwoStoryMsg)(this)).Equals((ZoneCultivateAutoSkipTwoStoryMsg)(other as ZoneCultivateAutoSkipTwoStoryMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateAutoSkipTwoStoryMsg other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((ZoneCultivateAutoSkipTwoStoryMsg)(this)).StoryId != ((ZoneCultivateAutoSkipTwoStoryMsg)(other)).StoryId) ? 6 : 2);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 4 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneCultivateAutoSkipTwoStoryMsg)(this)).InstanceId != ((ZoneCultivateAutoSkipTwoStoryMsg)(other)).InstanceId) ? 9 : 3);
					break;
				case 2:
					num = ((((ZoneCultivateAutoSkipTwoStoryMsg)(this)).LogicId != ((ZoneCultivateAutoSkipTwoStoryMsg)(other)).LogicId) ? 8 : 0);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 4:
					num2 ^= ((ZoneCultivateAutoSkipTwoStoryMsg)(this)).StoryId.GetHashCode();
					goto IL_0031;
				case 3:
					if (((ZoneCultivateAutoSkipTwoStoryMsg)(this)).InstanceId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0051;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					if (((ZoneCultivateAutoSkipTwoStoryMsg)(this)).LogicId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ff;
				case 1:
					num2 ^= ((ZoneCultivateAutoSkipTwoStoryMsg)(this)).LogicId.GetHashCode();
					goto IL_00ff;
				case 7:
					num2 ^= ((ZoneCultivateAutoSkipTwoStoryMsg)(this)).InstanceId.GetHashCode();
					goto IL_0051;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneCultivateAutoSkipTwoStoryMsg)(this)).StoryId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0031;
					}
					IL_0031:
					num = 6;
					continue;
					IL_0051:
					num = 5;
					continue;
					IL_00ff:
					num = 3;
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
						goto __obf_state_758_default;
			__obf_state_758_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateAutoSkipTwoStoryMsg)(this)).StoryId));
				goto IL_013f;
			__obf_state_758_0:
				if (_unknownFields != null)
				{
					goto __obf_state_758_2;
				}
				return;
			__obf_state_758_default:
				if (((ZoneCultivateAutoSkipTwoStoryMsg)(this)).StoryId != 0)
				{
					goto __obf_state_758_4;
				}
				goto IL_013f;
			__obf_state_758_6:
				if (((ZoneCultivateAutoSkipTwoStoryMsg)(this)).LogicId != 0)
				{
					goto __obf_state_758_1;
				}
				goto IL_00a8;
			__obf_state_758_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateAutoSkipTwoStoryMsg)(this)).LogicId));
				goto IL_00a8;
			__obf_state_758_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_758_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateAutoSkipTwoStoryMsg)(this)).InstanceId));
				goto IL_0061;
			__obf_state_758_3:
				{
					if (((ZoneCultivateAutoSkipTwoStoryMsg)(this)).InstanceId != 0)
					{
						goto __obf_state_758_7;
					}
					goto IL_0061;
				}
			IL_0061:
				goto __obf_state_758_0;
			IL_013f:
				goto __obf_state_758_6;
			IL_00a8:
				goto __obf_state_758_3;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateAutoSkipTwoStoryMsg)(this)).StoryId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_007e;
				case 5:
					if (((ZoneCultivateAutoSkipTwoStoryMsg)(this)).LogicId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006e;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateAutoSkipTwoStoryMsg)(this)).StoryId));
					goto IL_007e;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateAutoSkipTwoStoryMsg)(this)).LogicId));
					goto IL_006e;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateAutoSkipTwoStoryMsg)(this)).InstanceId));
					goto IL_003b;
				case 6:
					if (((ZoneCultivateAutoSkipTwoStoryMsg)(this)).InstanceId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003b;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_003b:
					num = 3;
					continue;
					IL_007e:
					num = 5;
					continue;
					IL_006e:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateAutoSkipTwoStoryMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_759_default;
			__obf_state_759_0:
				if (((ZoneCultivateAutoSkipTwoStoryMsg)(other)).LogicId != 0)
				{
					goto __obf_state_759_5;
				}
				goto IL_002c;
			__obf_state_759_default:
				if (((ZoneCultivateAutoSkipTwoStoryMsg)(other)).StoryId != 0)
				{
					goto __obf_state_759_4;
				}
				goto IL_004b;
			__obf_state_759_5:
				((ZoneCultivateAutoSkipTwoStoryMsg)(this)).LogicId = (((ZoneCultivateAutoSkipTwoStoryMsg)(other)).LogicId);
				goto IL_002c;
			__obf_state_759_2:
				((ZoneCultivateAutoSkipTwoStoryMsg)(this)).InstanceId = (((ZoneCultivateAutoSkipTwoStoryMsg)(other)).InstanceId);
				goto IL_0058;
			__obf_state_759_4:
				((ZoneCultivateAutoSkipTwoStoryMsg)(this)).StoryId = (((ZoneCultivateAutoSkipTwoStoryMsg)(other)).StoryId);
				goto IL_004b;
			__obf_state_759_6:
				if (((ZoneCultivateAutoSkipTwoStoryMsg)(other)).InstanceId != 0)
				{
					goto __obf_state_759_2;
				}
				goto IL_0058;
			__obf_state_759_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_759_1;
			IL_002c:
				goto __obf_state_759_6;
			IL_004b:
				goto __obf_state_759_0;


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
					case 6:
						num = ((num2 == (uint)(24)) ? 0 : 7);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 3 : 6);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((ZoneCultivateAutoSkipTwoStoryMsg)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ZoneCultivateAutoSkipTwoStoryMsg)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneCultivateAutoSkipTwoStoryMsg)(this)).LogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

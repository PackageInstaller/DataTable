namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePlotBeginReq : IMessage<ZoneCultivatePlotBeginReq>, IMessage, IEquatable<ZoneCultivatePlotBeginReq>, IDeepCloneable<ZoneCultivatePlotBeginReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePlotBeginReq> _parser = new MessageParser<ZoneCultivatePlotBeginReq>(() => new ZoneCultivatePlotBeginReq());

		private UnknownFieldSet _unknownFields;

		public const int LogicInstanceIdFieldNumber = 1;

		private int logicInstanceId_;

		public const int StoryIdFieldNumber = 2;

		private int storyId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePlotBeginReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[104];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePlotBeginReq.Descriptor;

		[DebuggerNonUserCode]
		public int LogicInstanceId
		{
			get
			{
				return logicInstanceId_;
			}
			set
			{
				logicInstanceId_ = value;
			}
		}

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
		public ZoneCultivatePlotBeginReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotBeginReq(ZoneCultivatePlotBeginReq other)
			: this()
		{
			logicInstanceId_ = other.logicInstanceId_;
			storyId_ = other.storyId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotBeginReq Clone()
		{
			return new ZoneCultivatePlotBeginReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePlotBeginReq)(this)).Equals((ZoneCultivatePlotBeginReq)(other as ZoneCultivatePlotBeginReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePlotBeginReq other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneCultivatePlotBeginReq)(this)).LogicInstanceId == ((ZoneCultivatePlotBeginReq)(other)).LogicInstanceId) ? 5 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other == this) ? 6 : 1);
					break;
				case 5:
					num = ((((ZoneCultivatePlotBeginReq)(this)).StoryId != ((ZoneCultivatePlotBeginReq)(other)).StoryId) ? 7 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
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
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneCultivatePlotBeginReq)(this)).LogicInstanceId.GetHashCode();
					goto IL_0043;
				default:
					num2 = 1;
					if (((ZoneCultivatePlotBeginReq)(this)).LogicInstanceId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0043;
				case 5:
					if (((ZoneCultivatePlotBeginReq)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00bd;
				case 3:
					num2 ^= ((ZoneCultivatePlotBeginReq)(this)).StoryId.GetHashCode();
					goto IL_00bd;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0043:
					num = 5;
					continue;
					IL_00bd:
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
						goto __obf_state_762_default;
			__obf_state_762_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotBeginReq)(this)).LogicInstanceId));
				goto IL_00e5;
			__obf_state_762_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_762_4:
				if (_unknownFields != null)
				{
					goto __obf_state_762_2;
				}
				return;
			__obf_state_762_default:
				if (((ZoneCultivatePlotBeginReq)(this)).LogicInstanceId != 0)
				{
					goto __obf_state_762_1;
				}
				goto IL_00e5;
			__obf_state_762_5:
				if (((ZoneCultivatePlotBeginReq)(this)).StoryId != 0)
				{
					goto __obf_state_762_3;
				}
				goto IL_00a7;
			__obf_state_762_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotBeginReq)(this)).StoryId));
					goto IL_00a7;
				}
			IL_00a7:
				goto __obf_state_762_4;
			IL_00e5:
				goto __obf_state_762_5;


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
				case 5:
					if (((ZoneCultivatePlotBeginReq)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0084;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotBeginReq)(this)).LogicInstanceId))));
					goto IL_0026;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivatePlotBeginReq)(this)).LogicInstanceId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotBeginReq)(this)).StoryId))));
					goto IL_0084;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0084:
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
		public void MergeFrom(ZoneCultivatePlotBeginReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_763_default;
			__obf_state_763_1:
				if (((ZoneCultivatePlotBeginReq)(other)).StoryId != 0)
				{
					goto __obf_state_763_0;
				}
				goto IL_009b;
			__obf_state_763_2:
				((ZoneCultivatePlotBeginReq)(this)).LogicInstanceId = (((ZoneCultivatePlotBeginReq)(other)).LogicInstanceId);
				goto IL_0029;
			__obf_state_763_default:
				if (((ZoneCultivatePlotBeginReq)(other)).LogicInstanceId != 0)
				{
					goto __obf_state_763_2;
				}
				goto IL_0029;
			__obf_state_763_0:
				((ZoneCultivatePlotBeginReq)(this)).StoryId = (((ZoneCultivatePlotBeginReq)(other)).StoryId);
				goto IL_009b;
			__obf_state_763_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_763_4;
			IL_0029:
				goto __obf_state_763_1;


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
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 1);
						continue;
					case 5:
						num = ((num2 != (uint)16) ? 0 : 3);
						continue;
					case 3:
						((ZoneCultivatePlotBeginReq)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ZoneCultivatePlotBeginReq)(this)).LogicInstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

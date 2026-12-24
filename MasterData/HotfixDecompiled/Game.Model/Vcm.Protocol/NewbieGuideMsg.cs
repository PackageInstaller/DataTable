namespace Vcm.Protocol
{
	public sealed class NewbieGuideMsg : IMessage<NewbieGuideMsg>, IMessage, IEquatable<NewbieGuideMsg>, IDeepCloneable<NewbieGuideMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<NewbieGuideMsg> _parser = new MessageParser<NewbieGuideMsg>(() => new NewbieGuideMsg());

		private UnknownFieldSet _unknownFields;

		public const int GuideIdFieldNumber = 1;

		private int guideId_;

		public const int StepFieldNumber = 2;

		private int step_;

		public const int IsCompleteFieldNumber = 3;

		private int isComplete_;

		[DebuggerNonUserCode]
		public static MessageParser<NewbieGuideMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => NewbieGuideMsg.Descriptor;

		[DebuggerNonUserCode]
		public int GuideId
		{
			get
			{
				return guideId_;
			}
			set
			{
				guideId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Step
		{
			get
			{
				return step_;
			}
			set
			{
				step_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsComplete
		{
			get
			{
				return isComplete_;
			}
			set
			{
				isComplete_ = value;
			}
		}

		[DebuggerNonUserCode]
		public NewbieGuideMsg()
		{
		}

		[DebuggerNonUserCode]
		public NewbieGuideMsg(NewbieGuideMsg other)
			: this()
		{
			guideId_ = other.guideId_;
			step_ = other.step_;
			isComplete_ = other.isComplete_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public NewbieGuideMsg Clone()
		{
			return new NewbieGuideMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((NewbieGuideMsg)(this)).Equals((NewbieGuideMsg)(other as NewbieGuideMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(NewbieGuideMsg other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 0:
					num = ((((NewbieGuideMsg)(this)).Step != ((NewbieGuideMsg)(other)).Step) ? 6 : 2);
					break;
				case 2:
					num = ((((NewbieGuideMsg)(this)).IsComplete == ((NewbieGuideMsg)(other)).IsComplete) ? 8 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 4 : 9);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((NewbieGuideMsg)(this)).GuideId != ((NewbieGuideMsg)(other)).GuideId) ? 3 : 0);
					break;
				case 7:
					return (byte)(0) != 0;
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
					num2 ^= ((NewbieGuideMsg)(this)).Step.GetHashCode();
					goto IL_0108;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					if (((NewbieGuideMsg)(this)).IsComplete != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0137;
				case 5:
					if (((NewbieGuideMsg)(this)).Step != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0108;
				default:
					num2 = 1;
					if (((NewbieGuideMsg)(this)).GuideId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0031;
				case 4:
					num2 ^= ((NewbieGuideMsg)(this)).IsComplete.GetHashCode();
					goto IL_0137;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((NewbieGuideMsg)(this)).GuideId.GetHashCode()));
						goto IL_0031;
					}
					IL_0108:
					num = 6;
					continue;
					IL_0031:
					num = 5;
					continue;
					IL_0137:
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
						goto __obf_state_48_default;
			__obf_state_48_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_48_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((NewbieGuideMsg)(this)).Step));
				goto IL_00d6;
			__obf_state_48_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((NewbieGuideMsg)(this)).GuideId));
				goto IL_006f;
			__obf_state_48_5:
				if (((NewbieGuideMsg)(this)).IsComplete != 0)
				{
					goto __obf_state_48_6;
				}
				goto IL_0155;
			__obf_state_48_2:
				if (((NewbieGuideMsg)(this)).Step != 0)
				{
					goto __obf_state_48_3;
				}
				goto IL_00d6;
			__obf_state_48_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((NewbieGuideMsg)(this)).IsComplete));
				goto IL_0155;
			__obf_state_48_default:
				if (((NewbieGuideMsg)(this)).GuideId != 0)
				{
					goto __obf_state_48_1;
				}
				goto IL_006f;
			__obf_state_48_4:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_48_7;
					}
					return;
				}
			IL_006f:
				goto __obf_state_48_2;
			IL_00d6:
				goto __obf_state_48_5;
			IL_0155:
				goto __obf_state_48_4;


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
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((NewbieGuideMsg)(this)).Step));
					goto IL_0123;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((NewbieGuideMsg)(this)).GuideId));
					goto IL_0031;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((NewbieGuideMsg)(this)).GuideId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0031;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((NewbieGuideMsg)(this)).IsComplete))));
					goto IL_0155;
				case 0:
					if (((NewbieGuideMsg)(this)).Step != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0123;
				case 5:
					if (((NewbieGuideMsg)(this)).IsComplete != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0155;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0031:
					num = 0;
					continue;
					IL_0155:
					num = 4;
					continue;
					IL_0123:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(NewbieGuideMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_49_default;
			__obf_state_49_default:
				if (((NewbieGuideMsg)(other)).GuideId != 0)
				{
					goto __obf_state_49_2;
				}
				goto IL_0046;
			__obf_state_49_1:
				((NewbieGuideMsg)(this)).IsComplete = (((NewbieGuideMsg)(other)).IsComplete);
				goto IL_004f;
			__obf_state_49_4:
				((NewbieGuideMsg)(this)).Step = (((NewbieGuideMsg)(other)).Step);
				goto IL_0077;
			__obf_state_49_3:
				if (((NewbieGuideMsg)(other)).IsComplete != 0)
				{
					goto __obf_state_49_1;
				}
				goto IL_004f;
			__obf_state_49_0:
				if (((NewbieGuideMsg)(other)).Step != 0)
				{
					goto __obf_state_49_4;
				}
				goto IL_0077;
			__obf_state_49_2:
				((NewbieGuideMsg)(this)).GuideId = (((NewbieGuideMsg)(other)).GuideId);
				goto IL_0046;
			__obf_state_49_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_49_0;
			IL_0077:
				goto __obf_state_49_3;
			IL_004f:
				goto __obf_state_49_6;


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
						num = ((num2 != (uint)(24)) ? 3 : 5);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((NewbieGuideMsg)(this)).GuideId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((NewbieGuideMsg)(this)).Step = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 5:
						((NewbieGuideMsg)(this)).IsComplete = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 6 : 7);
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}

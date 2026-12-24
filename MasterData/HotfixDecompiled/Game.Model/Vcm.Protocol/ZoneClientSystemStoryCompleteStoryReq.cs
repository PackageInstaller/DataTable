namespace Vcm.Protocol
{
	public sealed class ZoneClientSystemStoryCompleteStoryReq : IMessage<ZoneClientSystemStoryCompleteStoryReq>, IMessage, IEquatable<ZoneClientSystemStoryCompleteStoryReq>, IDeepCloneable<ZoneClientSystemStoryCompleteStoryReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneClientSystemStoryCompleteStoryReq> _parser = new MessageParser<ZoneClientSystemStoryCompleteStoryReq>(() => new ZoneClientSystemStoryCompleteStoryReq());

		private UnknownFieldSet _unknownFields;

		public const int KeyIdFieldNumber = 1;

		private int keyId_;

		public const int LogicIdFieldNumber = 2;

		private int logicId_;

		public const int StoryIdFieldNumber = 3;

		private int storyId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneClientSystemStoryCompleteStoryReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[41];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneClientSystemStoryCompleteStoryReq.Descriptor;

		[DebuggerNonUserCode]
		public int KeyId
		{
			get
			{
				return keyId_;
			}
			set
			{
				keyId_ = value;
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
		public ZoneClientSystemStoryCompleteStoryReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryCompleteStoryReq(ZoneClientSystemStoryCompleteStoryReq other)
			: this()
		{
			keyId_ = other.keyId_;
			logicId_ = other.logicId_;
			storyId_ = other.storyId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryCompleteStoryReq Clone()
		{
			return new ZoneClientSystemStoryCompleteStoryReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneClientSystemStoryCompleteStoryReq)(this)).Equals((ZoneClientSystemStoryCompleteStoryReq)(other as ZoneClientSystemStoryCompleteStoryReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneClientSystemStoryCompleteStoryReq other)
		{
			int num = ((other == null) ? 8 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 3 : 7);
					break;
				case 2:
					num = ((((ZoneClientSystemStoryCompleteStoryReq)(this)).StoryId != ((ZoneClientSystemStoryCompleteStoryReq)(other)).StoryId) ? 4 : 1);
					break;
				case 5:
					num = ((((ZoneClientSystemStoryCompleteStoryReq)(this)).LogicId == ((ZoneClientSystemStoryCompleteStoryReq)(other)).LogicId) ? 2 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneClientSystemStoryCompleteStoryReq)(this)).KeyId != ((ZoneClientSystemStoryCompleteStoryReq)(other)).KeyId) ? 9 : 5);
					break;
				case 9:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= ((ZoneClientSystemStoryCompleteStoryReq)(this)).LogicId.GetHashCode();
					goto IL_004e;
				default:
					num2 = 1;
					if (((ZoneClientSystemStoryCompleteStoryReq)(this)).KeyId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005e;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneClientSystemStoryCompleteStoryReq)(this)).StoryId.GetHashCode()));
					goto IL_012b;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneClientSystemStoryCompleteStoryReq)(this)).KeyId.GetHashCode()));
					goto IL_005e;
				case 5:
					if (((ZoneClientSystemStoryCompleteStoryReq)(this)).StoryId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_012b;
				case 0:
					{
						if (((ZoneClientSystemStoryCompleteStoryReq)(this)).LogicId != 0)
						{
							num = 6;
							continue;
						}
						goto IL_004e;
					}
					IL_004e:
					num = 5;
					continue;
					IL_005e:
					num = 0;
					continue;
					IL_012b:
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
						goto __obf_state_551_default;
			__obf_state_551_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneClientSystemStoryCompleteStoryReq)(this)).LogicId));
				goto IL_005e;
			__obf_state_551_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneClientSystemStoryCompleteStoryReq)(this)).KeyId));
				goto IL_002e;
			__obf_state_551_default:
				if (((ZoneClientSystemStoryCompleteStoryReq)(this)).KeyId != 0)
				{
					goto __obf_state_551_2;
				}
				goto IL_002e;
			__obf_state_551_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_551_5:
				if (((ZoneClientSystemStoryCompleteStoryReq)(this)).StoryId != 0)
				{
					goto __obf_state_551_4;
				}
				goto IL_0149;
			__obf_state_551_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneClientSystemStoryCompleteStoryReq)(this)).StoryId));
				goto IL_0149;
			__obf_state_551_1:
				if (((ZoneClientSystemStoryCompleteStoryReq)(this)).LogicId != 0)
				{
					goto __obf_state_551_3;
				}
				goto IL_005e;
			__obf_state_551_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_551_7;
					}
					return;
				}
			IL_002e:
				goto __obf_state_551_1;
			IL_0149:
				goto __obf_state_551_0;
			IL_005e:
				goto __obf_state_551_5;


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
				case 4:
					if (((ZoneClientSystemStoryCompleteStoryReq)(this)).StoryId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0146;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneClientSystemStoryCompleteStoryReq)(this)).KeyId))));
					goto IL_0176;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneClientSystemStoryCompleteStoryReq)(this)).StoryId))));
					goto IL_0146;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneClientSystemStoryCompleteStoryReq)(this)).LogicId))))));
					goto IL_016b;
				default:
					num2 = 0;
					if (((ZoneClientSystemStoryCompleteStoryReq)(this)).KeyId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0176;
				case 0:
					{
						if (((ZoneClientSystemStoryCompleteStoryReq)(this)).LogicId != 0)
						{
							num = 7;
							continue;
						}
						goto IL_016b;
					}
					IL_016b:
					num = 4;
					continue;
					IL_0146:
					num = 1;
					continue;
					IL_0176:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneClientSystemStoryCompleteStoryReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_552_default;
			__obf_state_552_4:
				if (((ZoneClientSystemStoryCompleteStoryReq)(other)).StoryId != 0)
				{
					goto __obf_state_552_2;
				}
				goto IL_003d;
			__obf_state_552_5:
				((ZoneClientSystemStoryCompleteStoryReq)(this)).KeyId = (((ZoneClientSystemStoryCompleteStoryReq)(other)).KeyId);
				goto IL_002c;
			__obf_state_552_1:
				if (((ZoneClientSystemStoryCompleteStoryReq)(other)).LogicId != 0)
				{
					goto __obf_state_552_0;
				}
				goto IL_00b0;
			__obf_state_552_default:
				if (((ZoneClientSystemStoryCompleteStoryReq)(other)).KeyId != 0)
				{
					goto __obf_state_552_5;
				}
				goto IL_002c;
			__obf_state_552_0:
				((ZoneClientSystemStoryCompleteStoryReq)(this)).LogicId = (((ZoneClientSystemStoryCompleteStoryReq)(other)).LogicId);
				goto IL_00b0;
			__obf_state_552_2:
				((ZoneClientSystemStoryCompleteStoryReq)(this)).StoryId = (((ZoneClientSystemStoryCompleteStoryReq)(other)).StoryId);
				goto IL_003d;
			__obf_state_552_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003d:
				goto __obf_state_552_6;
			IL_00b0:
				goto __obf_state_552_4;
			IL_002c:
				goto __obf_state_552_1;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((ZoneClientSystemStoryCompleteStoryReq)(this)).LogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ZoneClientSystemStoryCompleteStoryReq)(this)).KeyId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneClientSystemStoryCompleteStoryReq)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 0 : 7);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 0:
						num = ((num2 != (uint)(24)) ? 6 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}

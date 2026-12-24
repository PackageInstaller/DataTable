namespace Vcm.Protocol
{
	public sealed class ZoneAct6Input : IMessage<ZoneAct6Input>, IMessage, IEquatable<ZoneAct6Input>, IDeepCloneable<ZoneAct6Input>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct6Input> _parser = new MessageParser<ZoneAct6Input>(() => new ZoneAct6Input());

		private UnknownFieldSet _unknownFields;

		public const int StoryBitNumFieldNumber = 1;

		private int storyBitNum_;

		public const int SheetIndexIdFieldNumber = 2;

		private int sheetIndexId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct6Input> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[39];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct6Input.Descriptor;

		[DebuggerNonUserCode]
		public int StoryBitNum
		{
			get
			{
				return storyBitNum_;
			}
			set
			{
				storyBitNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SheetIndexId
		{
			get
			{
				return sheetIndexId_;
			}
			set
			{
				sheetIndexId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct6Input()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct6Input(ZoneAct6Input other)
			: this()
		{
			storyBitNum_ = other.storyBitNum_;
			sheetIndexId_ = other.sheetIndexId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct6Input Clone()
		{
			return new ZoneAct6Input(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct6Input)(this)).Equals((ZoneAct6Input)(other as ZoneAct6Input));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct6Input other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((ZoneAct6Input)(this)).StoryBitNum == ((ZoneAct6Input)(other)).StoryBitNum) ? 2 : 0);
					break;
				case 2:
					num = ((((ZoneAct6Input)(this)).SheetIndexId == ((ZoneAct6Input)(other)).SheetIndexId) ? 6 : 7);
					break;
				case 4:
					num = ((other != this) ? 5 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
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
					if (((ZoneAct6Input)(this)).SheetIndexId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 ^= ((ZoneAct6Input)(this)).SheetIndexId.GetHashCode();
					goto IL_0026;
				case 5:
					num2 ^= ((ZoneAct6Input)(this)).StoryBitNum.GetHashCode();
					goto IL_0093;
				default:
					num2 = 1;
					if (((ZoneAct6Input)(this)).StoryBitNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0093;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0026:
					num = 4;
					continue;
					IL_0093:
					num = 2;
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
						goto __obf_state_398_default;
			__obf_state_398_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct6Input)(this)).SheetIndexId));
				goto IL_0095;
			__obf_state_398_1:
				if (_unknownFields != null)
				{
					goto __obf_state_398_0;
				}
				return;
			__obf_state_398_default:
				if (((ZoneAct6Input)(this)).StoryBitNum != 0)
				{
					goto __obf_state_398_5;
				}
				goto IL_0056;
			__obf_state_398_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_398_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct6Input)(this)).StoryBitNum));
				goto IL_0056;
			__obf_state_398_4:
				{
					if (((ZoneAct6Input)(this)).SheetIndexId != 0)
					{
						goto __obf_state_398_2;
					}
					goto IL_0095;
				}
			IL_0095:
				goto __obf_state_398_1;
			IL_0056:
				goto __obf_state_398_4;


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
				case 1:
					if (((ZoneAct6Input)(this)).SheetIndexId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a5;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct6Input)(this)).StoryBitNum));
					goto IL_00e3;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneAct6Input)(this)).SheetIndexId))));
					goto IL_00a5;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneAct6Input)(this)).StoryBitNum != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00e3;
					}
					IL_00a5:
					num = 4;
					continue;
					IL_00e3:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct6Input other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_399_default;
			__obf_state_399_default:
				if (((ZoneAct6Input)(other)).StoryBitNum != 0)
				{
					goto __obf_state_399_1;
				}
				goto IL_002f;
			__obf_state_399_2:
				((ZoneAct6Input)(this)).SheetIndexId = (((ZoneAct6Input)(other)).SheetIndexId);
				goto IL_0027;
			__obf_state_399_4:
				if (((ZoneAct6Input)(other)).SheetIndexId != 0)
				{
					goto __obf_state_399_2;
				}
				goto IL_0027;
			__obf_state_399_1:
				((ZoneAct6Input)(this)).StoryBitNum = (((ZoneAct6Input)(other)).StoryBitNum);
				goto IL_002f;
			__obf_state_399_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_399_4;
			IL_0027:
				goto __obf_state_399_0;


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
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 0:
						((ZoneAct6Input)(this)).SheetIndexId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						((ZoneAct6Input)(this)).StoryBitNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

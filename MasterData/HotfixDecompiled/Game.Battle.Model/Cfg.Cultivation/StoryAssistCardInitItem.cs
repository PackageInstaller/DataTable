namespace Cfg.Cultivation
{
	public sealed class StoryAssistCardInitItem : IMessage<StoryAssistCardInitItem>, IMessage, IEquatable<StoryAssistCardInitItem>, IDeepCloneable<StoryAssistCardInitItem>, IBufferMessage
	{
		private static readonly MessageParser<StoryAssistCardInitItem> _parser = new MessageParser<StoryAssistCardInitItem>(() => new StoryAssistCardInitItem());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int StarFieldNumber = 3;

		private int star_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryAssistCardInitItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryAssistCardInitItem.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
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
		public StoryAssistCardInitItem()
		{
		}

		[DebuggerNonUserCode]
		public StoryAssistCardInitItem(StoryAssistCardInitItem other)
			: this()
		{
			iD_ = other.iD_;
			level_ = other.level_;
			star_ = other.star_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryAssistCardInitItem Clone()
		{
			return new StoryAssistCardInitItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryAssistCardInitItem)(this)).Equals((StoryAssistCardInitItem)(other as StoryAssistCardInitItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryAssistCardInitItem other)
		{
			int num = ((other == null) ? 8 : 1);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((((StoryAssistCardInitItem)(this)).ID == ((StoryAssistCardInitItem)(other)).ID) ? 6 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((StoryAssistCardInitItem)(this)).Level == ((StoryAssistCardInitItem)(other)).Level) ? 7 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 7:
					num = ((((StoryAssistCardInitItem)(this)).Star != ((StoryAssistCardInitItem)(other)).Star) ? 0 : 2);
					break;
				case 1:
					num = ((other != this) ? 9 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 2:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((StoryAssistCardInitItem)(this)).ID.GetHashCode()));
					goto IL_0135;
				case 2:
					if (((StoryAssistCardInitItem)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c3;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((StoryAssistCardInitItem)(this)).ID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0135;
				case 6:
					if (((StoryAssistCardInitItem)(this)).Star != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00fe;
				case 1:
					num2 = ExprUtility.Xor((num2), (((StoryAssistCardInitItem)(this)).Level.GetHashCode()));
					goto IL_00c3;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((StoryAssistCardInitItem)(this)).Star.GetHashCode()));
						goto IL_00fe;
					}
					IL_00c3:
					num = 6;
					continue;
					IL_00fe:
					num = 5;
					continue;
					IL_0135:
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
						goto __obf_state_929_default;
			__obf_state_929_0:
				if (_unknownFields != null)
				{
					goto __obf_state_929_4;
				}
				return;
			__obf_state_929_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryAssistCardInitItem)(this)).Star));
				goto IL_0043;
			__obf_state_929_default:
				if (((StoryAssistCardInitItem)(this)).ID != 0)
				{
					goto __obf_state_929_7;
				}
				goto IL_00cd;
			__obf_state_929_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryAssistCardInitItem)(this)).ID));
				goto IL_00cd;
			__obf_state_929_5:
				if (((StoryAssistCardInitItem)(this)).Level != 0)
				{
					goto __obf_state_929_1;
				}
				goto IL_00ea;
			__obf_state_929_3:
				if (((StoryAssistCardInitItem)(this)).Star != 0)
				{
					goto __obf_state_929_2;
				}
				goto IL_0043;
			__obf_state_929_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryAssistCardInitItem)(this)).Level));
				goto IL_00ea;
			__obf_state_929_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0043:
				goto __obf_state_929_0;
			IL_00ea:
				goto __obf_state_929_3;
			IL_00cd:
				goto __obf_state_929_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((StoryAssistCardInitItem)(this)).Star != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0106;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((StoryAssistCardInitItem)(this)).Level))));
					goto IL_014c;
				default:
					num2 = 0;
					if (((StoryAssistCardInitItem)(this)).ID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ab;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					if (((StoryAssistCardInitItem)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_014c;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((StoryAssistCardInitItem)(this)).Star));
					goto IL_0106;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((StoryAssistCardInitItem)(this)).ID))));
					goto IL_00ab;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_014c:
					num = 0;
					continue;
					IL_0106:
					num = 2;
					continue;
					IL_00ab:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryAssistCardInitItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_930_default;
			__obf_state_930_default:
				if (((StoryAssistCardInitItem)(other)).ID != 0)
				{
					goto __obf_state_930_0;
				}
				goto IL_0040;
			__obf_state_930_0:
				((StoryAssistCardInitItem)(this)).ID = (((StoryAssistCardInitItem)(other)).ID);
				goto IL_0040;
			__obf_state_930_4:
				if (((StoryAssistCardInitItem)(other)).Level != 0)
				{
					goto __obf_state_930_3;
				}
				goto IL_0051;
			__obf_state_930_2:
				if (((StoryAssistCardInitItem)(other)).Star != 0)
				{
					goto __obf_state_930_1;
				}
				goto IL_00c2;
			__obf_state_930_3:
				((StoryAssistCardInitItem)(this)).Level = (((StoryAssistCardInitItem)(other)).Level);
				goto IL_0051;
			__obf_state_930_1:
				((StoryAssistCardInitItem)(this)).Star = (((StoryAssistCardInitItem)(other)).Star);
				goto IL_00c2;
			__obf_state_930_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c2:
				goto __obf_state_930_6;
			IL_0040:
				goto __obf_state_930_4;
			IL_0051:
				goto __obf_state_930_2;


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
					case 5:
						((StoryAssistCardInitItem)(this)).Star = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 6 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 6:
						num = ((num2 != (uint)(24)) ? 0 : 5);
						continue;
					case 1:
						((StoryAssistCardInitItem)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((StoryAssistCardInitItem)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

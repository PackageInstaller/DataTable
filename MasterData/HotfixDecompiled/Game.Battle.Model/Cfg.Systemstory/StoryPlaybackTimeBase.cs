namespace Cfg.Systemstory
{
	public sealed class StoryPlaybackTimeBase : IMessage<StoryPlaybackTimeBase>, IMessage, IEquatable<StoryPlaybackTimeBase>, IDeepCloneable<StoryPlaybackTimeBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			BeforeEnterMainUI = 2,
			AfterUnlock = 1
		}

		private static readonly MessageParser<StoryPlaybackTimeBase> _parser = new MessageParser<StoryPlaybackTimeBase>(() => new StoryPlaybackTimeBase());

		private UnknownFieldSet _unknownFields;

		public const int BeforeEnterMainUIFieldNumber = 2;

		public const int AfterUnlockFieldNumber = 1;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryPlaybackTimeBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSystemstoryReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryPlaybackTimeBase.Descriptor;

		[DebuggerNonUserCode]
		public BeforeEnterMainUI BeforeEnterMainUI
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 0:
						return (BeforeEnterMainUI)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				StoryPlaybackTimeBase storyPlaybackTimeBase3 = default;
				StoryPlaybackTimeBase storyPlaybackTimeBase = default;
				int num2 = default;
				while (true)
				{
					StoryPlaybackTimeBase storyPlaybackTimeBase2;
					int num3;
					switch (num)
					{
					case 0:
						storyPlaybackTimeBase2 = storyPlaybackTimeBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						storyPlaybackTimeBase2 = storyPlaybackTimeBase3;
						num3 = 2;
						goto IL_0064;
					case 2:
						{
							storyPlaybackTimeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						storyPlaybackTimeBase = storyPlaybackTimeBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						storyPlaybackTimeBase3 = this;
						num = 1;
					}
					else
					{
						storyPlaybackTimeBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AfterUnlock AfterUnlock
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(1))
						{
							return null;
						}
						break;
					case 0:
						return (AfterUnlock)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				StoryPlaybackTimeBase storyPlaybackTimeBase3 = default;
				StoryPlaybackTimeBase storyPlaybackTimeBase = default;
				int num2 = default;
				while (true)
				{
					StoryPlaybackTimeBase storyPlaybackTimeBase2;
					int num3;
					switch (num)
					{
					case 3:
						storyPlaybackTimeBase2 = storyPlaybackTimeBase3;
						num3 = 1;
						goto IL_006a;
					case 2:
						storyPlaybackTimeBase2 = storyPlaybackTimeBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 0:
						{
							storyPlaybackTimeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						storyPlaybackTimeBase = storyPlaybackTimeBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						storyPlaybackTimeBase3 = this;
						num = 3;
					}
					else
					{
						storyPlaybackTimeBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public StoryPlaybackTimeBase()
		{
		}

		[DebuggerNonUserCode]
		public StoryPlaybackTimeBase(StoryPlaybackTimeBase other)
		{
			int num = 1;
			ValueOneofCase valueOneofCase = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((StoryPlaybackTimeBase)(this)).BeforeEnterMainUI = (BeforeEnterMainUI)(((BeforeEnterMainUI)(((StoryPlaybackTimeBase)(other)).BeforeEnterMainUI)).Clone());
					goto IL_0044;
				default:
					this..ctor();
					valueOneofCase = ((StoryPlaybackTimeBase)(other)).ValueCase;
					num = ((valueOneofCase == (ValueOneofCase)(1)) ? 3 : 0);
					break;
				case 3:
					((StoryPlaybackTimeBase)(this)).AfterUnlock = (AfterUnlock)(((AfterUnlock)(((StoryPlaybackTimeBase)(other)).AfterUnlock)).Clone());
					goto IL_0044;
				case 0:
					if (valueOneofCase == (ValueOneofCase)2)
					{
						num = 4;
						break;
					}
					goto IL_0044;
				case 2:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0044:
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public StoryPlaybackTimeBase Clone()
		{
			return new StoryPlaybackTimeBase(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)ExprUtility.Multiply((-1691519837), (0));
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryPlaybackTimeBase)(this)).Equals((StoryPlaybackTimeBase)(other as StoryPlaybackTimeBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryPlaybackTimeBase other)
		{
			int num = ((other != null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!object.Equals(((StoryPlaybackTimeBase)(this)).BeforeEnterMainUI, ((StoryPlaybackTimeBase)(other)).BeforeEnterMainUI)) ? 7 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 2 : 9);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((((StoryPlaybackTimeBase)(this)).ValueCase == ((StoryPlaybackTimeBase)(other)).ValueCase) ? 8 : 4);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(1) != 0;
				case 5:
					num = (object.Equals(((StoryPlaybackTimeBase)(this)).AfterUnlock, ((StoryPlaybackTimeBase)(other)).AfterUnlock) ? 6 : 0);
					break;
				case 8:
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
				case 3:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 ^= ((StoryPlaybackTimeBase)(this)).AfterUnlock.GetHashCode();
					goto IL_0044;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 5;
						continue;
					}
					goto IL_003c;
				case 4:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 1;
						continue;
					}
					goto IL_0044;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						num2 ^= ((StoryPlaybackTimeBase)(this)).BeforeEnterMainUI.GetHashCode();
						goto IL_003c;
					}
					IL_0044:
					num = 3;
					continue;
					IL_003c:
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
						goto __obf_state_362_default;
			__obf_state_362_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((StoryPlaybackTimeBase)(this)).AfterUnlock));
				goto IL_006d;
			__obf_state_362_default:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_362_5;
				}
				goto IL_006d;
			__obf_state_362_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((StoryPlaybackTimeBase)(this)).BeforeEnterMainUI));
				goto IL_005d;
			__obf_state_362_3:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_362_4;
				}
				goto IL_005d;
			__obf_state_362_0:
				if (_unknownFields != null)
				{
					goto __obf_state_362_2;
				}
				return;
			__obf_state_362_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_006d:
				goto __obf_state_362_3;
			IL_005d:
				goto __obf_state_362_0;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 1;
						continue;
					}
					goto IL_008e;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 5;
						continue;
					}
					goto IL_00d5;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((StoryPlaybackTimeBase)(this)).AfterUnlock));
					goto IL_008e;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((StoryPlaybackTimeBase)(this)).BeforeEnterMainUI));
						goto IL_00d5;
					}
					IL_008e:
					num = 0;
					continue;
					IL_00d5:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryPlaybackTimeBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 6;
			ValueOneofCase valueOneofCase = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((StoryPlaybackTimeBase)(this)).BeforeEnterMainUI = (BeforeEnterMainUI)(new BeforeEnterMainUI());
					goto IL_0118;
				case 7:
					((AfterUnlock)(((StoryPlaybackTimeBase)(this)).AfterUnlock)).MergeFrom((AfterUnlock)(((StoryPlaybackTimeBase)(other)).AfterUnlock));
					goto IL_00eb;
				case 1:
					((StoryPlaybackTimeBase)(this)).AfterUnlock = (AfterUnlock)(new AfterUnlock());
					goto IL_00d4;
				case 2:
					if (((StoryPlaybackTimeBase)(this)).AfterUnlock == null)
					{
						num = 1;
						break;
					}
					goto IL_00d4;
				case 8:
					if (((StoryPlaybackTimeBase)(this)).BeforeEnterMainUI == null)
					{
						num = 5;
						break;
					}
					goto IL_0118;
				case 4:
					if (valueOneofCase == (ValueOneofCase)2)
					{
						num = 8;
						break;
					}
					goto IL_00eb;
				case 0:
					((BeforeEnterMainUI)(((StoryPlaybackTimeBase)(this)).BeforeEnterMainUI)).MergeFrom((BeforeEnterMainUI)(((StoryPlaybackTimeBase)(other)).BeforeEnterMainUI));
					goto IL_00eb;
				default:
					valueOneofCase = ((StoryPlaybackTimeBase)(other)).ValueCase;
					num = ((valueOneofCase == (ValueOneofCase)(1)) ? 2 : 4);
					break;
				case 3:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00d4:
					num = 7;
					break;
					IL_00eb:
					num = 3;
					break;
					IL_0118:
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			BeforeEnterMainUI beforeEnterMainUI = default;
			AfterUnlock afterUnlock = default;
			uint num2 = default;
			while (true)
			{
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 6:
						((BeforeEnterMainUI)(beforeEnterMainUI)).MergeFrom((BeforeEnterMainUI)(((StoryPlaybackTimeBase)(this)).BeforeEnterMainUI));
						goto IL_00b4;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(afterUnlock));
						((StoryPlaybackTimeBase)(this)).AfterUnlock = (AfterUnlock)(afterUnlock);
						break;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(beforeEnterMainUI));
						((StoryPlaybackTimeBase)(this)).BeforeEnterMainUI = (BeforeEnterMainUI)(beforeEnterMainUI);
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((AfterUnlock)(afterUnlock)).MergeFrom((AfterUnlock)(((StoryPlaybackTimeBase)(this)).AfterUnlock));
						goto IL_0143;
					case 4:
						afterUnlock = new AfterUnlock();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 3;
							continue;
						}
						goto IL_0143;
					case 0:
						beforeEnterMainUI = new BeforeEnterMainUI();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 6;
							continue;
						}
						goto IL_00b4;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 7:
						num = ((num2 != (uint)18) ? 9 : 0);
						continue;
					default:
						{
							num = ((num2 == (uint)(10)) ? 4 : 7);
							continue;
						}
						IL_0143:
						num = 5;
						continue;
						IL_00b4:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}

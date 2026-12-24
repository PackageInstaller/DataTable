namespace Cfg.Logiccondition
{
	public sealed class ConditionPlayMovieStoryID : IMessage<ConditionPlayMovieStoryID>, IMessage, IEquatable<ConditionPlayMovieStoryID>, IDeepCloneable<ConditionPlayMovieStoryID>, IBufferMessage
	{
		private static readonly MessageParser<ConditionPlayMovieStoryID> _parser = new MessageParser<ConditionPlayMovieStoryID>(() => new ConditionPlayMovieStoryID());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int MustCompleteFieldNumber = 2;

		private bool mustComplete_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionPlayMovieStoryID> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionPlayMovieStoryID.Descriptor;

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool MustComplete
		{
			get
			{
				return mustComplete_;
			}
			set
			{
				mustComplete_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionPlayMovieStoryID()
		{
		}

		[DebuggerNonUserCode]
		public ConditionPlayMovieStoryID(ConditionPlayMovieStoryID other)
			: this()
		{
			storyID_ = other.storyID_;
			mustComplete_ = other.mustComplete_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionPlayMovieStoryID Clone()
		{
			return new ConditionPlayMovieStoryID(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).Equals((Cfg.Logiccondition.ConditionPlayMovieStoryID)(other as ConditionPlayMovieStoryID));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionPlayMovieStoryID other)
		{
			int num = ((other != null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).StoryID != ((Cfg.Logiccondition.ConditionPlayMovieStoryID)(other)).StoryID) ? 2 : 5);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).MustComplete == ((Cfg.Logiccondition.ConditionPlayMovieStoryID)(other)).MustComplete) ? 3 : 6);
					break;
				case 4:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 4 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).MustComplete.GetHashCode();
					goto IL_0039;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).MustComplete)
					{
						num = 5;
						continue;
					}
					goto IL_0039;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).StoryID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0063;
				case 0:
					{
						num2 ^= ((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).StoryID.GetHashCode();
						goto IL_0063;
					}
					IL_0063:
					num = 3;
					continue;
					IL_0039:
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
						goto __obf_state_780_default;
			__obf_state_780_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_780_default:
				if (((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).StoryID != 0)
				{
					goto __obf_state_780_4;
				}
				goto IL_007d;
			__obf_state_780_0:
				if (_unknownFields != null)
				{
					goto __obf_state_780_5;
				}
				return;
			__obf_state_780_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).MustComplete ? ((byte)1) : ((byte)0))) != 0);
				goto IL_006d;
			__obf_state_780_3:
				if (((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).MustComplete)
				{
					goto __obf_state_780_2;
				}
				goto IL_006d;
			__obf_state_780_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).StoryID));
					goto IL_007d;
				}
			IL_006d:
				goto __obf_state_780_0;
			IL_007d:
				goto __obf_state_780_3;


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
				case 4:
					num2 += 2;
					goto IL_0030;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).MustComplete)
					{
						num = 4;
						continue;
					}
					goto IL_0030;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).StoryID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_006f;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).StoryID));
					goto IL_006f;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0030:
					num = 1;
					continue;
					IL_006f:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionPlayMovieStoryID other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_781_default;
			__obf_state_781_2:
				((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).MustComplete = ((((Cfg.Logiccondition.ConditionPlayMovieStoryID)(other)).MustComplete ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0029;
			__obf_state_781_default:
				if (((Cfg.Logiccondition.ConditionPlayMovieStoryID)(other)).StoryID != 0)
				{
					goto __obf_state_781_1;
				}
				goto IL_0058;
			__obf_state_781_1:
				((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).StoryID = (((Cfg.Logiccondition.ConditionPlayMovieStoryID)(other)).StoryID);
				goto IL_0058;
			__obf_state_781_4:
				if (((Cfg.Logiccondition.ConditionPlayMovieStoryID)(other)).MustComplete)
				{
					goto __obf_state_781_2;
				}
				goto IL_0029;
			__obf_state_781_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_781_3;
			IL_0058:
				goto __obf_state_781_4;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 5:
						((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).MustComplete = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 4:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((Cfg.Logiccondition.ConditionPlayMovieStoryID)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

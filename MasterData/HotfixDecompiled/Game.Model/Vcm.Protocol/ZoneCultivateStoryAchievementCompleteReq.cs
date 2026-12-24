namespace Vcm.Protocol
{
	public sealed class ZoneCultivateStoryAchievementCompleteReq : IMessage<ZoneCultivateStoryAchievementCompleteReq>, IMessage, IEquatable<ZoneCultivateStoryAchievementCompleteReq>, IDeepCloneable<ZoneCultivateStoryAchievementCompleteReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateStoryAchievementCompleteReq> _parser = new MessageParser<ZoneCultivateStoryAchievementCompleteReq>(() => new ZoneCultivateStoryAchievementCompleteReq());

		private UnknownFieldSet _unknownFields;

		public const int StoryInfoFieldNumber = 1;

		private ZoneCultivateStoryResultInfoMsg storyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateStoryAchievementCompleteReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[109];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateStoryAchievementCompleteReq.Descriptor;

		[DebuggerNonUserCode]
		public ZoneCultivateStoryResultInfoMsg StoryInfo
		{
			get
			{
				return storyInfo_;
			}
			set
			{
				storyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryAchievementCompleteReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryAchievementCompleteReq(ZoneCultivateStoryAchievementCompleteReq other)
		{
			int num = 3;
			ZoneCultivateStoryAchievementCompleteReq zoneCultivateStoryAchievementCompleteReq3 = default;
			ZoneCultivateStoryAchievementCompleteReq zoneCultivateStoryAchievementCompleteReq = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateStoryAchievementCompleteReq zoneCultivateStoryAchievementCompleteReq2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCultivateStoryAchievementCompleteReq2 = zoneCultivateStoryAchievementCompleteReq3;
					obj2 = ((ZoneCultivateStoryResultInfoMsg)(other.storyInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneCultivateStoryAchievementCompleteReq2 = zoneCultivateStoryAchievementCompleteReq3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneCultivateStoryAchievementCompleteReq.storyInfo_ = (ZoneCultivateStoryResultInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateStoryAchievementCompleteReq = zoneCultivateStoryAchievementCompleteReq2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.storyInfo_ == null)
				{
					zoneCultivateStoryAchievementCompleteReq3 = this;
					num = 1;
				}
				else
				{
					zoneCultivateStoryAchievementCompleteReq3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryAchievementCompleteReq Clone()
		{
			return new ZoneCultivateStoryAchievementCompleteReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateStoryAchievementCompleteReq)(this)).Equals((ZoneCultivateStoryAchievementCompleteReq)(other as ZoneCultivateStoryAchievementCompleteReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateStoryAchievementCompleteReq other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 2:
					num = ((other == this) ? 4 : 5);
					break;
				case 5:
					num = (object.Equals(((ZoneCultivateStoryAchievementCompleteReq)(this)).StoryInfo, ((ZoneCultivateStoryAchievementCompleteReq)(other)).StoryInfo) ? 1 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((ZoneCultivateStoryAchievementCompleteReq)(this)).StoryInfo.GetHashCode();
					goto IL_0026;
				default:
					num2 = 1;
					if (storyInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0026:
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
						goto __obf_state_772_default;
			__obf_state_772_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateStoryAchievementCompleteReq)(this)).StoryInfo));
				goto IL_001e;
			__obf_state_772_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_772_default:
				if (storyInfo_ != null)
				{
					goto __obf_state_772_2;
				}
				goto IL_001e;
			__obf_state_772_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_772_0;
					}
					return;
				}
			IL_001e:
				goto __obf_state_772_3;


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
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateStoryAchievementCompleteReq)(this)).StoryInfo));
					goto IL_002b;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (storyInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_002b;
					}
					IL_002b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateStoryAchievementCompleteReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_773_default;
			__obf_state_773_3:
				((ZoneCultivateStoryAchievementCompleteReq)(this)).StoryInfo = (ZoneCultivateStoryResultInfoMsg)(new ZoneCultivateStoryResultInfoMsg());
				goto IL_0082;
			__obf_state_773_default:
				if (other.storyInfo_ != null)
				{
					goto __obf_state_773_2;
				}
				goto IL_008d;
			__obf_state_773_4:
				((ZoneCultivateStoryResultInfoMsg)(((ZoneCultivateStoryAchievementCompleteReq)(this)).StoryInfo)).MergeFrom((ZoneCultivateStoryResultInfoMsg)(((ZoneCultivateStoryAchievementCompleteReq)(other)).StoryInfo));
				goto IL_008d;
			__obf_state_773_2:
				if (storyInfo_ == null)
				{
					goto __obf_state_773_3;
				}
				goto IL_0082;
			__obf_state_773_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0082:
				goto __obf_state_773_4;
			IL_008d:
				goto __obf_state_773_1;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateStoryAchievementCompleteReq)(this)).StoryInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 5);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((ZoneCultivateStoryAchievementCompleteReq)(this)).StoryInfo = (ZoneCultivateStoryResultInfoMsg)(new ZoneCultivateStoryResultInfoMsg());
						goto IL_0033;
					case 5:
						{
							if (storyInfo_ == null)
							{
								num = 4;
								continue;
							}
							goto IL_0033;
						}
						IL_0033:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}

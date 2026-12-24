namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePlotEndReq : IMessage<ZoneCultivatePlotEndReq>, IMessage, IEquatable<ZoneCultivatePlotEndReq>, IDeepCloneable<ZoneCultivatePlotEndReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePlotEndReq> _parser = new MessageParser<ZoneCultivatePlotEndReq>(() => new ZoneCultivatePlotEndReq());

		private UnknownFieldSet _unknownFields;

		public const int StoryInfoFieldNumber = 1;

		private ZoneCultivateStoryResultInfoMsg storyInfo_;

		public const int AutoCompleteSkipTwoStoryFieldNumber = 2;

		private bool autoCompleteSkipTwoStory_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePlotEndReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[100];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePlotEndReq.Descriptor;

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
		public bool AutoCompleteSkipTwoStory
		{
			get
			{
				return autoCompleteSkipTwoStory_;
			}
			set
			{
				autoCompleteSkipTwoStory_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotEndReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotEndReq(ZoneCultivatePlotEndReq other)
		{
			int num = 2;
			ZoneCultivatePlotEndReq zoneCultivatePlotEndReq3 = default;
			ZoneCultivatePlotEndReq zoneCultivatePlotEndReq = default;
			object obj = default;
			while (true)
			{
				ZoneCultivatePlotEndReq zoneCultivatePlotEndReq2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCultivatePlotEndReq2 = zoneCultivatePlotEndReq3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneCultivatePlotEndReq2 = zoneCultivatePlotEndReq3;
					obj2 = ((ZoneCultivateStoryResultInfoMsg)(other.storyInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneCultivatePlotEndReq.storyInfo_ = (ZoneCultivateStoryResultInfoMsg)obj;
						autoCompleteSkipTwoStory_ = other.autoCompleteSkipTwoStory_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivatePlotEndReq = zoneCultivatePlotEndReq2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.storyInfo_ == null)
				{
					zoneCultivatePlotEndReq3 = this;
					num = 0;
				}
				else
				{
					zoneCultivatePlotEndReq3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotEndReq Clone()
		{
			return new ZoneCultivatePlotEndReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePlotEndReq)(this)).Equals((ZoneCultivatePlotEndReq)(other as ZoneCultivatePlotEndReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePlotEndReq other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneCultivatePlotEndReq)(this)).AutoCompleteSkipTwoStory != ((ZoneCultivatePlotEndReq)(other)).AutoCompleteSkipTwoStory) ? 4 : 6);
					break;
				case 1:
					num = (object.Equals(((ZoneCultivatePlotEndReq)(this)).StoryInfo, ((ZoneCultivatePlotEndReq)(other)).StoryInfo) ? 7 : 2);
					break;
				case 3:
					num = ((other == this) ? 5 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					if (((ZoneCultivatePlotEndReq)(this)).AutoCompleteSkipTwoStory)
					{
						num = 3;
						continue;
					}
					goto IL_0046;
				case 3:
					num2 ^= ((ZoneCultivatePlotEndReq)(this)).AutoCompleteSkipTwoStory.GetHashCode();
					goto IL_0046;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotEndReq)(this)).StoryInfo.GetHashCode()));
					goto IL_00e1;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (storyInfo_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_00e1;
					}
					IL_0046:
					num = 5;
					continue;
					IL_00e1:
					num = 0;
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
						goto __obf_state_756_default;
			__obf_state_756_5:
				if (((ZoneCultivatePlotEndReq)(this)).AutoCompleteSkipTwoStory)
				{
					goto __obf_state_756_4;
				}
				goto IL_00ef;
			__obf_state_756_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivatePlotEndReq)(this)).AutoCompleteSkipTwoStory ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00ef;
			__obf_state_756_3:
				if (_unknownFields != null)
				{
					goto __obf_state_756_0;
				}
				return;
			__obf_state_756_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePlotEndReq)(this)).StoryInfo));
				goto IL_00e4;
			__obf_state_756_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_756_default:
				{
					if (storyInfo_ != null)
					{
						goto __obf_state_756_1;
					}
					goto IL_00e4;
				}
			IL_00e4:
				goto __obf_state_756_5;
			IL_00ef:
				goto __obf_state_756_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += 2;
					goto IL_00d7;
				default:
					num2 = 0;
					if (storyInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0090;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePlotEndReq)(this)).StoryInfo))));
					goto IL_0090;
				case 1:
					if (((ZoneCultivatePlotEndReq)(this)).AutoCompleteSkipTwoStory)
					{
						num = 4;
						continue;
					}
					goto IL_00d7;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0090:
					num = 1;
					continue;
					IL_00d7:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePlotEndReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_757_default;
			__obf_state_757_5:
				((ZoneCultivatePlotEndReq)(this)).StoryInfo = (ZoneCultivateStoryResultInfoMsg)(new ZoneCultivateStoryResultInfoMsg());
				goto IL_0032;
			__obf_state_757_0:
				if (storyInfo_ == null)
				{
					goto __obf_state_757_5;
				}
				goto IL_0032;
			__obf_state_757_3:
				((ZoneCultivateStoryResultInfoMsg)(((ZoneCultivatePlotEndReq)(this)).StoryInfo)).MergeFrom((ZoneCultivateStoryResultInfoMsg)(((ZoneCultivatePlotEndReq)(other)).StoryInfo));
				goto IL_0054;
			__obf_state_757_1:
				if (((ZoneCultivatePlotEndReq)(other)).AutoCompleteSkipTwoStory)
				{
					goto __obf_state_757_6;
				}
				goto IL_0095;
			__obf_state_757_default:
				if (other.storyInfo_ != null)
				{
					goto __obf_state_757_0;
				}
				goto IL_0054;
			__obf_state_757_6:
				((ZoneCultivatePlotEndReq)(this)).AutoCompleteSkipTwoStory = ((((ZoneCultivatePlotEndReq)(other)).AutoCompleteSkipTwoStory ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0095;
			__obf_state_757_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0032:
				goto __obf_state_757_3;
			IL_0095:
				goto __obf_state_757_4;
			IL_0054:
				goto __obf_state_757_1;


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
					case 5:
						((ZoneCultivatePlotEndReq)(this)).StoryInfo = (ZoneCultivateStoryResultInfoMsg)(new ZoneCultivateStoryResultInfoMsg());
						goto IL_0050;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (storyInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0050;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePlotEndReq)(this)).StoryInfo));
						break;
					case 0:
						num = ((num2 != (uint)16) ? 6 : 2);
						continue;
					case 2:
						((ZoneCultivatePlotEndReq)(this)).AutoCompleteSkipTwoStory = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 4);
						continue;
					case 3:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_0050:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}

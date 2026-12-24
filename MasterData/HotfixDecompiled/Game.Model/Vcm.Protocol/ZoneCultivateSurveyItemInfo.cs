namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSurveyItemInfo : IMessage<ZoneCultivateSurveyItemInfo>, IMessage, IEquatable<ZoneCultivateSurveyItemInfo>, IDeepCloneable<ZoneCultivateSurveyItemInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSurveyItemInfo> _parser = new MessageParser<ZoneCultivateSurveyItemInfo>(() => new ZoneCultivateSurveyItemInfo());

		private UnknownFieldSet _unknownFields;

		public const int SurveyIdFieldNumber = 1;

		private int surveyId_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int StateFieldNumber = 3;

		private int state_;

		public const int TextInSurveyFieldNumber = 4;

		private string textInSurvey_ = "";

		public const int UnlockDescriptionFieldNumber = 5;

		private string unlockDescription_ = "";

		public const int StoryInfoListFieldNumber = 6;

		private static readonly FieldCodec<ZoneCultivateSurveyStoryInfo> _repeated_storyInfoList_codec = FieldCodec.ForMessage(((uint)(50)), (MessageParser<ZoneCultivateSurveyStoryInfo>)(ZoneCultivateSurveyStoryInfo.Parser));

		private readonly RepeatedField<ZoneCultivateSurveyStoryInfo> storyInfoList_ = new RepeatedField<ZoneCultivateSurveyStoryInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSurveyItemInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSurveyItemInfo.Descriptor;

		[DebuggerNonUserCode]
		public int SurveyId
		{
			get
			{
				return surveyId_;
			}
			set
			{
				surveyId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int State
		{
			get
			{
				return state_;
			}
			set
			{
				state_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string TextInSurvey
		{
			get
			{
				return textInSurvey_;
			}
			set
			{
				textInSurvey_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string UnlockDescription
		{
			get
			{
				return unlockDescription_;
			}
			set
			{
				unlockDescription_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateSurveyStoryInfo> StoryInfoList => storyInfoList_;

		[DebuggerNonUserCode]
		public ZoneCultivateSurveyItemInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSurveyItemInfo(ZoneCultivateSurveyItemInfo other)
			: this()
		{
			surveyId_ = other.surveyId_;
			name_ = other.name_;
			state_ = other.state_;
			textInSurvey_ = other.textInSurvey_;
			unlockDescription_ = other.unlockDescription_;
			storyInfoList_ = ((RepeatedField<ZoneCultivateSurveyStoryInfo>)(other.storyInfoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSurveyItemInfo Clone()
		{
			return new ZoneCultivateSurveyItemInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSurveyItemInfo)(this)).Equals((ZoneCultivateSurveyItemInfo)(other as ZoneCultivateSurveyItemInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSurveyItemInfo other)
		{
			int num = ((other != null) ? 3 : 12);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<ZoneCultivateSurveyStoryInfo>)(storyInfoList_)).Equals((RepeatedField<ZoneCultivateSurveyStoryInfo>)(other.storyInfoList_))) ? 7 : 8);
					break;
				case 13:
					num = ((!(((ZoneCultivateSurveyItemInfo)(this)).UnlockDescription != ((ZoneCultivateSurveyItemInfo)(other)).UnlockDescription)) ? 1 : 9);
					break;
				case 5:
					num = ((!(((ZoneCultivateSurveyItemInfo)(this)).Name != ((ZoneCultivateSurveyItemInfo)(other)).Name)) ? 11 : 14);
					break;
				case 15:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					num = ((((ZoneCultivateSurveyItemInfo)(this)).TextInSurvey != ((ZoneCultivateSurveyItemInfo)(other)).TextInSurvey) ? 15 : 13);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((ZoneCultivateSurveyItemInfo)(this)).State != ((ZoneCultivateSurveyItemInfo)(other)).State) ? 6 : 10);
					break;
				case 2:
					num = ((((ZoneCultivateSurveyItemInfo)(this)).SurveyId == ((ZoneCultivateSurveyItemInfo)(other)).SurveyId) ? 5 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 0 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 8:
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
				case 0:
					num2 ^= ((ZoneCultivateSurveyItemInfo)(this)).Name.GetHashCode();
					goto IL_016c;
				case 1:
					if (((ZoneCultivateSurveyItemInfo)(this)).State != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009b;
				case 2:
					num2 ^= ((ZoneCultivateSurveyItemInfo)(this)).State.GetHashCode();
					goto IL_009b;
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateSurveyItemInfo)(this)).UnlockDescription.GetHashCode()));
					goto IL_0090;
				case 9:
					num2 ^= storyInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					if (((ZoneCultivateSurveyItemInfo)(this)).UnlockDescription.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0090;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((ZoneCultivateSurveyItemInfo)(this)).TextInSurvey.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00e5;
				case 11:
					num2 ^= ((ZoneCultivateSurveyItemInfo)(this)).TextInSurvey.GetHashCode();
					goto IL_00e5;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateSurveyItemInfo)(this)).SurveyId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0161;
				case 8:
					if (((ZoneCultivateSurveyItemInfo)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_016c;
				case 3:
					{
						num2 ^= ((ZoneCultivateSurveyItemInfo)(this)).SurveyId.GetHashCode();
						goto IL_0161;
					}
					IL_0161:
					num = 8;
					continue;
					IL_016c:
					num = 1;
					continue;
					IL_00e5:
					num = 7;
					continue;
					IL_009b:
					num = 5;
					continue;
					IL_0090:
					num = 9;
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
						goto __obf_state_655_default;
			__obf_state_655_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSurveyItemInfo)(this)).State));
				goto IL_003e;
			__obf_state_655_default:
				if (((ZoneCultivateSurveyItemInfo)(this)).SurveyId != 0)
				{
					goto __obf_state_655_6;
				}
				goto IL_01d2;
			__obf_state_655_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_655_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneCultivateSurveyItemInfo)(this)).UnlockDescription));
				goto IL_0102;
			__obf_state_655_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneCultivateSurveyItemInfo)(this)).Name));
				goto IL_0168;
			__obf_state_655_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneCultivateSurveyItemInfo)(this)).TextInSurvey));
				goto IL_00f7;
			__obf_state_655_2:
				((RepeatedField<ZoneCultivateSurveyStoryInfo>)(storyInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateSurveyStoryInfo>)(_repeated_storyInfoList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_655_5;
				}
				return;
			__obf_state_655_3:
				if (((ZoneCultivateSurveyItemInfo)(this)).TextInSurvey.Length != 0)
				{
					goto __obf_state_655_11;
				}
				goto IL_00f7;
			__obf_state_655_7:
				if (((ZoneCultivateSurveyItemInfo)(this)).Name.Length != 0)
				{
					goto __obf_state_655_9;
				}
				goto IL_0168;
			__obf_state_655_4:
				if (((ZoneCultivateSurveyItemInfo)(this)).UnlockDescription.Length != 0)
				{
					goto __obf_state_655_8;
				}
				goto IL_0102;
			__obf_state_655_10:
				if (((ZoneCultivateSurveyItemInfo)(this)).State != 0)
				{
					goto __obf_state_655_0;
				}
				goto IL_003e;
			__obf_state_655_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSurveyItemInfo)(this)).SurveyId));
					goto IL_01d2;
				}
			IL_003e:
				goto __obf_state_655_3;
			IL_01d2:
				goto __obf_state_655_7;
			IL_00f7:
				goto __obf_state_655_4;
			IL_0168:
				goto __obf_state_655_10;
			IL_0102:
				goto __obf_state_655_2;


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
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneCultivateSurveyItemInfo)(this)).UnlockDescription));
					goto IL_0090;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateSurveyItemInfo)(this)).SurveyId))));
					goto IL_016d;
				default:
					num2 = 0;
					if (((ZoneCultivateSurveyItemInfo)(this)).SurveyId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_016d;
				case 0:
					if (((ZoneCultivateSurveyItemInfo)(this)).Name.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01b7;
				case 7:
					if (((ZoneCultivateSurveyItemInfo)(this)).TextInSurvey.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00cd;
				case 1:
					num2 += ((RepeatedField<ZoneCultivateSurveyStoryInfo>)(storyInfoList_)).CalculateSize((FieldCodec<ZoneCultivateSurveyStoryInfo>)(_repeated_storyInfoList_codec));
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 2:
					if (((ZoneCultivateSurveyItemInfo)(this)).State != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00d8;
				case 3:
					if (((ZoneCultivateSurveyItemInfo)(this)).UnlockDescription.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0090;
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneCultivateSurveyItemInfo)(this)).Name));
					goto IL_01b7;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSurveyItemInfo)(this)).State));
					goto IL_00d8;
				case 10:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneCultivateSurveyItemInfo)(this)).TextInSurvey));
						goto IL_00cd;
					}
					IL_00d8:
					num = 7;
					continue;
					IL_016d:
					num = 0;
					continue;
					IL_00cd:
					num = 3;
					continue;
					IL_0090:
					num = 1;
					continue;
					IL_01b7:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSurveyItemInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_656_default;
			__obf_state_656_default:
				if (((ZoneCultivateSurveyItemInfo)(other)).SurveyId != 0)
				{
					goto __obf_state_656_1;
				}
				goto IL_00df;
			__obf_state_656_0:
				if (((ZoneCultivateSurveyItemInfo)(other)).TextInSurvey.Length != 0)
				{
					goto __obf_state_656_2;
				}
				goto IL_016e;
			__obf_state_656_9:
				((ZoneCultivateSurveyItemInfo)(this)).UnlockDescription = (string)(((ZoneCultivateSurveyItemInfo)(other)).UnlockDescription);
				goto IL_00b5;
			__obf_state_656_2:
				((ZoneCultivateSurveyItemInfo)(this)).TextInSurvey = (string)(((ZoneCultivateSurveyItemInfo)(other)).TextInSurvey);
				goto IL_016e;
			__obf_state_656_5:
				if (((ZoneCultivateSurveyItemInfo)(other)).Name.Length != 0)
				{
					goto __obf_state_656_4;
				}
				goto IL_0084;
			__obf_state_656_4:
				((ZoneCultivateSurveyItemInfo)(this)).Name = (string)(((ZoneCultivateSurveyItemInfo)(other)).Name);
				goto IL_0084;
			__obf_state_656_1:
				((ZoneCultivateSurveyItemInfo)(this)).SurveyId = (((ZoneCultivateSurveyItemInfo)(other)).SurveyId);
				goto IL_00df;
			__obf_state_656_10:
				if (((ZoneCultivateSurveyItemInfo)(other)).State != 0)
				{
					goto __obf_state_656_7;
				}
				goto IL_00ea;
			__obf_state_656_7:
				((ZoneCultivateSurveyItemInfo)(this)).State = (((ZoneCultivateSurveyItemInfo)(other)).State);
				goto IL_00ea;
			__obf_state_656_6:
				if (((ZoneCultivateSurveyItemInfo)(other)).UnlockDescription.Length != 0)
				{
					goto __obf_state_656_9;
				}
				goto IL_00b5;
			__obf_state_656_8:
				{
					((RepeatedField<ZoneCultivateSurveyStoryInfo>)(storyInfoList_)).Add((IEnumerable<ZoneCultivateSurveyStoryInfo>)(other.storyInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00df:
				goto __obf_state_656_5;
			IL_016e:
				goto __obf_state_656_6;
			IL_00ea:
				goto __obf_state_656_0;
			IL_0084:
				goto __obf_state_656_10;
			IL_00b5:
				goto __obf_state_656_8;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)34) ? 13 : 10);
						continue;
					case 6:
						((ZoneCultivateSurveyItemInfo)(this)).SurveyId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (num2 != (uint)(24))
						{
							goto IL_006e;
						}
						num = 7;
						continue;
					case 13:
						((ZoneCultivateSurveyItemInfo)(this)).TextInSurvey = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						if (num2 != (uint)(50))
						{
							goto IL_006e;
						}
						num = 14;
						continue;
					case 0:
						((ZoneCultivateSurveyItemInfo)(this)).UnlockDescription = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						num = ((num2 != (uint)(42)) ? 1 : 0);
						continue;
					case 2:
						num = ((num2 != (uint)18) ? 11 : 8);
						continue;
					case 7:
						((ZoneCultivateSurveyItemInfo)(this)).State = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((ZoneCultivateSurveyItemInfo)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						((RepeatedField<ZoneCultivateSurveyStoryInfo>)(storyInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateSurveyStoryInfo>)(_repeated_storyInfoList_codec));
						break;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 9:
						num = ((num2 != (uint)8) ? 2 : 6);
						continue;
					default:
						{
							num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 9 : 5);
							continue;
						}
						IL_006e:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}

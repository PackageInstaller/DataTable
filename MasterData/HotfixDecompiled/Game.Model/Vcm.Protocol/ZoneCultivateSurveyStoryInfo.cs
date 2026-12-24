namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSurveyStoryInfo : IMessage<ZoneCultivateSurveyStoryInfo>, IMessage, IEquatable<ZoneCultivateSurveyStoryInfo>, IDeepCloneable<ZoneCultivateSurveyStoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSurveyStoryInfo> _parser = new MessageParser<ZoneCultivateSurveyStoryInfo>(() => new ZoneCultivateSurveyStoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int SurveyIdFieldNumber = 2;

		private int surveyId_;

		public const int NameFieldNumber = 3;

		private string name_ = "";

		public const int StartTimeFieldNumber = 4;

		private int startTime_;

		public const int EndTimeFieldNumber = 5;

		private int endTime_;

		public const int IsFinishFieldNumber = 6;

		private bool isFinish_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSurveyStoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[0x23965891 ^ 597055631];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSurveyStoryInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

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
		public int StartTime
		{
			get
			{
				return startTime_;
			}
			set
			{
				startTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EndTime
		{
			get
			{
				return endTime_;
			}
			set
			{
				endTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsFinish
		{
			get
			{
				return isFinish_;
			}
			set
			{
				isFinish_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSurveyStoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSurveyStoryInfo(ZoneCultivateSurveyStoryInfo other)
			: this()
		{
			id_ = other.id_;
			surveyId_ = other.surveyId_;
			name_ = other.name_;
			startTime_ = other.startTime_;
			endTime_ = other.endTime_;
			isFinish_ = other.isFinish_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSurveyStoryInfo Clone()
		{
			return new ZoneCultivateSurveyStoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSurveyStoryInfo)(this)).Equals((ZoneCultivateSurveyStoryInfo)(other as ZoneCultivateSurveyStoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSurveyStoryInfo other)
		{
			int num = ((other == null) ? 11 : 7);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneCultivateSurveyStoryInfo)(this)).StartTime != ((ZoneCultivateSurveyStoryInfo)(other)).StartTime) ? 9 : 14);
					break;
				case 6:
					return (byte)(1) != 0;
				case 10:
					num = ((((ZoneCultivateSurveyStoryInfo)(this)).Name != ((ZoneCultivateSurveyStoryInfo)(other)).Name) ? 4 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((ZoneCultivateSurveyStoryInfo)(this)).Id == ((ZoneCultivateSurveyStoryInfo)(other)).Id) ? 1 : 13);
					break;
				case 15:
					num = ((((ZoneCultivateSurveyStoryInfo)(this)).IsFinish != ((ZoneCultivateSurveyStoryInfo)(other)).IsFinish) ? 0 : 5);
					break;
				case 7:
					num = ((other == this) ? 6 : 12);
					break;
				case 1:
					num = ((((ZoneCultivateSurveyStoryInfo)(this)).SurveyId != ((ZoneCultivateSurveyStoryInfo)(other)).SurveyId) ? 3 : 10);
					break;
				case 8:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 14:
					num = ((((ZoneCultivateSurveyStoryInfo)(this)).EndTime == ((ZoneCultivateSurveyStoryInfo)(other)).EndTime) ? 15 : 8);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 ^= ((ZoneCultivateSurveyStoryInfo)(this)).StartTime.GetHashCode();
					goto IL_0046;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateSurveyStoryInfo)(this)).Id != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0202;
				case 8:
					if (((ZoneCultivateSurveyStoryInfo)(this)).StartTime != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0046;
				case 10:
					num2 ^= ((ZoneCultivateSurveyStoryInfo)(this)).EndTime.GetHashCode();
					goto IL_00bc;
				case 6:
					if (((ZoneCultivateSurveyStoryInfo)(this)).EndTime != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00bc;
				case 3:
					num2 ^= ((ZoneCultivateSurveyStoryInfo)(this)).SurveyId.GetHashCode();
					goto IL_0115;
				case 11:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if (((ZoneCultivateSurveyStoryInfo)(this)).SurveyId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0115;
				case 13:
					if (((ZoneCultivateSurveyStoryInfo)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_013a;
				case 7:
					num2 ^= ((ZoneCultivateSurveyStoryInfo)(this)).IsFinish.GetHashCode();
					goto IL_00dc;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateSurveyStoryInfo)(this)).Id.GetHashCode()));
					goto IL_0202;
				case 9:
					if (((ZoneCultivateSurveyStoryInfo)(this)).IsFinish)
					{
						num = 7;
						continue;
					}
					goto IL_00dc;
				case 4:
					{
						num2 ^= ((ZoneCultivateSurveyStoryInfo)(this)).Name.GetHashCode();
						goto IL_013a;
					}
					IL_0046:
					num = 6;
					continue;
					IL_00dc:
					num = 11;
					continue;
					IL_013a:
					num = 8;
					continue;
					IL_0202:
					num = 0;
					continue;
					IL_0115:
					num = 13;
					continue;
					IL_00bc:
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
						goto __obf_state_659_default;
			__obf_state_659_3:
				if (((ZoneCultivateSurveyStoryInfo)(this)).IsFinish)
				{
					goto __obf_state_659_1;
				}
				goto IL_006b;
			__obf_state_659_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSurveyStoryInfo)(this)).StartTime));
				goto IL_0049;
			__obf_state_659_4:
				if (((ZoneCultivateSurveyStoryInfo)(this)).Name.Length != 0)
				{
					goto __obf_state_659_0;
				}
				goto IL_0149;
			__obf_state_659_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_659_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSurveyStoryInfo)(this)).Id));
				goto IL_0111;
			__obf_state_659_8:
				if (_unknownFields != null)
				{
					goto __obf_state_659_5;
				}
				return;
			__obf_state_659_default:
				if (((ZoneCultivateSurveyStoryInfo)(this)).Id != 0)
				{
					goto __obf_state_659_12;
				}
				goto IL_0111;
			__obf_state_659_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateSurveyStoryInfo)(this)).IsFinish ? ((byte)1) : ((byte)0))) != 0);
				goto IL_006b;
			__obf_state_659_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneCultivateSurveyStoryInfo)(this)).Name));
				goto IL_0149;
			__obf_state_659_13:
				if (((ZoneCultivateSurveyStoryInfo)(this)).StartTime != 0)
				{
					goto __obf_state_659_6;
				}
				goto IL_0049;
			__obf_state_659_2:
				if (((ZoneCultivateSurveyStoryInfo)(this)).SurveyId != 0)
				{
					goto __obf_state_659_10;
				}
				goto IL_01e5;
			__obf_state_659_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSurveyStoryInfo)(this)).EndTime));
				goto IL_009b;
			__obf_state_659_11:
				if (((ZoneCultivateSurveyStoryInfo)(this)).EndTime != 0)
				{
					goto __obf_state_659_9;
				}
				goto IL_009b;
			__obf_state_659_10:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSurveyStoryInfo)(this)).SurveyId));
					goto IL_01e5;
				}
			IL_006b:
				goto __obf_state_659_8;
			IL_009b:
				goto __obf_state_659_3;
			IL_0149:
				goto __obf_state_659_13;
			IL_01e5:
				goto __obf_state_659_4;
			IL_0049:
				goto __obf_state_659_11;
			IL_0111:
				goto __obf_state_659_2;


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
				case 6:
					if (((ZoneCultivateSurveyStoryInfo)(this)).IsFinish)
					{
						num = 7;
						continue;
					}
					goto IL_018c;
				case 13:
					if (((ZoneCultivateSurveyStoryInfo)(this)).StartTime != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0166;
				default:
					num2 = 0;
					if (((ZoneCultivateSurveyStoryInfo)(this)).Id != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0046;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += 2;
					goto IL_018c;
				case 11:
					if (((ZoneCultivateSurveyStoryInfo)(this)).Name.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00c1;
				case 10:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateSurveyStoryInfo)(this)).Id))));
					goto IL_0046;
				case 0:
					if (((ZoneCultivateSurveyStoryInfo)(this)).EndTime != 0)
					{
						num = 4;
						continue;
					}
					goto IL_012b;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSurveyStoryInfo)(this)).StartTime))));
					goto IL_0166;
				case 12:
					if (((ZoneCultivateSurveyStoryInfo)(this)).SurveyId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01d1;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneCultivateSurveyStoryInfo)(this)).Name));
					goto IL_00c1;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSurveyStoryInfo)(this)).EndTime));
					goto IL_012b;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSurveyStoryInfo)(this)).SurveyId));
						goto IL_01d1;
					}
					IL_0046:
					num = 12;
					continue;
					IL_01d1:
					num = 11;
					continue;
					IL_018c:
					num = 5;
					continue;
					IL_012b:
					num = 6;
					continue;
					IL_0166:
					num = 0;
					continue;
					IL_00c1:
					num = 13;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSurveyStoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_660_default;
			__obf_state_660_0:
				((ZoneCultivateSurveyStoryInfo)(this)).IsFinish = ((((ZoneCultivateSurveyStoryInfo)(other)).IsFinish ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0092;
			__obf_state_660_4:
				((ZoneCultivateSurveyStoryInfo)(this)).SurveyId = (((ZoneCultivateSurveyStoryInfo)(other)).SurveyId);
				goto IL_0116;
			__obf_state_660_7:
				if (((ZoneCultivateSurveyStoryInfo)(other)).EndTime != 0)
				{
					goto __obf_state_660_6;
				}
				goto IL_0130;
			__obf_state_660_3:
				if (((ZoneCultivateSurveyStoryInfo)(other)).IsFinish)
				{
					goto __obf_state_660_0;
				}
				goto IL_0092;
			__obf_state_660_1:
				if (((ZoneCultivateSurveyStoryInfo)(other)).SurveyId != 0)
				{
					goto __obf_state_660_4;
				}
				goto IL_0116;
			__obf_state_660_5:
				if (((ZoneCultivateSurveyStoryInfo)(other)).StartTime != 0)
				{
					goto __obf_state_660_11;
				}
				goto IL_01ad;
			__obf_state_660_8:
				if (((ZoneCultivateSurveyStoryInfo)(other)).Name.Length != 0)
				{
					goto __obf_state_660_9;
				}
				goto IL_009d;
			__obf_state_660_9:
				((ZoneCultivateSurveyStoryInfo)(this)).Name = (string)(((ZoneCultivateSurveyStoryInfo)(other)).Name);
				goto IL_009d;
			__obf_state_660_default:
				if (((ZoneCultivateSurveyStoryInfo)(other)).Id != 0)
				{
					goto __obf_state_660_10;
				}
				goto IL_0169;
			__obf_state_660_6:
				((ZoneCultivateSurveyStoryInfo)(this)).EndTime = (((ZoneCultivateSurveyStoryInfo)(other)).EndTime);
				goto IL_0130;
			__obf_state_660_10:
				((ZoneCultivateSurveyStoryInfo)(this)).Id = (((ZoneCultivateSurveyStoryInfo)(other)).Id);
				goto IL_0169;
			__obf_state_660_11:
				((ZoneCultivateSurveyStoryInfo)(this)).StartTime = (((ZoneCultivateSurveyStoryInfo)(other)).StartTime);
				goto IL_01ad;
			__obf_state_660_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0092:
				goto __obf_state_660_2;
			IL_0169:
				goto __obf_state_660_1;
			IL_0130:
				goto __obf_state_660_3;
			IL_009d:
				goto __obf_state_660_5;
			IL_01ad:
				goto __obf_state_660_7;
			IL_0116:
				goto __obf_state_660_8;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 13:
						((ZoneCultivateSurveyStoryInfo)(this)).StartTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneCultivateSurveyStoryInfo)(this)).IsFinish = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 14:
						num = ((num2 != (uint)32) ? 9 : 13);
						continue;
					case 3:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0110;
						}
						num = 0;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 == (uint)8) ? 2 : 5);
						continue;
					case 2:
						((ZoneCultivateSurveyStoryInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((ZoneCultivateSurveyStoryInfo)(this)).SurveyId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 8:
						((ZoneCultivateSurveyStoryInfo)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 > (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 14 : 7);
						continue;
					case 9:
						num = ((num2 != (uint)(40)) ? 3 : 4);
						continue;
					case 11:
						if (num2 == (uint)(26))
						{
							num = 8;
							continue;
						}
						goto IL_0110;
					case 5:
						num = ((num2 != (uint)16) ? 11 : 12);
						continue;
					case 4:
						{
							((ZoneCultivateSurveyStoryInfo)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0110:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}

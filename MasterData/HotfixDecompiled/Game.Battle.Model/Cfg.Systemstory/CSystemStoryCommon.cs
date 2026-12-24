namespace Cfg.Systemstory
{
	public sealed class CSystemStoryCommon : IMessage<CSystemStoryCommon>, IMessage, IEquatable<CSystemStoryCommon>, IDeepCloneable<CSystemStoryCommon>, IBufferMessage
	{
		private static readonly MessageParser<CSystemStoryCommon> _parser = new MessageParser<CSystemStoryCommon>(() => new CSystemStoryCommon());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ModuleTypeFieldNumber = 2;

		private EModuleType moduleType_;

		public const int StoryIDTypeFieldNumber = 3;

		private EStoryIDType storyIDType_;

		public const int LogicIDFieldNumber = 4;

		private int logicID_;

		public const int StoryIDFieldNumber = 5;

		private int storyID_;

		public const int PriorityFieldNumber = 6;

		private int priority_;

		public const int StoryPlaybackTimeFieldNumber = 7;

		private StoryPlaybackTimeBase storyPlaybackTime_;

		public const int UnlockConditionsFieldNumber = 8;

		private SystemStoryConditionBase unlockConditions_;

		[DebuggerNonUserCode]
		public static MessageParser<CSystemStoryCommon> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSystemstoryReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSystemStoryCommon.Descriptor;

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
		public EModuleType ModuleType
		{
			get
			{
				return moduleType_;
			}
			set
			{
				moduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EStoryIDType StoryIDType
		{
			get
			{
				return storyIDType_;
			}
			set
			{
				storyIDType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LogicID
		{
			get
			{
				return logicID_;
			}
			set
			{
				logicID_ = value;
			}
		}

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
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StoryPlaybackTimeBase StoryPlaybackTime
		{
			get
			{
				return storyPlaybackTime_;
			}
			set
			{
				storyPlaybackTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public SystemStoryConditionBase UnlockConditions
		{
			get
			{
				return unlockConditions_;
			}
			set
			{
				unlockConditions_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CSystemStoryCommon()
		{
		}

		[DebuggerNonUserCode]
		public CSystemStoryCommon(CSystemStoryCommon other)
		{
			int num = 1;
			CSystemStoryCommon cSystemStoryCommon5 = default;
			CSystemStoryCommon cSystemStoryCommon3 = default;
			CSystemStoryCommon cSystemStoryCommon4 = default;
			object obj3 = default;
			CSystemStoryCommon cSystemStoryCommon = default;
			object obj = default;
			while (true)
			{
				CSystemStoryCommon cSystemStoryCommon6;
				object obj4;
				CSystemStoryCommon cSystemStoryCommon2;
				object obj2;
				switch (num)
				{
				case 2:
					cSystemStoryCommon6 = cSystemStoryCommon5;
					obj4 = null;
					goto IL_0112;
				case 3:
					cSystemStoryCommon6 = cSystemStoryCommon5;
					obj4 = ((SystemStoryConditionBase)(other.unlockConditions_)).Clone();
					goto IL_0112;
				case 0:
					cSystemStoryCommon2 = cSystemStoryCommon3;
					obj2 = null;
					goto IL_00eb;
				case 5:
					cSystemStoryCommon4.storyPlaybackTime_ = (StoryPlaybackTimeBase)obj3;
					if (other.unlockConditions_ == null)
					{
						cSystemStoryCommon5 = this;
						num = 2;
					}
					else
					{
						cSystemStoryCommon5 = this;
						num = 3;
					}
					continue;
				case 6:
					cSystemStoryCommon2 = cSystemStoryCommon3;
					obj2 = ((StoryPlaybackTimeBase)(other.storyPlaybackTime_)).Clone();
					goto IL_00eb;
				case 4:
					{
						cSystemStoryCommon.unlockConditions_ = (SystemStoryConditionBase)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0112:
					obj = obj4;
					cSystemStoryCommon = cSystemStoryCommon6;
					num = 4;
					continue;
					IL_00eb:
					obj3 = obj2;
					cSystemStoryCommon4 = cSystemStoryCommon2;
					num = 5;
					continue;
				}
				this..ctor();
				iD_ = other.iD_;
				moduleType_ = other.moduleType_;
				storyIDType_ = other.storyIDType_;
				logicID_ = other.logicID_;
				storyID_ = other.storyID_;
				priority_ = other.priority_;
				if (other.storyPlaybackTime_ == null)
				{
					cSystemStoryCommon3 = this;
					num = 0;
				}
				else
				{
					cSystemStoryCommon3 = this;
					num = 6;
				}
			}
		}

		[DebuggerNonUserCode]
		public CSystemStoryCommon Clone()
		{
			return new CSystemStoryCommon(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSystemStoryCommon)(this)).Equals((CSystemStoryCommon)(other as CSystemStoryCommon));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSystemStoryCommon other)
		{
			int num = ((other != null) ? 9 : 3);
			while (true)
			{
				switch (num)
				{
				case 17:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 8:
					num = ((!object.Equals(((CSystemStoryCommon)(this)).UnlockConditions, ((CSystemStoryCommon)(other)).UnlockConditions)) ? 18 : 1);
					break;
				case 12:
					num = ((((CSystemStoryCommon)(this)).StoryID != ((CSystemStoryCommon)(other)).StoryID) ? 0 : 19);
					break;
				case 13:
					num = ((((CSystemStoryCommon)(this)).ID == ((CSystemStoryCommon)(other)).ID) ? 10 : 17);
					break;
				case 16:
					return (byte)(0) != 0;
				case 19:
					num = ((((CSystemStoryCommon)(this)).Priority != ((CSystemStoryCommon)(other)).Priority) ? 15 : 6);
					break;
				case 11:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = (object.Equals(((CSystemStoryCommon)(this)).StoryPlaybackTime, ((CSystemStoryCommon)(other)).StoryPlaybackTime) ? 8 : 2);
					break;
				case 5:
					num = ((((CSystemStoryCommon)(this)).LogicID == ((CSystemStoryCommon)(other)).LogicID) ? 12 : 16);
					break;
				case 18:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 11 : 13);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((CSystemStoryCommon)(this)).ModuleType != ((CSystemStoryCommon)(other)).ModuleType) ? 14 : 4);
					break;
				case 14:
					return (byte)(0) != 0;
				case 4:
					num = ((((CSystemStoryCommon)(this)).StoryIDType == ((CSystemStoryCommon)(other)).StoryIDType) ? 5 : 7);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num2 = ExprUtility.Xor((num2), (((CSystemStoryCommon)(this)).StoryIDType.GetHashCode()));
					goto IL_01b6;
				case 10:
					num2 ^= ((CSystemStoryCommon)(this)).StoryPlaybackTime.GetHashCode();
					goto IL_025f;
				case 15:
					num2 ^= ((CSystemStoryCommon)(this)).UnlockConditions.GetHashCode();
					goto IL_01fc;
				case 17:
					if (unlockConditions_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_01fc;
				case 7:
					num2 = ExprUtility.Xor((num2), (((CSystemStoryCommon)(this)).Priority.GetHashCode()));
					goto IL_005b;
				case 9:
					if (((CSystemStoryCommon)(this)).StoryIDType != EStoryIDType.LogicId)
					{
						num = 13;
						continue;
					}
					goto IL_01b6;
				case 14:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 11:
					if (((CSystemStoryCommon)(this)).StoryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0220;
				case 0:
					if (((CSystemStoryCommon)(this)).LogicID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0253;
				case 8:
					num2 ^= ((CSystemStoryCommon)(this)).ID.GetHashCode();
					goto IL_0097;
				case 4:
					num2 ^= ((CSystemStoryCommon)(this)).ModuleType.GetHashCode();
					goto IL_00d3;
				case 2:
					if (storyPlaybackTime_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_025f;
				case 12:
					num2 ^= ((CSystemStoryCommon)(this)).LogicID.GetHashCode();
					goto IL_0253;
				case 16:
					if (((CSystemStoryCommon)(this)).ModuleType != EModuleType.Preface)
					{
						num = 4;
						continue;
					}
					goto IL_00d3;
				case 1:
					if (((CSystemStoryCommon)(this)).Priority != 0)
					{
						num = 7;
						continue;
					}
					goto IL_005b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CSystemStoryCommon)(this)).ID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0097;
				case 3:
					num2 ^= ((CSystemStoryCommon)(this)).StoryID.GetHashCode();
					goto IL_0220;
				case 6:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_005b:
					num = 2;
					continue;
					IL_01b6:
					num = 0;
					continue;
					IL_00d3:
					num = 9;
					continue;
					IL_0097:
					num = 16;
					continue;
					IL_01fc:
					num = 14;
					continue;
					IL_0253:
					num = 11;
					continue;
					IL_0220:
					num = 1;
					continue;
					IL_025f:
					num = 17;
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
						goto __obf_state_360_default;
			__obf_state_360_4:
				if (_unknownFields != null)
				{
					goto __obf_state_360_0;
				}
				return;
			__obf_state_360_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSystemStoryCommon)(this)).ID));
				goto IL_01af;
			__obf_state_360_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSystemStoryCommon)(this)).StoryID));
				goto IL_0203;
			__obf_state_360_11:
				if (((CSystemStoryCommon)(this)).StoryID != 0)
				{
					goto __obf_state_360_8;
				}
				goto IL_0203;
			__obf_state_360_9:
				if (storyPlaybackTime_ != null)
				{
					goto __obf_state_360_7;
				}
				goto IL_00ee;
			__obf_state_360_17:
				if (((CSystemStoryCommon)(this)).Priority != 0)
				{
					goto __obf_state_360_2;
				}
				goto IL_02a8;
			__obf_state_360_1:
				if (((CSystemStoryCommon)(this)).LogicID != 0)
				{
					goto __obf_state_360_10;
				}
				goto IL_01eb;
			__obf_state_360_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CSystemStoryCommon)(this)).ModuleType));
				goto IL_0247;
			__obf_state_360_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_360_default:
				if (((CSystemStoryCommon)(this)).ID != 0)
				{
					goto __obf_state_360_13;
				}
				goto IL_01af;
			__obf_state_360_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CSystemStoryCommon)(this)).StoryIDType));
				goto IL_00f9;
			__obf_state_360_12:
				if (unlockConditions_ != null)
				{
					goto __obf_state_360_15;
				}
				goto IL_01a4;
			__obf_state_360_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSystemStoryCommon)(this)).Priority));
				goto IL_02a8;
			__obf_state_360_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSystemStoryCommon)(this)).LogicID));
				goto IL_01eb;
			__obf_state_360_6:
				if (((CSystemStoryCommon)(this)).StoryIDType != EStoryIDType.LogicId)
				{
					goto __obf_state_360_16;
				}
				goto IL_00f9;
			__obf_state_360_5:
				if (((CSystemStoryCommon)(this)).ModuleType != EModuleType.Preface)
				{
					goto __obf_state_360_3;
				}
				goto IL_0247;
			__obf_state_360_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CSystemStoryCommon)(this)).StoryPlaybackTime));
				goto IL_00ee;
			__obf_state_360_15:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CSystemStoryCommon)(this)).UnlockConditions));
					goto IL_01a4;
				}
			IL_00ee:
				goto __obf_state_360_12;
			IL_01a4:
				goto __obf_state_360_4;
			IL_00f9:
				goto __obf_state_360_1;
			IL_0247:
				goto __obf_state_360_6;
			IL_0203:
				goto __obf_state_360_17;
			IL_01eb:
				goto __obf_state_360_11;
			IL_02a8:
				goto __obf_state_360_9;
			IL_01af:
				goto __obf_state_360_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CSystemStoryCommon)(this)).ID))));
					goto IL_024f;
				case 9:
					if (storyPlaybackTime_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_00f9;
				case 2:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 5:
					if (unlockConditions_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_02d7;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 11:
					if (((CSystemStoryCommon)(this)).StoryID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00d8;
				case 0:
					if (((CSystemStoryCommon)(this)).LogicID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_025a;
				case 4:
					if (((CSystemStoryCommon)(this)).ModuleType != EModuleType.Preface)
					{
						num = 3;
						continue;
					}
					goto IL_00e3;
				default:
					num2 = 0;
					if (((CSystemStoryCommon)(this)).ID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_024f;
				case 7:
					if (((CSystemStoryCommon)(this)).Priority != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0265;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSystemStoryCommon)(this)).LogicID));
					goto IL_025a;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSystemStoryCommon)(this)).Priority));
					goto IL_0265;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((CSystemStoryCommon)(this)).StoryPlaybackTime))));
					goto IL_00f9;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((CSystemStoryCommon)(this)).UnlockConditions))));
					goto IL_02d7;
				case 17:
					if (((CSystemStoryCommon)(this)).StoryIDType != EStoryIDType.LogicId)
					{
						num = 10;
						continue;
					}
					goto IL_0059;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CSystemStoryCommon)(this)).StoryIDType));
					goto IL_0059;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CSystemStoryCommon)(this)).ModuleType))))));
					goto IL_00e3;
				case 13:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSystemStoryCommon)(this)).StoryID));
						goto IL_00d8;
					}
					IL_00f9:
					num = 5;
					continue;
					IL_0059:
					num = 0;
					continue;
					IL_02d7:
					num = 2;
					continue;
					IL_0265:
					num = 9;
					continue;
					IL_00e3:
					num = 17;
					continue;
					IL_025a:
					num = 11;
					continue;
					IL_024f:
					num = 4;
					continue;
					IL_00d8:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSystemStoryCommon other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_361_default;
			__obf_state_361_13:
				((CSystemStoryCommon)(this)).StoryPlaybackTime = (StoryPlaybackTimeBase)(new StoryPlaybackTimeBase());
				goto IL_0149;
			__obf_state_361_17:
				if (other.unlockConditions_ != null)
				{
					goto __obf_state_361_4;
				}
				goto IL_01ac;
			__obf_state_361_14:
				if (((CSystemStoryCommon)(other)).LogicID != 0)
				{
					goto __obf_state_361_0;
				}
				goto IL_0128;
			__obf_state_361_1:
				if (((CSystemStoryCommon)(other)).StoryID != 0)
				{
					goto __obf_state_361_2;
				}
				goto IL_0105;
			__obf_state_361_7:
				((CSystemStoryCommon)(this)).ID = (((CSystemStoryCommon)(other)).ID);
				goto IL_0154;
			__obf_state_361_2:
				((CSystemStoryCommon)(this)).StoryID = (((CSystemStoryCommon)(other)).StoryID);
				goto IL_0105;
			__obf_state_361_11:
				((CSystemStoryCommon)(this)).StoryIDType = (EStoryIDType)((int)((CSystemStoryCommon)(other)).StoryIDType);
				goto IL_00ae;
			__obf_state_361_4:
				if (unlockConditions_ == null)
				{
					goto __obf_state_361_18;
				}
				goto IL_0133;
			__obf_state_361_6:
				if (((CSystemStoryCommon)(other)).Priority != 0)
				{
					goto __obf_state_361_20;
				}
				goto IL_013e;
			__obf_state_361_15:
				((SystemStoryConditionBase)(((CSystemStoryCommon)(this)).UnlockConditions)).MergeFrom((SystemStoryConditionBase)(((CSystemStoryCommon)(other)).UnlockConditions));
				goto IL_01ac;
			__obf_state_361_default:
				if (((CSystemStoryCommon)(other)).ID != 0)
				{
					goto __obf_state_361_7;
				}
				goto IL_0154;
			__obf_state_361_8:
				if (((CSystemStoryCommon)(other)).ModuleType != EModuleType.Preface)
				{
					goto __obf_state_361_19;
				}
				goto IL_02c3;
			__obf_state_361_20:
				((CSystemStoryCommon)(this)).Priority = (((CSystemStoryCommon)(other)).Priority);
				goto IL_013e;
			__obf_state_361_19:
				((CSystemStoryCommon)(this)).ModuleType = (EModuleType)((int)((CSystemStoryCommon)(other)).ModuleType);
				goto IL_02c3;
			__obf_state_361_3:
				if (storyPlaybackTime_ == null)
				{
					goto __obf_state_361_13;
				}
				goto IL_0149;
			__obf_state_361_12:
				((StoryPlaybackTimeBase)(((CSystemStoryCommon)(this)).StoryPlaybackTime)).MergeFrom((StoryPlaybackTimeBase)(((CSystemStoryCommon)(other)).StoryPlaybackTime));
				goto IL_023f;
			__obf_state_361_10:
				if (((CSystemStoryCommon)(other)).StoryIDType != EStoryIDType.LogicId)
				{
					goto __obf_state_361_11;
				}
				goto IL_00ae;
			__obf_state_361_18:
				((CSystemStoryCommon)(this)).UnlockConditions = (SystemStoryConditionBase)(new SystemStoryConditionBase());
				goto IL_0133;
			__obf_state_361_5:
				if (other.storyPlaybackTime_ != null)
				{
					goto __obf_state_361_3;
				}
				goto IL_023f;
			__obf_state_361_0:
				((CSystemStoryCommon)(this)).LogicID = (((CSystemStoryCommon)(other)).LogicID);
				goto IL_0128;
			__obf_state_361_16:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01ac:
				goto __obf_state_361_16;
			IL_0105:
				goto __obf_state_361_6;
			IL_023f:
				goto __obf_state_361_17;
			IL_02c3:
				goto __obf_state_361_10;
			IL_0128:
				goto __obf_state_361_1;
			IL_013e:
				goto __obf_state_361_5;
			IL_0149:
				goto __obf_state_361_12;
			IL_0133:
				goto __obf_state_361_15;
			IL_00ae:
				goto __obf_state_361_14;
			IL_0154:
				goto __obf_state_361_8;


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
				int num = 22;
				while (true)
				{
					switch (num)
					{
					case 13:
						num = ((num2 <= (uint)16) ? 12 : 6);
						continue;
					case 0:
						((CSystemStoryCommon)(this)).ModuleType = (EModuleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 23:
						((CSystemStoryCommon)(this)).StoryIDType = (EStoryIDType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						num = ((num2 == (uint)(40)) ? 20 : 21);
						continue;
					case 21:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_025c;
						}
						num = 2;
						continue;
					case 6:
						num = ((num2 != (uint)(24)) ? 17 : 23);
						continue;
					case 18:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						if (storyPlaybackTime_ == null)
						{
							num = 24;
							continue;
						}
						goto IL_009d;
					case 15:
						if (num2 != (uint)16)
						{
							goto IL_025c;
						}
						num = 0;
						continue;
					default:
						num = ((num2 > (uint)32) ? 11 : 13);
						continue;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CSystemStoryCommon)(this)).UnlockConditions));
						break;
					case 4:
						((CSystemStoryCommon)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 19 : 8);
						continue;
					case 5:
						if (num2 == (uint)66)
						{
							num = 9;
							continue;
						}
						goto IL_025c;
					case 17:
						if (num2 != (uint)32)
						{
							goto IL_025c;
						}
						num = 7;
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CSystemStoryCommon)(this)).StoryPlaybackTime));
						break;
					case 2:
						((CSystemStoryCommon)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 24:
						((CSystemStoryCommon)(this)).StoryPlaybackTime = (StoryPlaybackTimeBase)(new StoryPlaybackTimeBase());
						goto IL_009d;
					case 20:
						((CSystemStoryCommon)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 == (uint)8) ? 4 : 15);
						continue;
					case 9:
						if (unlockConditions_ == null)
						{
							num = 16;
							continue;
						}
						goto IL_0181;
					case 16:
						((CSystemStoryCommon)(this)).UnlockConditions = (SystemStoryConditionBase)(new SystemStoryConditionBase());
						goto IL_0181;
					case 7:
						((CSystemStoryCommon)(this)).LogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						{
							num = ((num2 == (uint)(58)) ? 10 : 5);
							continue;
						}
						IL_025c:
						num = 18;
						continue;
						IL_0181:
						num = 14;
						continue;
						IL_009d:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}

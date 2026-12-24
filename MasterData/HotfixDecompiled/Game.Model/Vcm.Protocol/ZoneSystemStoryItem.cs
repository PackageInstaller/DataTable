namespace Vcm.Protocol
{
	public sealed class ZoneSystemStoryItem : IMessage<ZoneSystemStoryItem>, IMessage, IEquatable<ZoneSystemStoryItem>, IDeepCloneable<ZoneSystemStoryItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneSystemStoryItem> _parser = new MessageParser<ZoneSystemStoryItem>(() => new ZoneSystemStoryItem());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int ModuleTypeFieldNumber = 2;

		private int moduleType_;

		public const int StoryIdTypeFieldNumber = 3;

		private int storyIdType_;

		public const int StoryIdFieldNumber = 4;

		private int storyId_;

		public const int PriorityFieldNumber = 5;

		private int priority_;

		public const int PlayTimeFieldNumber = 6;

		private StoryPlaybackTimeBase playTime_;

		public const int StatusFieldNumber = 7;

		private int status_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneSystemStoryItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[36];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneSystemStoryItem.Descriptor;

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
		public int ModuleType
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
		public int StoryIdType
		{
			get
			{
				return storyIdType_;
			}
			set
			{
				storyIdType_ = value;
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
		public StoryPlaybackTimeBase PlayTime
		{
			get
			{
				return playTime_;
			}
			set
			{
				playTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneSystemStoryItem()
		{
		}

		[DebuggerNonUserCode]
		public ZoneSystemStoryItem(ZoneSystemStoryItem other)
		{
			int num = 3;
			ZoneSystemStoryItem zoneSystemStoryItem3 = default;
			ZoneSystemStoryItem zoneSystemStoryItem = default;
			object obj = default;
			while (true)
			{
				ZoneSystemStoryItem zoneSystemStoryItem2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneSystemStoryItem2 = zoneSystemStoryItem3;
					obj2 = ((StoryPlaybackTimeBase)(other.playTime_)).Clone();
					goto IL_00a2;
				case 2:
					zoneSystemStoryItem2 = zoneSystemStoryItem3;
					obj2 = null;
					goto IL_00a2;
				case 0:
					{
						zoneSystemStoryItem.playTime_ = (StoryPlaybackTimeBase)obj;
						status_ = other.status_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a2:
					obj = obj2;
					zoneSystemStoryItem = zoneSystemStoryItem2;
					num = 0;
					continue;
				}
				this..ctor();
				id_ = other.id_;
				moduleType_ = other.moduleType_;
				storyIdType_ = other.storyIdType_;
				storyId_ = other.storyId_;
				priority_ = other.priority_;
				if (other.playTime_ == null)
				{
					zoneSystemStoryItem3 = this;
					num = 2;
				}
				else
				{
					zoneSystemStoryItem3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneSystemStoryItem Clone()
		{
			return new ZoneSystemStoryItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneSystemStoryItem)(this)).Equals((ZoneSystemStoryItem)(other as ZoneSystemStoryItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneSystemStoryItem other)
		{
			int num = ((other != null) ? 16 : 8);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneSystemStoryItem)(this)).Priority != ((ZoneSystemStoryItem)(other)).Priority) ? 11 : 15);
					break;
				case 7:
					num = ((((ZoneSystemStoryItem)(this)).Id == ((ZoneSystemStoryItem)(other)).Id) ? 10 : 1);
					break;
				case 11:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 15:
					num = (object.Equals(((ZoneSystemStoryItem)(this)).PlayTime, ((ZoneSystemStoryItem)(other)).PlayTime) ? 6 : 5);
					break;
				case 14:
					num = ((((ZoneSystemStoryItem)(this)).StoryId != ((ZoneSystemStoryItem)(other)).StoryId) ? 17 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((ZoneSystemStoryItem)(this)).ModuleType != ((ZoneSystemStoryItem)(other)).ModuleType) ? 0 : 13);
					break;
				case 13:
					num = ((((ZoneSystemStoryItem)(this)).StoryIdType != ((ZoneSystemStoryItem)(other)).StoryIdType) ? 4 : 14);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = ((other != this) ? 7 : 9);
					break;
				case 6:
					num = ((((ZoneSystemStoryItem)(this)).Status == ((ZoneSystemStoryItem)(other)).Status) ? 12 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 ^= ((ZoneSystemStoryItem)(this)).Status.GetHashCode();
					goto IL_0180;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 13:
					num2 ^= ((ZoneSystemStoryItem)(this)).PlayTime.GetHashCode();
					goto IL_00a4;
				case 11:
					num2 = ExprUtility.Xor((num2), (((ZoneSystemStoryItem)(this)).StoryIdType.GetHashCode()));
					goto IL_0099;
				case 1:
					if (((ZoneSystemStoryItem)(this)).Priority != 0)
					{
						num = 10;
						continue;
					}
					goto IL_026e;
				case 4:
					if (((ZoneSystemStoryItem)(this)).ModuleType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0110;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneSystemStoryItem)(this)).ModuleType.GetHashCode()));
					goto IL_0110;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneSystemStoryItem)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0279;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneSystemStoryItem)(this)).StoryId.GetHashCode()));
					goto IL_0105;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((ZoneSystemStoryItem)(this)).Id.GetHashCode();
					goto IL_0279;
				case 8:
					if (((ZoneSystemStoryItem)(this)).StoryIdType != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0099;
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZoneSystemStoryItem)(this)).Priority.GetHashCode()));
					goto IL_026e;
				case 7:
					if (playTime_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_00a4;
				case 14:
					if (((ZoneSystemStoryItem)(this)).StoryId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0105;
				case 15:
					{
						if (((ZoneSystemStoryItem)(this)).Status != 0)
						{
							num = 12;
							continue;
						}
						goto IL_0180;
					}
					IL_0099:
					num = 14;
					continue;
					IL_00a4:
					num = 15;
					continue;
					IL_0105:
					num = 1;
					continue;
					IL_0279:
					num = 4;
					continue;
					IL_0180:
					num = 2;
					continue;
					IL_0110:
					num = 8;
					continue;
					IL_026e:
					num = 7;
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
						goto __obf_state_543_default;
			__obf_state_543_6:
				if (playTime_ != null)
				{
					goto __obf_state_543_3;
				}
				goto IL_023c;
			__obf_state_543_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneSystemStoryItem)(this)).Id));
				goto IL_010a;
			__obf_state_543_15:
				if (((ZoneSystemStoryItem)(this)).Status != 0)
				{
					goto __obf_state_543_14;
				}
				goto IL_0136;
			__obf_state_543_default:
				if (((ZoneSystemStoryItem)(this)).Id != 0)
				{
					goto __obf_state_543_4;
				}
				goto IL_010a;
			__obf_state_543_8:
				if (((ZoneSystemStoryItem)(this)).StoryIdType != 0)
				{
					goto __obf_state_543_5;
				}
				goto IL_0120;
			__obf_state_543_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneSystemStoryItem)(this)).Priority));
				goto IL_02c8;
			__obf_state_543_9:
				if (((ZoneSystemStoryItem)(this)).StoryId != 0)
				{
					goto __obf_state_543_1;
				}
				goto IL_012b;
			__obf_state_543_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneSystemStoryItem)(this)).StoryId));
				goto IL_012b;
			__obf_state_543_10:
				if (_unknownFields != null)
				{
					goto __obf_state_543_0;
				}
				return;
			__obf_state_543_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneSystemStoryItem)(this)).StoryIdType));
				goto IL_0120;
			__obf_state_543_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneSystemStoryItem)(this)).Status));
				goto IL_0136;
			__obf_state_543_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneSystemStoryItem)(this)).ModuleType));
				goto IL_027e;
			__obf_state_543_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneSystemStoryItem)(this)).PlayTime));
				goto IL_023c;
			__obf_state_543_12:
				if (((ZoneSystemStoryItem)(this)).Priority != 0)
				{
					goto __obf_state_543_11;
				}
				goto IL_02c8;
			__obf_state_543_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_543_2:
				{
					if (((ZoneSystemStoryItem)(this)).ModuleType != 0)
					{
						goto __obf_state_543_13;
					}
					goto IL_027e;
				}
			IL_023c:
				goto __obf_state_543_15;
			IL_027e:
				goto __obf_state_543_8;
			IL_0136:
				goto __obf_state_543_10;
			IL_012b:
				goto __obf_state_543_12;
			IL_02c8:
				goto __obf_state_543_6;
			IL_010a:
				goto __obf_state_543_2;
			IL_0120:
				goto __obf_state_543_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneSystemStoryItem)(this)).Priority))))));
					goto IL_01ec;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneSystemStoryItem)(this)).Status))));
					goto IL_02f7;
				case 8:
					if (((ZoneSystemStoryItem)(this)).StoryId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_010e;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneSystemStoryItem)(this)).ModuleType))));
					goto IL_0186;
				default:
					num2 = 0;
					if (((ZoneSystemStoryItem)(this)).Id != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00f8;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneSystemStoryItem)(this)).Id))));
					goto IL_00f8;
				case 7:
					if (((ZoneSystemStoryItem)(this)).Status != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02f7;
				case 12:
					if (((ZoneSystemStoryItem)(this)).StoryIdType != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0071;
				case 1:
					if (playTime_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_030d;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneSystemStoryItem)(this)).StoryId))));
					goto IL_010e;
				case 15:
					if (((ZoneSystemStoryItem)(this)).Priority != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01ec;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneSystemStoryItem)(this)).PlayTime));
					goto IL_030d;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneSystemStoryItem)(this)).StoryIdType));
					goto IL_0071;
				case 10:
					if (((ZoneSystemStoryItem)(this)).ModuleType != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0186;
				case 6:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_010e:
					num = 15;
					continue;
					IL_030d:
					num = 7;
					continue;
					IL_02f7:
					num = 6;
					continue;
					IL_0071:
					num = 8;
					continue;
					IL_01ec:
					num = 1;
					continue;
					IL_00f8:
					num = 10;
					continue;
					IL_0186:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneSystemStoryItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_544_default;
			__obf_state_544_6:
				if (((ZoneSystemStoryItem)(other)).StoryIdType != 0)
				{
					goto __obf_state_544_1;
				}
				goto IL_0074;
			__obf_state_544_5:
				if (playTime_ == null)
				{
					goto __obf_state_544_13;
				}
				goto IL_0250;
			__obf_state_544_14:
				if (other.playTime_ != null)
				{
					goto __obf_state_544_5;
				}
				goto IL_00ea;
			__obf_state_544_15:
				((ZoneSystemStoryItem)(this)).Status = (((ZoneSystemStoryItem)(other)).Status);
				goto IL_0270;
			__obf_state_544_13:
				((ZoneSystemStoryItem)(this)).PlayTime = (StoryPlaybackTimeBase)(new StoryPlaybackTimeBase());
				goto IL_0250;
			__obf_state_544_9:
				if (((ZoneSystemStoryItem)(other)).Status != 0)
				{
					goto __obf_state_544_15;
				}
				goto IL_0270;
			__obf_state_544_default:
				if (((ZoneSystemStoryItem)(other)).Id != 0)
				{
					goto __obf_state_544_10;
				}
				goto IL_027b;
			__obf_state_544_1:
				((ZoneSystemStoryItem)(this)).StoryIdType = (((ZoneSystemStoryItem)(other)).StoryIdType);
				goto IL_0074;
			__obf_state_544_0:
				((ZoneSystemStoryItem)(this)).ModuleType = (((ZoneSystemStoryItem)(other)).ModuleType);
				goto IL_022f;
			__obf_state_544_10:
				((ZoneSystemStoryItem)(this)).Id = (((ZoneSystemStoryItem)(other)).Id);
				goto IL_027b;
			__obf_state_544_2:
				if (((ZoneSystemStoryItem)(other)).ModuleType != 0)
				{
					goto __obf_state_544_0;
				}
				goto IL_022f;
			__obf_state_544_8:
				((ZoneSystemStoryItem)(this)).Priority = (((ZoneSystemStoryItem)(other)).Priority);
				goto IL_01ba;
			__obf_state_544_11:
				if (((ZoneSystemStoryItem)(other)).StoryId != 0)
				{
					goto __obf_state_544_12;
				}
				goto IL_006c;
			__obf_state_544_12:
				((ZoneSystemStoryItem)(this)).StoryId = (((ZoneSystemStoryItem)(other)).StoryId);
				goto IL_006c;
			__obf_state_544_3:
				((StoryPlaybackTimeBase)(((ZoneSystemStoryItem)(this)).PlayTime)).MergeFrom((StoryPlaybackTimeBase)(((ZoneSystemStoryItem)(other)).PlayTime));
				goto IL_00ea;
			__obf_state_544_16:
				if (((ZoneSystemStoryItem)(other)).Priority != 0)
				{
					goto __obf_state_544_8;
				}
				goto IL_01ba;
			__obf_state_544_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ea:
				goto __obf_state_544_9;
			IL_006c:
				goto __obf_state_544_16;
			IL_01ba:
				goto __obf_state_544_14;
			IL_022f:
				goto __obf_state_544_6;
			IL_0074:
				goto __obf_state_544_11;
			IL_027b:
				goto __obf_state_544_2;
			IL_0250:
				goto __obf_state_544_3;
			IL_0270:
				goto __obf_state_544_7;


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
				int num = 14;
				while (true)
				{
					switch (num)
					{
					case 18:
						if (num2 != (uint)(40))
						{
							goto IL_0102;
						}
						num = 7;
						continue;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((ZoneSystemStoryItem)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((ZoneSystemStoryItem)(this)).ModuleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((ZoneSystemStoryItem)(this)).StoryIdType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 5:
						num = ((num2 == (uint)ExprUtility.Multiply((204414885), (71198922))) ? 19 : 2);
						continue;
					case 12:
						num = ((num2 == (uint)8) ? 8 : 17);
						continue;
					case 10:
						((ZoneSystemStoryItem)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 == (uint)16) ? 11 : 6);
						continue;
					case 0:
						num = ((num2 == (uint)32) ? 10 : 18);
						continue;
					case 8:
						((ZoneSystemStoryItem)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((ZoneSystemStoryItem)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						if (playTime_ == null)
						{
							num = 15;
							continue;
						}
						goto IL_0241;
					case 15:
						((ZoneSystemStoryItem)(this)).PlayTime = (StoryPlaybackTimeBase)(new StoryPlaybackTimeBase());
						goto IL_0241;
					case 6:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_0102;
						}
						num = 9;
						continue;
					default:
						num = ((num2 <= (uint)(24)) ? 12 : 1);
						continue;
					case 1:
						num = ((num2 > (uint)(40)) ? 5 : 0);
						continue;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneSystemStoryItem)(this)).PlayTime));
						break;
					case 2:
						{
							if (num2 == (uint)56)
							{
								num = 13;
								continue;
							}
							goto IL_0102;
						}
						IL_0241:
						num = 3;
						continue;
						IL_0102:
						num = 16;
						continue;
					}
					break;
				}
			}
		}
	}
}

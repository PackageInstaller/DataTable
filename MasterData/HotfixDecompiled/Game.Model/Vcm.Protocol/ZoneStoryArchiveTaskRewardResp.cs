namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchiveTaskRewardResp : IMessage<ZoneStoryArchiveTaskRewardResp>, IMessage, IEquatable<ZoneStoryArchiveTaskRewardResp>, IDeepCloneable<ZoneStoryArchiveTaskRewardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchiveTaskRewardResp> _parser = new MessageParser<ZoneStoryArchiveTaskRewardResp>(() => new ZoneStoryArchiveTaskRewardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TaskIdFieldNumber = 2;

		private int taskId_;

		public const int AwardNotifyFieldNumber = 3;

		private AwardNotify awardNotify_;

		public const int TaskStatusFieldNumber = 4;

		private int taskStatus_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchiveTaskRewardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchiveTaskRewardResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TaskId
		{
			get
			{
				return taskId_;
			}
			set
			{
				taskId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AwardNotify AwardNotify
		{
			get
			{
				return awardNotify_;
			}
			set
			{
				awardNotify_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TaskStatus
		{
			get
			{
				return taskStatus_;
			}
			set
			{
				taskStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveTaskRewardResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveTaskRewardResp(ZoneStoryArchiveTaskRewardResp other)
		{
			int num = 2;
			ZoneStoryArchiveTaskRewardResp zoneStoryArchiveTaskRewardResp6 = default;
			ZoneStoryArchiveTaskRewardResp zoneStoryArchiveTaskRewardResp3 = default;
			ZoneStoryArchiveTaskRewardResp zoneStoryArchiveTaskRewardResp4 = default;
			object obj3 = default;
			ZoneStoryArchiveTaskRewardResp zoneStoryArchiveTaskRewardResp = default;
			object obj = default;
			while (true)
			{
				ZoneStoryArchiveTaskRewardResp zoneStoryArchiveTaskRewardResp5;
				object obj4;
				ZoneStoryArchiveTaskRewardResp zoneStoryArchiveTaskRewardResp2;
				object obj2;
				switch (num)
				{
				case 4:
					zoneStoryArchiveTaskRewardResp5 = zoneStoryArchiveTaskRewardResp6;
					obj4 = null;
					goto IL_00ac;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneStoryArchiveTaskRewardResp6 = this;
						num = 4;
					}
					else
					{
						zoneStoryArchiveTaskRewardResp6 = this;
						num = 1;
					}
					break;
				case 3:
					zoneStoryArchiveTaskRewardResp2 = zoneStoryArchiveTaskRewardResp3;
					obj2 = null;
					goto IL_00d3;
				case 1:
					zoneStoryArchiveTaskRewardResp5 = zoneStoryArchiveTaskRewardResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00ac;
				case 6:
					zoneStoryArchiveTaskRewardResp4.retInfo_ = (RetInfo)obj3;
					taskId_ = other.taskId_;
					if (other.awardNotify_ == null)
					{
						zoneStoryArchiveTaskRewardResp3 = this;
						num = 3;
					}
					else
					{
						zoneStoryArchiveTaskRewardResp3 = this;
						num = 0;
					}
					break;
				case 0:
					zoneStoryArchiveTaskRewardResp2 = zoneStoryArchiveTaskRewardResp3;
					obj2 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_00d3;
				case 5:
					{
						zoneStoryArchiveTaskRewardResp.awardNotify_ = (AwardNotify)obj;
						taskStatus_ = other.taskStatus_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00ac:
					obj3 = obj4;
					zoneStoryArchiveTaskRewardResp4 = zoneStoryArchiveTaskRewardResp5;
					num = 6;
					break;
					IL_00d3:
					obj = obj2;
					zoneStoryArchiveTaskRewardResp = zoneStoryArchiveTaskRewardResp2;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveTaskRewardResp Clone()
		{
			return new ZoneStoryArchiveTaskRewardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchiveTaskRewardResp)(this)).Equals((ZoneStoryArchiveTaskRewardResp)(other as ZoneStoryArchiveTaskRewardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchiveTaskRewardResp other)
		{
			int num = ((other == null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = (object.Equals(((ZoneStoryArchiveTaskRewardResp)(this)).AwardNotify, ((ZoneStoryArchiveTaskRewardResp)(other)).AwardNotify) ? 5 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 10:
					num = ((((ZoneStoryArchiveTaskRewardResp)(this)).TaskId != ((ZoneStoryArchiveTaskRewardResp)(other)).TaskId) ? 8 : 9);
					break;
				case 5:
					num = ((((ZoneStoryArchiveTaskRewardResp)(this)).TaskStatus == ((ZoneStoryArchiveTaskRewardResp)(other)).TaskStatus) ? 6 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					num = ((other != this) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((ZoneStoryArchiveTaskRewardResp)(this)).RetInfo, ((ZoneStoryArchiveTaskRewardResp)(other)).RetInfo) ? 10 : 3);
					break;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((ZoneStoryArchiveTaskRewardResp)(this)).TaskStatus.GetHashCode();
					goto IL_0130;
				case 7:
					num2 ^= ((ZoneStoryArchiveTaskRewardResp)(this)).AwardNotify.GetHashCode();
					goto IL_015d;
				case 9:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((ZoneStoryArchiveTaskRewardResp)(this)).RetInfo.GetHashCode();
					goto IL_0125;
				case 4:
					num2 ^= ((ZoneStoryArchiveTaskRewardResp)(this)).TaskId.GetHashCode();
					goto IL_010b;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0125;
				case 5:
					if (((ZoneStoryArchiveTaskRewardResp)(this)).TaskId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_010b;
				case 3:
					if (((ZoneStoryArchiveTaskRewardResp)(this)).TaskStatus != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0130;
				case 0:
					if (awardNotify_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_015d;
				case 6:
					{
						if (_unknownFields != null)
						{
							num = 9;
							continue;
						}
						break;
					}
					IL_015d:
					num = 3;
					continue;
					IL_0130:
					num = 6;
					continue;
					IL_010b:
					num = 0;
					continue;
					IL_0125:
					num = 5;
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
						goto __obf_state_1126_default;
			__obf_state_1126_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStoryArchiveTaskRewardResp)(this)).RetInfo));
				goto IL_00ff;
			__obf_state_1126_6:
				if (((ZoneStoryArchiveTaskRewardResp)(this)).TaskStatus != 0)
				{
					goto __obf_state_1126_0;
				}
				goto IL_0049;
			__obf_state_1126_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveTaskRewardResp)(this)).TaskId));
				goto IL_0051;
			__obf_state_1126_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1126_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1126_2;
				}
				goto IL_00ff;
			__obf_state_1126_1:
				if (((ZoneStoryArchiveTaskRewardResp)(this)).TaskId != 0)
				{
					goto __obf_state_1126_9;
				}
				goto IL_0051;
			__obf_state_1126_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveTaskRewardResp)(this)).TaskStatus));
				goto IL_0049;
			__obf_state_1126_5:
				if (awardNotify_ != null)
				{
					goto __obf_state_1126_7;
				}
				goto IL_0197;
			__obf_state_1126_8:
				if (_unknownFields != null)
				{
					goto __obf_state_1126_4;
				}
				return;
			__obf_state_1126_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStoryArchiveTaskRewardResp)(this)).AwardNotify));
					goto IL_0197;
				}
			IL_00ff:
				goto __obf_state_1126_1;
			IL_0197:
				goto __obf_state_1126_6;
			IL_0049:
				goto __obf_state_1126_8;
			IL_0051:
				goto __obf_state_1126_5;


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
				case 2:
					if (((ZoneStoryArchiveTaskRewardResp)(this)).TaskId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0060;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveTaskRewardResp)(this)).TaskStatus))));
					goto IL_01ca;
				case 4:
					if (awardNotify_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0041;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStoryArchiveTaskRewardResp)(this)).RetInfo))));
					goto IL_0184;
				case 7:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStoryArchiveTaskRewardResp)(this)).AwardNotify));
					goto IL_0041;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0184;
				case 6:
					if (((ZoneStoryArchiveTaskRewardResp)(this)).TaskStatus != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01ca;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveTaskRewardResp)(this)).TaskId))))));
						goto IL_0060;
					}
					IL_01ca:
					num = 7;
					continue;
					IL_0184:
					num = 2;
					continue;
					IL_0060:
					num = 4;
					continue;
					IL_0041:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchiveTaskRewardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1127_default;
			__obf_state_1127_11:
				((ZoneStoryArchiveTaskRewardResp)(this)).TaskId = (((ZoneStoryArchiveTaskRewardResp)(other)).TaskId);
				goto IL_014a;
			__obf_state_1127_5:
				((RetInfo)(((ZoneStoryArchiveTaskRewardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneStoryArchiveTaskRewardResp)(other)).RetInfo));
				goto IL_0134;
			__obf_state_1127_7:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_1127_2;
				}
				goto IL_006d;
			__obf_state_1127_3:
				if (((ZoneStoryArchiveTaskRewardResp)(other)).TaskId != 0)
				{
					goto __obf_state_1127_11;
				}
				goto IL_014a;
			__obf_state_1127_4:
				((ZoneStoryArchiveTaskRewardResp)(this)).TaskStatus = (((ZoneStoryArchiveTaskRewardResp)(other)).TaskStatus);
				goto IL_00a2;
			__obf_state_1127_6:
				((ZoneStoryArchiveTaskRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_01a1;
			__obf_state_1127_1:
				if (((ZoneStoryArchiveTaskRewardResp)(other)).TaskStatus != 0)
				{
					goto __obf_state_1127_4;
				}
				goto IL_00a2;
			__obf_state_1127_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1127_0;
				}
				goto IL_0134;
			__obf_state_1127_10:
				((ZoneStoryArchiveTaskRewardResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_01c4;
			__obf_state_1127_2:
				if (awardNotify_ == null)
				{
					goto __obf_state_1127_10;
				}
				goto IL_01c4;
			__obf_state_1127_9:
				((AwardNotify)(((ZoneStoryArchiveTaskRewardResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneStoryArchiveTaskRewardResp)(other)).AwardNotify));
				goto IL_006d;
			__obf_state_1127_0:
				if (retInfo_ == null)
				{
					goto __obf_state_1127_6;
				}
				goto IL_01a1;
			__obf_state_1127_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_014a:
				goto __obf_state_1127_7;
			IL_006d:
				goto __obf_state_1127_1;
			IL_01c4:
				goto __obf_state_1127_9;
			IL_0134:
				goto __obf_state_1127_3;
			IL_01a1:
				goto __obf_state_1127_5;
			IL_00a2:
				goto __obf_state_1127_12;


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
					case 4:
						((ZoneStoryArchiveTaskRewardResp)(this)).TaskId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 3:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_01b0;
					case 14:
						if (num2 != (uint)16)
						{
							goto IL_005a;
						}
						num = 4;
						continue;
					case 0:
						((ZoneStoryArchiveTaskRewardResp)(this)).TaskStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStoryArchiveTaskRewardResp)(this)).AwardNotify));
						break;
					case 6:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 2 : 13);
						continue;
					case 2:
						if (num2 == (uint)32)
						{
							num = 0;
							continue;
						}
						goto IL_005a;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStoryArchiveTaskRewardResp)(this)).RetInfo));
						break;
					case 1:
						((ZoneStoryArchiveTaskRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01b0;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 13:
						if (awardNotify_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0129;
					case 9:
						((ZoneStoryArchiveTaskRewardResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_0129;
					default:
						num = ((num2 <= (uint)16) ? 5 : 6);
						continue;
					case 5:
						{
							num = ((num2 == (uint)(10)) ? 3 : 14);
							continue;
						}
						IL_005a:
						num = 8;
						continue;
						IL_0129:
						num = 10;
						continue;
						IL_01b0:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}

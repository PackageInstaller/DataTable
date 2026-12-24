namespace Cfg.Storyvariable
{
	public sealed class StoryVarCmd : IMessage<StoryVarCmd>, IMessage, IEquatable<StoryVarCmd>, IDeepCloneable<StoryVarCmd>, IBufferMessage
	{
		private static readonly MessageParser<StoryVarCmd> _parser = new MessageParser<StoryVarCmd>(() => new StoryVarCmd());

		private UnknownFieldSet _unknownFields;

		public const int StoryRewardInfoFieldNumber = 1;

		private global::Cfg.Storyreward.RewardBase storyRewardInfo_;

		public const int ShowTipsFieldNumber = 2;

		private bool showTips_;

		public const int TipsTextIDFieldNumber = 3;

		private int tipsTextID_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryVarCmd> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryvariableReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyvariable.StoryVarCmd.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Storyreward.RewardBase StoryRewardInfo
		{
			get
			{
				return storyRewardInfo_;
			}
			set
			{
				storyRewardInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool ShowTips
		{
			get
			{
				return showTips_;
			}
			set
			{
				showTips_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TipsTextID
		{
			get
			{
				return tipsTextID_;
			}
			set
			{
				tipsTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StoryVarCmd()
		{
		}

		[DebuggerNonUserCode]
		public StoryVarCmd(StoryVarCmd other)
		{
			int num = 1;
			StoryVarCmd storyVarCmd3 = default;
			StoryVarCmd storyVarCmd = default;
			object obj = default;
			while (true)
			{
				StoryVarCmd storyVarCmd2;
				object obj2;
				switch (num)
				{
				case 3:
					storyVarCmd2 = storyVarCmd3;
					obj2 = null;
					goto IL_0060;
				case 0:
					storyVarCmd2 = storyVarCmd3;
					obj2 = ((Cfg.Storyreward.RewardBase)(other.storyRewardInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						storyVarCmd.storyRewardInfo_ = (global::Cfg.Storyreward.RewardBase)obj;
						showTips_ = other.showTips_;
						tipsTextID_ = other.tipsTextID_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					storyVarCmd = storyVarCmd2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.storyRewardInfo_ == null)
				{
					storyVarCmd3 = this;
					num = 3;
				}
				else
				{
					storyVarCmd3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public StoryVarCmd Clone()
		{
			return new StoryVarCmd(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyvariable.StoryVarCmd)(this)).Equals((Cfg.Storyvariable.StoryVarCmd)(other as StoryVarCmd));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryVarCmd other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Storyvariable.StoryVarCmd)(this)).ShowTips == ((Cfg.Storyvariable.StoryVarCmd)(other)).ShowTips) ? 9 : 1);
					break;
				case 0:
					num = ((!object.Equals(((Cfg.Storyvariable.StoryVarCmd)(this)).StoryRewardInfo, ((Cfg.Storyvariable.StoryVarCmd)(other)).StoryRewardInfo)) ? 5 : 8);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 0 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					num = ((((Cfg.Storyvariable.StoryVarCmd)(this)).TipsTextID != ((Cfg.Storyvariable.StoryVarCmd)(other)).TipsTextID) ? 7 : 4);
					break;
				case 4:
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
				case 4:
					if (((Cfg.Storyvariable.StoryVarCmd)(this)).TipsTextID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0082;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					if (((Cfg.Storyvariable.StoryVarCmd)(this)).ShowTips)
					{
						num = 1;
						continue;
					}
					goto IL_0049;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyvariable.StoryVarCmd)(this)).StoryRewardInfo.GetHashCode()));
					goto IL_0039;
				default:
					num2 = 1;
					if (storyRewardInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0039;
				case 7:
					num2 ^= ((Cfg.Storyvariable.StoryVarCmd)(this)).TipsTextID.GetHashCode();
					goto IL_0082;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Storyvariable.StoryVarCmd)(this)).ShowTips.GetHashCode()));
						goto IL_0049;
					}
					IL_0082:
					num = 0;
					continue;
					IL_0039:
					num = 6;
					continue;
					IL_0049:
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
						goto __obf_state_406_default;
			__obf_state_406_2:
				if (((Cfg.Storyvariable.StoryVarCmd)(this)).ShowTips)
				{
					goto __obf_state_406_1;
				}
				goto IL_0048;
			__obf_state_406_default:
				if (storyRewardInfo_ != null)
				{
					goto __obf_state_406_4;
				}
				goto IL_002e;
			__obf_state_406_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Storyvariable.StoryVarCmd)(this)).StoryRewardInfo));
				goto IL_002e;
			__obf_state_406_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyvariable.StoryVarCmd)(this)).TipsTextID));
				goto IL_00dd;
			__obf_state_406_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_406_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Storyvariable.StoryVarCmd)(this)).ShowTips ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0048;
			__obf_state_406_3:
				if (((Cfg.Storyvariable.StoryVarCmd)(this)).TipsTextID != 0)
				{
					goto __obf_state_406_7;
				}
				goto IL_00dd;
			__obf_state_406_6:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_406_0;
					}
					return;
				}
			IL_002e:
				goto __obf_state_406_2;
			IL_00dd:
				goto __obf_state_406_6;
			IL_0048:
				goto __obf_state_406_3;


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
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyvariable.StoryVarCmd)(this)).TipsTextID))));
					goto IL_0149;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Storyvariable.StoryVarCmd)(this)).TipsTextID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0149;
				case 1:
					if (((Cfg.Storyvariable.StoryVarCmd)(this)).ShowTips)
					{
						num = 6;
						continue;
					}
					goto IL_00b3;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (storyRewardInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00fa;
				case 6:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_00b3;
				case 7:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Storyvariable.StoryVarCmd)(this)).StoryRewardInfo));
						goto IL_00fa;
					}
					IL_00fa:
					num = 1;
					continue;
					IL_0149:
					num = 2;
					continue;
					IL_00b3:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryVarCmd other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_407_default;
			__obf_state_407_default:
				if (other.storyRewardInfo_ != null)
				{
					goto __obf_state_407_3;
				}
				goto IL_00ee;
			__obf_state_407_4:
				((Cfg.Storyvariable.StoryVarCmd)(this)).TipsTextID = (((Cfg.Storyvariable.StoryVarCmd)(other)).TipsTextID);
				goto IL_0134;
			__obf_state_407_1:
				((Cfg.Storyreward.RewardBase)(((Cfg.Storyvariable.StoryVarCmd)(this)).StoryRewardInfo)).MergeFrom((Cfg.Storyreward.RewardBase)(((Cfg.Storyvariable.StoryVarCmd)(other)).StoryRewardInfo));
				goto IL_00ee;
			__obf_state_407_5:
				if (((Cfg.Storyvariable.StoryVarCmd)(other)).TipsTextID != 0)
				{
					goto __obf_state_407_4;
				}
				goto IL_0134;
			__obf_state_407_0:
				if (((Cfg.Storyvariable.StoryVarCmd)(other)).ShowTips)
				{
					goto __obf_state_407_2;
				}
				goto IL_00f9;
			__obf_state_407_8:
				((Cfg.Storyvariable.StoryVarCmd)(this)).StoryRewardInfo = (Cfg.Storyreward.RewardBase)(new global::Cfg.Storyreward.RewardBase());
				goto IL_00c6;
			__obf_state_407_3:
				if (storyRewardInfo_ == null)
				{
					goto __obf_state_407_8;
				}
				goto IL_00c6;
			__obf_state_407_2:
				((Cfg.Storyvariable.StoryVarCmd)(this)).ShowTips = ((((Cfg.Storyvariable.StoryVarCmd)(other)).ShowTips ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00f9;
			__obf_state_407_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0134:
				goto __obf_state_407_6;
			IL_00c6:
				goto __obf_state_407_1;
			IL_00f9:
				goto __obf_state_407_5;
			IL_00ee:
				goto __obf_state_407_0;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num2 == (uint)(24)) ? 0 : 2);
						continue;
					case 7:
						if (storyRewardInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0066;
					case 1:
						num = ((num2 == (uint)16) ? 3 : 4);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Storyvariable.StoryVarCmd)(this)).StoryRewardInfo));
						break;
					case 9:
						((Cfg.Storyvariable.StoryVarCmd)(this)).StoryRewardInfo = (Cfg.Storyreward.RewardBase)(new global::Cfg.Storyreward.RewardBase());
						goto IL_0066;
					case 0:
						((Cfg.Storyvariable.StoryVarCmd)(this)).TipsTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 7);
						continue;
					case 3:
						{
							((Cfg.Storyvariable.StoryVarCmd)(this)).ShowTips = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
							break;
						}
						IL_0066:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

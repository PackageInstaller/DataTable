namespace Cfg.Cultivation
{
	public sealed class CCultivationCompetition : IMessage<CCultivationCompetition>, IMessage, IEquatable<CCultivationCompetition>, IDeepCloneable<CCultivationCompetition>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationCompetition> _parser = new MessageParser<CCultivationCompetition>(() => new CCultivationCompetition());

		private UnknownFieldSet _unknownFields;

		public const int TaskIDFieldNumber = 1;

		private int taskID_;

		public const int PoolIDFieldNumber = 2;

		private int poolID_;

		public const int WeightFieldNumber = 3;

		private int weight_;

		public const int TaskDescriptionFieldNumber = 4;

		private string taskDescription_;

		public const int TaskConditionFieldNumber = 5;

		private global::Cfg.Commoncondition.CultivationConditionBase taskCondition_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationCompetition> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationCompetition.Descriptor;

		[DebuggerNonUserCode]
		public int TaskID
		{
			get
			{
				return taskID_;
			}
			set
			{
				taskID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PoolID
		{
			get
			{
				return poolID_;
			}
			set
			{
				poolID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Weight
		{
			get
			{
				return weight_;
			}
			set
			{
				weight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string TaskDescription
		{
			get
			{
				return taskDescription_;
			}
			set
			{
				taskDescription_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Commoncondition.CultivationConditionBase TaskCondition
		{
			get
			{
				return taskCondition_;
			}
			set
			{
				taskCondition_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationCompetition()
		{
			taskDescription_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public CCultivationCompetition(CCultivationCompetition other)
		{
			int num = 0;
			CCultivationCompetition cCultivationCompetition3 = default;
			CCultivationCompetition cCultivationCompetition = default;
			object obj = default;
			while (true)
			{
				CCultivationCompetition cCultivationCompetition2;
				object obj2;
				switch (num)
				{
				case 1:
					cCultivationCompetition2 = cCultivationCompetition3;
					obj2 = null;
					goto IL_0096;
				case 3:
					cCultivationCompetition2 = cCultivationCompetition3;
					obj2 = ((Cfg.Commoncondition.CultivationConditionBase)(other.taskCondition_)).Clone();
					goto IL_0096;
				case 2:
					{
						cCultivationCompetition.taskCondition_ = (global::Cfg.Commoncondition.CultivationConditionBase)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0096:
					obj = obj2;
					cCultivationCompetition = cCultivationCompetition2;
					num = 2;
					continue;
				}
				this..ctor();
				taskID_ = other.taskID_;
				poolID_ = other.poolID_;
				weight_ = other.weight_;
				taskDescription_ = other.taskDescription_;
				if (other.taskCondition_ == null)
				{
					cCultivationCompetition3 = this;
					num = 1;
				}
				else
				{
					cCultivationCompetition3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public CCultivationCompetition Clone()
		{
			return new CCultivationCompetition(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationCompetition)(this)).Equals((CCultivationCompetition)(other as CCultivationCompetition));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationCompetition other)
		{
			int num = ((other != null) ? 1 : 13);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((((CCultivationCompetition)(this)).TaskID != ((CCultivationCompetition)(other)).TaskID) ? 6 : 0);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 12:
					num = ((!object.Equals(((CCultivationCompetition)(this)).TaskCondition, ((CCultivationCompetition)(other)).TaskCondition)) ? 8 : 11);
					break;
				case 0:
					num = ((((CCultivationCompetition)(this)).PoolID == ((CCultivationCompetition)(other)).PoolID) ? 10 : 4);
					break;
				case 10:
					num = ((((CCultivationCompetition)(this)).Weight != ((CCultivationCompetition)(other)).Weight) ? 7 : 5);
					break;
				case 1:
					num = ((other != this) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((!(((CCultivationCompetition)(this)).TaskDescription != ((CCultivationCompetition)(other)).TaskDescription)) ? 12 : 9);
					break;
				case 11:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 6:
					num2 ^= ((CCultivationCompetition)(this)).TaskCondition.GetHashCode();
					goto IL_0198;
				case 11:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (((CCultivationCompetition)(this)).Weight != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 0:
					if (taskCondition_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0198;
				case 7:
					if (((CCultivationCompetition)(this)).PoolID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01bb;
				case 8:
					num2 = ExprUtility.Xor((num2), (((CCultivationCompetition)(this)).PoolID.GetHashCode()));
					goto IL_01bb;
				case 3:
					if (((CCultivationCompetition)(this)).TaskDescription.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0069;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCultivationCompetition)(this)).TaskID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00f7;
				case 9:
					num2 ^= ((CCultivationCompetition)(this)).TaskID.GetHashCode();
					goto IL_00f7;
				case 10:
					num2 ^= ((CCultivationCompetition)(this)).TaskDescription.GetHashCode();
					goto IL_0069;
				case 2:
					{
						num2 ^= ((CCultivationCompetition)(this)).Weight.GetHashCode();
						goto IL_0071;
					}
					IL_0071:
					num = 3;
					continue;
					IL_00f7:
					num = 7;
					continue;
					IL_0069:
					num = 0;
					continue;
					IL_01bb:
					num = 1;
					continue;
					IL_0198:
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
						goto __obf_state_917_default;
			__obf_state_917_default:
				if (((CCultivationCompetition)(this)).TaskID != 0)
				{
					goto __obf_state_917_6;
				}
				goto IL_003e;
			__obf_state_917_1:
				if (_unknownFields != null)
				{
					goto __obf_state_917_9;
				}
				return;
			__obf_state_917_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCultivationCompetition)(this)).TaskDescription));
				goto IL_00fa;
			__obf_state_917_7:
				if (((CCultivationCompetition)(this)).PoolID != 0)
				{
					goto __obf_state_917_0;
				}
				goto IL_014f;
			__obf_state_917_3:
				if (taskCondition_ != null)
				{
					goto __obf_state_917_10;
				}
				goto IL_015a;
			__obf_state_917_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCompetition)(this)).PoolID));
				goto IL_014f;
			__obf_state_917_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_917_2:
				if (((CCultivationCompetition)(this)).Weight != 0)
				{
					goto __obf_state_917_4;
				}
				goto IL_019e;
			__obf_state_917_8:
				if (((CCultivationCompetition)(this)).TaskDescription.Length != 0)
				{
					goto __obf_state_917_11;
				}
				goto IL_00fa;
			__obf_state_917_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCompetition)(this)).Weight));
				goto IL_019e;
			__obf_state_917_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CCultivationCompetition)(this)).TaskCondition));
				goto IL_015a;
			__obf_state_917_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCompetition)(this)).TaskID));
					goto IL_003e;
				}
			IL_00fa:
				goto __obf_state_917_3;
			IL_019e:
				goto __obf_state_917_8;
			IL_003e:
				goto __obf_state_917_7;
			IL_015a:
				goto __obf_state_917_1;
			IL_014f:
				goto __obf_state_917_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationCompetition)(this)).PoolID))))));
					goto IL_0112;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((CCultivationCompetition)(this)).TaskCondition));
					goto IL_0049;
				case 1:
					if (((CCultivationCompetition)(this)).PoolID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0112;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationCompetition)(this)).Weight))));
					goto IL_00df;
				case 10:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 4:
					if (((CCultivationCompetition)(this)).Weight != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00df;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationCompetition)(this)).TaskID));
					goto IL_00f5;
				case 7:
					if (((CCultivationCompetition)(this)).TaskDescription.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0041;
				default:
					num2 = 0;
					if (((CCultivationCompetition)(this)).TaskID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00f5;
				case 5:
					if (taskCondition_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0049;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CCultivationCompetition)(this)).TaskDescription));
					goto IL_0041;
				case 9:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0112:
					num = 4;
					continue;
					IL_0041:
					num = 5;
					continue;
					IL_00f5:
					num = 1;
					continue;
					IL_0049:
					num = 10;
					continue;
					IL_00df:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationCompetition other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_918_default;
			__obf_state_918_5:
				((CCultivationCompetition)(this)).TaskCondition = (Cfg.Commoncondition.CultivationConditionBase)(new global::Cfg.Commoncondition.CultivationConditionBase());
				goto IL_0052;
			__obf_state_918_10:
				if (taskCondition_ == null)
				{
					goto __obf_state_918_5;
				}
				goto IL_0052;
			__obf_state_918_0:
				((CCultivationCompetition)(this)).Weight = (((CCultivationCompetition)(other)).Weight);
				goto IL_007b;
			__obf_state_918_1:
				if (((CCultivationCompetition)(other)).PoolID != 0)
				{
					goto __obf_state_918_9;
				}
				goto IL_0063;
			__obf_state_918_default:
				if (((CCultivationCompetition)(other)).TaskID != 0)
				{
					goto __obf_state_918_4;
				}
				goto IL_0073;
			__obf_state_918_7:
				if (other.taskCondition_ != null)
				{
					goto __obf_state_918_10;
				}
				goto IL_004a;
			__obf_state_918_3:
				if (((CCultivationCompetition)(other)).Weight != 0)
				{
					goto __obf_state_918_0;
				}
				goto IL_007b;
			__obf_state_918_4:
				((CCultivationCompetition)(this)).TaskID = (((CCultivationCompetition)(other)).TaskID);
				goto IL_0073;
			__obf_state_918_9:
				((CCultivationCompetition)(this)).PoolID = (((CCultivationCompetition)(other)).PoolID);
				goto IL_0063;
			__obf_state_918_6:
				((CCultivationCompetition)(this)).TaskDescription = (string)(((CCultivationCompetition)(other)).TaskDescription);
				goto IL_006b;
			__obf_state_918_12:
				if (((CCultivationCompetition)(other)).TaskDescription.Length != 0)
				{
					goto __obf_state_918_6;
				}
				goto IL_006b;
			__obf_state_918_11:
				((Cfg.Commoncondition.CultivationConditionBase)(((CCultivationCompetition)(this)).TaskCondition)).MergeFrom((Cfg.Commoncondition.CultivationConditionBase)(((CCultivationCompetition)(other)).TaskCondition));
				goto IL_004a;
			__obf_state_918_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006b:
				goto __obf_state_918_7;
			IL_007b:
				goto __obf_state_918_12;
			IL_004a:
				goto __obf_state_918_2;
			IL_0052:
				goto __obf_state_918_11;
			IL_0073:
				goto __obf_state_918_1;
			IL_0063:
				goto __obf_state_918_3;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CCultivationCompetition)(this)).TaskCondition));
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)34) ? 7 : 10);
						continue;
					case 7:
						if (num2 != (uint)(42))
						{
							goto IL_0173;
						}
						num = 13;
						continue;
					case 9:
						num = ((num2 == (uint)8) ? 4 : 0);
						continue;
					case 0:
						if (num2 != (uint)16)
						{
							goto IL_0173;
						}
						num = 8;
						continue;
					case 11:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 14 : 3);
						continue;
					case 2:
						((CCultivationCompetition)(this)).TaskCondition = (Cfg.Commoncondition.CultivationConditionBase)(new global::Cfg.Commoncondition.CultivationConditionBase());
						goto IL_0205;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					default:
						num = ((num2 > (uint)16) ? 11 : 9);
						continue;
					case 8:
						((CCultivationCompetition)(this)).PoolID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((CCultivationCompetition)(this)).TaskDescription = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 13:
						if (taskCondition_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0205;
					case 4:
						((CCultivationCompetition)(this)).TaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						{
							((CCultivationCompetition)(this)).Weight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0205:
						num = 12;
						continue;
						IL_0173:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

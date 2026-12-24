namespace Cfg.Act
{
	public sealed class CActTaskConfig : IMessage<CActTaskConfig>, IMessage, IEquatable<CActTaskConfig>, IDeepCloneable<CActTaskConfig>, IBufferMessage
	{
		private static readonly MessageParser<CActTaskConfig> _parser = new MessageParser<CActTaskConfig>(() => new CActTaskConfig());

		private UnknownFieldSet _unknownFields;

		public const int ActIdFieldNumber = 1;

		private int actId_;

		public const int TaskIdFieldNumber = 2;

		private int taskId_;

		public const int TitleFieldNumber = 3;

		private string title_ = "";

		public const int DescFieldNumber = 4;

		private string desc_ = "";

		public const int IconFieldNumber = 5;

		private string icon_ = "";

		public const int SubTaskListFieldNumber = 6;

		private static readonly FieldCodec<int> _repeated_subTaskList_codec = FieldCodec.ForInt32(((uint)(50)));

		private readonly RepeatedField<int> subTaskList_ = new RepeatedField<int>();

		public const int TaskConditionIdFieldNumber = 7;

		private int taskConditionId_;

		public const int RewardListFieldNumber = 8;

		private static readonly FieldCodec<Reward> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)66), (MessageParser<Cfg.Act.Reward>)(Cfg.Act.Reward.Parser));

		private readonly RepeatedField<Reward> rewardList_ = new RepeatedField<Reward>();

		public const int ExtraArgsFieldNumber = 9;

		private static readonly FieldCodec<int> _repeated_extraArgs_codec = FieldCodec.ForInt32(((uint)(0x21E7AF9D ^ 568831959)));

		private readonly RepeatedField<int> extraArgs_ = new RepeatedField<int>();

		public const int ClientJumpFieldNumber = 10;

		private string clientJump_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CActTaskConfig> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CActTaskConfig.Descriptor;

		[DebuggerNonUserCode]
		public int ActId
		{
			get
			{
				return actId_;
			}
			set
			{
				actId_ = value;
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
		public string Title
		{
			get
			{
				return title_;
			}
			set
			{
				title_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> SubTaskList => subTaskList_;

		[DebuggerNonUserCode]
		public int TaskConditionId
		{
			get
			{
				return taskConditionId_;
			}
			set
			{
				taskConditionId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<Reward> RewardList => rewardList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ExtraArgs => extraArgs_;

		[DebuggerNonUserCode]
		public string ClientJump
		{
			get
			{
				return clientJump_;
			}
			set
			{
				clientJump_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CActTaskConfig()
		{
		}

		[DebuggerNonUserCode]
		public CActTaskConfig(CActTaskConfig other)
			: this()
		{
			actId_ = other.actId_;
			taskId_ = other.taskId_;
			title_ = other.title_;
			desc_ = other.desc_;
			icon_ = other.icon_;
			subTaskList_ = ((RepeatedField<int>)(other.subTaskList_)).Clone();
			taskConditionId_ = other.taskConditionId_;
			rewardList_ = ((RepeatedField<Cfg.Act.Reward>)(other.rewardList_)).Clone();
			extraArgs_ = ((RepeatedField<int>)(other.extraArgs_)).Clone();
			clientJump_ = other.clientJump_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CActTaskConfig Clone()
		{
			return new CActTaskConfig(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CActTaskConfig)(this)).Equals((CActTaskConfig)(other as CActTaskConfig));
		}

		[DebuggerNonUserCode]
		public bool Equals(CActTaskConfig other)
		{
			int num = ((other != null) ? 8 : 11);
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((((CActTaskConfig)(this)).ClientJump != ((CActTaskConfig)(other)).ClientJump) ? 12 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!((RepeatedField<Cfg.Act.Reward>)(rewardList_)).Equals((RepeatedField<Cfg.Act.Reward>)(other.rewardList_))) ? 6 : 13);
					break;
				case 22:
					num = ((((CActTaskConfig)(this)).Desc != ((CActTaskConfig)(other)).Desc) ? 1 : 17);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<int>)(subTaskList_)).Equals((RepeatedField<int>)(other.subTaskList_)) ? 16 : 20);
					break;
				case 8:
					num = ((other != this) ? 21 : 19);
					break;
				case 1:
					return (byte)(0) != 0;
				case 13:
					num = (((RepeatedField<int>)(extraArgs_)).Equals((RepeatedField<int>)(other.extraArgs_)) ? 14 : 15);
					break;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					num = ((((CActTaskConfig)(this)).ActId != ((CActTaskConfig)(other)).ActId) ? 23 : 10);
					break;
				case 20:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 17:
					num = ((((CActTaskConfig)(this)).Icon != ((CActTaskConfig)(other)).Icon) ? 0 : 4);
					break;
				case 9:
					num = ((!(((CActTaskConfig)(this)).Title != ((CActTaskConfig)(other)).Title)) ? 22 : 2);
					break;
				case 10:
					num = ((((CActTaskConfig)(this)).TaskId != ((CActTaskConfig)(other)).TaskId) ? 5 : 9);
					break;
				case 16:
					num = ((((CActTaskConfig)(this)).TaskConditionId != ((CActTaskConfig)(other)).TaskConditionId) ? 18 : 7);
					break;
				case 19:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Xor((num2), (((CActTaskConfig)(this)).ActId.GetHashCode()));
					goto IL_015e;
				case 2:
					if (((CActTaskConfig)(this)).Icon.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01ea;
				case 7:
					num2 = ExprUtility.Xor((num2), (subTaskList_.GetHashCode()));
					if (((CActTaskConfig)(this)).TaskConditionId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0197;
				case 15:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CActTaskConfig)(this)).Desc.GetHashCode()));
					goto IL_01a2;
				case 9:
					num2 = ExprUtility.Xor((num2), (rewardList_.GetHashCode()));
					num2 ^= extraArgs_.GetHashCode();
					if (((CActTaskConfig)(this)).ClientJump.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0069;
				case 5:
					num2 ^= ((CActTaskConfig)(this)).TaskConditionId.GetHashCode();
					goto IL_0197;
				default:
					num2 = 1;
					if (((CActTaskConfig)(this)).ActId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_015e;
				case 14:
					if (((CActTaskConfig)(this)).Desc.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01a2;
				case 8:
					if (((CActTaskConfig)(this)).Title.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_022c;
				case 6:
					num2 ^= ((CActTaskConfig)(this)).Title.GetHashCode();
					goto IL_022c;
				case 10:
					num2 ^= ((CActTaskConfig)(this)).Icon.GetHashCode();
					goto IL_01ea;
				case 1:
					num2 ^= ((CActTaskConfig)(this)).ClientJump.GetHashCode();
					goto IL_0069;
				case 11:
					if (((CActTaskConfig)(this)).TaskId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_024c;
				case 12:
					num2 = ExprUtility.Xor((num2), (((CActTaskConfig)(this)).TaskId.GetHashCode()));
					goto IL_024c;
				case 13:
					{
						if (_unknownFields != null)
						{
							num = 15;
							continue;
						}
						break;
					}
					IL_024c:
					num = 8;
					continue;
					IL_0197:
					num = 9;
					continue;
					IL_022c:
					num = 14;
					continue;
					IL_015e:
					num = 11;
					continue;
					IL_01ea:
					num = 7;
					continue;
					IL_0069:
					num = 13;
					continue;
					IL_01a2:
					num = 2;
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
						goto __obf_state_1465_default;
			__obf_state_1465_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActTaskConfig)(this)).TaskConditionId));
				goto IL_0126;
			__obf_state_1465_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CActTaskConfig)(this)).ClientJump));
				goto IL_0261;
			__obf_state_1465_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CActTaskConfig)(this)).Desc));
				goto IL_02cf;
			__obf_state_1465_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActTaskConfig)(this)).TaskId));
				goto IL_02af;
			__obf_state_1465_10:
				if (((CActTaskConfig)(this)).Title.Length != 0)
				{
					goto __obf_state_1465_3;
				}
				goto IL_0148;
			__obf_state_1465_1:
				if (((CActTaskConfig)(this)).Icon.Length != 0)
				{
					goto __obf_state_1465_12;
				}
				goto IL_00af;
			__obf_state_1465_6:
				((RepeatedField<int>)(subTaskList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_subTaskList_codec));
				if (((CActTaskConfig)(this)).TaskConditionId != 0)
				{
					goto __obf_state_1465_0;
				}
				goto IL_0126;
			__obf_state_1465_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CActTaskConfig)(this)).Title));
				goto IL_0148;
			__obf_state_1465_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActTaskConfig)(this)).ActId));
				goto IL_0214;
			__obf_state_1465_2:
				if (((CActTaskConfig)(this)).TaskId != 0)
				{
					goto __obf_state_1465_7;
				}
				goto IL_02af;
			__obf_state_1465_15:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1465_13:
				((RepeatedField<Cfg.Act.Reward>)(rewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Act.Reward>)(_repeated_rewardList_codec));
				((RepeatedField<int>)(extraArgs_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_extraArgs_codec));
				if (((CActTaskConfig)(this)).ClientJump.Length != 0)
				{
					goto __obf_state_1465_14;
				}
				goto IL_0261;
			__obf_state_1465_default:
				if (((CActTaskConfig)(this)).ActId != 0)
				{
					goto __obf_state_1465_8;
				}
				goto IL_0214;
			__obf_state_1465_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1465_15;
				}
				return;
			__obf_state_1465_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CActTaskConfig)(this)).Icon));
				goto IL_00af;
			__obf_state_1465_11:
				{
					if (((CActTaskConfig)(this)).Desc.Length != 0)
					{
						goto __obf_state_1465_9;
					}
					goto IL_02cf;
				}
			IL_02af:
				goto __obf_state_1465_10;
			IL_02cf:
				goto __obf_state_1465_1;
			IL_0214:
				goto __obf_state_1465_2;
			IL_0261:
				goto __obf_state_1465_4;
			IL_00af:
				goto __obf_state_1465_6;
			IL_0126:
				goto __obf_state_1465_13;
			IL_0148:
				goto __obf_state_1465_11;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CActTaskConfig)(this)).TaskConditionId));
					goto IL_00a2;
				case 2:
					if (((CActTaskConfig)(this)).Title.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02db;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CActTaskConfig)(this)).TaskId))));
					goto IL_0249;
				case 5:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((CActTaskConfig)(this)).Title))));
					goto IL_02db;
				case 1:
					if (((CActTaskConfig)(this)).Desc.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0051;
				case 13:
					num2 += ((RepeatedField<int>)(subTaskList_)).CalculateSize((FieldCodec<int>)(_repeated_subTaskList_codec));
					if (((CActTaskConfig)(this)).TaskConditionId != 0)
					{
						num = 15;
						continue;
					}
					goto IL_00a2;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CActTaskConfig)(this)).ActId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0097;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CActTaskConfig)(this)).Icon));
					goto IL_030e;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CActTaskConfig)(this)).ActId));
					goto IL_0097;
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Act.Reward>)(rewardList_)).CalculateSize((FieldCodec<Cfg.Act.Reward>)(_repeated_rewardList_codec))));
					num2 += ((RepeatedField<int>)(extraArgs_)).CalculateSize((FieldCodec<int>)(_repeated_extraArgs_codec));
					if (((CActTaskConfig)(this)).ClientJump.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_013e;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CActTaskConfig)(this)).Desc));
					goto IL_0051;
				case 14:
					if (((CActTaskConfig)(this)).TaskId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0249;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CActTaskConfig)(this)).ClientJump));
					goto IL_013e;
				case 7:
					{
						if (((CActTaskConfig)(this)).Icon.Length != 0)
						{
							num = 10;
							continue;
						}
						goto IL_030e;
					}
					IL_0249:
					num = 2;
					continue;
					IL_013e:
					num = 5;
					continue;
					IL_030e:
					num = 13;
					continue;
					IL_0097:
					num = 14;
					continue;
					IL_02db:
					num = 1;
					continue;
					IL_0051:
					num = 7;
					continue;
					IL_00a2:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CActTaskConfig other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1466_default;
			__obf_state_1466_14:
				((CActTaskConfig)(this)).Title = (string)(((CActTaskConfig)(other)).Title);
				goto IL_0215;
			__obf_state_1466_13:
				((RepeatedField<Cfg.Act.Reward>)(rewardList_)).Add((IEnumerable<Cfg.Act.Reward>)(other.rewardList_));
				((RepeatedField<int>)(extraArgs_)).Add((IEnumerable<int>)(other.extraArgs_));
				if (((CActTaskConfig)(other)).ClientJump.Length != 0)
				{
					goto __obf_state_1466_1;
				}
				goto IL_0110;
			__obf_state_1466_12:
				if (((CActTaskConfig)(other)).TaskId != 0)
				{
					goto __obf_state_1466_3;
				}
				goto IL_01b1;
			__obf_state_1466_8:
				if (((CActTaskConfig)(other)).Icon.Length != 0)
				{
					goto __obf_state_1466_2;
				}
				goto IL_0159;
			__obf_state_1466_5:
				((CActTaskConfig)(this)).TaskConditionId = (((CActTaskConfig)(other)).TaskConditionId);
				goto IL_00b0;
			__obf_state_1466_3:
				((CActTaskConfig)(this)).TaskId = (((CActTaskConfig)(other)).TaskId);
				goto IL_01b1;
			__obf_state_1466_11:
				((CActTaskConfig)(this)).Desc = (string)(((CActTaskConfig)(other)).Desc);
				goto IL_00d8;
			__obf_state_1466_1:
				((CActTaskConfig)(this)).ClientJump = (string)(((CActTaskConfig)(other)).ClientJump);
				goto IL_0110;
			__obf_state_1466_default:
				if (((CActTaskConfig)(other)).ActId != 0)
				{
					goto __obf_state_1466_9;
				}
				goto IL_01a6;
			__obf_state_1466_7:
				if (((CActTaskConfig)(other)).Title.Length != 0)
				{
					goto __obf_state_1466_14;
				}
				goto IL_0215;
			__obf_state_1466_10:
				((RepeatedField<int>)(subTaskList_)).Add((IEnumerable<int>)(other.subTaskList_));
				if (((CActTaskConfig)(other)).TaskConditionId != 0)
				{
					goto __obf_state_1466_5;
				}
				goto IL_00b0;
			__obf_state_1466_0:
				if (((CActTaskConfig)(other)).Desc.Length != 0)
				{
					goto __obf_state_1466_11;
				}
				goto IL_00d8;
			__obf_state_1466_2:
				((CActTaskConfig)(this)).Icon = (string)(((CActTaskConfig)(other)).Icon);
				goto IL_0159;
			__obf_state_1466_9:
				((CActTaskConfig)(this)).ActId = (((CActTaskConfig)(other)).ActId);
				goto IL_01a6;
			__obf_state_1466_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01b1:
				goto __obf_state_1466_7;
			IL_0215:
				goto __obf_state_1466_0;
			IL_01a6:
				goto __obf_state_1466_12;
			IL_00d8:
				goto __obf_state_1466_8;
			IL_00b0:
				goto __obf_state_1466_13;
			IL_0110:
				goto __obf_state_1466_6;
			IL_0159:
				goto __obf_state_1466_10;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 16:
						if (num2 != (uint)(26))
						{
							goto IL_00b6;
						}
						num = 18;
						continue;
					case 18:
						((CActTaskConfig)(this)).Title = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						num = ((num2 != (uint)(42)) ? 6 : 20);
						continue;
					case 20:
						((CActTaskConfig)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 22:
						((RepeatedField<int>)(extraArgs_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_extraArgs_codec));
						break;
					case 2:
						((CActTaskConfig)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						num = ((num2 == (uint)8) ? 12 : 19);
						continue;
					case 15:
						num = ((num2 > (uint)66) ? 14 : 21);
						continue;
					case 12:
						((CActTaskConfig)(this)).ActId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						num = ((num2 != (uint)56) ? 3 : 17);
						continue;
					case 4:
						((CActTaskConfig)(this)).TaskId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_00b6;
						}
						goto IL_03cd;
					case 26:
						if (num2 != (uint)82)
						{
							goto IL_00b6;
						}
						num = 25;
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 14:
						if (num2 != (uint)72)
						{
							num = 10;
							continue;
						}
						goto IL_00f2;
					case 17:
						((CActTaskConfig)(this)).TaskConditionId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if (num2 == (uint)66)
						{
							num = 1;
							continue;
						}
						goto IL_00b6;
					case 8:
						((RepeatedField<int>)(subTaskList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_subTaskList_codec));
						break;
					case 23:
						num = ((num2 != (uint)34) ? 11 : 2);
						continue;
					case 13:
						num = ((num2 > (uint)(26)) ? 23 : 0);
						continue;
					case 1:
						((RepeatedField<Cfg.Act.Reward>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Act.Reward>)(_repeated_rewardList_codec));
						break;
					case 19:
						num = ((num2 == (uint)16) ? 4 : 16);
						continue;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 15 : 13);
						continue;
					case 21:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							num = 24;
							continue;
						}
						goto IL_03cd;
					case 10:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							num = 26;
							continue;
						}
						goto IL_00f2;
					case 25:
						{
							((CActTaskConfig)(this)).ClientJump = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
							break;
						}
						IL_03cd:
						num = 8;
						continue;
						IL_00b6:
						num = 9;
						continue;
						IL_00f2:
						num = 22;
						continue;
					}
					break;
				}
			}
		}
	}
}

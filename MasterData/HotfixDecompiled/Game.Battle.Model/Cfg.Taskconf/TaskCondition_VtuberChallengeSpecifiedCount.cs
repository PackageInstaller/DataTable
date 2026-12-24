namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberChallengeSpecifiedCount : IMessage<TaskCondition_VtuberChallengeSpecifiedCount>, IMessage, IEquatable<TaskCondition_VtuberChallengeSpecifiedCount>, IDeepCloneable<TaskCondition_VtuberChallengeSpecifiedCount>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberChallengeSpecifiedCount> _parser = new MessageParser<TaskCondition_VtuberChallengeSpecifiedCount>(() => new TaskCondition_VtuberChallengeSpecifiedCount());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int ActIDFieldNumber = 2;

		private int actID_;

		public const int IpIdListFieldNumber = 3;

		private static readonly FieldCodec<global::Cfg.IpCharacter.IPCharacterEnum> _repeated_ipIdList_codec = FieldCodec.ForEnum(((uint)(24)), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<global::Cfg.IpCharacter.IPCharacterEnum, int>)((global::Cfg.IpCharacter.IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, global::Cfg.IpCharacter.IPCharacterEnum>)((int x) => (global::Cfg.IpCharacter.IPCharacterEnum)x)));

		private readonly RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> ipIdList_ = new RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum>();

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberChallengeSpecifiedCount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[109];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberChallengeSpecifiedCount.Descriptor;

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ActID
		{
			get
			{
				return actID_;
			}
			set
			{
				actID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> IpIdList => ipIdList_;

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeSpecifiedCount()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeSpecifiedCount(TaskCondition_VtuberChallengeSpecifiedCount other)
			: this()
		{
			cnt_ = other.cnt_;
			actID_ = other.actID_;
			ipIdList_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeSpecifiedCount Clone()
		{
			return new TaskCondition_VtuberChallengeSpecifiedCount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberChallengeSpecifiedCount)(this)).Equals((TaskCondition_VtuberChallengeSpecifiedCount)(other as TaskCondition_VtuberChallengeSpecifiedCount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberChallengeSpecifiedCount other)
		{
			int num = ((other != null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_))) ? 8 : 0);
					break;
				case 6:
					num = ((other != this) ? 3 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((TaskCondition_VtuberChallengeSpecifiedCount)(this)).ActID != ((TaskCondition_VtuberChallengeSpecifiedCount)(other)).ActID) ? 2 : 4);
					break;
				case 3:
					num = ((((TaskCondition_VtuberChallengeSpecifiedCount)(this)).Cnt != ((TaskCondition_VtuberChallengeSpecifiedCount)(other)).Cnt) ? 9 : 5);
					break;
				case 7:
					return (byte)(1) != 0;
				case 8:
					return (byte)(0) != 0;
				case 0:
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
				case 3:
					if (((TaskCondition_VtuberChallengeSpecifiedCount)(this)).ActID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_009f;
				case 1:
					num2 = ExprUtility.Xor((num2), (ipIdList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((TaskCondition_VtuberChallengeSpecifiedCount)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 4:
					num2 ^= ((TaskCondition_VtuberChallengeSpecifiedCount)(this)).ActID.GetHashCode();
					goto IL_009f;
				case 0:
					num2 ^= ((TaskCondition_VtuberChallengeSpecifiedCount)(this)).Cnt.GetHashCode();
					goto IL_0026;
				case 5:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0026:
					num = 3;
					continue;
					IL_009f:
					num = 1;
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
						goto __obf_state_242_default;
			__obf_state_242_3:
				if (((TaskCondition_VtuberChallengeSpecifiedCount)(this)).ActID != 0)
				{
					goto __obf_state_242_5;
				}
				goto IL_0077;
			__obf_state_242_default:
				if (((TaskCondition_VtuberChallengeSpecifiedCount)(this)).Cnt != 0)
				{
					goto __obf_state_242_0;
				}
				goto IL_007f;
			__obf_state_242_1:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_242_2;
				}
				return;
			__obf_state_242_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeSpecifiedCount)(this)).ActID));
				goto IL_0077;
			__obf_state_242_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_242_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeSpecifiedCount)(this)).Cnt));
					goto IL_007f;
				}
			IL_0077:
				goto __obf_state_242_1;
			IL_007f:
				goto __obf_state_242_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((TaskCondition_VtuberChallengeSpecifiedCount)(this)).ActID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0050;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeSpecifiedCount)(this)).ActID));
					goto IL_0050;
				case 2:
					num2 += ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_VtuberChallengeSpecifiedCount)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0091;
				case 0:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeSpecifiedCount)(this)).Cnt))));
						goto IL_0091;
					}
					IL_0091:
					num = 3;
					continue;
					IL_0050:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_VtuberChallengeSpecifiedCount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_243_default;
			__obf_state_243_4:
				if (((TaskCondition_VtuberChallengeSpecifiedCount)(other)).ActID != 0)
				{
					goto __obf_state_243_0;
				}
				goto IL_004f;
			__obf_state_243_0:
				((TaskCondition_VtuberChallengeSpecifiedCount)(this)).ActID = (((TaskCondition_VtuberChallengeSpecifiedCount)(other)).ActID);
				goto IL_004f;
			__obf_state_243_default:
				if (((TaskCondition_VtuberChallengeSpecifiedCount)(other)).Cnt != 0)
				{
					goto __obf_state_243_1;
				}
				goto IL_0047;
			__obf_state_243_1:
				((TaskCondition_VtuberChallengeSpecifiedCount)(this)).Cnt = (((TaskCondition_VtuberChallengeSpecifiedCount)(other)).Cnt);
				goto IL_0047;
			__obf_state_243_3:
				{
					((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004f:
				goto __obf_state_243_3;
			IL_0047:
				goto __obf_state_243_4;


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
					default:
						num = ((num2 > (uint)16) ? 1 : 7);
						continue;
					case 7:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 4:
						if (num2 != (uint)(26))
						{
							goto IL_011b;
						}
						goto IL_0143;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
						break;
					case 6:
						((TaskCondition_VtuberChallengeSpecifiedCount)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((TaskCondition_VtuberChallengeSpecifiedCount)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 != (uint)(24))
						{
							num = 4;
							continue;
						}
						goto IL_0143;
					case 2:
						if (num2 != (uint)16)
						{
							goto IL_011b;
						}
						num = 6;
						continue;
					case 3:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 9;
								continue;
							}
							return;
						}
						IL_0143:
						num = 8;
						continue;
						IL_011b:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

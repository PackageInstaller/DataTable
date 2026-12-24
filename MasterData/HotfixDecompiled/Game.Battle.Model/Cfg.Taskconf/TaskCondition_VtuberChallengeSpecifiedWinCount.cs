namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberChallengeSpecifiedWinCount : IMessage<TaskCondition_VtuberChallengeSpecifiedWinCount>, IMessage, IEquatable<TaskCondition_VtuberChallengeSpecifiedWinCount>, IDeepCloneable<TaskCondition_VtuberChallengeSpecifiedWinCount>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberChallengeSpecifiedWinCount> _parser = new MessageParser<TaskCondition_VtuberChallengeSpecifiedWinCount>(() => new TaskCondition_VtuberChallengeSpecifiedWinCount());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int ActIDFieldNumber = 2;

		private int actID_;

		public const int IpIdListFieldNumber = 3;

		private static readonly FieldCodec<global::Cfg.IpCharacter.IPCharacterEnum> _repeated_ipIdList_codec = FieldCodec.ForEnum(((uint)(24)), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<global::Cfg.IpCharacter.IPCharacterEnum, int>)((global::Cfg.IpCharacter.IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, global::Cfg.IpCharacter.IPCharacterEnum>)((int x) => (global::Cfg.IpCharacter.IPCharacterEnum)x)));

		private readonly RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> ipIdList_ = new RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum>();

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberChallengeSpecifiedWinCount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[110];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberChallengeSpecifiedWinCount.Descriptor;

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
		public TaskCondition_VtuberChallengeSpecifiedWinCount()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeSpecifiedWinCount(TaskCondition_VtuberChallengeSpecifiedWinCount other)
			: this()
		{
			cnt_ = other.cnt_;
			actID_ = other.actID_;
			ipIdList_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeSpecifiedWinCount Clone()
		{
			return new TaskCondition_VtuberChallengeSpecifiedWinCount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).Equals((TaskCondition_VtuberChallengeSpecifiedWinCount)(other as TaskCondition_VtuberChallengeSpecifiedWinCount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberChallengeSpecifiedWinCount other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 5:
					num = ((((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).Cnt == ((TaskCondition_VtuberChallengeSpecifiedWinCount)(other)).Cnt) ? 6 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_))) ? 9 : 7);
					break;
				case 8:
					return (byte)(1) != 0;
				case 6:
					num = ((((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).ActID != ((TaskCondition_VtuberChallengeSpecifiedWinCount)(other)).ActID) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 5 : 8);
					break;
				case 7:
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
				case 2:
					num2 ^= ipIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).Cnt.GetHashCode();
					goto IL_0096;
				case 3:
					if (((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).ActID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a1;
				default:
					num2 = 1;
					if (((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0096;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						num2 ^= ((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).ActID.GetHashCode();
						goto IL_00a1;
					}
					IL_0096:
					num = 3;
					continue;
					IL_00a1:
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
						goto __obf_state_244_default;
			__obf_state_244_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_244_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).Cnt));
				goto IL_003c;
			__obf_state_244_default:
				if (((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).Cnt != 0)
				{
					goto __obf_state_244_4;
				}
				goto IL_003c;
			__obf_state_244_2:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_244_5;
				}
				return;
			__obf_state_244_3:
				if (((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).ActID != 0)
				{
					goto __obf_state_244_0;
				}
				goto IL_007b;
			__obf_state_244_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).ActID));
					goto IL_007b;
				}
			IL_007b:
				goto __obf_state_244_2;
			IL_003c:
				goto __obf_state_244_3;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec))));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).Cnt));
					goto IL_0029;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0029;
				case 4:
					if (((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).ActID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).ActID))));
						goto IL_0039;
					}
					IL_0039:
					num = 3;
					continue;
					IL_0029:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_VtuberChallengeSpecifiedWinCount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_245_default;
			__obf_state_245_3:
				if (((TaskCondition_VtuberChallengeSpecifiedWinCount)(other)).ActID != 0)
				{
					goto __obf_state_245_1;
				}
				goto IL_0046;
			__obf_state_245_2:
				((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).Cnt = (((TaskCondition_VtuberChallengeSpecifiedWinCount)(other)).Cnt);
				goto IL_0036;
			__obf_state_245_1:
				((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).ActID = (((TaskCondition_VtuberChallengeSpecifiedWinCount)(other)).ActID);
				goto IL_0046;
			__obf_state_245_default:
				if (((TaskCondition_VtuberChallengeSpecifiedWinCount)(other)).Cnt != 0)
				{
					goto __obf_state_245_2;
				}
				goto IL_0036;
			__obf_state_245_4:
				{
					((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_245_4;
			IL_0036:
				goto __obf_state_245_3;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						if (num2 != (uint)16)
						{
							goto IL_0106;
						}
						num = 2;
						continue;
					case 5:
						((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						if (num2 == (uint)(26))
						{
							goto IL_00f9;
						}
						goto IL_0106;
					default:
						num = ((num2 <= (uint)16) ? 6 : 8);
						continue;
					case 6:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					case 2:
						((TaskCondition_VtuberChallengeSpecifiedWinCount)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
						break;
					case 8:
						{
							if (num2 != (uint)(24))
							{
								num = 9;
								continue;
							}
							goto IL_00f9;
						}
						IL_0106:
						num = 7;
						continue;
						IL_00f9:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}

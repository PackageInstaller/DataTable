namespace Cfg.IpCharacter
{
	public sealed class CharacterStoryUnlock : IMessage<CharacterStoryUnlock>, IMessage, IEquatable<CharacterStoryUnlock>, IDeepCloneable<CharacterStoryUnlock>, IBufferMessage
	{
		private static readonly MessageParser<CharacterStoryUnlock> _parser = new MessageParser<CharacterStoryUnlock>(() => new CharacterStoryUnlock());

		private UnknownFieldSet _unknownFields;

		public const int TaskIDFieldNumber = 1;

		private int taskID_;

		public const int TaskConditionFieldNumber = 2;

		private global::Cfg.Commoncondition.CultivationConditionBase taskCondition_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterStoryUnlock> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CharacterStoryUnlock.Descriptor;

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
		public CharacterStoryUnlock()
		{
		}

		[DebuggerNonUserCode]
		public CharacterStoryUnlock(CharacterStoryUnlock other)
		{
			int num = 3;
			CharacterStoryUnlock characterStoryUnlock3 = default;
			CharacterStoryUnlock characterStoryUnlock = default;
			object obj = default;
			while (true)
			{
				CharacterStoryUnlock characterStoryUnlock2;
				object obj2;
				switch (num)
				{
				case 1:
					characterStoryUnlock2 = characterStoryUnlock3;
					obj2 = ((Cfg.Commoncondition.CultivationConditionBase)(other.taskCondition_)).Clone();
					goto IL_006c;
				case 2:
					characterStoryUnlock2 = characterStoryUnlock3;
					obj2 = null;
					goto IL_006c;
				case 0:
					{
						characterStoryUnlock.taskCondition_ = (global::Cfg.Commoncondition.CultivationConditionBase)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					characterStoryUnlock = characterStoryUnlock2;
					num = 0;
					continue;
				}
				this..ctor();
				taskID_ = other.taskID_;
				if (other.taskCondition_ == null)
				{
					characterStoryUnlock3 = this;
					num = 2;
				}
				else
				{
					characterStoryUnlock3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterStoryUnlock Clone()
		{
			return new CharacterStoryUnlock(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CharacterStoryUnlock)(this)).Equals((Cfg.IpCharacter.CharacterStoryUnlock)(other as CharacterStoryUnlock));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterStoryUnlock other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 4 : 0);
					break;
				case 6:
					num = ((!object.Equals(((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskCondition, ((Cfg.IpCharacter.CharacterStoryUnlock)(other)).TaskCondition)) ? 2 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskID == ((Cfg.IpCharacter.CharacterStoryUnlock)(other)).TaskID) ? 6 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskCondition.GetHashCode()));
					goto IL_003b;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0033;
				case 0:
					num2 ^= ((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskID.GetHashCode();
					goto IL_0033;
				case 4:
					{
						if (taskCondition_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_003b;
					}
					IL_003b:
					num = 1;
					continue;
					IL_0033:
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
						goto __obf_state_821_default;
			__obf_state_821_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_821_1:
				if (taskCondition_ != null)
				{
					goto __obf_state_821_2;
				}
				goto IL_00a4;
			__obf_state_821_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskID));
				goto IL_0084;
			__obf_state_821_0:
				if (_unknownFields != null)
				{
					goto __obf_state_821_4;
				}
				return;
			__obf_state_821_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskCondition));
				goto IL_00a4;
			__obf_state_821_default:
				{
					if (((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskID != 0)
					{
						goto __obf_state_821_5;
					}
					goto IL_0084;
				}
			IL_00a4:
				goto __obf_state_821_0;
			IL_0084:
				goto __obf_state_821_1;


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
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskCondition));
					goto IL_00a8;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00b3;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskID))));
					goto IL_00b3;
				case 4:
					{
						if (taskCondition_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_00a8;
					}
					IL_00b3:
					num = 4;
					continue;
					IL_00a8:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterStoryUnlock other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_822_default;
			__obf_state_822_2:
				((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskCondition = (Cfg.Commoncondition.CultivationConditionBase)(new global::Cfg.Commoncondition.CultivationConditionBase());
				goto IL_0059;
			__obf_state_822_0:
				if (taskCondition_ == null)
				{
					goto __obf_state_822_2;
				}
				goto IL_0059;
			__obf_state_822_1:
				if (other.taskCondition_ != null)
				{
					goto __obf_state_822_0;
				}
				goto IL_00da;
			__obf_state_822_5:
				((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskID = (((Cfg.IpCharacter.CharacterStoryUnlock)(other)).TaskID);
				goto IL_006b;
			__obf_state_822_default:
				if (((Cfg.IpCharacter.CharacterStoryUnlock)(other)).TaskID != 0)
				{
					goto __obf_state_822_5;
				}
				goto IL_006b;
			__obf_state_822_4:
				((Cfg.Commoncondition.CultivationConditionBase)(((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskCondition)).MergeFrom((Cfg.Commoncondition.CultivationConditionBase)(((Cfg.IpCharacter.CharacterStoryUnlock)(other)).TaskCondition));
				goto IL_00da;
			__obf_state_822_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_822_4;
			IL_006b:
				goto __obf_state_822_1;
			IL_00da:
				goto __obf_state_822_6;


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
					case 1:
						((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskCondition = (Cfg.Commoncondition.CultivationConditionBase)(new global::Cfg.Commoncondition.CultivationConditionBase());
						goto IL_00e2;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskCondition));
						break;
					case 5:
						num = ((num2 == (uint)18) ? 7 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						if (taskCondition_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00e2;
					default:
						num = ((num2 != (uint)8) ? 5 : 2);
						continue;
					case 2:
						((Cfg.IpCharacter.CharacterStoryUnlock)(this)).TaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 4;
								continue;
							}
							return;
						}
						IL_00e2:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

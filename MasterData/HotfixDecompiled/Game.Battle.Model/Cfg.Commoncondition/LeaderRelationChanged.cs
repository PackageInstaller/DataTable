namespace Cfg.Commoncondition
{
	public sealed class LeaderRelationChanged : IMessage<LeaderRelationChanged>, IMessage, IEquatable<LeaderRelationChanged>, IDeepCloneable<LeaderRelationChanged>, IBufferMessage
	{
		private static readonly MessageParser<LeaderRelationChanged> _parser = new MessageParser<LeaderRelationChanged>(() => new LeaderRelationChanged());

		private UnknownFieldSet _unknownFields;

		public const int ChangeTypeFieldNumber = 1;

		private int changeType_;

		[DebuggerNonUserCode]
		public static MessageParser<LeaderRelationChanged> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Add((-890109571), (890109613))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.LeaderRelationChanged.Descriptor;

		[DebuggerNonUserCode]
		public int ChangeType
		{
			get
			{
				return changeType_;
			}
			set
			{
				changeType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public LeaderRelationChanged()
		{
		}

		[DebuggerNonUserCode]
		public LeaderRelationChanged(LeaderRelationChanged other)
			: this()
		{
			changeType_ = other.changeType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public LeaderRelationChanged Clone()
		{
			return new LeaderRelationChanged(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.LeaderRelationChanged)(this)).Equals((Cfg.Commoncondition.LeaderRelationChanged)(other as LeaderRelationChanged));
		}

		[DebuggerNonUserCode]
		public bool Equals(LeaderRelationChanged other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.Commoncondition.LeaderRelationChanged)(this)).ChangeType == ((Cfg.Commoncondition.LeaderRelationChanged)(other)).ChangeType) ? 5 : 3);
					break;
				case 0:
					num = ((other == this) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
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
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.LeaderRelationChanged)(this)).ChangeType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008c;
				case 3:
					num2 ^= ((Cfg.Commoncondition.LeaderRelationChanged)(this)).ChangeType.GetHashCode();
					goto IL_008c;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_008c:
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
			int num = 0;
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
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.LeaderRelationChanged)(this)).ChangeType));
					break;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((Cfg.Commoncondition.LeaderRelationChanged)(this)).ChangeType != 0)
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 1;
			}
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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.LeaderRelationChanged)(this)).ChangeType));
					goto IL_001e;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.LeaderRelationChanged)(this)).ChangeType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_001e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(LeaderRelationChanged other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1254_default;
			__obf_state_1254_1:
				((Cfg.Commoncondition.LeaderRelationChanged)(this)).ChangeType = (((Cfg.Commoncondition.LeaderRelationChanged)(other)).ChangeType);
				goto IL_0044;
			__obf_state_1254_default:
				if (((Cfg.Commoncondition.LeaderRelationChanged)(other)).ChangeType != 0)
				{
					goto __obf_state_1254_1;
				}
				goto IL_0044;
			__obf_state_1254_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_1254_2;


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
						((Cfg.Commoncondition.LeaderRelationChanged)(this)).ChangeType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}

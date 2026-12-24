namespace Cfg.Commoncondition
{
	public sealed class TeammateRelationChanged : IMessage<TeammateRelationChanged>, IMessage, IEquatable<TeammateRelationChanged>, IDeepCloneable<TeammateRelationChanged>, IBufferMessage
	{
		private static readonly MessageParser<TeammateRelationChanged> _parser = new MessageParser<TeammateRelationChanged>(() => new TeammateRelationChanged());

		private UnknownFieldSet _unknownFields;

		public const int ChangeTypeFieldNumber = 1;

		private int changeType_;

		[DebuggerNonUserCode]
		public static MessageParser<TeammateRelationChanged> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[41];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.TeammateRelationChanged.Descriptor;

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
		public TeammateRelationChanged()
		{
		}

		[DebuggerNonUserCode]
		public TeammateRelationChanged(TeammateRelationChanged other)
			: this()
		{
			changeType_ = other.changeType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TeammateRelationChanged Clone()
		{
			return new TeammateRelationChanged(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.TeammateRelationChanged)(this)).Equals((Cfg.Commoncondition.TeammateRelationChanged)(other as TeammateRelationChanged));
		}

		[DebuggerNonUserCode]
		public bool Equals(TeammateRelationChanged other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((((Cfg.Commoncondition.TeammateRelationChanged)(this)).ChangeType != ((Cfg.Commoncondition.TeammateRelationChanged)(other)).ChangeType) ? 1 : 2);
					break;
				case 2:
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
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.TeammateRelationChanged)(this)).ChangeType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_007c;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.TeammateRelationChanged)(this)).ChangeType.GetHashCode()));
					goto IL_007c;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_007c:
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
						goto __obf_state_1252_default;
			__obf_state_1252_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1252_2;
				}
				return;
			__obf_state_1252_default:
				if (((Cfg.Commoncondition.TeammateRelationChanged)(this)).ChangeType != 0)
				{
					goto __obf_state_1252_0;
				}
				goto IL_0040;
			__obf_state_1252_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeammateRelationChanged)(this)).ChangeType));
				goto IL_0040;
			__obf_state_1252_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0040:
				goto __obf_state_1252_1;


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
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.TeammateRelationChanged)(this)).ChangeType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005e;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeammateRelationChanged)(this)).ChangeType));
						goto IL_005e;
					}
					IL_005e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TeammateRelationChanged other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1253_default;
			__obf_state_1253_2:
				((Cfg.Commoncondition.TeammateRelationChanged)(this)).ChangeType = (((Cfg.Commoncondition.TeammateRelationChanged)(other)).ChangeType);
				goto IL_004b;
			__obf_state_1253_default:
				if (((Cfg.Commoncondition.TeammateRelationChanged)(other)).ChangeType != 0)
				{
					goto __obf_state_1253_2;
				}
				goto IL_004b;
			__obf_state_1253_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004b:
				goto __obf_state_1253_1;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 1:
						((Cfg.Commoncondition.TeammateRelationChanged)(this)).ChangeType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

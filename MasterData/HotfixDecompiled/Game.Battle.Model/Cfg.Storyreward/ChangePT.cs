namespace Cfg.Storyreward
{
	public sealed class ChangePT : IMessage<ChangePT>, IMessage, IEquatable<ChangePT>, IDeepCloneable<ChangePT>, IBufferMessage
	{
		private static readonly MessageParser<ChangePT> _parser = new MessageParser<ChangePT>(() => new ChangePT());

		private UnknownFieldSet _unknownFields;

		public const int ChangeValueFieldNumber = 1;

		private int changeValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ChangePT> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryrewardReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyreward.ChangePT.Descriptor;

		[DebuggerNonUserCode]
		public int ChangeValue
		{
			get
			{
				return changeValue_;
			}
			set
			{
				changeValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChangePT()
		{
		}

		[DebuggerNonUserCode]
		public ChangePT(ChangePT other)
			: this()
		{
			changeValue_ = other.changeValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChangePT Clone()
		{
			return new ChangePT(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyreward.ChangePT)(this)).Equals((Cfg.Storyreward.ChangePT)(other as ChangePT));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChangePT other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = ((((Cfg.Storyreward.ChangePT)(this)).ChangeValue != ((Cfg.Storyreward.ChangePT)(other)).ChangeValue) ? 4 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Storyreward.ChangePT)(this)).ChangeValue.GetHashCode();
					goto IL_0050;
				default:
					num2 = 1;
					if (((Cfg.Storyreward.ChangePT)(this)).ChangeValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0050;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0050:
					num = 0;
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
						goto __obf_state_414_default;
			__obf_state_414_default:
				if (((Cfg.Storyreward.ChangePT)(this)).ChangeValue != 0)
				{
					goto __obf_state_414_0;
				}
				goto IL_0065;
			__obf_state_414_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyreward.ChangePT)(this)).ChangeValue));
				goto IL_0065;
			__obf_state_414_1:
				if (_unknownFields != null)
				{
					goto __obf_state_414_2;
				}
				return;
			__obf_state_414_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0065:
				goto __obf_state_414_1;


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
				default:
					num2 = 0;
					if (((Cfg.Storyreward.ChangePT)(this)).ChangeValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0045;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyreward.ChangePT)(this)).ChangeValue));
						goto IL_0045;
					}
					IL_0045:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChangePT other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_415_default;
			__obf_state_415_default:
				if (((Cfg.Storyreward.ChangePT)(other)).ChangeValue != 0)
				{
					goto __obf_state_415_1;
				}
				goto IL_0033;
			__obf_state_415_1:
				((Cfg.Storyreward.ChangePT)(this)).ChangeValue = (((Cfg.Storyreward.ChangePT)(other)).ChangeValue);
				goto IL_0033;
			__obf_state_415_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_415_0;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Storyreward.ChangePT)(this)).ChangeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}

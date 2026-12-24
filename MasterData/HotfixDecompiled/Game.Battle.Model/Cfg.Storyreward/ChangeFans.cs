namespace Cfg.Storyreward
{
	public sealed class ChangeFans : IMessage<ChangeFans>, IMessage, IEquatable<ChangeFans>, IDeepCloneable<ChangeFans>, IBufferMessage
	{
		private static readonly MessageParser<ChangeFans> _parser = new MessageParser<ChangeFans>(() => new ChangeFans());

		private UnknownFieldSet _unknownFields;

		public const int ChangeValueFieldNumber = 1;

		private int changeValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ChangeFans> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryrewardReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyreward.ChangeFans.Descriptor;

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
		public ChangeFans()
		{
		}

		[DebuggerNonUserCode]
		public ChangeFans(ChangeFans other)
			: this()
		{
			changeValue_ = other.changeValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChangeFans Clone()
		{
			return new ChangeFans(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyreward.ChangeFans)(this)).Equals((Cfg.Storyreward.ChangeFans)(other as ChangeFans));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChangeFans other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Storyreward.ChangeFans)(this)).ChangeValue != ((Cfg.Storyreward.ChangeFans)(other)).ChangeValue) ? 3 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 2 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyreward.ChangeFans)(this)).ChangeValue.GetHashCode()));
					goto IL_0068;
				default:
					num2 = 1;
					if (((Cfg.Storyreward.ChangeFans)(this)).ChangeValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0068;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0068:
					num = 3;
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
						goto __obf_state_416_default;
			__obf_state_416_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyreward.ChangeFans)(this)).ChangeValue));
				goto IL_005d;
			__obf_state_416_default:
				if (((Cfg.Storyreward.ChangeFans)(this)).ChangeValue != 0)
				{
					goto __obf_state_416_0;
				}
				goto IL_005d;
			__obf_state_416_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_416_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_416_1;
					}
					return;
				}
			IL_005d:
				goto __obf_state_416_3;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyreward.ChangeFans)(this)).ChangeValue))));
					goto IL_004b;
				default:
					{
						num2 = 0;
						if (((Cfg.Storyreward.ChangeFans)(this)).ChangeValue != 0)
						{
							num = 2;
							continue;
						}
						goto IL_004b;
					}
					IL_004b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChangeFans other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_417_default;
			__obf_state_417_default:
				if (((Cfg.Storyreward.ChangeFans)(other)).ChangeValue != 0)
				{
					goto __obf_state_417_1;
				}
				goto IL_0043;
			__obf_state_417_1:
				((Cfg.Storyreward.ChangeFans)(this)).ChangeValue = (((Cfg.Storyreward.ChangeFans)(other)).ChangeValue);
				goto IL_0043;
			__obf_state_417_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0043:
				goto __obf_state_417_0;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 3 : 0);
						continue;
					case 0:
						((Cfg.Storyreward.ChangeFans)(this)).ChangeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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

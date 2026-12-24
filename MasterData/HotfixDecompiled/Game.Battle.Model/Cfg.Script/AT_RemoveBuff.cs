namespace Cfg.Script
{
	public sealed class AT_RemoveBuff : IMessage<AT_RemoveBuff>, IMessage, IEquatable<AT_RemoveBuff>, IDeepCloneable<AT_RemoveBuff>, IBufferMessage
	{
		private static readonly MessageParser<AT_RemoveBuff> _parser = new MessageParser<AT_RemoveBuff>(() => new AT_RemoveBuff());

		private UnknownFieldSet _unknownFields;

		public const int BuffIdFieldNumber = 1;

		private int buffId_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_RemoveBuff> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_RemoveBuff.Descriptor;

		[DebuggerNonUserCode]
		public int BuffId
		{
			get
			{
				return buffId_;
			}
			set
			{
				buffId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_RemoveBuff()
		{
		}

		[DebuggerNonUserCode]
		public AT_RemoveBuff(AT_RemoveBuff other)
			: this()
		{
			buffId_ = other.buffId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_RemoveBuff Clone()
		{
			return new AT_RemoveBuff(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_RemoveBuff)(this)).Equals((Cfg.Script.AT_RemoveBuff)(other as AT_RemoveBuff));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_RemoveBuff other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Script.AT_RemoveBuff)(this)).BuffId != ((Cfg.Script.AT_RemoveBuff)(other)).BuffId) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 2 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.AT_RemoveBuff)(this)).BuffId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 ^= ((Cfg.Script.AT_RemoveBuff)(this)).BuffId.GetHashCode();
					goto IL_0026;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0026:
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
						goto __obf_state_461_default;
			__obf_state_461_default:
				if (((Cfg.Script.AT_RemoveBuff)(this)).BuffId != 0)
				{
					goto __obf_state_461_0;
				}
				goto IL_0065;
			__obf_state_461_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_RemoveBuff)(this)).BuffId));
				goto IL_0065;
			__obf_state_461_1:
				if (_unknownFields != null)
				{
					goto __obf_state_461_2;
				}
				return;
			__obf_state_461_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0065:
				goto __obf_state_461_1;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.AT_RemoveBuff)(this)).BuffId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_RemoveBuff)(this)).BuffId))));
						goto IL_005e;
					}
					IL_005e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_RemoveBuff other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_462_default;
			__obf_state_462_default:
				if (((Cfg.Script.AT_RemoveBuff)(other)).BuffId != 0)
				{
					goto __obf_state_462_2;
				}
				goto IL_0033;
			__obf_state_462_2:
				((Cfg.Script.AT_RemoveBuff)(this)).BuffId = (((Cfg.Script.AT_RemoveBuff)(other)).BuffId);
				goto IL_0033;
			__obf_state_462_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_462_1;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Script.AT_RemoveBuff)(this)).BuffId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}

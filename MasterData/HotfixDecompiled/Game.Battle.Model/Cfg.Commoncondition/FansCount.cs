namespace Cfg.Commoncondition
{
	public sealed class FansCount : IMessage<FansCount>, IMessage, IEquatable<FansCount>, IDeepCloneable<FansCount>, IBufferMessage
	{
		private static readonly MessageParser<FansCount> _parser = new MessageParser<FansCount>(() => new FansCount());

		private UnknownFieldSet _unknownFields;

		public const int FansNumFieldNumber = 1;

		private int fansNum_;

		[DebuggerNonUserCode]
		public static MessageParser<FansCount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.FansCount.Descriptor;

		[DebuggerNonUserCode]
		public int FansNum
		{
			get
			{
				return fansNum_;
			}
			set
			{
				fansNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FansCount()
		{
		}

		[DebuggerNonUserCode]
		public FansCount(FansCount other)
			: this()
		{
			fansNum_ = other.fansNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FansCount Clone()
		{
			return new FansCount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.FansCount)(this)).Equals((Cfg.Commoncondition.FansCount)(other as FansCount));
		}

		[DebuggerNonUserCode]
		public bool Equals(FansCount other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 4 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.FansCount)(this)).FansNum != ((Cfg.Commoncondition.FansCount)(other)).FansNum) ? 2 : 5);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.FansCount)(this)).FansNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004a;
				case 1:
					num2 ^= ((Cfg.Commoncondition.FansCount)(this)).FansNum.GetHashCode();
					goto IL_004a;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_004a:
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
						goto __obf_state_1182_default;
			__obf_state_1182_default:
				if (((Cfg.Commoncondition.FansCount)(this)).FansNum != 0)
				{
					goto __obf_state_1182_2;
				}
				goto IL_001e;
			__obf_state_1182_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1182_3;
				}
				return;
			__obf_state_1182_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.FansCount)(this)).FansNum));
				goto IL_001e;
			__obf_state_1182_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1182_1;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.FansCount)(this)).FansNum));
					goto IL_009a;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.FansCount)(this)).FansNum != 0)
						{
							num = 1;
							continue;
						}
						goto IL_009a;
					}
					IL_009a:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FansCount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1183_default;
			__obf_state_1183_default:
				if (((Cfg.Commoncondition.FansCount)(other)).FansNum != 0)
				{
					goto __obf_state_1183_2;
				}
				goto IL_002a;
			__obf_state_1183_2:
				((Cfg.Commoncondition.FansCount)(this)).FansNum = (((Cfg.Commoncondition.FansCount)(other)).FansNum);
				goto IL_002a;
			__obf_state_1183_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002a:
				goto __obf_state_1183_1;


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
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 3:
						((Cfg.Commoncondition.FansCount)(this)).FansNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

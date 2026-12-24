namespace Cfg.Systemstory
{
	public sealed class BeforeEnterMainUI : IMessage<BeforeEnterMainUI>, IMessage, IEquatable<BeforeEnterMainUI>, IDeepCloneable<BeforeEnterMainUI>, IBufferMessage
	{
		private static readonly MessageParser<BeforeEnterMainUI> _parser = new MessageParser<BeforeEnterMainUI>(() => new BeforeEnterMainUI());

		private UnknownFieldSet _unknownFields;

		public const int LoginFieldNumber = 1;

		private int login_;

		public const int LoadingFieldNumber = 2;

		private int loading_;

		[DebuggerNonUserCode]
		public static MessageParser<BeforeEnterMainUI> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSystemstoryReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => BeforeEnterMainUI.Descriptor;

		[DebuggerNonUserCode]
		public int Login
		{
			get
			{
				return login_;
			}
			set
			{
				login_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Loading
		{
			get
			{
				return loading_;
			}
			set
			{
				loading_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BeforeEnterMainUI()
		{
		}

		[DebuggerNonUserCode]
		public BeforeEnterMainUI(BeforeEnterMainUI other)
			: this()
		{
			login_ = other.login_;
			loading_ = other.loading_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BeforeEnterMainUI Clone()
		{
			return new BeforeEnterMainUI(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((BeforeEnterMainUI)(this)).Equals((BeforeEnterMainUI)(other as BeforeEnterMainUI));
		}

		[DebuggerNonUserCode]
		public bool Equals(BeforeEnterMainUI other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((((BeforeEnterMainUI)(this)).Loading != ((BeforeEnterMainUI)(other)).Loading) ? 4 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 7 : 5);
					break;
				case 7:
					num = ((((BeforeEnterMainUI)(this)).Login == ((BeforeEnterMainUI)(other)).Login) ? 0 : 3);
					break;
				case 6:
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
				case 3:
					if (((BeforeEnterMainUI)(this)).Loading != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003d;
				case 0:
					num2 = ExprUtility.Xor((num2), (((BeforeEnterMainUI)(this)).Loading.GetHashCode()));
					goto IL_003d;
				default:
					num2 = 1;
					if (((BeforeEnterMainUI)(this)).Login != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006e;
				case 2:
					num2 ^= ((BeforeEnterMainUI)(this)).Login.GetHashCode();
					goto IL_006e;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_003d:
					num = 4;
					continue;
					IL_006e:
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
						goto __obf_state_363_default;
			__obf_state_363_3:
				if (_unknownFields != null)
				{
					goto __obf_state_363_2;
				}
				return;
			__obf_state_363_default:
				if (((BeforeEnterMainUI)(this)).Login != 0)
				{
					goto __obf_state_363_5;
				}
				goto IL_0082;
			__obf_state_363_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BeforeEnterMainUI)(this)).Loading));
				goto IL_0098;
			__obf_state_363_4:
				if (((BeforeEnterMainUI)(this)).Loading != 0)
				{
					goto __obf_state_363_0;
				}
				goto IL_0098;
			__obf_state_363_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BeforeEnterMainUI)(this)).Login));
				goto IL_0082;
			__obf_state_363_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0082:
				goto __obf_state_363_4;
			IL_0098:
				goto __obf_state_363_3;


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
					if (((BeforeEnterMainUI)(this)).Loading != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a1;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((BeforeEnterMainUI)(this)).Login != 0)
					{
						num = 5;
						continue;
					}
					goto IL_005a;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((BeforeEnterMainUI)(this)).Loading));
					goto IL_00a1;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((BeforeEnterMainUI)(this)).Login));
						goto IL_005a;
					}
					IL_005a:
					num = 3;
					continue;
					IL_00a1:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BeforeEnterMainUI other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_364_default;
			__obf_state_364_default:
				if (((BeforeEnterMainUI)(other)).Login != 0)
				{
					goto __obf_state_364_2;
				}
				goto IL_0068;
			__obf_state_364_3:
				((BeforeEnterMainUI)(this)).Loading = (((BeforeEnterMainUI)(other)).Loading);
				goto IL_0070;
			__obf_state_364_2:
				((BeforeEnterMainUI)(this)).Login = (((BeforeEnterMainUI)(other)).Login);
				goto IL_0068;
			__obf_state_364_0:
				if (((BeforeEnterMainUI)(other)).Loading != 0)
				{
					goto __obf_state_364_3;
				}
				goto IL_0070;
			__obf_state_364_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_364_0;
			IL_0070:
				goto __obf_state_364_1;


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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((BeforeEnterMainUI)(this)).Login = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 0:
						num = ((num2 != (uint)16) ? 5 : 1);
						continue;
					case 1:
						((BeforeEnterMainUI)(this)).Loading = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Commoncondition
{
	public sealed class UIClose : IMessage<UIClose>, IMessage, IEquatable<UIClose>, IDeepCloneable<UIClose>, IBufferMessage
	{
		private static readonly MessageParser<UIClose> _parser = new MessageParser<UIClose>(() => new UIClose());

		private UnknownFieldSet _unknownFields;

		public const int UIIdFieldNumber = 1;

		private int uIId_;

		[DebuggerNonUserCode]
		public static MessageParser<UIClose> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[71];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.UIClose.Descriptor;

		[DebuggerNonUserCode]
		public int UIId
		{
			get
			{
				return uIId_;
			}
			set
			{
				uIId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public UIClose()
		{
		}

		[DebuggerNonUserCode]
		public UIClose(UIClose other)
			: this()
		{
			uIId_ = other.uIId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UIClose Clone()
		{
			return new UIClose(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.UIClose)(this)).Equals((Cfg.Commoncondition.UIClose)(other as UIClose));
		}

		[DebuggerNonUserCode]
		public bool Equals(UIClose other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other == this) ? 2 : 1);
					break;
				case 1:
					num = ((((Cfg.Commoncondition.UIClose)(this)).UIId != ((Cfg.Commoncondition.UIClose)(other)).UIId) ? 3 : 5);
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
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Cfg.Commoncondition.UIClose)(this)).UIId.GetHashCode();
					goto IL_004e;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoncondition.UIClose)(this)).UIId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_004e;
					}
					IL_004e:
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
						goto __obf_state_1296_default;
			__obf_state_1296_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1296_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1296_0;
				}
				return;
			__obf_state_1296_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.UIClose)(this)).UIId));
				goto IL_0041;
			__obf_state_1296_default:
				{
					if (((Cfg.Commoncondition.UIClose)(this)).UIId != 0)
					{
						goto __obf_state_1296_2;
					}
					goto IL_0041;
				}
			IL_0041:
				goto __obf_state_1296_3;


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
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.UIClose)(this)).UIId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005e;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.UIClose)(this)).UIId))));
					goto IL_005e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_005e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UIClose other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1297_default;
			__obf_state_1297_default:
				if (((Cfg.Commoncondition.UIClose)(other)).UIId != 0)
				{
					goto __obf_state_1297_2;
				}
				goto IL_002c;
			__obf_state_1297_2:
				((Cfg.Commoncondition.UIClose)(this)).UIId = (((Cfg.Commoncondition.UIClose)(other)).UIId);
				goto IL_002c;
			__obf_state_1297_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_1297_1;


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
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Commoncondition.UIClose)(this)).UIId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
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

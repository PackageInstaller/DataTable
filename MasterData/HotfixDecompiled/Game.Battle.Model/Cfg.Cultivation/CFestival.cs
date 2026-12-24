namespace Cfg.Cultivation
{
	public sealed class CFestival : IMessage<CFestival>, IMessage, IEquatable<CFestival>, IDeepCloneable<CFestival>, IBufferMessage
	{
		private static readonly MessageParser<CFestival> _parser = new MessageParser<CFestival>(() => new CFestival());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int TextFieldNumber = 2;

		private string text_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CFestival> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Add((-253563510), (253563575))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CFestival.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Text
		{
			get
			{
				return text_;
			}
			set
			{
				text_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CFestival()
		{
		}

		[DebuggerNonUserCode]
		public CFestival(CFestival other)
			: this()
		{
			iD_ = other.iD_;
			text_ = other.text_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CFestival Clone()
		{
			return new CFestival(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CFestival)(this)).Equals((Cfg.Cultivation.CFestival)(other as CFestival));
		}

		[DebuggerNonUserCode]
		public bool Equals(CFestival other)
		{
			int num = ((other != null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
					num = ((((Cfg.Cultivation.CFestival)(this)).ID != ((Cfg.Cultivation.CFestival)(other)).ID) ? 6 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Cultivation.CFestival)(this)).Text != ((Cfg.Cultivation.CFestival)(other)).Text) ? 2 : 3);
					break;
				case 3:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CFestival)(this)).ID.GetHashCode()));
					goto IL_00eb;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CFestival)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00eb;
				case 4:
					num2 ^= ((Cfg.Cultivation.CFestival)(this)).Text.GetHashCode();
					goto IL_00b6;
				case 5:
					{
						if (((Cfg.Cultivation.CFestival)(this)).Text.Length != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00b6;
					}
					IL_00b6:
					num = 3;
					continue;
					IL_00eb:
					num = 5;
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
						goto __obf_state_1025_default;
			__obf_state_1025_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CFestival)(this)).Text));
				goto IL_00ed;
			__obf_state_1025_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1025_4;
				}
				return;
			__obf_state_1025_default:
				if (((Cfg.Cultivation.CFestival)(this)).ID != 0)
				{
					goto __obf_state_1025_1;
				}
				goto IL_002e;
			__obf_state_1025_5:
				if (((Cfg.Cultivation.CFestival)(this)).Text.Length != 0)
				{
					goto __obf_state_1025_3;
				}
				goto IL_00ed;
			__obf_state_1025_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1025_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CFestival)(this)).ID));
					goto IL_002e;
				}
			IL_00ed:
				goto __obf_state_1025_2;
			IL_002e:
				goto __obf_state_1025_5;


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
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CFestival)(this)).Text))))));
					goto IL_0115;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CFestival)(this)).ID))));
					goto IL_006c;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CFestival)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006c;
				case 5:
					{
						if (((Cfg.Cultivation.CFestival)(this)).Text.Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0115;
					}
					IL_0115:
					num = 4;
					continue;
					IL_006c:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CFestival other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1026_default;
			__obf_state_1026_3:
				if (((Cfg.Cultivation.CFestival)(other)).Text.Length != 0)
				{
					goto __obf_state_1026_1;
				}
				goto IL_0024;
			__obf_state_1026_2:
				((Cfg.Cultivation.CFestival)(this)).ID = (((Cfg.Cultivation.CFestival)(other)).ID);
				goto IL_007d;
			__obf_state_1026_default:
				if (((Cfg.Cultivation.CFestival)(other)).ID != 0)
				{
					goto __obf_state_1026_2;
				}
				goto IL_007d;
			__obf_state_1026_1:
				((Cfg.Cultivation.CFestival)(this)).Text = (string)(((Cfg.Cultivation.CFestival)(other)).Text);
				goto IL_0024;
			__obf_state_1026_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1026_0;
			IL_007d:
				goto __obf_state_1026_3;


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
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((Cfg.Cultivation.CFestival)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)18) ? 4 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						((Cfg.Cultivation.CFestival)(this)).Text = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}

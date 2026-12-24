namespace Cfg.Actbless
{
	public sealed class BlessCfg : IMessage<BlessCfg>, IMessage, IEquatable<BlessCfg>, IDeepCloneable<BlessCfg>, IBufferMessage
	{
		private static readonly MessageParser<BlessCfg> _parser = new MessageParser<BlessCfg>(() => new BlessCfg());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private long iD_;

		public const int TextFieldNumber = 2;

		private string text_ = "";

		public const int NumFieldNumber = 3;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<BlessCfg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => BlessCfg.Descriptor;

		[DebuggerNonUserCode]
		public long ID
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
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BlessCfg()
		{
		}

		[DebuggerNonUserCode]
		public BlessCfg(BlessCfg other)
			: this()
		{
			iD_ = other.iD_;
			text_ = other.text_;
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BlessCfg Clone()
		{
			return new BlessCfg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((BlessCfg)(this)).Equals((BlessCfg)(other as BlessCfg));
		}

		[DebuggerNonUserCode]
		public bool Equals(BlessCfg other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 4:
					num = ((((BlessCfg)(this)).ID != ((BlessCfg)(other)).ID) ? 7 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((BlessCfg)(this)).Num == ((BlessCfg)(other)).Num) ? 8 : 9);
					break;
				case 5:
					num = ((other == this) ? 1 : 4);
					break;
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = ((!(((BlessCfg)(this)).Text != ((BlessCfg)(other)).Text)) ? 0 : 2);
					break;
				case 8:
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
				case 4:
					num2 ^= ((BlessCfg)(this)).Text.GetHashCode();
					goto IL_010f;
				case 0:
					num2 ^= ((BlessCfg)(this)).ID.GetHashCode();
					goto IL_00ee;
				case 7:
					if (((BlessCfg)(this)).Text.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_010f;
				case 5:
					num2 = ExprUtility.Xor((num2), (((BlessCfg)(this)).Num.GetHashCode()));
					goto IL_00f9;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((BlessCfg)(this)).ID != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_00ee;
				case 6:
					if (((BlessCfg)(this)).Num != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00f9;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00ee:
					num = 7;
					continue;
					IL_00f9:
					num = 2;
					continue;
					IL_010f:
					num = 6;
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
						goto __obf_state_1461_default;
			__obf_state_1461_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((BlessCfg)(this)).Text));
				goto IL_0059;
			__obf_state_1461_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((BlessCfg)(this)).ID));
				goto IL_0101;
			__obf_state_1461_2:
				if (((BlessCfg)(this)).Num != 0)
				{
					goto __obf_state_1461_6;
				}
				goto IL_0089;
			__obf_state_1461_default:
				if (((BlessCfg)(this)).ID != 0L)
				{
					goto __obf_state_1461_5;
				}
				goto IL_0101;
			__obf_state_1461_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BlessCfg)(this)).Num));
				goto IL_0089;
			__obf_state_1461_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1461_3;
				}
				return;
			__obf_state_1461_7:
				if (((BlessCfg)(this)).Text.Length != 0)
				{
					goto __obf_state_1461_1;
				}
				goto IL_0059;
			__obf_state_1461_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0101:
				goto __obf_state_1461_7;
			IL_0059:
				goto __obf_state_1461_2;
			IL_0089:
				goto __obf_state_1461_0;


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
				default:
					num2 = 0;
					if (((BlessCfg)(this)).ID != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 7:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (((BlessCfg)(this)).Text.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0079;
				case 1:
					if (((BlessCfg)(this)).Num != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0071;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((BlessCfg)(this)).Num))));
					goto IL_0071;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((BlessCfg)(this)).Text));
					goto IL_0079;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((BlessCfg)(this)).ID))))));
						goto IL_002e;
					}
					IL_002e:
					num = 3;
					continue;
					IL_0071:
					num = 7;
					continue;
					IL_0079:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BlessCfg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1462_default;
			__obf_state_1462_3:
				if (((BlessCfg)(other)).Text.Length != 0)
				{
					goto __obf_state_1462_2;
				}
				goto IL_002f;
			__obf_state_1462_6:
				if (((BlessCfg)(other)).Num != 0)
				{
					goto __obf_state_1462_4;
				}
				goto IL_008d;
			__obf_state_1462_5:
				((BlessCfg)(this)).ID = (((BlessCfg)(other)).ID);
				goto IL_006d;
			__obf_state_1462_2:
				((BlessCfg)(this)).Text = (string)(((BlessCfg)(other)).Text);
				goto IL_002f;
			__obf_state_1462_default:
				if (((BlessCfg)(other)).ID != 0L)
				{
					goto __obf_state_1462_5;
				}
				goto IL_006d;
			__obf_state_1462_4:
				((BlessCfg)(this)).Num = (((BlessCfg)(other)).Num);
				goto IL_008d;
			__obf_state_1462_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006d:
				goto __obf_state_1462_3;
			IL_002f:
				goto __obf_state_1462_6;
			IL_008d:
				goto __obf_state_1462_1;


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
						num = ((num2 == (uint)8) ? 0 : 5);
						continue;
					case 1:
						((BlessCfg)(this)).Text = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						num = ((num2 != (uint)18) ? 7 : 1);
						continue;
					case 7:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 4 : 6);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((BlessCfg)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						((BlessCfg)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

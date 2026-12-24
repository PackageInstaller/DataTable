namespace Cfg.Item
{
	public sealed class CItemFuncConf : IMessage<CItemFuncConf>, IMessage, IEquatable<CItemFuncConf>, IDeepCloneable<CItemFuncConf>, IBufferMessage
	{
		private static readonly MessageParser<CItemFuncConf> _parser = new MessageParser<CItemFuncConf>(() => new CItemFuncConf());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int FuncTypeFieldNumber = 2;

		private EFuncType funcType_;

		public const int ReuseAbleFieldNumber = 3;

		private int reuseAble_;

		public const int FuncConsumeItemFieldNumber = 4;

		private static readonly FieldCodec<FuncConsumeItem> _repeated_funcConsumeItem_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<Cfg.Item.FuncConsumeItem>)(Cfg.Item.FuncConsumeItem.Parser));

		private readonly RepeatedField<FuncConsumeItem> funcConsumeItem_ = new RepeatedField<FuncConsumeItem>();

		public const int IntParamListFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_intParamList_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> intParamList_ = new RepeatedField<int>();

		public const int StringParamListFieldNumber = 6;

		private static readonly FieldCodec<string> _repeated_stringParamList_codec = FieldCodec.ForString(((uint)ExprUtility.Multiply((204414885), (71198922))));

		private readonly RepeatedField<string> stringParamList_ = new RepeatedField<string>();

		[DebuggerNonUserCode]
		public static MessageParser<CItemFuncConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgItemReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Item.CItemFuncConf.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EFuncType FuncType
		{
			get
			{
				return funcType_;
			}
			set
			{
				funcType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ReuseAble
		{
			get
			{
				return reuseAble_;
			}
			set
			{
				reuseAble_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<FuncConsumeItem> FuncConsumeItem => funcConsumeItem_;

		[DebuggerNonUserCode]
		public RepeatedField<int> IntParamList => intParamList_;

		[DebuggerNonUserCode]
		public RepeatedField<string> StringParamList => stringParamList_;

		[DebuggerNonUserCode]
		public CItemFuncConf()
		{
		}

		[DebuggerNonUserCode]
		public CItemFuncConf(CItemFuncConf other)
			: this()
		{
			id_ = other.id_;
			funcType_ = other.funcType_;
			reuseAble_ = other.reuseAble_;
			funcConsumeItem_ = ((RepeatedField<Cfg.Item.FuncConsumeItem>)(other.funcConsumeItem_)).Clone();
			intParamList_ = ((RepeatedField<int>)(other.intParamList_)).Clone();
			stringParamList_ = ((RepeatedField<string>)(other.stringParamList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CItemFuncConf Clone()
		{
			return new CItemFuncConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Item.CItemFuncConf)(this)).Equals((Cfg.Item.CItemFuncConf)(other as CItemFuncConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CItemFuncConf other)
		{
			int num = ((other != null) ? 13 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((other == this) ? 0 : 3);
					break;
				case 8:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Item.CItemFuncConf)(this)).Id != ((Cfg.Item.CItemFuncConf)(other)).Id) ? 9 : 11);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = (((RepeatedField<string>)(stringParamList_)).Equals((RepeatedField<string>)(other.stringParamList_)) ? 4 : 8);
					break;
				case 0:
					return (byte)(1) != 0;
				case 14:
					num = ((((Cfg.Item.CItemFuncConf)(this)).ReuseAble == ((Cfg.Item.CItemFuncConf)(other)).ReuseAble) ? 10 : 15);
					break;
				case 12:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 10:
					num = (((RepeatedField<Cfg.Item.FuncConsumeItem>)(funcConsumeItem_)).Equals((RepeatedField<Cfg.Item.FuncConsumeItem>)(other.funcConsumeItem_)) ? 5 : 7);
					break;
				case 11:
					num = ((((Cfg.Item.CItemFuncConf)(this)).FuncType != ((Cfg.Item.CItemFuncConf)(other)).FuncType) ? 12 : 14);
					break;
				case 5:
					num = ((!((RepeatedField<int>)(intParamList_)).Equals((RepeatedField<int>)(other.intParamList_))) ? 2 : 6);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((Cfg.Item.CItemFuncConf)(this)).FuncType.GetHashCode();
					goto IL_005f;
				case 4:
					num2 ^= funcConsumeItem_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (intParamList_.GetHashCode()));
					num2 ^= stringParamList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					num2 ^= ((Cfg.Item.CItemFuncConf)(this)).Id.GetHashCode();
					goto IL_00bf;
				default:
					num2 = 1;
					if (((Cfg.Item.CItemFuncConf)(this)).Id != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00bf;
				case 0:
					if (((Cfg.Item.CItemFuncConf)(this)).FuncType != EFuncType.None)
					{
						num = 1;
						continue;
					}
					goto IL_005f;
				case 7:
					num2 ^= ((Cfg.Item.CItemFuncConf)(this)).ReuseAble.GetHashCode();
					goto IL_0057;
				case 3:
					if (((Cfg.Item.CItemFuncConf)(this)).ReuseAble != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0057;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0057:
					num = 4;
					continue;
					IL_005f:
					num = 3;
					continue;
					IL_00bf:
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
						goto __obf_state_796_default;
			__obf_state_796_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_796_2:
				if (((Cfg.Item.CItemFuncConf)(this)).FuncType != EFuncType.None)
				{
					goto __obf_state_796_6;
				}
				goto IL_0036;
			__obf_state_796_5:
				if (((Cfg.Item.CItemFuncConf)(this)).ReuseAble != 0)
				{
					goto __obf_state_796_7;
				}
				goto IL_0102;
			__obf_state_796_default:
				if (((Cfg.Item.CItemFuncConf)(this)).Id != 0)
				{
					goto __obf_state_796_3;
				}
				goto IL_002e;
			__obf_state_796_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemFuncConf)(this)).ReuseAble));
				goto IL_0102;
			__obf_state_796_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Item.CItemFuncConf)(this)).FuncType));
				goto IL_0036;
			__obf_state_796_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemFuncConf)(this)).Id));
				goto IL_002e;
			__obf_state_796_1:
				{
					((RepeatedField<Cfg.Item.FuncConsumeItem>)(funcConsumeItem_)).WriteTo(ref output, (FieldCodec<Cfg.Item.FuncConsumeItem>)(_repeated_funcConsumeItem_codec));
					((RepeatedField<int>)(intParamList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_intParamList_codec));
					((RepeatedField<string>)(stringParamList_)).WriteTo(ref output, (FieldCodec<string>)(_repeated_stringParamList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_796_0;
					}
					return;
				}
			IL_002e:
				goto __obf_state_796_2;
			IL_0036:
				goto __obf_state_796_5;
			IL_0102:
				goto __obf_state_796_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemFuncConf)(this)).ReuseAble));
					goto IL_0060;
				case 6:
					num2 += ((RepeatedField<Cfg.Item.FuncConsumeItem>)(funcConsumeItem_)).CalculateSize((FieldCodec<Cfg.Item.FuncConsumeItem>)(_repeated_funcConsumeItem_codec));
					num2 += ((RepeatedField<int>)(intParamList_)).CalculateSize((FieldCodec<int>)(_repeated_intParamList_codec));
					num2 += ((RepeatedField<string>)(stringParamList_)).CalculateSize((FieldCodec<string>)(_repeated_stringParamList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Item.CItemFuncConf)(this)).FuncType != EFuncType.None)
					{
						num = 1;
						continue;
					}
					goto IL_01cd;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Item.CItemFuncConf)(this)).Id != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0130;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					if (((Cfg.Item.CItemFuncConf)(this)).ReuseAble != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0060;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemFuncConf)(this)).Id))))));
					goto IL_0130;
				case 1:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Item.CItemFuncConf)(this)).FuncType));
						goto IL_01cd;
					}
					IL_0060:
					num = 6;
					continue;
					IL_0130:
					num = 0;
					continue;
					IL_01cd:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CItemFuncConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_797_default;
			__obf_state_797_3:
				((Cfg.Item.CItemFuncConf)(this)).Id = (((Cfg.Item.CItemFuncConf)(other)).Id);
				goto IL_005b;
			__obf_state_797_5:
				if (((Cfg.Item.CItemFuncConf)(other)).FuncType != EFuncType.None)
				{
					goto __obf_state_797_0;
				}
				goto IL_00a9;
			__obf_state_797_6:
				if (((Cfg.Item.CItemFuncConf)(other)).ReuseAble != 0)
				{
					goto __obf_state_797_4;
				}
				goto IL_00d7;
			__obf_state_797_default:
				if (((Cfg.Item.CItemFuncConf)(other)).Id != 0)
				{
					goto __obf_state_797_3;
				}
				goto IL_005b;
			__obf_state_797_4:
				((Cfg.Item.CItemFuncConf)(this)).ReuseAble = (((Cfg.Item.CItemFuncConf)(other)).ReuseAble);
				goto IL_00d7;
			__obf_state_797_0:
				((Cfg.Item.CItemFuncConf)(this)).FuncType = (Cfg.Item.EFuncType)((int)((Cfg.Item.CItemFuncConf)(other)).FuncType);
				goto IL_00a9;
			__obf_state_797_2:
				{
					((RepeatedField<Cfg.Item.FuncConsumeItem>)(funcConsumeItem_)).Add((IEnumerable<Cfg.Item.FuncConsumeItem>)(other.funcConsumeItem_));
					((RepeatedField<int>)(intParamList_)).Add((IEnumerable<int>)(other.intParamList_));
					((RepeatedField<string>)(stringParamList_)).Add((IEnumerable<string>)(other.stringParamList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a9:
				goto __obf_state_797_6;
			IL_00d7:
				goto __obf_state_797_2;
			IL_005b:
				goto __obf_state_797_5;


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
				int num = 16;
				while (true)
				{
					switch (num)
					{
					case 6:
						((RepeatedField<string>)(stringParamList_)).AddEntriesFrom(ref input, (FieldCodec<string>)(_repeated_stringParamList_codec));
						break;
					case 2:
						if (num2 != (uint)(50))
						{
							goto IL_00e4;
						}
						num = 6;
						continue;
					case 16:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 14;
						continue;
					case 1:
						((Cfg.Item.CItemFuncConf)(this)).FuncType = (Cfg.Item.EFuncType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						if (num2 != (uint)(42))
						{
							num = 2;
							continue;
						}
						goto IL_0134;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 13:
						((Cfg.Item.CItemFuncConf)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((RepeatedField<Cfg.Item.FuncConsumeItem>)(funcConsumeItem_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Item.FuncConsumeItem>)(_repeated_funcConsumeItem_codec));
						break;
					case 15:
						num = ((num2 != (uint)16) ? 8 : 1);
						continue;
					case 9:
						num = ((num2 == (uint)34) ? 10 : 4);
						continue;
					case 8:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_00e4;
						}
						num = 7;
						continue;
					case 4:
						if (num2 != (uint)(40))
						{
							goto IL_00e4;
						}
						goto IL_0134;
					case 7:
						((Cfg.Item.CItemFuncConf)(this)).ReuseAble = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((RepeatedField<int>)(intParamList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_intParamList_codec));
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 5 : 12);
						continue;
					case 12:
						num = ((num2 > (uint)(40)) ? 3 : 9);
						continue;
					case 5:
						{
							num = ((num2 != (uint)8) ? 15 : 13);
							continue;
						}
						IL_00e4:
						num = 11;
						continue;
						IL_0134:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}

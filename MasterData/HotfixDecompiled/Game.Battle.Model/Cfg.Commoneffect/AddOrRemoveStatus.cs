namespace Cfg.Commoneffect
{
	public sealed class AddOrRemoveStatus : IMessage<AddOrRemoveStatus>, IMessage, IEquatable<AddOrRemoveStatus>, IDeepCloneable<AddOrRemoveStatus>, IBufferMessage
	{
		private static readonly MessageParser<AddOrRemoveStatus> _parser = new MessageParser<AddOrRemoveStatus>(() => new AddOrRemoveStatus());

		private UnknownFieldSet _unknownFields;

		public const int AddOrRemoveTypeFieldNumber = 1;

		private int addOrRemoveType_;

		public const int AddTypeFieldNumber = 2;

		private int addType_;

		public const int AddTypeParamFieldNumber = 3;

		private int addTypeParam_;

		public const int NumFieldNumber = 4;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<AddOrRemoveStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[21];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.AddOrRemoveStatus.Descriptor;

		[DebuggerNonUserCode]
		public int AddOrRemoveType
		{
			get
			{
				return addOrRemoveType_;
			}
			set
			{
				addOrRemoveType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AddType
		{
			get
			{
				return addType_;
			}
			set
			{
				addType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AddTypeParam
		{
			get
			{
				return addTypeParam_;
			}
			set
			{
				addTypeParam_ = value;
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
		public AddOrRemoveStatus()
		{
		}

		[DebuggerNonUserCode]
		public AddOrRemoveStatus(AddOrRemoveStatus other)
			: this()
		{
			addOrRemoveType_ = other.addOrRemoveType_;
			addType_ = other.addType_;
			addTypeParam_ = other.addTypeParam_;
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AddOrRemoveStatus Clone()
		{
			return new AddOrRemoveStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.AddOrRemoveStatus)(this)).Equals((Cfg.Commoneffect.AddOrRemoveStatus)(other as AddOrRemoveStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(AddOrRemoveStatus other)
		{
			int num = ((other == null) ? 9 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddOrRemoveType != ((Cfg.Commoneffect.AddOrRemoveStatus)(other)).AddOrRemoveType) ? 0 : 7);
					break;
				case 8:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddType == ((Cfg.Commoneffect.AddOrRemoveStatus)(other)).AddType) ? 5 : 8);
					break;
				case 6:
					num = ((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).Num != ((Cfg.Commoneffect.AddOrRemoveStatus)(other)).Num) ? 3 : 2);
					break;
				case 5:
					num = ((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddTypeParam != ((Cfg.Commoneffect.AddOrRemoveStatus)(other)).AddTypeParam) ? 11 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 4 : 10);
					break;
				case 10:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 2:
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
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddOrRemoveType.GetHashCode()));
					goto IL_009d;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddOrRemoveType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009d;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					num2 ^= ((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddTypeParam.GetHashCode();
					goto IL_007a;
				case 6:
					num2 ^= ((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddType.GetHashCode();
					goto IL_0132;
				case 1:
					num2 ^= ((Cfg.Commoneffect.AddOrRemoveStatus)(this)).Num.GetHashCode();
					goto IL_0036;
				case 0:
					if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddTypeParam != 0)
					{
						num = 8;
						continue;
					}
					goto IL_007a;
				case 7:
					if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0132;
				case 9:
					{
						if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).Num != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0036;
					}
					IL_009d:
					num = 7;
					continue;
					IL_0036:
					num = 4;
					continue;
					IL_0132:
					num = 0;
					continue;
					IL_007a:
					num = 9;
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
						goto __obf_state_1083_default;
			__obf_state_1083_9:
				if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddTypeParam != 0)
				{
					goto __obf_state_1083_4;
				}
				goto IL_00b0;
			__obf_state_1083_default:
				if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddOrRemoveType != 0)
				{
					goto __obf_state_1083_0;
				}
				goto IL_00c8;
			__obf_state_1083_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddOrRemoveType));
				goto IL_00c8;
			__obf_state_1083_7:
				if (_unknownFields != null)
				{
					goto __obf_state_1083_3;
				}
				return;
			__obf_state_1083_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddTypeParam));
				goto IL_00b0;
			__obf_state_1083_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).Num));
				goto IL_018c;
			__obf_state_1083_8:
				if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddType != 0)
				{
					goto __obf_state_1083_5;
				}
				goto IL_0146;
			__obf_state_1083_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddType));
				goto IL_0146;
			__obf_state_1083_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1083_2:
				{
					if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).Num != 0)
					{
						goto __obf_state_1083_1;
					}
					goto IL_018c;
				}
			IL_00b0:
				goto __obf_state_1083_2;
			IL_00c8:
				goto __obf_state_1083_8;
			IL_0146:
				goto __obf_state_1083_9;
			IL_018c:
				goto __obf_state_1083_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01c6;
				case 9:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddType))))));
					goto IL_01c6;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddOrRemoveType))));
					goto IL_004e;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).Num))))));
					goto IL_00b5;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddTypeParam));
					goto IL_01e3;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddOrRemoveType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004e;
				case 6:
					if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddTypeParam != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01e3;
				case 7:
					{
						if (((Cfg.Commoneffect.AddOrRemoveStatus)(this)).Num != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00b5;
					}
					IL_01c6:
					num = 6;
					continue;
					IL_01e3:
					num = 7;
					continue;
					IL_00b5:
					num = 9;
					continue;
					IL_004e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AddOrRemoveStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1084_default;
			__obf_state_1084_0:
				if (((Cfg.Commoneffect.AddOrRemoveStatus)(other)).AddTypeParam != 0)
				{
					goto __obf_state_1084_6;
				}
				goto IL_0076;
			__obf_state_1084_default:
				if (((Cfg.Commoneffect.AddOrRemoveStatus)(other)).AddOrRemoveType != 0)
				{
					goto __obf_state_1084_2;
				}
				goto IL_0037;
			__obf_state_1084_1:
				if (((Cfg.Commoneffect.AddOrRemoveStatus)(other)).Num != 0)
				{
					goto __obf_state_1084_5;
				}
				goto IL_006e;
			__obf_state_1084_2:
				((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddOrRemoveType = (((Cfg.Commoneffect.AddOrRemoveStatus)(other)).AddOrRemoveType);
				goto IL_0037;
			__obf_state_1084_6:
				((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddTypeParam = (((Cfg.Commoneffect.AddOrRemoveStatus)(other)).AddTypeParam);
				goto IL_0076;
			__obf_state_1084_8:
				if (((Cfg.Commoneffect.AddOrRemoveStatus)(other)).AddType != 0)
				{
					goto __obf_state_1084_3;
				}
				goto IL_00c0;
			__obf_state_1084_3:
				((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddType = (((Cfg.Commoneffect.AddOrRemoveStatus)(other)).AddType);
				goto IL_00c0;
			__obf_state_1084_5:
				((Cfg.Commoneffect.AddOrRemoveStatus)(this)).Num = (((Cfg.Commoneffect.AddOrRemoveStatus)(other)).Num);
				goto IL_006e;
			__obf_state_1084_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0037:
				goto __obf_state_1084_8;
			IL_00c0:
				goto __obf_state_1084_0;
			IL_006e:
				goto __obf_state_1084_7;
			IL_0076:
				goto __obf_state_1084_1;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 3:
						((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddOrRemoveType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						num = ((num2 != (uint)(24)) ? 8 : 4);
						continue;
					case 8:
						if (num2 == (uint)32)
						{
							num = 0;
							continue;
						}
						goto IL_00b2;
					case 2:
						((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 1 : 7);
						continue;
					case 4:
						((Cfg.Commoneffect.AddOrRemoveStatus)(this)).AddTypeParam = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 == (uint)8) ? 3 : 10);
						continue;
					case 10:
						if (num2 == (uint)16)
						{
							num = 2;
							continue;
						}
						goto IL_00b2;
					case 0:
						{
							((Cfg.Commoneffect.AddOrRemoveStatus)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00b2:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}

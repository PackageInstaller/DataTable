namespace Cfg.Syscommon
{
	public sealed class CSystemUnlockConf : IMessage<CSystemUnlockConf>, IMessage, IEquatable<CSystemUnlockConf>, IDeepCloneable<CSystemUnlockConf>, IBufferMessage
	{
		private static readonly MessageParser<CSystemUnlockConf> _parser = new MessageParser<CSystemUnlockConf>(() => new CSystemUnlockConf());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private ESystemType type_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int RemarkFieldNumber = 3;

		private string remark_ = "";

		public const int TypeNameFieldNumber = 4;

		private string typeName_ = "";

		public const int TaskListFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_taskList_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> taskList_ = new RepeatedField<int>();

		public const int LockTextIDFieldNumber = 6;

		private int lockTextID_;

		public const int LockTextArgsFieldNumber = 7;

		private int lockTextArgs_;

		public const int DescTextIDFieldNumber = 8;

		private int descTextID_;

		public const int ShowTipsFieldNumber = 9;

		private string showTips_ = "";

		public const int RedDotFieldNumber = 10;

		private global::Cfg.Reddot.ERedDot redDot_;

		[DebuggerNonUserCode]
		public static MessageParser<CSystemUnlockConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSyscommonReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Syscommon.CSystemUnlockConf.Descriptor;

		[DebuggerNonUserCode]
		public ESystemType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Remark
		{
			get
			{
				return remark_;
			}
			set
			{
				remark_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TypeName
		{
			get
			{
				return typeName_;
			}
			set
			{
				typeName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> TaskList => taskList_;

		[DebuggerNonUserCode]
		public int LockTextID
		{
			get
			{
				return lockTextID_;
			}
			set
			{
				lockTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LockTextArgs
		{
			get
			{
				return lockTextArgs_;
			}
			set
			{
				lockTextArgs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DescTextID
		{
			get
			{
				return descTextID_;
			}
			set
			{
				descTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string ShowTips
		{
			get
			{
				return showTips_;
			}
			set
			{
				showTips_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Reddot.ERedDot RedDot
		{
			get
			{
				return redDot_;
			}
			set
			{
				redDot_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CSystemUnlockConf()
		{
		}

		[DebuggerNonUserCode]
		public CSystemUnlockConf(CSystemUnlockConf other)
			: this()
		{
			type_ = other.type_;
			name_ = other.name_;
			remark_ = other.remark_;
			typeName_ = other.typeName_;
			taskList_ = ((RepeatedField<int>)(other.taskList_)).Clone();
			lockTextID_ = other.lockTextID_;
			lockTextArgs_ = other.lockTextArgs_;
			descTextID_ = other.descTextID_;
			showTips_ = other.showTips_;
			redDot_ = other.redDot_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSystemUnlockConf Clone()
		{
			return new CSystemUnlockConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Syscommon.CSystemUnlockConf)(this)).Equals((Cfg.Syscommon.CSystemUnlockConf)(other as CSystemUnlockConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSystemUnlockConf other)
		{
			int num = ((other != null) ? 23 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(1) != 0;
				case 14:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Syscommon.CSystemUnlockConf)(this)).Name != ((Cfg.Syscommon.CSystemUnlockConf)(other)).Name) ? 9 : 6);
					break;
				case 15:
					num = ((!((RepeatedField<int>)(taskList_)).Equals((RepeatedField<int>)(other.taskList_))) ? 14 : 11);
					break;
				case 12:
					num = ((((Cfg.Syscommon.CSystemUnlockConf)(this)).DescTextID != ((Cfg.Syscommon.CSystemUnlockConf)(other)).DescTextID) ? 2 : 19);
					break;
				case 3:
					return (byte)(0) != 0;
				case 21:
					return (byte)(0) != 0;
				case 13:
					num = ((!(((Cfg.Syscommon.CSystemUnlockConf)(this)).TypeName != ((Cfg.Syscommon.CSystemUnlockConf)(other)).TypeName)) ? 15 : 8);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextArgs == ((Cfg.Syscommon.CSystemUnlockConf)(other)).LockTextArgs) ? 12 : 17);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					num = ((((Cfg.Syscommon.CSystemUnlockConf)(this)).ShowTips != ((Cfg.Syscommon.CSystemUnlockConf)(other)).ShowTips) ? 21 : 22);
					break;
				case 20:
					num = ((((Cfg.Syscommon.CSystemUnlockConf)(this)).Type != ((Cfg.Syscommon.CSystemUnlockConf)(other)).Type) ? 16 : 7);
					break;
				case 11:
					num = ((((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextID == ((Cfg.Syscommon.CSystemUnlockConf)(other)).LockTextID) ? 10 : 1);
					break;
				case 23:
					num = ((other == this) ? 18 : 20);
					break;
				case 22:
					num = ((((Cfg.Syscommon.CSystemUnlockConf)(this)).RedDot == ((Cfg.Syscommon.CSystemUnlockConf)(other)).RedDot) ? 0 : 3);
					break;
				case 6:
					num = ((((Cfg.Syscommon.CSystemUnlockConf)(this)).Remark != ((Cfg.Syscommon.CSystemUnlockConf)(other)).Remark) ? 4 : 13);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CSystemUnlockConf)(this)).ShowTips.GetHashCode()));
					goto IL_0151;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).Type != ESystemType.Unknown)
					{
						num = 4;
						continue;
					}
					goto IL_02be;
				case 13:
					num2 ^= ((Cfg.Syscommon.CSystemUnlockConf)(this)).DescTextID.GetHashCode();
					goto IL_0245;
				case 15:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).RedDot != global::Cfg.Reddot.ERedDot.None)
					{
						num = 10;
						continue;
					}
					goto IL_02ca;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CSystemUnlockConf)(this)).Name.GetHashCode()));
					goto IL_01f8;
				case 14:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 12:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).Remark.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0069;
				case 2:
					num2 ^= ((Cfg.Syscommon.CSystemUnlockConf)(this)).TypeName.GetHashCode();
					goto IL_0072;
				case 5:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextArgs != 0)
					{
						num = 8;
						continue;
					}
					goto IL_022d;
				case 0:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 7:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).DescTextID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0245;
				case 18:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01f8;
				case 17:
					num2 = ExprUtility.Xor((num2), (taskList_.GetHashCode()));
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextID != 0)
					{
						num = 19;
						continue;
					}
					goto IL_026b;
				case 16:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).ShowTips.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0151;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CSystemUnlockConf)(this)).Remark.GetHashCode()));
					goto IL_0069;
				case 11:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).TypeName.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0072;
				case 8:
					num2 ^= ((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextArgs.GetHashCode();
					goto IL_022d;
				case 19:
					num2 ^= ((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextID.GetHashCode();
					goto IL_026b;
				case 4:
					num2 ^= ((Cfg.Syscommon.CSystemUnlockConf)(this)).Type.GetHashCode();
					goto IL_02be;
				case 10:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CSystemUnlockConf)(this)).RedDot.GetHashCode()));
						goto IL_02ca;
					}
					IL_02ca:
					num = 0;
					continue;
					IL_026b:
					num = 5;
					continue;
					IL_0245:
					num = 16;
					continue;
					IL_0151:
					num = 15;
					continue;
					IL_022d:
					num = 7;
					continue;
					IL_0072:
					num = 17;
					continue;
					IL_02be:
					num = 18;
					continue;
					IL_0069:
					num = 11;
					continue;
					IL_01f8:
					num = 12;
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
						goto __obf_state_374_default;
			__obf_state_374_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Syscommon.CSystemUnlockConf)(this)).RedDot));
				goto IL_0257;
			__obf_state_374_18:
				if (((Cfg.Syscommon.CSystemUnlockConf)(this)).TypeName.Length != 0)
				{
					goto __obf_state_374_9;
				}
				goto IL_0371;
			__obf_state_374_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Syscommon.CSystemUnlockConf)(this)).TypeName));
				goto IL_0371;
			__obf_state_374_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((568831901), (568831959)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Syscommon.CSystemUnlockConf)(this)).ShowTips));
				goto IL_0154;
			__obf_state_374_3:
				if (((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextArgs != 0)
				{
					goto __obf_state_374_13;
				}
				goto IL_01bb;
			__obf_state_374_11:
				if (((Cfg.Syscommon.CSystemUnlockConf)(this)).DescTextID != 0)
				{
					goto __obf_state_374_19;
				}
				goto IL_013e;
			__obf_state_374_14:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_374_5:
				if (((Cfg.Syscommon.CSystemUnlockConf)(this)).RedDot != global::Cfg.Reddot.ERedDot.None)
				{
					goto __obf_state_374_7;
				}
				goto IL_0257;
			__obf_state_374_17:
				if (((Cfg.Syscommon.CSystemUnlockConf)(this)).Remark.Length != 0)
				{
					goto __obf_state_374_6;
				}
				goto IL_01f1;
			__obf_state_374_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Syscommon.CSystemUnlockConf)(this)).Name));
				goto IL_0113;
			__obf_state_374_12:
				if (((Cfg.Syscommon.CSystemUnlockConf)(this)).Name.Length != 0)
				{
					goto __obf_state_374_1;
				}
				goto IL_0113;
			__obf_state_374_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Syscommon.CSystemUnlockConf)(this)).Remark));
				goto IL_01f1;
			__obf_state_374_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextArgs));
				goto IL_01bb;
			__obf_state_374_10:
				((RepeatedField<int>)(taskList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_taskList_codec));
				if (((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextID != 0)
				{
					goto __obf_state_374_8;
				}
				goto IL_02c0;
			__obf_state_374_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Syscommon.CSystemUnlockConf)(this)).Type));
				goto IL_0207;
			__obf_state_374_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextID));
				goto IL_02c0;
			__obf_state_374_15:
				if (((Cfg.Syscommon.CSystemUnlockConf)(this)).ShowTips.Length != 0)
				{
					goto __obf_state_374_2;
				}
				goto IL_0154;
			__obf_state_374_16:
				if (_unknownFields != null)
				{
					goto __obf_state_374_14;
				}
				return;
			__obf_state_374_default:
				if (((Cfg.Syscommon.CSystemUnlockConf)(this)).Type != ESystemType.Unknown)
				{
					goto __obf_state_374_0;
				}
				goto IL_0207;
			__obf_state_374_19:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Syscommon.CSystemUnlockConf)(this)).DescTextID));
					goto IL_013e;
				}
			IL_01bb:
				goto __obf_state_374_11;
			IL_0207:
				goto __obf_state_374_12;
			IL_0154:
				goto __obf_state_374_5;
			IL_02c0:
				goto __obf_state_374_3;
			IL_0113:
				goto __obf_state_374_17;
			IL_01f1:
				goto __obf_state_374_18;
			IL_0257:
				goto __obf_state_374_16;
			IL_0371:
				goto __obf_state_374_10;
			IL_013e:
				goto __obf_state_374_15;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Syscommon.CSystemUnlockConf)(this)).TypeName))));
					goto IL_0081;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextArgs));
					goto IL_008c;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Syscommon.CSystemUnlockConf)(this)).ShowTips));
					goto IL_00f5;
				default:
					num2 = 0;
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).Type != ESystemType.Unknown)
					{
						num = 12;
						continue;
					}
					goto IL_01d5;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Syscommon.CSystemUnlockConf)(this)).DescTextID))));
					goto IL_012f;
				case 18:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).TypeName.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0081;
				case 11:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Syscommon.CSystemUnlockConf)(this)).Remark));
					goto IL_026a;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Syscommon.CSystemUnlockConf)(this)).Type))));
					goto IL_01d5;
				case 14:
					num2 += ((RepeatedField<int>)(taskList_)).CalculateSize((FieldCodec<int>)(_repeated_taskList_codec));
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0079;
				case 7:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).ShowTips.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00f5;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextID));
					goto IL_0079;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Syscommon.CSystemUnlockConf)(this)).RedDot))));
					goto IL_0337;
				case 17:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).Remark.Length != 0)
					{
						num = 19;
						continue;
					}
					goto IL_026a;
				case 16:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).DescTextID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_012f;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Syscommon.CSystemUnlockConf)(this)).Name))))));
					goto IL_02c3;
				case 15:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02c3;
				case 2:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).RedDot != global::Cfg.Reddot.ERedDot.None)
					{
						num = 3;
						continue;
					}
					goto IL_0337;
				case 8:
					if (((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextArgs != 0)
					{
						num = 13;
						continue;
					}
					goto IL_008c;
				case 9:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_012f:
					num = 7;
					continue;
					IL_0081:
					num = 14;
					continue;
					IL_02c3:
					num = 17;
					continue;
					IL_01d5:
					num = 15;
					continue;
					IL_0337:
					num = 11;
					continue;
					IL_00f5:
					num = 2;
					continue;
					IL_0079:
					num = 8;
					continue;
					IL_026a:
					num = 18;
					continue;
					IL_008c:
					num = 16;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSystemUnlockConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_375_default;
			__obf_state_375_8:
				if (((Cfg.Syscommon.CSystemUnlockConf)(other)).TypeName.Length != 0)
				{
					goto __obf_state_375_12;
				}
				goto IL_02ba;
			__obf_state_375_12:
				((Cfg.Syscommon.CSystemUnlockConf)(this)).TypeName = (string)(((Cfg.Syscommon.CSystemUnlockConf)(other)).TypeName);
				goto IL_02ba;
			__obf_state_375_10:
				if (((Cfg.Syscommon.CSystemUnlockConf)(other)).LockTextArgs != 0)
				{
					goto __obf_state_375_0;
				}
				goto IL_0206;
			__obf_state_375_9:
				((Cfg.Syscommon.CSystemUnlockConf)(this)).ShowTips = (string)(((Cfg.Syscommon.CSystemUnlockConf)(other)).ShowTips);
				goto IL_0260;
			__obf_state_375_13:
				if (((Cfg.Syscommon.CSystemUnlockConf)(other)).ShowTips.Length != 0)
				{
					goto __obf_state_375_9;
				}
				goto IL_0260;
			__obf_state_375_7:
				((Cfg.Syscommon.CSystemUnlockConf)(this)).RedDot = (Cfg.Reddot.ERedDot)((int)((Cfg.Syscommon.CSystemUnlockConf)(other)).RedDot);
				goto IL_0298;
			__obf_state_375_6:
				if (((Cfg.Syscommon.CSystemUnlockConf)(other)).DescTextID != 0)
				{
					goto __obf_state_375_4;
				}
				goto IL_006b;
			__obf_state_375_0:
				((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextArgs = (((Cfg.Syscommon.CSystemUnlockConf)(other)).LockTextArgs);
				goto IL_0206;
			__obf_state_375_1:
				if (((Cfg.Syscommon.CSystemUnlockConf)(other)).RedDot != global::Cfg.Reddot.ERedDot.None)
				{
					goto __obf_state_375_7;
				}
				goto IL_0298;
			__obf_state_375_15:
				((RepeatedField<int>)(taskList_)).Add((IEnumerable<int>)(other.taskList_));
				if (((Cfg.Syscommon.CSystemUnlockConf)(other)).LockTextID != 0)
				{
					goto __obf_state_375_18;
				}
				goto IL_0227;
			__obf_state_375_17:
				((Cfg.Syscommon.CSystemUnlockConf)(this)).Name = (string)(((Cfg.Syscommon.CSystemUnlockConf)(other)).Name);
				goto IL_0255;
			__obf_state_375_11:
				((Cfg.Syscommon.CSystemUnlockConf)(this)).Remark = (string)(((Cfg.Syscommon.CSystemUnlockConf)(other)).Remark);
				goto IL_024a;
			__obf_state_375_2:
				((Cfg.Syscommon.CSystemUnlockConf)(this)).Type = (Cfg.Syscommon.ESystemType)((int)((Cfg.Syscommon.CSystemUnlockConf)(other)).Type);
				goto IL_028d;
			__obf_state_375_18:
				((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextID = (((Cfg.Syscommon.CSystemUnlockConf)(other)).LockTextID);
				goto IL_0227;
			__obf_state_375_5:
				if (((Cfg.Syscommon.CSystemUnlockConf)(other)).Name.Length != 0)
				{
					goto __obf_state_375_17;
				}
				goto IL_0255;
			__obf_state_375_16:
				if (((Cfg.Syscommon.CSystemUnlockConf)(other)).Remark.Length != 0)
				{
					goto __obf_state_375_11;
				}
				goto IL_024a;
			__obf_state_375_4:
				((Cfg.Syscommon.CSystemUnlockConf)(this)).DescTextID = (((Cfg.Syscommon.CSystemUnlockConf)(other)).DescTextID);
				goto IL_006b;
			__obf_state_375_default:
				if (((Cfg.Syscommon.CSystemUnlockConf)(other)).Type != ESystemType.Unknown)
				{
					goto __obf_state_375_2;
				}
				goto IL_028d;
			__obf_state_375_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0260:
				goto __obf_state_375_1;
			IL_028d:
				goto __obf_state_375_5;
			IL_024a:
				goto __obf_state_375_8;
			IL_0255:
				goto __obf_state_375_16;
			IL_02ba:
				goto __obf_state_375_15;
			IL_0227:
				goto __obf_state_375_10;
			IL_0206:
				goto __obf_state_375_6;
			IL_006b:
				goto __obf_state_375_13;
			IL_0298:
				goto __obf_state_375_3;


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
					default:
						num = ((num2 > (uint)(40)) ? 0 : 8);
						continue;
					case 2:
						num = ((num2 != (uint)8) ? 16 : 24);
						continue;
					case 25:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						((Cfg.Syscommon.CSystemUnlockConf)(this)).TypeName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							num = 19;
							continue;
						}
						goto IL_02f1;
					case 16:
						if (num2 == (uint)18)
						{
							num = 14;
							continue;
						}
						goto IL_0172;
					case 8:
						num = ((num2 > (uint)18) ? 23 : 2);
						continue;
					case 23:
						num = ((num2 == (uint)(26)) ? 13 : 22);
						continue;
					case 18:
						((Cfg.Syscommon.CSystemUnlockConf)(this)).DescTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((Cfg.Syscommon.CSystemUnlockConf)(this)).Type = (Cfg.Syscommon.ESystemType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 20:
						num = ((num2 != (uint)(0x21E7AF9D ^ 568831959)) ? 9 : 21);
						continue;
					case 7:
						((Cfg.Syscommon.CSystemUnlockConf)(this)).RedDot = (Cfg.Reddot.ERedDot)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						if (num2 != (uint)(40))
						{
							goto IL_0172;
						}
						goto IL_02f1;
					case 21:
						((Cfg.Syscommon.CSystemUnlockConf)(this)).ShowTips = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 15:
						num = ((num2 == (uint)64) ? 18 : 20);
						continue;
					case 9:
						if (num2 == (uint)80)
						{
							num = 7;
							continue;
						}
						goto IL_0172;
					case 22:
						num = ((num2 != (uint)34) ? 5 : 10);
						continue;
					case 19:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 3 : 12);
						continue;
					case 0:
						num = ((num2 <= (uint)56) ? 4 : 15);
						continue;
					case 1:
						((Cfg.Syscommon.CSystemUnlockConf)(this)).LockTextArgs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((RepeatedField<int>)(taskList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_taskList_codec));
						break;
					case 12:
						if (num2 == (uint)56)
						{
							num = 1;
							continue;
						}
						goto IL_0172;
					case 13:
						((Cfg.Syscommon.CSystemUnlockConf)(this)).Remark = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 17;
							continue;
						}
						return;
					case 14:
						{
							((Cfg.Syscommon.CSystemUnlockConf)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
							break;
						}
						IL_02f1:
						num = 11;
						continue;
						IL_0172:
						num = 25;
						continue;
					}
					break;
				}
			}
		}
	}
}

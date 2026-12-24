namespace Cfg.Systemjump
{
	public sealed class CSystemJumpConf : IMessage<CSystemJumpConf>, IMessage, IEquatable<CSystemJumpConf>, IDeepCloneable<CSystemJumpConf>, IBufferMessage
	{
		private static readonly MessageParser<CSystemJumpConf> _parser = new MessageParser<CSystemJumpConf>(() => new CSystemJumpConf());

		private UnknownFieldSet _unknownFields;

		public const int JumpIdFieldNumber = 1;

		private int jumpId_;

		public const int NavigationSystemFieldNumber = 2;

		private global::Cfg.Syscommon.ESystemDomainType navigationSystem_;

		public const int NavigationPanelFieldNumber = 3;

		private string navigationPanel_ = "";

		public const int RequiredUnlockedSystemFieldNumber = 4;

		private global::Cfg.Syscommon.ESystemType requiredUnlockedSystem_;

		public const int Parameter1FieldNumber = 5;

		private string parameter1_ = "";

		public const int Parameter2FieldNumber = 6;

		private string parameter2_ = "";

		public const int Parameter3FieldNumber = 7;

		private string parameter3_ = "";

		public const int Parameter4FieldNumber = 8;

		private string parameter4_ = "";

		public const int Parameter5FieldNumber = 9;

		private string parameter5_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CSystemJumpConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSystemjumpReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Systemjump.CSystemJumpConf.Descriptor;

		[DebuggerNonUserCode]
		public int JumpId
		{
			get
			{
				return jumpId_;
			}
			set
			{
				jumpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Syscommon.ESystemDomainType NavigationSystem
		{
			get
			{
				return navigationSystem_;
			}
			set
			{
				navigationSystem_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string NavigationPanel
		{
			get
			{
				return navigationPanel_;
			}
			set
			{
				navigationPanel_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Syscommon.ESystemType RequiredUnlockedSystem
		{
			get
			{
				return requiredUnlockedSystem_;
			}
			set
			{
				requiredUnlockedSystem_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Parameter1
		{
			get
			{
				return parameter1_;
			}
			set
			{
				parameter1_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Parameter2
		{
			get
			{
				return parameter2_;
			}
			set
			{
				parameter2_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Parameter3
		{
			get
			{
				return parameter3_;
			}
			set
			{
				parameter3_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Parameter4
		{
			get
			{
				return parameter4_;
			}
			set
			{
				parameter4_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Parameter5
		{
			get
			{
				return parameter5_;
			}
			set
			{
				parameter5_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CSystemJumpConf()
		{
		}

		[DebuggerNonUserCode]
		public CSystemJumpConf(CSystemJumpConf other)
			: this()
		{
			jumpId_ = other.jumpId_;
			navigationSystem_ = other.navigationSystem_;
			navigationPanel_ = other.navigationPanel_;
			requiredUnlockedSystem_ = other.requiredUnlockedSystem_;
			parameter1_ = other.parameter1_;
			parameter2_ = other.parameter2_;
			parameter3_ = other.parameter3_;
			parameter4_ = other.parameter4_;
			parameter5_ = other.parameter5_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSystemJumpConf Clone()
		{
			return new CSystemJumpConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Systemjump.CSystemJumpConf)(this)).Equals((Cfg.Systemjump.CSystemJumpConf)(other as CSystemJumpConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSystemJumpConf other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 15:
					num = ((((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationSystem == ((Cfg.Systemjump.CSystemJumpConf)(other)).NavigationSystem) ? 4 : 17);
					break;
				case 12:
					num = ((((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter5 != ((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter5) ? 2 : 16);
					break;
				case 8:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter3 != ((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter3) ? 10 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = ((((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter2 != ((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter2) ? 13 : 11);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 9 : 20);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 19:
					num = ((((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter1 != ((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter1) ? 8 : 18);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 17:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Systemjump.CSystemJumpConf)(this)).RequiredUnlockedSystem == ((Cfg.Systemjump.CSystemJumpConf)(other)).RequiredUnlockedSystem) ? 19 : 1);
					break;
				case 13:
					return (byte)(0) != 0;
				case 21:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter4 != ((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter4) ? 21 : 12);
					break;
				case 20:
					num = ((((Cfg.Systemjump.CSystemJumpConf)(this)).JumpId == ((Cfg.Systemjump.CSystemJumpConf)(other)).JumpId) ? 15 : 7);
					break;
				case 14:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationPanel != ((Cfg.Systemjump.CSystemJumpConf)(other)).NavigationPanel) ? 14 : 0);
					break;
				case 16:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 19;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationPanel.GetHashCode()));
					goto IL_01ae;
				case 3:
					num2 ^= ((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter5.GetHashCode();
					goto IL_0205;
				case 16:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 14:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter1.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0356;
				case 12:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationSystem != global::Cfg.Syscommon.ESystemDomainType.Common)
					{
						num = 11;
						continue;
					}
					goto IL_0172;
				case 0:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter4.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0273;
				case 18:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter2.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0166;
				case 17:
					num2 ^= ((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter4.GetHashCode();
					goto IL_0273;
				case 9:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).RequiredUnlockedSystem != global::Cfg.Syscommon.ESystemType.Unknown)
					{
						num = 15;
						continue;
					}
					goto IL_00d6;
				case 15:
					num2 ^= ((Cfg.Systemjump.CSystemJumpConf)(this)).RequiredUnlockedSystem.GetHashCode();
					goto IL_00d6;
				case 1:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter5.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0205;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter1.GetHashCode()));
					goto IL_0356;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).JumpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_012e;
				case 8:
					num2 ^= ((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter3.GetHashCode();
					goto IL_01f9;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationSystem.GetHashCode()));
					goto IL_0172;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Systemjump.CSystemJumpConf)(this)).JumpId.GetHashCode()));
					goto IL_012e;
				case 5:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationPanel.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01ae;
				case 10:
					num2 ^= ((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter2.GetHashCode();
					goto IL_0166;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 13:
					{
						if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter3.Length != 0)
						{
							num = 8;
							continue;
						}
						goto IL_01f9;
					}
					IL_0172:
					num = 5;
					continue;
					IL_01f9:
					num = 0;
					continue;
					IL_012e:
					num = 12;
					continue;
					IL_0356:
					num = 18;
					continue;
					IL_00d6:
					num = 14;
					continue;
					IL_01ae:
					num = 9;
					continue;
					IL_0166:
					num = 13;
					continue;
					IL_0273:
					num = 1;
					continue;
					IL_0205:
					num = 16;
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
						goto __obf_state_365_default;
			__obf_state_365_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Systemjump.CSystemJumpConf)(this)).RequiredUnlockedSystem));
				goto IL_00c5;
			__obf_state_365_14:
				if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter4.Length != 0)
				{
					goto __obf_state_365_16;
				}
				goto IL_01fe;
			__obf_state_365_18:
				if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter5.Length != 0)
				{
					goto __obf_state_365_6;
				}
				goto IL_013f;
			__obf_state_365_9:
				if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter1.Length != 0)
				{
					goto __obf_state_365_2;
				}
				goto IL_021f;
			__obf_state_365_13:
				if (((Cfg.Systemjump.CSystemJumpConf)(this)).RequiredUnlockedSystem != global::Cfg.Syscommon.ESystemType.Unknown)
				{
					goto __obf_state_365_15;
				}
				goto IL_00c5;
			__obf_state_365_19:
				if (((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationPanel.Length != 0)
				{
					goto __obf_state_365_12;
				}
				goto IL_03c2;
			__obf_state_365_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_365_5:
				if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter2.Length != 0)
				{
					goto __obf_state_365_8;
				}
				goto IL_0380;
			__obf_state_365_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter4));
				goto IL_01fe;
			__obf_state_365_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter5));
				goto IL_013f;
			__obf_state_365_1:
				if (_unknownFields != null)
				{
					goto __obf_state_365_3;
				}
				return;
			__obf_state_365_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Systemjump.CSystemJumpConf)(this)).JumpId));
				goto IL_00a3;
			__obf_state_365_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationPanel));
				goto IL_03c2;
			__obf_state_365_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationSystem));
				goto IL_011a;
			__obf_state_365_10:
				if (((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationSystem != global::Cfg.Syscommon.ESystemDomainType.Common)
				{
					goto __obf_state_365_11;
				}
				goto IL_011a;
			__obf_state_365_7:
				if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter3.Length != 0)
				{
					goto __obf_state_365_4;
				}
				goto IL_01f3;
			__obf_state_365_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter1));
				goto IL_021f;
			__obf_state_365_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter3));
				goto IL_01f3;
			__obf_state_365_default:
				if (((Cfg.Systemjump.CSystemJumpConf)(this)).JumpId != 0)
				{
					goto __obf_state_365_17;
				}
				goto IL_00a3;
			__obf_state_365_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter2));
					goto IL_0380;
				}
			IL_01fe:
				goto __obf_state_365_18;
			IL_021f:
				goto __obf_state_365_5;
			IL_01f3:
				goto __obf_state_365_14;
			IL_011a:
				goto __obf_state_365_19;
			IL_00a3:
				goto __obf_state_365_10;
			IL_013f:
				goto __obf_state_365_1;
			IL_0380:
				goto __obf_state_365_7;
			IL_03c2:
				goto __obf_state_365_13;
			IL_00c5:
				goto __obf_state_365_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationSystem))));
					goto IL_0424;
				case 17:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter3))));
					goto IL_0419;
				case 13:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 9:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).RequiredUnlockedSystem != global::Cfg.Syscommon.ESystemType.Unknown)
					{
						num = 11;
						continue;
					}
					goto IL_01c4;
				case 8:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationSystem != global::Cfg.Syscommon.ESystemDomainType.Common)
					{
						num = 1;
						continue;
					}
					goto IL_0424;
				case 19:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter3.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0419;
				case 10:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Systemjump.CSystemJumpConf)(this)).RequiredUnlockedSystem));
					goto IL_01c4;
				case 0:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter2.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0174;
				case 16:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter4.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01b9;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationPanel))));
					goto IL_01da;
				case 4:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter5.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_01e5;
				case 18:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter5))));
					goto IL_01e5;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Systemjump.CSystemJumpConf)(this)).JumpId))));
					goto IL_017f;
				case 14:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter4))));
					goto IL_01b9;
				case 6:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationPanel.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01da;
				case 2:
					if (((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter1.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009c;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter2))))));
					goto IL_0174;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter1));
					goto IL_009c;
				default:
					{
						num2 = 0;
						if (((Cfg.Systemjump.CSystemJumpConf)(this)).JumpId != 0)
						{
							num = 7;
							continue;
						}
						goto IL_017f;
					}
					IL_009c:
					num = 0;
					continue;
					IL_017f:
					num = 8;
					continue;
					IL_0424:
					num = 6;
					continue;
					IL_01e5:
					num = 10;
					continue;
					IL_01da:
					num = 9;
					continue;
					IL_01c4:
					num = 2;
					continue;
					IL_01b9:
					num = 4;
					continue;
					IL_0174:
					num = 19;
					continue;
					IL_0419:
					num = 16;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSystemJumpConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_366_default;
			__obf_state_366_16:
				((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationPanel = (string)(((Cfg.Systemjump.CSystemJumpConf)(other)).NavigationPanel);
				goto IL_0226;
			__obf_state_366_0:
				((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter3 = (string)(((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter3);
				goto IL_0129;
			__obf_state_366_18:
				((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationSystem = (Cfg.Syscommon.ESystemDomainType)((int)((Cfg.Systemjump.CSystemJumpConf)(other)).NavigationSystem);
				goto IL_00ed;
			__obf_state_366_13:
				if (((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter5.Length != 0)
				{
					goto __obf_state_366_12;
				}
				goto IL_00e2;
			__obf_state_366_10:
				if (((Cfg.Systemjump.CSystemJumpConf)(other)).NavigationSystem != global::Cfg.Syscommon.ESystemDomainType.Common)
				{
					goto __obf_state_366_18;
				}
				goto IL_00ed;
			__obf_state_366_2:
				if (((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter3.Length != 0)
				{
					goto __obf_state_366_0;
				}
				goto IL_0129;
			__obf_state_366_15:
				((Cfg.Systemjump.CSystemJumpConf)(this)).RequiredUnlockedSystem = (Cfg.Syscommon.ESystemType)((int)((Cfg.Systemjump.CSystemJumpConf)(other)).RequiredUnlockedSystem);
				goto IL_0231;
			__obf_state_366_default:
				if (((Cfg.Systemjump.CSystemJumpConf)(other)).JumpId != 0)
				{
					goto __obf_state_366_1;
				}
				goto IL_02db;
			__obf_state_366_14:
				if (((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter4.Length != 0)
				{
					goto __obf_state_366_4;
				}
				goto IL_0253;
			__obf_state_366_4:
				((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter4 = (string)(((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter4);
				goto IL_0253;
			__obf_state_366_12:
				((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter5 = (string)(((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter5);
				goto IL_00e2;
			__obf_state_366_5:
				((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter1 = (string)(((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter1);
				goto IL_0134;
			__obf_state_366_11:
				if (((Cfg.Systemjump.CSystemJumpConf)(other)).RequiredUnlockedSystem != global::Cfg.Syscommon.ESystemType.Unknown)
				{
					goto __obf_state_366_15;
				}
				goto IL_0231;
			__obf_state_366_1:
				((Cfg.Systemjump.CSystemJumpConf)(this)).JumpId = (((Cfg.Systemjump.CSystemJumpConf)(other)).JumpId);
				goto IL_02db;
			__obf_state_366_6:
				if (((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter2.Length != 0)
				{
					goto __obf_state_366_8;
				}
				goto IL_025e;
			__obf_state_366_7:
				if (((Cfg.Systemjump.CSystemJumpConf)(other)).NavigationPanel.Length != 0)
				{
					goto __obf_state_366_16;
				}
				goto IL_0226;
			__obf_state_366_8:
				((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter2 = (string)(((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter2);
				goto IL_025e;
			__obf_state_366_17:
				if (((Cfg.Systemjump.CSystemJumpConf)(other)).Parameter1.Length != 0)
				{
					goto __obf_state_366_5;
				}
				goto IL_0134;
			__obf_state_366_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0226:
				goto __obf_state_366_11;
			IL_00e2:
				goto __obf_state_366_9;
			IL_025e:
				goto __obf_state_366_2;
			IL_0134:
				goto __obf_state_366_6;
			IL_00ed:
				goto __obf_state_366_7;
			IL_0253:
				goto __obf_state_366_13;
			IL_02db:
				goto __obf_state_366_10;
			IL_0231:
				goto __obf_state_366_17;
			IL_0129:
				goto __obf_state_366_14;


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
				int num = 21;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num2 != (uint)(42)) ? 16 : 2);
						continue;
					case 3:
						((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter4 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 12:
						num = ((num2 <= (uint)(50)) ? 4 : 22);
						continue;
					case 7:
						((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter5 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 13:
						num = ((num2 != (uint)66) ? 15 : 3);
						continue;
					case 8:
						((Cfg.Systemjump.CSystemJumpConf)(this)).RequiredUnlockedSystem = (Cfg.Syscommon.ESystemType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter3 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationSystem = (Cfg.Syscommon.ESystemDomainType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 15:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_02e0;
						}
						num = 7;
						continue;
					case 20:
						num = ((num2 <= (uint)16) ? 9 : 11);
						continue;
					case 11:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 19 : 18);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 22:
						num = ((num2 == (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 10 : 13);
						continue;
					case 14:
						((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter2 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 <= (uint)32) ? 20 : 12);
						continue;
					case 16:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							goto IL_02e0;
						}
						num = 14;
						continue;
					case 17:
						((Cfg.Systemjump.CSystemJumpConf)(this)).JumpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_02e0;
						}
						num = 0;
						continue;
					case 2:
						((Cfg.Systemjump.CSystemJumpConf)(this)).Parameter1 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 19:
						((Cfg.Systemjump.CSystemJumpConf)(this)).NavigationPanel = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 21:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 18:
						if (num2 == (uint)32)
						{
							num = 8;
							continue;
						}
						goto IL_02e0;
					case 9:
						{
							num = ((num2 == (uint)8) ? 17 : 5);
							continue;
						}
						IL_02e0:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}

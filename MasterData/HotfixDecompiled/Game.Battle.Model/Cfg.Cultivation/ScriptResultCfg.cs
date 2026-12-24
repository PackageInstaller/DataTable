namespace Cfg.Cultivation
{
	public sealed class ScriptResultCfg : IMessage<ScriptResultCfg>, IMessage, IEquatable<ScriptResultCfg>, IDeepCloneable<ScriptResultCfg>, IBufferMessage
	{
		private static readonly MessageParser<ScriptResultCfg> _parser = new MessageParser<ScriptResultCfg>(() => new ScriptResultCfg());

		private UnknownFieldSet _unknownFields;

		public const int ScriptResultIDFieldNumber = 1;

		private int scriptResultID_;

		public const int ResultTypeFieldNumber = 2;

		private ScriptEndType resultType_;

		public const int PriorityFieldNumber = 3;

		private int priority_;

		public const int PassTypeFieldNumber = 4;

		private ScriptPassType passType_;

		public const int ResultConditionFieldNumber = 5;

		private global::Cfg.Logiccondition.ConditionBase resultCondition_;

		public const int LogicIDFieldNumber = 6;

		private int logicID_;

		public const int ItemIdFieldNumber = 7;

		private int itemId_;

		public const int IpIdFieldNumber = 8;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int TagDescFieldNumber = 9;

		private int tagDesc_;

		public const int ItemCountFieldNumber = 10;

		private int itemCount_;

		[DebuggerNonUserCode]
		public static MessageParser<ScriptResultCfg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[39];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.ScriptResultCfg.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptResultID
		{
			get
			{
				return scriptResultID_;
			}
			set
			{
				scriptResultID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScriptEndType ResultType
		{
			get
			{
				return resultType_;
			}
			set
			{
				resultType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScriptPassType PassType
		{
			get
			{
				return passType_;
			}
			set
			{
				passType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Logiccondition.ConditionBase ResultCondition
		{
			get
			{
				return resultCondition_;
			}
			set
			{
				resultCondition_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LogicID
		{
			get
			{
				return logicID_;
			}
			set
			{
				logicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemId
		{
			get
			{
				return itemId_;
			}
			set
			{
				itemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TagDesc
		{
			get
			{
				return tagDesc_;
			}
			set
			{
				tagDesc_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemCount
		{
			get
			{
				return itemCount_;
			}
			set
			{
				itemCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScriptResultCfg()
		{
		}

		[DebuggerNonUserCode]
		public ScriptResultCfg(ScriptResultCfg other)
		{
			int num = 1;
			ScriptResultCfg scriptResultCfg3 = default;
			ScriptResultCfg scriptResultCfg = default;
			object obj = default;
			while (true)
			{
				ScriptResultCfg scriptResultCfg2;
				object obj2;
				switch (num)
				{
				case 2:
					scriptResultCfg2 = scriptResultCfg3;
					obj2 = null;
					goto IL_0096;
				case 0:
					scriptResultCfg2 = scriptResultCfg3;
					obj2 = ((Cfg.Logiccondition.ConditionBase)(other.resultCondition_)).Clone();
					goto IL_0096;
				case 3:
					{
						scriptResultCfg.resultCondition_ = (global::Cfg.Logiccondition.ConditionBase)obj;
						logicID_ = other.logicID_;
						itemId_ = other.itemId_;
						ipId_ = other.ipId_;
						tagDesc_ = other.tagDesc_;
						itemCount_ = other.itemCount_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0096:
					obj = obj2;
					scriptResultCfg = scriptResultCfg2;
					num = 3;
					continue;
				}
				this..ctor();
				scriptResultID_ = other.scriptResultID_;
				resultType_ = other.resultType_;
				priority_ = other.priority_;
				passType_ = other.passType_;
				if (other.resultCondition_ == null)
				{
					scriptResultCfg3 = this;
					num = 2;
				}
				else
				{
					scriptResultCfg3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ScriptResultCfg Clone()
		{
			return new ScriptResultCfg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.ScriptResultCfg)(this)).Equals((Cfg.Cultivation.ScriptResultCfg)(other as ScriptResultCfg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScriptResultCfg other)
		{
			int num = ((other == null) ? 12 : 23);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((((Cfg.Cultivation.ScriptResultCfg)(this)).ItemCount == ((Cfg.Cultivation.ScriptResultCfg)(other)).ItemCount) ? 18 : 1);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Cultivation.ScriptResultCfg)(this)).ResultType == ((Cfg.Cultivation.ScriptResultCfg)(other)).ResultType) ? 20 : 0);
					break;
				case 22:
					num = ((((Cfg.Cultivation.ScriptResultCfg)(this)).ItemId == ((Cfg.Cultivation.ScriptResultCfg)(other)).ItemId) ? 2 : 15);
					break;
				case 6:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Cultivation.ScriptResultCfg)(this)).IpId != ((Cfg.Cultivation.ScriptResultCfg)(other)).IpId) ? 21 : 16);
					break;
				case 19:
					num = (object.Equals(((Cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition, ((Cfg.Cultivation.ScriptResultCfg)(other)).ResultCondition) ? 7 : 9);
					break;
				case 20:
					num = ((((Cfg.Cultivation.ScriptResultCfg)(this)).Priority == ((Cfg.Cultivation.ScriptResultCfg)(other)).Priority) ? 11 : 17);
					break;
				case 21:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Cultivation.ScriptResultCfg)(this)).PassType == ((Cfg.Cultivation.ScriptResultCfg)(other)).PassType) ? 19 : 4);
					break;
				case 23:
					num = ((other == this) ? 14 : 3);
					break;
				case 3:
					num = ((((Cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID != ((Cfg.Cultivation.ScriptResultCfg)(other)).ScriptResultID) ? 8 : 13);
					break;
				case 16:
					num = ((((Cfg.Cultivation.ScriptResultCfg)(this)).TagDesc == ((Cfg.Cultivation.ScriptResultCfg)(other)).TagDesc) ? 10 : 6);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Cultivation.ScriptResultCfg)(this)).LogicID != ((Cfg.Cultivation.ScriptResultCfg)(other)).LogicID) ? 5 : 22);
					break;
				case 0:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 18:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 16;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).PassType != ScriptPassType.None)
					{
						num = 1;
						continue;
					}
					goto IL_00e5;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.ScriptResultCfg)(this)).ItemCount.GetHashCode()));
					goto IL_0221;
				case 17:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).ItemId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0145;
				case 12:
					num2 ^= ((Cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition.GetHashCode();
					goto IL_0324;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_022d;
				case 5:
					num2 ^= ((Cfg.Cultivation.ScriptResultCfg)(this)).ItemId.GetHashCode();
					goto IL_0145;
				case 11:
					num2 ^= ((Cfg.Cultivation.ScriptResultCfg)(this)).IpId.GetHashCode();
					goto IL_01e2;
				case 14:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).TagDesc != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0239;
				case 18:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).Priority != 0)
					{
						num = 4;
						continue;
					}
					goto IL_028e;
				case 7:
					num2 ^= ((Cfg.Cultivation.ScriptResultCfg)(this)).TagDesc.GetHashCode();
					goto IL_0239;
				case 1:
					num2 ^= ((Cfg.Cultivation.ScriptResultCfg)(this)).PassType.GetHashCode();
					goto IL_00e5;
				case 20:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).ResultType != ScriptEndType.GoodEnd)
					{
						num = 19;
						continue;
					}
					goto IL_0151;
				case 21:
					if (resultCondition_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_0324;
				case 9:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 11;
						continue;
					}
					goto IL_01e2;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.ScriptResultCfg)(this)).Priority.GetHashCode()));
					goto IL_028e;
				case 3:
					num2 ^= ((Cfg.Cultivation.ScriptResultCfg)(this)).LogicID.GetHashCode();
					goto IL_00cd;
				case 6:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).LogicID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00cd;
				case 19:
					num2 ^= ((Cfg.Cultivation.ScriptResultCfg)(this)).ResultType.GetHashCode();
					goto IL_0151;
				case 15:
					num2 ^= ((Cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID.GetHashCode();
					goto IL_022d;
				case 10:
					{
						if (((Cfg.Cultivation.ScriptResultCfg)(this)).ItemCount != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0221;
					}
					IL_00cd:
					num = 17;
					continue;
					IL_0145:
					num = 9;
					continue;
					IL_0221:
					num = 13;
					continue;
					IL_0151:
					num = 18;
					continue;
					IL_028e:
					num = 8;
					continue;
					IL_0239:
					num = 10;
					continue;
					IL_01e2:
					num = 14;
					continue;
					IL_00e5:
					num = 21;
					continue;
					IL_022d:
					num = 20;
					continue;
					IL_0324:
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
						goto __obf_state_979_default;
			__obf_state_979_6:
				if (resultCondition_ != null)
				{
					goto __obf_state_979_20;
				}
				goto IL_016d;
			__obf_state_979_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptResultCfg)(this)).ItemId));
				goto IL_02f5;
			__obf_state_979_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.ScriptResultCfg)(this)).IpId));
				goto IL_0216;
			__obf_state_979_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptResultCfg)(this)).Priority));
				goto IL_0391;
			__obf_state_979_21:
				if (((Cfg.Cultivation.ScriptResultCfg)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_979_19;
				}
				goto IL_0216;
			__obf_state_979_default:
				if (((Cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID != 0)
				{
					goto __obf_state_979_15;
				}
				goto IL_02ea;
			__obf_state_979_10:
				if (((Cfg.Cultivation.ScriptResultCfg)(this)).TagDesc != 0)
				{
					goto __obf_state_979_2;
				}
				goto IL_035b;
			__obf_state_979_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition));
				goto IL_016d;
			__obf_state_979_12:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_979_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptResultCfg)(this)).LogicID));
				goto IL_02a3;
			__obf_state_979_5:
				if (((Cfg.Cultivation.ScriptResultCfg)(this)).ResultType != ScriptEndType.GoodEnd)
				{
					goto __obf_state_979_18;
				}
				goto IL_00f2;
			__obf_state_979_17:
				if (((Cfg.Cultivation.ScriptResultCfg)(this)).LogicID != 0)
				{
					goto __obf_state_979_8;
				}
				goto IL_02a3;
			__obf_state_979_9:
				if (((Cfg.Cultivation.ScriptResultCfg)(this)).PassType != ScriptPassType.None)
				{
					goto __obf_state_979_1;
				}
				goto IL_022c;
			__obf_state_979_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptResultCfg)(this)).ItemCount));
				goto IL_00bc;
			__obf_state_979_13:
				if (((Cfg.Cultivation.ScriptResultCfg)(this)).Priority != 0)
				{
					goto __obf_state_979_4;
				}
				goto IL_0391;
			__obf_state_979_14:
				if (_unknownFields != null)
				{
					goto __obf_state_979_12;
				}
				return;
			__obf_state_979_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID));
				goto IL_02ea;
			__obf_state_979_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScriptResultCfg)(this)).TagDesc));
				goto IL_035b;
			__obf_state_979_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.ScriptResultCfg)(this)).PassType));
				goto IL_022c;
			__obf_state_979_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.ScriptResultCfg)(this)).ResultType));
				goto IL_00f2;
			__obf_state_979_11:
				if (((Cfg.Cultivation.ScriptResultCfg)(this)).ItemId != 0)
				{
					goto __obf_state_979_16;
				}
				goto IL_02f5;
			__obf_state_979_0:
				{
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).ItemCount != 0)
					{
						goto __obf_state_979_3;
					}
					goto IL_00bc;
				}
			IL_016d:
				goto __obf_state_979_17;
			IL_0391:
				goto __obf_state_979_9;
			IL_00bc:
				goto __obf_state_979_14;
			IL_022c:
				goto __obf_state_979_6;
			IL_0216:
				goto __obf_state_979_10;
			IL_00f2:
				goto __obf_state_979_13;
			IL_02a3:
				goto __obf_state_979_11;
			IL_02f5:
				goto __obf_state_979_21;
			IL_035b:
				goto __obf_state_979_0;
			IL_02ea:
				goto __obf_state_979_5;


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
				case 16:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).ItemId != 0)
					{
						num = 15;
						continue;
					}
					goto IL_023a;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptResultCfg)(this)).ItemId));
					goto IL_023a;
				case 10:
					if (resultCondition_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_0174;
				case 3:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).PassType != ScriptPassType.None)
					{
						num = 1;
						continue;
					}
					goto IL_03e9;
				case 14:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition))));
					goto IL_0174;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.ScriptResultCfg)(this)).PassType));
					goto IL_03e9;
				case 13:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).Priority != 0)
					{
						num = 18;
						continue;
					}
					goto IL_018e;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID))))));
					goto IL_0091;
				case 9:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).ResultType != ScriptEndType.GoodEnd)
					{
						num = 19;
						continue;
					}
					goto IL_0351;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptResultCfg)(this)).TagDesc))))));
					goto IL_0424;
				case 7:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).TagDesc != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0424;
				case 0:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 12;
						continue;
					}
					goto IL_00e0;
				case 20:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptResultCfg)(this)).LogicID));
					goto IL_03de;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.ScriptResultCfg)(this)).IpId))));
					goto IL_00e0;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0091;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptResultCfg)(this)).ItemCount))));
					goto IL_0301;
				case 18:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScriptResultCfg)(this)).Priority))));
					goto IL_018e;
				case 19:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.ScriptResultCfg)(this)).ResultType))));
					goto IL_0351;
				case 4:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 11:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 17:
					if (((Cfg.Cultivation.ScriptResultCfg)(this)).LogicID != 0)
					{
						num = 20;
						continue;
					}
					goto IL_03de;
				case 21:
					{
						if (((Cfg.Cultivation.ScriptResultCfg)(this)).ItemCount != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0301;
					}
					IL_0301:
					num = 4;
					continue;
					IL_03e9:
					num = 10;
					continue;
					IL_03de:
					num = 16;
					continue;
					IL_00e0:
					num = 7;
					continue;
					IL_023a:
					num = 0;
					continue;
					IL_0424:
					num = 21;
					continue;
					IL_0174:
					num = 17;
					continue;
					IL_0351:
					num = 13;
					continue;
					IL_0091:
					num = 9;
					continue;
					IL_018e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScriptResultCfg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_980_default;
			__obf_state_980_17:
				((Cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition = (Cfg.Logiccondition.ConditionBase)(new global::Cfg.Logiccondition.ConditionBase());
				goto IL_01d1;
			__obf_state_980_11:
				if (((Cfg.Cultivation.ScriptResultCfg)(other)).LogicID != 0)
				{
					goto __obf_state_980_22;
				}
				goto IL_02e5;
			__obf_state_980_5:
				if (resultCondition_ == null)
				{
					goto __obf_state_980_17;
				}
				goto IL_01d1;
			__obf_state_980_9:
				if (((Cfg.Cultivation.ScriptResultCfg)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_980_3;
				}
				goto IL_0244;
			__obf_state_980_2:
				if (((Cfg.Cultivation.ScriptResultCfg)(other)).TagDesc != 0)
				{
					goto __obf_state_980_15;
				}
				goto IL_009c;
			__obf_state_980_4:
				((Cfg.Cultivation.ScriptResultCfg)(this)).PassType = (Cfg.Cultivation.ScriptPassType)((int)((Cfg.Cultivation.ScriptResultCfg)(other)).PassType);
				goto IL_0115;
			__obf_state_980_14:
				if (((Cfg.Cultivation.ScriptResultCfg)(other)).PassType != ScriptPassType.None)
				{
					goto __obf_state_980_4;
				}
				goto IL_0115;
			__obf_state_980_0:
				((Cfg.Cultivation.ScriptResultCfg)(this)).ItemCount = (((Cfg.Cultivation.ScriptResultCfg)(other)).ItemCount);
				goto IL_014d;
			__obf_state_980_21:
				if (((Cfg.Cultivation.ScriptResultCfg)(other)).Priority != 0)
				{
					goto __obf_state_980_1;
				}
				goto IL_0120;
			__obf_state_980_8:
				((Cfg.Cultivation.ScriptResultCfg)(this)).ResultType = (Cfg.Cultivation.ScriptEndType)((int)((Cfg.Cultivation.ScriptResultCfg)(other)).ResultType);
				goto IL_017b;
			__obf_state_980_default:
				if (((Cfg.Cultivation.ScriptResultCfg)(other)).ScriptResultID != 0)
				{
					goto __obf_state_980_10;
				}
				goto IL_02cf;
			__obf_state_980_3:
				((Cfg.Cultivation.ScriptResultCfg)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Cultivation.ScriptResultCfg)(other)).IpId);
				goto IL_0244;
			__obf_state_980_10:
				((Cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID = (((Cfg.Cultivation.ScriptResultCfg)(other)).ScriptResultID);
				goto IL_02cf;
			__obf_state_980_6:
				if (((Cfg.Cultivation.ScriptResultCfg)(other)).ResultType != ScriptEndType.GoodEnd)
				{
					goto __obf_state_980_8;
				}
				goto IL_017b;
			__obf_state_980_16:
				if (((Cfg.Cultivation.ScriptResultCfg)(other)).ItemCount != 0)
				{
					goto __obf_state_980_0;
				}
				goto IL_014d;
			__obf_state_980_15:
				((Cfg.Cultivation.ScriptResultCfg)(this)).TagDesc = (((Cfg.Cultivation.ScriptResultCfg)(other)).TagDesc);
				goto IL_009c;
			__obf_state_980_19:
				((Cfg.Logiccondition.ConditionBase)(((Cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition)).MergeFrom((Cfg.Logiccondition.ConditionBase)(((Cfg.Cultivation.ScriptResultCfg)(other)).ResultCondition));
				goto IL_019c;
			__obf_state_980_12:
				if (((Cfg.Cultivation.ScriptResultCfg)(other)).ItemId != 0)
				{
					goto __obf_state_980_18;
				}
				goto IL_01f1;
			__obf_state_980_22:
				((Cfg.Cultivation.ScriptResultCfg)(this)).LogicID = (((Cfg.Cultivation.ScriptResultCfg)(other)).LogicID);
				goto IL_02e5;
			__obf_state_980_7:
				if (other.resultCondition_ != null)
				{
					goto __obf_state_980_5;
				}
				goto IL_019c;
			__obf_state_980_1:
				((Cfg.Cultivation.ScriptResultCfg)(this)).Priority = (((Cfg.Cultivation.ScriptResultCfg)(other)).Priority);
				goto IL_0120;
			__obf_state_980_18:
				((Cfg.Cultivation.ScriptResultCfg)(this)).ItemId = (((Cfg.Cultivation.ScriptResultCfg)(other)).ItemId);
				goto IL_01f1;
			__obf_state_980_20:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009c:
				goto __obf_state_980_16;
			IL_01f1:
				goto __obf_state_980_9;
			IL_019c:
				goto __obf_state_980_11;
			IL_02e5:
				goto __obf_state_980_12;
			IL_0244:
				goto __obf_state_980_2;
			IL_02cf:
				goto __obf_state_980_6;
			IL_017b:
				goto __obf_state_980_21;
			IL_0120:
				goto __obf_state_980_14;
			IL_014d:
				goto __obf_state_980_20;
			IL_0115:
				goto __obf_state_980_7;
			IL_01d1:
				goto __obf_state_980_19;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 16:
						if (resultCondition_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_029b;
					case 14:
						num = ((num2 > (uint)16) ? 15 : 1);
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((-890109571), (890109613))) ? 14 : 21);
						continue;
					case 11:
						if (num2 != (uint)(42))
						{
							goto IL_02bc;
						}
						num = 16;
						continue;
					case 24:
						((Cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((Cfg.Cultivation.ScriptResultCfg)(this)).ItemCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition = (Cfg.Logiccondition.ConditionBase)(new global::Cfg.Logiccondition.ConditionBase());
						goto IL_029b;
					case 18:
						if (num2 != (uint)16)
						{
							goto IL_02bc;
						}
						num = 26;
						continue;
					case 20:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 25 : 6);
						continue;
					case 3:
						((Cfg.Cultivation.ScriptResultCfg)(this)).PassType = (Cfg.Cultivation.ScriptPassType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						if (num2 == (uint)80)
						{
							num = 23;
							continue;
						}
						goto IL_02bc;
					case 1:
						num = ((num2 == (uint)8) ? 24 : 18);
						continue;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition));
						break;
					case 21:
						num = ((num2 <= (uint)56) ? 20 : 0);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 17;
						continue;
					case 22:
						((Cfg.Cultivation.ScriptResultCfg)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						num = ((num2 == (uint)72) ? 2 : 12);
						continue;
					case 26:
						((Cfg.Cultivation.ScriptResultCfg)(this)).ResultType = (Cfg.Cultivation.ScriptEndType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						num = ((num2 == (uint)64) ? 4 : 19);
						continue;
					case 4:
						((Cfg.Cultivation.ScriptResultCfg)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						((Cfg.Cultivation.ScriptResultCfg)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)32) ? 3 : 11);
						continue;
					case 2:
						((Cfg.Cultivation.ScriptResultCfg)(this)).TagDesc = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						if (num2 != (uint)56)
						{
							goto IL_02bc;
						}
						num = 10;
						continue;
					case 6:
						((Cfg.Cultivation.ScriptResultCfg)(this)).LogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						{
							num = ((num2 != (uint)(24)) ? 8 : 22);
							continue;
						}
						IL_02bc:
						num = 13;
						continue;
						IL_029b:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardLevelInfo : IMessage<ZoneAssistCardLevelInfo>, IMessage, IEquatable<ZoneAssistCardLevelInfo>, IDeepCloneable<ZoneAssistCardLevelInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardLevelInfo> _parser = new MessageParser<ZoneAssistCardLevelInfo>(() => new ZoneAssistCardLevelInfo());

		private UnknownFieldSet _unknownFields;

		public const int MaxLevelFieldNumber = 1;

		private int maxLevel_;

		public const int MaxStarFieldNumber = 2;

		private int maxStar_;

		public const int CardCfgFieldNumber = 3;

		private CAssistConf cardCfg_;

		public const int CardUpgradeCfgFieldNumber = 4;

		private CAssistUpgrade cardUpgradeCfg_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardLevelInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardLevelInfo.Descriptor;

		[DebuggerNonUserCode]
		public int MaxLevel
		{
			get
			{
				return maxLevel_;
			}
			set
			{
				maxLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxStar
		{
			get
			{
				return maxStar_;
			}
			set
			{
				maxStar_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CAssistConf CardCfg
		{
			get
			{
				return cardCfg_;
			}
			set
			{
				cardCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CAssistUpgrade CardUpgradeCfg
		{
			get
			{
				return cardUpgradeCfg_;
			}
			set
			{
				cardUpgradeCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardLevelInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardLevelInfo(ZoneAssistCardLevelInfo other)
		{
			int num = 2;
			ZoneAssistCardLevelInfo zoneAssistCardLevelInfo5 = default;
			ZoneAssistCardLevelInfo zoneAssistCardLevelInfo3 = default;
			ZoneAssistCardLevelInfo zoneAssistCardLevelInfo6 = default;
			object obj4 = default;
			ZoneAssistCardLevelInfo zoneAssistCardLevelInfo = default;
			object obj = default;
			while (true)
			{
				ZoneAssistCardLevelInfo zoneAssistCardLevelInfo4;
				object obj3;
				ZoneAssistCardLevelInfo zoneAssistCardLevelInfo2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneAssistCardLevelInfo4 = zoneAssistCardLevelInfo5;
					obj3 = ((CAssistConf)(other.cardCfg_)).Clone();
					goto IL_00b8;
				case 4:
					zoneAssistCardLevelInfo2 = zoneAssistCardLevelInfo3;
					obj2 = ((CAssistUpgrade)(other.cardUpgradeCfg_)).Clone();
					goto IL_00df;
				case 0:
					zoneAssistCardLevelInfo6.cardCfg_ = (CAssistConf)obj4;
					if (other.cardUpgradeCfg_ == null)
					{
						zoneAssistCardLevelInfo3 = this;
						num = 6;
					}
					else
					{
						zoneAssistCardLevelInfo3 = this;
						num = 4;
					}
					continue;
				case 5:
					zoneAssistCardLevelInfo4 = zoneAssistCardLevelInfo5;
					obj3 = null;
					goto IL_00b8;
				case 6:
					zoneAssistCardLevelInfo2 = zoneAssistCardLevelInfo3;
					obj2 = null;
					goto IL_00df;
				case 3:
					{
						zoneAssistCardLevelInfo.cardUpgradeCfg_ = (CAssistUpgrade)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00df:
					obj = obj2;
					zoneAssistCardLevelInfo = zoneAssistCardLevelInfo2;
					num = 3;
					continue;
					IL_00b8:
					obj4 = obj3;
					zoneAssistCardLevelInfo6 = zoneAssistCardLevelInfo4;
					num = 0;
					continue;
				}
				this..ctor();
				maxLevel_ = other.maxLevel_;
				maxStar_ = other.maxStar_;
				if (other.cardCfg_ == null)
				{
					zoneAssistCardLevelInfo5 = this;
					num = 5;
				}
				else
				{
					zoneAssistCardLevelInfo5 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardLevelInfo Clone()
		{
			return new ZoneAssistCardLevelInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardLevelInfo)(this)).Equals((ZoneAssistCardLevelInfo)(other as ZoneAssistCardLevelInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardLevelInfo other)
		{
			int num = ((other != null) ? 2 : 7);
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((((ZoneAssistCardLevelInfo)(this)).MaxStar == ((ZoneAssistCardLevelInfo)(other)).MaxStar) ? 4 : 1);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneAssistCardLevelInfo)(this)).CardUpgradeCfg, ((ZoneAssistCardLevelInfo)(other)).CardUpgradeCfg) ? 10 : 9);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 0 : 3);
					break;
				case 0:
					return (byte)(1) != 0;
				case 4:
					num = (object.Equals(((ZoneAssistCardLevelInfo)(this)).CardCfg, ((ZoneAssistCardLevelInfo)(other)).CardCfg) ? 6 : 8);
					break;
				case 3:
					num = ((((ZoneAssistCardLevelInfo)(this)).MaxLevel != ((ZoneAssistCardLevelInfo)(other)).MaxLevel) ? 5 : 11);
					break;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardLevelInfo)(this)).CardCfg.GetHashCode()));
					goto IL_0041;
				case 2:
					if (cardCfg_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0041;
				case 0:
					if (cardUpgradeCfg_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0178;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardLevelInfo)(this)).MaxStar.GetHashCode()));
					goto IL_009b;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardLevelInfo)(this)).MaxLevel.GetHashCode()));
					goto IL_0056;
				default:
					num2 = 1;
					if (((ZoneAssistCardLevelInfo)(this)).MaxLevel != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0056;
				case 1:
					if (((ZoneAssistCardLevelInfo)(this)).MaxStar != 0)
					{
						num = 6;
						continue;
					}
					goto IL_009b;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneAssistCardLevelInfo)(this)).CardUpgradeCfg.GetHashCode()));
						goto IL_0178;
					}
					IL_0056:
					num = 1;
					continue;
					IL_009b:
					num = 2;
					continue;
					IL_0041:
					num = 0;
					continue;
					IL_0178:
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
						goto __obf_state_456_default;
			__obf_state_456_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardLevelInfo)(this)).CardCfg));
				goto IL_007a;
			__obf_state_456_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_456_default:
				if (((ZoneAssistCardLevelInfo)(this)).MaxLevel != 0)
				{
					goto __obf_state_456_7;
				}
				goto IL_01a3;
			__obf_state_456_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardLevelInfo)(this)).MaxLevel));
				goto IL_01a3;
			__obf_state_456_2:
				if (cardUpgradeCfg_ != null)
				{
					goto __obf_state_456_8;
				}
				goto IL_008d;
			__obf_state_456_0:
				if (cardCfg_ != null)
				{
					goto __obf_state_456_3;
				}
				goto IL_007a;
			__obf_state_456_1:
				if (_unknownFields != null)
				{
					goto __obf_state_456_6;
				}
				return;
			__obf_state_456_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardLevelInfo)(this)).MaxStar));
				goto IL_0082;
			__obf_state_456_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardLevelInfo)(this)).CardUpgradeCfg));
				goto IL_008d;
			__obf_state_456_4:
				{
					if (((ZoneAssistCardLevelInfo)(this)).MaxStar != 0)
					{
						goto __obf_state_456_9;
					}
					goto IL_0082;
				}
			IL_007a:
				goto __obf_state_456_2;
			IL_0082:
				goto __obf_state_456_0;
			IL_01a3:
				goto __obf_state_456_4;
			IL_008d:
				goto __obf_state_456_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((ZoneAssistCardLevelInfo)(this)).MaxLevel != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01d0;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardLevelInfo)(this)).CardCfg))));
					goto IL_0106;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((ZoneAssistCardLevelInfo)(this)).MaxStar != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0158;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAssistCardLevelInfo)(this)).MaxLevel))))));
					goto IL_01d0;
				case 0:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardLevelInfo)(this)).CardUpgradeCfg));
					goto IL_016e;
				case 3:
					if (cardCfg_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0106;
				case 6:
					if (cardUpgradeCfg_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_016e;
				case 8:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardLevelInfo)(this)).MaxStar))));
						goto IL_0158;
					}
					IL_0106:
					num = 6;
					continue;
					IL_016e:
					num = 0;
					continue;
					IL_01d0:
					num = 5;
					continue;
					IL_0158:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardLevelInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_457_default;
			__obf_state_457_1:
				((ZoneAssistCardLevelInfo)(this)).CardUpgradeCfg = (CAssistUpgrade)(new CAssistUpgrade());
				goto IL_009d;
			__obf_state_457_9:
				((ZoneAssistCardLevelInfo)(this)).MaxStar = (((ZoneAssistCardLevelInfo)(other)).MaxStar);
				goto IL_012f;
			__obf_state_457_11:
				if (cardUpgradeCfg_ == null)
				{
					goto __obf_state_457_1;
				}
				goto IL_009d;
			__obf_state_457_8:
				if (((ZoneAssistCardLevelInfo)(other)).MaxStar != 0)
				{
					goto __obf_state_457_9;
				}
				goto IL_012f;
			__obf_state_457_3:
				((CAssistUpgrade)(((ZoneAssistCardLevelInfo)(this)).CardUpgradeCfg)).MergeFrom((CAssistUpgrade)(((ZoneAssistCardLevelInfo)(other)).CardUpgradeCfg));
				goto IL_019b;
			__obf_state_457_5:
				if (cardCfg_ == null)
				{
					goto __obf_state_457_12;
				}
				goto IL_0124;
			__obf_state_457_6:
				((ZoneAssistCardLevelInfo)(this)).MaxLevel = (((ZoneAssistCardLevelInfo)(other)).MaxLevel);
				goto IL_0092;
			__obf_state_457_12:
				((ZoneAssistCardLevelInfo)(this)).CardCfg = (CAssistConf)(new CAssistConf());
				goto IL_0124;
			__obf_state_457_10:
				if (other.cardUpgradeCfg_ != null)
				{
					goto __obf_state_457_11;
				}
				goto IL_019b;
			__obf_state_457_0:
				if (other.cardCfg_ != null)
				{
					goto __obf_state_457_5;
				}
				goto IL_016e;
			__obf_state_457_4:
				((CAssistConf)(((ZoneAssistCardLevelInfo)(this)).CardCfg)).MergeFrom((CAssistConf)(((ZoneAssistCardLevelInfo)(other)).CardCfg));
				goto IL_016e;
			__obf_state_457_default:
				if (((ZoneAssistCardLevelInfo)(other)).MaxLevel != 0)
				{
					goto __obf_state_457_6;
				}
				goto IL_0092;
			__obf_state_457_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009d:
				goto __obf_state_457_3;
			IL_016e:
				goto __obf_state_457_10;
			IL_0092:
				goto __obf_state_457_8;
			IL_012f:
				goto __obf_state_457_0;
			IL_0124:
				goto __obf_state_457_4;
			IL_019b:
				goto __obf_state_457_7;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 14:
						((ZoneAssistCardLevelInfo)(this)).MaxStar = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 5 : 12);
						continue;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardLevelInfo)(this)).CardUpgradeCfg));
						break;
					case 6:
						((ZoneAssistCardLevelInfo)(this)).CardCfg = (CAssistConf)(new CAssistConf());
						goto IL_00ed;
					case 8:
						if (cardUpgradeCfg_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_0190;
					case 13:
						((ZoneAssistCardLevelInfo)(this)).CardUpgradeCfg = (CAssistUpgrade)(new CAssistUpgrade());
						goto IL_0190;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardLevelInfo)(this)).CardCfg));
						break;
					case 2:
						if (num2 == (uint)16)
						{
							num = 14;
							continue;
						}
						goto IL_0082;
					case 12:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 9 : 11);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((ZoneAssistCardLevelInfo)(this)).MaxLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 11:
						if (cardCfg_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_00ed;
					case 9:
						if (num2 != (uint)34)
						{
							goto IL_0082;
						}
						num = 8;
						continue;
					case 5:
						{
							num = ((num2 != (uint)8) ? 2 : 7);
							continue;
						}
						IL_0190:
						num = 3;
						continue;
						IL_00ed:
						num = 1;
						continue;
						IL_0082:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}

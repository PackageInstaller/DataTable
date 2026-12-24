namespace Cfg.Coach
{
	public sealed class CCoachPrivilege : IMessage<CCoachPrivilege>, IMessage, IEquatable<CCoachPrivilege>, IDeepCloneable<CCoachPrivilege>, IBufferMessage
	{
		private static readonly MessageParser<CCoachPrivilege> _parser = new MessageParser<CCoachPrivilege>(() => new CCoachPrivilege());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int NameTextIDFieldNumber = 2;

		private int nameTextID_;

		public const int DescriptionTextIDFieldNumber = 3;

		private int descriptionTextID_;

		public const int UnlockCoachLevelFieldNumber = 4;

		private int unlockCoachLevel_;

		public const int PrivilegeCountCostFieldNumber = 5;

		private int privilegeCountCost_;

		public const int PrivilegePointCostFieldNumber = 6;

		private int privilegePointCost_;

		public const int PrivilegeEffectFieldNumber = 7;

		private CoachEvaluationPrivilegeBase privilegeEffect_;

		[DebuggerNonUserCode]
		public static MessageParser<CCoachPrivilege> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.CCoachPrivilege.Descriptor;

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
		public int NameTextID
		{
			get
			{
				return nameTextID_;
			}
			set
			{
				nameTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DescriptionTextID
		{
			get
			{
				return descriptionTextID_;
			}
			set
			{
				descriptionTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockCoachLevel
		{
			get
			{
				return unlockCoachLevel_;
			}
			set
			{
				unlockCoachLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PrivilegeCountCost
		{
			get
			{
				return privilegeCountCost_;
			}
			set
			{
				privilegeCountCost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PrivilegePointCost
		{
			get
			{
				return privilegePointCost_;
			}
			set
			{
				privilegePointCost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CoachEvaluationPrivilegeBase PrivilegeEffect
		{
			get
			{
				return privilegeEffect_;
			}
			set
			{
				privilegeEffect_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCoachPrivilege()
		{
		}

		[DebuggerNonUserCode]
		public CCoachPrivilege(CCoachPrivilege other)
		{
			int num = 0;
			CCoachPrivilege cCoachPrivilege3 = default;
			CCoachPrivilege cCoachPrivilege = default;
			object obj = default;
			while (true)
			{
				CCoachPrivilege cCoachPrivilege2;
				object obj2;
				switch (num)
				{
				case 2:
					cCoachPrivilege2 = cCoachPrivilege3;
					obj2 = null;
					goto IL_00b4;
				case 3:
					cCoachPrivilege2 = cCoachPrivilege3;
					obj2 = ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other.privilegeEffect_)).Clone();
					goto IL_00b4;
				case 1:
					{
						cCoachPrivilege.privilegeEffect_ = (CoachEvaluationPrivilegeBase)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00b4:
					obj = obj2;
					cCoachPrivilege = cCoachPrivilege2;
					num = 1;
					continue;
				}
				this..ctor();
				iD_ = other.iD_;
				nameTextID_ = other.nameTextID_;
				descriptionTextID_ = other.descriptionTextID_;
				unlockCoachLevel_ = other.unlockCoachLevel_;
				privilegeCountCost_ = other.privilegeCountCost_;
				privilegePointCost_ = other.privilegePointCost_;
				if (other.privilegeEffect_ == null)
				{
					cCoachPrivilege3 = this;
					num = 2;
				}
				else
				{
					cCoachPrivilege3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public CCoachPrivilege Clone()
		{
			return new CCoachPrivilege(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.CCoachPrivilege)(this)).Equals((Cfg.Coach.CCoachPrivilege)(other as CCoachPrivilege));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCoachPrivilege other)
		{
			int num = ((other == null) ? 14 : 8);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost != ((Cfg.Coach.CCoachPrivilege)(other)).PrivilegePointCost) ? 12 : 6);
					break;
				case 12:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Coach.CCoachPrivilege)(this)).ID != ((Cfg.Coach.CCoachPrivilege)(other)).ID) ? 16 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel == ((Cfg.Coach.CCoachPrivilege)(other)).UnlockCoachLevel) ? 7 : 4);
					break;
				case 9:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Coach.CCoachPrivilege)(this)).NameTextID != ((Cfg.Coach.CCoachPrivilege)(other)).NameTextID) ? 0 : 15);
					break;
				case 7:
					num = ((((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost == ((Cfg.Coach.CCoachPrivilege)(other)).PrivilegeCountCost) ? 3 : 9);
					break;
				case 10:
					return (byte)(0) != 0;
				case 8:
					num = ((other != this) ? 13 : 17);
					break;
				case 15:
					num = ((((Cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID != ((Cfg.Coach.CCoachPrivilege)(other)).DescriptionTextID) ? 11 : 2);
					break;
				case 11:
					return (byte)(0) != 0;
				case 17:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!object.Equals(((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect, ((Cfg.Coach.CCoachPrivilege)(other)).PrivilegeEffect)) ? 10 : 5);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect.GetHashCode();
					goto IL_012c;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost.GetHashCode()));
					goto IL_0220;
				case 11:
					if (((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0220;
				case 1:
					num2 ^= ((Cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost.GetHashCode();
					goto IL_0186;
				case 5:
					if (((Cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0191;
				case 6:
					if (((Cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_015d;
				case 14:
					if (((Cfg.Coach.CCoachPrivilege)(this)).NameTextID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0246;
				case 9:
					if (privilegeEffect_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_012c;
				case 10:
					num2 ^= ((Cfg.Coach.CCoachPrivilege)(this)).NameTextID.GetHashCode();
					goto IL_0246;
				case 12:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Coach.CCoachPrivilege)(this)).ID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0152;
				case 2:
					if (((Cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0186;
				case 8:
					num2 ^= ((Cfg.Coach.CCoachPrivilege)(this)).ID.GetHashCode();
					goto IL_0152;
				case 7:
					num2 ^= ((Cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID.GetHashCode();
					goto IL_015d;
				case 3:
					{
						num2 ^= ((Cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel.GetHashCode();
						goto IL_0191;
					}
					IL_0186:
					num = 9;
					continue;
					IL_0152:
					num = 14;
					continue;
					IL_012c:
					num = 4;
					continue;
					IL_0246:
					num = 6;
					continue;
					IL_0220:
					num = 2;
					continue;
					IL_015d:
					num = 5;
					continue;
					IL_0191:
					num = 11;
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
						goto __obf_state_1340_default;
			__obf_state_1340_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel));
				goto IL_0081;
			__obf_state_1340_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID));
				goto IL_01d0;
			__obf_state_1340_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachPrivilege)(this)).ID));
				goto IL_023b;
			__obf_state_1340_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost));
				goto IL_0297;
			__obf_state_1340_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost));
				goto IL_01a8;
			__obf_state_1340_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachPrivilege)(this)).NameTextID));
				goto IL_0213;
			__obf_state_1340_default:
				if (((Cfg.Coach.CCoachPrivilege)(this)).ID != 0)
				{
					goto __obf_state_1340_8;
				}
				goto IL_023b;
			__obf_state_1340_5:
				if (((Cfg.Coach.CCoachPrivilege)(this)).NameTextID != 0)
				{
					goto __obf_state_1340_1;
				}
				goto IL_0213;
			__obf_state_1340_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect));
				goto IL_0256;
			__obf_state_1340_6:
				if (privilegeEffect_ != null)
				{
					goto __obf_state_1340_12;
				}
				goto IL_0256;
			__obf_state_1340_4:
				if (((Cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost != 0)
				{
					goto __obf_state_1340_2;
				}
				goto IL_0297;
			__obf_state_1340_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1340_3;
				}
				return;
			__obf_state_1340_10:
				if (((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost != 0)
				{
					goto __obf_state_1340_15;
				}
				goto IL_01a8;
			__obf_state_1340_11:
				if (((Cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID != 0)
				{
					goto __obf_state_1340_7;
				}
				goto IL_01d0;
			__obf_state_1340_13:
				if (((Cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel != 0)
				{
					goto __obf_state_1340_9;
				}
				goto IL_0081;
			__obf_state_1340_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0297:
				goto __obf_state_1340_6;
			IL_023b:
				goto __obf_state_1340_5;
			IL_01d0:
				goto __obf_state_1340_13;
			IL_0256:
				goto __obf_state_1340_0;
			IL_0081:
				goto __obf_state_1340_10;
			IL_0213:
				goto __obf_state_1340_11;
			IL_01a8:
				goto __obf_state_1340_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel));
					goto IL_01b1;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachPrivilege)(this)).NameTextID));
					goto IL_0066;
				default:
					num2 = 0;
					if (((Cfg.Coach.CCoachPrivilege)(this)).ID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_029c;
				case 15:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID))));
					goto IL_01de;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect));
					goto IL_01a6;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost));
					goto IL_01fb;
				case 2:
					if (privilegeEffect_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_01a6;
				case 3:
					if (((Cfg.Coach.CCoachPrivilege)(this)).NameTextID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0066;
				case 8:
					if (((Cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_01de;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 12:
					if (((Cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost != 0)
					{
						num = 6;
						continue;
					}
					goto IL_005e;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost));
					goto IL_005e;
				case 13:
					if (((Cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01b1;
				case 10:
					if (((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01fb;
				case 9:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachPrivilege)(this)).ID))));
						goto IL_029c;
					}
					IL_01de:
					num = 13;
					continue;
					IL_01b1:
					num = 10;
					continue;
					IL_005e:
					num = 2;
					continue;
					IL_029c:
					num = 3;
					continue;
					IL_0066:
					num = 8;
					continue;
					IL_01fb:
					num = 12;
					continue;
					IL_01a6:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCoachPrivilege other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1341_default;
			__obf_state_1341_7:
				((Cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel = (((Cfg.Coach.CCoachPrivilege)(other)).UnlockCoachLevel);
				goto IL_00f3;
			__obf_state_1341_4:
				((Cfg.Coach.CoachEvaluationPrivilegeBase)(((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect)).MergeFrom((Cfg.Coach.CoachEvaluationPrivilegeBase)(((Cfg.Coach.CCoachPrivilege)(other)).PrivilegeEffect));
				goto IL_00fe;
			__obf_state_1341_5:
				if (((Cfg.Coach.CCoachPrivilege)(other)).NameTextID != 0)
				{
					goto __obf_state_1341_3;
				}
				goto IL_0247;
			__obf_state_1341_12:
				((Cfg.Coach.CCoachPrivilege)(this)).ID = (((Cfg.Coach.CCoachPrivilege)(other)).ID);
				goto IL_00ba;
			__obf_state_1341_16:
				((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect = (Cfg.Coach.CoachEvaluationPrivilegeBase)(new CoachEvaluationPrivilegeBase());
				goto IL_021f;
			__obf_state_1341_2:
				((Cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost = (((Cfg.Coach.CCoachPrivilege)(other)).PrivilegePointCost);
				goto IL_01fc;
			__obf_state_1341_9:
				if (privilegeEffect_ == null)
				{
					goto __obf_state_1341_16;
				}
				goto IL_021f;
			__obf_state_1341_0:
				if (((Cfg.Coach.CCoachPrivilege)(other)).PrivilegePointCost != 0)
				{
					goto __obf_state_1341_2;
				}
				goto IL_01fc;
			__obf_state_1341_10:
				if (((Cfg.Coach.CCoachPrivilege)(other)).PrivilegeCountCost != 0)
				{
					goto __obf_state_1341_15;
				}
				goto IL_01c4;
			__obf_state_1341_15:
				((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost = (((Cfg.Coach.CCoachPrivilege)(other)).PrivilegeCountCost);
				goto IL_01c4;
			__obf_state_1341_3:
				((Cfg.Coach.CCoachPrivilege)(this)).NameTextID = (((Cfg.Coach.CCoachPrivilege)(other)).NameTextID);
				goto IL_0247;
			__obf_state_1341_13:
				if (other.privilegeEffect_ != null)
				{
					goto __obf_state_1341_9;
				}
				goto IL_00fe;
			__obf_state_1341_14:
				if (((Cfg.Coach.CCoachPrivilege)(other)).UnlockCoachLevel != 0)
				{
					goto __obf_state_1341_7;
				}
				goto IL_00f3;
			__obf_state_1341_1:
				((Cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID = (((Cfg.Coach.CCoachPrivilege)(other)).DescriptionTextID);
				goto IL_026f;
			__obf_state_1341_6:
				if (((Cfg.Coach.CCoachPrivilege)(other)).DescriptionTextID != 0)
				{
					goto __obf_state_1341_1;
				}
				goto IL_026f;
			__obf_state_1341_default:
				if (((Cfg.Coach.CCoachPrivilege)(other)).ID != 0)
				{
					goto __obf_state_1341_12;
				}
				goto IL_00ba;
			__obf_state_1341_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ba:
				goto __obf_state_1341_5;
			IL_026f:
				goto __obf_state_1341_14;
			IL_00f3:
				goto __obf_state_1341_10;
			IL_0247:
				goto __obf_state_1341_6;
			IL_01c4:
				goto __obf_state_1341_0;
			IL_00fe:
				goto __obf_state_1341_8;
			IL_01fc:
				goto __obf_state_1341_13;
			IL_021f:
				goto __obf_state_1341_4;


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
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 6 : 11);
						continue;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect));
						break;
					case 7:
						num = ((num2 != (uint)16) ? 14 : 4);
						continue;
					case 13:
						((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect = (Cfg.Coach.CoachEvaluationPrivilegeBase)(new CoachEvaluationPrivilegeBase());
						goto IL_006e;
					case 11:
						if (num2 == (uint)(58))
						{
							num = 8;
							continue;
						}
						goto IL_0076;
					case 0:
						num = ((num2 > (uint)(40)) ? 5 : 17);
						continue;
					case 3:
						num = ((num2 == (uint)8) ? 18 : 7);
						continue;
					case 2:
						((Cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 3 : 0);
						continue;
					case 6:
						((Cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Coach.CCoachPrivilege)(this)).NameTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((Cfg.Coach.CCoachPrivilege)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)(40))
						{
							goto IL_0076;
						}
						num = 1;
						continue;
					case 16:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 12;
							continue;
						}
						return;
					case 17:
						num = ((num2 != (uint)32) ? 9 : 2);
						continue;
					case 19:
						((Cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (privilegeEffect_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_006e;
					case 14:
						if (num2 != (uint)(24))
						{
							goto IL_0076;
						}
						num = 19;
						continue;
					case 1:
						{
							((Cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0076:
						num = 10;
						continue;
						IL_006e:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneAchievementRewardResp : IMessage<ZoneAchievementRewardResp>, IMessage, IEquatable<ZoneAchievementRewardResp>, IDeepCloneable<ZoneAchievementRewardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAchievementRewardResp> _parser = new MessageParser<ZoneAchievementRewardResp>(() => new ZoneAchievementRewardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TypeFieldNumber = 2;

		private int type_;

		public const int IdFieldNumber = 3;

		private int id_;

		public const int AchieveFieldNumber = 4;

		private ZoneAchievementInfo achieve_;

		public const int AwardNofityFieldNumber = 5;

		private AwardNotify awardNofity_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAchievementRewardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAchievementReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAchievementRewardResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Type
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
		public ZoneAchievementInfo Achieve
		{
			get
			{
				return achieve_;
			}
			set
			{
				achieve_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AwardNotify AwardNofity
		{
			get
			{
				return awardNofity_;
			}
			set
			{
				awardNofity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAchievementRewardResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAchievementRewardResp(ZoneAchievementRewardResp other)
		{
			int num = 9;
			ZoneAchievementRewardResp zoneAchievementRewardResp9 = default;
			ZoneAchievementRewardResp zoneAchievementRewardResp6 = default;
			object obj4 = default;
			ZoneAchievementRewardResp zoneAchievementRewardResp5 = default;
			ZoneAchievementRewardResp zoneAchievementRewardResp7 = default;
			object obj5 = default;
			ZoneAchievementRewardResp zoneAchievementRewardResp3 = default;
			ZoneAchievementRewardResp zoneAchievementRewardResp = default;
			object obj = default;
			while (true)
			{
				ZoneAchievementRewardResp zoneAchievementRewardResp8;
				object obj6;
				ZoneAchievementRewardResp zoneAchievementRewardResp2;
				object obj2;
				ZoneAchievementRewardResp zoneAchievementRewardResp4;
				object obj3;
				switch (num)
				{
				case 5:
					zoneAchievementRewardResp8 = zoneAchievementRewardResp9;
					obj6 = null;
					goto IL_012d;
				case 0:
					zoneAchievementRewardResp6.retInfo_ = (RetInfo)obj4;
					type_ = other.type_;
					id_ = other.id_;
					if (other.achieve_ == null)
					{
						zoneAchievementRewardResp9 = this;
						num = 5;
					}
					else
					{
						zoneAchievementRewardResp9 = this;
						num = 7;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneAchievementRewardResp5 = this;
						num = 8;
					}
					else
					{
						zoneAchievementRewardResp5 = this;
						num = 3;
					}
					break;
				case 7:
					zoneAchievementRewardResp8 = zoneAchievementRewardResp9;
					obj6 = ((ZoneAchievementInfo)(other.achieve_)).Clone();
					goto IL_012d;
				case 4:
					zoneAchievementRewardResp7.achieve_ = (ZoneAchievementInfo)obj5;
					if (other.awardNofity_ == null)
					{
						zoneAchievementRewardResp3 = this;
						num = 6;
					}
					else
					{
						zoneAchievementRewardResp3 = this;
						num = 1;
					}
					break;
				case 6:
					zoneAchievementRewardResp2 = zoneAchievementRewardResp3;
					obj2 = null;
					goto IL_0156;
				case 8:
					zoneAchievementRewardResp4 = zoneAchievementRewardResp5;
					obj3 = null;
					goto IL_0106;
				case 3:
					zoneAchievementRewardResp4 = zoneAchievementRewardResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0106;
				case 1:
					zoneAchievementRewardResp2 = zoneAchievementRewardResp3;
					obj2 = ((AwardNotify)(other.awardNofity_)).Clone();
					goto IL_0156;
				case 2:
					{
						zoneAchievementRewardResp.awardNofity_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0106:
					obj4 = obj3;
					zoneAchievementRewardResp6 = zoneAchievementRewardResp4;
					num = 0;
					break;
					IL_0156:
					obj = obj2;
					zoneAchievementRewardResp = zoneAchievementRewardResp2;
					num = 2;
					break;
					IL_012d:
					obj5 = obj6;
					zoneAchievementRewardResp7 = zoneAchievementRewardResp8;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAchievementRewardResp Clone()
		{
			return new ZoneAchievementRewardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAchievementRewardResp)(this)).Equals((ZoneAchievementRewardResp)(other as ZoneAchievementRewardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAchievementRewardResp other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 13:
					num = (object.Equals(((ZoneAchievementRewardResp)(this)).RetInfo, ((ZoneAchievementRewardResp)(other)).RetInfo) ? 5 : 12);
					break;
				case 11:
					num = (object.Equals(((ZoneAchievementRewardResp)(this)).AwardNofity, ((ZoneAchievementRewardResp)(other)).AwardNofity) ? 7 : 6);
					break;
				case 10:
					num = ((((ZoneAchievementRewardResp)(this)).Id == ((ZoneAchievementRewardResp)(other)).Id) ? 0 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 9:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneAchievementRewardResp)(this)).Type != ((ZoneAchievementRewardResp)(other)).Type) ? 9 : 10);
					break;
				case 0:
					num = (object.Equals(((ZoneAchievementRewardResp)(this)).Achieve, ((ZoneAchievementRewardResp)(other)).Achieve) ? 11 : 1);
					break;
				case 2:
					num = ((other == this) ? 4 : 13);
					break;
				case 12:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 ^= ((ZoneAchievementRewardResp)(this)).Achieve.GetHashCode();
					goto IL_00d8;
				case 11:
					num2 ^= ((ZoneAchievementRewardResp)(this)).RetInfo.GetHashCode();
					goto IL_00e3;
				case 8:
					if (((ZoneAchievementRewardResp)(this)).Id != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0173;
				case 1:
					if (achieve_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00d8;
				case 6:
					num2 ^= ((ZoneAchievementRewardResp)(this)).Id.GetHashCode();
					goto IL_0173;
				case 10:
					num2 ^= ((ZoneAchievementRewardResp)(this)).Type.GetHashCode();
					goto IL_00ad;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					num2 ^= ((ZoneAchievementRewardResp)(this)).AwardNofity.GetHashCode();
					goto IL_006b;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_00e3;
				case 0:
					if (((ZoneAchievementRewardResp)(this)).Type != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00ad;
				case 7:
					{
						if (awardNofity_ != null)
						{
							num = 9;
							continue;
						}
						goto IL_006b;
					}
					IL_00e3:
					num = 0;
					continue;
					IL_006b:
					num = 3;
					continue;
					IL_00ad:
					num = 8;
					continue;
					IL_00d8:
					num = 7;
					continue;
					IL_0173:
					num = 1;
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					return;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAchievementRewardResp)(this)).RetInfo));
					goto IL_01b9;
				case 10:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAchievementRewardResp)(this)).Id));
					break;
				default:
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_01b9;
				case 3:
					if (awardNofity_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_0049;
				case 11:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAchievementRewardResp)(this)).AwardNofity));
					goto IL_0049;
				case 6:
					if (((ZoneAchievementRewardResp)(this)).Type != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0153;
				case 9:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAchievementRewardResp)(this)).Type));
					goto IL_0153;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAchievementRewardResp)(this)).Achieve));
					goto IL_0198;
				case 5:
					if (achieve_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0198;
				case 7:
					{
						if (((ZoneAchievementRewardResp)(this)).Id != 0)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0198:
					num = 3;
					continue;
					IL_0153:
					num = 7;
					continue;
					IL_01b9:
					num = 6;
					continue;
					IL_0049:
					num = 8;
					continue;
				}
				num = 5;
			}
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
				case 5:
					if (((ZoneAchievementRewardResp)(this)).Id != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01cf;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneAchievementRewardResp)(this)).Type))));
					goto IL_010c;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneAchievementRewardResp)(this)).Id))));
					goto IL_01cf;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAchievementRewardResp)(this)).AwardNofity));
					goto IL_0053;
				case 7:
					if (awardNofity_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0053;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAchievementRewardResp)(this)).RetInfo))));
					goto IL_0101;
				case 3:
					if (achieve_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0149;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0101;
				case 2:
					if (((ZoneAchievementRewardResp)(this)).Type != 0)
					{
						num = 6;
						continue;
					}
					goto IL_010c;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAchievementRewardResp)(this)).Achieve));
					goto IL_0149;
				case 8:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_010c:
					num = 5;
					continue;
					IL_0149:
					num = 7;
					continue;
					IL_0101:
					num = 2;
					continue;
					IL_01cf:
					num = 3;
					continue;
					IL_0053:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAchievementRewardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_334_default;
			__obf_state_334_11:
				if (achieve_ == null)
				{
					goto __obf_state_334_9;
				}
				goto IL_0216;
			__obf_state_334_9:
				((ZoneAchievementRewardResp)(this)).Achieve = (ZoneAchievementInfo)(new ZoneAchievementInfo());
				goto IL_0216;
			__obf_state_334_5:
				((ZoneAchievementRewardResp)(this)).AwardNofity = (AwardNotify)(new AwardNotify());
				goto IL_0200;
			__obf_state_334_4:
				if (other.awardNofity_ != null)
				{
					goto __obf_state_334_16;
				}
				goto IL_01ea;
			__obf_state_334_7:
				if (((ZoneAchievementRewardResp)(other)).Id != 0)
				{
					goto __obf_state_334_6;
				}
				goto IL_0169;
			__obf_state_334_10:
				((ZoneAchievementRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00bd;
			__obf_state_334_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_334_1;
				}
				goto IL_0087;
			__obf_state_334_12:
				((ZoneAchievementInfo)(((ZoneAchievementRewardResp)(this)).Achieve)).MergeFrom((ZoneAchievementInfo)(((ZoneAchievementRewardResp)(other)).Achieve));
				goto IL_01df;
			__obf_state_334_2:
				((RetInfo)(((ZoneAchievementRewardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAchievementRewardResp)(other)).RetInfo));
				goto IL_0087;
			__obf_state_334_15:
				if (other.achieve_ != null)
				{
					goto __obf_state_334_11;
				}
				goto IL_01df;
			__obf_state_334_13:
				((ZoneAchievementRewardResp)(this)).Type = (((ZoneAchievementRewardResp)(other)).Type);
				goto IL_018c;
			__obf_state_334_16:
				if (awardNofity_ == null)
				{
					goto __obf_state_334_5;
				}
				goto IL_0200;
			__obf_state_334_1:
				if (retInfo_ == null)
				{
					goto __obf_state_334_10;
				}
				goto IL_00bd;
			__obf_state_334_6:
				((ZoneAchievementRewardResp)(this)).Id = (((ZoneAchievementRewardResp)(other)).Id);
				goto IL_0169;
			__obf_state_334_3:
				if (((ZoneAchievementRewardResp)(other)).Type != 0)
				{
					goto __obf_state_334_13;
				}
				goto IL_018c;
			__obf_state_334_0:
				((AwardNotify)(((ZoneAchievementRewardResp)(this)).AwardNofity)).MergeFrom((AwardNotify)(((ZoneAchievementRewardResp)(other)).AwardNofity));
				goto IL_01ea;
			__obf_state_334_14:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0216:
				goto __obf_state_334_12;
			IL_01ea:
				goto __obf_state_334_14;
			IL_018c:
				goto __obf_state_334_7;
			IL_0200:
				goto __obf_state_334_0;
			IL_01df:
				goto __obf_state_334_4;
			IL_0087:
				goto __obf_state_334_3;
			IL_00bd:
				goto __obf_state_334_2;
			IL_0169:
				goto __obf_state_334_15;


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
				int num = 13;
				while (true)
				{
					switch (num)
					{
					case 12:
						num = ((num2 != (uint)34) ? 0 : 14);
						continue;
					case 0:
						if (num2 != (uint)(42))
						{
							goto IL_01ac;
						}
						num = 3;
						continue;
					case 10:
						((ZoneAchievementRewardResp)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAchievementRewardResp)(this)).Achieve));
						break;
					case 16:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 18 : 7);
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAchievementRewardResp)(this)).AwardNofity));
						break;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAchievementRewardResp)(this)).RetInfo));
						break;
					case 1:
						num = ((num2 == (uint)(24)) ? 4 : 12);
						continue;
					case 8:
						((ZoneAchievementRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00d4;
					case 4:
						((ZoneAchievementRewardResp)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 14:
						if (achieve_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00df;
					default:
						num = ((num2 > (uint)16) ? 1 : 16);
						continue;
					case 3:
						if (awardNofity_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_0255;
					case 5:
						((ZoneAchievementRewardResp)(this)).Achieve = (ZoneAchievementInfo)(new ZoneAchievementInfo());
						goto IL_00df;
					case 7:
						if (num2 == (uint)16)
						{
							num = 10;
							continue;
						}
						goto IL_01ac;
					case 15:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 18:
						if (retInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_00d4;
					case 17:
						{
							((ZoneAchievementRewardResp)(this)).AwardNofity = (AwardNotify)(new AwardNotify());
							goto IL_0255;
						}
						IL_0255:
						num = 2;
						continue;
						IL_01ac:
						num = 15;
						continue;
						IL_00df:
						num = 11;
						continue;
						IL_00d4:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneAchievementInfoResp : IMessage<ZoneAchievementInfoResp>, IMessage, IEquatable<ZoneAchievementInfoResp>, IDeepCloneable<ZoneAchievementInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAchievementInfoResp> _parser = new MessageParser<ZoneAchievementInfoResp>(() => new ZoneAchievementInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AchieveListFieldNumber = 2;

		private static readonly FieldCodec<ZoneAchievementInfo> _repeated_achieveList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneAchievementInfo>)(ZoneAchievementInfo.Parser));

		private readonly RepeatedField<ZoneAchievementInfo> achieveList_;

		public const int ProgressAwardMaxIdFieldNumber = 3;

		private int progressAwardMaxId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAchievementInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAchievementReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAchievementInfoResp.Descriptor;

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
		public RepeatedField<ZoneAchievementInfo> AchieveList => achieveList_;

		[DebuggerNonUserCode]
		public int ProgressAwardMaxId
		{
			get
			{
				return progressAwardMaxId_;
			}
			set
			{
				progressAwardMaxId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAchievementInfoResp()
		{
			achieveList_ = new RepeatedField<ZoneAchievementInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneAchievementInfoResp(ZoneAchievementInfoResp other)
		{
			int num = 3;
			ZoneAchievementInfoResp zoneAchievementInfoResp3 = default;
			ZoneAchievementInfoResp zoneAchievementInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneAchievementInfoResp zoneAchievementInfoResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneAchievementInfoResp2 = zoneAchievementInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneAchievementInfoResp2 = zoneAchievementInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneAchievementInfoResp.retInfo_ = (RetInfo)obj;
						achieveList_ = ((RepeatedField<ZoneAchievementInfo>)(other.achieveList_)).Clone();
						progressAwardMaxId_ = other.progressAwardMaxId_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneAchievementInfoResp = zoneAchievementInfoResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneAchievementInfoResp3 = this;
					num = 1;
				}
				else
				{
					zoneAchievementInfoResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAchievementInfoResp Clone()
		{
			return new ZoneAchievementInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAchievementInfoResp)(this)).Equals((ZoneAchievementInfoResp)(other as ZoneAchievementInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAchievementInfoResp other)
		{
			int num = ((other != null) ? 6 : 9);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 5 : 2);
					break;
				case 8:
					num = ((((ZoneAchievementInfoResp)(this)).ProgressAwardMaxId != ((ZoneAchievementInfoResp)(other)).ProgressAwardMaxId) ? 0 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<ZoneAchievementInfo>)(achieveList_)).Equals((RepeatedField<ZoneAchievementInfo>)(other.achieveList_))) ? 7 : 8);
					break;
				case 5:
					num = ((!object.Equals(((ZoneAchievementInfoResp)(this)).RetInfo, ((ZoneAchievementInfoResp)(other)).RetInfo)) ? 1 : 3);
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
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 ^= achieveList_.GetHashCode();
					if (((ZoneAchievementInfoResp)(this)).ProgressAwardMaxId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005b;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00b7;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((ZoneAchievementInfoResp)(this)).ProgressAwardMaxId.GetHashCode();
					goto IL_005b;
				case 3:
					{
						num2 ^= ((ZoneAchievementInfoResp)(this)).RetInfo.GetHashCode();
						goto IL_00b7;
					}
					IL_005b:
					num = 2;
					continue;
					IL_00b7:
					num = 4;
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
						goto __obf_state_330_default;
			__obf_state_330_4:
				((RepeatedField<ZoneAchievementInfo>)(achieveList_)).WriteTo(ref output, (FieldCodec<ZoneAchievementInfo>)(_repeated_achieveList_codec));
				if (((ZoneAchievementInfoResp)(this)).ProgressAwardMaxId != 0)
				{
					goto __obf_state_330_1;
				}
				goto IL_0066;
			__obf_state_330_5:
				if (_unknownFields != null)
				{
					goto __obf_state_330_0;
				}
				return;
			__obf_state_330_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_330_default:
				if (retInfo_ != null)
				{
					goto __obf_state_330_3;
				}
				goto IL_00f8;
			__obf_state_330_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAchievementInfoResp)(this)).RetInfo));
				goto IL_00f8;
			__obf_state_330_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAchievementInfoResp)(this)).ProgressAwardMaxId));
					goto IL_0066;
				}
			IL_00f8:
				goto __obf_state_330_4;
			IL_0066:
				goto __obf_state_330_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneAchievementInfoResp)(this)).ProgressAwardMaxId))));
					goto IL_0068;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					num2 += ((RepeatedField<ZoneAchievementInfo>)(achieveList_)).CalculateSize((FieldCodec<ZoneAchievementInfo>)(_repeated_achieveList_codec));
					if (((ZoneAchievementInfoResp)(this)).ProgressAwardMaxId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0068;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAchievementInfoResp)(this)).RetInfo));
					goto IL_00ff;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00ff;
					}
					IL_0068:
					num = 1;
					continue;
					IL_00ff:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAchievementInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_331_default;
			__obf_state_331_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_331_1;
				}
				goto IL_0031;
			__obf_state_331_4:
				((ZoneAchievementInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_004a;
			__obf_state_331_2:
				((ZoneAchievementInfoResp)(this)).ProgressAwardMaxId = (((ZoneAchievementInfoResp)(other)).ProgressAwardMaxId);
				goto IL_00f3;
			__obf_state_331_1:
				if (retInfo_ == null)
				{
					goto __obf_state_331_4;
				}
				goto IL_004a;
			__obf_state_331_5:
				((RetInfo)(((ZoneAchievementInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAchievementInfoResp)(other)).RetInfo));
				goto IL_0031;
			__obf_state_331_0:
				((RepeatedField<ZoneAchievementInfo>)(achieveList_)).Add((IEnumerable<ZoneAchievementInfo>)(other.achieveList_));
				if (((ZoneAchievementInfoResp)(other)).ProgressAwardMaxId != 0)
				{
					goto __obf_state_331_2;
				}
				goto IL_00f3;
			__obf_state_331_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0031:
				goto __obf_state_331_0;
			IL_00f3:
				goto __obf_state_331_3;
			IL_004a:
				goto __obf_state_331_5;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAchievementInfoResp)(this)).RetInfo));
						break;
					case 3:
						num = ((num2 != (uint)(24)) ? 6 : 0);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 9 : 5);
						continue;
					case 0:
						((ZoneAchievementInfoResp)(this)).ProgressAwardMaxId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 != (uint)18) ? 3 : 8);
						continue;
					case 5:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_011b;
					case 2:
						((ZoneAchievementInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_011b;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 8:
						{
							((RepeatedField<ZoneAchievementInfo>)(achieveList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneAchievementInfo>)(_repeated_achieveList_codec));
							break;
						}
						IL_011b:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}

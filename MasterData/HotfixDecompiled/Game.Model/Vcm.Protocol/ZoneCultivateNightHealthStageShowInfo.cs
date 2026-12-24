namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNightHealthStageShowInfo : IMessage<ZoneCultivateNightHealthStageShowInfo>, IMessage, IEquatable<ZoneCultivateNightHealthStageShowInfo>, IDeepCloneable<ZoneCultivateNightHealthStageShowInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNightHealthStageShowInfo> _parser = new MessageParser<ZoneCultivateNightHealthStageShowInfo>(() => new ZoneCultivateNightHealthStageShowInfo());

		private UnknownFieldSet _unknownFields;

		public const int CharacterInfoFieldNumber = 1;

		private ZoneCultivateNightHealthStageShowCharacterInfo characterInfo_;

		public const int ExplosionPointInfoFieldNumber = 2;

		private ZoneCultivateExplosionPointInfo explosionPointInfo_;

		public const int MeetingInfoFieldNumber = 3;

		private CultivateNightMeetingShowInfo meetingInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNightHealthStageShowInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[41];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNightHealthStageShowInfo.Descriptor;

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowCharacterInfo CharacterInfo
		{
			get
			{
				return characterInfo_;
			}
			set
			{
				characterInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExplosionPointInfo ExplosionPointInfo
		{
			get
			{
				return explosionPointInfo_;
			}
			set
			{
				explosionPointInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CultivateNightMeetingShowInfo MeetingInfo
		{
			get
			{
				return meetingInfo_;
			}
			set
			{
				meetingInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowInfo(ZoneCultivateNightHealthStageShowInfo other)
		{
			int num = 1;
			ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo5 = default;
			ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo4 = default;
			object obj3 = default;
			ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo7 = default;
			ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo8 = default;
			object obj5 = default;
			ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo2 = default;
			ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo9;
				object obj6;
				ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo3;
				object obj2;
				ZoneCultivateNightHealthStageShowInfo zoneCultivateNightHealthStageShowInfo6;
				object obj4;
				switch (num)
				{
				case 5:
					zoneCultivateNightHealthStageShowInfo9 = zoneCultivateNightHealthStageShowInfo5;
					obj6 = ((ZoneCultivateExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_011b;
				case 0:
					zoneCultivateNightHealthStageShowInfo4.characterInfo_ = (ZoneCultivateNightHealthStageShowCharacterInfo)obj3;
					if (other.explosionPointInfo_ == null)
					{
						zoneCultivateNightHealthStageShowInfo5 = this;
						num = 3;
					}
					else
					{
						zoneCultivateNightHealthStageShowInfo5 = this;
						num = 5;
					}
					break;
				case 4:
					zoneCultivateNightHealthStageShowInfo3 = zoneCultivateNightHealthStageShowInfo7;
					obj2 = ((CultivateNightMeetingShowInfo)(other.meetingInfo_)).Clone();
					goto IL_0144;
				case 3:
					zoneCultivateNightHealthStageShowInfo9 = zoneCultivateNightHealthStageShowInfo5;
					obj6 = null;
					goto IL_011b;
				case 8:
					zoneCultivateNightHealthStageShowInfo8.explosionPointInfo_ = (ZoneCultivateExplosionPointInfo)obj5;
					if (other.meetingInfo_ == null)
					{
						zoneCultivateNightHealthStageShowInfo7 = this;
						num = 2;
					}
					else
					{
						zoneCultivateNightHealthStageShowInfo7 = this;
						num = 4;
					}
					break;
				case 7:
					zoneCultivateNightHealthStageShowInfo6 = zoneCultivateNightHealthStageShowInfo2;
					obj4 = ((ZoneCultivateNightHealthStageShowCharacterInfo)(other.characterInfo_)).Clone();
					goto IL_00f4;
				case 2:
					zoneCultivateNightHealthStageShowInfo3 = zoneCultivateNightHealthStageShowInfo7;
					obj2 = null;
					goto IL_0144;
				case 9:
					zoneCultivateNightHealthStageShowInfo6 = zoneCultivateNightHealthStageShowInfo2;
					obj4 = null;
					goto IL_00f4;
				default:
					this..ctor();
					if (other.characterInfo_ == null)
					{
						zoneCultivateNightHealthStageShowInfo2 = this;
						num = 9;
					}
					else
					{
						zoneCultivateNightHealthStageShowInfo2 = this;
						num = 7;
					}
					break;
				case 6:
					{
						zoneCultivateNightHealthStageShowInfo.meetingInfo_ = (CultivateNightMeetingShowInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0144:
					obj = obj2;
					zoneCultivateNightHealthStageShowInfo = zoneCultivateNightHealthStageShowInfo3;
					num = 6;
					break;
					IL_00f4:
					obj3 = obj4;
					zoneCultivateNightHealthStageShowInfo4 = zoneCultivateNightHealthStageShowInfo6;
					num = 0;
					break;
					IL_011b:
					obj5 = obj6;
					zoneCultivateNightHealthStageShowInfo8 = zoneCultivateNightHealthStageShowInfo9;
					num = 8;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowInfo Clone()
		{
			return new ZoneCultivateNightHealthStageShowInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNightHealthStageShowInfo)(this)).Equals((ZoneCultivateNightHealthStageShowInfo)(other as ZoneCultivateNightHealthStageShowInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNightHealthStageShowInfo other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 6 : 8);
					break;
				case 6:
					num = (object.Equals(((ZoneCultivateNightHealthStageShowInfo)(this)).CharacterInfo, ((ZoneCultivateNightHealthStageShowInfo)(other)).CharacterInfo) ? 0 : 9);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!object.Equals(((ZoneCultivateNightHealthStageShowInfo)(this)).MeetingInfo, ((ZoneCultivateNightHealthStageShowInfo)(other)).MeetingInfo)) ? 2 : 4);
					break;
				case 8:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (object.Equals(((ZoneCultivateNightHealthStageShowInfo)(this)).ExplosionPointInfo, ((ZoneCultivateNightHealthStageShowInfo)(other)).ExplosionPointInfo) ? 3 : 7);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (characterInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_00e3;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNightHealthStageShowInfo)(this)).ExplosionPointInfo.GetHashCode()));
					goto IL_00d8;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					if (meetingInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0085;
				case 6:
					num2 ^= ((ZoneCultivateNightHealthStageShowInfo)(this)).CharacterInfo.GetHashCode();
					goto IL_00e3;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNightHealthStageShowInfo)(this)).MeetingInfo.GetHashCode()));
					goto IL_0085;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					{
						if (explosionPointInfo_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_00d8;
					}
					IL_00d8:
					num = 7;
					continue;
					IL_0085:
					num = 2;
					continue;
					IL_00e3:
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
						goto __obf_state_676_default;
			__obf_state_676_default:
				if (characterInfo_ != null)
				{
					goto __obf_state_676_0;
				}
				goto IL_0142;
			__obf_state_676_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateNightHealthStageShowInfo)(this)).ExplosionPointInfo));
				goto IL_00e0;
			__obf_state_676_5:
				if (_unknownFields != null)
				{
					goto __obf_state_676_3;
				}
				return;
			__obf_state_676_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_676_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateNightHealthStageShowInfo)(this)).CharacterInfo));
				goto IL_0142;
			__obf_state_676_7:
				if (meetingInfo_ != null)
				{
					goto __obf_state_676_1;
				}
				goto IL_00f5;
			__obf_state_676_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateNightHealthStageShowInfo)(this)).MeetingInfo));
				goto IL_00f5;
			__obf_state_676_2:
				{
					if (explosionPointInfo_ != null)
					{
						goto __obf_state_676_6;
					}
					goto IL_00e0;
				}
			IL_00e0:
				goto __obf_state_676_7;
			IL_00f5:
				goto __obf_state_676_5;
			IL_0142:
				goto __obf_state_676_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (characterInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00a4;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateNightHealthStageShowInfo)(this)).CharacterInfo));
					goto IL_00a4;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateNightHealthStageShowInfo)(this)).ExplosionPointInfo));
					goto IL_008e;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateNightHealthStageShowInfo)(this)).MeetingInfo));
					goto IL_012e;
				case 1:
					if (explosionPointInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_008e;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						if (meetingInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_012e;
					}
					IL_012e:
					num = 3;
					continue;
					IL_008e:
					num = 0;
					continue;
					IL_00a4:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNightHealthStageShowInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_677_default;
			__obf_state_677_11:
				if (meetingInfo_ == null)
				{
					goto __obf_state_677_9;
				}
				goto IL_0077;
			__obf_state_677_3:
				if (other.meetingInfo_ != null)
				{
					goto __obf_state_677_11;
				}
				goto IL_00ce;
			__obf_state_677_6:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_677_12;
				}
				goto IL_0062;
			__obf_state_677_8:
				((ZoneCultivateNightHealthStageShowCharacterInfo)(((ZoneCultivateNightHealthStageShowInfo)(this)).CharacterInfo)).MergeFrom((ZoneCultivateNightHealthStageShowCharacterInfo)(((ZoneCultivateNightHealthStageShowInfo)(other)).CharacterInfo));
				goto IL_0052;
			__obf_state_677_1:
				((ZoneCultivateNightHealthStageShowInfo)(this)).ExplosionPointInfo = (ZoneCultivateExplosionPointInfo)(new ZoneCultivateExplosionPointInfo());
				goto IL_00b8;
			__obf_state_677_0:
				((ZoneCultivateExplosionPointInfo)(((ZoneCultivateNightHealthStageShowInfo)(this)).ExplosionPointInfo)).MergeFrom((ZoneCultivateExplosionPointInfo)(((ZoneCultivateNightHealthStageShowInfo)(other)).ExplosionPointInfo));
				goto IL_0062;
			__obf_state_677_10:
				if (characterInfo_ == null)
				{
					goto __obf_state_677_7;
				}
				goto IL_00c3;
			__obf_state_677_2:
				((CultivateNightMeetingShowInfo)(((ZoneCultivateNightHealthStageShowInfo)(this)).MeetingInfo)).MergeFrom((CultivateNightMeetingShowInfo)(((ZoneCultivateNightHealthStageShowInfo)(other)).MeetingInfo));
				goto IL_00ce;
			__obf_state_677_default:
				if (other.characterInfo_ != null)
				{
					goto __obf_state_677_10;
				}
				goto IL_0052;
			__obf_state_677_9:
				((ZoneCultivateNightHealthStageShowInfo)(this)).MeetingInfo = (CultivateNightMeetingShowInfo)(new CultivateNightMeetingShowInfo());
				goto IL_0077;
			__obf_state_677_12:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_677_1;
				}
				goto IL_00b8;
			__obf_state_677_7:
				((ZoneCultivateNightHealthStageShowInfo)(this)).CharacterInfo = (ZoneCultivateNightHealthStageShowCharacterInfo)(new ZoneCultivateNightHealthStageShowCharacterInfo());
				goto IL_00c3;
			__obf_state_677_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0077:
				goto __obf_state_677_2;
			IL_00ce:
				goto __obf_state_677_5;
			IL_00c3:
				goto __obf_state_677_8;
			IL_00b8:
				goto __obf_state_677_0;
			IL_0052:
				goto __obf_state_677_6;
			IL_0062:
				goto __obf_state_677_3;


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
					case 12:
						((ZoneCultivateNightHealthStageShowInfo)(this)).MeetingInfo = (CultivateNightMeetingShowInfo)(new CultivateNightMeetingShowInfo());
						goto IL_004e;
					case 13:
						if (meetingInfo_ == null)
						{
							num = 12;
							continue;
						}
						goto IL_004e;
					case 4:
						num = ((num2 != (uint)(26)) ? 10 : 13);
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateNightHealthStageShowInfo)(this)).MeetingInfo));
						break;
					case 0:
						if (characterInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_013a;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateNightHealthStageShowInfo)(this)).ExplosionPointInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 0);
						continue;
					case 2:
						num = ((num2 == (uint)18) ? 9 : 4);
						continue;
					case 8:
						((ZoneCultivateNightHealthStageShowInfo)(this)).ExplosionPointInfo = (ZoneCultivateExplosionPointInfo)(new ZoneCultivateExplosionPointInfo());
						goto IL_00d2;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateNightHealthStageShowInfo)(this)).CharacterInfo));
						break;
					case 7:
						((ZoneCultivateNightHealthStageShowInfo)(this)).CharacterInfo = (ZoneCultivateNightHealthStageShowCharacterInfo)(new ZoneCultivateNightHealthStageShowCharacterInfo());
						goto IL_013a;
					case 9:
						if (explosionPointInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_00d2;
					case 6:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_013a:
						num = 11;
						continue;
						IL_00d2:
						num = 5;
						continue;
						IL_004e:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}

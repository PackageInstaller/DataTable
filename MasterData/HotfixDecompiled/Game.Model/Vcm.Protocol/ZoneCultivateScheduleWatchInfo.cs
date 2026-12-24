namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScheduleWatchInfo : IMessage<ZoneCultivateScheduleWatchInfo>, IMessage, IEquatable<ZoneCultivateScheduleWatchInfo>, IDeepCloneable<ZoneCultivateScheduleWatchInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScheduleWatchInfo> _parser = new MessageParser<ZoneCultivateScheduleWatchInfo>(() => new ZoneCultivateScheduleWatchInfo());

		private UnknownFieldSet _unknownFields;

		public const int AfterTeamInfoFieldNumber = 1;

		private ZoneCultivateTeamChangeResultInfo afterTeamInfo_;

		public const int CharacterListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCultivateCharacterResultInfo> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCultivateCharacterResultInfo>)(ZoneCultivateCharacterResultInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterResultInfo> characterList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScheduleWatchInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScheduleWatchInfo.Descriptor;

		[DebuggerNonUserCode]
		public ZoneCultivateTeamChangeResultInfo AfterTeamInfo
		{
			get
			{
				return afterTeamInfo_;
			}
			set
			{
				afterTeamInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterResultInfo> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleWatchInfo()
		{
			characterList_ = new RepeatedField<ZoneCultivateCharacterResultInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleWatchInfo(ZoneCultivateScheduleWatchInfo other)
		{
			int num = 1;
			ZoneCultivateScheduleWatchInfo zoneCultivateScheduleWatchInfo3 = default;
			ZoneCultivateScheduleWatchInfo zoneCultivateScheduleWatchInfo = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateScheduleWatchInfo zoneCultivateScheduleWatchInfo2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCultivateScheduleWatchInfo2 = zoneCultivateScheduleWatchInfo3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneCultivateScheduleWatchInfo2 = zoneCultivateScheduleWatchInfo3;
					obj2 = ((ZoneCultivateTeamChangeResultInfo)(other.afterTeamInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneCultivateScheduleWatchInfo.afterTeamInfo_ = (ZoneCultivateTeamChangeResultInfo)obj;
						characterList_ = ((RepeatedField<ZoneCultivateCharacterResultInfo>)(other.characterList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateScheduleWatchInfo = zoneCultivateScheduleWatchInfo2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.afterTeamInfo_ == null)
				{
					zoneCultivateScheduleWatchInfo3 = this;
					num = 0;
				}
				else
				{
					zoneCultivateScheduleWatchInfo3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleWatchInfo Clone()
		{
			return new ZoneCultivateScheduleWatchInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScheduleWatchInfo)(this)).Equals((ZoneCultivateScheduleWatchInfo)(other as ZoneCultivateScheduleWatchInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScheduleWatchInfo other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!((RepeatedField<ZoneCultivateCharacterResultInfo>)(characterList_)).Equals((RepeatedField<ZoneCultivateCharacterResultInfo>)(other.characterList_))) ? 6 : 2);
					break;
				case 4:
					num = ((other != this) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = (object.Equals(((ZoneCultivateScheduleWatchInfo)(this)).AfterTeamInfo, ((ZoneCultivateScheduleWatchInfo)(other)).AfterTeamInfo) ? 7 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((ZoneCultivateScheduleWatchInfo)(this)).AfterTeamInfo.GetHashCode();
					goto IL_0095;
				case 2:
					num2 ^= characterList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (afterTeamInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0095;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0095:
					num = 2;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((RepeatedField<ZoneCultivateCharacterResultInfo>)(characterList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterResultInfo>)(_repeated_characterList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateScheduleWatchInfo)(this)).AfterTeamInfo));
					break;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (afterTeamInfo_ != null)
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 1;
			}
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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateScheduleWatchInfo)(this)).AfterTeamInfo))));
					goto IL_003f;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (afterTeamInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_003f;
				case 2:
					{
						num2 += ((RepeatedField<ZoneCultivateCharacterResultInfo>)(characterList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterResultInfo>)(_repeated_characterList_codec));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_003f:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScheduleWatchInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_667_default;
			__obf_state_667_3:
				if (afterTeamInfo_ == null)
				{
					goto __obf_state_667_0;
				}
				goto IL_002f;
			__obf_state_667_default:
				if (other.afterTeamInfo_ != null)
				{
					goto __obf_state_667_3;
				}
				goto IL_004c;
			__obf_state_667_0:
				((ZoneCultivateScheduleWatchInfo)(this)).AfterTeamInfo = (ZoneCultivateTeamChangeResultInfo)(new ZoneCultivateTeamChangeResultInfo());
				goto IL_002f;
			__obf_state_667_4:
				((ZoneCultivateTeamChangeResultInfo)(((ZoneCultivateScheduleWatchInfo)(this)).AfterTeamInfo)).MergeFrom((ZoneCultivateTeamChangeResultInfo)(((ZoneCultivateScheduleWatchInfo)(other)).AfterTeamInfo));
				goto IL_004c;
			__obf_state_667_2:
				{
					((RepeatedField<ZoneCultivateCharacterResultInfo>)(characterList_)).Add((IEnumerable<ZoneCultivateCharacterResultInfo>)(other.characterList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_667_4;
			IL_004c:
				goto __obf_state_667_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 == (uint)90) ? 1 : 4);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 0);
						continue;
					case 1:
						((RepeatedField<ZoneCultivateCharacterResultInfo>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterResultInfo>)(_repeated_characterList_codec));
						break;
					case 3:
						if (afterTeamInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0080;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateScheduleWatchInfo)(this)).AfterTeamInfo));
						break;
					case 6:
						((ZoneCultivateScheduleWatchInfo)(this)).AfterTeamInfo = (ZoneCultivateTeamChangeResultInfo)(new ZoneCultivateTeamChangeResultInfo());
						goto IL_0080;
					case 4:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0080:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCharacterMatchHistoryInfo : IMessage<ZoneCultivateCharacterMatchHistoryInfo>, IMessage, IEquatable<ZoneCultivateCharacterMatchHistoryInfo>, IDeepCloneable<ZoneCultivateCharacterMatchHistoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCharacterMatchHistoryInfo> _parser = new MessageParser<ZoneCultivateCharacterMatchHistoryInfo>(() => new ZoneCultivateCharacterMatchHistoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int BattleVtypeIdFieldNumber = 1;

		private int battleVtypeId_;

		public const int BattleStyleIdFieldNumber = 2;

		private int battleStyleId_;

		public const int TeamPositionFieldNumber = 3;

		private int teamPosition_;

		public const int OnStageFieldNumber = 4;

		private int onStage_;

		public const int ScoreFieldNumber = 5;

		private int score_;

		public const int IsMvpFieldNumber = 6;

		private int isMvp_;

		public const int IpIdFieldNumber = 7;

		private int ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCharacterMatchHistoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Add((-225272162), (225272183))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCharacterMatchHistoryInfo.Descriptor;

		[DebuggerNonUserCode]
		public int BattleVtypeId
		{
			get
			{
				return battleVtypeId_;
			}
			set
			{
				battleVtypeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleStyleId
		{
			get
			{
				return battleStyleId_;
			}
			set
			{
				battleStyleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamPosition
		{
			get
			{
				return teamPosition_;
			}
			set
			{
				teamPosition_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OnStage
		{
			get
			{
				return onStage_;
			}
			set
			{
				onStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Score
		{
			get
			{
				return score_;
			}
			set
			{
				score_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsMvp
		{
			get
			{
				return isMvp_;
			}
			set
			{
				isMvp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IpId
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
		public ZoneCultivateCharacterMatchHistoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterMatchHistoryInfo(ZoneCultivateCharacterMatchHistoryInfo other)
			: this()
		{
			battleVtypeId_ = other.battleVtypeId_;
			battleStyleId_ = other.battleStyleId_;
			teamPosition_ = other.teamPosition_;
			onStage_ = other.onStage_;
			score_ = other.score_;
			isMvp_ = other.isMvp_;
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterMatchHistoryInfo Clone()
		{
			return new ZoneCultivateCharacterMatchHistoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCharacterMatchHistoryInfo)(this)).Equals((ZoneCultivateCharacterMatchHistoryInfo)(other as ZoneCultivateCharacterMatchHistoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCharacterMatchHistoryInfo other)
		{
			int num = ((other != null) ? 14 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 17:
					return (byte)(1) != 0;
				case 12:
					num = ((((ZoneCultivateCharacterMatchHistoryInfo)(this)).Score != ((ZoneCultivateCharacterMatchHistoryInfo)(other)).Score) ? 8 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = ((((ZoneCultivateCharacterMatchHistoryInfo)(this)).OnStage != ((ZoneCultivateCharacterMatchHistoryInfo)(other)).OnStage) ? 0 : 12);
					break;
				case 2:
					num = ((((ZoneCultivateCharacterMatchHistoryInfo)(this)).IsMvp == ((ZoneCultivateCharacterMatchHistoryInfo)(other)).IsMvp) ? 4 : 10);
					break;
				case 15:
					num = ((((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleVtypeId != ((ZoneCultivateCharacterMatchHistoryInfo)(other)).BattleVtypeId) ? 6 : 7);
					break;
				case 7:
					num = ((((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleStyleId != ((ZoneCultivateCharacterMatchHistoryInfo)(other)).BattleStyleId) ? 3 : 13);
					break;
				default:
					return (byte)(0) != 0;
				case 14:
					num = ((other == this) ? 17 : 15);
					break;
				case 11:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneCultivateCharacterMatchHistoryInfo)(this)).IpId != ((ZoneCultivateCharacterMatchHistoryInfo)(other)).IpId) ? 1 : 9);
					break;
				case 6:
					return (byte)(0) != 0;
				case 13:
					num = ((((ZoneCultivateCharacterMatchHistoryInfo)(this)).TeamPosition == ((ZoneCultivateCharacterMatchHistoryInfo)(other)).TeamPosition) ? 16 : 11);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleVtypeId.GetHashCode()));
					goto IL_0266;
				case 14:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).IsMvp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009f;
				case 3:
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).OnStage != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b5;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterMatchHistoryInfo)(this)).OnStage.GetHashCode()));
					goto IL_00b5;
				case 1:
					num2 ^= ((ZoneCultivateCharacterMatchHistoryInfo)(this)).IsMvp.GetHashCode();
					goto IL_009f;
				case 10:
					num2 ^= ((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleStyleId.GetHashCode();
					goto IL_0246;
				case 9:
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).TeamPosition != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00cf;
				default:
					num2 = 1;
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleVtypeId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0266;
				case 6:
					num2 ^= ((ZoneCultivateCharacterMatchHistoryInfo)(this)).TeamPosition.GetHashCode();
					goto IL_00cf;
				case 2:
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).Score != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0051;
				case 12:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 11:
					num2 ^= ((ZoneCultivateCharacterMatchHistoryInfo)(this)).Score.GetHashCode();
					goto IL_0051;
				case 13:
					num2 ^= ((ZoneCultivateCharacterMatchHistoryInfo)(this)).IpId.GetHashCode();
					goto IL_0106;
				case 0:
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleStyleId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0246;
				case 15:
					{
						if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).IpId != 0)
						{
							num = 13;
							continue;
						}
						goto IL_0106;
					}
					IL_00b5:
					num = 2;
					continue;
					IL_0106:
					num = 12;
					continue;
					IL_0266:
					num = 0;
					continue;
					IL_0051:
					num = 5;
					continue;
					IL_009f:
					num = 15;
					continue;
					IL_00cf:
					num = 3;
					continue;
					IL_0246:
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
						goto __obf_state_643_default;
			__obf_state_643_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterMatchHistoryInfo)(this)).OnStage));
				goto IL_0223;
			__obf_state_643_12:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).OnStage != 0)
				{
					goto __obf_state_643_1;
				}
				goto IL_0223;
			__obf_state_643_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleVtypeId));
				goto IL_00d9;
			__obf_state_643_3:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).TeamPosition != 0)
				{
					goto __obf_state_643_11;
				}
				goto IL_016b;
			__obf_state_643_2:
				if (_unknownFields != null)
				{
					goto __obf_state_643_14;
				}
				return;
			__obf_state_643_9:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).Score != 0)
				{
					goto __obf_state_643_5;
				}
				goto IL_02df;
			__obf_state_643_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterMatchHistoryInfo)(this)).TeamPosition));
				goto IL_016b;
			__obf_state_643_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterMatchHistoryInfo)(this)).IsMvp));
				goto IL_0107;
			__obf_state_643_4:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).IsMvp != 0)
				{
					goto __obf_state_643_0;
				}
				goto IL_0107;
			__obf_state_643_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterMatchHistoryInfo)(this)).IpId));
				goto IL_0160;
			__obf_state_643_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleStyleId));
				goto IL_0256;
			__obf_state_643_6:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleStyleId != 0)
				{
					goto __obf_state_643_10;
				}
				goto IL_0256;
			__obf_state_643_15:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).IpId != 0)
				{
					goto __obf_state_643_13;
				}
				goto IL_0160;
			__obf_state_643_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterMatchHistoryInfo)(this)).Score));
				goto IL_02df;
			__obf_state_643_default:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleVtypeId != 0)
				{
					goto __obf_state_643_8;
				}
				goto IL_00d9;
			__obf_state_643_14:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_016b:
				goto __obf_state_643_12;
			IL_0256:
				goto __obf_state_643_3;
			IL_0160:
				goto __obf_state_643_2;
			IL_00d9:
				goto __obf_state_643_6;
			IL_0107:
				goto __obf_state_643_15;
			IL_02df:
				goto __obf_state_643_4;
			IL_0223:
				goto __obf_state_643_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).TeamPosition != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00c8;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterMatchHistoryInfo)(this)).IsMvp));
					goto IL_02ee;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0106;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterMatchHistoryInfo)(this)).Score))));
					goto IL_01b4;
				case 6:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterMatchHistoryInfo)(this)).TeamPosition))));
					goto IL_00c8;
				case 9:
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleStyleId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0150;
				case 12:
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).OnStage != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00a5;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleStyleId));
					goto IL_0150;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterMatchHistoryInfo)(this)).IpId))));
					goto IL_0106;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterMatchHistoryInfo)(this)).OnStage));
					goto IL_00a5;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleVtypeId));
					goto IL_0262;
				case 15:
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).Score != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01b4;
				default:
					num2 = 0;
					if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleVtypeId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0262;
				case 2:
					{
						if (((ZoneCultivateCharacterMatchHistoryInfo)(this)).IsMvp != 0)
						{
							num = 13;
							continue;
						}
						goto IL_02ee;
					}
					IL_00c8:
					num = 12;
					continue;
					IL_0106:
					num = 6;
					continue;
					IL_0262:
					num = 9;
					continue;
					IL_00a5:
					num = 15;
					continue;
					IL_02ee:
					num = 10;
					continue;
					IL_0150:
					num = 7;
					continue;
					IL_01b4:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCharacterMatchHistoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_644_default;
			__obf_state_644_8:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(other)).Score != 0)
				{
					goto __obf_state_644_11;
				}
				goto IL_0228;
			__obf_state_644_2:
				((ZoneCultivateCharacterMatchHistoryInfo)(this)).IsMvp = (((ZoneCultivateCharacterMatchHistoryInfo)(other)).IsMvp);
				goto IL_0116;
			__obf_state_644_11:
				((ZoneCultivateCharacterMatchHistoryInfo)(this)).Score = (((ZoneCultivateCharacterMatchHistoryInfo)(other)).Score);
				goto IL_0228;
			__obf_state_644_10:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(other)).IpId != 0)
				{
					goto __obf_state_644_7;
				}
				goto IL_01f7;
			__obf_state_644_3:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(other)).OnStage != 0)
				{
					goto __obf_state_644_5;
				}
				goto IL_0202;
			__obf_state_644_1:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(other)).TeamPosition != 0)
				{
					goto __obf_state_644_9;
				}
				goto IL_00c2;
			__obf_state_644_7:
				((ZoneCultivateCharacterMatchHistoryInfo)(this)).IpId = (((ZoneCultivateCharacterMatchHistoryInfo)(other)).IpId);
				goto IL_01f7;
			__obf_state_644_5:
				((ZoneCultivateCharacterMatchHistoryInfo)(this)).OnStage = (((ZoneCultivateCharacterMatchHistoryInfo)(other)).OnStage);
				goto IL_0202;
			__obf_state_644_14:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(other)).IsMvp != 0)
				{
					goto __obf_state_644_2;
				}
				goto IL_0116;
			__obf_state_644_13:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(other)).BattleStyleId != 0)
				{
					goto __obf_state_644_4;
				}
				goto IL_00d8;
			__obf_state_644_9:
				((ZoneCultivateCharacterMatchHistoryInfo)(this)).TeamPosition = (((ZoneCultivateCharacterMatchHistoryInfo)(other)).TeamPosition);
				goto IL_00c2;
			__obf_state_644_default:
				if (((ZoneCultivateCharacterMatchHistoryInfo)(other)).BattleVtypeId != 0)
				{
					goto __obf_state_644_6;
				}
				goto IL_00cd;
			__obf_state_644_6:
				((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleVtypeId = (((ZoneCultivateCharacterMatchHistoryInfo)(other)).BattleVtypeId);
				goto IL_00cd;
			__obf_state_644_4:
				((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleStyleId = (((ZoneCultivateCharacterMatchHistoryInfo)(other)).BattleStyleId);
				goto IL_00d8;
			__obf_state_644_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01f7:
				goto __obf_state_644_0;
			IL_00cd:
				goto __obf_state_644_13;
			IL_00d8:
				goto __obf_state_644_1;
			IL_0116:
				goto __obf_state_644_10;
			IL_00c2:
				goto __obf_state_644_3;
			IL_0202:
				goto __obf_state_644_8;
			IL_0228:
				goto __obf_state_644_14;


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
					case 8:
						((ZoneCultivateCharacterMatchHistoryInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleStyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((ZoneCultivateCharacterMatchHistoryInfo)(this)).BattleVtypeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((ZoneCultivateCharacterMatchHistoryInfo)(this)).IsMvp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)16) ? 15 : 0);
						continue;
					case 9:
						num = ((num2 != (uint)8) ? 7 : 14);
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						((ZoneCultivateCharacterMatchHistoryInfo)(this)).TeamPosition = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)32) ? 1 : 16);
						continue;
					case 16:
						((ZoneCultivateCharacterMatchHistoryInfo)(this)).OnStage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 13 : 5);
						continue;
					case 5:
						if (num2 == (uint)56)
						{
							num = 8;
							continue;
						}
						goto IL_0076;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 12;
							continue;
						}
						return;
					case 2:
						num = ((num2 > (uint)(40)) ? 4 : 3);
						continue;
					case 1:
						if (num2 != (uint)(40))
						{
							goto IL_0076;
						}
						num = 17;
						continue;
					case 15:
						if (num2 != (uint)(24))
						{
							goto IL_0076;
						}
						num = 11;
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 9);
						continue;
					case 17:
						{
							((ZoneCultivateCharacterMatchHistoryInfo)(this)).Score = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0076:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}

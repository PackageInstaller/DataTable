namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScriptRewardPreviewMsg : IMessage<ZoneCultivateScriptRewardPreviewMsg>, IMessage, IEquatable<ZoneCultivateScriptRewardPreviewMsg>, IDeepCloneable<ZoneCultivateScriptRewardPreviewMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScriptRewardPreviewMsg> _parser = new MessageParser<ZoneCultivateScriptRewardPreviewMsg>(() => new ZoneCultivateScriptRewardPreviewMsg());

		private UnknownFieldSet _unknownFields;

		public const int RewardTypeListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_rewardTypeList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> rewardTypeList_ = new RepeatedField<int>();

		public const int ChessListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateScriptChessPreviewMsg> _repeated_chessList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateScriptChessPreviewMsg>)(ZoneCultivateScriptChessPreviewMsg.Parser));

		private readonly RepeatedField<ZoneCultivateScriptChessPreviewMsg> chessList_ = new RepeatedField<ZoneCultivateScriptChessPreviewMsg>();

		public const int CellBoxListFieldNumber = 3;

		private static readonly FieldCodec<ZoneCultivateScriptCellBoxPreviewMsg> _repeated_cellBoxList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<ZoneCultivateScriptCellBoxPreviewMsg>)(ZoneCultivateScriptCellBoxPreviewMsg.Parser));

		private readonly RepeatedField<ZoneCultivateScriptCellBoxPreviewMsg> cellBoxList_ = new RepeatedField<ZoneCultivateScriptCellBoxPreviewMsg>();

		public const int AchievementListFieldNumber = 4;

		private static readonly FieldCodec<ZoneCultivateScriptAchievementPreviewMsg> _repeated_achievementList_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<ZoneCultivateScriptAchievementPreviewMsg>)(ZoneCultivateScriptAchievementPreviewMsg.Parser));

		private readonly RepeatedField<ZoneCultivateScriptAchievementPreviewMsg> achievementList_ = new RepeatedField<ZoneCultivateScriptAchievementPreviewMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScriptRewardPreviewMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[123];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScriptRewardPreviewMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> RewardTypeList => rewardTypeList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateScriptChessPreviewMsg> ChessList => chessList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateScriptCellBoxPreviewMsg> CellBoxList => cellBoxList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateScriptAchievementPreviewMsg> AchievementList => achievementList_;

		[DebuggerNonUserCode]
		public ZoneCultivateScriptRewardPreviewMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptRewardPreviewMsg(ZoneCultivateScriptRewardPreviewMsg other)
			: this()
		{
			rewardTypeList_ = ((RepeatedField<int>)(other.rewardTypeList_)).Clone();
			chessList_ = ((RepeatedField<ZoneCultivateScriptChessPreviewMsg>)(other.chessList_)).Clone();
			cellBoxList_ = ((RepeatedField<ZoneCultivateScriptCellBoxPreviewMsg>)(other.cellBoxList_)).Clone();
			achievementList_ = ((RepeatedField<ZoneCultivateScriptAchievementPreviewMsg>)(other.achievementList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptRewardPreviewMsg Clone()
		{
			return new ZoneCultivateScriptRewardPreviewMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScriptRewardPreviewMsg)(this)).Equals((ZoneCultivateScriptRewardPreviewMsg)(other as ZoneCultivateScriptRewardPreviewMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScriptRewardPreviewMsg other)
		{
			int num = ((other != null) ? 0 : 5);
			while (true)
			{
				switch (num)
				{
				case 11:
					num = (((RepeatedField<ZoneCultivateScriptAchievementPreviewMsg>)(achievementList_)).Equals((RepeatedField<ZoneCultivateScriptAchievementPreviewMsg>)(other.achievementList_)) ? 3 : 7);
					break;
				case 1:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 9:
					num = ((!((RepeatedField<int>)(rewardTypeList_)).Equals((RepeatedField<int>)(other.rewardTypeList_))) ? 10 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = (((RepeatedField<ZoneCultivateScriptCellBoxPreviewMsg>)(cellBoxList_)).Equals((RepeatedField<ZoneCultivateScriptCellBoxPreviewMsg>)(other.cellBoxList_)) ? 11 : 1);
					break;
				case 4:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<ZoneCultivateScriptChessPreviewMsg>)(chessList_)).Equals((RepeatedField<ZoneCultivateScriptChessPreviewMsg>)(other.chessList_))) ? 8 : 6);
					break;
				case 0:
					num = ((other != this) ? 9 : 4);
					break;
				case 10:
					return (byte)(0) != 0;
				case 3:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= rewardTypeList_.GetHashCode();
					num2 ^= chessList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (cellBoxList_.GetHashCode()));
					num2 ^= achievementList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0016:
				num = 1;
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
				default:
					((RepeatedField<int>)(rewardTypeList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_rewardTypeList_codec));
					((RepeatedField<ZoneCultivateScriptChessPreviewMsg>)(chessList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateScriptChessPreviewMsg>)(_repeated_chessList_codec));
					((RepeatedField<ZoneCultivateScriptCellBoxPreviewMsg>)(cellBoxList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateScriptCellBoxPreviewMsg>)(_repeated_cellBoxList_codec));
					((RepeatedField<ZoneCultivateScriptAchievementPreviewMsg>)(achievementList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateScriptAchievementPreviewMsg>)(_repeated_achievementList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(rewardTypeList_)).CalculateSize((FieldCodec<int>)(_repeated_rewardTypeList_codec));
					num2 += ((RepeatedField<ZoneCultivateScriptChessPreviewMsg>)(chessList_)).CalculateSize((FieldCodec<ZoneCultivateScriptChessPreviewMsg>)(_repeated_chessList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateScriptCellBoxPreviewMsg>)(cellBoxList_)).CalculateSize((FieldCodec<ZoneCultivateScriptCellBoxPreviewMsg>)(_repeated_cellBoxList_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateScriptAchievementPreviewMsg>)(achievementList_)).CalculateSize((FieldCodec<ZoneCultivateScriptAchievementPreviewMsg>)(_repeated_achievementList_codec))));
					if (_unknownFields != null)
					{
						goto IL_00a6;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_00a6:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScriptRewardPreviewMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(rewardTypeList_)).Add((IEnumerable<int>)(other.rewardTypeList_));
				((RepeatedField<ZoneCultivateScriptChessPreviewMsg>)(chessList_)).Add((IEnumerable<ZoneCultivateScriptChessPreviewMsg>)(other.chessList_));
				((RepeatedField<ZoneCultivateScriptCellBoxPreviewMsg>)(cellBoxList_)).Add((IEnumerable<ZoneCultivateScriptCellBoxPreviewMsg>)(other.cellBoxList_));
				((RepeatedField<ZoneCultivateScriptAchievementPreviewMsg>)(achievementList_)).Add((IEnumerable<ZoneCultivateScriptAchievementPreviewMsg>)(other.achievementList_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((RepeatedField<ZoneCultivateScriptChessPreviewMsg>)(chessList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateScriptChessPreviewMsg>)(_repeated_chessList_codec));
						break;
					case 8:
						if (num2 == (uint)34)
						{
							num = 4;
							continue;
						}
						goto IL_006e;
					case 6:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 8 : 7);
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 5);
						continue;
					case 5:
						if (num2 != (uint)8)
						{
							num = 9;
							continue;
						}
						goto IL_00bf;
					case 9:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							goto IL_006e;
						}
						goto IL_00bf;
					case 2:
						num = ((num2 == (uint)18) ? 0 : 6);
						continue;
					case 10:
						((RepeatedField<int>)(rewardTypeList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_rewardTypeList_codec));
						break;
					case 7:
						((RepeatedField<ZoneCultivateScriptCellBoxPreviewMsg>)(cellBoxList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateScriptCellBoxPreviewMsg>)(_repeated_cellBoxList_codec));
						break;
					case 4:
						((RepeatedField<ZoneCultivateScriptAchievementPreviewMsg>)(achievementList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateScriptAchievementPreviewMsg>)(_repeated_achievementList_codec));
						break;
					case 3:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00bf:
						num = 10;
						continue;
						IL_006e:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}

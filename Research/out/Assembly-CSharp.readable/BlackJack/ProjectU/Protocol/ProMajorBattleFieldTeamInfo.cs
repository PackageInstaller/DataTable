using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMajorBattleFieldTeamInfo : IMessage<ProMajorBattleFieldTeamInfo>, IMessage, IEquatable<ProMajorBattleFieldTeamInfo>, IDeepCloneable<ProMajorBattleFieldTeamInfo>
{
	private static readonly MessageParser<ProMajorBattleFieldTeamInfo> _parser = new MessageParser<ProMajorBattleFieldTeamInfo>(() => new ProMajorBattleFieldTeamInfo());

	private UnknownFieldSet _unknownFields;

	public const int TeamIdFieldNumber = 1;

	private int TeamId_;

	public const int DeputyCharIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_DeputyCharIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> DeputyCharIds_ = new RepeatedField<int>();

	public const int IsDeployedFieldNumber = 3;

	private bool IsDeployed_;

	public const int GridIdFieldNumber = 4;

	private int GridId_;

	public const int ActionCountUsedFieldNumber = 5;

	private int ActionCountUsed_;

	public const int BattleWinCountFieldNumber = 6;

	private int BattleWinCount_;

	public const int BattleInfoFieldNumber = 7;

	private ProMajorBattleFieldTeamBattleInfo BattleInfo_;

	public const int ExtraMoveCostFieldNumber = 8;

	private int ExtraMoveCost_;

	public const int ExtraDailyActionCountFieldNumber = 9;

	private int ExtraDailyActionCount_;

	public const int LastReturnDayFieldNumber = 10;

	private int LastReturnDay_;

	public const int CharHpRemainPercentFieldNumber = 11;

	private static readonly MapField<int, int>.Codec _map_CharHpRemainPercent_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 90u);

	private readonly MapField<int, int> CharHpRemainPercent_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMajorBattleFieldTeamInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TeamId
	{
		get
		{
			return TeamId_;
		}
		set
		{
			TeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DeputyCharIds => DeputyCharIds_;

	[DebuggerNonUserCode]
	public bool IsDeployed
	{
		get
		{
			return IsDeployed_;
		}
		set
		{
			IsDeployed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridId
	{
		get
		{
			return GridId_;
		}
		set
		{
			GridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActionCountUsed
	{
		get
		{
			return ActionCountUsed_;
		}
		set
		{
			ActionCountUsed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleWinCount
	{
		get
		{
			return BattleWinCount_;
		}
		set
		{
			BattleWinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldTeamBattleInfo BattleInfo
	{
		get
		{
			return BattleInfo_;
		}
		set
		{
			BattleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraMoveCost
	{
		get
		{
			return ExtraMoveCost_;
		}
		set
		{
			ExtraMoveCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraDailyActionCount
	{
		get
		{
			return ExtraDailyActionCount_;
		}
		set
		{
			ExtraDailyActionCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastReturnDay
	{
		get
		{
			return LastReturnDay_;
		}
		set
		{
			LastReturnDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> CharHpRemainPercent => CharHpRemainPercent_;

	[DebuggerNonUserCode]
	public ProMajorBattleFieldTeamInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldTeamInfo(ProMajorBattleFieldTeamInfo p1)
		: this()
	{
		TeamId_ = p1.TeamId_;
		DeputyCharIds_ = p1.DeputyCharIds_.Clone();
		IsDeployed_ = p1.IsDeployed_;
		GridId_ = p1.GridId_;
		ActionCountUsed_ = p1.ActionCountUsed_;
		BattleWinCount_ = p1.BattleWinCount_;
		BattleInfo_ = ((p1.BattleInfo_ != null) ? p1.BattleInfo_.Clone() : null);
		ExtraMoveCost_ = p1.ExtraMoveCost_;
		ExtraDailyActionCount_ = p1.ExtraDailyActionCount_;
		LastReturnDay_ = p1.LastReturnDay_;
		CharHpRemainPercent_ = p1.CharHpRemainPercent_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldTeamInfo Clone()
	{
		return new ProMajorBattleFieldTeamInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMajorBattleFieldTeamInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMajorBattleFieldTeamInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TeamId != p1.TeamId)
		{
			return false;
		}
		if (!DeputyCharIds_.Equals(p1.DeputyCharIds_))
		{
			return false;
		}
		if (IsDeployed != p1.IsDeployed)
		{
			return false;
		}
		if (GridId != p1.GridId)
		{
			return false;
		}
		if (ActionCountUsed != p1.ActionCountUsed)
		{
			return false;
		}
		if (BattleWinCount != p1.BattleWinCount)
		{
			return false;
		}
		if (!object.Equals(BattleInfo, p1.BattleInfo))
		{
			return false;
		}
		if (ExtraMoveCost != p1.ExtraMoveCost)
		{
			return false;
		}
		if (ExtraDailyActionCount != p1.ExtraDailyActionCount)
		{
			return false;
		}
		if (LastReturnDay != p1.LastReturnDay)
		{
			return false;
		}
		if (!CharHpRemainPercent.Equals(p1.CharHpRemainPercent))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		num ^= DeputyCharIds_.GetHashCode();
		if (IsDeployed)
		{
			num ^= IsDeployed.GetHashCode();
		}
		if (GridId != 0)
		{
			num ^= GridId.GetHashCode();
		}
		if (ActionCountUsed != 0)
		{
			num ^= ActionCountUsed.GetHashCode();
		}
		if (BattleWinCount != 0)
		{
			num ^= BattleWinCount.GetHashCode();
		}
		if (BattleInfo_ != null)
		{
			num ^= BattleInfo.GetHashCode();
		}
		if (ExtraMoveCost != 0)
		{
			num ^= ExtraMoveCost.GetHashCode();
		}
		if (ExtraDailyActionCount != 0)
		{
			num ^= ExtraDailyActionCount.GetHashCode();
		}
		if (LastReturnDay != 0)
		{
			num ^= LastReturnDay.GetHashCode();
		}
		num ^= CharHpRemainPercent.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (TeamId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TeamId);
		}
		DeputyCharIds_.WriteTo(p1, _repeated_DeputyCharIds_codec);
		if (IsDeployed)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsDeployed);
		}
		if (GridId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GridId);
		}
		if (ActionCountUsed != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ActionCountUsed);
		}
		if (BattleWinCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleWinCount);
		}
		if (BattleInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(BattleInfo);
		}
		if (ExtraMoveCost != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ExtraMoveCost);
		}
		if (ExtraDailyActionCount != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ExtraDailyActionCount);
		}
		if (LastReturnDay != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(LastReturnDay);
		}
		CharHpRemainPercent_.WriteTo(p1, _map_CharHpRemainPercent_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		num += DeputyCharIds_.CalculateSize(_repeated_DeputyCharIds_codec);
		if (IsDeployed)
		{
			num += 2;
		}
		if (GridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridId);
		}
		if (ActionCountUsed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionCountUsed);
		}
		if (BattleWinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleWinCount);
		}
		if (BattleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleInfo);
		}
		if (ExtraMoveCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraMoveCost);
		}
		if (ExtraDailyActionCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraDailyActionCount);
		}
		if (LastReturnDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastReturnDay);
		}
		num += CharHpRemainPercent_.CalculateSize(_map_CharHpRemainPercent_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMajorBattleFieldTeamInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.TeamId != 0)
		{
			TeamId = p1.TeamId;
		}
		DeputyCharIds_.Add(p1.DeputyCharIds_);
		if (p1.IsDeployed)
		{
			IsDeployed = p1.IsDeployed;
		}
		if (p1.GridId != 0)
		{
			GridId = p1.GridId;
		}
		if (p1.ActionCountUsed != 0)
		{
			ActionCountUsed = p1.ActionCountUsed;
		}
		if (p1.BattleWinCount != 0)
		{
			BattleWinCount = p1.BattleWinCount;
		}
		if (p1.BattleInfo_ != null)
		{
			if (BattleInfo_ == null)
			{
				BattleInfo_ = new ProMajorBattleFieldTeamBattleInfo();
			}
			BattleInfo.MergeFrom(p1.BattleInfo);
		}
		if (p1.ExtraMoveCost != 0)
		{
			ExtraMoveCost = p1.ExtraMoveCost;
		}
		if (p1.ExtraDailyActionCount != 0)
		{
			ExtraDailyActionCount = p1.ExtraDailyActionCount;
		}
		if (p1.LastReturnDay != 0)
		{
			LastReturnDay = p1.LastReturnDay;
		}
		CharHpRemainPercent_.Add(p1.CharHpRemainPercent_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				TeamId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				DeputyCharIds_.AddEntriesFrom(p1, _repeated_DeputyCharIds_codec);
				break;
			case 24u:
				IsDeployed = p1.ReadBool();
				break;
			case 32u:
				GridId = p1.ReadInt32();
				break;
			case 40u:
				ActionCountUsed = p1.ReadInt32();
				break;
			case 48u:
				BattleWinCount = p1.ReadInt32();
				break;
			case 58u:
				if (BattleInfo_ == null)
				{
					BattleInfo_ = new ProMajorBattleFieldTeamBattleInfo();
				}
				p1.ReadMessage(BattleInfo_);
				break;
			case 64u:
				ExtraMoveCost = p1.ReadInt32();
				break;
			case 72u:
				ExtraDailyActionCount = p1.ReadInt32();
				break;
			case 80u:
				LastReturnDay = p1.ReadInt32();
				break;
			case 90u:
				CharHpRemainPercent_.AddEntriesFrom(p1, _map_CharHpRemainPercent_codec);
				break;
			}
		}
	}
}

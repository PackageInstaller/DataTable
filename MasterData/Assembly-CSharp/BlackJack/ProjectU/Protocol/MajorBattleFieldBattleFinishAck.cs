using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MajorBattleFieldBattleFinishAck : IMessage<MajorBattleFieldBattleFinishAck>, IMessage, IEquatable<MajorBattleFieldBattleFinishAck>, IDeepCloneable<MajorBattleFieldBattleFinishAck>
{
	private static readonly MessageParser<MajorBattleFieldBattleFinishAck> _parser = new MessageParser<MajorBattleFieldBattleFinishAck>(() => new MajorBattleFieldBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int TeamIdFieldNumber = 3;

	private int TeamId_;

	public const int CompletedAchievementIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CompletedAchievementIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CompletedAchievementIds_ = new RepeatedField<int>();

	public const int BattleSupplyDeltaFieldNumber = 5;

	private int BattleSupplyDelta_;

	public const int CharHpRemainPercentFieldNumber = 6;

	private static readonly MapField<int, int>.Codec _map_CharHpRemainPercent_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<int, int> CharHpRemainPercent_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<MajorBattleFieldBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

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
	public RepeatedField<int> CompletedAchievementIds => CompletedAchievementIds_;

	[DebuggerNonUserCode]
	public int BattleSupplyDelta
	{
		get
		{
			return BattleSupplyDelta_;
		}
		set
		{
			BattleSupplyDelta_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> CharHpRemainPercent => CharHpRemainPercent_;

	[DebuggerNonUserCode]
	public MajorBattleFieldBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldBattleFinishAck(MajorBattleFieldBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		TeamId_ = p1.TeamId_;
		CompletedAchievementIds_ = p1.CompletedAchievementIds_.Clone();
		BattleSupplyDelta_ = p1.BattleSupplyDelta_;
		CharHpRemainPercent_ = p1.CharHpRemainPercent_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldBattleFinishAck Clone()
	{
		return new MajorBattleFieldBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MajorBattleFieldBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MajorBattleFieldBattleFinishAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (TeamId != p1.TeamId)
		{
			return false;
		}
		if (!CompletedAchievementIds_.Equals(p1.CompletedAchievementIds_))
		{
			return false;
		}
		if (BattleSupplyDelta != p1.BattleSupplyDelta)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		num ^= CompletedAchievementIds_.GetHashCode();
		if (BattleSupplyDelta != 0)
		{
			num ^= BattleSupplyDelta.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (TeamId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TeamId);
		}
		CompletedAchievementIds_.WriteTo(p1, _repeated_CompletedAchievementIds_codec);
		if (BattleSupplyDelta != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleSupplyDelta);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		num += CompletedAchievementIds_.CalculateSize(_repeated_CompletedAchievementIds_codec);
		if (BattleSupplyDelta != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSupplyDelta);
		}
		num += CharHpRemainPercent_.CalculateSize(_map_CharHpRemainPercent_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MajorBattleFieldBattleFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.TeamId != 0)
			{
				TeamId = p1.TeamId;
			}
			CompletedAchievementIds_.Add(p1.CompletedAchievementIds_);
			if (p1.BattleSupplyDelta != 0)
			{
				BattleSupplyDelta = p1.BattleSupplyDelta;
			}
			CharHpRemainPercent_.Add(p1.CharHpRemainPercent_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				TeamId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				CompletedAchievementIds_.AddEntriesFrom(p1, _repeated_CompletedAchievementIds_codec);
				break;
			case 40u:
				BattleSupplyDelta = p1.ReadInt32();
				break;
			case 50u:
				CharHpRemainPercent_.AddEntriesFrom(p1, _map_CharHpRemainPercent_codec);
				break;
			}
		}
	}
}

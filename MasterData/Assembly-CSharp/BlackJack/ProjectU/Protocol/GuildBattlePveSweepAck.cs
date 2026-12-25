using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattlePveSweepAck : IMessage<GuildBattlePveSweepAck>, IMessage, IEquatable<GuildBattlePveSweepAck>, IDeepCloneable<GuildBattlePveSweepAck>
{
	private static readonly MessageParser<GuildBattlePveSweepAck> _parser = new MessageParser<GuildBattlePveSweepAck>(() => new GuildBattlePveSweepAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LibraryIdFieldNumber = 2;

	private int LibraryId_;

	public const int LevelGroupIdFieldNumber = 3;

	private int LevelGroupId_;

	public const int TeamIndexFieldNumber = 4;

	private int TeamIndex_;

	public const int ScoreFieldNumber = 5;

	private int Score_;

	public const int RewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattlePveSweepAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(43);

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
	public int LibraryId
	{
		get
		{
			return LibraryId_;
		}
		set
		{
			LibraryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelGroupId
	{
		get
		{
			return LevelGroupId_;
		}
		set
		{
			LevelGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamIndex
	{
		get
		{
			return TeamIndex_;
		}
		set
		{
			TeamIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public GuildBattlePveSweepAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattlePveSweepAck(GuildBattlePveSweepAck p1)
		: this()
	{
		Result_ = p1.Result_;
		LibraryId_ = p1.LibraryId_;
		LevelGroupId_ = p1.LevelGroupId_;
		TeamIndex_ = p1.TeamIndex_;
		Score_ = p1.Score_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattlePveSweepAck Clone()
	{
		return new GuildBattlePveSweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattlePveSweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattlePveSweepAck p1)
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
		if (LibraryId != p1.LibraryId)
		{
			return false;
		}
		if (LevelGroupId != p1.LevelGroupId)
		{
			return false;
		}
		if (TeamIndex != p1.TeamIndex)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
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
		if (LibraryId != 0)
		{
			num ^= LibraryId.GetHashCode();
		}
		if (LevelGroupId != 0)
		{
			num ^= LevelGroupId.GetHashCode();
		}
		if (TeamIndex != 0)
		{
			num ^= TeamIndex.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (LibraryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LibraryId);
		}
		if (LevelGroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelGroupId);
		}
		if (TeamIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TeamIndex);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Score);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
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
		if (LibraryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LibraryId);
		}
		if (LevelGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGroupId);
		}
		if (TeamIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamIndex);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattlePveSweepAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.LibraryId != 0)
			{
				LibraryId = p1.LibraryId;
			}
			if (p1.LevelGroupId != 0)
			{
				LevelGroupId = p1.LevelGroupId;
			}
			if (p1.TeamIndex != 0)
			{
				TeamIndex = p1.TeamIndex;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			Rewards_.Add(p1.Rewards_);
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
				LibraryId = p1.ReadInt32();
				break;
			case 24u:
				LevelGroupId = p1.ReadInt32();
				break;
			case 32u:
				TeamIndex = p1.ReadInt32();
				break;
			case 40u:
				Score = p1.ReadInt32();
				break;
			case 50u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}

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
	public GuildBattlePveSweepAck(GuildBattlePveSweepAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LibraryId_ = _1.LibraryId_;
		LevelGroupId_ = _1.LevelGroupId_;
		TeamIndex_ = _1.TeamIndex_;
		Score_ = _1.Score_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattlePveSweepAck Clone()
	{
		return new GuildBattlePveSweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattlePveSweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattlePveSweepAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (LibraryId != _1.LibraryId)
		{
			return false;
		}
		if (LevelGroupId != _1.LevelGroupId)
		{
			return false;
		}
		if (TeamIndex != _1.TeamIndex)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (LibraryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LibraryId);
		}
		if (LevelGroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelGroupId);
		}
		if (TeamIndex != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TeamIndex);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Score);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(GuildBattlePveSweepAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.LibraryId != 0)
			{
				LibraryId = _1.LibraryId;
			}
			if (_1.LevelGroupId != 0)
			{
				LevelGroupId = _1.LevelGroupId;
			}
			if (_1.TeamIndex != 0)
			{
				TeamIndex = _1.TeamIndex;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			Rewards_.Add(_1.Rewards_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				LibraryId = _1.ReadInt32();
				break;
			case 24u:
				LevelGroupId = _1.ReadInt32();
				break;
			case 32u:
				TeamIndex = _1.ReadInt32();
				break;
			case 40u:
				Score = _1.ReadInt32();
				break;
			case 50u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattlePveFinishReq : IMessage<GuildBattlePveFinishReq>, IMessage, IEquatable<GuildBattlePveFinishReq>, IDeepCloneable<GuildBattlePveFinishReq>
{
	private static readonly MessageParser<GuildBattlePveFinishReq> _parser = new MessageParser<GuildBattlePveFinishReq>(() => new GuildBattlePveFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int LibraryIdFieldNumber = 1;

	private int LibraryId_;

	public const int TeamIndexFieldNumber = 2;

	private int TeamIndex_;

	public const int RecordFieldNumber = 3;

	private ProBattleRecord Record_;

	public const int StatisticsInfoFieldNumber = 4;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattlePveFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ProBattleRecord Record
	{
		get
		{
			return Record_;
		}
		set
		{
			Record_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleStatisticsInfo StatisticsInfo
	{
		get
		{
			return StatisticsInfo_;
		}
		set
		{
			StatisticsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattlePveFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattlePveFinishReq(GuildBattlePveFinishReq _1)
		: this()
	{
		LibraryId_ = _1.LibraryId_;
		TeamIndex_ = _1.TeamIndex_;
		Record_ = ((_1.Record_ != null) ? _1.Record_.Clone() : null);
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattlePveFinishReq Clone()
	{
		return new GuildBattlePveFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattlePveFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattlePveFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LibraryId != _1.LibraryId)
		{
			return false;
		}
		if (TeamIndex != _1.TeamIndex)
		{
			return false;
		}
		if (!object.Equals(Record, _1.Record))
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, _1.StatisticsInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LibraryId != 0)
		{
			num ^= LibraryId.GetHashCode();
		}
		if (TeamIndex != 0)
		{
			num ^= TeamIndex.GetHashCode();
		}
		if (Record_ != null)
		{
			num ^= Record.GetHashCode();
		}
		if (StatisticsInfo_ != null)
		{
			num ^= StatisticsInfo.GetHashCode();
		}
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
		if (LibraryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LibraryId);
		}
		if (TeamIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TeamIndex);
		}
		if (Record_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Record);
		}
		if (StatisticsInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(StatisticsInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LibraryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LibraryId);
		}
		if (TeamIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamIndex);
		}
		if (Record_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Record);
		}
		if (StatisticsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatisticsInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattlePveFinishReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.LibraryId != 0)
		{
			LibraryId = _1.LibraryId;
		}
		if (_1.TeamIndex != 0)
		{
			TeamIndex = _1.TeamIndex;
		}
		if (_1.Record_ != null)
		{
			if (Record_ == null)
			{
				Record_ = new ProBattleRecord();
			}
			Record.MergeFrom(_1.Record);
		}
		if (_1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(_1.StatisticsInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				LibraryId = _1.ReadInt32();
				break;
			case 16u:
				TeamIndex = _1.ReadInt32();
				break;
			case 26u:
				if (Record_ == null)
				{
					Record_ = new ProBattleRecord();
				}
				_1.ReadMessage(Record_);
				break;
			case 34u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				_1.ReadMessage(StatisticsInfo_);
				break;
			}
		}
	}
}

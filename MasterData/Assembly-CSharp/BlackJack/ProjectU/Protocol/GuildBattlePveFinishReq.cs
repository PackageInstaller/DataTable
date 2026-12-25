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
	public GuildBattlePveFinishReq(GuildBattlePveFinishReq p1)
		: this()
	{
		LibraryId_ = p1.LibraryId_;
		TeamIndex_ = p1.TeamIndex_;
		Record_ = ((p1.Record_ != null) ? p1.Record_.Clone() : null);
		StatisticsInfo_ = ((p1.StatisticsInfo_ != null) ? p1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattlePveFinishReq Clone()
	{
		return new GuildBattlePveFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattlePveFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattlePveFinishReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LibraryId != p1.LibraryId)
		{
			return false;
		}
		if (TeamIndex != p1.TeamIndex)
		{
			return false;
		}
		if (!object.Equals(Record, p1.Record))
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, p1.StatisticsInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (LibraryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LibraryId);
		}
		if (TeamIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TeamIndex);
		}
		if (Record_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(Record);
		}
		if (StatisticsInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(StatisticsInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(GuildBattlePveFinishReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.LibraryId != 0)
		{
			LibraryId = p1.LibraryId;
		}
		if (p1.TeamIndex != 0)
		{
			TeamIndex = p1.TeamIndex;
		}
		if (p1.Record_ != null)
		{
			if (Record_ == null)
			{
				Record_ = new ProBattleRecord();
			}
			Record.MergeFrom(p1.Record);
		}
		if (p1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(p1.StatisticsInfo);
		}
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
				LibraryId = p1.ReadInt32();
				break;
			case 16u:
				TeamIndex = p1.ReadInt32();
				break;
			case 26u:
				if (Record_ == null)
				{
					Record_ = new ProBattleRecord();
				}
				p1.ReadMessage(Record_);
				break;
			case 34u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				p1.ReadMessage(StatisticsInfo_);
				break;
			}
		}
	}
}

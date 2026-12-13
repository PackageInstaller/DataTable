using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleRecordGDTribulationExtraInfo : IMessage<ProBattleRecordGDTribulationExtraInfo>, IMessage, IEquatable<ProBattleRecordGDTribulationExtraInfo>, IDeepCloneable<ProBattleRecordGDTribulationExtraInfo>
{
	private static readonly MessageParser<ProBattleRecordGDTribulationExtraInfo> _parser = new MessageParser<ProBattleRecordGDTribulationExtraInfo>(() => new ProBattleRecordGDTribulationExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int LeaderCharIdFieldNumber = 3;

	private int LeaderCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleRecordGDTribulationExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(57);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeaderCharId
	{
		get
		{
			return LeaderCharId_;
		}
		set
		{
			LeaderCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleRecordGDTribulationExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleRecordGDTribulationExtraInfo(ProBattleRecordGDTribulationExtraInfo _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		LevelId_ = _1.LevelId_;
		LeaderCharId_ = _1.LeaderCharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecordGDTribulationExtraInfo Clone()
	{
		return new ProBattleRecordGDTribulationExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleRecordGDTribulationExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecordGDTribulationExtraInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (LeaderCharId != _1.LeaderCharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (LeaderCharId != 0)
		{
			num ^= LeaderCharId.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (LeaderCharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LeaderCharId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (LeaderCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeaderCharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleRecordGDTribulationExtraInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.LeaderCharId != 0)
			{
				LeaderCharId = _1.LeaderCharId;
			}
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
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				LevelId = _1.ReadInt32();
				break;
			case 24u:
				LeaderCharId = _1.ReadInt32();
				break;
			}
		}
	}
}

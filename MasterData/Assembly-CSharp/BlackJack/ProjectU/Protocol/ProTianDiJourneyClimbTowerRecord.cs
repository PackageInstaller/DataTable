using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyClimbTowerRecord : IMessage<ProTianDiJourneyClimbTowerRecord>, IMessage, IEquatable<ProTianDiJourneyClimbTowerRecord>, IDeepCloneable<ProTianDiJourneyClimbTowerRecord>
{
	private static readonly MessageParser<ProTianDiJourneyClimbTowerRecord> _parser = new MessageParser<ProTianDiJourneyClimbTowerRecord>(() => new ProTianDiJourneyClimbTowerRecord());

	private UnknownFieldSet _unknownFields;

	public const int TowerIdFieldNumber = 1;

	private int TowerId_;

	public const int MaxDifficultyFieldNumber = 2;

	private int MaxDifficulty_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyClimbTowerRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TowerId
	{
		get
		{
			return TowerId_;
		}
		set
		{
			TowerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxDifficulty
	{
		get
		{
			return MaxDifficulty_;
		}
		set
		{
			MaxDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyClimbTowerRecord()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyClimbTowerRecord(ProTianDiJourneyClimbTowerRecord _1)
		: this()
	{
		TowerId_ = _1.TowerId_;
		MaxDifficulty_ = _1.MaxDifficulty_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyClimbTowerRecord Clone()
	{
		return new ProTianDiJourneyClimbTowerRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyClimbTowerRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyClimbTowerRecord _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TowerId != _1.TowerId)
		{
			return false;
		}
		if (MaxDifficulty != _1.MaxDifficulty)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TowerId != 0)
		{
			num ^= TowerId.GetHashCode();
		}
		if (MaxDifficulty != 0)
		{
			num ^= MaxDifficulty.GetHashCode();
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
		if (TowerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TowerId);
		}
		if (MaxDifficulty != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MaxDifficulty);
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
		if (TowerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerId);
		}
		if (MaxDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxDifficulty);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyClimbTowerRecord _1)
	{
		if (_1 != null)
		{
			if (_1.TowerId != 0)
			{
				TowerId = _1.TowerId;
			}
			if (_1.MaxDifficulty != 0)
			{
				MaxDifficulty = _1.MaxDifficulty;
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
				TowerId = _1.ReadInt32();
				break;
			case 16u:
				MaxDifficulty = _1.ReadInt32();
				break;
			}
		}
	}
}

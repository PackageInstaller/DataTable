using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo : IMessage<ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo>, IMessage, IEquatable<ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo>, IDeepCloneable<ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo>
{
	private static readonly MessageParser<ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo> _parser = new MessageParser<ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo>(() => new ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BelongGameIdFieldNumber = 3;

	private int BelongGameId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BelongGameId
	{
		get
		{
			return BelongGameId_;
		}
		set
		{
			BelongGameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo(ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BelongGameId_ = _1.BelongGameId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo Clone()
	{
		return new ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (BelongGameId != _1.BelongGameId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (BelongGameId != 0)
		{
			num ^= BelongGameId.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BelongGameId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BelongGameId);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (BelongGameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BelongGameId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BelongGameId != 0)
			{
				BelongGameId = _1.BelongGameId;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				BelongGameId = _1.ReadInt32();
				break;
			}
		}
	}
}

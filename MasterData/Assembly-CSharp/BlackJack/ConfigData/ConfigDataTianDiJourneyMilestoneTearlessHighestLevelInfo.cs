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
	public ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo(ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BelongGameId_ = p1.BelongGameId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo Clone()
	{
		return new ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (BelongGameId != p1.BelongGameId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (BelongGameId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BelongGameId);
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
	public void MergeFrom(ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BelongGameId != 0)
			{
				BelongGameId = p1.BelongGameId;
			}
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				BelongGameId = p1.ReadInt32();
				break;
			}
		}
	}
}

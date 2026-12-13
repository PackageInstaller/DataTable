using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterCollectRewardInfo : IMessage<ConfigDataCharacterCollectRewardInfo>, IMessage, IEquatable<ConfigDataCharacterCollectRewardInfo>, IDeepCloneable<ConfigDataCharacterCollectRewardInfo>
{
	private static readonly MessageParser<ConfigDataCharacterCollectRewardInfo> _parser = new MessageParser<ConfigDataCharacterCollectRewardInfo>(() => new ConfigDataCharacterCollectRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DropRewardFieldNumber = 3;

	private int DropReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterCollectRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterCollectRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DropReward
	{
		get
		{
			return DropReward_;
		}
		set
		{
			DropReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterCollectRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterCollectRewardInfo(ConfigDataCharacterCollectRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DropReward_ = _1.DropReward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterCollectRewardInfo Clone()
	{
		return new ConfigDataCharacterCollectRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterCollectRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterCollectRewardInfo _1)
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
		if (DropReward != _1.DropReward)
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
		if (DropReward != 0)
		{
			num ^= DropReward.GetHashCode();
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
		if (DropReward != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DropReward);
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
		if (DropReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropReward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterCollectRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.DropReward != 0)
			{
				DropReward = _1.DropReward;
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
				DropReward = _1.ReadInt32();
				break;
			}
		}
	}
}

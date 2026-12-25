using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaTreasureBoxSectionInfo : IMessage<ConfigDataUnrealSeaTreasureBoxSectionInfo>, IMessage, IEquatable<ConfigDataUnrealSeaTreasureBoxSectionInfo>, IDeepCloneable<ConfigDataUnrealSeaTreasureBoxSectionInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaTreasureBoxSectionInfo> _parser = new MessageParser<ConfigDataUnrealSeaTreasureBoxSectionInfo>(() => new ConfigDataUnrealSeaTreasureBoxSectionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardDropIdFieldNumber = 3;

	private int RewardDropId_;

	public ConfigDataUnrealSeaInfo Belong { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaTreasureBoxSectionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaTreasureBoxSectionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RewardDropId
	{
		get
		{
			return RewardDropId_;
		}
		set
		{
			RewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaTreasureBoxSectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaTreasureBoxSectionInfo(ConfigDataUnrealSeaTreasureBoxSectionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RewardDropId_ = p1.RewardDropId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaTreasureBoxSectionInfo Clone()
	{
		return new ConfigDataUnrealSeaTreasureBoxSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaTreasureBoxSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaTreasureBoxSectionInfo p1)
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
		if (RewardDropId != p1.RewardDropId)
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
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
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
		if (RewardDropId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RewardDropId);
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
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaTreasureBoxSectionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.RewardDropId != 0)
			{
				RewardDropId = p1.RewardDropId;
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
				RewardDropId = p1.ReadInt32();
				break;
			}
		}
	}
}

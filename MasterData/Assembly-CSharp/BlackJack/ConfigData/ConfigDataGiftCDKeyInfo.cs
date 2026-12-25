using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGiftCDKeyInfo : IMessage<ConfigDataGiftCDKeyInfo>, IMessage, IEquatable<ConfigDataGiftCDKeyInfo>, IDeepCloneable<ConfigDataGiftCDKeyInfo>
{
	private static readonly MessageParser<ConfigDataGiftCDKeyInfo> _parser = new MessageParser<ConfigDataGiftCDKeyInfo>(() => new ConfigDataGiftCDKeyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int RankRewardMailTemplateIdFieldNumber = 4;

	private int RankRewardMailTemplateId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGiftCDKeyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGiftCDKeyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int RankRewardMailTemplateId
	{
		get
		{
			return RankRewardMailTemplateId_;
		}
		set
		{
			RankRewardMailTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGiftCDKeyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGiftCDKeyInfo(ConfigDataGiftCDKeyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		RankRewardMailTemplateId_ = p1.RankRewardMailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGiftCDKeyInfo Clone()
	{
		return new ConfigDataGiftCDKeyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGiftCDKeyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGiftCDKeyInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (RankRewardMailTemplateId != p1.RankRewardMailTemplateId)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (RankRewardMailTemplateId != 0)
		{
			num ^= RankRewardMailTemplateId.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (RankRewardMailTemplateId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RankRewardMailTemplateId);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (RankRewardMailTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankRewardMailTemplateId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGiftCDKeyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.RankRewardMailTemplateId != 0)
			{
				RankRewardMailTemplateId = p1.RankRewardMailTemplateId;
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 32u:
				RankRewardMailTemplateId = p1.ReadInt32();
				break;
			}
		}
	}
}

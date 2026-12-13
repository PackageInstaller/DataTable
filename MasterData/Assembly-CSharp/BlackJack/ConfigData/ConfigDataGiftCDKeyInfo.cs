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
	public ConfigDataGiftCDKeyInfo(ConfigDataGiftCDKeyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		RankRewardMailTemplateId_ = _1.RankRewardMailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGiftCDKeyInfo Clone()
	{
		return new ConfigDataGiftCDKeyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGiftCDKeyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGiftCDKeyInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (RankRewardMailTemplateId != _1.RankRewardMailTemplateId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (RankRewardMailTemplateId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RankRewardMailTemplateId);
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
	public void MergeFrom(ConfigDataGiftCDKeyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.RankRewardMailTemplateId != 0)
			{
				RankRewardMailTemplateId = _1.RankRewardMailTemplateId;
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
			case 26u:
				Name = string.Intern(_1.ReadString());
				break;
			case 32u:
				RankRewardMailTemplateId = _1.ReadInt32();
				break;
			}
		}
	}
}

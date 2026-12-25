using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterTopLvFixInfo : IMessage<ConfigDataCharacterTopLvFixInfo>, IMessage, IEquatable<ConfigDataCharacterTopLvFixInfo>, IDeepCloneable<ConfigDataCharacterTopLvFixInfo>
{
	private static readonly MessageParser<ConfigDataCharacterTopLvFixInfo> _parser = new MessageParser<ConfigDataCharacterTopLvFixInfo>(() => new ConfigDataCharacterTopLvFixInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FixPropertyGroupIdFieldNumber = 3;

	private int FixPropertyGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterTopLvFixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterTopLvFixInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FixPropertyGroupId
	{
		get
		{
			return FixPropertyGroupId_;
		}
		set
		{
			FixPropertyGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterTopLvFixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterTopLvFixInfo(ConfigDataCharacterTopLvFixInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FixPropertyGroupId_ = p1.FixPropertyGroupId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterTopLvFixInfo Clone()
	{
		return new ConfigDataCharacterTopLvFixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterTopLvFixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterTopLvFixInfo p1)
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
		if (FixPropertyGroupId != p1.FixPropertyGroupId)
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
		if (FixPropertyGroupId != 0)
		{
			num ^= FixPropertyGroupId.GetHashCode();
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
		if (FixPropertyGroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FixPropertyGroupId);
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
		if (FixPropertyGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FixPropertyGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterTopLvFixInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.FixPropertyGroupId != 0)
			{
				FixPropertyGroupId = p1.FixPropertyGroupId;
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
				FixPropertyGroupId = p1.ReadInt32();
				break;
			}
		}
	}
}

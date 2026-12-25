using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaBattleTypeToBanpickGroupInfo : IMessage<ConfigDataPeakArenaBattleTypeToBanpickGroupInfo>, IMessage, IEquatable<ConfigDataPeakArenaBattleTypeToBanpickGroupInfo>, IDeepCloneable<ConfigDataPeakArenaBattleTypeToBanpickGroupInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaBattleTypeToBanpickGroupInfo> _parser = new MessageParser<ConfigDataPeakArenaBattleTypeToBanpickGroupInfo>(() => new ConfigDataPeakArenaBattleTypeToBanpickGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupFieldNumber = 3;

	private int Group_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaBattleTypeToBanpickGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaBattleTypeToBanpickGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBattleTypeToBanpickGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBattleTypeToBanpickGroupInfo(ConfigDataPeakArenaBattleTypeToBanpickGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Group_ = p1.Group_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBattleTypeToBanpickGroupInfo Clone()
	{
		return new ConfigDataPeakArenaBattleTypeToBanpickGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaBattleTypeToBanpickGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaBattleTypeToBanpickGroupInfo p1)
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
		if (Group != p1.Group)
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
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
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
		if (Group != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Group);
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
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaBattleTypeToBanpickGroupInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Group != 0)
			{
				Group = p1.Group;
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
				Group = p1.ReadInt32();
				break;
			}
		}
	}
}

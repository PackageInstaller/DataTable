using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldMapInfo : IMessage<ConfigDataMajorBattleFieldMapInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldMapInfo>, IDeepCloneable<ConfigDataMajorBattleFieldMapInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldMapInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldMapInfo>(() => new ConfigDataMajorBattleFieldMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int HomeGridIdFieldNumber = 3;

	private int HomeGridId_;

	public const int TargetGridIdFieldNumber = 4;

	private int TargetGridId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldMapInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int HomeGridId
	{
		get
		{
			return HomeGridId_;
		}
		set
		{
			HomeGridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetGridId
	{
		get
		{
			return TargetGridId_;
		}
		set
		{
			TargetGridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldMapInfo(ConfigDataMajorBattleFieldMapInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		HomeGridId_ = p1.HomeGridId_;
		TargetGridId_ = p1.TargetGridId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldMapInfo Clone()
	{
		return new ConfigDataMajorBattleFieldMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldMapInfo p1)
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
		if (HomeGridId != p1.HomeGridId)
		{
			return false;
		}
		if (TargetGridId != p1.TargetGridId)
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
		if (HomeGridId != 0)
		{
			num ^= HomeGridId.GetHashCode();
		}
		if (TargetGridId != 0)
		{
			num ^= TargetGridId.GetHashCode();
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
		if (HomeGridId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HomeGridId);
		}
		if (TargetGridId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TargetGridId);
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
		if (HomeGridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HomeGridId);
		}
		if (TargetGridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetGridId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldMapInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.HomeGridId != 0)
			{
				HomeGridId = p1.HomeGridId;
			}
			if (p1.TargetGridId != 0)
			{
				TargetGridId = p1.TargetGridId;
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
				HomeGridId = p1.ReadInt32();
				break;
			case 32u:
				TargetGridId = p1.ReadInt32();
				break;
			}
		}
	}
}

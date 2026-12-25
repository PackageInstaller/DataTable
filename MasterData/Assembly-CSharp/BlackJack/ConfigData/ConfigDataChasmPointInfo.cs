using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataChasmPointInfo : IMessage<ConfigDataChasmPointInfo>, IMessage, IEquatable<ConfigDataChasmPointInfo>, IDeepCloneable<ConfigDataChasmPointInfo>
{
	private static readonly MessageParser<ConfigDataChasmPointInfo> _parser = new MessageParser<ConfigDataChasmPointInfo>(() => new ConfigDataChasmPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SystemPointFieldNumber = 3;

	private int SystemPoint_;

	public const int PlayerPointFieldNumber = 4;

	private string PlayerPoint_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataChasmPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataChasmPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SystemPoint
	{
		get
		{
			return SystemPoint_;
		}
		set
		{
			SystemPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PlayerPoint
	{
		get
		{
			return PlayerPoint_;
		}
		set
		{
			PlayerPoint_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmPointInfo(ConfigDataChasmPointInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SystemPoint_ = p1.SystemPoint_;
		PlayerPoint_ = p1.PlayerPoint_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmPointInfo Clone()
	{
		return new ConfigDataChasmPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataChasmPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataChasmPointInfo p1)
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
		if (SystemPoint != p1.SystemPoint)
		{
			return false;
		}
		if (PlayerPoint != p1.PlayerPoint)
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
		if (SystemPoint != 0)
		{
			num ^= SystemPoint.GetHashCode();
		}
		if (PlayerPoint.Length != 0)
		{
			num ^= PlayerPoint.GetHashCode();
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
		if (SystemPoint != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SystemPoint);
		}
		if (PlayerPoint.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(PlayerPoint);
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
		if (SystemPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SystemPoint);
		}
		if (PlayerPoint.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerPoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataChasmPointInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SystemPoint != 0)
			{
				SystemPoint = p1.SystemPoint;
			}
			if (p1.PlayerPoint.Length != 0)
			{
				PlayerPoint = p1.PlayerPoint;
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
				SystemPoint = p1.ReadInt32();
				break;
			case 34u:
				PlayerPoint = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}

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
	public ConfigDataChasmPointInfo(ConfigDataChasmPointInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SystemPoint_ = _1.SystemPoint_;
		PlayerPoint_ = _1.PlayerPoint_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmPointInfo Clone()
	{
		return new ConfigDataChasmPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataChasmPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataChasmPointInfo _1)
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
		if (SystemPoint != _1.SystemPoint)
		{
			return false;
		}
		if (PlayerPoint != _1.PlayerPoint)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SystemPoint != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SystemPoint);
		}
		if (PlayerPoint.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(PlayerPoint);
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
	public void MergeFrom(ConfigDataChasmPointInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SystemPoint != 0)
			{
				SystemPoint = _1.SystemPoint;
			}
			if (_1.PlayerPoint.Length != 0)
			{
				PlayerPoint = _1.PlayerPoint;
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
				SystemPoint = _1.ReadInt32();
				break;
			case 34u:
				PlayerPoint = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}

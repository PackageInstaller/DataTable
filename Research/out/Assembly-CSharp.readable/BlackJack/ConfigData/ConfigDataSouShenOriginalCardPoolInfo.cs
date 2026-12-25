using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenOriginalCardPoolInfo : IMessage<ConfigDataSouShenOriginalCardPoolInfo>, IMessage, IEquatable<ConfigDataSouShenOriginalCardPoolInfo>, IDeepCloneable<ConfigDataSouShenOriginalCardPoolInfo>
{
	private static readonly MessageParser<ConfigDataSouShenOriginalCardPoolInfo> _parser = new MessageParser<ConfigDataSouShenOriginalCardPoolInfo>(() => new ConfigDataSouShenOriginalCardPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PoolIdFieldNumber = 3;

	private int PoolId_;

	public const int OriginalCardIdFieldNumber = 4;

	private int OriginalCardId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenOriginalCardPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenOriginalCardPoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OriginalCardId
	{
		get
		{
			return OriginalCardId_;
		}
		set
		{
			OriginalCardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenOriginalCardPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenOriginalCardPoolInfo(ConfigDataSouShenOriginalCardPoolInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PoolId_ = p1.PoolId_;
		OriginalCardId_ = p1.OriginalCardId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenOriginalCardPoolInfo Clone()
	{
		return new ConfigDataSouShenOriginalCardPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenOriginalCardPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenOriginalCardPoolInfo p1)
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
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		if (OriginalCardId != p1.OriginalCardId)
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
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		if (OriginalCardId != 0)
		{
			num ^= OriginalCardId.GetHashCode();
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
		if (PoolId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PoolId);
		}
		if (OriginalCardId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(OriginalCardId);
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
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (OriginalCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginalCardId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenOriginalCardPoolInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
			}
			if (p1.OriginalCardId != 0)
			{
				OriginalCardId = p1.OriginalCardId;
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
				PoolId = p1.ReadInt32();
				break;
			case 32u:
				OriginalCardId = p1.ReadInt32();
				break;
			}
		}
	}
}

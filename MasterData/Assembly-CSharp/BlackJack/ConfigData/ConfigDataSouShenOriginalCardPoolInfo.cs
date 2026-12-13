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
	public ConfigDataSouShenOriginalCardPoolInfo(ConfigDataSouShenOriginalCardPoolInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PoolId_ = _1.PoolId_;
		OriginalCardId_ = _1.OriginalCardId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenOriginalCardPoolInfo Clone()
	{
		return new ConfigDataSouShenOriginalCardPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenOriginalCardPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenOriginalCardPoolInfo _1)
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
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (OriginalCardId != _1.OriginalCardId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (PoolId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PoolId);
		}
		if (OriginalCardId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(OriginalCardId);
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
	public void MergeFrom(ConfigDataSouShenOriginalCardPoolInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			if (_1.OriginalCardId != 0)
			{
				OriginalCardId = _1.OriginalCardId;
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
				PoolId = _1.ReadInt32();
				break;
			case 32u:
				OriginalCardId = _1.ReadInt32();
				break;
			}
		}
	}
}

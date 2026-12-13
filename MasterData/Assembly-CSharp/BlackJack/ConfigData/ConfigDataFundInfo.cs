using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFundInfo : IMessage<ConfigDataFundInfo>, IMessage, IEquatable<ConfigDataFundInfo>, IDeepCloneable<ConfigDataFundInfo>
{
	public static Dictionary<int, int> OperationalActivityId2FundId = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataFundInfo> _parser = new MessageParser<ConfigDataFundInfo>(() => new ConfigDataFundInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActiveGiftStoreItemIdFieldNumber = 3;

	private int ActiveGiftStoreItemId_;

	public const int ActivityIdFieldNumber = 4;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFundInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActiveGiftStoreItemId
	{
		get
		{
			return ActiveGiftStoreItemId_;
		}
		set
		{
			ActiveGiftStoreItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFundInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFundInfo(ConfigDataFundInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActiveGiftStoreItemId_ = _1.ActiveGiftStoreItemId_;
		ActivityId_ = _1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFundInfo Clone()
	{
		return new ConfigDataFundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFundInfo _1)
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
		if (ActiveGiftStoreItemId != _1.ActiveGiftStoreItemId)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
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
		if (ActiveGiftStoreItemId != 0)
		{
			num ^= ActiveGiftStoreItemId.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (ActiveGiftStoreItemId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActiveGiftStoreItemId);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ActivityId);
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
		if (ActiveGiftStoreItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActiveGiftStoreItemId);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFundInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ActiveGiftStoreItemId != 0)
			{
				ActiveGiftStoreItemId = _1.ActiveGiftStoreItemId;
			}
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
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
				ActiveGiftStoreItemId = _1.ReadInt32();
				break;
			case 32u:
				ActivityId = _1.ReadInt32();
				break;
			}
		}
	}
}

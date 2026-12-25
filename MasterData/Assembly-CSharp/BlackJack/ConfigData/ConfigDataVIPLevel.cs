using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataVIPLevel : IMessage<ConfigDataVIPLevel>, IMessage, IEquatable<ConfigDataVIPLevel>, IDeepCloneable<ConfigDataVIPLevel>
{
	private static readonly MessageParser<ConfigDataVIPLevel> _parser = new MessageParser<ConfigDataVIPLevel>(() => new ConfigDataVIPLevel());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RechargeAmountFieldNumber = 3;

	private int RechargeAmount_;

	public static int MaxVIPLevel { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataVIPLevel> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataVIPLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RechargeAmount
	{
		get
		{
			return RechargeAmount_;
		}
		set
		{
			RechargeAmount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataVIPLevel()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataVIPLevel(ConfigDataVIPLevel p1)
		: this()
	{
		ID_ = p1.ID_;
		RechargeAmount_ = p1.RechargeAmount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataVIPLevel Clone()
	{
		return new ConfigDataVIPLevel(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataVIPLevel);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataVIPLevel p1)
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
		if (RechargeAmount != p1.RechargeAmount)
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
		if (RechargeAmount != 0)
		{
			num ^= RechargeAmount.GetHashCode();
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
		if (RechargeAmount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RechargeAmount);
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
		if (RechargeAmount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RechargeAmount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataVIPLevel p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.RechargeAmount != 0)
			{
				RechargeAmount = p1.RechargeAmount;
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
				RechargeAmount = p1.ReadInt32();
				break;
			}
		}
	}
}

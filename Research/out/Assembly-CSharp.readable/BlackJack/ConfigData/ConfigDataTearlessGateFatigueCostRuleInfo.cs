using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateFatigueCostRuleInfo : IMessage<ConfigDataTearlessGateFatigueCostRuleInfo>, IMessage, IEquatable<ConfigDataTearlessGateFatigueCostRuleInfo>, IDeepCloneable<ConfigDataTearlessGateFatigueCostRuleInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateFatigueCostRuleInfo> _parser = new MessageParser<ConfigDataTearlessGateFatigueCostRuleInfo>(() => new ConfigDataTearlessGateFatigueCostRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CompleteTurnFieldNumber = 3;

	private int CompleteTurn_;

	public const int FatigueCostFieldNumber = 4;

	private int FatigueCost_;

	public const int GroupFieldNumber = 5;

	private int Group_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateFatigueCostRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateFatigueCostRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CompleteTurn
	{
		get
		{
			return CompleteTurn_;
		}
		set
		{
			CompleteTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FatigueCost
	{
		get
		{
			return FatigueCost_;
		}
		set
		{
			FatigueCost_ = value;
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
	public ConfigDataTearlessGateFatigueCostRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFatigueCostRuleInfo(ConfigDataTearlessGateFatigueCostRuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CompleteTurn_ = p1.CompleteTurn_;
		FatigueCost_ = p1.FatigueCost_;
		Group_ = p1.Group_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFatigueCostRuleInfo Clone()
	{
		return new ConfigDataTearlessGateFatigueCostRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateFatigueCostRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateFatigueCostRuleInfo p1)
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
		if (CompleteTurn != p1.CompleteTurn)
		{
			return false;
		}
		if (FatigueCost != p1.FatigueCost)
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
		if (CompleteTurn != 0)
		{
			num ^= CompleteTurn.GetHashCode();
		}
		if (FatigueCost != 0)
		{
			num ^= FatigueCost.GetHashCode();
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
		if (CompleteTurn != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CompleteTurn);
		}
		if (FatigueCost != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FatigueCost);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(40);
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
		if (CompleteTurn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteTurn);
		}
		if (FatigueCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FatigueCost);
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
	public void MergeFrom(ConfigDataTearlessGateFatigueCostRuleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CompleteTurn != 0)
			{
				CompleteTurn = p1.CompleteTurn;
			}
			if (p1.FatigueCost != 0)
			{
				FatigueCost = p1.FatigueCost;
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
				CompleteTurn = p1.ReadInt32();
				break;
			case 32u:
				FatigueCost = p1.ReadInt32();
				break;
			case 40u:
				Group = p1.ReadInt32();
				break;
			}
		}
	}
}

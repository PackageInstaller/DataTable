using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataNPCCharacterGodDemonLinkSlotInfo : IMessage<ConfigDataNPCCharacterGodDemonLinkSlotInfo>, IMessage, IEquatable<ConfigDataNPCCharacterGodDemonLinkSlotInfo>, IDeepCloneable<ConfigDataNPCCharacterGodDemonLinkSlotInfo>
{
	private static readonly MessageParser<ConfigDataNPCCharacterGodDemonLinkSlotInfo> _parser = new MessageParser<ConfigDataNPCCharacterGodDemonLinkSlotInfo>(() => new ConfigDataNPCCharacterGodDemonLinkSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AttackSignFieldNumber = 3;

	private ActorSign AttackSign_;

	public const int AttackLinkCountFieldNumber = 4;

	private int AttackLinkCount_;

	public const int DefendSignFieldNumber = 5;

	private ActorSign DefendSign_;

	public const int DefendLinkCountFieldNumber = 6;

	private int DefendLinkCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataNPCCharacterGodDemonLinkSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataNPCCharacterGodDemonLinkSlotInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ActorSign AttackSign
	{
		get
		{
			return AttackSign_;
		}
		set
		{
			AttackSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttackLinkCount
	{
		get
		{
			return AttackLinkCount_;
		}
		set
		{
			AttackLinkCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorSign DefendSign
	{
		get
		{
			return DefendSign_;
		}
		set
		{
			DefendSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendLinkCount
	{
		get
		{
			return DefendLinkCount_;
		}
		set
		{
			DefendLinkCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataNPCCharacterGodDemonLinkSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataNPCCharacterGodDemonLinkSlotInfo(ConfigDataNPCCharacterGodDemonLinkSlotInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AttackSign_ = p1.AttackSign_;
		AttackLinkCount_ = p1.AttackLinkCount_;
		DefendSign_ = p1.DefendSign_;
		DefendLinkCount_ = p1.DefendLinkCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNPCCharacterGodDemonLinkSlotInfo Clone()
	{
		return new ConfigDataNPCCharacterGodDemonLinkSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataNPCCharacterGodDemonLinkSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNPCCharacterGodDemonLinkSlotInfo p1)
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
		if (AttackSign != p1.AttackSign)
		{
			return false;
		}
		if (AttackLinkCount != p1.AttackLinkCount)
		{
			return false;
		}
		if (DefendSign != p1.DefendSign)
		{
			return false;
		}
		if (DefendLinkCount != p1.DefendLinkCount)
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
		if (AttackSign != ActorSign.ActorSign_Unknow)
		{
			num ^= AttackSign.GetHashCode();
		}
		if (AttackLinkCount != 0)
		{
			num ^= AttackLinkCount.GetHashCode();
		}
		if (DefendSign != ActorSign.ActorSign_Unknow)
		{
			num ^= DefendSign.GetHashCode();
		}
		if (DefendLinkCount != 0)
		{
			num ^= DefendLinkCount.GetHashCode();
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
		if (AttackSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)AttackSign);
		}
		if (AttackLinkCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(AttackLinkCount);
		}
		if (DefendSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)DefendSign);
		}
		if (DefendLinkCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DefendLinkCount);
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
		if (AttackSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AttackSign);
		}
		if (AttackLinkCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackLinkCount);
		}
		if (DefendSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DefendSign);
		}
		if (DefendLinkCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendLinkCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataNPCCharacterGodDemonLinkSlotInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.AttackSign != ActorSign.ActorSign_Unknow)
			{
				AttackSign = p1.AttackSign;
			}
			if (p1.AttackLinkCount != 0)
			{
				AttackLinkCount = p1.AttackLinkCount;
			}
			if (p1.DefendSign != ActorSign.ActorSign_Unknow)
			{
				DefendSign = p1.DefendSign;
			}
			if (p1.DefendLinkCount != 0)
			{
				DefendLinkCount = p1.DefendLinkCount;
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
				AttackSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 32u:
				AttackLinkCount = p1.ReadInt32();
				break;
			case 40u:
				DefendSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 48u:
				DefendLinkCount = p1.ReadInt32();
				break;
			}
		}
	}
}

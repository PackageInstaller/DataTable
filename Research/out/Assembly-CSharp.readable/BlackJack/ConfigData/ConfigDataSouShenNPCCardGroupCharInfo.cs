using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenNPCCardGroupCharInfo : IMessage<ConfigDataSouShenNPCCardGroupCharInfo>, IMessage, IEquatable<ConfigDataSouShenNPCCardGroupCharInfo>, IDeepCloneable<ConfigDataSouShenNPCCardGroupCharInfo>
{
	private static readonly MessageParser<ConfigDataSouShenNPCCardGroupCharInfo> _parser = new MessageParser<ConfigDataSouShenNPCCardGroupCharInfo>(() => new ConfigDataSouShenNPCCardGroupCharInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardIdFieldNumber = 3;

	private int CardId_;

	public const int SkillId1FieldNumber = 4;

	private int SkillId1_;

	public const int SkillId2FieldNumber = 5;

	private int SkillId2_;

	public const int SkillId3FieldNumber = 6;

	private int SkillId3_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenNPCCardGroupCharInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenNPCCardGroupCharInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CardId
	{
		get
		{
			return CardId_;
		}
		set
		{
			CardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillId1
	{
		get
		{
			return SkillId1_;
		}
		set
		{
			SkillId1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillId2
	{
		get
		{
			return SkillId2_;
		}
		set
		{
			SkillId2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillId3
	{
		get
		{
			return SkillId3_;
		}
		set
		{
			SkillId3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenNPCCardGroupCharInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenNPCCardGroupCharInfo(ConfigDataSouShenNPCCardGroupCharInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardId_ = p1.CardId_;
		SkillId1_ = p1.SkillId1_;
		SkillId2_ = p1.SkillId2_;
		SkillId3_ = p1.SkillId3_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenNPCCardGroupCharInfo Clone()
	{
		return new ConfigDataSouShenNPCCardGroupCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenNPCCardGroupCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenNPCCardGroupCharInfo p1)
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
		if (CardId != p1.CardId)
		{
			return false;
		}
		if (SkillId1 != p1.SkillId1)
		{
			return false;
		}
		if (SkillId2 != p1.SkillId2)
		{
			return false;
		}
		if (SkillId3 != p1.SkillId3)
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
		if (CardId != 0)
		{
			num ^= CardId.GetHashCode();
		}
		if (SkillId1 != 0)
		{
			num ^= SkillId1.GetHashCode();
		}
		if (SkillId2 != 0)
		{
			num ^= SkillId2.GetHashCode();
		}
		if (SkillId3 != 0)
		{
			num ^= SkillId3.GetHashCode();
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
		if (CardId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CardId);
		}
		if (SkillId1 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SkillId1);
		}
		if (SkillId2 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SkillId2);
		}
		if (SkillId3 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SkillId3);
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
		if (CardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardId);
		}
		if (SkillId1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId1);
		}
		if (SkillId2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId2);
		}
		if (SkillId3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId3);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenNPCCardGroupCharInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CardId != 0)
			{
				CardId = p1.CardId;
			}
			if (p1.SkillId1 != 0)
			{
				SkillId1 = p1.SkillId1;
			}
			if (p1.SkillId2 != 0)
			{
				SkillId2 = p1.SkillId2;
			}
			if (p1.SkillId3 != 0)
			{
				SkillId3 = p1.SkillId3;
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
				CardId = p1.ReadInt32();
				break;
			case 32u:
				SkillId1 = p1.ReadInt32();
				break;
			case 40u:
				SkillId2 = p1.ReadInt32();
				break;
			case 48u:
				SkillId3 = p1.ReadInt32();
				break;
			}
		}
	}
}

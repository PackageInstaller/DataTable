using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouCardInfo : IMessage<ConfigDataXiyouCardInfo>, IMessage, IEquatable<ConfigDataXiyouCardInfo>, IDeepCloneable<ConfigDataXiyouCardInfo>
{
	private static readonly MessageParser<ConfigDataXiyouCardInfo> _parser = new MessageParser<ConfigDataXiyouCardInfo>(() => new ConfigDataXiyouCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterCardSkillInfoIdFieldNumber = 3;

	private int CharacterCardSkillInfoId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouCardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharacterCardSkillInfoId
	{
		get
		{
			return CharacterCardSkillInfoId_;
		}
		set
		{
			CharacterCardSkillInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouCardInfo(ConfigDataXiyouCardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterCardSkillInfoId_ = p1.CharacterCardSkillInfoId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouCardInfo Clone()
	{
		return new ConfigDataXiyouCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouCardInfo p1)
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
		if (CharacterCardSkillInfoId != p1.CharacterCardSkillInfoId)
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
		if (CharacterCardSkillInfoId != 0)
		{
			num ^= CharacterCardSkillInfoId.GetHashCode();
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
		if (CharacterCardSkillInfoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharacterCardSkillInfoId);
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
		if (CharacterCardSkillInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterCardSkillInfoId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouCardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CharacterCardSkillInfoId != 0)
			{
				CharacterCardSkillInfoId = p1.CharacterCardSkillInfoId;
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
				CharacterCardSkillInfoId = p1.ReadInt32();
				break;
			}
		}
	}
}

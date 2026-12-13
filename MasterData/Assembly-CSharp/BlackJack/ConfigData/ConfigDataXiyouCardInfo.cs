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
	public ConfigDataXiyouCardInfo(ConfigDataXiyouCardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharacterCardSkillInfoId_ = _1.CharacterCardSkillInfoId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouCardInfo Clone()
	{
		return new ConfigDataXiyouCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouCardInfo _1)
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
		if (CharacterCardSkillInfoId != _1.CharacterCardSkillInfoId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CharacterCardSkillInfoId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharacterCardSkillInfoId);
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
	public void MergeFrom(ConfigDataXiyouCardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CharacterCardSkillInfoId != 0)
			{
				CharacterCardSkillInfoId = _1.CharacterCardSkillInfoId;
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
				CharacterCardSkillInfoId = _1.ReadInt32();
				break;
			}
		}
	}
}

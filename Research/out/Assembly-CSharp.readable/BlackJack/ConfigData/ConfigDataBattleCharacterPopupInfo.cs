using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleCharacterPopupInfo : IMessage<ConfigDataBattleCharacterPopupInfo>, IMessage, IEquatable<ConfigDataBattleCharacterPopupInfo>, IDeepCloneable<ConfigDataBattleCharacterPopupInfo>
{
	private static readonly MessageParser<ConfigDataBattleCharacterPopupInfo> _parser = new MessageParser<ConfigDataBattleCharacterPopupInfo>(() => new ConfigDataBattleCharacterPopupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterIdFieldNumber = 3;

	private int CharacterId_;

	public const int Desc1StrKeyFieldNumber = 4;

	private string Desc1StrKey_ = "";

	public const int Desc2StrKeyFieldNumber = 5;

	private string Desc2StrKey_ = "";

	public const int Desc3StrKeyFieldNumber = 6;

	private string Desc3StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleCharacterPopupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleCharacterPopupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Desc1StrKey
	{
		get
		{
			return Desc1StrKey_;
		}
		set
		{
			Desc1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc1 => ConfigDataUtils._0024Shb(Desc1StrKey);

	[DebuggerNonUserCode]
	public string Desc2StrKey
	{
		get
		{
			return Desc2StrKey_;
		}
		set
		{
			Desc2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc2 => ConfigDataUtils._0024Shb(Desc2StrKey);

	[DebuggerNonUserCode]
	public string Desc3StrKey
	{
		get
		{
			return Desc3StrKey_;
		}
		set
		{
			Desc3StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc3 => ConfigDataUtils._0024Shb(Desc3StrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleCharacterPopupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleCharacterPopupInfo(ConfigDataBattleCharacterPopupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterId_ = p1.CharacterId_;
		Desc1StrKey_ = p1.Desc1StrKey_;
		Desc2StrKey_ = p1.Desc2StrKey_;
		Desc3StrKey_ = p1.Desc3StrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleCharacterPopupInfo Clone()
	{
		return new ConfigDataBattleCharacterPopupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleCharacterPopupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleCharacterPopupInfo p1)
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
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (Desc1StrKey != p1.Desc1StrKey)
		{
			return false;
		}
		if (Desc2StrKey != p1.Desc2StrKey)
		{
			return false;
		}
		if (Desc3StrKey != p1.Desc3StrKey)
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (Desc1StrKey.Length != 0)
		{
			num ^= Desc1StrKey.GetHashCode();
		}
		if (Desc2StrKey.Length != 0)
		{
			num ^= Desc2StrKey.GetHashCode();
		}
		if (Desc3StrKey.Length != 0)
		{
			num ^= Desc3StrKey.GetHashCode();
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
		if (CharacterId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharacterId);
		}
		if (Desc1StrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Desc1StrKey);
		}
		if (Desc2StrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Desc2StrKey);
		}
		if (Desc3StrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Desc3StrKey);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (Desc1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc1StrKey);
		}
		if (Desc2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc2StrKey);
		}
		if (Desc3StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc3StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleCharacterPopupInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.Desc1StrKey.Length != 0)
			{
				Desc1StrKey = p1.Desc1StrKey;
			}
			if (p1.Desc2StrKey.Length != 0)
			{
				Desc2StrKey = p1.Desc2StrKey;
			}
			if (p1.Desc3StrKey.Length != 0)
			{
				Desc3StrKey = p1.Desc3StrKey;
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
				CharacterId = p1.ReadInt32();
				break;
			case 34u:
				Desc1StrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				Desc2StrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				Desc3StrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}

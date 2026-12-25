using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleCareerExplainInfo : IMessage<ConfigDataBattleCareerExplainInfo>, IMessage, IEquatable<ConfigDataBattleCareerExplainInfo>, IDeepCloneable<ConfigDataBattleCareerExplainInfo>
{
	private static readonly MessageParser<ConfigDataBattleCareerExplainInfo> _parser = new MessageParser<ConfigDataBattleCareerExplainInfo>(() => new ConfigDataBattleCareerExplainInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private BattleCareerExplainType Type_;

	public const int TitleStrKeyFieldNumber = 4;

	private string TitleStrKey_ = "";

	public const int DescribleStrKeyFieldNumber = 5;

	private string DescribleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleCareerExplainInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleCareerExplainInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleCareerExplainType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string DescribleStrKey
	{
		get
		{
			return DescribleStrKey_;
		}
		set
		{
			DescribleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Describle => ConfigDataUtils._0024Shb(DescribleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleCareerExplainInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleCareerExplainInfo(ConfigDataBattleCareerExplainInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		TitleStrKey_ = p1.TitleStrKey_;
		DescribleStrKey_ = p1.DescribleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleCareerExplainInfo Clone()
	{
		return new ConfigDataBattleCareerExplainInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleCareerExplainInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleCareerExplainInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (DescribleStrKey != p1.DescribleStrKey)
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
		if (Type != BattleCareerExplainType.BattleCareerExplainType_Swordsman)
		{
			num ^= Type.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (DescribleStrKey.Length != 0)
		{
			num ^= DescribleStrKey.GetHashCode();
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
		if (Type != BattleCareerExplainType.BattleCareerExplainType_Swordsman)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(TitleStrKey);
		}
		if (DescribleStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(DescribleStrKey);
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
		if (Type != BattleCareerExplainType.BattleCareerExplainType_Swordsman)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (DescribleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescribleStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleCareerExplainInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Type != BattleCareerExplainType.BattleCareerExplainType_Swordsman)
			{
				Type = p1.Type;
			}
			if (p1.TitleStrKey.Length != 0)
			{
				TitleStrKey = p1.TitleStrKey;
			}
			if (p1.DescribleStrKey.Length != 0)
			{
				DescribleStrKey = p1.DescribleStrKey;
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
				Type_ = (BattleCareerExplainType)p1.ReadEnum();
				break;
			case 34u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				DescribleStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}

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

	public string Title => ConfigDataUtils._0024MGb(TitleStrKey);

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

	public string Describle => ConfigDataUtils._0024MGb(DescribleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleCareerExplainInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleCareerExplainInfo(ConfigDataBattleCareerExplainInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		TitleStrKey_ = _1.TitleStrKey_;
		DescribleStrKey_ = _1.DescribleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleCareerExplainInfo Clone()
	{
		return new ConfigDataBattleCareerExplainInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleCareerExplainInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleCareerExplainInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (DescribleStrKey != _1.DescribleStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Type != BattleCareerExplainType.BattleCareerExplainType_Swordsman)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(TitleStrKey);
		}
		if (DescribleStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(DescribleStrKey);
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
	public void MergeFrom(ConfigDataBattleCareerExplainInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Type != BattleCareerExplainType.BattleCareerExplainType_Swordsman)
			{
				Type = _1.Type;
			}
			if (_1.TitleStrKey.Length != 0)
			{
				TitleStrKey = _1.TitleStrKey;
			}
			if (_1.DescribleStrKey.Length != 0)
			{
				DescribleStrKey = _1.DescribleStrKey;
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
				Type_ = (BattleCareerExplainType)_1.ReadEnum();
				break;
			case 34u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				DescribleStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}

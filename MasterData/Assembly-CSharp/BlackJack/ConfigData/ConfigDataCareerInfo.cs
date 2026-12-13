using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCareerInfo : IMessage<ConfigDataCareerInfo>, IMessage, IEquatable<ConfigDataCareerInfo>, IDeepCloneable<ConfigDataCareerInfo>
{
	private static readonly MessageParser<ConfigDataCareerInfo> _parser = new MessageParser<ConfigDataCareerInfo>(() => new ConfigDataCareerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NormalIconPathFieldNumber = 3;

	private string NormalIconPath_ = "";

	public const int BattleIconPathFieldNumber = 4;

	private string BattleIconPath_ = "";

	public const int RectIconPathFieldNumber = 5;

	private string RectIconPath_ = "";

	public const int ShowDescInBattleFieldNumber = 6;

	private bool ShowDescInBattle_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescribleStrKeyFieldNumber = 8;

	private string DescribleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCareerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCareerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NormalIconPath
	{
		get
		{
			return NormalIconPath_;
		}
		set
		{
			NormalIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BattleIconPath
	{
		get
		{
			return BattleIconPath_;
		}
		set
		{
			BattleIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RectIconPath
	{
		get
		{
			return RectIconPath_;
		}
		set
		{
			RectIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool ShowDescInBattle
	{
		get
		{
			return ShowDescInBattle_;
		}
		set
		{
			ShowDescInBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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
	public ConfigDataCareerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCareerInfo(ConfigDataCareerInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NormalIconPath_ = _1.NormalIconPath_;
		BattleIconPath_ = _1.BattleIconPath_;
		RectIconPath_ = _1.RectIconPath_;
		ShowDescInBattle_ = _1.ShowDescInBattle_;
		NameStrKey_ = _1.NameStrKey_;
		DescribleStrKey_ = _1.DescribleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCareerInfo Clone()
	{
		return new ConfigDataCareerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCareerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCareerInfo _1)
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
		if (NormalIconPath != _1.NormalIconPath)
		{
			return false;
		}
		if (BattleIconPath != _1.BattleIconPath)
		{
			return false;
		}
		if (RectIconPath != _1.RectIconPath)
		{
			return false;
		}
		if (ShowDescInBattle != _1.ShowDescInBattle)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (NormalIconPath.Length != 0)
		{
			num ^= NormalIconPath.GetHashCode();
		}
		if (BattleIconPath.Length != 0)
		{
			num ^= BattleIconPath.GetHashCode();
		}
		if (RectIconPath.Length != 0)
		{
			num ^= RectIconPath.GetHashCode();
		}
		if (ShowDescInBattle)
		{
			num ^= ShowDescInBattle.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (NormalIconPath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(NormalIconPath);
		}
		if (BattleIconPath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(BattleIconPath);
		}
		if (RectIconPath.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(RectIconPath);
		}
		if (ShowDescInBattle)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(ShowDescInBattle);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (DescribleStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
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
		if (NormalIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NormalIconPath);
		}
		if (BattleIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BattleIconPath);
		}
		if (RectIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RectIconPath);
		}
		if (ShowDescInBattle)
		{
			num += 2;
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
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
	public void MergeFrom(ConfigDataCareerInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.NormalIconPath.Length != 0)
			{
				NormalIconPath = _1.NormalIconPath;
			}
			if (_1.BattleIconPath.Length != 0)
			{
				BattleIconPath = _1.BattleIconPath;
			}
			if (_1.RectIconPath.Length != 0)
			{
				RectIconPath = _1.RectIconPath;
			}
			if (_1.ShowDescInBattle)
			{
				ShowDescInBattle = _1.ShowDescInBattle;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
			case 26u:
				NormalIconPath = string.Intern(_1.ReadString());
				break;
			case 34u:
				BattleIconPath = string.Intern(_1.ReadString());
				break;
			case 42u:
				RectIconPath = string.Intern(_1.ReadString());
				break;
			case 48u:
				ShowDescInBattle = _1.ReadBool();
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescribleStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
